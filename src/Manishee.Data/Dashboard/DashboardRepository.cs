using Dapper;
using Manishee.Data.Connections;

namespace Manishee.Data.Dashboard;

public sealed record MonthAmount(int Year, int Month, string Label, double Sales, double Purchase);
public sealed record VoucherStat(int Type, string Name, int Approved, int Suspended)
{
    public int Total => Approved + Suspended;
}
public sealed record Reminder(int Id, string Name, string Description, DateTime Date);

/// <summary>The desktop's main-window dashboard (Form1 + IChartSettings): charts, voucher statistics, reminders.</summary>
public interface IDashboardRepository
{
    /// <summary>fl_userdashboard.fdashboard (the "Show dashboard" tick on the Users screen).</summary>
    Task<bool> ShowDashboardAsync(int userId, CancellationToken ct = default);

    /// <summary>fl_chartsettings.fcharttype: 1 = sales chart, 2 = sales vs purchase (one of <see cref="DashboardRepository.ChartTypes"/>).</summary>
    Task<string> ChartTypeAsync(int chart, CancellationToken ct = default);
    Task SetChartTypeAsync(int chart, string chartType, CancellationToken ct = default);

    /// <summary>
    /// The web's 3D look for a chart: on by default, off only once switched off (fl_chartsettings.fextra1 = "2D").
    /// Kept apart from fcharttype, which the desktop parses as a SeriesChartType (3D is not one of them); the desktop
    /// does not read fextra1.
    /// </summary>
    Task<bool> Chart3DAsync(int chart, CancellationToken ct = default);
    Task SetChart3DAsync(int chart, bool threeD, CancellationToken ct = default);

    /// <summary>Monthly sales invoice and purchase bill totals (net, approved) of a financial year.</summary>
    Task<IReadOnlyList<MonthAmount>> MonthlyAsync(int financialYearId, CancellationToken ct = default);

    /// <summary>IChartSettings.LoadVoucherStatics: approved / suspended vouchers per type.</summary>
    Task<IReadOnlyList<VoucherStat>> VoucherStatsAsync(int financialYearId, CancellationToken ct = default);

    /// <summary>IChartSettings.LoadRemender: reminders within their "remind before" days.</summary>
    Task<IReadOnlyList<Reminder>> RemindersAsync(DateTime today, CancellationToken ct = default);
}

public sealed class DashboardRepository(ICompanyConnectionFactory connections) : IDashboardRepository
{
    /// <summary>
    /// The chart types offered, stored by their .NET SeriesChartType name: the desktop reads fl_chartsettings.fcharttype
    /// with Enum.Parse(SeriesChartType), so it draws the same type. Label is what the dropdown shows.
    /// </summary>
    public static readonly IReadOnlyList<(string Name, string Label)> ChartTypeOptions =
    [
        ("Column", "Column"), ("StackedColumn", "Stacked Column"), ("Bar", "Bar"), ("StackedBar", "Stacked Bar"),
        ("Line", "Line"), ("Spline", "Spline (smooth line)"), ("StepLine", "Step Line"), ("Point", "Point"),
        ("Area", "Area"), ("SplineArea", "Spline Area"), ("StackedArea", "Stacked Area"),
        ("Pie", "Pie"), ("Doughnut", "Doughnut"), ("Radar", "Radar")
    ];

    public static readonly string[] ChartTypes = ChartTypeOptions.Select(o => o.Name).ToArray();

    public async Task<bool> ShowDashboardAsync(int userId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT TOP 1 fdashboard FROM fl_userdashboard WHERE fuserid = @U", new { U = userId }, cancellationToken: ct)) == 1;
    }

    public async Task<string> ChartTypeAsync(int chart, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var t = await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            "SELECT TOP 1 fcharttype FROM fl_chartsettings WHERE ftype = @T", new { T = chart }, cancellationToken: ct));
        return ChartTypes.FirstOrDefault(c => string.Equals(c, t?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? (chart == 1 ? "Line" : "Bar");
    }

    public async Task SetChartTypeAsync(int chart, string chartType, CancellationToken ct = default)
    {
        if (!ChartTypes.Contains(chartType) || chart is not (1 or 2))
            throw new ArgumentOutOfRangeException(nameof(chartType));
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE fl_chartsettings SET fcharttype = @C WHERE ftype = @T", new { C = chartType, T = chart }, cancellationToken: ct));
    }

    /// <summary>The types drawn with depth when 3D is on (the others are flat either way).</summary>
    public static readonly string[] ThreeDTypes = ["Column", "StackedColumn", "Bar", "StackedBar", "Pie", "Doughnut"];

    public async Task<bool> Chart3DAsync(int chart, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var v = await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            "SELECT TOP 1 fextra1 FROM fl_chartsettings WHERE ftype = @T", new { T = chart }, cancellationToken: ct));
        // Never set (blank) means 3D; only an explicit "2D" is flat.
        return !string.Equals(v?.Trim(), "2D", StringComparison.OrdinalIgnoreCase);
    }

    public async Task SetChart3DAsync(int chart, bool threeD, CancellationToken ct = default)
    {
        if (chart is not (1 or 2))
            throw new ArgumentOutOfRangeException(nameof(chart));
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE fl_chartsettings SET fextra1 = @V WHERE ftype = @T", new { V = threeD ? "3D" : "2D", T = chart }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<MonthAmount>> MonthlyAsync(int financialYearId, CancellationToken ct = default)
    {
        // The desktop sums the footer net over every line row (a 3-line invoice counts 3 times); here each voucher counts
        // once, on its first row.
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<MonthAmount>(new CommandDefinition("""
            SELECT YEAR(d.fdate) AS Year, MONTH(d.fdate) AS Month, LEFT(DATENAME(MONTH, MIN(d.fdate)), 3) + ' ' + RIGHT(DATENAME(YEAR, MIN(d.fdate)), 2) AS Label,
                   SUM(CASE WHEN d.fvchindex = 3000 THEN f.fscreenvalue16 ELSE 0 END) AS Sales,
                   SUM(CASE WHEN d.fvchindex = 1 THEN f.fscreenvalue16 ELSE 0 END) AS Purchase
            FROM fl_data d JOIN fl_screenfooter f ON f.fscreenid = d.fhid
            WHERE d.fvchindex IN (3000, 1) AND d.ffinid = @Year AND d.fsuspendflg = 0 AND d.ffirstrowflag = 0
            GROUP BY YEAR(d.fdate), MONTH(d.fdate)
            ORDER BY YEAR(d.fdate), MONTH(d.fdate)
            """, new { Year = financialYearId }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<VoucherStat>> VoucherStatsAsync(int financialYearId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<VoucherStat>(new CommandDefinition("""
            SELECT v.fvouchertype AS Type, v.fvouchername AS Name,
                   (SELECT COUNT(*) FROM fl_data d WHERE d.fvchindex = v.fvouchertype AND d.fsuspendflg = 0 AND d.ffirstrowflag = 0 AND d.ffinid = @Year) AS Approved,
                   (SELECT COUNT(*) FROM fl_data d WHERE d.fvchindex = v.fvouchertype AND d.fsuspendflg = 1 AND d.ffirstrowflag = 0 AND d.ffinid = @Year) AS Suspended
            FROM fl_vouchertypes v
            ORDER BY v.fvouchertype
            """, new { Year = financialYearId }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Reminder>> RemindersAsync(DateTime today, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<Reminder>(new CommandDefinition("""
            SELECT fmasterid AS Id, ISNULL(fname, '') AS Name, ISNULL(fdescription, '') AS Description, fremainderdate AS Date
            FROM fl_remainder
            WHERE DATEDIFF(day, @Today, fremainderdate) <= fperiodicbefore
            ORDER BY fremainderdate, fname
            """, new { Today = today.Date }, cancellationToken: ct));
        return rows.AsList();
    }
}
