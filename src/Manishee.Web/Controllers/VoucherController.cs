using Manishee.Data.Vouchers;
using Manishee.Domain.Common;
using Manishee.Domain.Vouchers;
using Manishee.Services.Vouchers;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class VoucherIndexViewModel
{
    public required VoucherDefinition Type { get; init; }
    public required VoucherPage Page { get; init; }
    public required IReadOnlyList<FinancialYear> Years { get; init; }
    public required int Year { get; init; }
    public required int CurrentYear { get; init; }
    public required VoucherRights Rights { get; init; }
    public string? Search { get; init; }
}

/// <summary>A voucher's label sheet (frm_BrQr), or why it cannot be printed.</summary>
public sealed class VoucherBarcodeViewModel
{
    public required VoucherDefinition Type { get; init; }
    public required int Id { get; init; }
    public required string Number { get; init; }
    public Manishee.Services.Settings.BarcodeSheet? Sheet { get; init; }
    public string? Error { get; init; }
}

public sealed class VoucherFormViewModel
{
    public required VoucherDefinition Type { get; init; }
    public required VoucherInput Input { get; init; }
    public required VoucherSettings Settings { get; init; }
    public required VoucherFormData Form { get; init; }
    public required VoucherRights Rights { get; init; }
    public VoucherStatus Status { get; init; }
    public string? NextNumber { get; init; }

    /// <summary>Ship-to records of the selected party (Add Shipping); refreshed by the script when the party changes.</summary>
    public IReadOnlyList<Manishee.Domain.Masters.LookupItem> ShipTos { get; init; } = [];

    /// <summary>Attachment slots of the voucher being edited that hold a picture.</summary>
    public IReadOnlyList<int> StoredAttachments { get; init; } = [];

    /// <summary>Values of the Combobox custom fields, by slot (fl_customcomboboxvoucher).</summary>
    /// <summary>Values of the Combobox grid columns, by the column's settings number (fl_customdgvcomboboxvoucher).</summary>
    public IReadOnlyDictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>> GridOptions { get; init; } =
        new Dictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>>();

    public IReadOnlyDictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>> CustomOptions { get; init; } =
        new Dictionary<int, IReadOnlyList<Manishee.Domain.Masters.LookupItem>>();
    public bool IsEdit => Input.Id > 0;

    /// <summary>Inventory Settings "Enable Serial No" applies to this voucher: each product line takes its serial numbers.</summary>
    public bool SerialTracking { get; init; }

    /// <summary>
    /// The Link button's tabs (frm_salinv btn_link → frm_pending): the supply chain flows into this voucher type that
    /// Supply Chain Settings enables; none = no Link button.
    /// </summary>
    public IReadOnlyList<VoucherLinkTab> LinkTabs { get; init; } = [];

    /// <summary>The E_Way Bill / E-Invoice / Export tabs this voucher type shows (GST › Voucher Type, GST Configuration).</summary>
    public Manishee.Domain.Gst.VoucherEDocState EDocState { get; init; } = Manishee.Domain.Gst.VoucherEDocState.None;

    /// <summary>The E-Invoice tab's despatch city list (LoadCity), when the tab is shown.</summary>
    public IReadOnlyList<Manishee.Domain.Masters.LookupItem> Cities { get; init; } = [];

    /// <summary>Visible columns the user types per line besides qty/rate (discount %, packing %, …); tax rates come from the tax.</summary>
    public IReadOnlyList<VoucherColumn> EntryColumns => Settings.Columns
        .Where(c => c.Visible && c.AmountColumn is not null && c.DbName is not ("fcgstper" or "fsgstper" or "figstper" or "fcessper"))
        .ToList();
}

/// <summary>
/// frm_printsettings_choose for a saved voucher: its type's active layouts (the default first), Printer, and WhatsApp / Email
/// when the type's WhatsApp / Email Print Settings row is active, with the party's country code, mobile and email to send
/// to; plus how often it went out each way (frm_salinv lbl_whatsapp).
/// </summary>
public sealed record VoucherPrintChoice(int VoucherId, IReadOnlyList<Manishee.Web.Printing.PrintLayoutInfo> Layouts, bool WhatsApp, bool Email,
    Manishee.Data.Vouchers.PartyContact? Contact, int WhatsAppCount, int EmailCount)
{
    /// <summary>One layout and no sender: the desktop prints straight away (btn_save.PerformClick), no dialog.</summary>
    public bool Direct => !WhatsApp && !Email && Layouts.Count == 1;

    /// <summary>The layout selected when the dialog opens: the default one (fsdef 1), else none (cmb.SelectedIndex = -1).</summary>
    public int SelectedLayout => Layouts.FirstOrDefault(l => l.IsDefault)?.Id ?? 0;
}

/// <summary>One extra field box (Views/Shared/_VoucherExtraField.cshtml).</summary>
/// <param name="Name">The posted name; null in a "+ line" template, which carries <paramref name="DataName"/> instead.</param>
/// <param name="Compact">In a grid row: one line high (a Multiline Text opens when clicked).</param>
public sealed record ExtraFieldCell(GridColumn Column, string? Name, string? DataName, string? Value,
    IReadOnlyList<Manishee.Domain.Masters.LookupItem> Options, bool Compact = false, string? Id = null, string? Css = null);

/// <summary>Voucher screens (register, view, create/edit/suspend/delete); one subclass per voucher type.</summary>
/// <summary>One line of the box shown after a save with the E_Way Bill / E-Invoice tabs on (_SaveResultDialog).</summary>
public sealed record SaveResultLine(bool Ok, string Text);

public abstract class VoucherController(IVoucherViewService vouchers, IVoucherWriteService writer) : Controller
{
    private Manishee.Web.Printing.VoucherPrinter Printer => HttpContext.RequestServices.GetRequiredService<Manishee.Web.Printing.VoucherPrinter>();
    private Manishee.Services.Settings.IBarcodeSettingsService Barcodes => HttpContext.RequestServices.GetRequiredService<Manishee.Services.Settings.IBarcodeSettingsService>();

    /// <summary>
    /// The voucher's Barcode button (frm_salinv btn_barcode_Click → frm_BrQr): its product labels on a page to print, with
    /// its type's layout from Barcode Settings (<paramref name="layout"/>: another of them). Needs the "print" right.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Barcode(int id, int layout, CancellationToken ct)
    {
        var result = await Barcodes.SheetAsync(Type, id, layout, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        ViewData["Title"] = $"Barcode - {Type.Title}";
        var number = (await vouchers.GetAsync(Type, id, ct)) is { Succeeded: true } v ? v.Value!.Header.Number : "";
        return View("VoucherBarcode", new VoucherBarcodeViewModel { Type = Type, Id = id, Number = number, Sheet = result.Value, Error = result.Error });
    }

    protected abstract VoucherDefinition Type { get; }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, int page = 1, int size = VoucherViewService.PageSize, CancellationToken ct = default)
    {
        if (!vouchers.CanView(Type))
            return Forbid();
        // The financial year selected in the header is the key: the register lists that year only.
        var (years, current) = await vouchers.YearsAsync(ct);
        var selected = current;
        ViewData["Title"] = Type.Title;
        ViewData["WideLayout"] = true;  // full screen width, as the dashboard and voucher entry
        return View("VoucherIndex", new VoucherIndexViewModel
        {
            Type = Type, Years = years, Year = selected, CurrentYear = current, Search = q, Rights = writer.Rights(Type),
            Page = await vouchers.ListAsync(Type, selected, q, page, size, ct)
        });
    }

    /// <summary>
    /// Where the voucher was opened from when that was not the register (a report row, double-clicked): Cancel and a
    /// successful Update go back there. Local addresses only.
    /// </summary>
    private string? ReturnUrl(string? returnUrl)
    {
        var url = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        ViewData["ReturnUrl"] = url;
        return url;
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct, string? returnUrl = null)
    {
        if (!vouchers.CanView(Type))
            return Forbid();
        ReturnUrl(returnUrl);
        var result = await vouchers.GetAsync(Type, id, ct);
        if (!result.Succeeded)
            return NotFound();
        ViewData["Title"] = $"{Type.Title} {result.Value!.Header.Number}";
        ViewData["Rights"] = writer.Rights(Type);
        ViewData["PrintChoice"] = await PrintChoiceAsync(id, ct);
        if ((await EDocs.StateAsync(Type, ct)) is { Any: true } eDocState)
        {
            ViewData["EDocState"] = eDocState;
            ViewData["EDoc"] = await EDocRows.LoadAsync(id, ct);
        }
        ViewData["Attachments"] = await writer.AttachmentSlotsAsync(id, ct);
        return View("VoucherDetails", result.Value);
    }

    /// <param name="user">Allow User ("A"): the number is typed (needs the "allowusercontrol" right).</param>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct, bool user = false)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add)
            return Forbid();
        if (await NeedsSetupAsync(ct) is { } setup)
            return setup;
        var input = await writer.NewAsync(Type, ct);
        if (user && rights.AllowUserControl)
        {
            // btn_allowuser_Click: the number box is cleared and opened for typing.
            input.UserNumber = true;
            input.Number = null;
            input.SuggestedNumber = null;
        }
        return await FormAsync(input, VoucherStatus.Approved, ct);
    }

    [HttpPost]
    [RequestSizeLimit(AttachmentRequestLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = AttachmentRequestLimit)]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] VoucherInput input, string? submit, CancellationToken ct)
    {
        input.Id = 0;
        if (await NeedsSetupAsync(ct) is { } setup)
            return setup;
        return await SaveAsync(input, submit, VoucherStatus.Approved, ct);
    }

    /// <summary>
    /// frm_salinv load: a voucher type whose grid was never set up (fdgvcount empty) opens Transaction Settings first; the
    /// desktop closes the voucher when that is cancelled. Here: to its Voucher Settings tab, or back with a message.
    /// </summary>
    private async Task<IActionResult?> NeedsSetupAsync(CancellationToken ct)
    {
        if ((await writer.SettingsAsync(Type, ct)).Value("fdgvcount").Length > 0)
            return null;
        var user = HttpContext.RequestServices.GetRequiredService<Manishee.Services.Security.ICurrentUser>();
        if (user.HasRight("Transaction Settings", "view"))
        {
            TempData["Error"] = $"Set up the {Type.Title} voucher first: choose its columns and click Update.";
            return RedirectToAction("Index", "TransactionSettings", new { type = Type.Index, tab = "voucher" });
        }
        TempData["Error"] = $"{Type.Title} is not set up yet (Admin › Transaction Settings). Ask the administrator.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Five pictures of up to 5 MB plus the form.</summary>
    private const long AttachmentRequestLimit = 30L * 1024 * 1024;

    /// <summary>
    /// A voucher's attachment picture (Attachment tab: shown, zoomed or downloaded as on the desktop). Needs the type's
    /// view right; 404 when the slot holds no picture.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Attachment(int id, int slot, bool download, CancellationToken ct)
    {
        if (!vouchers.CanView(Type))
            return Forbid();
        var image = await writer.AttachmentAsync(id, slot, ct);
        if (image is null || Manishee.Data.Companies.CompanyLogoRepository.ContentType(image) is not { } contentType)
            return NotFound();
        var label = (await writer.SettingsAsync(Type, ct)).Attachments.FirstOrDefault(a => a.Slot == slot)?.Label ?? $"attachment{slot}";
        var extension = contentType switch { "image/png" => ".png", "image/gif" => ".gif", "image/bmp" => ".bmp", _ => ".jpg" };
        Response.Headers.CacheControl = "private, no-cache";
        return download
            ? File(image, contentType, $"{Type.Title} {id} {label}{extension}".Replace(' ', '-'))
            : File(image, contentType);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct, string? returnUrl = null)
    {
        var rights = writer.Rights(Type);
        if (!rights.Edit && !rights.View)
            return Forbid();
        var stored = await writer.LoadAsync(Type, id, ct);
        if (!stored.Succeeded)
            return NotFound();
        var back = ReturnUrl(returnUrl);
        if (!rights.Edit)
            return RedirectToAction(nameof(Details), new { id, returnUrl = back });
        // Geteinvoiceandewaybilldata: the E_Way Bill / E-Invoice / Export tabs as saved.
        if ((await EDocs.StateAsync(Type, ct)).Any)
            stored.Value!.Input.EDoc = await EDocRows.LoadAsync(id, ct);
        return await FormAsync(stored.Value!.Input, stored.Value.Status, ct);
    }

    private Manishee.Web.Gst.EDocumentProcessor EDocs => HttpContext.RequestServices.GetRequiredService<Manishee.Web.Gst.EDocumentProcessor>();
    private Manishee.Data.Gst.IEDocumentRepository EDocRows => HttpContext.RequestServices.GetRequiredService<Manishee.Data.Gst.IEDocumentRepository>();

    [HttpPost]
    [RequestSizeLimit(AttachmentRequestLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = AttachmentRequestLimit)]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Input")] VoucherInput input, string? submit, CancellationToken ct, string? returnUrl = null)
    {
        input.Id = id;
        var stored = await writer.LoadAsync(Type, id, ct);
        if (!stored.Succeeded)
            return NotFound();
        return await SaveAsync(input, submit, stored.Value!.Status, ct, ReturnUrl(returnUrl));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct, string? returnUrl = null)
    {
        if (!writer.Rights(Type).Delete)
            return Forbid();
        ReturnUrl(returnUrl);
        var result = await vouchers.GetAsync(Type, id, ct);
        if (!result.Succeeded)
            return NotFound();
        var v = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = Type.Title,
            Id = id,
            Name = v.Header.Number,
            Details =
            [
                ("Date", v.Header.Date.ToString("dd-MM-yyyy")),
                Type.StockOnly || Type.Kind == VoucherKind.Journal ? (Type.OrderNoLabel, v.Header.CustomerOrderNo)
                    : (Type.PartyLabel, Type.PartyIsDebit ? v.Header.DebitAccount : v.Header.CreditAccount),
                Type.Kind == VoucherKind.Journal ? ("Amount", v.Money(Math.Max(v.JournalDebit, v.JournalCredit))) : ("Net amount", v.Money(v.Net))
            ]
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct, string? returnUrl = null)
    {
        var back = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        var result = await writer.DeleteAsync(Type, id, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
        {
            TempData["Success"] = "Deleted Successfully";
            // Deleted from a report: back to it (without the voucher); otherwise the register.
            return back is not null ? LocalRedirect(back) : RedirectToAction(nameof(Index));
        }
        TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id, returnUrl = back });
    }

    /// <summary>Units (with conversion), default tax and print name of a product, for the line editor.</summary>
    [HttpGet]
    public async Task<IActionResult> Product(int id, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        var p = await writer.ProductAsync(id, ct);
        return p is null ? NotFound() : Json(new { p.Id, p.Name, p.PrintName, p.TaxId, units = p.Units.Select(u => new { id = u.UnitId, name = u.Name, conversion = u.Conversion }) });
    }

    /// <summary>
    /// The preload columns' values for a product on a line (frm_salinv: ActivateDgvForPreload when the product is picked):
    /// [{ column, value (null = empty), always }].
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Preload(int product, DateTime? date, int party, int costCenter, int priceBook, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        var values = await writer.PreloadAsync(Type, product, (date ?? DateTime.Today).Date, party, costCenter, priceBook, ct);
        return Json(values.Select(v => new { column = v.Column, value = v.Value, always = v.Always }));
    }

    /// <summary>
    /// The voucher as PDF with one of the company's print layouts (desktop: Print > choose layout). Opens in the browser
    /// to print or save; requires the type's "print" right.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Print(int id, int layout, string? copy, string? format, CancellationToken ct)
    {
        if (!writer.Rights(Type).Print)
            return Forbid();
        var layouts = await Printer.LayoutsAsync(Type, ct);
        var chosen = layouts.FirstOrDefault(l => l.Id == layout) ?? layouts.FirstOrDefault();
        if (chosen is null)
            return NotFound($"No print layout is set up for {Type.Title} (Admin > Print Settings in the desktop app).");
        var settings = await writer.SettingsAsync(Type, ct);
        try
        {
            // No copy chosen: a layout with copy labels prints all three (Original, Duplicate, Triplicate).
            var parameters = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(copy))
                parameters[Manishee.Web.Printing.VoucherPrinter.CopyTypeParameter] = copy.Trim();
            var printed = await Printer.RenderAsync(Type, settings, id, chosen.Id, parameters, format ?? "pdf", ct);
            if (printed is null)
                return NotFound();
            var disposition = printed.ContentType == "application/pdf" ? "inline" : "attachment";
            Response.Headers.ContentDisposition = $"{disposition}; filename=\"{printed.FileName}\"";
            return File(printed.Content, printed.ContentType);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status500InternalServerError, title: "Print failed");
        }
    }

    private Manishee.Data.Vouchers.IVoucherPrintRepository PrintData => HttpContext.RequestServices.GetRequiredService<Manishee.Data.Vouchers.IVoucherPrintRepository>();
    private Manishee.Data.Settings.IAdminSettingsRepository Senders => HttpContext.RequestServices.GetRequiredService<Manishee.Data.Settings.IAdminSettingsRepository>();

    /// <summary>frm_printsettings_choose_Load (GetWhatsAppDetails / GetEmailPrintSettingsDetails of the type, factive "1").</summary>
    private async Task<(Manishee.Data.Settings.SenderSettings? WhatsApp, Manishee.Data.Settings.SenderSettings? Email)> ActiveSendersAsync(CancellationToken ct)
    {
        var whatsApp = (await Senders.SenderAsync(true, Type.Index, ct)).Own;
        var email = (await Senders.SenderAsync(false, Type.Index, ct)).Own;
        return (whatsApp is { Active: true } ? whatsApp : null, email is { Active: true } ? email : null);
    }

    private async Task<VoucherPrintChoice?> PrintChoiceAsync(int id, CancellationToken ct)
    {
        if (id <= 0 || !writer.Rights(Type).Print)
            return null;
        var layouts = await Printer.LayoutsAsync(Type, ct);
        if (layouts.Count == 0)
            return null;  // LoadFileName returns 0: the dialog closes, nothing to print
        var (whatsApp, email) = await ActiveSendersAsync(ct);
        // frm_salinv btn_print: GetCustomerWiseMobileEmail of the header party (cmb_customer; none on journal vouchers).
        var party = (await writer.LoadAsync(Type, id, ct)).Value?.Input.PartyId ?? 0;
        var contact = whatsApp is null && email is null ? null : await PrintData.PartyContactAsync(party, ct);
        var (whatsAppCount, emailCount) = await PrintData.SendCountsAsync(Type, id, ct);
        return new VoucherPrintChoice(id, layouts, whatsApp is not null, email is not null, contact, whatsAppCount, emailCount);
    }

    /// <summary>
    /// The Print dialog's WhatsApp / Email (frm_printsettings_choose btn_save → Report.btn_send_Click): the voucher with the
    /// chosen layout as PDF (the Original copy) sent to the number (country code + mobile) through the type's WhatsApp
    /// account, or by email from its Gmail account; each successful send counts on the voucher (faddition4 / faddition5).
    /// Answers { ok, message, whatsApp, email } (the counts). Needs the type's "print" right.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Send(int id, int layout, string? via, string? countryCode, string? mobile, string? email, CancellationToken ct)
    {
        if (!writer.Rights(Type).Print)
            return Forbid();
        IActionResult Fail(string message) => Json(new { ok = false, message });
        var byWhatsApp = string.Equals(via, "whatsapp", StringComparison.OrdinalIgnoreCase);
        if (!byWhatsApp && !string.Equals(via, "email", StringComparison.OrdinalIgnoreCase))
            return Fail("Choose WhatsApp or Email.");
        countryCode = countryCode?.Trim() ?? ""; mobile = mobile?.Trim() ?? ""; email = email?.Trim() ?? "";
        if (byWhatsApp && (countryCode.Length == 0 || mobile.Length == 0))
            return Fail("Please Enter Country Code and Mobile No");
        if (!byWhatsApp && email.Length == 0)
            return Fail("Please Enter EmailId");
        if (!byWhatsApp && !System.Net.Mail.MailAddress.TryCreate(email, out _))
            return Fail("Please enter a valid email address.");
        var layouts = await Printer.LayoutsAsync(Type, ct);
        if (layouts.All(l => l.Id != layout))
            return Fail("Choose a print layout.");
        var (whatsAppSender, emailSender) = await ActiveSendersAsync(ct);
        var sender = byWhatsApp ? whatsAppSender : emailSender;
        if (sender is null)
            return Fail($"{(byWhatsApp ? "WhatsApp" : "Email")} is not set up for {Type.Title} (Admin › {(byWhatsApp ? "WhatsApp" : "Email")} Print Settings).");
        var settings = await writer.SettingsAsync(Type, ct);
        Manishee.Web.Printing.SendDocument? doc;
        try
        {
            doc = await Printer.SendDocumentAsync(Type, settings, id, layout, DateTime.Now, ct);
        }
        catch (InvalidOperationException ex)
        {
            return Fail(ex.Message);
        }
        if (doc is null)
            return Fail("No Data Found");
        var outbox = HttpContext.RequestServices.GetRequiredService<Manishee.Web.Printing.VoucherSender>();
        var outcome = byWhatsApp
            ? await outbox.WhatsAppAsync(sender.First, sender.Second, countryCode + mobile, doc, ct)
            : await outbox.EmailAsync(sender.First, sender.Second, email, doc, ct);
        if (!outcome.Ok)
            return Fail($"Send Failed: {outcome.Error}");
        await PrintData.CountSendAsync(Type, id, byWhatsApp, ct);
        var (whatsAppCount, emailCount) = await PrintData.SendCountsAsync(Type, id, ct);
        return Json(new { ok = true, message = byWhatsApp ? "WhatsApp Send Successfully" : "Email Send Successfully", whatsApp = whatsAppCount, email = emailCount });
    }

    /// <summary>
    /// The serial number window of a stock-out line (frm_serialnotracking): the serials of the product in stock on the
    /// warehouse - [{ no, alias, voucherNo, date }]. <paramref name="id"/> is the voucher being edited (0 for a new one).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Serials(int product, int warehouse, int id, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        var list = await writer.SerialsInStockAsync(Type, product, warehouse, id, ct);
        return Json(list.Select(s => new { no = s.No, alias = s.Alias, voucherNo = s.VoucherNo, date = s.Date.ToString("dd-MM-yyyy") }));
    }

    /// <summary>
    /// The E_Way Bill tab's Distance (KM): the road distance from the company's PIN code to where the goods go, as the
    /// e-invoice's ship-to says by the transaction type (2 Bill to Shipto: the ship to; 3 Bill From Ship From: the typed
    /// despatch pin; otherwise the party). { km } or { error }.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Distance(int party, int shipTo, int transactionType, string? despatchPin, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        var pins = await EDocRows.PinsAsync(party, shipTo, ct);
        var (to, what) = transactionType switch
        {
            2 => (pins.ShipTo, "ship to"),
            Manishee.Domain.Gst.EDocOptions.BillFromShipFrom => (despatchPin?.Trim() ?? "", "despatch"),
            _ => (pins.Party, Type.PartyLabel.ToLowerInvariant())
        };
        if (!Manishee.Web.Gst.PinDistanceService.IsPin(pins.Company))
            return Json(new { error = "The company's PIN code is missing (Edit Company): type the distance." });
        if (!Manishee.Web.Gst.PinDistanceService.IsPin(to))
            return Json(new { error = $"The {what} PIN code is missing: type the distance." });
        var result = await HttpContext.RequestServices.GetRequiredService<Manishee.Web.Gst.PinDistanceService>().KmAsync(pins.Company, to, ct);
        return result.Km is { } km ? Json(new { km, from = pins.Company, to }) : Json(new { error = result.Error });
    }

    /// <summary>
    /// The Link window's list (frm_pending): the source lines of a flow with quantity still open -
    /// [{ link, status, voucherNo, date, dueDate, productId, product, quantity, rate, taxId, unitId, costCenter, warehouse,
    /// entries }], or { error } when the flow's rules need the party or the line's product first.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Links(int flow, int id, int party, int costCenter, int warehouse, int product, CancellationToken ct)
    {
        var result = await writer.PendingLinksAsync(Type, new VoucherLinkQuery(flow, id, party, costCenter, warehouse, product), ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (!result.Succeeded)
            return Json(new { error = result.Error });
        return Json(result.Value!.Select(p => new
        {
            link = p.Link, status = p.Status, voucherNo = p.VoucherNo, date = p.Date.ToString("dd-MM-yyyy"), dueDate = p.DueDate.ToString("dd-MM-yyyy"),
            productId = p.ProductId, product = p.Product, quantity = p.Quantity, rate = p.Rate, taxId = p.TaxId, unitId = p.UnitId,
            party = p.Party, costCenter = p.CostCenter, warehouse = p.Warehouse, entries = p.Entries
        }));
    }

    /// <summary>What picking a party fills in on the form (desktop: place of supply = the party's state).</summary>
    [HttpGet]
    public async Task<IActionResult> Party(int id, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        var p = await writer.PartyAsync(id, ct);
        if (p is null)
            return NotFound();
        var shipTos = await writer.ShipTosAsync(Type, id, ct);
        // frm_salinv picks the account's own payment terms (Loadpaymentterms: fl_customermaster.fPayTerms).
        return Json(new { p.Id, p.Name, state = p.State, paymentTerms = p.PaymentTerms, shipTos = shipTos.Select(s => new { id = s.Id, name = s.Name }) });
    }

    /// <summary>
    /// Open bills of a party that this voucher can adjust (excluding the voucher's own rows when editing). Journal kind: the
    /// first line's account with <paramref name="side"/> (debit -1, credit +1), answered as { billWise, bills } -
    /// billWise false when the account takes no bills (not a customer / supplier, or no Update Finance).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Bills(int party, int id, int side, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (!rights.Add && !rights.Edit)
            return Forbid();
        static object Row(OpenBill b) => new
        {
            billNo = b.BillNo, voucher = b.Voucher, date = b.Date.ToString("dd-MM-yyyy"), due = b.DueDate.ToString("dd-MM-yyyy"), pending = Math.Abs(b.Balance)
        };
        if (Type.Kind == VoucherKind.Journal)
        {
            var (billWise, lineBills) = await writer.LineBillsAsync(Type, party, side, id, ct);
            return Json(new { billWise, bills = lineBills.Select(Row) });
        }
        var bills = await writer.OpenBillsAsync(Type, party, id, ct);
        return Json(bills.Select(Row));
    }

    /// <summary>
    /// Save / Update click, before the form is posted (frm_salinv btn_save_Click → StockCheck): the products short of stock,
    /// so the form asks the desktop's question for each - OK only (blocked) or Yes / No. The form (without its pictures) is
    /// posted here; <paramref name="id"/> is the voucher being edited, 0 for a new one. Nothing is saved.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> StockCheck(int id, [Bind(Prefix = "Input")] VoucherInput input, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (id > 0 ? !rights.Edit : !rights.Add)
            return Forbid();
        input.Id = Math.Max(id, 0);
        Normalize(input);
        input.UploadedAttachments = [];
        var check = await writer.CheckStockAsync(Type, input, ct);
        return Json(new
        {
            blocked = check.Blocked,
            shortages = check.Shortages.Select(s => new { line = s.Line, product = s.Product, available = s.Available, message = s.Message })
        });
    }

    /// <summary>
    /// Save / Update / Suspend click with the E_Way Bill or E-Invoice tab shown: every check of the save, before the stock
    /// question and the "Select Option" question (_VoucherEDocuments), so those are asked only once the voucher can be
    /// saved. The form (without its pictures) is posted here; <paramref name="id"/> is the voucher being edited, 0 for a
    /// new one. Nothing is saved. Each error comes with its form field ("Input.Lines[0].ProductText"; empty when none).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Check(int id, bool suspend, [Bind(Prefix = "Input")] VoucherInput input, CancellationToken ct)
    {
        var rights = writer.Rights(Type);
        if (id > 0 ? !rights.Edit : !rights.Add)
            return Forbid();
        input.Id = Math.Max(id, 0);
        Normalize(input);
        input.UploadedAttachments = [];
        var result = await writer.CheckAsync(Type, input, suspend, ct);
        var errors = result.FieldErrors.Select(kv => new { field = "Input." + kv.Key, message = kv.Value }).ToList();
        if (!string.IsNullOrWhiteSpace(result.Error))
            errors.Add(new { field = "", message = result.Error });
        // Then the E_Way Bill / E-Invoice tabs' required boxes and the Export tab's Shipping Bill Date.
        var eDocState = await EDocs.StateAsync(Type, ct);
        var storedEDoc = eDocState.Any && input.Id > 0 ? await EDocRows.LoadAsync(input.Id, ct) : null;
        foreach (var (field, message) in Manishee.Web.Gst.EDocumentProcessor.RequiredErrors(eDocState, input.EDoc, storedEDoc))
            errors.Add(new { field = "Input." + field, message });
        return Json(new { errors });
    }

    /// <summary>
    /// An empty number box (round off, a rate, a line value) means 0, as on the desktop: not a binding error ("The value ''
    /// is invalid"); the service checks what is required. Lists the form did not post are empty.
    /// </summary>
    private void Normalize(VoucherInput input)
    {
        foreach (var (key, entry) in ModelState.Where(kv => kv.Value.Errors.Count > 0 && string.IsNullOrWhiteSpace(kv.Value.AttemptedValue)).ToList())
            ModelState.Remove(key);
        input.Lines ??= [];
        input.Custom ??= [];
        input.Adjustments ??= [];
        input.Extras ??= [];
        input.RemoveAttachments ??= [];
    }

    /// <param name="returnUrl">A checked local address to go back to after saving (see <see cref="ReturnUrl"/>), else the voucher view.</param>
    private async Task<IActionResult> SaveAsync(VoucherInput input, string? submit, VoucherStatus status, CancellationToken ct, string? returnUrl = null)
    {
        Normalize(input);
        // Attachment tab: one file box per slot ("Attachment1".."Attachment5"); read here, checked by the service.
        input.UploadedAttachments = [];
        if (Request.HasFormContentType)
            foreach (var file in Request.Form.Files)
                if (file.Length > 0 && file.Name.StartsWith("Attachment", StringComparison.Ordinal)
                    && int.TryParse(file.Name.AsSpan("Attachment".Length), out var slot) && slot is >= 1 and <= 5)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms, ct);
                    input.UploadedAttachments[slot] = ms.ToArray();
                }
        var suspend = string.Equals(submit, "suspend", StringComparison.OrdinalIgnoreCase);
        var isEdit = input.Id > 0;
        // E_Way Bill / E-Invoice: the generation choice is checked before anything is saved - on Suspend too, as
        // frm_salinv.SaveFunction asks and checks it for both (a suspend then generates nothing; it cancels).
        var eDocState = await EDocs.StateAsync(Type, ct);
        var storedEDoc = eDocState.Any && isEdit ? await EDocRows.LoadAsync(input.Id, ct) : null;
        if (Manishee.Web.Gst.EDocumentProcessor.Validate(eDocState, input.EDoc, storedEDoc) is { } eDocError)
        {
            ModelState.AddModelError("Input.EDoc.Generate", eDocError);
            return await FormAsync(input, status, ct);
        }
        // The tabs' required boxes (Transport Mode, Vehicle Number, Transaction Type): with one empty nothing is saved, and
        // they are shown with the save's other errors (its checks run without saving).
        var required = Manishee.Web.Gst.EDocumentProcessor.RequiredErrors(eDocState, input.EDoc, storedEDoc);
        Result result;
        VoucherSaveResult? saved = null;
        if (required.Count > 0)
            result = await writer.CheckAsync(Type, input, suspend, ct);
        else
        {
            var save = await writer.SaveAsync(Type, input, suspend, ct);
            (result, saved) = (save, save.Value);
        }
        if (saved is not null)
        {
            // frm_salinv's messages (Saved / Updated / Suspended Sucessfully), with a link to the voucher just saved.
            var savedText = (suspend ? "Suspended Successfully" : isEdit ? "Updated Successfully" : "Saved Successfully") + $": {Type.Title} {saved.Number}";
            TempData["Success"] = savedText;
            // Then the IRN / e-way bill (or their cancellation when suspending) and the tabs' rows; a failure keeps the voucher.
            // With the tabs on, one message box says the voucher was saved and what each request did, failures with the
            // GSP's reason (_SaveResultDialog), so a failed IRN / e-way bill is not taken for a voucher not saved.
            if (eDocState.Any)
            {
                var messages = await EDocs.AfterSaveAsync(Type, await writer.SettingsAsync(Type, ct), saved.Id, input.EDoc, storedEDoc, suspend, DateTime.Now, ct);
                TempData["SaveResult"] = System.Text.Json.JsonSerializer.Serialize(
                    new[] { new SaveResultLine(true, savedText) }.Concat(messages.Select(m => new SaveResultLine(m.Ok, m.Text))));
            }
            TempData["SuccessLink"] = Url.Action(nameof(Details), new { id = saved.Id });
            if (returnUrl is not null)
                return LocalRedirect(returnUrl);
            // Then, as the desktop: a new voucher (clear()).
            return writer.Rights(Type).Add ? RedirectToAction(nameof(Create)) : RedirectToAction(nameof(Details), new { id = saved.Id });
        }
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Status == ResultStatus.NotFound)
            return NotFound();
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        foreach (var (field, message) in required)
            ModelState.AddModelError("Input." + field, message);
        if (input.Lines.Count == 0 && Type.Kind == VoucherKind.Inventory)
            input.Lines.Add(new VoucherLineInput());
        while (input.Lines.Count < 2 && Type.Kind == VoucherKind.Journal)
            input.Lines.Add(new VoucherLineInput());
        return await FormAsync(input, status, ct);
    }

    private async Task<IActionResult> FormAsync(VoucherInput input, VoucherStatus status, CancellationToken ct)
    {
        ViewData["Title"] = input.Id > 0 ? $"Edit {Type.Title} {input.Number}" : $"New {Type.Title}";
        var rights = writer.Rights(Type);
        var view = Type.Kind switch { VoucherKind.CashBank => "VoucherCashForm", VoucherKind.Journal => "VoucherJournalForm", _ => "VoucherForm" };
        var eDocState = await EDocs.StateAsync(Type, ct);
        if (eDocState.Any && input.Id > 0)
        {
            // After a refused save the generated values (read-only, not posted) come back from the stored rows.
            var kept = await EDocRows.LoadAsync(input.Id, ct);
            var e = input.EDoc;
            e.Irn = kept.Irn; e.AckNo = kept.AckNo; e.AckDate = kept.AckDate; e.SignedQrCode = kept.SignedQrCode; e.QrCode = kept.QrCode;
            e.EwbNo = kept.EwbNo; e.EwbGenDate = kept.EwbGenDate; e.EwbValidUpto = kept.EwbValidUpto;
            e.EInvoiceCancelDate = kept.EInvoiceCancelDate;
        }
        return View(view, new VoucherFormViewModel
        {
            Type = Type, Input = input, Status = status, Rights = rights,
            EDocState = eDocState, Cities = eDocState.EInvoice ? await EDocRows.CitiesAsync(ct) : [],
            Settings = await writer.SettingsAsync(Type, ct),
            Form = await writer.FormDataAsync(Type, ct),
            ShipTos = await writer.ShipTosAsync(Type, input.PartyId, ct),
            StoredAttachments = input.Id > 0 ? await writer.AttachmentSlotsAsync(input.Id, ct) : [],
            CustomOptions = await writer.CustomOptionsAsync(Type, ct),
            GridOptions = await writer.GridOptionsAsync(Type, ct),
            SerialTracking = await writer.SerialTrackingAsync(Type, ct),
            LinkTabs = await writer.LinkTabsAsync(Type, ct)
        });
    }
}

public sealed class SalesInvoiceController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.SalesInvoice;
}

public sealed class PurchaseBillController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.PurchaseBill;
}

public sealed class SalesReturnController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.SalesReturn;
}

public sealed class PurchaseReturnController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.PurchaseReturn;
}

public sealed class ReceiptController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.Receipt;
}

public sealed class PaymentController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.Payment;
}

// ---- Cash And Bank menu: Petty Cash, Journal, Contra, Opening Balance (frm_salinv 3801 / 3901 / 801 / 4201)

public sealed class PettyCashController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.PettyCash;
}

public sealed class JournalController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.Journal;
}

public sealed class ContraController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.Contra;
}

public sealed class OpeningBalanceController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.OpeningBalance;
}

// ---- Purchase menu: Purchase Order, Good Received Note, Debit Note (frm_salinv 501 / 601 / 4001)

public sealed class PurchaseOrderController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.PurchaseOrder;
}

public sealed class GoodReceivedNoteController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.GoodReceivedNote;
}

public sealed class DebitNoteController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.DebitNote;
}

// ---- Sales menu: Sales Order, Delivery Note, Credit Note, Estimation, Sales Quotation (frm_salinv 3301 / 3401 / 901 / 3201 / 3501)

public sealed class SalesOrderController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.SalesOrder;
}

public sealed class DeliveryNoteController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.DeliveryNote;
}

public sealed class CreditNoteController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.CreditNote;
}

public sealed class EstimationController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.Estimation;
}

public sealed class SalesQuotationController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.SalesQuotation;
}

// ---- Stock menu (desktop Stock › Opening Stock / Stock Excess / Stock Shortage: frm_salinv 201 / 301 / 1001)

public sealed class OpeningStockController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.OpeningStock;
}

public sealed class StockExcessController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.StockExcess;
}

public sealed class StockShortageController(IVoucherViewService vouchers, IVoucherWriteService writer) : VoucherController(vouchers, writer)
{
    protected override VoucherDefinition Type => VoucherTypes.StockShortage;
}