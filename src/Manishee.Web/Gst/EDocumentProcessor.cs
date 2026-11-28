using System.Globalization;
using System.Text.Json.Nodes;
using Manishee.Data.Gst;
using Manishee.Domain.Gst;
using Manishee.Domain.Vouchers;

namespace Manishee.Web.Gst;

/// <summary>A message to show after the save: generated, or why not.</summary>
public sealed record EDocMessage(bool Ok, string Text);

/// <summary>
/// frm_salinv's e-way bill / e-invoice / export handling around a voucher save: the generation choice (ShowOptionSelectionDialog),
/// the IRN and e-way bill requests to PeriOne after the voucher is saved (a failure leaves the voucher saved), the three
/// rows (SaveOrUpdateEWayBill / EInvoice / Eexport), and on suspending a saved voucher the cancellation of both.
/// </summary>
public sealed class EDocumentProcessor(IEDocumentRepository repository, PeriOneClient perione, Microsoft.Extensions.Options.IOptions<PeriOneOptions> options,
    ILogger<EDocumentProcessor> logger)
{
    public Task<VoucherEDocState> StateAsync(VoucherDefinition type, CancellationToken ct) => repository.StateAsync(type.Index, ct);

    /// <summary>
    /// The tabs' required boxes on Save, Update and Suspend, checked before the "Select Option" question: the E_Way Bill
    /// tab's Transport Mode (not NA) and Vehicle Number, the E-Invoice tab's Transaction Type (not none). Keyed by the
    /// form field under Input; none once both the IRN and the e-way bill are generated (the save only updates the database).
    /// The Export tab's Shipping Bill Date, when typed, must be a date (its column is a date).
    /// </summary>
    public static IReadOnlyList<(string Field, string Message)> RequiredErrors(VoucherEDocState state, VoucherEDocInput posted, VoucherEDocInput? stored)
    {
        var errors = new List<(string, string)>();
        // The Export tab's Shipping Bill Date is typed as text for a date column: empty (today) or a date.
        if (state.Export && !string.IsNullOrWhiteSpace(posted.ShippingBillDate) && !EDocOptions.TryDate(posted.ShippingBillDate, out _))
            errors.Add(("EDoc.ShippingBillDate", $"Enter Shipping Bill Date in Export as {EDocOptions.DateFormat}."));
        if (stored?.BothGenerated == true)
            return errors;
        if (state.EWayBill)
        {
            if (posted.TransportMode == 0)
                errors.Add(("EDoc.TransportMode", "Please select Transport Mode in E_Way Bill."));
            if (string.IsNullOrWhiteSpace(posted.VehicleNo))
                errors.Add(("EDoc.VehicleNo", "Please enter Vehicle Number in E_Way Bill."));
        }
        if (state.EInvoice && posted.TransactionType == 0)
            errors.Add(("EDoc.TransactionType", "Please select Transaction Type in E-Invoice."));
        return errors;
    }

    /// <summary>
    /// btn_save_Click's checks (only when the e-way bill or e-invoice tab is shown): with the IRN or the e-way bill number still
    /// empty the user chooses what to generate, which needs that tab to be active; with both generated the save only
    /// updates the database (no choice).
    /// </summary>
    public static string? Validate(VoucherEDocState state, VoucherEDocInput posted, VoucherEDocInput? stored)
    {
        if (!state.EWayBill && !state.EInvoice)
            return null;
        if (stored?.BothGenerated == true)
            return null;
        if (!state.EWayBill && posted.Generate is 2 or 3)
            return "Gst config e-waybill active is off,please turn on";
        if (!state.EInvoice && posted.Generate is 1 or 3)
            return "Gst config e-invoice active is off,please turn on";
        return null;
    }

    /// <summary>The voucher was saved (approved) or suspended: generate / cancel, then store the tabs.</summary>
    public async Task<IReadOnlyList<EDocMessage>> AfterSaveAsync(VoucherDefinition type, VoucherSettings settings, int hid, VoucherEDocInput posted,
        VoucherEDocInput? stored, bool suspended, DateTime now, CancellationToken ct)
    {
        var state = await repository.StateAsync(type.Index, ct);
        var messages = new List<EDocMessage>();
        if (!state.Any)
            return messages;
        // The generated values are not typed: they are what the voucher had (the read-only boxes).
        var e = posted;
        e.Irn = stored?.Irn; e.AckNo = stored?.AckNo; e.AckDate = stored?.AckDate; e.SignedQrCode = stored?.SignedQrCode; e.QrCode = stored?.QrCode;
        e.EwbNo = stored?.EwbNo; e.EwbGenDate = stored?.EwbGenDate; e.EwbValidUpto = stored?.EwbValidUpto;
        e.EInvoiceCancelDate = stored?.EInvoiceCancelDate;

        if (suspended)
        {
            // Suspending a saved voucher (SaveorSuspendFlag 1): cancelewayandirn, the rows are kept as they were.
            if (stored is not null && (state.EWayBill || state.EInvoice) && (!string.IsNullOrWhiteSpace(stored.EwbNo) || !string.IsNullOrWhiteSpace(stored.Irn)))
                messages.AddRange(await CancelAsync(hid, stored, ct));
            return messages;
        }

        var generate = e.BothGenerated ? 0 : e.Generate;
        // The generation runs within the e-invoice part of the save (einvoiceflg 1): the e-way bill is made from the IRN.
        if (generate != 0 && state.EInvoice)
        {
            if (!options.Value.Configured)
                messages.Add(new(false, "e-Invoice / e-Way Bill not generated: the PeriOne GSP account is not set up on the server (PeriOne settings). The voucher was saved."));
            else
                try
                {
                    if (string.IsNullOrWhiteSpace(e.Irn))
                    {
                        var source = await repository.SourceAsync(type, settings, hid, ct);
                        if (source is null)
                            messages.Add(new(false, "IRN Generation Failed: the voucher could not be read back."));
                        else
                        {
                            await perione.StartAsync(ct);
                            var result = await perione.GenerateIrnAsync(IrnPayload(source, e, state.Export, await DespatchCityAsync(e, ct)), ct);
                            if (result.Ok)
                            {
                                e.Irn = result.Data?["Irn"]?.ToString();
                                e.AckNo = result.Data?["AckNo"]?.ToString();
                                if (DateTime.TryParse(result.Data?["AckDt"]?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var ack))
                                    e.AckDate = ack.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                                e.SignedQrCode = result.Data?["SignedQRCode"]?.ToString();
                                messages.Add(new(true, $"IRN generated: {e.Irn}"));
                                if (generate != 1)
                                    messages.Add(await EwayBillAsync(e, ct));
                            }
                            else
                                messages.Add(new(false, $"IRN Generation Failed:\n{result.Error}"));
                        }
                    }
                    else if (generate != 1)
                        messages.Add(await EwayBillAsync(e, ct));
                }
                catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or TaskCanceledException or System.Text.Json.JsonException)
                {
                    logger.LogWarning(ex, "e-Invoice / e-Way Bill request for {Type} {Hid} failed", type.Title, hid);
                    messages.Add(new(false, ex.Message));
                }
        }
        await repository.SaveAsync(hid, state, e, now, ct);
        return messages;
    }

    /// <summary>EwayBillFunc: GENERATE_EWAYBILL from the IRN with the transport details; fills the number, date and validity.</summary>
    private async Task<EDocMessage> EwayBillAsync(VoucherEDocInput e, CancellationToken ct)
    {
        await perione.StartAsync(ct);
        var result = await perione.GenerateEwayBillAsync(EwayBillPayload(e), ct);
        if (!result.Ok)
            return new(false, $"EwayBill Generation Failed:\n{result.Error}");
        e.EwbNo = result.Data?["EwbNo"]?.ToString();
        if (DateTime.TryParse(result.Data?["EwbDt"]?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var gen))
            e.EwbGenDate = gen.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        if (DateTime.TryParse(result.Data?["EwbValidTill"]?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var valid))
            e.EwbValidUpto = valid.ToString("dd'/'MM'/'yyyy hh:mm:ss", CultureInfo.InvariantCulture);  // the desktop's 12-hour format
        // Distance left empty: the portal calculated it from the PIN codes; keep what it says.
        if (e.Distance <= 0 && EDocOptions.PortalDistance(result.Raw) is { } km)
        {
            e.Distance = km;
            return new(true, $"E-Way Bill generated: {e.EwbNo} (distance {km.ToString(CultureInfo.InvariantCulture)} km, calculated from the PIN codes)");
        }
        return new(true, $"E-Way Bill generated: {e.EwbNo}");
    }

    /// <summary>
    /// Suspend: the e-way bill (PeriOne's e-way bill API, reason 2 "Order Cancelled"), then the IRN (e-invoice API CANCEL,
    /// 2, "Wrong data entered in application"). The portal's cancel dates go on the tabs: the e-way bill's (data.cancelDate)
    /// in EWB Cancel dt, the IRN's (data.CancelDate) in Einvoice Cancel Dt.
    /// With an e-way bill number the e-way bill is cancelled first, and the IRN only once it is (the portal refuses an IRN
    /// whose e-way bill is still active: [2230]); without one, only the IRN.
    /// </summary>
    private async Task<IReadOnlyList<EDocMessage>> CancelAsync(int hid, VoucherEDocInput stored, CancellationToken ct)
    {
        var messages = new List<EDocMessage>();
        if (!options.Value.Configured)
            return [new(false, "e-Way Bill / IRN not cancelled: the PeriOne GSP account is not set up on the server.")];
        if (!string.IsNullOrWhiteSpace(stored.EwbNo))
        {
            var ewb = await CancelStepAsync($"E-Way Bill {stored.EwbNo}", async () =>
            {
                // The e-way bill API (canewb, its own login), reason 2 "Order Cancelled"; its cancelDate goes in EWB Cancel dt.
                var r = await perione.CancelEwayBillAsync(stored.EwbNo.Trim(), 2, "Order Cancelled", ct);
                if (r.Ok && r.Data?["cancelDate"]?.ToString() is { Length: > 0 } cancelDate)
                    await repository.SetEwayBillCancelDateAsync(hid, cancelDate, ct);
                return new(r.Ok, r.Ok ? $"E-Way Bill {stored.EwbNo} cancelled." : $"E-Way Bill {stored.EwbNo} not cancelled:\n{r.Error}");
            });
            messages.Add(ewb);
            if (!ewb.Ok)
            {
                if (!string.IsNullOrWhiteSpace(stored.Irn))
                    messages.Add(new(false, "IRN not cancelled: its e-way bill must be cancelled first."));
                return messages;
            }
        }
        if (!string.IsNullOrWhiteSpace(stored.Irn))
            messages.Add(await CancelStepAsync("IRN", async () =>
            {
                await perione.StartAsync(ct);
                var r = await perione.CancelIrnAsync(stored.Irn.Trim(), "2", "Wrong data entered in application", ct);
                if (r.Ok && r.Data?["CancelDate"]?.ToString() is { Length: > 0 } cancelDate)
                    await repository.SetEInvoiceCancelDateAsync(hid, cancelDate, ct);
                return new(r.Ok, r.Ok ? "IRN cancelled." : $"IRN not cancelled:\n{r.Error}");
            }));
        return messages;
    }

    /// <summary>One cancellation request; a failure to reach the GSP is its message, not the end of the others.</summary>
    private async Task<EDocMessage> CancelStepAsync(string what, Func<Task<EDocMessage>> step)
    {
        try
        {
            return await step();
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogWarning(ex, "{What} cancellation failed", what);
            return new(false, $"{what} not cancelled:\n{ex.Message}");
        }
    }

    private async Task<string> DespatchCityAsync(VoucherEDocInput e, CancellationToken ct) =>
        e.DespatchCity > 0 ? (await repository.CitiesAsync(ct)).FirstOrDefault(c => c.Id == e.DespatchCity)?.Name ?? "" : "";

    private static string Dec(double v) => ((decimal)v).ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// PeriOneEInvoiceService.GenerateIrn's payload as frm_salinv fills it: B2B tax invoice, the company, the customer, the
    /// ship-to details by the E-Invoice transaction type (1 Regular: the customer; 2 Bill to Shipto: the voucher's ship to;
    /// 3 Bill From Ship From: the despatch address typed on the tab; otherwise empty), one item per line, the totals
    /// (TotInvVal = taxable + taxes, without the round-off, as the desktop sends it) and ExpDtls.CntCode for export.
    /// </summary>
    public static JsonObject IrnPayload(EDocSource s, VoucherEDocInput e, bool export, string despatchCity)
    {
        var buyer = s.Buyer ?? new EDocParty("", "", "", "", "", "");
        var (shipGstin, shipName, shipAddr1, shipAddr2, shipLoc, shipPin, shipState) = e.TransactionType switch
        {
            1 => (buyer.Gstin, buyer.Name, buyer.Address, buyer.Address, buyer.City, buyer.Pin, buyer.State),
            2 => s.ShipTo is { } t ? (t.Gstin, t.Name, t.Address, t.Address, t.City, t.Pin, t.State) : ("", "", "", "", "", "", ""),
            3 => (buyer.Gstin, e.DespatchName?.Trim() ?? "", e.DespatchAddress1?.Trim() ?? "", e.DespatchAddress2?.Trim() ?? "", despatchCity,
                  e.DespatchPin?.Trim() ?? "", e.DespatchState.ToString(CultureInfo.InvariantCulture)),
            _ => ("", "", "", "", "", "", "")
        };
        var items = new JsonArray();
        var serial = 1;
        foreach (var i in s.Items)
            items.Add(new JsonObject
            {
                ["SlNo"] = serial++.ToString(CultureInfo.InvariantCulture), ["PrdDesc"] = i.Description, ["IsServc"] = i.IsService ? "Y" : "N", ["HsnCd"] = i.Hsn,
                ["Qty"] = (decimal)i.Quantity, ["Unit"] = i.Unit, ["UnitPrice"] = Dec(i.UnitPrice), ["TotAmt"] = Dec(i.Gross), ["Discount"] = Dec(i.Discount),
                ["AssAmt"] = Dec(i.Taxable), ["GstRt"] = Dec(i.GstRate), ["CgstAmt"] = Dec(i.Cgst), ["SgstAmt"] = Dec(i.Sgst), ["IgstAmt"] = Dec(i.Igst),
                ["TotItemVal"] = Dec(i.Taxable + i.Cgst + i.Sgst + i.Igst)
            });
        double taxable = s.Items.Sum(i => i.Taxable), cgst = s.Items.Sum(i => i.Cgst), sgst = s.Items.Sum(i => i.Sgst), igst = s.Items.Sum(i => i.Igst);
        var payload = new JsonObject
        {
            ["Version"] = "1.1",
            ["TranDtls"] = new JsonObject { ["TaxSch"] = "GST", ["SupTyp"] = "B2B" },
            ["DocDtls"] = new JsonObject { ["Typ"] = "INV", ["No"] = s.Number, ["Dt"] = s.Date.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture) },
            ["SellerDtls"] = new JsonObject
            {
                ["Gstin"] = s.Company.Gstin, ["LglNm"] = s.Company.Name, ["Addr1"] = s.Company.Address, ["Loc"] = s.Company.City, ["Pin"] = s.Company.Pin, ["Stcd"] = s.Company.State
            },
            ["BuyerDtls"] = new JsonObject
            {
                ["Gstin"] = buyer.Gstin, ["LglNm"] = buyer.Name, ["Addr1"] = buyer.Address, ["Loc"] = buyer.City, ["Pin"] = buyer.Pin, ["Pos"] = buyer.State, ["Stcd"] = buyer.State
            },
            ["ShipDtls"] = new JsonObject
            {
                ["Gstin"] = shipGstin, ["LglNm"] = shipName, ["TrdNm"] = shipName, ["Addr1"] = shipAddr1, ["Addr2"] = shipAddr2, ["Loc"] = shipLoc, ["Pin"] = shipPin, ["Stcd"] = shipState
            },
            ["ItemList"] = items,
            ["ValDtls"] = new JsonObject
            {
                ["AssVal"] = (decimal)taxable, ["CgstVal"] = (decimal)cgst, ["SgstVal"] = (decimal)sgst, ["IgstVal"] = (decimal)igst,
                ["RndOffAmt"] = (decimal)s.RoundOff, ["TotInvVal"] = (decimal)(cgst + sgst + igst + taxable)
            }
        };
        if (export)
            payload["ExpDtls"] = new JsonObject { ["CntCode"] = buyer.Country };
        return payload;
    }

    /// <summary>GenerateEwayBill's payload: without transporter id and document number, only the vehicle (transpflag 1).</summary>
    public static JsonObject EwayBillPayload(VoucherEDocInput e)
    {
        var payload = new JsonObject
        {
            ["Irn"] = e.Irn?.Trim() ?? "",
            ["Distance"] = e.Distance.ToString(CultureInfo.InvariantCulture),
            ["TransMode"] = EDocOptions.Valid(e.TransportMode, EDocOptions.TransportModes).ToString(CultureInfo.InvariantCulture)
        };
        if (!(string.IsNullOrWhiteSpace(e.TransporterId) && string.IsNullOrWhiteSpace(e.TransDocNo)))
        {
            payload["TransId"] = e.TransporterId?.Trim() ?? "";
            payload["TransName"] = e.TransporterName?.Trim() ?? "";
            payload["TransDocNo"] = e.TransDocNo?.Trim() ?? "";
            payload["TransDocDt"] = e.TransDocDate.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture);
        }
        payload["VehNo"] = e.VehicleNo?.Trim().ToUpperInvariant() ?? "";
        payload["VehType"] = "R";
        return payload;
    }
}
