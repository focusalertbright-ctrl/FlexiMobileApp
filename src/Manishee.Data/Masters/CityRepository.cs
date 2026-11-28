using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces the City methods of IUser/UserClass (IUser.cs:1664-1907).</summary>
public interface ICityRepository : IMasterRepository<CityMaster>;

public sealed class CityRepository : ICityRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public CityRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        // Reads fl_city rather than flview_citymastersearch: the view hides inactive cities,
        // which made them impossible to reactivate from the desktop grid.
        var (prefix, column) = MasterSql.SearchArgs(search, field, "c.fname", "c.fcode");
        var sql = $"""
            SELECT c.fmasterid AS Id, c.fname AS Name, c.fcode AS Code,
                   CAST(CASE WHEN ISNULL(c.fstatus, 0) <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   ISNULL(s.fname, '') AS Detail
            FROM fl_city c
            LEFT JOIN fl_state s ON s.fmasterid = c.fstate
            WHERE c.fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<CityMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code, fstate AS StateId, fcountry AS CountryId,
                   CAST(CASE WHEN ISNULL(fstatus, 0) <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive
            FROM fl_city WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<CityMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("CityMasterExists", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("CitymasterExistsCode", code, excludeId, ct);

    public async Task<int> InsertAsync(CityMaster city, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(city);
        p.Add("@fmasid", 0, DbType.Int32);  // SP assigns MAX+1 (and its own fseqid)
        p.AddAudit(userId, now, includeCreation: true);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertCity", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(CityMaster city, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(city);
        p.Add("@fmasterid", city.Id, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: false);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateCity", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_city WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(CityMaster city)
    {
        var p = new DynamicParameters();
        // The desktop sends 0 on update, which wipes fseqid; we send the stored value back.
        p.Add("@fseqid", city.SeqId, DbType.Int32);
        p.Add("@fname", city.Name, DbType.AnsiString, size: 100);
        p.Add("@fcode", city.Code, DbType.AnsiString, size: 50);
        p.Add("@fgrpid", 0, DbType.Int32);
        p.Add("@fstate", city.StateId, DbType.Int32);
        p.Add("@fcountry", city.CountryId, DbType.Int32);
        p.Add("@fstatus", city.IsActive ? 1 : 0, DbType.Int32);
        return p;
    }
}
