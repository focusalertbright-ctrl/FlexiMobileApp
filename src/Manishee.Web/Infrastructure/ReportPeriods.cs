namespace Manishee.Web.Infrastructure;

/// <summary>
/// The report period presets, as the desktop's date list (cmb_dtformat) and in its order. Picking one fills From and
/// To in the browser (wwwroot/js/report-page.js); the choice rides along in "range" so it still shows after Show and on paging.
/// </summary>
public static class ReportPeriods
{
    public static readonly IReadOnlyList<(string Key, string Label)> Ranges =
    [
        ("range", "Date range"), ("asOn", "As on date"), ("month", "Current month"), ("prevMonth", "Previous month"),
        ("week", "Current week"), ("prevWeek", "Previous week"), ("today", "Today"), ("year", "Current year"),
        ("prevYear", "Previous year"), ("fy", "Current financial year"), ("prevFy", "Previous financial year"),
        ("yesterday", "Yesterday"), ("quarter", "Current quarter"), ("prevQuarter", "Previous quarter")
    ];

    public static bool IsKnown(string key) => Ranges.Any(r => r.Key == key);
}
