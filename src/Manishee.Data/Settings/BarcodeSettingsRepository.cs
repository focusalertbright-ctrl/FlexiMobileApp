using System.Data;
using System.Data.Common;
using System.Globalization;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.Settings;

namespace Manishee.Data.Settings;

/// <summary>A voucher line to label: its product and quantity, party and cost center (for the rate fields).</summary>
public sealed record BarcodeLine(int ProductId, double Quantity, int PartyId, int CostCenterId);

/// <summary>Master › Barcode Settings (frm_barcodesetting: Ibarcodesetting / Ibarcdfilesetting) and the label data (IBrQr).</summary>
public interface IBarcodeSettingsRepository
{
    /// <summary>getsetting: every layout (fl_barcode), in id order.</summary>
    Task<IReadOnlyList<BarcodeLayout>> LayoutsAsync(CancellationToken ct = default);

    /// <summary>The Voucher Type list of the layouts grid: every fl_vouchertypes row.</summary>
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);

    /// <summary>fl_vouchertypes.fvoucherabr (the desktop shows it as a layout's name).</summary>
    Task<IReadOnlyDictionary<int, string>> VoucherAbbreviationsAsync(CancellationToken ct = default);

    /// <summary>The Customize lists' product fields: fl_productmaster's columns but the excluded ones, in table order.</summary>
    Task<IReadOnlyList<string>> ProductColumnsAsync(CancellationToken ct = default);

    /// <summary>
    /// btn_save_Click in one transaction: new rows through Insertfl_barcode, changed rows through Updatefl_barcode, deleted
    /// rows removed (reportDelete).
    /// </summary>
    Task SaveLayoutsAsync(IReadOnlyList<BarcodeLayout> layouts, IReadOnlyList<int> deleted, CancellationToken ct = default);

    Task<IReadOnlyList<BarcodeFileItem>> FilesAsync(string? nameStartsWith, CancellationToken ct = default);
    Task<BarcodeFile?> FileAsync(int id, CancellationToken ct = default);

    /// <summary>barcodefilesExists: another file (id &lt;&gt; <paramref name="excludeId"/>) has this name.</summary>
    Task<bool> FileNameExistsAsync(string name, int excludeId, CancellationToken ct = default);

    /// <summary>Insertfl_barcodefile / Updatefl_barcodefile. Returns the file's id, 0 when the insert was skipped.</summary>
    Task<int> SaveFileAsync(BarcodeFile file, CancellationToken ct = default);

    /// <summary>printset: the product lines of a voucher (fl_data, fprodid &gt; 0), in line order.</summary>
    Task<IReadOnlyList<BarcodeLine>> VoucherLinesAsync(int voucherType, int voucherId, CancellationToken ct = default);

    /// <summary>A product field's text for each product (a column checked against <see cref="ProductColumnsAsync"/>).</summary>
    Task<IReadOnlyDictionary<int, string>> ProductFieldAsync(IReadOnlyCollection<int> productIds, string column, CancellationToken ct = default);

    /// <summary>
    /// A rate field (printset's fl_ratemaster lookups) for a product: the line's party (acc), cost center (cos) or neither
    /// (ovr); the latest rate. "" when the rate is 0, "0" when Rate Master has none, as the desktop prints them.
    /// </summary>
    Task<string> RateAsync(BarcodeRate rate, int productId, int partyId, int costCenterId, CancellationToken ct = default);
}

public sealed class BarcodeSettingsRepository(ICompanyConnectionFactory connections) : IBarcodeSettingsRepository
{
    public async Task<IReadOnlyList<BarcodeLayout>> LayoutsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<BarcodeLayout>(new CommandDefinition("""
            SELECT fid AS Id, fvouchertype AS VoucherType, LTRIM(RTRIM(fbarlname)) AS Name, LTRIM(RTRIM(fwidth)) AS Width,
                   LTRIM(RTRIM(fheight)) AS Height, LTRIM(RTRIM(fleftmargin)) AS LeftMargin, LTRIM(RTRIM(fgap)) AS Gap,
                   LTRIM(RTRIM(fhorizontal)) AS Columns, LTRIM(RTRIM(fvertical)) AS MainColumn,
                   LTRIM(RTRIM(fcol1)) AS Customize1, LTRIM(RTRIM(fcol2)) AS Customize2
            FROM fl_barcode ORDER BY fid
            """, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT fvouchertype AS Id, LTRIM(RTRIM(fvouchername)) AS Name FROM fl_vouchertypes ORDER BY fvouchername", cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyDictionary<int, string>> VoucherAbbreviationsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<(int Id, string Abr)>(new CommandDefinition(
                "SELECT fvouchertype, LTRIM(RTRIM(ISNULL(fvoucherabr, ''))) FROM fl_vouchertypes", cancellationToken: ct)))
            .GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First().Abr);
    }

    public async Task<IReadOnlyList<string>> ProductColumnsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<string>(new CommandDefinition(
                "SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('fl_productmaster') ORDER BY column_id", cancellationToken: ct)))
            .Where(c => !BarcodeFields.ExcludedProductColumns.Contains(c)).ToList();
    }

    public async Task SaveLayoutsAsync(IReadOnlyList<BarcodeLayout> layouts, IReadOnlyList<int> deleted, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        foreach (var l in layouts)
        {
            var p = new DynamicParameters();
            p.Add("@fid", l.Id);
            p.Add("@fvouchertype", l.VoucherType);
            foreach (var (name, value) in new[] { ("@fbarlname", l.Name), ("@fwidth", l.Width), ("@fheight", l.Height), ("@fleftmargin", l.LeftMargin),
                         ("@fgap", l.Gap), ("@fhorizontal", l.Columns), ("@fvertical", l.MainColumn), ("@fcol1", l.Customize1), ("@fcol2", l.Customize2) })
                p.Add(name, value ?? "", DbType.AnsiString, size: 50);
            if (l.Id > 0)
            {
                p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(new CommandDefinition("dbo.Updatefl_barcode", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            else
            {
                p.Add("@dataid", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_barcode", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
        }
        if (deleted.Count > 0)
            await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_barcode WHERE fid IN @Ids", new { Ids = deleted.ToArray() }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
    }

    public async Task<IReadOnlyList<BarcodeFileItem>> FilesAsync(string? nameStartsWith, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // GetfileList: ffilename LIKE 'text%' (the brackets keep a typed % or _ literal).
        var prefix = (nameStartsWith ?? "").Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
        return (await conn.QueryAsync<BarcodeFileItem>(new CommandDefinition("""
            SELECT fmasterid AS Id, fvoucherindex AS VoucherType, LTRIM(RTRIM(ffilename)) AS Name, LTRIM(RTRIM(ISNULL(fcol4, ''))) AS FileName
            FROM fl_barcodefile WHERE fmasterid <> 0 AND ffilename LIKE @Prefix ORDER BY ffilename
            """, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<BarcodeFile?> FileAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<BarcodeFile>(new CommandDefinition("""
            SELECT fmasterid AS Id, fvoucherindex AS VoucherType, LTRIM(RTRIM(ffilename)) AS Name, ISNULL(fcol4, '') AS FileName, ISNULL(foverall, '') AS Content
            FROM fl_barcodefile WHERE fmasterid = @Id AND fmasterid <> 0
            """, new { Id = id }, cancellationToken: ct));
    }

    public async Task<bool> FileNameExistsAsync(string name, int excludeId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@master", name, DbType.AnsiString);
        p.Add("@fmid", excludeId);
        p.Add("@status", dbType: DbType.AnsiStringFixedLength, size: 1, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.barcodefilesExists", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<string>("@status") == "Y";
    }

    public async Task<int> SaveFileAsync(BarcodeFile file, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fmasterid", file.Id);
        p.Add("@fvoucherindex", file.VoucherType);
        p.Add("@ffilename", file.Name ?? "", DbType.AnsiString);
        p.Add("@foverall", file.Content ?? "", DbType.AnsiString, size: -1);
        // fcol1-3 are left empty and fcol4 holds the chosen file's name, as btn_filesve_Click passes them.
        p.Add("@fcol1", "", DbType.AnsiString);
        p.Add("@fcol2", "", DbType.AnsiString);
        p.Add("@fcol3", "", DbType.AnsiString);
        p.Add("@fcol4", file.FileName ?? "", DbType.AnsiString);
        if (file.Id > 0)
        {
            p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.Updatefl_barcodefile", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return file.Id;
        }
        p.Add("@dataid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_barcodefile", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@dataid") ?? 0;
    }

    public async Task<IReadOnlyList<BarcodeLine>> VoucherLinesAsync(int voucherType, int voucherId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<BarcodeLine>(new CommandDefinition("""
            SELECT d.fprodid AS ProductId, CAST(ISNULL(d.fqty, 0) AS float) AS Quantity, ISNULL(d.fdebitacc, 0) AS PartyId, ISNULL(d.fcostcenter, 0) AS CostCenterId
            FROM fl_data d JOIN fl_header h ON h.hid = d.fhid
            WHERE h.hid = @Id AND h.vind = @Type AND d.fprodid > 0 AND d.ffirstrowflag <> 2 AND d.fsuspendflg <> 2
            ORDER BY d.fseqid
            """, new { Id = voucherId, Type = voucherType }, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyDictionary<int, string>> ProductFieldAsync(IReadOnlyCollection<int> productIds, string column, CancellationToken ct = default)
    {
        // The column is one of the table's own (the caller checks it against ProductColumnsAsync / MainColumns).
        if (!System.Text.RegularExpressions.Regex.IsMatch(column, "^[A-Za-z0-9_]+$"))
            throw new ArgumentException("Not a column name.", nameof(column));
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var values = new Dictionary<int, string>();
        foreach (var chunk in productIds.Distinct().Chunk(1000))
            foreach (var (id, value) in await conn.QueryAsync<(int, object?)>(new CommandDefinition(
                         $"SELECT fmasterid, [{column}] FROM fl_productmaster WHERE fmasterid IN @Ids", new { Ids = chunk }, cancellationToken: ct)))
                values[id] = Text(value);
        return values;
    }

    public async Task<string> RateAsync(BarcodeRate rate, int productId, int partyId, int costCenterId, CancellationToken ct = default)
    {
        var where = rate.Scope switch
        {
            "acc" => "faccountid = @Party",
            "cos" => "fcostcenterid = @CostCenter",
            _ => "faccountid = 0 AND fcostcenterid = 0"
        };
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var found = (await conn.QueryAsync<double?>(new CommandDefinition($"""
            SELECT TOP 1 CAST([{rate.Column}] AS float) FROM fl_ratemaster
            WHERE fprodid = @Product AND faccounttype = @Type AND {where}
            ORDER BY fdate DESC, fmasterid DESC
            """, new { Product = productId, Type = rate.AccountType, Party = partyId, CostCenter = costCenterId }, cancellationToken: ct))).ToList();
        if (found.Count == 0)
            return "0";
        var v = found[0] ?? 0;
        return v == 0 ? "" : v.ToString(CultureInfo.InvariantCulture);
    }

    private static string Text(object? value) => value switch
    {
        null or DBNull => "",
        DateTime d => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture).Trim(),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? ""
    };
}
