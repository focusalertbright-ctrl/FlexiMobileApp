using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces IArea/AreaClass (Manishee/Iarea.cs).</summary>
public interface IAreaRepository : IMasterRepository<AreaMaster>;

public sealed class AreaRepository : IAreaRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public AreaRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        var (prefix, column) = MasterSql.SearchArgs(search, field);
        var sql = $"""
            SELECT fmasterid AS Id, fname AS Name, fcode AS Code,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive, fpin AS Detail
            FROM fl_area
            WHERE fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<AreaMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code, fprintname AS PrintName,
                   faddress AS Address, fpin AS Pin, CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   CAST(fcreationdt AS datetime) AS CreationDate, fcreationtime AS CreationTime
            FROM fl_area WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<AreaMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("areaname", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("areaCode", code, excludeId, ct);

    public async Task<int> InsertAsync(AreaMaster area, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(area);
        p.Add("@fmasid", 0, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: true);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertarea", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(AreaMaster area, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(area);
        p.Add("@fmasterid", area.Id, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: false);
        // Updatearea also SETs the creation columns; the desktop passes "now", we pass the stored values.
        p.Add("@fcreationdt", area.CreationDate.Date, DbType.Date);
        p.Add("@fcreationtime", area.CreationTime, DbType.DateTime);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Updatearea", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_area WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(AreaMaster area)
    {
        var p = new DynamicParameters();
        p.Add("@fseqid", area.SeqId, DbType.Int32);
        p.Add("@fname", area.Name, DbType.AnsiString, size: -1);
        p.Add("@fcode", area.Code, DbType.AnsiString, size: 50);
        p.Add("@fprintname", area.PrintName, DbType.AnsiString, size: -1);
        p.Add("@faddress", area.Address, DbType.AnsiString, size: -1);
        p.Add("@fgrpid", 0, DbType.Int32);
        p.Add("@fpin", area.Pin, DbType.AnsiString, size: 50);
        p.Add("@fstatus", area.IsActive ? 1 : 0, DbType.Int32);
        return p;
    }
}
