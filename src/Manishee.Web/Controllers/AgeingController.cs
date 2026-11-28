using System.Globalization;
using Manishee.Data.Reports;
using Manishee.Domain.Reports;
using Manishee.Services.Reports;
using Manishee.Services.Vouchers;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class AgeingReportViewModel
{
    public required AgeingReport Report { get; init; }
    public required IReadOnlyList<ReportFilterOption> Parties { get; init; }

    /// <summary>Start of the financial year logged into: the financial-year and "As on date" periods count from it.</summary>
    public required DateTime YearStart { get; init; }
}

/// <summary>
/// Report › Receivables / Payables (desktop frm_CustomerBillwiseAgeing): customer or vendor bill-wise ageing and
/// ageing summary for an account or a group, by bill date.
/// </summary>
[Route("Reports/Ageing")]
public sealed class AgeingController(IAgeingReportService reports, IVoucherViewService vouchers) : Controller
{
    /// <summary>The Reports menu entries, in the desktop's order: Receivables then Payables, bill-wise then summary.</summary>
    public static readonly IReadOnlyList<(AgeingSide Side, IReadOnlyList<AgeingView> Views)> Menus =
    [
        (AgeingSide.Receivables, [AgeingView.BillWise, AgeingView.Summary]),
        (AgeingSide.Payables, [AgeingView.BillWise, AgeingView.Summary])
    ];

    [HttpGet("{side}/{view}")]
    /// <remarks>Every row on one page (no paging), ending in the Total row.</remarks>
    public async Task<IActionResult> Index(string side, string view, DateTime? from, DateTime? to, int? party, CancellationToken ct)
    {
        if (!TryParse(side, view, out var s, out var v))
            return NotFound();
        if (!reports.CanView(s))
            return Forbid();
        var parties = await reports.PartiesAsync(s, ct);
        // Opened from the menu: the desktop's SUNDRY DEBTORS / SUNDRY CREDITORS, else the first group listed.
        var partyId = party ?? (parties.Any(p => p.Id == AgeingReports.DefaultParty(s)) ? AgeingReports.DefaultParty(s) : parties.FirstOrDefault()?.Id ?? 0);
        if (partyId > 0 && parties.All(p => p.Id != partyId))
            partyId = 0;
        var (start, end, yearStart) = await PeriodAsync(from, to, ct);
        var report = await reports.RunAsync(s, v, partyId, start, end, ct);
        ViewData["Title"] = report.Title;
        ViewData["WideLayout"] = true;
        return View(new AgeingReportViewModel { Report = report, Parties = parties, YearStart = yearStart });
    }

    /// <summary>The same report as a file: Excel (xlsx), PDF or CSV; every row, the sub totals and the total.</summary>
    [HttpGet("{side}/{view}/Export")]
    public async Task<IActionResult> Export(string side, string view, DateTime? from, DateTime? to, int party, CancellationToken ct, string format = "xlsx")
    {
        if (!TryParse(side, view, out var s, out var v))
            return NotFound();
        if (!reports.CanView(s))
            return Forbid();
        if (!Manishee.Web.Printing.ReportExport.Formats.Contains(format, StringComparer.OrdinalIgnoreCase))
            return BadRequest();
        var parties = await reports.PartiesAsync(s, ct);
        var chosen = parties.FirstOrDefault(p => p.Id == party);
        if (chosen is null)
            return BadRequest();
        var (start, end, _) = await PeriodAsync(from, to, ct);
        var report = await reports.RunAsync(s, v, party, start, end, ct);
        var heading = new List<string>
        {
            User.FindFirst(ManisheeClaims.CompanyName)?.Value ?? "",
            report.Title,
            $"{AgeingReports.PartyLabel(s)}: {chosen.Name} · {start:dd-MM-yyyy} to {end:dd-MM-yyyy} · {report.Result.Rows.Count} row(s)"
        }.Where(t => t.Length > 0).ToList();
        var printed = $"Printed by {User.Identity?.Name} on {DateTime.Now.ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture)}";
        var file = Manishee.Web.Printing.ReportExport.Create(report.Result, format, $"{report.Title.Replace(" ", "")}-{start:yyyyMMdd}-{end:yyyyMMdd}", heading, printed);
        return File(file.Content, file.ContentType, file.FileName);
    }

    private static bool TryParse(string side, string view, out AgeingSide s, out AgeingView v)
    {
        v = default;
        return Enum.TryParse(side, true, out s) && Enum.IsDefined(s) && Enum.TryParse(view, true, out v) && Enum.IsDefined(v)
            && !int.TryParse(side, out _) && !int.TryParse(view, out _);
    }

    /// <summary>
    /// The desktop opens on "Date range" from the start of the financial year logged into to today; a reversed range is swapped.
    /// </summary>
    private async Task<(DateTime From, DateTime To, DateTime YearStart)> PeriodAsync(DateTime? from, DateTime? to, CancellationToken ct)
    {
        var (years, current) = await vouchers.YearsAsync(ct);
        var year = years.FirstOrDefault(y => y.Id == current) ?? years.FirstOrDefault();
        var yearStart = (year?.Start ?? new DateTime(DateTime.Today.Year, 4, 1)).Date;
        var start = (from ?? yearStart).Date;
        // Up to today, or the year's end when a past year is selected.
        var end = (to ?? (year is not null && DateTime.Today > year.End ? year.End : DateTime.Today)).Date;
        if (end < start)
            (start, end) = (end, start);
        return (start, end, yearStart);
    }
}
