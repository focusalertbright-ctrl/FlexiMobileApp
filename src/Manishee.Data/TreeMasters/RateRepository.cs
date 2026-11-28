using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.TreeMasters;

namespace Manishee.Data.TreeMasters;

/// <summary>
/// frm_rate_master data access (IRateMaster.GetDgvItemsSelling/Buying, InsertRateMaster, UpdateRateMaster),
/// parameterised. Rows belong to one product, price book, date and kind (1 selling, 2 buying).
/// </summary>
public interface IRateRepository
{
    Task<RateLabels> LabelsAsync(CancellationToken ct = default);

    /// <summary>
    /// Rows shown in a grid, as the desktop loads them: account-wise / cost-center-wise rows with at least
    /// one non-zero rate, or the single overall row.
    /// </summary>
    Task<IReadOnlyList<StoredRateRow>> RowsAsync(int productId, int priceBookId, DateTime date, int kind, RateScope scope, CancellationToken ct = default);

    /// <summary>
    /// Saves both grids in one transaction: updates posted existing rows, inserts new ones, and zeroes
    /// rows of the sheet that are no longer posted (the desktop "removes" a rate by zeroing it; zero rows
    /// are hidden on load). Existing ids not belonging to this sheet are rejected.
    /// </summary>
    Task SaveAsync(int productId, int priceBookId, DateTime date, RateScope scope, int salesTaxId, int purchaseTaxId,
        IReadOnlyList<RateRowWrite> selling, IReadOnlyList<RateRowWrite> buying, CancellationToken ct = default);
}

public sealed class RateRepository(ICompanyConnectionFactory connections) : IRateRepository
{
    private const string RateTable = "fl_ratemaster";

    public async Task<RateLabels> LabelsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            "SELECT * FROM fl_mastersettings WHERE fmasterid = 0", cancellationToken: ct));
        if (row is null || !row.TryGetValue("fisenable", out var enable) || Convert.ToInt32(enable ?? 0) != 1)
            return new RateLabels(RateLabels.DefaultSelling, RateLabels.DefaultBuying);

        string Label(int n, string fallback) =>
            row.TryGetValue($"frate{n}", out var v) && v is string s && s.Trim().Length > 0 ? s.Trim() : fallback;
        return new RateLabels(
            Enumerable.Range(0, 9).Select(i => Label(i + 1, RateLabels.DefaultSelling[i])).ToList(),
            Enumerable.Range(0, 9).Select(i => Label(i + 10, RateLabels.DefaultBuying[i])).ToList());
    }

    public async Task<IReadOnlyList<StoredRateRow>> RowsAsync(int productId, int priceBookId, DateTime date, int kind, RateScope scope, CancellationToken ct = default)
    {
        var filter = scope switch
        {
            RateScope.Account => "AND faccountid <> 0 AND " + AnyRate,
            RateScope.CostCenter => "AND fcostcenterid <> 0 AND " + AnyRate,
            _ => "AND faccountid = 0 AND fcostcenterid = 0"
        };
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<Row>(new CommandDefinition($"""
            SELECT fmasterid, faccountid, fcostcenterid, frate, frate1, frate2, frate3, frate4, frate5, frate6, frate7, frate8, fsalestax, fpurchasetax
            FROM {RateTable}
            WHERE fprodid = @Product AND fpricebookid = @Book AND fdate = @Date AND faccounttype = @Kind {filter}
            ORDER BY fmasterid
            """, new { Product = productId, Book = priceBookId, Date = date.Date, Kind = kind }, cancellationToken: ct));
        return rows.Select(r => r.ToStored()).ToList();
    }

    public async Task SaveAsync(int productId, int priceBookId, DateTime date, RateScope scope, int salesTaxId, int purchaseTaxId,
        IReadOnlyList<RateRowWrite> selling, IReadOnlyList<RateRowWrite> buying, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        foreach (var (kind, rows) in new[] { (RateKinds.Selling, selling), (RateKinds.Buying, buying) })
        {
            // Every row of this sheet (including hidden zero rows), so posted ids can be checked.
            var sheetIds = (await conn.QueryAsync<int>(new CommandDefinition($"""
                SELECT fmasterid FROM {RateTable}
                WHERE fprodid = @Product AND fpricebookid = @Book AND fdate = @Date AND faccounttype = @Kind
                  AND {ScopeFilter(scope)}
                """, new { Product = productId, Book = priceBookId, Date = date.Date, Kind = kind }, tx, cancellationToken: ct))).ToHashSet();

            foreach (var row in rows.Where(r => r.MasterId != 0))
            {
                if (!sheetIds.Contains(row.MasterId))
                    throw new InvalidOperationException($"Rate row {row.MasterId} does not belong to this product, price book and date.");
                await conn.ExecuteAsync(new CommandDefinition($"""
                    UPDATE {RateTable} SET faccountid = @Account, fcostcenterid = @CostCenter,
                        frate = @R0, frate1 = @R1, frate2 = @R2, frate3 = @R3, frate4 = @R4, frate5 = @R5, frate6 = @R6, frate7 = @R7, frate8 = @R8,
                        fsalestax = @SalesTax, fpurchasetax = @PurchaseTax
                    WHERE fmasterid = @Id
                    """, RateParams(row, salesTaxId, purchaseTaxId, new { Id = row.MasterId }), tx, cancellationToken: ct));
            }

            // Rows dropped from the grid are zeroed, as the desktop does (zero rows are hidden on load).
            var kept = rows.Where(r => r.MasterId != 0).Select(r => r.MasterId).ToHashSet();
            var dropped = sheetIds.Where(id => !kept.Contains(id)).ToArray();
            if (dropped.Length > 0 && scope != RateScope.Overall)
                await conn.ExecuteAsync(new CommandDefinition($"""
                    UPDATE {RateTable} SET frate = 0, frate1 = 0, frate2 = 0, frate3 = 0, frate4 = 0, frate5 = 0, frate6 = 0, frate7 = 0, frate8 = 0
                    WHERE fmasterid IN @Ids
                    """, new { Ids = dropped }, tx, cancellationToken: ct));

            foreach (var row in rows.Where(r => r.MasterId == 0))
            {
                var p = new DynamicParameters();
                p.Add("@fmasid", 0, DbType.Int32);  // SP assigns MAX+1
                p.Add("@fprodid", productId, DbType.Int32);
                p.Add("@fpricebookid", priceBookId, DbType.Int32);
                p.Add("@faccountid", row.AccountId, DbType.Int32);
                p.Add("@faccounttype", kind, DbType.Int32);
                p.Add("@fcostcenterid", row.CostCenterId, DbType.Int32);
                p.Add("@fdate", date.Date, DbType.Date);
                p.Add("@frate", row.Rates[0], DbType.Double);
                for (var i = 1; i < RateColumns.Count; i++)
                    p.Add($"@frate{i}", row.Rates[i], DbType.Double);
                p.Add("@fsalestax", salesTaxId, DbType.Int32);
                p.Add("@fpurchasetax", purchaseTaxId, DbType.Int32);
                p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(new CommandDefinition("dbo.InsertRateMaster", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
        }
        await tx.CommitAsync(ct);
    }

    private const string AnyRate = "(frate <> 0 OR frate1 <> 0 OR frate2 <> 0 OR frate3 <> 0 OR frate4 <> 0 OR frate5 <> 0 OR frate6 <> 0 OR frate7 <> 0 OR frate8 <> 0)";

    private static string ScopeFilter(RateScope scope) => scope switch
    {
        RateScope.Account => "faccountid <> 0",
        RateScope.CostCenter => "fcostcenterid <> 0",
        _ => "faccountid = 0 AND fcostcenterid = 0"
    };

    private static DynamicParameters RateParams(RateRowWrite row, int salesTax, int purchaseTax, object extra)
    {
        var p = new DynamicParameters(extra);
        p.Add("@Account", row.AccountId);
        p.Add("@CostCenter", row.CostCenterId);
        for (var i = 0; i < RateColumns.Count; i++)
            p.Add($"@R{i}", row.Rates[i]);
        p.Add("@SalesTax", salesTax);
        p.Add("@PurchaseTax", purchaseTax);
        return p;
    }

    private sealed class Row
    {
        public int fmasterid { get; init; }
        public int faccountid { get; init; }
        public int fcostcenterid { get; init; }
        public double frate { get; init; }
        public double frate1 { get; init; }
        public double frate2 { get; init; }
        public double frate3 { get; init; }
        public double frate4 { get; init; }
        public double frate5 { get; init; }
        public double frate6 { get; init; }
        public double frate7 { get; init; }
        public double frate8 { get; init; }
        public int fsalestax { get; init; }
        public int fpurchasetax { get; init; }

        public StoredRateRow ToStored() => new(fmasterid, faccountid, fcostcenterid,
            [frate, frate1, frate2, frate3, frate4, frate5, frate6, frate7, frate8], fsalestax, fpurchasetax);
    }
}
