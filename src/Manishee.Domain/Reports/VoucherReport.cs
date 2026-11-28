using System.Globalization;
using System.Text.RegularExpressions;
using Manishee.Domain.Vouchers;

namespace Manishee.Domain.Reports;

/// <summary>
/// The views of the desktop's voucher report (frm_reportsetting_report): voucher-wise, or a summary by detail line,
/// period or master. Each has its own column list in fl_reportvchcolumn (fcol2 = <see cref="VoucherReportModes.Key"/>).
/// </summary>
public enum VoucherReportMode { Voucher, Detail, Month, Week, Year, Party, Account, Product, CostCenter, Warehouse }

public static class VoucherReportModes
{
    /// <summary>fl_reportvchcolumn.fcol2 / fl_reportconditionsetting.typewise.</summary>
    public static string Key(VoucherReportMode mode) => mode switch
    {
        VoucherReportMode.Voucher => "voucherwise", VoucherReportMode.Detail => "detail", VoucherReportMode.Month => "monthwise",
        VoucherReportMode.Week => "weekwise", VoucherReportMode.Year => "annualwise", VoucherReportMode.Party => "account1",
        VoucherReportMode.Account => "account2", VoucherReportMode.Product => "product", VoucherReportMode.CostCenter => "costcenter",
        _ => "warehouse"
    };

    /// <summary>Views offered for a voucher type: cash vouchers have no product or warehouse (the desktop removes them).</summary>
    public static IReadOnlyList<VoucherReportMode> For(VoucherDefinition type) =>
        Enum.GetValues<VoucherReportMode>()
            .Where(m => type.Kind == VoucherKind.Inventory || m is not (VoucherReportMode.Product or VoucherReportMode.Warehouse))
            .ToList();

    /// <summary>
    /// fl_data.fdebitacc's caption: the party on invoices / bills, the cash or bank account on receipts / payments, the
    /// line's account on journals, contras and opening balances.
    /// </summary>
    public static string DebitLabel(VoucherDefinition type) =>
        type.Kind == VoucherKind.Journal ? "Account" : type.PartyIsDebit ? type.PartyLabel : type.AccountLabel;

    /// <summary>fl_data.fcreditacc's caption; on journal-kind lines the account each line posts against.</summary>
    public static string CreditLabel(VoucherDefinition type) =>
        type.Kind == VoucherKind.Journal ? "Against Account" : type.PartyIsDebit ? type.AccountLabel : type.PartyLabel;

    public static string Title(VoucherReportMode mode, VoucherDefinition type) => mode switch
    {
        VoucherReportMode.Voucher => "Voucher-wise", VoucherReportMode.Detail => "Detail", VoucherReportMode.Month => "Month-wise",
        VoucherReportMode.Week => "Week-wise", VoucherReportMode.Year => "Year-wise", VoucherReportMode.Party => "By " + DebitLabel(type),
        VoucherReportMode.Account => "By " + CreditLabel(type), VoucherReportMode.Product => "By Product",
        VoucherReportMode.CostCenter => "By Cost Center", _ => "By Warehouse"
    };
}

/// <summary>
/// One column of a report view (fl_reportvchcolumn): the source column, caption, order and whether it is totalled;
/// <paramref name="Width"/> is the desktop grid's column width in pixels (fwidth), null when not set.
/// </summary>
public sealed record VoucherReportColumn(int Id, string Name, string Label, int Index, bool Total, bool Visible, string DataType, int? Decimals,
    int? Width = null)
{
    /// <summary>
    /// A text column of flview_datareport or the custom header / extra body tables (address, HSN code, fcustom1, ...):
    /// shown as text, never added up. An empty data type is taken as numeric (older settings rows).
    /// </summary>
    public bool IsText => DataType.Trim().ToLowerInvariant() is "string" or "datetime" or "boolean" or "guid" or "char";
}

/// <summary>The masters a report can be narrowed to; 0 = all. A group includes every member below it.</summary>
/// <param name="SuspendedOnly">
/// frm_reportsetting_report "Suspend Only": only suspended vouchers (fsuspendflg 1). Otherwise suspended and
/// transaction-import (fsuspendflg 3) vouchers are left out, as the desktop does since 2026.
/// </param>
public sealed record VoucherReportFilter(DateTime From, DateTime To, int DebitId = 0, int CreditId = 0, int ProductId = 0, int CostCenterId = 0, int WarehouseId = 0,
    bool SuspendedOnly = false);

/// <summary>One voucher line as the report reads it (the rows of flview_datareport the desktop reports on).</summary>
public sealed class VoucherReportLine
{
    public required int HeaderId { get; init; }
    public required int LineId { get; init; }
    public required int Sequence { get; init; }
    public required string Number { get; init; }
    public required DateTime Date { get; init; }

    /// <summary>fl_data.fsuspendflg: 0 approved, 1 suspended, 3 transaction import.</summary>
    public required int Status { get; init; }

    /// <summary>fl_data.ffirstrowflag = 0: the voucher's first line (footer amounts are shown on it in the detail view).</summary>
    public required bool IsFirst { get; init; }

    public required (int Id, string Name) Debit { get; init; }
    public required (int Id, string Name) Credit { get; init; }
    public required (int Id, string Name) Product { get; init; }
    public required (int Id, string Name) CostCenter { get; init; }
    public required (int Id, string Name) Warehouse { get; init; }
    public string OrderNo { get; init; } = "";

    /// <summary>Numeric columns of the line (fl_data, fl_screendata) and of its voucher's footer (fscreenperN / fscreenvalueN).</summary>
    public required IReadOnlyDictionary<string, double> Values { get; init; }

    /// <summary>
    /// The text columns the report settings show beyond the ones above (flview_datareport's address, unit, HSN code...,
    /// fl_customheader fcustomN, fl_extrabody fextraN), by column name.
    /// </summary>
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();

    public double this[string column] => Values.TryGetValue(column, out var v) ? v : 0;

    public string Text(string column) => Texts.TryGetValue(column, out var t) ? t : "";
}

public sealed record VoucherReportCell(string Text, double? Number = null);

/// <param name="VoucherId">Voucher-wise and detail rows: the voucher (fl_header.hid).</param>
/// <param name="Group">Summary rows: what the row stands for, to open the next view of it (drill-down).</param>
/// <param name="Emphasis">A sub total within the rows (the ageing reports' bold "Sub Total"), shown bold.</param>
public sealed record VoucherReportRow(IReadOnlyList<VoucherReportCell> Cells, int? VoucherId = null, VoucherReportGroupKey? Group = null, bool Emphasis = false);

/// <summary>
/// A summary row's group: the master of a by-customer / product / ... row (<paramref name="MasterId"/>), or the dates a
/// month, week or year row covers (<paramref name="From"/>..<paramref name="To"/>, whole days).
/// </summary>
public sealed record VoucherReportGroupKey(int MasterId = 0, DateTime? From = null, DateTime? To = null);

public sealed record VoucherReportResult(IReadOnlyList<VoucherReportColumn> Columns, IReadOnlyList<VoucherReportRow> Rows, IReadOnlyList<VoucherReportCell?> Totals)
{
    public bool IsNumeric(int column) => Columns[column].DataType.Equals("Double", StringComparison.OrdinalIgnoreCase);

    /// <summary>Summary views (period or master): one point per row for the graph; null for voucher-wise and detail.</summary>
    public VoucherReportChart? Chart { get; init; }
}

/// <summary>A summary row as graphed: its name and net value, and its quantity on inventory vouchers.</summary>
public sealed record VoucherReportChartPoint(string Label, double Value, double Quantity);

/// <param name="ByPeriod">Month, week or year rows (kept in date order); otherwise rows by master.</param>
/// <param name="HasQuantity">Some row has a quantity (inventory vouchers): the graph can show quantity as well as value.</param>
public sealed record VoucherReportChart(IReadOnlyList<VoucherReportChartPoint> Points, bool ByPeriod, bool HasQuantity)
{
    /// <summary>Bars by master past this many are added up as one "Others (n)" bar.</summary>
    public const int Top = 15;

    /// <summary>
    /// The bars as drawn (screen and export alike): periods in date order; masters largest first, the rest past
    /// <see cref="Top"/> as "Others (n)".
    /// </summary>
    public IReadOnlyList<(string Label, double Value)> Bars(bool quantity)
    {
        var all = Points.Select(p => (p.Label, Value: quantity ? p.Quantity : p.Value)).ToList();
        if (ByPeriod)
            return all;
        all = all.OrderByDescending(p => p.Value).ToList();
        if (all.Count <= Top + 1)
            return all;
        var rest = all.Skip(Top).ToList();
        return [.. all.Take(Top), ($"Others ({rest.Count})", Math.Round(rest.Sum(p => p.Value), 3))];
    }
}

/// <summary>
/// Groups report lines into the rows of a view, with correct totals per group: amounts and quantities are summed;
/// the voucher-level amounts (net, round-off, footer) count once per voucher; rates and percentages, and text such as
/// the date or party, are shown only when the whole group shares one value. (The desktop takes the aggregate stored in
/// fl_reportvchcolumn as-is, and its "max" shows a voucher's largest line instead of its total.)
/// </summary>
public static partial class VoucherReportBuilder
{
    private static readonly HashSet<string> NetColumns = new(StringComparer.OrdinalIgnoreCase) { "fscreenvalue16", "fscreenper16" };
    private static readonly HashSet<string> QuantityColumns = new(StringComparer.OrdinalIgnoreCase) { "fqty", "fqty2", "fpostqty", "ffreeqty" };

    public static VoucherReportResult Build(VoucherReportMode mode, IReadOnlyList<VoucherReportColumn> columns, IReadOnlyList<VoucherReportLine> lines,
        Func<VoucherReportLine, double> lineNet)
    {
        var visible = columns.Where(c => c.Visible).OrderBy(c => c.Index).ThenBy(c => c.Id).ToList();
        var groups = Group(mode, lines);
        var rows = groups.Select(g => new VoucherReportRow(
            visible.Select(c => Cell(mode, c, g, lineNet)).ToList(),
            mode is VoucherReportMode.Voucher or VoucherReportMode.Detail ? g.Lines[0].HeaderId : null,
            g.Key is { } k ? new VoucherReportGroupKey(MasterId: k.Id) : g.From is { } from ? new VoucherReportGroupKey(From: from, To: g.To) : null)).ToList();

        var totals = visible.Select((c, i) =>
        {
            if (!c.Total || c.IsText || !IsSummed(c.Name) || rows.Count == 0)
                return null;
            var sum = rows.Sum(r => r.Cells[i].Number ?? 0);
            return new VoucherReportCell(Format(c, sum), sum);
        }).ToList();
        return new VoucherReportResult(visible, rows, totals) { Chart = Chart(mode, groups, lineNet) };
    }

    /// <summary>
    /// The graph of a summary view, whatever columns the view shows: the net as the registers show it (the voucher's
    /// footer net once per voucher, or its lines' net without a footer; product rows their own lines' net) and the quantity.
    /// </summary>
    private static VoucherReportChart? Chart(VoucherReportMode mode, IReadOnlyList<ReportGroup> groups, Func<VoucherReportLine, double> lineNet)
    {
        if (mode is VoucherReportMode.Voucher or VoucherReportMode.Detail)
            return null;
        double Value(ReportGroup g) => mode == VoucherReportMode.Product
            ? g.Lines.Sum(lineNet)
            : g.Lines.GroupBy(l => l.HeaderId).Sum(v => v.First().Values.TryGetValue("fscreenvalue16", out var net) ? net : v.Sum(lineNet));
        var points = groups.Select(g => new VoucherReportChartPoint(
            g.Label ?? (g.Key is { } k && k.Name.Length > 0 ? k.Name : "(none)"), Math.Round(Value(g), 2), Math.Round(g.Lines.Sum(l => l["fqty"]), 3))).ToList();
        return new VoucherReportChart(points, groups.Any(g => g.From is not null), points.Any(p => p.Quantity != 0));
    }

    /// <param name="From">Period rows: the first and last day the period covers.</param>
    private sealed record ReportGroup(string? Label, (int Id, string Name)? Key, IReadOnlyList<VoucherReportLine> Lines, DateTime? From = null, DateTime? To = null);

    private static List<ReportGroup> Group(VoucherReportMode mode, IReadOnlyList<VoucherReportLine> lines)
    {
        var byNumber = lines.OrderBy(l => NumberKey(l.Number), StringComparer.Ordinal).ThenBy(l => l.HeaderId).ThenBy(l => l.Sequence);
        switch (mode)
        {
            case VoucherReportMode.Detail:
                return byNumber.Select(l => new ReportGroup(null, null, [l])).ToList();
            case VoucherReportMode.Voucher:
                return byNumber.GroupBy(l => l.HeaderId).Select(g => new ReportGroup(null, null, g.ToList())).ToList();
            case VoucherReportMode.Month:
                return lines.GroupBy(l => (l.Date.Year, l.Date.Month)).OrderBy(g => g.Key)
                    .Select(g =>
                    {
                        var first = new DateTime(g.Key.Year, g.Key.Month, 1);
                        return new ReportGroup(MonthLabel(g.Key.Year, g.Key.Month), null, g.ToList(), first, first.AddMonths(1).AddDays(-1));
                    }).ToList();
            case VoucherReportMode.Week:
                return lines.GroupBy(l => (l.Date.Year, l.Date.Month, Week: SqlWeek(l.Date))).OrderBy(g => g.Key)
                    .Select(g =>
                    {
                        // The week's days (Sunday to Saturday) that fall in that month, as the row groups them.
                        var (from, to) = SqlWeekDays(g.Key.Year, g.Key.Week);
                        var monthStart = new DateTime(g.Key.Year, g.Key.Month, 1);
                        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                        return new ReportGroup(WeekLabel(g.Key.Year, g.Key.Month, g.Key.Week), null, g.ToList(),
                            from > monthStart ? from : monthStart, to < monthEnd ? to : monthEnd);
                    }).ToList();
            case VoucherReportMode.Year:
                return lines.GroupBy(l => FinancialYearStart(l.Date)).OrderBy(g => g.Key)
                    .Select(g => new ReportGroup($"{g.Key}-{g.Key + 1}", null, g.ToList(), new DateTime(g.Key, 4, 1), new DateTime(g.Key + 1, 3, 31))).ToList();
            default:
                Func<VoucherReportLine, (int Id, string Name)> key = mode switch
                {
                    VoucherReportMode.Party => l => l.Debit,
                    VoucherReportMode.Account => l => l.Credit,
                    VoucherReportMode.Product => l => l.Product,
                    VoucherReportMode.CostCenter => l => l.CostCenter,
                    _ => l => l.Warehouse
                };
                return lines.GroupBy(l => key(l).Id).Select(g => new ReportGroup(null, key(g.First()), g.ToList()))
                    .OrderBy(g => g.Key!.Value.Name, StringComparer.OrdinalIgnoreCase).ThenBy(g => g.Key!.Value.Id).ToList();
        }
    }

    private static VoucherReportCell Cell(VoucherReportMode mode, VoucherReportColumn column, ReportGroup group, Func<VoucherReportLine, double> lineNet)
    {
        var lines = group.Lines;
        var name = column.Name;
        string? Single(Func<VoucherReportLine, string> value)
        {
            var first = value(lines[0]);
            return lines.All(l => value(l) == first) ? first : null;
        }
        VoucherReportCell Text(string? text) => new(text ?? "");
        VoucherReportCell Number(double value) => new(Format(column, value), value);
        // Once per voucher: the voucher-level amount from its first line in the group.
        double PerVoucher(Func<VoucherReportLine, double> value) => lines.GroupBy(l => l.HeaderId).Sum(v => value(v.First()));

        switch (name.ToLowerInvariant())
        {
            case "date":
                return group.Label is { } label ? Text(label) : Text(Single(l => l.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
            case "invoiceno":
                return Text(Single(l => l.Number));
            case "suspendflg":
                return Text(Single(l => StatusText(l.Status)));
            case "fcustomerorderno":
                return Text(Single(l => l.OrderNo));
            case "fdebitacc1" or "fdebitacc":
                return Text(Single(l => l.Debit.Name));
            case "fcreditacc1" or "fcreditacc":
                return Text(Single(l => l.Credit.Name));
            case "fprodid1" or "fprodid":
                return Text(Single(l => l.Product.Name));
            case "fcostcenter1" or "fcostcenter":
                return Text(Single(l => l.CostCenter.Name));
            case "fwarehouse1" or "fwarehouse":
                return Text(Single(l => l.Warehouse.Name));
        }
        // Any other text column (address, HSN code, custom fields): shown when the whole group shares one value.
        if (column.IsText)
            return Text(Single(l => l.Text(name)));

        if (NetColumns.Contains(name))
        {
            // Detail and product rows hold part of a voucher: their net is the lines' own (the add-to-net columns).
            if (mode is VoucherReportMode.Detail or VoucherReportMode.Product)
                return Number(lines.Sum(lineNet));
            return Number(PerVoucher(l => l[name]));
        }
        if (name.StartsWith("fscreen", StringComparison.OrdinalIgnoreCase))
        {
            // Round-off and footer amounts belong to the voucher: on its first line in the detail view, not split by product.
            if (mode == VoucherReportMode.Product)
                return Text("");
            if (mode == VoucherReportMode.Detail)
                return lines[0].IsFirst ? Number(lines[0][name]) : Text("");
            return Number(PerVoucher(l => l[name]));
        }
        if (IsRate(name))
        {
            var first = lines[0][name];
            return lines.All(l => l[name] == first) ? Number(first) : Text("");
        }
        return Number(lines.Sum(l => l[name]));
    }

    /// <summary>The columns <see cref="Cell"/> takes from the line itself (date, number, status, masters), whatever their source.</summary>
    public static bool IsBuiltIn(string name) => name.ToLowerInvariant() is "date" or "invoiceno" or "suspendflg" or "fcustomerorderno"
        or "fdebitacc1" or "fdebitacc" or "fcreditacc1" or "fcreditacc" or "fprodid1" or "fprodid" or "fcostcenter1" or "fcostcenter"
        or "fwarehouse1" or "fwarehouse";

    /// <summary>Columns added up in the totals row: amounts and quantities, not rates or percentages.</summary>
    private static bool IsSummed(string name) => !IsRate(name) && !name.Equals("Date", StringComparison.OrdinalIgnoreCase)
        && !name.Equals("InvoiceNo", StringComparison.OrdinalIgnoreCase) && !name.Equals("suspendflg", StringComparison.OrdinalIgnoreCase)
        && !name.Equals("fcustomerorderno", StringComparison.OrdinalIgnoreCase) && !name.EndsWith("acc1", StringComparison.OrdinalIgnoreCase)
        && !name.EndsWith("acc", StringComparison.OrdinalIgnoreCase) && name is not ("fprodid1" or "fprodid" or "fcostcenter1" or "fcostcenter" or "fwarehouse1" or "fwarehouse");

    private static bool IsRate(string name) => name.Equals("frate", StringComparison.OrdinalIgnoreCase)
        || (name.EndsWith("per", StringComparison.OrdinalIgnoreCase) && !name.StartsWith("fscreen", StringComparison.OrdinalIgnoreCase));

    private static string Format(VoucherReportColumn column, double value)
    {
        if (QuantityColumns.Contains(column.Name))
            return value.ToString("#,##0.###", CultureInfo.InvariantCulture);
        var decimals = Math.Clamp(column.Decimals ?? 2, 0, 6);
        return value.ToString("#,##0." + new string('0', decimals), CultureInfo.InvariantCulture).TrimEnd('.');
    }

    public static string StatusText(int status) => status switch { 0 => "Approved", 1 => "Suspended", 3 => "transaction import", _ => "unknown" };

    /// <summary>The desktop's month label: datename(MONTH) + '-' + year, e.g. "April-2026".</summary>
    public static string MonthLabel(int year, int month) =>
        CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month) + "-" + year.ToString(CultureInfo.InvariantCulture);

    /// <summary>The desktop's week label: year-Month(Nweek), e.g. "2026-April(14week)".</summary>
    public static string WeekLabel(int year, int month, int week) =>
        $"{year}-{CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month)}({week}week)";

    /// <summary>SQL Server DATEPART(WEEK, d) with the default DATEFIRST 7: weeks start on Sunday, 1 January is in week 1.</summary>
    public static int SqlWeek(DateTime date) => (date.DayOfYear - 1 + (int)new DateTime(date.Year, 1, 1).DayOfWeek) / 7 + 1;

    /// <summary>The days of <see cref="SqlWeek"/> week <paramref name="week"/> of a year, kept within that year.</summary>
    public static (DateTime From, DateTime To) SqlWeekDays(int year, int week)
    {
        var jan1 = new DateTime(year, 1, 1);
        var from = jan1.AddDays((week - 1) * 7 - (int)jan1.DayOfWeek);
        var to = from.AddDays(6);
        var dec31 = new DateTime(year, 12, 31);
        return (from < jan1 ? jan1 : from, to > dec31 ? dec31 : to);
    }

    /// <summary>The desktop's year-wise view: financial years from April (2026-2027 for April 2026 to March 2027).</summary>
    public static int FinancialYearStart(DateTime date) => date.Month >= 4 ? date.Year : date.Year - 1;

    /// <summary>Natural order of voucher numbers as the desktop sorts them: the letters before the first digit, then the rest padded.</summary>
    public static string NumberKey(string number)
    {
        var m = FirstDigit().Match(number);
        var prefix = m.Success ? number[..m.Index] : number;
        var rest = m.Success ? number[m.Index..] : "";
        return prefix + "\u0001" + rest.PadLeft(50, '0');
    }

    [GeneratedRegex("[0-9]")]
    private static partial Regex FirstDigit();
}
