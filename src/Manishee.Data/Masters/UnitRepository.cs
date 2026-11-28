using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces the Units methods of IUser/UserClass (IUser.cs:2751-2990).</summary>
public interface IUnitRepository : IMasterRepository<UnitMaster>;

public sealed class UnitRepository : IUnitRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public UnitRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        var (prefix, column) = MasterSql.SearchArgs(search, field);
        var sql = $"""
            SELECT fmasterid AS Id, fname AS Name, fcode AS Code,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   CAST(CAST(ROUND(fdecimalpoints, 0) AS int) AS varchar(12)) AS Detail
            FROM fl_unitsmaster
            WHERE fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<UnitMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code,
                   CAST(ROUND(fdecimalpoints, 0) AS int) AS DecimalPoints,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive
            FROM fl_unitsmaster WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<UnitMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("UnitsMasterExists", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("UnitsmasterExistsCode", code, excludeId, ct);

    public async Task<int> InsertAsync(UnitMaster unit, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(unit);
        p.Add("@fmasid", 0, DbType.Int32);  // SP assigns MAX+1 and sets fseqid = fmasterid
        p.AddAudit(userId, now, includeCreation: true);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertUnitsMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(UnitMaster unit, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(unit);
        p.Add("@fmasterid", unit.Id, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: false);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateUnitsMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_unitsmaster WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(UnitMaster unit)
    {
        var p = new DynamicParameters();
        p.Add("@fseqid", unit.SeqId, DbType.Int32);
        p.Add("@fname", unit.Name, DbType.AnsiString, size: 100);
        p.Add("@fcode", unit.Code, DbType.AnsiString, size: 50);
        p.Add("@fdecimalpoints", (double)unit.DecimalPoints, DbType.Double);
        p.Add("@fstatus", unit.IsActive ? 1 : 0, DbType.Int32);
        return p;
    }
}
