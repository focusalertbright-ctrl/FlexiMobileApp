using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces IBankMaster / BankMasterClass (Manishee/IBankMaster.cs).</summary>
public interface IBankMasterRepository
{
    /// <summary>Grid list; <paramref name="nameStartsWith"/> mirrors IUser.GetMasterList ("Name LIKE text%").</summary>
    Task<IReadOnlyList<BankMasterListItem>> ListAsync(string? nameStartsWith, CancellationToken ct = default);

    Task<BankMaster?> GetAsync(int id, CancellationToken ct = default);

    /// <summary>SP BankMasterExists: true when another row (id &lt;&gt; excludeId) has this name.</summary>
    Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);

    /// <summary>SP InsertBankMaster. Returns the new id, or 0 when the SP skipped the insert (name already exists).</summary>
    Task<int> InsertAsync(BankMaster bank, int userId, DateTime now, CancellationToken ct = default);

    /// <summary>SP UpdateBankMaster. Returns the SP's @status (1 = success).</summary>
    Task<int> UpdateAsync(BankMaster bank, int userId, DateTime now, CancellationToken ct = default);

    /// <summary>Returns the number of rows deleted.</summary>
    Task<int> DeleteAsync(int id, CancellationToken ct = default);
}

public sealed class BankMasterRepository : IBankMasterRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public BankMasterRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<BankMasterListItem>> ListAsync(string? nameStartsWith, CancellationToken ct = default)
    {
        // Was: "select * from flview_bankmaster ..." with the search text concatenated (IUser.cs:2240).
        const string sql = """
            SELECT Id, Name, AccNo AS AccountNumber, ifsccode AS IfscCode, Bankname AS BankName, BankBranch
            FROM flview_bankmaster
            WHERE Id <> 0 AND (@Prefix IS NULL OR Name LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY Name
            """;
        var prefix = string.IsNullOrWhiteSpace(nameStartsWith) ? null : MasterSql.EscapeLike(nameStartsWith.Trim());

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<BankMasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<BankMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        // Not using SP GetBankMasterFields: its output parameters are varchar(100) while the
        // columns are nvarchar(200), so it truncates long values and drops non-Latin characters.
        const string sql = """
            SELECT fmasterid AS Id, fname AS Name, faccno AS AccountNumber, fifsccode AS IfscCode,
                   fbkname AS BankName, fbkbranch AS BankBranch, fbkaddress AS BankAddress
            FROM fl_bankmaster
            WHERE fmasterid = @Id
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<BankMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("BankMasterExists", name, excludeId, ct);

    public async Task<int> InsertAsync(BankMaster bank, int userId, DateTime now, CancellationToken ct = default)
    {
        // The WinForms code registered @fmasterid twice (Output + ReturnValue). The SP sets the
        // output and RETURNs the same id; we read the output and treat NULL as "not inserted".
        var p = WriteParameters(bank, userId, now);
        p.Add("@fmasid", 0, DbType.Int32); // ignored by the SP, which assigns MAX(fmasterid)+1
        p.Add("@fcreationdt", now.Date, DbType.Date);
        p.Add("@fcreationtime", now, DbType.DateTime);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertBankMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(BankMaster bank, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(bank, userId, now);
        p.Add("@fmasterid", bank.Id, DbType.Int32);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateBankMaster", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        // Was: "delete from fl_bankmaster where fmasterid=" + mid (IBankMaster.cs:166).
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_bankmaster WHERE fmasterid = @Id", new { Id = id }, cancellationToken: ct));
    }

    /// <summary>Parameters shared by Insert/UpdateBankMaster. SP parameters are varchar, hence AnsiString.</summary>
    private static DynamicParameters WriteParameters(BankMaster bank, int userId, DateTime now)
    {
        var p = new DynamicParameters();
        p.Add("@fname", bank.Name, DbType.AnsiString, size: 100);
        p.Add("@faccno", bank.AccountNumber, DbType.AnsiString, size: 100);
        p.Add("@fifsccode", bank.IfscCode, DbType.AnsiString, size: 100);
        p.Add("@fbkname", bank.BankName, DbType.AnsiString, size: 100);
        p.Add("@fbkbranch", bank.BankBranch, DbType.AnsiString, size: 100);
        p.Add("@fbkaddress", bank.BankAddress, DbType.AnsiString, size: -1);
        p.Add("@fuser", userId, DbType.Int32);
        p.Add("@flasteditdt", now.Date, DbType.Date);
        p.Add("@flastedittime", now, DbType.DateTime);
        return p;
    }
}
