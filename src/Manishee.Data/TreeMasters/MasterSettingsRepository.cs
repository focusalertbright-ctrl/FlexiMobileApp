using System.Data;
using System.Data.Common;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.TreeMasters;
using Microsoft.Extensions.Logging;

namespace Manishee.Data.TreeMasters;

/// <summary>
/// Add Fields (frm_mastersettings / frm_custommaster): the master's *mastersettings row, the SQL types of its custom
/// columns, and the values of its Combobox fields (fl_customcombobox). Table and column names come only from
/// <see cref="TreeMasterDefinition"/> and fixed indexes, never from input.
/// </summary>
public interface IMasterSettingsRepository
{
    Task<MasterSettingsInput> GetAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>
    /// SaveAccountMasterSettings in one transaction: each custom column whose field type is new or changed gets that
    /// type's SQL type (SetCustomTableDtype), then the settings row is updated. Returns 0, or the index (1-10) of the
    /// field whose column could not take the new type (nothing is saved then).
    /// </summary>
    Task<int> SaveAsync(TreeMasterDefinition def, MasterSettingsInput input, CancellationToken ct = default);

    /// <summary>frm_custommaster load: the field's values (fl_customcombobox), hidden ones too, by SNo.</summary>
    Task<IReadOnlyList<ComboValueInput>> ComboValuesAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default);

    /// <summary>Insertcustomcombobox: new rows with a name are added, existing rows updated (an emptied name too).</summary>
    Task SaveComboValuesAsync(TreeMasterDefinition def, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default);

    /// <summary>
    /// ILicensedetails.UserLoginRestrictionChk: SQL sessions from other machines (desktop nodes). The desktop does not
    /// change master settings while any is connected. Null when the server does not let us look (no VIEW SERVER STATE).
    /// </summary>
    Task<int?> OtherNodesConnectedAsync(CancellationToken ct = default);
}

public sealed class MasterSettingsRepository(ICompanyConnectionFactory connections, ILogger<MasterSettingsRepository> log) : IMasterSettingsRepository
{
    private static string Q(string name) => "[" + name.Replace("]", "]]") + "]";

    public async Task<MasterSettingsInput> GetAsync(TreeMasterDefinition def, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {Q(def.SettingsTable)} WHERE fmasterid = 0", cancellationToken: ct));
        var s = row is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase);
        string Get(string key) => s.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToString(v)!.Trim() : "";
        static string Pick(string value, IReadOnlyList<string> options) => options.FirstOrDefault(o => o == value) ?? options[0];

        var title = Get("fTitle");
        return new MasterSettingsInput
        {
            Enabled = title.Length > 0,
            Title = title,
            Custom = Enumerable.Range(1, MasterSettingsOptions.CustomFields).Select(i => new MasterSettingsField
            {
                Name = Get($"fcustom{i}Text"),
                Type = Pick(Get($"fcustom{i}dtype"), MasterSettingsOptions.Types),
                View = Pick(Get($"fcustom{i}View"), MasterSettingsOptions.Views)
            }).ToList(),
            Attachments = Enumerable.Range(1, MasterSettingsOptions.Attachments).Select(i => new MasterSettingsField
            {
                Name = Get($"fimage{i}Text"),
                View = Pick(Get($"fimage{i}View"), MasterSettingsOptions.Views)
            }).ToList(),
            DefaultGroupId = int.TryParse(Get("fset1"), out var g) ? g : 0,
            TamilName = Get("fset2") == "1",
            SearchByCode = Get("fcustomer") == "1",
            DontRefreshPrintName = Get("DontrefreshDescAccMaster") == "1",
            Barcode1 = Get("fset3") == "1",
            Barcode2 = Get("fset4") == "1"
        };
    }

    public async Task<int> SaveAsync(TreeMasterDefinition def, MasterSettingsInput input, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var stored = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {Q(def.SettingsTable)} WHERE fmasterid = 0", transaction: tx, cancellationToken: ct));
        var old = stored is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(stored, StringComparer.OrdinalIgnoreCase);
        string Old(string key) => old.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToString(v)!.Trim() : "";

        // SetCustomTableDtype for each named field whose type is new or changed (the desktop re-runs it on every save;
        // a column already of that type is left as it is, so unchanged data is never converted again).
        for (var i = 1; i <= MasterSettingsOptions.CustomFields; i++)
        {
            var field = input.Custom[i - 1];
            if (string.IsNullOrWhiteSpace(field.Name) || field.Type == Old($"fcustom{i}dtype") || MasterSettingsOptions.SqlType(field.Type) is not { } sqlType)
                continue;
            try
            {
                await conn.ExecuteAsync(new CommandDefinition($"ALTER TABLE {Q(def.CustomTable)} ALTER COLUMN fcustom{i} {sqlType}", transaction: tx, cancellationToken: ct));
            }
            catch (DbException e)
            {
                log.LogWarning(e, "Changing {Table}.fcustom{Index} to {Type} failed", def.CustomTable, i, sqlType);
                await tx.RollbackAsync(ct);
                return i;
            }
        }

        var p = new DynamicParameters();
        var sets = new List<string>();
        void Set(string column, object value, DbType type)
        {
            p.Add("@" + column, value, type);
            sets.Add($"{column} = @{column}");
        }
        for (var i = 1; i <= MasterSettingsOptions.CustomFields; i++)
        {
            var f = input.Custom[i - 1];
            Set($"fcustom{i}dtype", f.Type, DbType.String);
            Set($"fcustom{i}View", f.View, DbType.String);
            Set($"fcustom{i}Text", (f.Name ?? "").Trim(), DbType.String);
        }
        for (var i = 1; i <= MasterSettingsOptions.Attachments; i++)
        {
            var f = input.Attachments[i - 1];
            Set($"fimage{i}View", f.View, DbType.String);
            Set($"fimage{i}Text", (f.Name ?? "").Trim(), DbType.String);
        }
        Set("DontrefreshDescAccMaster", input.DontRefreshPrintName ? 1 : 0, DbType.Int32);
        Set("fTitle", (input.Title ?? "").Trim(), DbType.String);
        Set("fset1", Math.Max(input.DefaultGroupId, 0), DbType.Int32);
        Set("fset2", input.TamilName ? 1 : 0, DbType.Int32);
        Set("fcustomer", input.SearchByCode ? 1 : 0, DbType.Int32);
        if (def.ProductProfile is not null)
        {
            Set("fset3", input.Barcode1 ? 1 : 0, DbType.Int32);
            Set("fset4", input.Barcode2 ? 1 : 0, DbType.Int32);
        }
        await conn.ExecuteAsync(new CommandDefinition($"UPDATE {Q(def.SettingsTable)} SET {string.Join(", ", sets)} WHERE fmasterid = 0", p, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return 0;
    }

    public async Task<IReadOnlyList<ComboValueInput>> ComboValuesAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<ComboValueInput>(new CommandDefinition("""
            SELECT fmasterid AS Id, ISNULL(fseqid, 0) AS Seq, ISNULL(fname, '') AS Name, ISNULL(NULLIF(LTRIM(RTRIM(fview)), ''), 'Normal') AS [View]
            FROM fl_customcombobox WHERE fcolumnindex = @Column AND fmasterindex = @Master AND fmasterid <> 0
            ORDER BY fseqid, fmasterid
            """, new { Column = columnIndex.ToString(), Master = def.ComboMasterIndex }, cancellationToken: ct))).AsList();
    }

    public async Task SaveComboValuesAsync(TreeMasterDefinition def, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        foreach (var v in values)
        {
            var args = new
            {
                v.Id, Seq = v.Seq, Name = (v.Name ?? "").Trim(), v.View, Column = columnIndex.ToString(), Master = def.ComboMasterIndex
            };
            if (v.Id == 0 && args.Name.Length > 0)
                await conn.ExecuteAsync(new CommandDefinition("""
                    INSERT fl_customcombobox (fmasterid, fseqid, fname, fview, fcolumnindex, fmasterindex, fother1, fother2, fother3)
                    VALUES ((SELECT ISNULL(MAX(fmasterid), 0) + 1 FROM fl_customcombobox WITH (UPDLOCK, HOLDLOCK)), @Seq, @Name, @View, @Column, @Master, '', '', '')
                    """, args, tx, cancellationToken: ct));
            else if (v.Id > 0)
                await conn.ExecuteAsync(new CommandDefinition("""
                    UPDATE fl_customcombobox SET fseqid = @Seq, fname = @Name, fview = @View
                    WHERE fmasterid = @Id AND fcolumnindex = @Column AND fmasterindex = @Master
                    """, args, tx, cancellationToken: ct));
        }
        await tx.CommitAsync(ct);
    }

    public async Task<int?> OtherNodesConnectedAsync(CancellationToken ct = default)
    {
        try
        {
            await using var conn = await connections.OpenServerConnectionAsync(ct);
            // The desktop's query: sessions from other client machines (not this process, not local or named pipe). The
            // loopback addresses are left out too: they are programs on the server itself (SQL Server's own services
            // connect so), not desktop nodes.
            return await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
                SELECT COUNT(*) FROM (
                    SELECT s.login_name, c.client_net_address
                    FROM sys.dm_exec_connections c JOIN sys.dm_exec_sessions s ON c.session_id = s.session_id
                    WHERE s.host_process_id <> HOST_ID() AND c.client_net_address NOT IN ('<local machine>', '<named pipe>', '127.0.0.1', '::1')
                    GROUP BY s.login_name, c.client_net_address, s.host_process_id) n
                """, cancellationToken: ct));
        }
        catch (DbException e)
        {
            log.LogWarning(e, "Checking for connected desktop nodes failed");
            return null;
        }
    }
}
