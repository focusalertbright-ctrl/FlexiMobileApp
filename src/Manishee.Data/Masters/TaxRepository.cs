using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces the Tax Master methods of IUser/UserClass (IUser.cs:2281-2750).</summary>
public interface ITaxRepository : IMasterRepository<TaxMaster>;

public sealed class TaxRepository : ITaxRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public TaxRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        var (prefix, column) = MasterSql.SearchArgs(search, field);
        var sql = $"""
            SELECT fmasterid AS Id, fname AS Name, fcode AS Code,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   CASE ftaxtype WHEN 0 THEN 'Taxable' WHEN 1 THEN 'Non-Taxable' WHEN 2 THEN 'Exempted Tax'
                                 WHEN 3 THEN 'Nil Tax' WHEN 4 THEN 'RCM' ELSE '' END
                     + N' · ' + CONCAT(fCGST, ' / ', fSGST, ' / ', fIGST)
                     + CASE WHEN fCESS <> 0 THEN CONCAT(' + cess ', fCESS) ELSE '' END AS Detail
            FROM fl_taxmaster
            WHERE fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<TaxMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code, fprintname AS PrintName,
                   ftamilname AS TamilName, ftaxtype AS TaxType, fCGST AS Cgst, fSGST AS Sgst, fIGST AS Igst, fCESS AS Cess,
                   ftax1, ftax2, ftax3, ftax4, ftax5, ftax6, ftax7, ftax8, ftax9, ftax10,
                   ftaxvoucher AS TaxVoucher, CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive
            FROM fl_taxmaster WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync<TaxRow>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        return row is null ? null : new TaxMaster
        {
            Id = row.Id, SeqId = row.SeqId, Name = row.Name, Code = row.Code, PrintName = row.PrintName,
            TamilName = row.TamilName, TaxType = row.TaxType, Cgst = row.Cgst, Sgst = row.Sgst, Igst = row.Igst,
            Cess = row.Cess, TaxVoucher = row.TaxVoucher, IsActive = row.IsActive,
            ExtraTaxes = [row.ftax1, row.ftax2, row.ftax3, row.ftax4, row.ftax5, row.ftax6, row.ftax7, row.ftax8, row.ftax9, row.ftax10]
        };
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("TaxMasterExists", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("TaxmasterExistsCode", code, excludeId, ct);

    public async Task<int> InsertAsync(TaxMaster tax, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(tax);
        p.Add("@fmasid", 0, DbType.Int32);  // SP assigns MAX+1 and fseqid = fmasterid
        p.AddAudit(userId, now, includeCreation: true);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertTaxMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(TaxMaster tax, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(tax);
        p.Add("@fmasterid", tax.Id, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: false);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateTaxMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        // Was: "delete from fl_taxmaster where fmasterid=" + mid (IUser.DeleteTaxMaster).
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_taxmaster WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(TaxMaster tax)
    {
        var p = new DynamicParameters();
        p.Add("@fseqid", tax.SeqId, DbType.Int32);
        p.Add("@fname", tax.Name, DbType.AnsiString, size: 100);
        p.Add("@fcode", tax.Code, DbType.AnsiString, size: 50);
        p.Add("@fgrpid", 0, DbType.Int32);
        p.Add("@fprintname", tax.PrintName, DbType.AnsiString, size: -1);
        p.Add("@ftamilname", tax.TamilName, DbType.AnsiString, size: 100);
        p.Add("@ftaxtype", tax.TaxType, DbType.Int32);
        p.Add("@fCGST", tax.Cgst, DbType.Double);
        p.Add("@fSGST", tax.Sgst, DbType.Double);
        p.Add("@fIGST", tax.Igst, DbType.Double);
        p.Add("@fCESS", tax.Cess, DbType.Double);
        for (var i = 0; i < 10; i++)
            p.Add($"@ftax{i + 1}", i < tax.ExtraTaxes.Count ? tax.ExtraTaxes[i] : 0d, DbType.Double);
        p.Add("@ftaxvoucher", tax.TaxVoucher, DbType.Int32);
        p.Add("@fstatus", tax.IsActive ? 1 : 0, DbType.Int32);
        return p;
    }

    private sealed class TaxRow
    {
        public int Id { get; init; }
        public int SeqId { get; init; }
        public string Name { get; init; } = "";
        public string Code { get; init; } = "";
        public string PrintName { get; init; } = "";
        public string TamilName { get; init; } = "";
        public int TaxType { get; init; }
        public double Cgst { get; init; }
        public double Sgst { get; init; }
        public double Igst { get; init; }
        public double Cess { get; init; }
        public double ftax1 { get; init; }
        public double ftax2 { get; init; }
        public double ftax3 { get; init; }
        public double ftax4 { get; init; }
        public double ftax5 { get; init; }
        public double ftax6 { get; init; }
        public double ftax7 { get; init; }
        public double ftax8 { get; init; }
        public double ftax9 { get; init; }
        public double ftax10 { get; init; }
        public int TaxVoucher { get; init; }
        public bool IsActive { get; init; }
    }
}
