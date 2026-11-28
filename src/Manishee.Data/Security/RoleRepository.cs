using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Security;

namespace Manishee.Data.Security;

/// <summary>Replaces Irole / roleClass (Manishee/Irole.cs).</summary>
public interface IRoleRepository
{
    Task<IReadOnlyList<RoleRecord>> ListAsync(CancellationToken ct = default);
    Task<RoleRecord?> GetAsync(int id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);

    /// <summary>SP Insertfl_role. Returns the new id, or 0 when the SP skipped the insert (name exists).</summary>
    Task<int> InsertAsync(string name, string rights, string restricts, CancellationToken ct = default);

    Task<int> UpdateAsync(int id, string name, string rights, string restricts, CancellationToken ct = default);
    Task<int> DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Users assigned to the role (fl_user.RoleId).</summary>
    Task<IReadOnlyList<int>> UserIdsAsync(int roleId, CancellationToken ct = default);
}

public sealed class RoleRepository(ICompanyConnectionFactory connections) : IRoleRepository
{
    private const string Select = """
        SELECT r.froleid AS Id, r.frolename AS Name, r.Rights, r.restricts AS Restricts,
               (SELECT COUNT(*) FROM fl_user u WHERE u.RoleId = r.froleid AND u.fmasterid <> 0) AS UserCount
        FROM fl_role r
        """;

    public async Task<IReadOnlyList<RoleRecord>> ListAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<Row>(new CommandDefinition($"{Select} WHERE r.froleid <> 0 ORDER BY r.frolename", cancellationToken: ct));
        return rows.Select(r => r.ToRecord()).ToList();
    }

    public async Task<RoleRecord?> GetAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync<Row>(new CommandDefinition(
            $"{Select} WHERE r.froleid = @Id AND r.froleid <> 0", new { Id = id }, cancellationToken: ct));
        return row?.ToRecord();
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        connections.ExistsAsync("RoleMasterExists", name, excludeId, ct);

    public async Task<int> InsertAsync(string name, string rights, string restricts, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@froleid", 0, DbType.Int32);  // SP assigns MAX+1
        p.Add("@frolename", name, DbType.AnsiString, size: 100);
        p.Add("@Rights", rights, DbType.AnsiString, size: -1);
        p.Add("@restricts", restricts, DbType.AnsiString, size: -1);
        p.Add("@dataid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_role", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@dataid") ?? 0;
    }

    public async Task<int> UpdateAsync(int id, string name, string rights, string restricts, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE fl_role SET frolename = @Name, Rights = @Rights, restricts = @Restricts WHERE froleid = @Id AND froleid <> 0",
            new { Id = id, Name = new DbString { Value = name, IsAnsi = true, Length = 100 }, Rights = new DbString { Value = rights, IsAnsi = true }, Restricts = new DbString { Value = restricts, IsAnsi = true } },
            cancellationToken: ct));
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        // Was: "delete from fl_role where froleid=" + mid (roleClass.Delete).
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_role WHERE froleid = @Id AND froleid <> 0", new { Id = id }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<int>> UserIdsAsync(int roleId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<int>(new CommandDefinition(
            "SELECT fmasterid FROM fl_user WHERE RoleId = @Id AND fmasterid <> 0", new { Id = roleId }, cancellationToken: ct))).AsList();
    }

    private sealed class Row
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public string? Rights { get; init; }
        public string? Restricts { get; init; }
        public int UserCount { get; init; }

        public RoleRecord ToRecord() => new()
        {
            Id = Id,
            Name = Name?.Trim() ?? "",
            Rights = (Rights ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            Restricts = Restricts ?? "",
            UserCount = UserCount
        };
    }
}
