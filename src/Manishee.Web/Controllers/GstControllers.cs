using System.Globalization;
using ClosedXML.Excel;
using Manishee.Domain.Common;
using Manishee.Domain.Gst;
using Manishee.Domain.Masters;
using Manishee.Services.Gst;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Manishee.Web.Controllers;

public sealed class GstConfigurationViewModel
{
    public required GstConfiguration Configuration { get; init; }
    public required GstConfigurationInput Input { get; init; }
    public required IReadOnlyList<GstVoucherMapping> Mappings { get; init; }
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }

    /// <summary>The mapping open in the New / Edit box (frm_gstfield): null = closed, Id 0 = new.</summary>
    public GstVoucherMapping? Mapping { get; init; }
    public string Tab { get; init; } = "company";
}

/// <summary>
/// GST › GST Configuration (frm_gstconfiguration): Company Details (read-only), VoucherType mappings (frm_gstfield), Details
/// (bank and address), Miscellaneous, E_WayBill and E-Invoice.
/// </summary>
public sealed class GstConfigurationController(IGstService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? tab, int? mapping, bool newMapping, CancellationToken ct)
    {
        if (!service.CanView(GstService.ConfigurationRight))
            return Forbid();
        var config = await service.ConfigurationAsync(ct);
        if (!config.Succeeded)
        {
            TempData["Error"] = config.Error;
            return RedirectToAction("Index", "Home");
        }
        GstVoucherMapping? open = newMapping ? new GstVoucherMapping(0, 0, "", "", "") : null;
        if (mapping is > 0)
            open = await service.MappingAsync(mapping.Value, ct);
        return await ShowAsync(config.Value!, config.Value!.Input, open, open is not null ? "vouchers" : tab, ct);
    }

    [HttpPost]
    public async Task<IActionResult> Index([Bind(Prefix = "Input")] GstConfigurationInput input, string? tab, CancellationToken ct)
    {
        if (!service.CanView(GstService.ConfigurationRight))
            return Forbid();
        foreach (var key in ModelState.Keys.Where(k => ModelState[k]!.Errors.Count > 0).ToList())
            ModelState.Remove(key);
        var result = await service.SaveConfigurationAsync(input, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated Sucessfully";
            return RedirectToAction(nameof(Index), new { tab });
        }
        AdminSettingsErrors.Add(ModelState, result, "Input.");
        var config = await service.ConfigurationAsync(ct);
        if (!config.Succeeded)
            return NotFound();
        input.EWayBillPassword = input.EInvoicePassword = null;
        // Open the tab of the first error.
        var first = result.FieldErrors.Keys.FirstOrDefault() ?? "";
        var errorTab = first.StartsWith("EWay", StringComparison.Ordinal) ? "eway" : first.StartsWith("EInvoice", StringComparison.Ordinal) ? "einvoice"
            : first == nameof(input.LegalName) ? "company" : "details";
        return await ShowAsync(config.Value!, input, null, errorTab, ct);
    }

    /// <summary>frm_gstfield Save: a new mapping, or an edited one's nature of document.</summary>
    [HttpPost]
    public async Task<IActionResult> SaveMapping(int id, int voucherType, string? businessType, string? natureOfDocument, CancellationToken ct)
    {
        if (!service.CanView(GstService.ConfigurationRight))
            return Forbid();
        var result = await service.SaveMappingAsync(id, voucherType, businessType, natureOfDocument, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
        {
            TempData["Success"] = id > 0 ? "Updated Sucessfully" : "Saved Sucessfully";
            return RedirectToAction(nameof(Index), new { tab = "vouchers" });
        }
        AdminSettingsErrors.Add(ModelState, result, "Mapping.");
        var config = await service.ConfigurationAsync(ct);
        if (!config.Succeeded)
            return NotFound();
        var stored = id > 0 ? await service.MappingAsync(id, ct) : null;
        var open = new GstVoucherMapping(id, stored?.VoucherType ?? voucherType, stored?.VoucherName ?? "", stored?.BusinessType ?? businessType ?? "", natureOfDocument ?? "");
        return await ShowAsync(config.Value!, config.Value!.Input, open, "vouchers", ct);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteMapping(int id, CancellationToken ct)
    {
        if (!service.CanView(GstService.ConfigurationRight))
            return Forbid();
        var result = await service.DeleteMappingAsync(id, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
            TempData["Success"] = "Deleted Successfully";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index), new { tab = "vouchers" });
    }

    private async Task<IActionResult> ShowAsync(GstConfiguration config, GstConfigurationInput input, GstVoucherMapping? mapping, string? tab, CancellationToken ct)
    {
        ViewData["Title"] = "GST Configuration";
        return View("~/Views/Gst/Configuration.cshtml", new GstConfigurationViewModel
        {
            Configuration = config, Input = input, Mappings = await service.MappingsAsync(ct), VoucherTypes = await service.VoucherTypesAsync(ct),
            Mapping = mapping, Tab = tab is "vouchers" or "details" or "misc" or "eway" or "einvoice" ? tab : "company"
        });
    }
}

/// <summary>Configuration section "Gst".</summary>
public sealed class GstOptions
{
    /// <summary>
    /// The GSTR-1 offline tool template the export fills (the desktop's ReportsDirectory\gstexcel\gstexcelreport.xlsx). Empty:
    /// that file under Printing:ReportsDirectory.
    /// </summary>
    public string OfflineTemplate { get; set; } = "";
}

public sealed class GstOfflineViewModel
{
    public required IReadOnlyList<DateTime> Months { get; init; }
    public DateTime Month { get; init; }
    public string? Template { get; init; }
    public bool TemplateFound { get; init; }
}

/// <summary>
/// GST › GST Offline (frm_gstofflinefilling): the month's sales invoices written into the GSTR-1 offline tool template
/// (sheets b2b,sez,de / b2cl / b2cs / hsn) and downloaded. Only Excel is offered: the desktop's JSON, Quarterly and
/// "Do not Export Product Name" options do nothing.
/// </summary>
public sealed class GstOfflineController(IGstService service, Manishee.Services.Vouchers.IVoucherViewService vouchers,
    IOptions<GstOptions> gstOptions, IOptions<Manishee.Web.Printing.PrintOptions> printOptions, TimeProvider clock) : Controller
{
    private string? TemplatePath()
    {
        var configured = gstOptions.Value.OfflineTemplate.Trim();
        if (configured.Length > 0)
            return configured;
        var reports = printOptions.Value.ReportsDirectory.Trim();
        return reports.Length > 0 ? Path.Combine(reports, "gstexcel", "gstexcelreport.xlsx") : null;
    }

    /// <summary>LoadFinancialYearMonths: the months of the financial year selected in the header.</summary>
    private async Task<IReadOnlyList<DateTime>> MonthsAsync(CancellationToken ct)
    {
        var (years, current) = await vouchers.YearsAsync(ct);
        var year = years.FirstOrDefault(y => y.Id == current);
        return year is null ? [] : GstOfflineSheets.Months(year.Start, year.End);
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!service.CanView(GstService.OfflineRight))
            return Forbid();
        var months = await MonthsAsync(ct);
        return Show(months, months.FirstOrDefault());
    }

    [HttpPost]
    public async Task<IActionResult> Export(DateTime month, CancellationToken ct)
    {
        if (!service.CanView(GstService.OfflineRight))
            return Forbid();
        var months = await MonthsAsync(ct);
        month = new DateTime(month.Year, month.Month, 1);
        if (!months.Contains(month))
        {
            ModelState.AddModelError("", "Select a month of the financial year.");
            return Show(months, months.FirstOrDefault());
        }
        var template = TemplatePath();
        if (template is null || !System.IO.File.Exists(template))
        {
            ModelState.AddModelError("", $"Source file does not exist: {template ?? "(set Gst:OfflineTemplate or Printing:ReportsDirectory)"}");
            return Show(months, month);
        }
        var rows = await service.OfflineRowsAsync(month, ct);
        if (!rows.Succeeded)
            return Forbid();
        using var workbook = new XLWorkbook(template);
        foreach (var (sheet, data) in rows.Value!)
        {
            if (sheet > workbook.Worksheets.Count)
                continue;
            var ws = workbook.Worksheet(sheet);
            // The template's two sample rows: both cleared with no data, the second with one row (the desktop does the
            // same on b2b, b2cs and hsn; b2cl too here, so no sample row is ever exported).
            var first = GstOfflineSheets.FirstDataRow;
            if (data.Count == 0)
                ws.Row(first).Cells().Clear(XLClearOptions.Contents);
            if (data.Count <= 1)
                ws.Row(first + 1).Cells().Clear(XLClearOptions.Contents);
            for (var i = 0; i < data.Count; i++)
                for (var j = 0; j < data[i].Length; j++)
                {
                    var cell = ws.Cell(first + i, j + 1);
                    cell.Value = GstOfflineSheets.Cell(sheet, j, data[i][j]) switch
                    {
                        null => Blank.Value,
                        double d => d,
                        var v => Convert.ToString(v, CultureInfo.InvariantCulture) ?? ""
                    };
                }
        }
        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        // <Month>_<year>_<yyMMddHHmmss>_<GSTIN>.xlsx
        var gstin = new string((await service.ConfiguredGstinAsync(ct)).Where(char.IsLetterOrDigit).ToArray());
        var name = $"{month.ToString("MMMM", CultureInfo.InvariantCulture)}_{month.Year}_{clock.GetLocalNow():yyMMddHHmmss}_{gstin}.xlsx";
        return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name);
    }

    private ViewResult Show(IReadOnlyList<DateTime> months, DateTime month)
    {
        ViewData["Title"] = "GST Offline Filling";
        var template = TemplatePath();
        return View("~/Views/Gst/Offline.cshtml", new GstOfflineViewModel
        {
            Months = months, Month = month, Template = template, TemplateFound = template is not null && System.IO.File.Exists(template)
        });
    }
}
