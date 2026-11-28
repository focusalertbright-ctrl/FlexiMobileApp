using System.Data.Common;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.Reports;

namespace Manishee.Data.Reports;

/// <summary>
/// Read side of the desktop's Stock Ledger / Stock Summary (frm_stockledger_report) and Stock Reconcilation
/// (frm_stock_reconcilation): their queries as the desktop runs them, with the product / warehouse ids and the dates as
/// values instead of concatenated text.
/// </summary>
public interface IStockReportRepository
{
    /// <summary>LoadProductMasterSITS: every product and group (flview_productmaster), by name (or code when searched by code).</summary>
    Task<IReadOnlyList<ReportFilterOption>> ProductsAsync(CancellationToken ct = default);

    /// <summary>LoadWarehouseSITS: every warehouse and group.</summary>
    Task<IReadOnlyList<ReportFilterOption>> WarehousesAsync(CancellationToken ct = default);

    /// <summary>
    /// LoadChainGroupForReport: a record itself, or for a group every record (not group) below it at any depth.
    /// </summary>
    Task<IReadOnlyList<int>> MembersAsync(StockFilterMaster master, int id, CancellationToken ct = default);

    /// <summary>fl_inventorysettings fenablewarehousestock / fenableserialno ("Maintain warehouse-wise stock", serial numbers).</summary>
    Task<(bool WarehouseWise, bool Serials)> SettingsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<StockLedgerLine>> LedgerAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IReadOnlyList<StockSummaryLine>> SummaryAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime from, DateTime to, CancellationToken ct = default);
    Task<IReadOnlyList<StockReconciliationLine>> ReconciliationAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime asOn, CancellationToken ct = default);
}

public enum StockFilterMaster { Product, Warehouse }

public sealed class StockReportRepository(ICompanyConnectionFactory connections) : IStockReportRepository
{
    private static readonly string LedgerSql = Load("stock-ledger.sql"), SummarySql = Load("stock-summary.sql"), ReconciliationSql = Load("stock-reconciliation.sql");

    private static string Load(string name)
    {
        using var stream = typeof(StockReportRepository).Assembly.GetManifestResourceStream("Manishee.Data.Reports." + name)
            ?? throw new InvalidOperationException($"Embedded {name} missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public Task<IReadOnlyList<ReportFilterOption>> ProductsAsync(CancellationToken ct = default) =>
        OptionsAsync("flview_productmaster", SearchMaster.Product, ct);

    public Task<IReadOnlyList<ReportFilterOption>> WarehousesAsync(CancellationToken ct = default) =>
        OptionsAsync("flview_warehousemaster", SearchMaster.Warehouse, ct);

    private async Task<IReadOnlyList<ReportFilterOption>> OptionsAsync(string view, SearchMaster master, CancellationToken ct)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).ByCode(master);
        return (await conn.QueryAsync<ReportFilterOption>(new CommandDefinition($"""
            SELECT mid AS Id, {MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name, CAST(CASE WHEN GrpChk = 1 THEN 1 ELSE 0 END AS bit) AS IsGroup
            FROM {view} WHERE mid <> 0 ORDER BY {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<int>> MembersAsync(StockFilterMaster master, int id, CancellationToken ct = default)
    {
        var table = master == StockFilterMaster.Product ? "fl_productmaster" : "fl_warehouse";
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<int>(new CommandDefinition($"""
            WITH cte AS (
                SELECT fMasterId, fIsGrp FROM {table} WHERE fMasterId = @Id AND fMasterId <> 0
                UNION ALL
                SELECT i.fMasterId, i.fIsGrp FROM {table} i JOIN cte c ON i.fgrpid = c.fMasterId WHERE i.fMasterId <> i.fgrpid AND i.fMasterId <> 0)
            SELECT DISTINCT fMasterId FROM cte WHERE fIsGrp = 0
            OPTION (MAXRECURSION 200)
            """, new { Id = id }, cancellationToken: ct))).AsList();
    }

    public async Task<(bool WarehouseWise, bool Serials)> SettingsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<(bool, bool)>(new CommandDefinition(
            "SELECT CAST(CASE WHEN fenablewarehousestock = 1 THEN 1 ELSE 0 END AS bit), CAST(CASE WHEN fenableserialno = 1 THEN 1 ELSE 0 END AS bit) FROM fl_inventorysettings",
            cancellationToken: ct));
    }

    /// <summary>
    /// The desktop's filter: "( fprodid in(..))" and, with warehouse-wise stock, "and (fwarehouse in(..))". The ids are the
    /// database's own integers, written as numbers (the lists can be long: a group of thousands of products).
    /// </summary>
    private static string Filter(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses) =>
        $"( fprodid in({string.Join(",", products)}))" + (warehouses is { Count: > 0 } ? $" and (fwarehouse in({string.Join(",", warehouses)}))" : "");

    private async Task<List<IDictionary<string, object?>>> RunAsync(DbConnection conn, string sql, object args, CancellationToken ct) =>
        (await conn.QueryAsync(new CommandDefinition(sql, args, commandTimeout: 600, cancellationToken: ct))).Select(r => (IDictionary<string, object?>)r).ToList();

    private static string S(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToString(v)?.Trim() ?? "" : "";
    private static double F(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToDouble(v) : 0;
    private static long L(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToInt64(v) : 0;

    public async Task<IReadOnlyList<StockLedgerLine>> LedgerAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (products.Count == 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await RunAsync(conn, LedgerSql.Replace("{FILTER}", Filter(products, warehouses)), new { From = from.Date, To = to.Date }, ct);
        var lines = rows.Select(r => new StockLedgerLine(S(r, "date"), S(r, "voucher"), S(r, "voucherno"), F(r, "qtyreceived"), F(r, "qtyrecvalue"),
            F(r, "qtyissue"), F(r, "qtyissuevalue"), F(r, "balance"), F(r, "balvalue"), (int)L(r, "fprodid"), S(r, "warehouse"), (int)L(r, "fwarehouse"),
            L(r, "row"), F(r, "Avg_rate"), (int)L(r, "fvhrindex"), (int)L(r, "fbid"), S(r, "fserialnoid"))).ToList();
        // The voucher of each row, to open it (the desktop's double-click opens frm_salinv by fvhrindex and voucher no).
        var bids = lines.Where(l => l.Bid > 0).Select(l => l.Bid).Distinct().ToArray();
        var headers = new Dictionary<int, int>();
        foreach (var chunk in bids.Chunk(2000))
            foreach (var (bid, hid) in await conn.QueryAsync<(int, int)>(new CommandDefinition("SELECT fbid, fhid FROM fl_data WHERE fbid IN @Bids", new { Bids = chunk }, cancellationToken: ct)))
                headers[bid] = hid;
        return lines.Select(l => l.Bid > 0 && headers.TryGetValue(l.Bid, out var h) ? l with { HeaderId = h } : l).ToList();
    }

    public async Task<IReadOnlyList<StockSummaryLine>> SummaryAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (products.Count == 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await RunAsync(conn, SummarySql.Replace("{FILTER}", Filter(products, warehouses)), new { From = from.Date, To = to.Date }, ct);
        return rows.Select(r => new StockSummaryLine(L(r, "Sno"), S(r, "Warehousename"), S(r, "ProductName"), S(r, "Productcode"), S(r, "Unit"), S(r, "Groupname"),
            F(r, "Opening_qty"), F(r, "Opening_value"), F(r, "received_qty"), F(r, "received_value"), F(r, "Issued_qty"), F(r, "Issued_value"),
            F(r, "balance_qty"), F(r, "balance_value"), F(r, "Avg_rate"), S(r, "fserialnoid"))).ToList();
    }

    public async Task<IReadOnlyList<StockReconciliationLine>> ReconciliationAsync(IReadOnlyList<int> products, IReadOnlyList<int>? warehouses, DateTime asOn, CancellationToken ct = default)
    {
        if (products.Count == 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await RunAsync(conn, ReconciliationSql.Replace("{FILTER}", Filter(products, warehouses)), new { From = asOn.Date }, ct);
        return rows.Select(r => new StockReconciliationLine(L(r, "Sno"), S(r, "ProductName"), S(r, "Unit"), F(r, "Stockinmanishee"), F(r, "Avg_rate"),
            (int)L(r, "fprodid"), (int)L(r, "fwarehouse"), S(r, "Warehousename"))).ToList();
    }
}
