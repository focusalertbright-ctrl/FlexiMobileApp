using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Security;

namespace Manishee.Data.Security;

/// <summary>
/// Login and access queries. Every method takes the company database explicitly because
/// it runs before (or while) the auth cookie is read, when no company is in context yet.
/// </summary>
public interface IUserRepository
{
    /// <summary>SP userlogincheck: user id (0 = bad credentials) and Block_User flag.</summary>
    Task<(int UserId, bool IsBlocked)> CheckCredentialsAsync(string database, string userName, string password, CancellationToken ct = default);

    /// <summary>fl_user + fl_role for the user, or null if the user no longer exists.</summary>
    Task<UserAccess?> GetAccessAsync(string database, int userId, CancellationToken ct = default);

    /// <summary>SP GetFinanceIDForCompany + GetAccountingNameUsingID. Id 0 = company setup incomplete.</summary>
    Task<(int Id, string Name)> GetFinancialYearAsync(string database, CancellationToken ct = default);

    /// <summary>SP InsertLogindetails (fl_logindetails audit row).</summary>
    Task RecordLoginAsync(string database, UserAccess user, string ipAddress, DateTime now, CancellationToken ct = default);

    /// <summary>The name of a financial year of the company (fl_finacialyear), or null when it does not exist.</summary>
    Task<string?> FinancialYearNameAsync(string database, int id, CancellationToken ct = default);
}

public sealed class UserRepository : IUserRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public UserRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<(int UserId, bool IsBlocked)> CheckCredentialsAsync(string database, string userName, string password, CancellationToken ct = default)
    {
        // Passwords are stored as plain text and compared case-sensitively by the SP; kept as-is
        // so the desktop app and web app share the same credentials during the migration.
        var p = new DynamicParameters();
        p.Add("@fname", userName, DbType.AnsiString, size: 100);
        p.Add("@pass", password, DbType.AnsiString, size: 100);
        p.Add("@masid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        p.Add("@block_user", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(database, ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.userlogincheck", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return (p.Get<int?>("@masid") ?? 0, (p.Get<int?>("@block_user") ?? 0) == 1);
    }

    public async Task<UserAccess?> GetAccessAsync(string database, int userId, CancellationToken ct = default)
    {
        // Replaces Getuser (which re-sends the password) and RoleInfo's concatenated
        // "select ... from fl_role where froleid=" + roleid (ICommonFunctions.cs:18083).
        const string sql = """
            SELECT u.fmasterid AS UserId, u.fname AS UserName, u.Block_User AS BlockUser,
                   u.RoleId, r.frolename AS RoleName, r.Rights
            FROM fl_user u
            LEFT JOIN fl_role r ON r.froleid = u.RoleId
            WHERE u.fmasterid = @UserId AND u.fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(database, ct);
        var row = await conn.QuerySingleOrDefaultAsync<UserRow>(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));
        return row is null ? null : new UserAccess
        {
            UserId = row.UserId,
            UserName = row.UserName ?? "",
            IsBlocked = row.BlockUser == 1,
            RoleId = row.RoleId ?? 0,
            RoleName = row.RoleName ?? "",
            Rights = UserAccess.ParseRights(row.Rights)
        };
    }

    public async Task<(int Id, string Name)> GetFinancialYearAsync(string database, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(database, ct);

        var idParams = new DynamicParameters();
        idParams.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.GetFinanceIDForCompany", idParams, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        var id = idParams.Get<int?>("@status") ?? 0;
        if (id == 0)
            return (0, "");

        var nameParams = new DynamicParameters();
        nameParams.Add("@fmasid", id, DbType.Int32);
        nameParams.Add("@fname", dbType: DbType.AnsiString, size: -1, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.GetAccountingNameUsingID", nameParams, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return (id, nameParams.Get<string?>("@fname") ?? "");
    }

    public async Task<string?> FinancialYearNameAsync(string database, int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(database, ct);
        return await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            "SELECT fname FROM fl_finacialyear WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    public async Task RecordLoginAsync(string database, UserAccess user, string ipAddress, DateTime now, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@fuserid", user.UserId, DbType.Int32);
        p.Add("@fusername", Truncate(user.UserName), DbType.AnsiString, size: 100);
        p.Add("@froleid", user.RoleId, DbType.Int32);
        p.Add("@fsystemname", "Web", DbType.AnsiString, size: 100);
        p.Add("@fstatus", "Active", DbType.AnsiString, size: 100);
        p.Add("@flogintime", now, DbType.DateTime);
        p.Add("@floginmode", "Web", DbType.AnsiString, size: 100);
        p.Add("@fcompanycode", database, DbType.AnsiString, size: 100);
        p.Add("@fipaddress", Truncate(ipAddress), DbType.AnsiString, size: 100);
        p.Add("@frstatus", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(database, ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertLogindetails", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    private static string Truncate(string value) => value.Length <= 100 ? value : value[..100];

    private sealed class UserRow
    {
        public int UserId { get; init; }
        public string? UserName { get; init; }
        public int? BlockUser { get; init; }
        public int? RoleId { get; init; }
        public string? RoleName { get; init; }
        public string? Rights { get; init; }
    }
}
