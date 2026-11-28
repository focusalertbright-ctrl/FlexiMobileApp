using Manishee.Data.Reports;
using Manishee.Domain.Reports;
using Manishee.Domain.Vouchers;
using Manishee.Services.Reports;
using Manishee.Services.Vouchers;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class VoucherReportViewModel
{
    public required VoucherReport Report { get; init; }
    public required string TypeKey { get; init; }
    public required IReadOnlyList<ReportFilterOption> Debits { get; init; }
    public required IReadOnlyList<ReportFilterOption> Credits { get; init; }
    public required IReadOnlyList<ReportFilterOption> Products { get; init; }
    public required IReadOnlyList<ReportFilterOption> CostCenters { get; init; }
    public required IReadOnlyList<ReportFilterOption> Warehouses { get; init; }

    /// <summary>The page of rows shown (1-based) and rows per page; totals and the export cover every row.</summary>
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public int PageCount => Math.Max(1, (Report.Result.Rows.Count + PageSize - 1) / PageSize);

    /// <summary>Start of the financial year logged into: the financial-year and "As on date" periods count from it.</summary>
    public required DateTime YearStart { get; init; }

    /// <summary>The Administrator gets the report's "Setting" (the desktop's lbl_setting).</summary>
    public bool CanEditSettings { get; init; }
}

public sealed class VoucherReportSettingsViewModel
{
    public required VoucherReportSettings Settings { get; init; }
    public required string TypeKey { get; init; }

    /// <summary>The report this was opened from (local only); Close goes back to it.</summary>
    public required string ReturnUrl { get; init; }
}

/// <summary>
/// Voucher reports (desktop Report menu → frm_reportsetting_report): a voucher type's vouchers in a date range,
/// voucher-wise or summarised by detail line, period or master, with the columns of the company's report settings.
/// </summary>
[Route("Reports")]
public sealed class ReportsController(IVoucherReportService reports, IVoucherViewService vouchers, IVoucherReportSettingsService settings) : Controller
{
    /// <summary>The voucher types the web saves, by URL key (the controller name, e.g. "SalesInvoice").</summary>
    public static readonly IReadOnlyList<VoucherDefinition> Types =
        [VoucherTypes.SalesInvoice, VoucherTypes.PurchaseBill, VoucherTypes.SalesReturn, VoucherTypes.PurchaseReturn, VoucherTypes.Receipt, VoucherTypes.Payment,
         VoucherTypes.PettyCash, VoucherTypes.Journal, VoucherTypes.Contra, VoucherTypes.OpeningBalance,
         VoucherTypes.OpeningStock, VoucherTypes.StockExcess, VoucherTypes.StockShortage,
         VoucherTypes.PurchaseOrder, VoucherTypes.GoodReceivedNote, VoucherTypes.DebitNote,
         VoucherTypes.SalesOrder, VoucherTypes.DeliveryNote, VoucherTypes.CreditNote, VoucherTypes.Estimation, VoucherTypes.SalesQuotation];

    /// <summary>The Reports menu: one submenu per module, in the order of the main menu; Icon is its _ScreenIcon key.</summary>
    public static readonly IReadOnlyList<(string Module, string Icon, IReadOnlyList<VoucherDefinition> Types)> Modules =
    [
        ("Purchase", "Purchase", [VoucherTypes.PurchaseOrder, VoucherTypes.PurchaseBill, VoucherTypes.GoodReceivedNote, VoucherTypes.PurchaseReturn, VoucherTypes.DebitNote]),
        ("Sales", "Sales", [VoucherTypes.SalesOrder, VoucherTypes.SalesInvoice, VoucherTypes.SalesReturn, VoucherTypes.DeliveryNote, VoucherTypes.CreditNote,
            VoucherTypes.Estimation, VoucherTypes.SalesQuotation]),
        // The desktop's Report menu: Receipt, Payment, Petty Cash, Journal, Contra; Opening Balance (no desktop report) last.
        ("Cash And Bank", "CashAndBank", [VoucherTypes.Receipt, VoucherTypes.Payment, VoucherTypes.PettyCash, VoucherTypes.Journal, VoucherTypes.Contra,
            VoucherTypes.OpeningBalance]),
        ("Stock", "Stock", [VoucherTypes.OpeningStock, VoucherTypes.StockExcess, VoucherTypes.StockShortage])
    ];

    private static VoucherDefinition? Find(string type) => Types.FirstOrDefault(t => string.Equals(t.Controller, type, StringComparison.OrdinalIgnoreCase));

    [HttpGet("{type}")]
    public async Task<IActionResult> Index(string type, VoucherReportMode mode, DateTime? from, DateTime? to,
        int debit, int credit, int product, int costCenter, int warehouse, bool suspended, CancellationToken ct,
        int page = 1, int size = VoucherViewService.PageSize)
    {
        var def = Find(type);
        if (def is null)
            return NotFound();
        if (!reports.CanView(def))
            return Forbid();
        var year = await YearAsync(ct);
        var report = await reports.RunAsync(def, mode, Filter(def, year, from, to, debit, credit, product, costCenter, warehouse, suspended), ct);
        // Same page sizes as the voucher registers; a page past the end shows the last one.
        size = VoucherViewService.PageSizes.Contains(size) ? size : VoucherViewService.PageSize;
        var pageCount = Math.Max(1, (report.Result.Rows.Count + size - 1) / size);
        page = Math.Clamp(page, 1, pageCount);
        ViewData["Title"] = def.Title + " Report";
        ViewData["WideLayout"] = true;
        return View(new VoucherReportViewModel
        {
            Report = report, TypeKey = def.Controller, Page = page, PageSize = size, CanEditSettings = settings.CanEdit(def),
            YearStart = (year?.Start ?? new DateTime(DateTime.Today.Year, 4, 1)).Date,
            // Each dropdown offers what this report covers (type, period, status and the other filters).
            Debits = await reports.OptionsAsync(report, ReportFilterField.Debit, ct),
            Credits = await reports.OptionsAsync(report, ReportFilterField.Credit, ct),
            Products = def.Kind == VoucherKind.Inventory ? await reports.OptionsAsync(report, ReportFilterField.Product, ct) : [],
            CostCenters = await reports.OptionsAsync(report, ReportFilterField.CostCenter, ct),
            Warehouses = def.Kind == VoucherKind.Inventory ? await reports.OptionsAsync(report, ReportFilterField.Warehouse, ct) : []
        });
    }

    /// <summary>
    /// The report's "Setting" (frm_setting_reportform, Administrator only): the columns of one view and its
    /// Where / Group by / Order by.
    /// </summary>
    [HttpGet("{type}/Settings")]
    public async Task<IActionResult> Settings(string type, VoucherReportMode mode, string? returnUrl, CancellationToken ct)
    {
        var def = Find(type);
        if (def is null)
            return NotFound();
        if (!settings.CanEdit(def))
            return Forbid();
        return SettingsView(await settings.GetAsync(def, mode, ct), returnUrl);
    }

    [HttpPost("{type}/Settings")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(string type, [Bind(Prefix = "Input")] VoucherReportSettingsInput input, string? returnUrl, CancellationToken ct)
    {
        var def = Find(type);
        if (def is null)
            return NotFound();
        if (!settings.CanEdit(def))
            return Forbid();
        var result = await settings.SaveAsync(def, input, ct);
        if (result.Succeeded)
        {
            // As the desktop: "Updated Sucessfully" and the screen stays open; Close shows the report with the new columns.
            TempData["Success"] = "Updated";
            return RedirectToAction(nameof(Settings), new { type = def.Controller, mode = input.Mode, returnUrl = LocalReturn(def, input.Mode, returnUrl) });
        }
        AdminSettingsErrors.Add(ModelState, result, "Input.");
        var current = await settings.GetAsync(def, input.Mode, ct);
        return SettingsView(new VoucherReportSettings { Type = def, Input = input, Columns = current.Columns }, returnUrl);
    }

    private string LocalReturn(VoucherDefinition def, VoucherReportMode mode, string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Content($"~/Reports/{def.Controller}?mode={mode}");

    private ViewResult SettingsView(VoucherReportSettings model, string? returnUrl)
    {
        ViewData["Title"] = model.Type.Title + " Report Settings";
        ViewData["WideLayout"] = true;
        return View("Settings", new VoucherReportSettingsViewModel
        {
            Settings = model, TypeKey = model.Type.Controller, ReturnUrl = LocalReturn(model.Type, model.Input.Mode, returnUrl)
        });
    }

    /// <summary>The same report as a file: Excel (xlsx), PDF or CSV; every row, the column captions and the totals.</summary>
    [HttpGet("{type}/Export")]
    public async Task<IActionResult> Export(string type, VoucherReportMode mode, DateTime? from, DateTime? to,
        int debit, int credit, int product, int costCenter, int warehouse, bool suspended, CancellationToken ct, string format = "xlsx")
    {
        var def = Find(type);
        if (def is null)
            return NotFound();
        if (!reports.CanView(def))
            return Forbid();
        if (!Manishee.Web.Printing.ReportExport.Formats.Contains(format, StringComparer.OrdinalIgnoreCase))
            return BadRequest();
        var report = await reports.RunAsync(def, mode, await FilterAsync(def, from, to, debit, credit, product, costCenter, warehouse, suspended, ct), ct);
        var file = Manishee.Web.Printing.ReportExport.Create(report, format, FileName(report), Heading(report), Printed());
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>A summary view's graph as a PDF, by value or by quantity (the same bars as on screen).</summary>
    [HttpGet("{type}/ExportChart")]
    public async Task<IActionResult> ExportChart(string type, VoucherReportMode mode, DateTime? from, DateTime? to,
        int debit, int credit, int product, int costCenter, int warehouse, bool suspended, CancellationToken ct, string measure = "value")
    {
        var def = Find(type);
        if (def is null)
            return NotFound();
        if (!reports.CanView(def))
            return Forbid();
        var report = await reports.RunAsync(def, mode, await FilterAsync(def, from, to, debit, credit, product, costCenter, warehouse, suspended, ct), ct);
        if (report.Result.Chart is not { Points.Count: > 0 } chart)
            return BadRequest();
        var quantity = chart.HasQuantity && string.Equals(measure, "quantity", StringComparison.OrdinalIgnoreCase);
        var content = Manishee.Web.Printing.ReportChartExport.Pdf(chart, quantity, Heading(report), Printed());
        return File(content, "application/pdf", $"{FileName(report)}-graph-{(quantity ? "quantity" : "value")}.pdf");
    }

    private static string FileName(VoucherReport report)
    {
        var period = report.AllDates ? "all-years" : $"{report.Filter.From:yyyyMMdd}-{report.Filter.To:yyyyMMdd}";
        return $"{report.Type.Title.Replace(" ", "")}-{VoucherReportModes.Key(report.Mode)}-{period}";
    }

    /// <summary>Who exported a report or graph and when (the server's clock).</summary>
    private string Printed() => $"Printed by {User.Identity?.Name} on {DateTime.Now.ToString("dd-MM-yyyy hh:mm tt", System.Globalization.CultureInfo.InvariantCulture)}";

    /// <summary>The heading of an exported report or graph: company, report and view, period.</summary>
    private List<string> Heading(VoucherReport report) => new List<string>
    {
        User.FindFirst(ManisheeClaims.CompanyName)?.Value ?? "",
        $"{report.Type.Title} Report · {VoucherReportModes.Title(report.Mode, report.Type)}",
        (report.AllDates ? "All years" : $"{report.Filter.From:dd-MM-yyyy} to {report.Filter.To:dd-MM-yyyy}")
            + (report.Filter.SuspendedOnly ? " · suspended only" : "") + $" · {report.Result.Rows.Count} row(s)"
    }.Where(t => t.Length > 0).ToList();

    /// <summary>The financial year logged into (or the first one on file).</summary>
    private async Task<FinancialYear?> YearAsync(CancellationToken ct)
    {
        var (years, current) = await vouchers.YearsAsync(ct);
        return years.FirstOrDefault(y => y.Id == current) ?? years.FirstOrDefault();
    }

    private async Task<VoucherReportFilter> FilterAsync(VoucherDefinition def, DateTime? from, DateTime? to,
        int debit, int credit, int product, int costCenter, int warehouse, bool suspended, CancellationToken ct) =>
        Filter(def, await YearAsync(ct), from, to, debit, credit, product, costCenter, warehouse, suspended);

    /// <summary>Dates default to the selected financial year; a reversed range is swapped.</summary>
    private static VoucherReportFilter Filter(VoucherDefinition def, FinancialYear? year, DateTime? from, DateTime? to,
        int debit, int credit, int product, int costCenter, int warehouse, bool suspended)
    {
        var start = (from ?? year?.Start ?? new DateTime(DateTime.Today.Year, 4, 1)).Date;
        // Opening balances are dated the day before the year starts (GetPreviousDateFromFinYear): the default period takes it in.
        if (from is null && def.Index == VoucherTypes.OpeningBalance.Index)
            start = start.AddDays(-1);
        var end = (to ?? year?.End ?? start.AddYears(1).AddDays(-1)).Date;
        if (end < start)
            (start, end) = (end, start);
        var inventory = def.Kind == VoucherKind.Inventory;
        return new VoucherReportFilter(start, end, Math.Max(debit, 0), Math.Max(credit, 0),
            inventory ? Math.Max(product, 0) : 0, Math.Max(costCenter, 0), inventory ? Math.Max(warehouse, 0) : 0, suspended);
    }
}
