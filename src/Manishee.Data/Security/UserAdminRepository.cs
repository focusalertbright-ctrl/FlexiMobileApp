using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Security;
using System.Data.Common;

namespace Manishee.Data.Security;

/// <summary>Replaces IUser / userClass (Manishee/IUser.cs) for the Users screen. Never selects pass / email_password.</summary>
public interface IUserAdminRepository
{
    Task<IReadOnlyList<UserRecord>> ListAsync(string? search, CancellationToken ct = default);
    Task<UserRecord?> GetAsync(int id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);
    Task<byte[]?> ImageAsync(int id, bool signature, CancellationToken ct = default);

    /// <summary>SP InsertUser plus the fl_userdashboard row. Returns the new id, or 0 when the SP skipped it (name exists).</summary>
    Task<int> InsertAsync(UserWrite user, CancellationToken ct = default);

    Task<int> UpdateAsync(UserWrite user, CancellationToken ct = default);

    /// <summary>Deletes the user and its dashboard row. Throws SqlException 547 when other rows reference the user.</summary>
    Task<int> DeleteAsync(int id, CancellationToken ct = default);
}

public sealed class UserAdminRepository(ICompanyConnectionFactory connections) : IUserAdminRepository
{
    private const string Select = """
        SELECT u.fmasterid AS Id, u.fname AS Name, u.email AS Email,
               CAST(CASE WHEN u.email_password <> '' THEN 1 ELSE 0 END AS bit) AS HasEmailPassword,
               ISNULL(u.fcountrycode, '') AS CountryCode, u.Mobile, ISNULL(u.fextn, '') AS Extn, u.Phone,
               CAST(CASE WHEN u.Block_User = 1 THEN 1 ELSE 0 END AS bit) AS IsBlocked,
               u.fcostcenter AS CostCenterId, u.fwarehouse AS WarehouseId, u.RoleId, ISNULL(r.frolename, '') AS RoleName,
               CAST(CASE WHEN d.fdashboard = 1 THEN 1 ELSE 0 END AS bit) AS ShowDashboard,
               CAST(CASE WHEN DATALENGTH(u.Photo) > 0 THEN 1 ELSE 0 END AS bit) AS HasPhoto,
               CAST(CASE WHEN DATALENGTH(u.Signatures) > 0 THEN 1 ELSE 0 END AS bit) AS HasSignature
        FROM fl_user u
        LEFT JOIN fl_role r ON r.froleid = u.RoleId AND r.froleid <> 0
        LEFT JOIN fl_userdashboard d ON d.fuserid = u.fmasterid
        WHERE u.fmasterid <> 0
        """;

    public async Task<IReadOnlyList<UserRecord>> ListAsync(string? search, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var filter = string.IsNullOrWhiteSpace(search) ? "" : " AND u.fname LIKE @Search ESCAPE '\\'";
        var rows = await conn.QueryAsync<UserRecord>(new CommandDefinition(
            $"{Select}{filter} ORDER BY u.fname", new { Search = MasterSql.EscapeLike(search?.Trim() ?? "") + "%" }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<UserRecord?> GetAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<UserRecord>(new CommandDefinition($"{Select} AND u.fmasterid = @Id", new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        connections.ExistsAsync("UserMasterExists", name, excludeId, ct);

    public async Task<byte[]?> ImageAsync(int id, bool signature, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var bytes = await conn.ExecuteScalarAsync<byte[]?>(new CommandDefinition(
            $"SELECT {(signature ? "Signatures" : "Photo")} FROM fl_user WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
        return bytes is { Length: > 0 } ? bytes : null;
    }

    public async Task<int> InsertAsync(UserWrite user, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fmasid", 0);
        p.Add("@fname", user.Name, DbType.AnsiString, size: 70);
        p.Add("@empid", 0);
        p.Add("@password", user.Password, DbType.AnsiString, size: 70);
        p.Add("@confirmpassword", user.Password, DbType.AnsiString, size: 70);
        p.Add("@email", user.Email, DbType.AnsiString, size: 150);
        p.Add("@emailpassword", user.EmailPassword ?? "", DbType.AnsiString, size: 70);
        p.Add("@fcountrycode", user.CountryCode, DbType.AnsiString, size: 50);
        p.Add("@mobile", user.Mobile, DbType.AnsiString, size: 70);
        p.Add("@fextn", user.Extn, DbType.AnsiString, size: 50);
        p.Add("@phone", user.Phone, DbType.AnsiString, size: 70);
        p.Add("@blockuser", user.Blocked ? 1 : 0);
        p.Add("@fcostcenter", user.CostCenterId);
        p.Add("@photo", user.Photo ?? [], DbType.Binary, size: -1);
        p.Add("@signature", user.Signature ?? [], DbType.Binary, size: -1);
        p.Add("@roleid", user.RoleId);
        p.Add("@fwarehouse", user.WarehouseId);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertUser", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        var id = p.Get<int?>("@fmasterid") ?? 0;
        if (id > 0)
            await SetDashboardAsync(conn, tx, id, user.ShowDashboard, ct);
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task<int> UpdateAsync(UserWrite user, CancellationToken ct = default)
    {
        // UpdateUser rewrites pass and email_password on every save; the web only sends them when changed.
        var sets = new List<string>
        {
            "email = @Email", "fcountrycode = @CountryCode", "Mobile = @Mobile", "fextn = @Extn", "Phone = @Phone",
            "Block_User = @Blocked", "fcostcenter = @CostCenterId", "fwarehouse = @WarehouseId", "RoleId = @RoleId"
        };
        if (user.Password is not null) sets.Add("pass = @Password, confirm_password = @Password");
        if (user.EmailPassword is not null) sets.Add("email_password = @EmailPassword");
        if (user.Photo is not null) sets.Add("Photo = @Photo");
        if (user.Signature is not null) sets.Add("Signatures = @Signature");

        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var n = await conn.ExecuteAsync(new CommandDefinition(
            $"UPDATE fl_user SET {string.Join(", ", sets)} WHERE fmasterid = @Id AND fmasterid <> 0",
            new
            {
                user.Id,
                Email = Ansi(user.Email, 150), CountryCode = Ansi(user.CountryCode, 50), Mobile = Ansi(user.Mobile, 70),
                Extn = Ansi(user.Extn, 50), Phone = Ansi(user.Phone, 70), Blocked = user.Blocked ? 1 : 0,
                user.CostCenterId, user.WarehouseId, user.RoleId,
                Password = Ansi(user.Password ?? "", 70), EmailPassword = Ansi(user.EmailPassword ?? "", 70),
                Photo = user.Photo ?? [], Signature = user.Signature ?? []
            }, tx, cancellationToken: ct));
        if (n > 0)
            await SetDashboardAsync(conn, tx, user.Id, user.ShowDashboard, ct);
        await tx.CommitAsync(ct);
        return n;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        // Was: "delete from fl_user where fmasterid=" + mid, then the dashboard row separately.
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_userdashboard WHERE fuserid = @Id", new { Id = id }, tx, cancellationToken: ct));
        var n = await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_user WHERE fmasterid = @Id AND fmasterid > 1", new { Id = id }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return n;
    }

    /// <summary>IUser.InsertUserDashboard (fuserallow always 0).</summary>
    private static Task SetDashboardAsync(DbConnection conn, DbTransaction tx, int userId, bool show, CancellationToken ct) =>
        conn.ExecuteAsync(new CommandDefinition("""
            IF EXISTS (SELECT 1 FROM fl_userdashboard WHERE fuserid = @Id)
                UPDATE fl_userdashboard SET fdashboard = @Show, fuserallow = 0 WHERE fuserid = @Id
            ELSE
                INSERT INTO fl_userdashboard (fuserid, fdashboard, fuserallow) VALUES (@Id, @Show, 0)
            """, new { Id = userId, Show = show ? 1 : 0 }, tx, cancellationToken: ct));

    private static DbString Ansi(string value, int length) => new() { Value = value, IsAnsi = true, Length = length };
}
