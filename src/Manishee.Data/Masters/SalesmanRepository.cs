using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces ISales_man/sales_manClass (Manishee/Isales_man.cs). fl_sales has no status or audit columns.</summary>
public interface ISalesmanRepository : IMasterRepository<SalesmanMaster>;

public sealed class SalesmanRepository : ISalesmanRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public SalesmanRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        var (prefix, column) = MasterSql.SearchArgs(search, field);
        var sql = $"""
            SELECT fmasterid AS Id, fname AS Name, fcode AS Code, CAST(1 AS bit) AS IsActive, fmobile AS Detail
            FROM fl_sales
            WHERE fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<SalesmanMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code, fprintname AS PrintName,
                   ISNULL(fcountercode, '') AS CountryCode, fmobile AS Mobile, ISNULL(fextn, '') AS Extension,
                   falterphone AS Phone, fmail AS Email, faddress AS Address, farea AS AreaId, fpincode AS PinCode,
                   fcity AS CityId, fstate AS StateId, fcountry AS CountryId,
                   CAST(fdob AS datetime) AS DateOfBirth, CAST(fannivarsary AS datetime) AS Anniversary
            FROM fl_sales WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<SalesmanMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("salesdupname", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("salesdupcode", code, excludeId, ct);

    public async Task<int> InsertAsync(SalesmanMaster salesman, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(salesman);
        p.Add("@fmasid", 0, DbType.Int32);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.insertsales", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(SalesmanMaster salesman, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(salesman);
        p.Add("@fmasterid", salesman.Id, DbType.Int32);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.updatesales", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_sales WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(SalesmanMaster s)
    {
        var p = new DynamicParameters();
        p.Add("@fseqid", s.SeqId, DbType.Int32);
        p.Add("@fname", s.Name, DbType.AnsiString, size: 100);
        p.Add("@fcode", s.Code, DbType.AnsiString, size: 50);
        p.Add("@fgrpid", 0, DbType.Int32);
        p.Add("@fprintname", s.PrintName, DbType.AnsiString, size: -1);
        p.Add("@fcountercode", s.CountryCode, DbType.AnsiString, size: 50);
        p.Add("@fmobile", s.Mobile, DbType.AnsiString, size: 50);
        p.Add("@fextn", s.Extension, DbType.AnsiString, size: 50);
        p.Add("@falterphone", s.Phone, DbType.AnsiString, size: 50);
        p.Add("@fmail", s.Email, DbType.AnsiString, size: -1);
        p.Add("@fdob", s.DateOfBirth.Date, DbType.Date);
        p.Add("@fannivarsary", s.Anniversary.Date, DbType.Date);
        p.Add("@faddress", s.Address, DbType.AnsiString, size: -1);
        p.Add("@farea", s.AreaId, DbType.Int32);
        p.Add("@fpincode", s.PinCode, DbType.AnsiString, size: -1);
        p.Add("@fcity", s.CityId, DbType.Int32);
        p.Add("@fstate", s.StateId, DbType.Int32);
        p.Add("@fcountry", s.CountryId, DbType.Int32);
        return p;
    }
}
