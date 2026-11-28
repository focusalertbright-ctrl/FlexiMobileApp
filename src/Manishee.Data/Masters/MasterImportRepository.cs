using System.Data;
using Dapper;
using Manishee.Data.Connections;

namespace Manishee.Data.Masters;

/// <summary>Product rate row an import writes (fl_ratemaster: rate and frate1 … frate8, sales / purchase tax).</summary>
public sealed record MasterImportRate(int Kind, int PriceBookId, DateTime Date, IReadOnlyList<double> Rates, int SalesTaxId, int PurchaseTaxId);

/// <summary>What the desktop's master imports read and write beyond the masters' own Insert / Update procedures.</summary>
public interface IMasterImportRepository
{
    /// <summary>GetMasterIdUsingName: fmasterid of the row with this fname (the first one), 0 when none.</summary>
    Task<int> IdByNameAsync(string table, string name, CancellationToken ct = default);

    /// <summary>GetAccountTypeUsingID: the row's fAccounType (a group's account type for its new rows' fGtype).</summary>
    Task<int> AccountTypeAsync(string table, int id, CancellationToken ct = default);

    /// <summary>
    /// The product's selling (1) or buying (2) rate on the date: updated when the product has one for that kind and date
    /// (updateratemaster / UpdateRateMaster), else added (InsertRateMaster).
    /// </summary>
    Task WriteRateAsync(int productId, MasterImportRate rate, CancellationToken ct = default);

    /// <summary>InsertPaymentTermsMaster's discount and term type, which the Payment Terms screen leaves 0.</summary>
    Task SetPaymentTermExtrasAsync(int id, double discount, int termType, CancellationToken ct = default);
}

public sealed class MasterImportRepository(ICompanyConnectionFactory connections) : IMasterImportRepository
{
    /// <summary>The tables the import screens look names up in.</summary>
    private static readonly HashSet<string> Tables = new(StringComparer.OrdinalIgnoreCase)
    {
        "fl_productmaster", "fl_productype", "fl_productcategory", "fl_productpricebook", "fl_productvaluationmethod", "fl_taxmaster",
        "fl_costcentermaster", "fl_warehouse", "fl_unitsmaster", "fl_area", "fl_city", "fl_state", "fl_country", "fl_paymentterms",
        "fl_customermaster", "fl_shiptomaster", "fl_taxpayer", "fl_businesstype", "fl_accountype", "fl_user"
    };

    private static string Table(string table) =>
        Tables.Contains(table) ? table : throw new ArgumentOutOfRangeException(nameof(table), table, "Not an import lookup table.");

    public async Task<int> IdByNameAsync(string table, string name, CancellationToken ct = default)
    {
        if (name.Length == 0)
            return 0;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            $"SELECT TOP 1 fmasterid FROM {Table(table)} WHERE fname = @Name", new { Name = name }, cancellationToken: ct)) ?? 0;
    }

    public async Task<int> AccountTypeAsync(string table, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            $"SELECT TOP 1 ISNULL(fAccounType, 0) FROM {Table(table)} WHERE fmasterid = @Id", new { Id = id }, cancellationToken: ct)) ?? 0;
    }

    public async Task WriteRateAsync(int productId, MasterImportRate rate, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        double R(int i) => i < rate.Rates.Count ? rate.Rates[i] : 0;
        var existing = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT TOP 1 fmasterid FROM fl_ratemaster WHERE faccounttype = @Kind AND fprodid = @Id AND fdate = @Date",
            new { rate.Kind, Id = productId, Date = rate.Date.Date }, cancellationToken: ct));
        if (existing is { } rateId)
        {
            await conn.ExecuteAsync(new CommandDefinition("""
                UPDATE fl_ratemaster SET faccountid = 0, fcostcenterid = 0, frate = @R0, frate1 = @R1, frate2 = @R2, frate3 = @R3, frate4 = @R4,
                    frate5 = @R5, frate6 = @R6, frate7 = @R7, frate8 = @R8, fsalestax = @SalesTax, fpurchasetax = @PurchaseTax
                WHERE fmasterid = @RateId
                """, new
            {
                R0 = R(0), R1 = R(1), R2 = R(2), R3 = R(3), R4 = R(4), R5 = R(5), R6 = R(6), R7 = R(7), R8 = R(8),
                SalesTax = rate.SalesTaxId, PurchaseTax = rate.PurchaseTaxId, RateId = rateId
            }, cancellationToken: ct));
            return;
        }
        var p = new DynamicParameters();
        p.Add("@fmasid", 1);
        p.Add("@fprodid", productId);
        p.Add("@fpricebookid", rate.PriceBookId);
        p.Add("@faccountid", 0);
        p.Add("@faccounttype", rate.Kind);
        p.Add("@fcostcenterid", 0);
        p.Add("@fdate", rate.Date.Date, DbType.Date);
        p.Add("@frate", R(0));
        for (var i = 1; i <= 8; i++)
            p.Add($"@frate{i}", R(i));
        p.Add("@fsalestax", rate.SalesTaxId);
        p.Add("@fpurchasetax", rate.PurchaseTaxId);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertRateMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetPaymentTermExtrasAsync(int id, double discount, int termType, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE fl_paymentterms SET fdiscount = @Discount, ftermtype = @TermType WHERE fmasterid = @Id AND fmasterid <> 0",
            new { Id = id, Discount = discount, TermType = termType }, cancellationToken: ct));
    }
}
