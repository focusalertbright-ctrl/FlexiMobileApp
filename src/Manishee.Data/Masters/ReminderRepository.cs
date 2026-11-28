using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces Iremainder / remainder (Manishee/Iremainder.cs) for the Reminder master.</summary>
public interface IReminderRepository
{
    /// <summary>
    /// LoadUserdata / GetfileList: the live reminders (Flags 1), by reminder date; with a search, those whose name
    /// starts with it, by name.
    /// </summary>
    Task<IReadOnlyList<ReminderListItem>> ListAsync(string? search, CancellationToken ct = default);

    /// <summary>Getloadd.</summary>
    Task<ReminderMaster?> GetAsync(int id, CancellationToken ct = default);

    /// <summary>CheckDuplicate(name, 1, mid, "RemainderExists").</summary>
    Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);

    /// <summary>insert (InsertRemainder): the new id, 0 when the name already exists.</summary>
    Task<int> InsertAsync(ReminderMaster reminder, CancellationToken ct = default);

    /// <summary>update (UpdateRemainder).</summary>
    Task<int> UpdateAsync(ReminderMaster reminder, CancellationToken ct = default);

    /// <summary>Delete.</summary>
    Task<int> DeleteAsync(int id, CancellationToken ct = default);
}

public sealed class ReminderRepository(ICompanyConnectionFactory connections) : IReminderRepository
{
    /// <summary>fflags of a live reminder (frm_remainders' fflagss).</summary>
    private const int Live = 1;

    /// <summary>flastdate: the desktop always saves 31.</summary>
    private const int LastDate = 31;

    public async Task<IReadOnlyList<ReminderListItem>> ListAsync(string? search, CancellationToken ct = default)
    {
        var prefix = string.IsNullOrWhiteSpace(search) ? null : search.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");
        const string sql = """
            SELECT fmasterid AS Id, fname AS Name, ISNULL(fdescription, '') AS Description,
                   CAST(fremainderdate AS datetime) AS ReminderDate, CAST(fperiodicremainderdate AS datetime) AS PeriodicDate
            FROM fl_remainder
            WHERE fmasterid <> 0 AND fflags = 1 AND (@Prefix IS NULL OR fname LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY CASE WHEN @Prefix IS NULL THEN fremainderdate END, fname
            """;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<ReminderListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<ReminderMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fname AS Name, ISNULL(fdescription, '') AS Description, CAST(fremainderdate AS datetime) AS ReminderDate,
                   CAST(fperiodicremainderdate AS datetime) AS PeriodicDate, fperiodicdays AS Periodic, fperiodicbefore AS RemindBefore
            FROM fl_remainder WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<ReminderMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@master", name, DbType.AnsiString, size: -1);
        p.Add("@flg", Live, DbType.Int32);
        p.Add("@fmid", excludeId, DbType.Int32);
        p.Add("@status", dbType: DbType.AnsiStringFixedLength, size: 1, direction: ParameterDirection.Output);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.RemainderExists", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<string?>("@status") == "Y";
    }

    public async Task<int> InsertAsync(ReminderMaster reminder, CancellationToken ct = default)
    {
        var p = WriteParameters(reminder);
        p.Add("@fmasid", 1, DbType.Int32);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertRemainder", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(ReminderMaster reminder, CancellationToken ct = default)
    {
        var p = WriteParameters(reminder);
        p.Add("@fmasterid", reminder.Id, DbType.Int32);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateRemainder", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_remainder WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(ReminderMaster r)
    {
        var p = new DynamicParameters();
        p.Add("@fname", r.Name, DbType.AnsiString, size: 100);
        p.Add("@fdescription", r.Description, DbType.AnsiString, size: -1);
        p.Add("@fremainderdate", r.ReminderDate.Date, DbType.Date);
        p.Add("@fperiodicremainderdate", r.PeriodicDate.Date, DbType.Date);
        p.Add("@fflags", Live, DbType.Int32);
        p.Add("@fperiodicdays", r.Periodic, DbType.Int32);
        p.Add("@fperiodicbefore", r.RemindBefore, DbType.Int32);
        p.Add("@flastdate", LastDate, DbType.Int32);
        return p;
    }
}
