using System.Data;
using Dapper;
using Manishee.Data.Connections;

namespace Manishee.Data.Settings;

/// <summary>fl_inventorysettings (frm_inventorysettings): the decimal places and the seven switches.</summary>
public sealed class InventorySettingsRow
{
    public int Decimal { get; set; }
    public bool DisableStockCheck { get; set; }
    public bool EnableWarehouseStock { get; set; }
    public bool EnableSerialNo { get; set; }
    public bool EnableBatch { get; set; }
    public bool DisableExpiryDate { get; set; }
    public bool ExpiryMmDd { get; set; }
    public bool ShowAlterUnit { get; set; }
}

/// <summary>A voucher type's sending account: fl_whatsapp (token / phone id) or fl_emailprintsettings (user / password / Google Drive).</summary>
public sealed record SenderSettings(string First, string Second, bool Active, string Extra);

/// <summary>A row of fl_printsettings as Print Settings Manual lists and edits it.</summary>
public sealed class PrintSettingRow
{
    public int Id { get; init; }
    public int VoucherType { get; init; }
    public string VoucherName { get; init; } = "";
    public string Name { get; init; } = "";
    public string FileName { get; init; } = "";

    /// <summary>fflg: 0 a "Default" layout, 1 an uploaded one, 2 one designed in Print Settings (name and file fixed).</summary>
    public int Flag { get; init; }
    public bool IsDefault { get; init; }
    public bool Active { get; init; }
    public bool HasContent { get; init; }
}

public interface IAdminSettingsRepository
{
    Task<InventorySettingsRow> InventorySettingsAsync(CancellationToken ct = default);

    /// <summary>btn_update_Click: "update fl_inventorysettings set … where fmasterid=0".</summary>
    Task SaveInventorySettingsAsync(InventorySettingsRow row, CancellationToken ct = default);

    /// <summary>
    /// GetWhatsAppDetails / GetEmailPrintSettingsDetails for the voucher type (type 1); when it has none, the first saved
    /// account of any voucher type with both values filled (…AllToken / GetEmailPrintDetails), active. Null when none at all.
    /// </summary>
    Task<(SenderSettings? Own, SenderSettings? Any)> SenderAsync(bool whatsApp, int voucherType, CancellationToken ct = default);

    /// <summary>WhatsAppTableExistsorNot / EmailPrintSettTableExistsorNot: creates the table when missing, then updates or adds the voucher type's row.</summary>
    Task SaveSenderAsync(bool whatsApp, int voucherType, SenderSettings settings, CancellationToken ct = default);

    /// <summary>loadprintsetting / GetfileList: by voucher type, or by name starting with the search.</summary>
    Task<IReadOnlyList<PrintSettingRow>> PrintSettingsAsync(string? search, CancellationToken ct = default);
    Task<PrintSettingRow?> PrintSettingAsync(int id, CancellationToken ct = default);

    /// <summary>PrintSettingsExists: another layout of the voucher type has this name.</summary>
    Task<bool> PrintSettingNameExistsAsync(string name, int voucherType, int excludeId, CancellationToken ct = default);

    /// <summary>
    /// InsertPrintSettings / UpdatePrintSettings with the manual screen's values (fname 1, fhsn 1, the designer's fields
    /// empty). A null <paramref name="layout"/> on update keeps the stored one. Returns the id (0 when not saved).
    /// </summary>
    Task<int> SavePrintSettingAsync(int id, int voucherType, string name, string? layout, string? fileName, int flag, bool isDefault, bool active, CancellationToken ct = default);

    /// <summary>update(masid, sdef, active): a designed layout only changes these two.</summary>
    Task SetPrintSettingFlagsAsync(int id, bool isDefault, bool active, CancellationToken ct = default);
}

public sealed class AdminSettingsRepository(ICompanyConnectionFactory connections) : IAdminSettingsRepository
{
    public async Task<InventorySettingsRow> InventorySettingsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<InventorySettingsRow>(new CommandDefinition("""
            SELECT TOP 1 ISNULL(fdecimal, 0) AS Decimal,
                   CAST(CASE WHEN fdisablestockcheck = 1 THEN 1 ELSE 0 END AS bit) AS DisableStockCheck,
                   CAST(CASE WHEN fenablewarehousestock = 1 THEN 1 ELSE 0 END AS bit) AS EnableWarehouseStock,
                   CAST(CASE WHEN fenableserialno = 1 THEN 1 ELSE 0 END AS bit) AS EnableSerialNo,
                   CAST(CASE WHEN fenablebatch = 1 THEN 1 ELSE 0 END AS bit) AS EnableBatch,
                   CAST(CASE WHEN fdisablexpirydate = 1 THEN 1 ELSE 0 END AS bit) AS DisableExpiryDate,
                   CAST(CASE WHEN fexipirymmdd = 1 THEN 1 ELSE 0 END AS bit) AS ExpiryMmDd,
                   CAST(CASE WHEN fshowalterunit = 1 THEN 1 ELSE 0 END AS bit) AS ShowAlterUnit
            FROM fl_inventorysettings
            """, cancellationToken: ct)) ?? new InventorySettingsRow();
    }

    public async Task SaveInventorySettingsAsync(InventorySettingsRow r, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE fl_inventorysettings SET fdecimal = @Decimal, fdisablestockcheck = @A, fenablewarehousestock = @B, fenableserialno = @C,
                fenablebatch = @D, fdisablexpirydate = @E, fexipirymmdd = @F, fshowalterunit = @G
            WHERE fmasterid = 0
            """, new
        {
            r.Decimal, A = B(r.DisableStockCheck), B = B(r.EnableWarehouseStock), C = B(r.EnableSerialNo), D = B(r.EnableBatch),
            E = B(r.DisableExpiryDate), F = B(r.ExpiryMmDd), G = B(r.ShowAlterUnit)
        }, cancellationToken: ct));
    }

    private static int B(bool value) => value ? 1 : 0;

    // ---------------------------------------------------------------- WhatsApp / Email Print Settings

    /// <summary>(table, first column, second column, type column, extra column) of the two sender tables.</summary>
    private static (string Table, string First, string Second, string Type, string Extra) Sender(bool whatsApp) => whatsApp
        ? ("fl_whatsapp", "ftoken", "fphonenumberid", "fwhatstype", "''")
        : ("fl_emailprintsettings", "fusername", "fpassword", "femailtype", "fcol6");

    public async Task<(SenderSettings? Own, SenderSettings? Any)> SenderAsync(bool whatsApp, int voucherType, CancellationToken ct = default)
    {
        var s = Sender(whatsApp);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // The table appears with the first save; before that there is nothing to load.
        if (await conn.ExecuteScalarAsync<int?>(new CommandDefinition($"SELECT OBJECT_ID('dbo.{s.Table}', 'U')", cancellationToken: ct)) is null)
            return (null, null);
        var own = await conn.QueryFirstOrDefaultAsync<(string First, string Second, int Active, string Extra)>(new CommandDefinition(
            $"SELECT {s.First}, {s.Second}, factive, {s.Extra} FROM {s.Table} WHERE fvoucherindex = @Type AND {s.Type} = 1",
            new { Type = voucherType }, cancellationToken: ct));
        var any = await conn.QueryFirstOrDefaultAsync<(string First, string Second, string Extra)>(new CommandDefinition(
            $"SELECT TOP 1 {s.First}, {s.Second}, {s.Extra} FROM {s.Table} WHERE {s.First} <> '' AND {s.Second} <> '' AND {s.Type} = 1",
            cancellationToken: ct));
        return (own.First is null ? null : new SenderSettings(own.First, own.Second ?? "", own.Active == 1, own.Extra ?? ""),
                any.First is null ? null : new SenderSettings(any.First, any.Second ?? "", true, any.Extra ?? ""));
    }

    public async Task SaveSenderAsync(bool whatsApp, int voucherType, SenderSettings v, CancellationToken ct = default)
    {
        var s = Sender(whatsApp);
        // fcol6 holds Email Print Settings' Google Drive; WhatsApp clears it.
        var extraValue = whatsApp ? "''" : "@Extra";
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition($"""
            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = '{s.Table}' AND schema_id = SCHEMA_ID('dbo'))
            BEGIN
                CREATE TABLE dbo.{s.Table}
                (
                    fId INT IDENTITY(1,1) PRIMARY KEY, fvoucherindex INT NOT NULL, {s.First} VARCHAR(MAX) NOT NULL, {s.Second} VARCHAR(MAX) NOT NULL,
                    factive INT NOT NULL, {s.Type} INT NOT NULL, fcol1 INT NOT NULL, fcol2 INT NOT NULL, fcol3 INT NOT NULL, fcol4 INT NOT NULL,
                    fcol5 INT NOT NULL, fcol6 VARCHAR(MAX) NOT NULL, fcol7 VARCHAR(MAX) NOT NULL, fcol8 VARCHAR(MAX) NOT NULL,
                    fcol9 VARCHAR(MAX) NOT NULL, fcol10 VARCHAR(MAX) NOT NULL
                );
            END;
            UPDATE dbo.{s.Table}
            SET {s.First} = @First, {s.Second} = @Second, factive = @Active, {s.Type} = 1, fcol1 = 0, fcol2 = 0, fcol3 = 0, fcol4 = 0, fcol5 = 0,
                fcol6 = {extraValue}, fcol7 = '', fcol8 = '', fcol9 = '', fcol10 = ''
            WHERE fvoucherindex = @Type;
            IF @@ROWCOUNT = 0
                INSERT INTO dbo.{s.Table} (fvoucherindex, {s.First}, {s.Second}, factive, {s.Type}, fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10)
                VALUES (@Type, @First, @Second, @Active, 1, 0, 0, 0, 0, 0, {extraValue}, '', '', '', '');
            """, new
        {
            Type = voucherType, First = new DbString { Value = v.First, IsAnsi = true, Length = -1 }, Second = new DbString { Value = v.Second, IsAnsi = true, Length = -1 },
            Active = B(v.Active), Extra = new DbString { Value = v.Extra, IsAnsi = true, Length = -1 }
        }, cancellationToken: ct));
    }

    // ---------------------------------------------------------------- Print Settings Manual

    private const string PrintSettingColumns = """
        p.fmasterid AS Id, p.fvoucherindex AS VoucherType, ISNULL(v.fvouchername, '') AS VoucherName, ISNULL(p.ffilename, '') AS Name,
        ISNULL(p.ffsname, '') AS FileName, ISNULL(p.fflg, 0) AS Flag, CAST(CASE WHEN p.fsdef = 1 THEN 1 ELSE 0 END AS bit) AS IsDefault,
        CAST(CASE WHEN p.factive = 1 THEN 1 ELSE 0 END AS bit) AS Active, CAST(CASE WHEN ISNULL(DATALENGTH(p.foverall), 0) > 0 THEN 1 ELSE 0 END AS bit) AS HasContent
        FROM fl_printsettings p LEFT JOIN fl_vouchertypes v ON v.fvouchertype = p.fvoucherindex
        """;

    public async Task<IReadOnlyList<PrintSettingRow>> PrintSettingsAsync(string? search, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var text = search?.Trim() ?? "";
        var sql = text.Length == 0
            ? $"SELECT {PrintSettingColumns} WHERE p.fmasterid <> 0 ORDER BY p.fvoucherindex, p.fmasterid"
            : $"SELECT {PrintSettingColumns} WHERE p.fmasterid <> 0 AND p.ffilename LIKE @Like ESCAPE '\\' ORDER BY p.ffilename";
        return (await conn.QueryAsync<PrintSettingRow>(new CommandDefinition(sql, new { Like = Common.MasterSql.EscapeLike(text) + "%" }, cancellationToken: ct))).AsList();
    }

    public async Task<PrintSettingRow?> PrintSettingAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<PrintSettingRow>(new CommandDefinition(
            $"SELECT {PrintSettingColumns} WHERE p.fmasterid = @Id AND p.fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    public async Task<bool> PrintSettingNameExistsAsync(string name, int voucherType, int excludeId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@master", name, DbType.AnsiString);
        p.Add("@vindex", voucherType);
        p.Add("@fmid", excludeId);
        p.Add("@status", dbType: DbType.AnsiStringFixedLength, size: 1, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.PrintSettingsExists", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<string?>("@status") != "N";  // the desktop treats a failed check as a duplicate too
    }

    public async Task<int> SavePrintSettingAsync(int id, int voucherType, string name, string? layout, string? fileName, int flag, bool isDefault, bool active,
        CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        if (id > 0 && layout is null)
        {
            var stored = await conn.QueryFirstOrDefaultAsync<(string? Layout, string? File)>(new CommandDefinition(
                "SELECT foverall, ffsname FROM fl_printsettings WHERE fmasterid = @Id", new { Id = id }, tx, cancellationToken: ct));
            layout = stored.Layout ?? "";
            fileName = stored.File ?? "";
        }
        var p = new DynamicParameters();
        p.Add(id > 0 ? "@fmasterid" : "@fmasid", id);
        p.Add("@fvoucherindex", voucherType);
        p.Add("@ffilename", name, DbType.AnsiString);
        // InsertPrintSettings(masterid, vchr, name, 0, 0, 0, 1, "", 1, "", "", 0, "", 0, "", "", overall, flg, 0, "", "", setdef, 0, act, file)
        p.Add("@fheader", 0); p.Add("@fshipto", 0); p.Add("@fcomplogo", 0); p.Add("@fname", 1); p.Add("@fhname", "", DbType.AnsiString);
        p.Add("@fhsn", 1); p.Add("@fdgvcustom", "", DbType.AnsiString); p.Add("@fdgvbody", "", DbType.AnsiString); p.Add("@fdgvbodycnt", 0);
        p.Add("@fdgvfooter", "", DbType.AnsiString); p.Add("@fdgvfootercnt", 0); p.Add("@fbody", "", DbType.AnsiString); p.Add("@fpage", "", DbType.AnsiString);
        p.Add("@foverall", layout ?? "", DbType.AnsiString, size: -1);
        p.Add("@fflg", flag); p.Add("@fflg1", 0); p.Add("@fdocname", "", DbType.AnsiString); p.Add("@fdocformula", "", DbType.AnsiString);
        p.Add("@fsdef", B(isDefault)); p.Add("@ffootervd", 0); p.Add("@factive", B(active));
        p.Add("@ffsname", fileName ?? "", DbType.AnsiString);
        if (id > 0)
        {
            p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.UpdatePrintSettings", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }
        else
        {
            p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.InsertPrintSettings", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            id = p.Get<int?>("@fmasterid") ?? 0;
        }
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task SetPrintSettingFlagsAsync(int id, bool isDefault, bool active, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("UPDATE fl_printsettings SET fsdef = @Def, factive = @Active WHERE fmasterid = @Id AND fmasterid <> 0",
            new { Id = id, Def = B(isDefault), Active = B(active) }, cancellationToken: ct));
    }
}
