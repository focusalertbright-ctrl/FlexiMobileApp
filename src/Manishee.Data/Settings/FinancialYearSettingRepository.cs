using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Settings;

/// <summary>A voucher type's numbering for a financial year (fl_financialyearsetting); Id 0 when none is saved yet.</summary>
/// <param name="BillwiseAdjustment">Index of Manual (0) / selection (1); -1 when not chosen.</param>
public sealed record FinancialYearSettingRow(int Id, string VoucherNo, string Prefix, string Suffix, int BillwiseAdjustment);

/// <summary>A cost center's own numbering for the voucher type and year (fl_financialyearsetting1).</summary>
public sealed record CostCenterNumbering(int CostCenterId, string CostCenter, string VoucherNo, string Prefix, string Suffix, int BillwiseAdjustment);

/// <summary>Admin › FinancialYear Setting (frm_fsetting, Iheader's *financialyearsetting* methods).</summary>
public interface IFinancialYearSettingRepository
{
    /// <summary>
    /// ICommonFunctions.LoadVoucherType: fl_vouchertypes by name, for the licensed modules (menu position 1, or 1 and 2)
    /// and, on version 1.1, only the voucher ranges that version has.
    /// </summary>
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(int modules, bool version11, CancellationToken ct = default);

    /// <summary>LoadFinancialYear: flview_financialYearmastersearch by name.</summary>
    Task<IReadOnlyList<LookupItem>> FinancialYearsAsync(CancellationToken ct = default);

    /// <summary>Getfinancialyearsetting; null when the voucher type has none for the year.</summary>
    Task<FinancialYearSettingRow?> GetAsync(int voucherType, int yearId, CancellationToken ct = default);

    /// <summary>
    /// LoadVoucherTypeDGV + LoadVoucherDetailsForCostcenter: every cost center (not groups) by name with its saved
    /// numbering (empty when none), and whether the cost-center numbering is switched on (Financialcostcenter).
    /// </summary>
    Task<(IReadOnlyList<CostCenterNumbering> Rows, bool Enabled)> CostCentersAsync(int voucherType, int yearId, CancellationToken ct = default);

    /// <summary>
    /// btn_save_Click in one transaction: Insertfinancialyearsetting (none saved yet) or Updatefinancialyearsetting; then
    /// either each cost center's numbering (Insertfinancialyearsetting1, switched on) or UpdateFinancialSetting1Flag
    /// (switched off). Returns the setting's id.
    /// </summary>
    Task<int> SaveAsync(int voucherType, int yearId, FinancialYearSettingRow setting, bool costCenterNumbering, IReadOnlyList<CostCenterNumbering> costCenters,
        CancellationToken ct = default);
}

public sealed class FinancialYearSettingRepository(ICompanyConnectionFactory connections) : IFinancialYearSettingRepository
{
    /// <summary>The version 1.1 voucher ranges (ICommonFunctions.LoadVoucherType).</summary>
    private const string Version11Ranges = """
        ((fvouchertype BETWEEN 3000 AND 3100) OR (fvouchertype BETWEEN 1 AND 100) OR (fvouchertype BETWEEN 101 AND 200) OR (fvouchertype BETWEEN 201 AND 300)
         OR (fvouchertype BETWEEN 301 AND 400) OR (fvouchertype BETWEEN 1001 AND 1100) OR (fvouchertype BETWEEN 3101 AND 3200) OR (fvouchertype BETWEEN 3401 AND 3500)
         OR (fvouchertype BETWEEN 701 AND 800) OR (fvouchertype BETWEEN 3701 AND 3800) OR (fvouchertype BETWEEN 3801 AND 3900) OR (fvouchertype BETWEEN 3201 AND 3300)
         OR (fvouchertype BETWEEN 4101 AND 4200))
        """;

    public async Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(int modules, bool version11, CancellationToken ct = default)
    {
        var where = new List<string> { modules == 1 ? "fmenupostion IN (1)" : "fmenupostion IN (1, 2)" };
        if (version11)
            where.Add(Version11Ranges);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            $"SELECT fvouchertype AS Id, ISNULL(fvouchername, '') AS Name FROM fl_vouchertypes WHERE {string.Join(" AND ", where)} ORDER BY fvouchername",
            cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<LookupItem>> FinancialYearsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT id AS Id, name AS Name FROM flview_financialYearmastersearch WHERE id <> 0 ORDER BY name", cancellationToken: ct))).AsList();
    }

    public async Task<FinancialYearSettingRow?> GetAsync(int voucherType, int yearId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<FinancialYearSettingRow>(new CommandDefinition("""
            SELECT fmasterid AS Id, ISNULL(fvno, '') AS VoucherNo, ISNULL(fprefix, '') AS Prefix, ISNULL(fsuffix, '') AS Suffix,
                   ISNULL(billwiseadjustment, -1) AS BillwiseAdjustment
            FROM fl_financialyearsetting WHERE fvind = @Type AND ffinid = @Year ORDER BY fmasterid
            """, new { Type = voucherType, Year = yearId }, cancellationToken: ct));
    }

    public async Task<(IReadOnlyList<CostCenterNumbering> Rows, bool Enabled)> CostCentersAsync(int voucherType, int yearId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = (await conn.QueryAsync<CostCenterNumbering>(new CommandDefinition("""
            SELECT c.mid AS CostCenterId, ISNULL(c.Name, '') AS CostCenter, ISNULL(s.fvno, '') AS VoucherNo, ISNULL(s.fprefix, '') AS Prefix,
                   ISNULL(s.fsuffix, '') AS Suffix, ISNULL(s.billwiseadjustment, -1) AS BillwiseAdjustment
            FROM flview_costcentermaster c
            LEFT JOIN fl_financialyearsetting1 s ON s.fcostcenterid = c.mid AND s.fvind = @Type AND s.ffinid = @Year
            WHERE c.GrpChk = 0 AND c.mid <> 0
            ORDER BY c.Name
            """, new { Type = voucherType, Year = yearId }, cancellationToken: ct))).AsList();
        var enabled = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT MAX(fcostcenterflag) FROM fl_financialyearsetting1 WHERE fvind = @Type AND ffinid = @Year",
            new { Type = voucherType, Year = yearId }, cancellationToken: ct)) == 1;
        return (rows, enabled);
    }

    public async Task<int> SaveAsync(int voucherType, int yearId, FinancialYearSettingRow setting, bool costCenterNumbering, IReadOnlyList<CostCenterNumbering> costCenters,
        CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fvno", setting.VoucherNo, DbType.AnsiString, size: 100);
        p.Add("@fvind", voucherType, DbType.Int32);
        p.Add("@ffinid", yearId, DbType.Int32);
        p.Add("@fprefix", setting.Prefix, DbType.AnsiString, size: 10);
        p.Add("@fsuffix", setting.Suffix, DbType.AnsiString, size: 10);
        p.Add("@billwiseadjustment", setting.BillwiseAdjustment, DbType.Int32);
        int id;
        if (setting.Id == 0)
        {
            p.Add("@fmasid", 1, DbType.Int32);
            p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfinancialyearsetting", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            id = p.Get<int?>("@fmasterid") ?? 0;
        }
        else
        {
            p.Add("@fmasterid", setting.Id, DbType.Int32);
            p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.Updatefinancialyearsetting", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            id = setting.Id;
        }

        if (costCenterNumbering)
        {
            foreach (var c in costCenters)
            {
                var q = new DynamicParameters();
                q.Add("@fmasid", 1, DbType.Int32);
                q.Add("@fvno", c.VoucherNo, DbType.AnsiString, size: 100);
                q.Add("@fvind", voucherType, DbType.Int32);
                q.Add("@ffinid", yearId, DbType.Int32);
                q.Add("@fprefix", c.Prefix, DbType.AnsiString, size: 10);
                q.Add("@fsuffix", c.Suffix, DbType.AnsiString, size: 10);
                q.Add("@billwiseadjustment", c.BillwiseAdjustment, DbType.Int32);
                q.Add("@fcostcenterid", c.CostCenterId, DbType.Int32);
                q.Add("@fcostcenterflag", 1, DbType.Int32);
                q.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfinancialyearsetting1", q, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
        }
        else
        {
            await conn.ExecuteAsync(new CommandDefinition("UPDATE fl_financialyearsetting1 SET fcostcenterflag = 0 WHERE fvind = @Type AND ffinid = @Year",
                new { Type = voucherType, Year = yearId }, tx, cancellationToken: ct));
        }
        await tx.CommitAsync(ct);
        return id;
    }
}
