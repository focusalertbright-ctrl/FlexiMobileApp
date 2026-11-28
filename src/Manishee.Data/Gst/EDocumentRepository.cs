using System.Globalization;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Gst;
using Manishee.Domain.Masters;
using Manishee.Domain.Vouchers;

namespace Manishee.Data.Gst;

/// <summary>A party or the company as the IRN request names it (GetEwayEinvMasterDetails).</summary>
public sealed record EDocParty(string Gstin, string Name, string Address, string City, string Pin, string State, string Country = "");

/// <summary>A saved line as frm_salinv adds it to the IRN request's ItemList.</summary>
public sealed record EDocItem(string Description, bool IsService, string Hsn, double Quantity, string Unit, double UnitPrice, double Gross, double Discount,
    double Taxable, double GstRate, double Cgst, double Sgst, double Igst);

/// <summary>Everything the IRN request is built from, read back from the saved voucher.</summary>
public sealed record EDocSource(string Number, DateTime Date, double RoundOff, EDocParty Company, EDocParty? Buyer, EDocParty? ShipTo, IReadOnlyList<EDocItem> Items);

public interface IEDocumentRepository
{
    Task<VoucherEDocState> StateAsync(int voucherType, CancellationToken ct = default);

    /// <summary>Geteinvoiceandewaybilldata: the voucher's three rows; empty values where a row is missing.</summary>
    Task<VoucherEDocInput> LoadAsync(int hid, CancellationToken ct = default);

    /// <summary>SaveOrUpdateEWayBill / SaveOrUpdateEInvoice / SaveOrUpdateEexport for the tabs the voucher type shows.</summary>
    Task SaveAsync(int hid, VoucherEDocState state, VoucherEDocInput e, DateTime now, CancellationToken ct = default);

    /// <summary>The IRN was cancelled (on suspending the voucher): the cancel date the GST portal gave, on its fl_einvoice row.</summary>
    Task SetEInvoiceCancelDateAsync(int hid, string cancelDate, CancellationToken ct = default);

    /// <summary>The e-way bill was cancelled (on suspending the voucher): the portal's cancel date, on its fl_ewaybill row.</summary>
    Task SetEwayBillCancelDateAsync(int hid, string cancelDate, CancellationToken ct = default);

    Task<EDocSource?> SourceAsync(VoucherDefinition type, VoucherSettings settings, int hid, CancellationToken ct = default);

    /// <summary>LoadCity: the despatch city list.</summary>
    Task<IReadOnlyList<LookupItem>> CitiesAsync(CancellationToken ct = default);

    /// <summary>The PIN codes the e-way bill distance runs between: the company's, the party's and the ship to's ("" when none).</summary>
    Task<(string Company, string Party, string ShipTo)> PinsAsync(int partyId, int shipToId, CancellationToken ct = default);
}

public sealed class EDocumentRepository(ICompanyConnectionFactory connections) : IEDocumentRepository
{
    public async Task<VoucherEDocState> StateAsync(int voucherType, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // getEinvoiceEwayview(vouchertype, "fl_gstvouchertype", "fvouchertype"), then fl_gstconfiguration row 1.
        var mapped = (await conn.QueryAsync<string>(new CommandDefinition(
            "SELECT LTRIM(RTRIM(ISNULL(fbusinesstype, ''))) FROM fl_gstvouchertype WHERE fvouchertype = @T", new { T = voucherType }, cancellationToken: ct))).AsList();
        if (mapped.Count == 0)
            return VoucherEDocState.None;
        var config = await conn.QueryFirstOrDefaultAsync<(string? EWay, string? EInvoice)>(new CommandDefinition(
            "SELECT CAST(fcol2 AS varchar(10)), CAST(fcol3 AS varchar(10)) FROM fl_gstconfiguration WHERE fmasterid = 1", cancellationToken: ct));
        if (config == default)
            return VoucherEDocState.None;
        return new VoucherEDocState(config.EWay?.Trim() == "1", config.EInvoice?.Trim() == "1", mapped.Contains("EXP"));
    }

    public async Task<VoucherEDocInput> LoadAsync(int hid, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        using var grid = await conn.QueryMultipleAsync(new CommandDefinition(
            "SELECT * FROM fl_ewaybill WHERE fewayid = @Id; SELECT * FROM fl_einvoice WHERE feinvid = @Id; SELECT * FROM fl_eexport WHERE fexpid = @Id",
            new { Id = hid }, cancellationToken: ct));
        var w = (IDictionary<string, object?>?)(await grid.ReadAsync()).FirstOrDefault();
        var i = (IDictionary<string, object?>?)(await grid.ReadAsync()).FirstOrDefault();
        var x = (IDictionary<string, object?>?)(await grid.ReadAsync()).FirstOrDefault();
        var e = new VoucherEDocInput();
        if (w is not null)
        {
            e.TransportMode = Int(w, "ftransport_mode"); e.ETransType = Int(w, "feTransType"); e.SupplyType = Int(w, "fsupplytype");
            e.SubSupplyType = Int(w, "fsub_supply_type"); e.DocType = Int(w, "fdoctype"); e.EwbCancelReason = Int(w, "fewbcancelreason");
            e.Distance = Num(w, "fdistance"); e.RemainingDistance = Num(w, "fremaingdistance");
            e.TransporterName = Text(w, "ftransporter_name"); e.TransporterId = Text(w, "ftransporter_id"); e.TransDocNo = Text(w, "ftrans_doc_no");
            e.VehicleNo = Text(w, "fvehicle_no"); e.TripSheetNo = Text(w, "ftripsheetno"); e.EwbNo = Text(w, "fewb_no");
            e.EwbValidUpto = Text(w, "fewb_valid_till"); e.EwbGenDate = Text(w, "fewb_gendt");
            e.TransDocDate = Date(w, "ftrans_doc_date"); e.EwbCancelDate = Text(w, "fewbcanceldt"); e.EwbRejectDate = Text(w, "fewbrejectdt");
            e.TripSheetDate = Text(w, "ftripsheetdate");
        }
        if (i is not null)
        {
            e.TransactionType = Int(i, "fTransactionType"); e.EInvoiceReason = Int(i, "feinvoicereason");
            e.DespatchCity = Int(i, "fdespatchcity"); e.DespatchState = Int(i, "fdespatchstate");
            e.Irn = Text(i, "firn"); e.AckNo = Text(i, "fack_no"); e.AckDate = Text(i, "fack_dt"); e.SignedQrCode = Text(i, "fsigned_qr_code");
            e.QrCode = Text(i, "fqr_code"); e.DespatchName = Text(i, "fdespatchname"); e.DespatchAddress1 = Text(i, "fdespatchaddress1");
            e.DespatchAddress2 = Text(i, "fdespatchaddress2"); e.DespatchPin = Text(i, "fdespatchpin"); e.EInvoiceCancelDate = Text(i, "feinvoicecanceldt");
        }
        if (x is not null)
        {
            e.ClaimRefund = Int(x, "fclaimrefund"); e.ExportType = Int(x, "fexporttype"); e.PortCode = Text(x, "fportcode");
            e.ShippingBillNo = Text(x, "fshippingbillno"); e.PortOfLoading = Text(x, "fportofloading"); e.Destination = Text(x, "fdestination");
            e.ModeOfShipment = Text(x, "fmodeofshipment"); e.ShippingBillDate = Date(x, "fshippingbilldate").ToString(EDocOptions.DateFormat, CultureInfo.InvariantCulture);
        }
        return e;
    }

    public Task SetEInvoiceCancelDateAsync(int hid, string cancelDate, CancellationToken ct = default) =>
        SetTextAsync("UPDATE fl_einvoice SET feinvoicecanceldt = @d WHERE feinvid = @hid", hid, cancelDate, ct);

    public Task SetEwayBillCancelDateAsync(int hid, string cancelDate, CancellationToken ct = default) =>
        SetTextAsync("UPDATE dbo.fl_ewaybill SET fewbcanceldt = @d WHERE fewayid = @hid", hid, cancelDate, ct);

    /// <summary>One varchar(50) column of a voucher's row.</summary>
    private async Task SetTextAsync(string sql, int hid, string value, CancellationToken ct)
    {
        var text = S(value);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(sql, new { hid, d = text.Length > 50 ? text[..50] : text }, cancellationToken: ct));
    }

    public async Task SaveAsync(int hid, VoucherEDocState state, VoucherEDocInput e, DateTime now, CancellationToken ct = default)
    {
        // ICommonFunctions.changeDate: the picker's value ("yyyy-MM-dd HH:mm:ss.fff"). A picker holds the date chosen at the
        // time of day the form was opened.
        string Full(DateTime date) => date.Date.Add(now.TimeOfDay).ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        // The disabled pickers (EWB generation date, Ack date) keep what they show: the generated / stored value, else now.
        string Shown(string? stored) => string.IsNullOrWhiteSpace(stored) ? now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) : stored.Trim();
        // The E_Way Bill's cancel / reject / trip sheet dates are text boxes: stored as typed (empty when not typed), within
        // the varchar(50) columns. The E-Invoice cancel date is read-only: the portal's date of the IRN's cancellation.
        static string Typed(string? text) { var t = S(text); return t.Length > 50 ? t[..50] : t; }
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        if (state.EWayBill)
            await conn.ExecuteAsync(new CommandDefinition("""
                IF EXISTS (SELECT 1 FROM dbo.fl_ewaybill WHERE fewayid = @fewayid)
                    UPDATE dbo.fl_ewaybill SET ftransport_mode = @ftransport_mode, feTransType = @feTransType, fdistance = @fdistance, ftransporter_id = @ftransporter_id,
                        ftrans_doc_no = @ftrans_doc_no, ftrans_doc_date = @ftrans_doc_date, fvehicle_no = @fvehicle_no, fsupplytype = @fsupplytype,
                        fsub_supply_type = @fsub_supply_type, fdoctype = @fdoctype, fewbcancelreason = @fewbcancelreason, fewb_no = @fewb_no, fewb_gendt = @fewb_gendt,
                        fewb_valid_till = @fewb_valid_till, fewbcanceldt = @fewbcanceldt, fewbrejectdt = @fewbrejectdt, fewb_status = '', fremaingdistance = @fremaingdistance,
                        ftripsheetno = @ftripsheetno, ftripsheetdate = @ftripsheetdate, fcol1 = 0, fcol2 = 0, fcol3 = 0, fcol4 = 0, fcol5 = 0, fcol6 = '', fcol7 = '',
                        fcol8 = '', fcol9 = '', fcol10 = '', fcol11 = 0, fcol12 = 0, fcol13 = 0, fcol14 = 0, fcol15 = 0, ftransporter_name = @ftransporter_name
                    WHERE fewayid = @fewayid
                ELSE
                    INSERT INTO dbo.fl_ewaybill (fewayid, ftransport_mode, feTransType, fdistance, ftransporter_id, ftrans_doc_no, ftrans_doc_date, fvehicle_no, fsupplytype,
                        fsub_supply_type, fdoctype, fewbcancelreason, fewb_no, fewb_gendt, fewb_valid_till, fewbcanceldt, fewbrejectdt, fewb_status, fremaingdistance,
                        ftripsheetno, ftripsheetdate, fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15, ftransporter_name)
                    VALUES (@fewayid, @ftransport_mode, @feTransType, @fdistance, @ftransporter_id, @ftrans_doc_no, @ftrans_doc_date, @fvehicle_no, @fsupplytype,
                        @fsub_supply_type, @fdoctype, @fewbcancelreason, @fewb_no, @fewb_gendt, @fewb_valid_till, @fewbcanceldt, @fewbrejectdt, '', @fremaingdistance,
                        @ftripsheetno, @ftripsheetdate, 0, 0, 0, 0, 0, '', '', '', '', '', 0, 0, 0, 0, 0, @ftransporter_name)
                """, new
            {
                fewayid = hid, ftransport_mode = EDocOptions.Valid(e.TransportMode, EDocOptions.TransportModes), feTransType = EDocOptions.Valid(e.ETransType, EDocOptions.ETransTypes),
                fdistance = e.Distance, ftransporter_id = S(e.TransporterId), ftrans_doc_no = S(e.TransDocNo), ftrans_doc_date = Full(e.TransDocDate), fvehicle_no = S(e.VehicleNo).ToUpperInvariant(),
                fsupplytype = EDocOptions.Valid(e.SupplyType, EDocOptions.SupplyTypes), fsub_supply_type = EDocOptions.Valid(e.SubSupplyType, EDocOptions.SubSupplyTypes),
                fdoctype = EDocOptions.Valid(e.DocType, EDocOptions.DocTypes), fewbcancelreason = EDocOptions.Valid(e.EwbCancelReason, EDocOptions.EwbCancelReasons),
                fewb_no = S(e.EwbNo), fewb_gendt = Shown(e.EwbGenDate), fewb_valid_till = S(e.EwbValidUpto), fewbcanceldt = Typed(e.EwbCancelDate),
                fewbrejectdt = Typed(e.EwbRejectDate), fremaingdistance = e.RemainingDistance, ftripsheetno = S(e.TripSheetNo), ftripsheetdate = Typed(e.TripSheetDate),
                ftransporter_name = S(e.TransporterName)
            }, cancellationToken: ct));
        if (state.EInvoice)
            await conn.ExecuteAsync(new CommandDefinition("""
                IF EXISTS (SELECT 1 FROM fl_einvoice WHERE feinvid = @feinvid)
                    UPDATE fl_einvoice SET fTransactionType = @fTransactionType, firn = @firn, fack_no = @fackNo, fack_dt = @fackDt, fsigned_qr_code = @fsignedQrCode,
                        feinvoicecanceldt = @feinvoicecanceldt, feinvoicereason = @feinvoicereason, fdespatchname = @fdespatchname, fdespatchaddress1 = @fdespatchaddress1,
                        fdespatchaddress2 = @fdespatchaddress2, fdespatchcity = @fdespatchcity, fdespatchpin = @fdespatchpin, fdespatchstate = @fdespatchstate, fqr_code = @fqr_code
                    WHERE feinvid = @feinvid
                ELSE
                    INSERT INTO fl_einvoice (feinvid, fTransactionType, firn, fack_no, fack_dt, fsigned_qr_code, feinvoicecanceldt, feinvoicereason, fdespatchname,
                        fdespatchaddress1, fdespatchaddress2, fdespatchcity, fdespatchpin, fdespatchstate, fqr_code, fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8,
                        fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15)
                    VALUES (@feinvid, @fTransactionType, @firn, @fackNo, @fackDt, @fsignedQrCode, @feinvoicecanceldt, @feinvoicereason, @fdespatchname, @fdespatchaddress1,
                        @fdespatchaddress2, @fdespatchcity, @fdespatchpin, @fdespatchstate, @fqr_code, 0, 0, 0, 0, 0, '', '', '', '', '', 0, 0, 0, 0, 0)
                """, new
            {
                feinvid = hid, fTransactionType = EDocOptions.Valid(e.TransactionType, EDocOptions.EInvoiceTransactionTypes), firn = S(e.Irn), fackNo = S(e.AckNo),
                fackDt = Shown(e.AckDate), fsignedQrCode = S(e.SignedQrCode), feinvoicecanceldt = Typed(e.EInvoiceCancelDate),
                feinvoicereason = EDocOptions.Valid(e.EInvoiceReason, EDocOptions.EInvoiceReasons), fdespatchname = S(e.DespatchName),
                fdespatchaddress1 = S(e.DespatchAddress1), fdespatchaddress2 = S(e.DespatchAddress2), fdespatchcity = e.DespatchCity, fdespatchpin = S(e.DespatchPin),
                fdespatchstate = e.DespatchState, fqr_code = S(e.QrCode)
            }, cancellationToken: ct));
        if (state.Export)
            await conn.ExecuteAsync(new CommandDefinition("""
                IF EXISTS (SELECT 1 FROM dbo.fl_eexport WHERE fexpid = @fexpid)
                    UPDATE dbo.fl_eexport SET fportcode = @fportcode, fshippingbillno = @fshippingbillno, fshippingbilldate = @fshippingbilldate, fportofloading = @fportofloading,
                        fdestination = @fdestination, fmodeofshipment = @fmodeofshipment, fclaimrefund = @fclaimrefund, fexporttype = @fexporttype, fcol1 = 0, fcol2 = 0,
                        fcol3 = 0, fcol4 = 0, fcol5 = 0, fcol6 = '', fcol7 = '', fcol8 = '', fcol9 = '', fcol10 = '', fcol11 = 0, fcol12 = 0, fcol13 = 0, fcol14 = 0, fcol15 = 0
                    WHERE fexpid = @fexpid
                ELSE
                    INSERT INTO dbo.fl_eexport (fexpid, fportcode, fshippingbillno, fshippingbilldate, fportofloading, fdestination, fmodeofshipment, fclaimrefund, fexporttype,
                        fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15)
                    VALUES (@fexpid, @fportcode, @fshippingbillno, @fshippingbilldate, @fportofloading, @fdestination, @fmodeofshipment, @fclaimrefund, @fexporttype,
                        0, 0, 0, 0, 0, '', '', '', '', '', 0, 0, 0, 0, 0)
                """, new
            {
                fexpid = hid, fportcode = S(e.PortCode), fshippingbillno = S(e.ShippingBillNo), fshippingbilldate = EDocOptions.TryDate(e.ShippingBillDate, out var shippingBillDate) ? shippingBillDate.Date : now.Date,
                fportofloading = S(e.PortOfLoading), fdestination = S(e.Destination), fmodeofshipment = S(e.ModeOfShipment),
                fclaimrefund = EDocOptions.Valid(e.ClaimRefund, EDocOptions.ClaimRefund), fexporttype = EDocOptions.Valid(e.ExportType, EDocOptions.ExportTypes)
            }, cancellationToken: ct));
    }

    public async Task<EDocSource?> SourceAsync(VoucherDefinition type, VoucherSettings settings, int hid, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var header = await conn.QueryFirstOrDefaultAsync<(string Vno, DateTime Date, int Party, int ShipTo, double RoundOff)>(new CommandDefinition("""
            SELECT h.vno, d.fdate, CASE WHEN @PartyIsDebit = 1 THEN d.fdebitacc ELSE d.fcreditacc END, ISNULL(d.fshipto, 0),
                   ISNULL((SELECT f.fscreenvalue15 FROM fl_screenfooter f WHERE f.fscreenid = h.hid), 0)
            FROM fl_header h JOIN fl_data d ON d.fhid = h.hid AND d.ffirstrowflag = 0
            WHERE h.hid = @Id AND h.vind = @V
            """, new { Id = hid, V = type.Index, PartyIsDebit = type.PartyIsDebit ? 1 : 0 }, cancellationToken: ct));
        if (header.Vno is null)
            return null;

        // GetEwayEinvMasterDetails: the company, the customer (with its country code) and the ship to.
        static string T(object? v) => Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? "";
        var company = await conn.QueryFirstOrDefaultAsync(new CommandDefinition("""
            SELECT fgstin, fname, fcompanyaddress, (SELECT fl_city.fname FROM fl_city WHERE fl_city.fmasterid = fl_companydetails.fcity) AS fcity, fpin, fstate
            FROM fl_companydetails
            """, cancellationToken: ct));
        var buyer = await conn.QueryFirstOrDefaultAsync(new CommandDefinition("""
            SELECT fGSTIN, fname, faddress, (SELECT fl_city.fname FROM fl_city WHERE fl_city.fmasterid = fl_customermaster.fcity) AS fcity, fpincode, fstate,
                   (SELECT fcode FROM fl_country WHERE fmasterid IN (fl_customermaster.fcountry)) AS fcountry
            FROM fl_customermaster WHERE fmasterid = @Id
            """, new { Id = header.Party }, cancellationToken: ct));
        var shipTo = header.ShipTo <= 0 ? null : await conn.QueryFirstOrDefaultAsync(new CommandDefinition("""
            SELECT fGSTIN, fname, faddress, (SELECT fl_city.fname FROM fl_city WHERE fl_city.fmasterid = fl_shiptomaster.fcity) AS fcity, fpincode, fstate
            FROM fl_shiptomaster WHERE fmasterid = @Id
            """, new { Id = header.ShipTo }, cancellationToken: ct));
        EDocParty? Party(dynamic? r, bool company = false) => r is null ? null : company
            ? new EDocParty(T(r.fgstin), T(r.fname), T(r.fcompanyaddress), T(r.fcity), T(r.fpin), T(r.fstate))
            : new EDocParty(T(r.fGSTIN), T(r.fname), T(r.faddress), T(r.fcity), T(r.fpincode), T(r.fstate), ((IDictionary<string, object?>)r).TryGetValue("fcountry", out var c) ? T(c) : "");

        // The lines (frm_salinv save loop): tax and discount amounts count only where their column is added to the net.
        bool Net(string db) => settings.Columns.Any(c => c.AddToNet && string.Equals(c.DbName, db, StringComparison.OrdinalIgnoreCase));
        var rows = await conn.QueryAsync(new CommandDefinition($"""
            SELECT d.fqty, d.frate, d.fgross, d.fprodtype, ISNULL(p.fHSNCode, '') AS hsn, ISNULL(u.fname, '') AS unit,
                   CAST(ISNULL(e.fextra1, '') AS nvarchar(max)) AS descr, ISNULL(s.fdisval, 0) AS fdisval, ISNULL(s.ftaxableval, 0) AS ftaxableval,
                   ISNULL(s.fcgstper, 0) AS fcgstper, ISNULL(s.fsgstper, 0) AS fsgstper, ISNULL(s.figstper, 0) AS figstper,
                   ISNULL(s.fcgstval, 0) AS fcgstval, ISNULL(s.fsgstval, 0) AS fsgstval, ISNULL(s.figstval, 0) AS figstval
            FROM fl_data d
            LEFT JOIN fl_screendata s ON s.fscreenid = d.fbid
            LEFT JOIN {type.ExtraBodyTable} e ON e.feid = d.fbid
            LEFT JOIN fl_productmaster p ON p.fmasterid = d.fprodid
            LEFT JOIN fl_unitsmaster u ON u.fmasterid = d.funit
            WHERE d.fhid = @Id AND d.fvchindex = @V AND d.ffirstrowflag <> 2 AND d.fsuspendflg <> 2
            ORDER BY d.fseqid
            """, new { Id = hid, V = type.Index }, cancellationToken: ct));
        double D(dynamic r, string c) => ((IDictionary<string, object?>)r)[c] is { } v and not DBNull ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;
        var items = new List<EDocItem>();
        foreach (var r in rows)
        {
            var cgst = Net("fcgstval") ? D(r, "fcgstval") : 0;
            var sgst = Net("fsgstval") ? D(r, "fsgstval") : 0;
            var igst = Net("figstval") ? D(r, "figstval") : 0;
            items.Add(new EDocItem(T(r.descr), (int)D(r, "fprodtype") == 5, T(r.hsn), D(r, "fqty"), T(r.unit), D(r, "frate"), D(r, "fgross"),
                Net("fdisval") ? Math.Round(Math.Abs(D(r, "fdisval")), 2) : 0, D(r, "ftaxableval"),
                D(r, "fcgstper") + D(r, "fsgstper") + D(r, "figstper"), cgst, sgst, igst));
        }
        return new EDocSource(header.Vno.Trim(), header.Date, header.RoundOff, Party(company, true) ?? new EDocParty("", "", "", "", "", ""), Party(buyer), Party(shipTo), items);
    }

    public async Task<IReadOnlyList<LookupItem>> CitiesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT fmasterid AS Id, LTRIM(RTRIM(fname)) AS Name FROM fl_city WHERE fmasterid > 0 ORDER BY fname", cancellationToken: ct))).AsList();
    }

    public async Task<(string Company, string Party, string ShipTo)> PinsAsync(int partyId, int shipToId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var pins = await conn.QueryFirstAsync<(string? Company, string? Party, string? ShipTo)>(new CommandDefinition("""
            SELECT (SELECT TOP 1 CAST(fpin AS nvarchar(20)) FROM fl_companydetails),
                   (SELECT CAST(fpincode AS nvarchar(20)) FROM fl_customermaster WHERE fmasterid = @Party),
                   (SELECT CAST(fpincode AS nvarchar(20)) FROM fl_shiptomaster WHERE fmasterid = @ShipTo)
            """, new { Party = partyId, ShipTo = shipToId }, cancellationToken: ct));
        return (S(pins.Company), S(pins.Party), S(pins.ShipTo));
    }

    private static string S(string? v) => v?.Trim() ?? "";
    private static int Int(IDictionary<string, object?> r, string c) => r.TryGetValue(c, out var v) && v is not null and not DBNull ? Convert.ToInt32(v, CultureInfo.InvariantCulture) : 0;
    private static double Num(IDictionary<string, object?> r, string c) => r.TryGetValue(c, out var v) && v is not null and not DBNull ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;
    private static string Text(IDictionary<string, object?> r, string c) => r.TryGetValue(c, out var v) && v is not null and not DBNull ? Convert.ToString(v, CultureInfo.InvariantCulture)!.Trim() : "";

    /// <summary>A stored date (a date column, or text the desktop wrote as yyyy-MM-dd HH:mm:ss / dd-MM-yyyy …); today when unreadable.</summary>
    private static DateTime Date(IDictionary<string, object?> r, string c)
    {
        if (!r.TryGetValue(c, out var v) || v is null or DBNull)
            return DateTime.Today;
        if (v is DateTime d)
            return d.Date;
        var text = Convert.ToString(v, CultureInfo.InvariantCulture)!.Trim();
        string[] formats = ["yyyy-MM-dd HH:mm:ss.fff", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd", "dd-MM-yyyy HH:mm:ss", "dd/MM/yyyy HH:mm:ss", "dd-MM-yyyy", "dd/MM/yyyy"];
        return DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed.Date : DateTime.Today;
    }
}
