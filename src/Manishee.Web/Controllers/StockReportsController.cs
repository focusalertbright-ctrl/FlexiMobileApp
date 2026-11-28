using System.Globalization;
using Manishee.Domain.Common;
using Manishee.Domain.Reports;
using Manishee.Services.Reports;
using Manishee.Services.Vouchers;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class StockReportViewModel
{
    public required StockReportKind Kind { get; init; }
    public required StockReportOptions Options { get; init; }

    /// <summary>The report run, or null before Show (or when the filters were refused).</summary>
    public StockReport? Report { get; init; }
    public required int ProductId { get; init; }
    public required int WarehouseId { get; init; }
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    public required DateTime YearStart { get; init; }
    public string? Error { get; init; }
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public int RowCount => Report?.Result.Rows.Count ?? 0;
    public int PageCount => Math.Max(1, (RowCount + PageSize - 1) / PageSize);
}

public sealed class StockReconciliationViewModel
{
    public required StockReportOptions Options { get; init; }
    public StockReconciliation? Report { get; init; }
    public required int ProductId { get; init; }
    public required int WarehouseId { get; init; }
    public required DateTime AsOn { get; init; }
    public string? Error { get; init; }

    /// <summary>Physical stock typed or imported, by row key (<see cref="StockReports.Key"/>).</summary>
    public IReadOnlyDictionary<string, double> Physical { get; init; } = new Dictionary<string, double>();
    public IReadOnlyList<StockReconciliationVoucher> Saved { get; init; } = [];
}

/// <summary>
/// Report › Stock Ledger Report, Stock Summary Report (frm_stockledger_report, fstocktype 1 / 2) and Stock Reconcilation
/// (frm_stock_reconcilation): a product or product group and, with warehouse-wise stock, a warehouse or group.
/// </summary>
[Route("Reports/Stock")]
public sealed class StockReportsController(IStockReportService reports, IVoucherViewService vouchers) : Controller
{
    /// <summary>The Report › Stock menu entries after the voucher reports, in the desktop's order: (key, rights item, caption, icon).</summary>
    public static readonly IReadOnlyList<(string Key, string RightsItem, string Caption, string Icon)> MenuItems =
    [
        ("Ledger", StockReports.RightsItem(StockReportKind.Ledger), "Stock Ledger Report", "StockLedger"),
        ("Summary", StockReports.RightsItem(StockReportKind.Summary), "Stock Summary Report", "StockSummary"),
        ("Reconciliation", StockReports.ReconciliationRight, "Stock Reconcilation", "StockReconciliation")
    ];

    /// <summary>
    /// The desktop's Stock Summary runs as it opens (on "All Products" and, warehouse-wise, the first warehouse); the
    /// Stock Ledger waits for Submit with "All Products" chosen.
    /// </summary>
    [HttpGet("{kind:regex(^(Ledger|Summary)$)}")]
    public async Task<IActionResult> Index(string kind, int? product, int? warehouse, DateTime? from, DateTime? to, CancellationToken ct,
        int page = 1, int size = VoucherViewService.PageSize)
    {
        var k = Enum.Parse<StockReportKind>(kind, true);
        if (!reports.CanView(k))
            return Forbid();
        var options = await reports.OptionsAsync(ct);
        var (start, end, yearStart) = await PeriodAsync(from, to, ct);
        var (productId, warehouseId) = Defaults(options, product, warehouse);
        StockReport? report = null;
        string? error = null;
        if (product is not null || k == StockReportKind.Summary)
        {
            var run = await reports.RunAsync(k, productId, warehouseId, start, end, ct);
            if (run.Status == ResultStatus.Forbidden)
                return Forbid();
            if (run.Succeeded) report = run.Value;
            else error = run.FieldErrors.Values.FirstOrDefault() ?? run.Error;
        }
        size = VoucherViewService.PageSizes.Contains(size) ? size : VoucherViewService.PageSize;
        var count = report?.Result.Rows.Count ?? 0;
        ViewData["Title"] = StockReports.Title(k);
        ViewData["WideLayout"] = true;
        return View("~/Views/StockReports/Index.cshtml", new StockReportViewModel
        {
            Kind = k, Options = options, Report = report, ProductId = productId, WarehouseId = warehouseId, From = start, To = end, YearStart = yearStart,
            Error = error, Page = Math.Clamp(page, 1, Math.Max(1, (count + size - 1) / size)), PageSize = size
        });
    }

    /// <summary>The report as a file (btn_print_export: Excel; PDF and CSV too): every row.</summary>
    [HttpGet("{kind:regex(^(Ledger|Summary)$)}/Export")]
    public async Task<IActionResult> Export(string kind, int product, int warehouse, DateTime? from, DateTime? to, CancellationToken ct, string format = "xlsx")
    {
        var k = Enum.Parse<StockReportKind>(kind, true);
        if (!reports.CanView(k))
            return Forbid();
        if (!Manishee.Web.Printing.ReportExport.Formats.Contains(format, StringComparer.OrdinalIgnoreCase))
            return BadRequest();
        var options = await reports.OptionsAsync(ct);
        var (start, end, _) = await PeriodAsync(from, to, ct);
        var run = await reports.RunAsync(k, product, warehouse, start, end, ct);
        if (!run.Succeeded)
            return run.Status == ResultStatus.Forbidden ? Forbid() : BadRequest(run.FieldErrors.Values.FirstOrDefault() ?? run.Error);
        var title = StockReports.Title(k);
        var heading = Heading(title, options, product, warehouse, $"{start:dd-MM-yyyy} to {end:dd-MM-yyyy} · {run.Value!.Result.Rows.Count} row(s)");
        var file = Manishee.Web.Printing.ReportExport.Create(run.Value.Result, format, $"{title.Replace(" ", "")}-{start:yyyyMMdd}-{end:yyyyMMdd}", heading, Printed());
        return File(file.Content, file.ContentType, file.FileName);
    }

    // ---------------------------------------------------------------- Stock Reconcilation

    [HttpGet("Reconciliation")]
    public async Task<IActionResult> Reconciliation(int? product, int? warehouse, DateTime? asOn, CancellationToken ct)
    {
        if (!reports.CanViewReconciliation())
            return Forbid();
        var options = await reports.OptionsAsync(ct);
        var (productId, warehouseId) = Defaults(options, product, warehouse);
        var date = (asOn ?? await TodayInYearAsync(ct)).Date;
        StockReconciliation? report = null;
        string? error = null;
        if (product is not null)
        {
            var run = await reports.ReconciliationAsync(productId, warehouseId, date, ct);
            if (run.Succeeded) report = run.Value;
            else error = run.FieldErrors.Values.FirstOrDefault() ?? run.Error;
        }
        return ShowReconciliation(new StockReconciliationViewModel { Options = options, Report = report, ProductId = productId, WarehouseId = warehouseId, AsOn = date, Error = error });
    }

    /// <summary>Save: the Stock Excess / Shortage vouchers of the differences.</summary>
    [HttpPost("Reconciliation")]
    public async Task<IActionResult> SaveReconciliation(int product, int warehouse, DateTime asOn, CancellationToken ct)
    {
        if (!reports.CanViewReconciliation())
            return Forbid();
        var physical = PostedPhysical();
        var result = await reports.SaveReconciliationAsync(product, warehouse, asOn, physical, ct);
        if (result.Status == ResultStatus.Forbidden && result.Error?.StartsWith("You don't have rights to the Stock", StringComparison.Ordinal) == true)
            return Forbid();
        var options = await reports.OptionsAsync(ct);
        if (result.Succeeded)
        {
            // btn_submit.PerformClick(): reloaded, the saved differences are now in the stock.
            var again = await reports.ReconciliationAsync(product, warehouse, asOn, ct);
            TempData["Success"] = "Saved Sucessfully";
            return ShowReconciliation(new StockReconciliationViewModel
            {
                Options = options, Report = again.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Saved = result.Value!
            });
        }
        var current = await reports.ReconciliationAsync(product, warehouse, asOn, ct);
        return ShowReconciliation(new StockReconciliationViewModel
        {
            Options = options, Report = current.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Physical = physical,
            Error = result.Error ?? result.FieldErrors.Values.FirstOrDefault()
        });
    }

    /// <summary>
    /// Import (btn_import / LoadData): an Excel file whose first sheet has "Product Name" and "Physical Stock" columns fills
    /// the physical stock of the products listed.
    /// </summary>
    [HttpPost("Reconciliation/Import")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 10 * 1024 * 1024)]
    public async Task<IActionResult> ImportReconciliation(int product, int warehouse, DateTime asOn, IFormFile? file, CancellationToken ct)
    {
        if (!reports.CanViewReconciliation())
            return Forbid();
        var options = await reports.OptionsAsync(ct);
        var run = await reports.ReconciliationAsync(product, warehouse, asOn, ct);
        var model = new StockReconciliationViewModel { Options = options, Report = run.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn };
        if (!run.Succeeded)
            return ShowReconciliation(new StockReconciliationViewModel { Options = options, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Error = run.FieldErrors.Values.FirstOrDefault() ?? run.Error });
        var typed = PostedPhysical();
        var ext = Path.GetExtension(file?.FileName ?? "").ToLowerInvariant();
        if (file is not { Length: > 0 } || ext is not (".xls" or ".xlsx"))
            return ShowReconciliation(new StockReconciliationViewModel { Options = options, Report = run.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Physical = typed, Error = "Invalid Excel File" });
        Dictionary<string, double> imported;
        try
        {
            imported = ReadPhysicalStock(file, run.Value!.Lines, out var importError);
            if (importError is not null)
                return ShowReconciliation(new StockReconciliationViewModel { Options = options, Report = run.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Physical = typed, Error = importError });
        }
        catch (Exception e) when (e is ExcelDataReader.Exceptions.ExcelReaderException or InvalidDataException or IOException)
        {
            return ShowReconciliation(new StockReconciliationViewModel { Options = options, Report = run.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Physical = typed, Error = "Invalid Excel File" });
        }
        foreach (var (key, value) in typed)
            imported.TryAdd(key, value);
        TempData["Success"] = "Import Sucessfully";
        return ShowReconciliation(new StockReconciliationViewModel { Options = options, Report = run.Value, ProductId = product, WarehouseId = warehouse, AsOn = asOn, Physical = imported });
    }

    /// <summary>Export (btn_print): the grid with the physical stock typed, as Excel (or PDF / CSV).</summary>
    [HttpPost("Reconciliation/Export")]
    public async Task<IActionResult> ExportReconciliation(int product, int warehouse, DateTime asOn, CancellationToken ct, string format = "xlsx")
    {
        if (!reports.CanViewReconciliation())
            return Forbid();
        if (!Manishee.Web.Printing.ReportExport.Formats.Contains(format, StringComparer.OrdinalIgnoreCase))
            return BadRequest();
        var options = await reports.OptionsAsync(ct);
        var run = await reports.ReconciliationAsync(product, warehouse, asOn, ct);
        if (!run.Succeeded)
            return BadRequest(run.FieldErrors.Values.FirstOrDefault() ?? run.Error);
        var result = StockReports.Reconciliation(run.Value!.Lines, options.WarehouseWise, PostedPhysical());
        var heading = Heading(StockReports.ReconciliationTitle, options, product, warehouse, $"As on {asOn:dd-MM-yyyy} · {result.Rows.Count} row(s)");
        var file = Manishee.Web.Printing.ReportExport.Create(result, format, $"StockReconciliation-{asOn:yyyyMMdd}", heading, Printed());
        return File(file.Content, file.ContentType, file.FileName);
    }

    private IActionResult ShowReconciliation(StockReconciliationViewModel model)
    {
        ViewData["Title"] = StockReports.ReconciliationTitle;
        ViewData["WideLayout"] = true;
        return View("~/Views/StockReports/Reconciliation.cshtml", model);
    }

    /// <summary>The physical stock boxes ("physical[<key>]"), empty ones left out.</summary>
    private Dictionary<string, double> PostedPhysical()
    {
        var values = new Dictionary<string, double>();
        if (!Request.HasFormContentType)
            return values;
        foreach (var (key, value) in Request.Form)
        {
            if (!key.StartsWith("physical[", StringComparison.Ordinal) || !key.EndsWith(']'))
                continue;
            var text = value.ToString().Trim().Replace(",", "");
            if (text.Length > 0 && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var n))
                values[key["physical[".Length..^1]] = n;
            else if (text.Length > 0)
                values[key["physical[".Length..^1]] = double.NaN;  // refused by the service ("Please Enter physical stock")
        }
        return values;
    }

    /// <summary>LoadData: header row with "Product Name" and "Physical Stock"; each row's product (by name) gets its stock.</summary>
    private static Dictionary<string, double> ReadPhysicalStock(IFormFile file, IReadOnlyList<StockReconciliationLine> lines, out string? error)
    {
        error = null;
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        using var stream = file.OpenReadStream();
        using var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream);
        // The first sheet's rows (xlWorkBook.Worksheets.get_Item(1).UsedRange).
        var sheet = new List<object?[]>();
        while (reader.Read())
        {
            var cells = new object?[reader.FieldCount];
            for (var c = 0; c < reader.FieldCount; c++)
                cells[c] = reader.GetValue(c);
            sheet.Add(cells);
        }
        if (sheet.Count <= 1)
        {
            error = "No Data Found";
            return [];
        }
        string Cell(int row, int col) => col < sheet[row].Length ? Convert.ToString(sheet[row][col], CultureInfo.InvariantCulture)?.Trim() ?? "" : "";
        int Col(int row, string name)
        {
            for (var c = 0; c < sheet[row].Length; c++)
                if (string.Equals(Cell(row, c), name, StringComparison.OrdinalIgnoreCase))
                    return c;
            return -1;
        }
        // The desktop reads the headers from row 1; the web's own Export puts the company and title above them, so the
        // header row is the first of the top rows holding both names.
        int header = -1, productCol = -1, stockCol = -1;
        for (var r = 0; r < Math.Min(sheet.Count, 10) && header < 0; r++)
            if ((productCol = Col(r, "Product Name")) >= 0 && (stockCol = Col(r, "Physical Stock")) >= 0)
                header = r;
        if (header < 0)
        {
            error = "The sheet needs the columns \"Product Name\" and \"Physical Stock\" in its header row.";
            return [];
        }
        var byName = lines.GroupBy(l => l.ProductName.Trim(), StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
        var values = new Dictionary<string, double>();
        for (var r = header + 1; r < sheet.Count; r++)
        {
            var name = Cell(r, productCol);
            var stockText = Cell(r, stockCol).Replace(",", "");
            if (name.Length == 0 && stockText.Length == 0)
                continue;
            if (name.Length == 0)
            {
                error = $"Row {r + 1}: Product not found";
                return [];
            }
            if (stockText.Length == 0)
                continue;
            if (!double.TryParse(stockText, NumberStyles.Float, CultureInfo.InvariantCulture, out var stock))
            {
                error = $"Row {r + 1}: {name}: enter the physical stock as a number.";
                return [];
            }
            if (!byName.TryGetValue(name, out var matches))
            {
                error = $"Row {r + 1}: {name}: Product not found in the list loaded.";
                return [];
            }
            foreach (var l in matches)
                values[StockReports.Key(l)] = stock;
        }
        return values;
    }

    /// <summary>"All Products" (product 1) as the desktop selects it; with warehouse-wise stock the first warehouse listed.</summary>
    private static (int Product, int Warehouse) Defaults(StockReportOptions options, int? product, int? warehouse)
    {
        var productId = product ?? (options.Products.Any(p => p.Id == 1) ? 1 : options.Products.FirstOrDefault()?.Id ?? 0);
        var warehouseId = warehouse ?? (options.WarehouseWise ? options.Warehouses.FirstOrDefault()?.Id ?? 0 : 0);
        return (productId, warehouseId);
    }

    private List<string> Heading(string title, StockReportOptions options, int product, int warehouse, string line)
    {
        var p = options.Products.FirstOrDefault(o => o.Id == product)?.Name;
        var w = options.Warehouses.FirstOrDefault(o => o.Id == warehouse)?.Name;
        return new List<string>
        {
            User.FindFirst(ManisheeClaims.CompanyName)?.Value ?? "", title,
            $"Product: {p}" + (w is not null ? $" · Warehouse: {w}" : "") + $" · {line}"
        }.Where(t => t.Length > 0).ToList();
    }

    private string Printed() => $"Printed by {User.Identity?.Name} on {DateTime.Now.ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture)}";

    private async Task<DateTime> TodayInYearAsync(CancellationToken ct)
    {
        var (years, current) = await vouchers.YearsAsync(ct);
        var year = years.FirstOrDefault(y => y.Id == current);
        var today = DateTime.Today;
        return year is null ? today : today < year.Start ? year.Start.Date : today > year.End ? year.End.Date : today;
    }

    /// <summary>"Date range" from the start of the financial year logged into to today ("To Date Cannot Be Below From Date" is the service's).</summary>
    private async Task<(DateTime From, DateTime To, DateTime YearStart)> PeriodAsync(DateTime? from, DateTime? to, CancellationToken ct)
    {
        var (years, current) = await vouchers.YearsAsync(ct);
        var year = years.FirstOrDefault(y => y.Id == current) ?? years.FirstOrDefault();
        var yearStart = (year?.Start ?? new DateTime(DateTime.Today.Year, 4, 1)).Date;
        var start = (from ?? yearStart).Date;
        // Up to today, or the year's end when a past year is selected.
        var end = (to ?? (year is not null && DateTime.Today > year.End ? year.End : DateTime.Today)).Date;
        return (start, end, yearStart);
    }
}
