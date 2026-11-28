using System.Data;
using System.Data.Common;
using System.Security.Cryptography;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;

namespace Manishee.Data.TreeMasters;

/// <summary>
/// Data access for the account-style masters. Replaces ICostcenterMaster/IWarehouseMaster/IShiptoMaster
/// and the master_* helpers in ICommonFunctions (GetSeqid, UpdateAccountsSequence*, DeleteAccount*,
/// InsertEmptyMaster*, GetExtraColumnData, ListCustomCombobox, ...). Table, column and SP names come
/// only from <see cref="TreeMasterDefinition"/> constants, never from user input.
/// </summary>
public interface ITreeMasterRepository
{
    Task<TreeMasterSettings> GetSettingsAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>All groups (fIsGrp = 1) in tree order.</summary>
    Task<IReadOnlyList<TreeNodeItem>> ListGroupsAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>One page of a group's direct children (groups and records), in tree order.</summary>
    Task<TreePage> ListChildrenAsync(TreeMasterDefinition def, int parentId, int skip, int take, CancellationToken ct = default);

    /// <summary>One page of records and groups anywhere in the tree whose name/code starts with the text.</summary>
    Task<TreePage> SearchAsync(TreeMasterDefinition def, string text, MasterSearchField field, int skip, int take, CancellationToken ct = default);

    Task<TreeMasterRecord?> GetAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);

    /// <summary>Image bytes of a slot (1-5), or null when empty or the desktop placeholder.</summary>
    Task<byte[]?> GetImageAsync(TreeMasterDefinition def, int id, int slot, CancellationToken ct = default);

    /// <summary>fl_customcombobox options for custom column N (ListCustomCombobox).</summary>
    Task<IReadOnlyList<LookupItem>> ComboOptionsAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default);

    Task<bool> NameExistsAsync(TreeMasterDefinition def, string name, int excludeId, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(TreeMasterDefinition def, string code, int excludeId, CancellationToken ct = default);

    /// <summary>SQL type of fcustom1..fcustom10 (index 0 = fcustom1), e.g. "nvarchar" or "date".</summary>
    Task<IReadOnlyList<string>> CustomColumnTypesAsync(TreeMasterDefinition def, CancellationToken ct = default);

    // ---- product side tables

    /// <summary>A product's fl_unitconversion row, or null.</summary>
    Task<UnitConversion?> GetUnitConversionAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default);

    /// <summary>Selling/buying rates in force on <paramref name="date"/> for the price book (product-form rows: account 0, cost center 0).</summary>
    Task<EffectiveRates> GetEffectiveRatesAsync(TreeMasterDefinition def, int productId, int priceBookId, DateTime date, CancellationToken ct = default);

    /// <summary>The price book of the product's most recent product-form rate row (0 if none).</summary>
    Task<int> LastPriceBookAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default);

    /// <summary>IRateMaster.GetLastDate("rbtn_overall"): the latest overall rate date of the product in a price book (null if none).</summary>
    Task<DateTime?> LastRateDateAsync(TreeMasterDefinition def, int productId, int priceBookId, CancellationToken ct = default);

    Task<bool> BarcodeExistsAsync(TreeMasterDefinition def, string barcode, bool second, int excludeId, CancellationToken ct = default);

    /// <summary>The group and every node below it (flview_*chaingroup), root first.</summary>
    Task<IReadOnlyList<int>> SubtreeIdsAsync(TreeMasterDefinition def, int groupId, CancellationToken ct = default);

    /// <summary>Each group's account type (fAccounType), by group id: a new account under a group takes it.</summary>
    Task<IReadOnlyDictionary<int, int>> GroupAccountTypesAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>A row's "Sort Group By" setting (fl_customerpropertyy.fsortgroup: None / Name / Code), "None" when unset.</summary>
    Task<string> SortGroupAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);

    /// <summary>
    /// frm_accountproperties Save: the property row (fsortgroup, factive = 1 when inactive), the status of the row and,
    /// for a group, of everything below it (UpdateInactive); then a group with a Name / Code sort and no sub-groups is
    /// renumbered in that order at once (the desktop waits for the next record saved in the group). One transaction.
    /// </summary>
    Task SavePropertiesAsync(TreeMasterDefinition def, int id, string sortGroup, bool inactive, CancellationToken ct = default);

    /// <summary>
    /// frm_accountsearch Move: the rows (records, or one group with everything below it) leave their place in the tree
    /// order and follow the target group's last row; their parent becomes the target and fGtype its account type
    /// (GetAccountTypeUsingID, as an edit that changes the group). The whole order is renumbered 1..n, as the desktop
    /// does, and a target with a Name / Code sort is re-sorted. One transaction.
    /// </summary>
    Task MoveAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, int targetGroupId, int targetAccountType, CancellationToken ct = default);

    /// <summary>
    /// Insert SP + sequence placement (after the parent, shifting later rows; optional group sort), in one transaction.
    /// Returns the new id, or 0 when the SP skipped the insert because the name exists.
    /// </summary>
    Task<int> InsertAsync(TreeMasterDefinition def, TreeMasterWrite write, CancellationToken ct = default);

    /// <summary>Update SP (master + custom + header + attach), in one transaction. Returns the SP @status.</summary>
    Task<int> UpdateAsync(TreeMasterDefinition def, int id, TreeMasterWrite write, CancellationToken ct = default);

    /// <summary>
    /// Deletes the rows (and their custom/header/attach rows) and renumbers the sequence, in one transaction.
    /// A foreign-key violation (row used in transactions) rolls everything back and is rethrown.
    /// </summary>
    Task<int> DeleteAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, CancellationToken ct = default);
}

/// <summary>A page of tree rows plus the total number of matching rows.</summary>
public sealed record TreePage(IReadOnlyList<TreeNodeItem> Items, int Total);

/// <summary>Everything an Insert/Update SP call needs, keyed by master-table column / SP parameter name.</summary>
public sealed class TreeMasterWrite
{
    public required Dictionary<string, object?> Values { get; init; }
    public required IReadOnlyList<string> Custom { get; init; }

    /// <summary>Bytes per slot (index 0 = fimage1); null = keep what is stored.</summary>
    public required IReadOnlyList<byte[]?> Images { get; init; }
    public required int UserId { get; init; }
    public required bool IsActive { get; init; }
    public required DateTime Now { get; init; }

    /// <summary>Product unit conversion / rates, written in the same transaction (Product Master only).</summary>
    public ProductSideWrite? Product { get; init; }
}

public sealed class TreeMasterRepository : ITreeMasterRepository
{
    private const int ImageSlots = 5;
    private const int CustomSlots = 10;

    /// <summary>The 1425-byte JPEG the desktop stores in empty attachment slots (ImageToStream of its default picture).</summary>
    public static readonly byte[] PlaceholderImage = LoadPlaceholder();
    /// <summary>
    /// SHA-256 of every "no image" placeholder the desktop has written: the 1425-byte one (older builds, and what
    /// the web writes) and the 1686-byte re-encoding current builds save (Properties.Resources.pictures through
    /// ConvertImageToBytes), seen in fl_attachheader and fl_productmasterAttach.
    /// </summary>
    private static readonly byte[][] PlaceholderHashes =
    [
        SHA256.HashData(PlaceholderImage),
        Convert.FromHexString("6C2CE7835BE5979DA04104675347D886F5A1E79E2766EB081CF17F82850B61DF")
    ];

    private readonly ICompanyConnectionFactory _connections;

    public TreeMasterRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public static bool IsPlaceholderOrEmpty(byte[]? image) =>
        image is null || image.Length == 0 || IsKnownPlaceholder(SHA256.HashData(image));

    private static bool IsKnownPlaceholder(byte[] hash) => PlaceholderHashes.Any(h => h.AsSpan().SequenceEqual(hash));

    public async Task<TreeMasterSettings> GetSettingsAsync(TreeMasterDefinition def, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var row = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {Q(def.SettingsTable)} WHERE fmasterid = 0", cancellationToken: ct));
        if (row is null)
            return new TreeMasterSettings();

        var s = new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase);
        string Get(string key) => s.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToString(v)!.Trim() : "";

        var title = Get("fTitle");
        var modes = s.Keys
            .Where(k => k.EndsWith("View", StringComparison.OrdinalIgnoreCase)
                        && !k.StartsWith("fcustom", StringComparison.OrdinalIgnoreCase)
                        && !k.StartsWith("fimage", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(k => k[..^4], k => FieldModes.Parse(Get(k)), StringComparer.OrdinalIgnoreCase);

        var custom = title.Length == 0 ? [] : Enumerable.Range(1, CustomSlots)
            .Select(i => new CustomFieldDefinition(i, Get($"fcustom{i}Text"), CustomFieldDefinition.ParseType(Get($"fcustom{i}dtype")), FieldModes.Parse(Get($"fcustom{i}View"))))
            .Where(c => c.Label.Length > 0)
            .ToList();

        var images = Enumerable.Range(1, ImageSlots)
            .Select(i => new ImageSlotDefinition(i, Get($"fimage{i}Text"), FieldModes.Parse(Get($"fimage{i}View"))))
            .Where(c => c.Label.Length > 0 && !c.Mode.IsHidden())
            .ToList();

        return new TreeMasterSettings
        {
            Title = title,
            FieldModes = modes,
            ShowTamilName = Get("fset2") == "1",
            SearchByCode = Get("fcustomer") == "1",
            DontRefreshPrintName = Get("DontrefreshDescAccMaster") == "1",
            Sets = Enumerable.Range(1, 15).ToDictionary(n => n, n => Get($"fset{n}")),
            CustomFields = custom,
            ImageSlots = images
        };
    }

    public async Task<IReadOnlyList<TreeNodeItem>> ListGroupsAsync(TreeMasterDefinition def, CancellationToken ct = default) =>
        (await NodesAsync(def, "m.fIsGrp = 1", null, 0, int.MaxValue, ct)).Items;

    public Task<TreePage> ListChildrenAsync(TreeMasterDefinition def, int parentId, int skip, int take, CancellationToken ct = default) =>
        NodesAsync(def, "m.fgrpid = @Arg", parentId, skip, take, ct);

    public Task<TreePage> SearchAsync(TreeMasterDefinition def, string text, MasterSearchField field, int skip, int take, CancellationToken ct = default) =>
        NodesAsync(def, field switch
        {
            MasterSearchField.Code => "m.fcode LIKE @Arg + '%' ESCAPE '\\'",
            MasterSearchField.NameOrCode => "(m.fname LIKE @Arg + '%' ESCAPE '\\' OR m.fcode LIKE @Arg + '%' ESCAPE '\\')",
            _ => "m.fname LIKE @Arg + '%' ESCAPE '\\'"
        }, MasterSql.EscapeLike(text.Trim()), skip, take, ct);

    public async Task<TreeMasterRecord?> GetAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var master = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {Q(def.MasterTable)} WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
        if (master is null)
            return null;

        var row = new Dictionary<string, object?>(master, StringComparer.OrdinalIgnoreCase);
        var header = await conn.QueryFirstOrDefaultAsync<HeaderRow>(new CommandDefinition(
            $"SELECT fstatus AS Status, fcreationtime AS Created, flastedittime AS Edited FROM {Q(def.HeaderTable)} WHERE fheaderid = @Id",
            new { Id = id }, cancellationToken: ct));

        var customRow = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {Q(def.CustomTable)} WHERE fcustomid = @Id", new { Id = id }, cancellationToken: ct));
        // Custom columns are nvarchar by default, but the desktop retypes a column when its field becomes a
        // date (fl_customermastercustom/fl_shiptomastercustom.fcustom1 are `date`). Read typed values in an
        // invariant form so passing them back unchanged can't swap day and month.
        static string Stored(object? v) => v switch
        {
            null or DBNull => "",
            DateTime d => $"{d.Year}-{d.Month}-{d.Day}",
            IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
            _ => Convert.ToString(v)!.Trim()
        };
        var custom = Enumerable.Range(1, CustomSlots)
            .Select(i => customRow is not null && customRow.TryGetValue($"fcustom{i}", out var v) ? Stored(v) : "")
            .ToList();

        var imageSql = string.Join(", ", Enumerable.Range(1, ImageSlots).Select(i =>
            $"CAST(CASE WHEN fimage{i} IS NULL OR DATALENGTH(fimage{i}) = 0 OR HASHBYTES('SHA2_256', CAST(fimage{i} AS varbinary(max))) IN (@Ph0, @Ph1) THEN 0 ELSE 1 END AS bit) AS I{i}"));
        var flags = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT {imageSql} FROM {Q(def.AttachTable)} WHERE fattid = @Id",
            new { Id = id, Ph0 = PlaceholderHashes[0], Ph1 = PlaceholderHashes[1] }, cancellationToken: ct));
        var hasImage = Enumerable.Range(1, ImageSlots).Select(i => flags is not null && Convert.ToBoolean(flags[$"I{i}"])).ToList();

        return new TreeMasterRecord
        {
            Id = id,
            ParentId = Convert.ToInt32(row["fgrpid"]),
            IsGroup = Convert.ToInt32(row["fIsGrp"]) == 1,
            IsDefault = Convert.ToInt32(row["fdefaultacc"]) == 1,
            SeqId = Convert.ToInt32(row["fseqid"]),
            // A row without a header (desktop InsertEmptyMasterHeader case) counts as active.
            IsActive = header is null || header.Status != 0,
            CreatedAt = header?.Created is { Year: > 1900 } created ? created : null,
            EditedAt = header?.Edited is { Year: > 1900 } edited ? edited : null,
            Row = row,
            Custom = custom,
            HasImage = hasImage
        };
    }

    public async Task<byte[]?> GetImageAsync(TreeMasterDefinition def, int id, int slot, CancellationToken ct = default)
    {
        if (slot is < 1 or > ImageSlots)
            return null;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var bytes = await conn.ExecuteScalarAsync<byte[]?>(new CommandDefinition(
            $"SELECT CAST(fimage{slot} AS varbinary(max)) FROM {Q(def.AttachTable)} WHERE fattid = @Id AND fattid <> 0", new { Id = id }, cancellationToken: ct));
        return IsPlaceholderOrEmpty(bytes) ? null : bytes;
    }

    public async Task<IReadOnlyList<LookupItem>> ComboOptionsAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition("""
            SELECT fmasterid AS Id, fname AS Name FROM fl_customcombobox
            WHERE fcolumnindex = @Column AND fmasterindex = @Master AND ISNULL(fview, '') <> 'Hidden' AND fmasterid <> 0
            ORDER BY fseqid, fname
            """, new { Column = columnIndex.ToString(), Master = def.ComboMasterIndex }, cancellationToken: ct))).AsList();
    }

    public Task<bool> NameExistsAsync(TreeMasterDefinition def, string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync(def.NameExistsProc, name, excludeId, ct);

    public Task<bool> CodeExistsAsync(TreeMasterDefinition def, string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync(def.CodeExistsProc, code, excludeId, ct);

    public async Task<IReadOnlyList<string>> CustomColumnTypesAsync(TreeMasterDefinition def, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var types = (await conn.QueryAsync<LookupItemText>(new CommandDefinition(
            "SELECT name AS [Key], TYPE_NAME(user_type_id) AS [Value] FROM sys.columns WHERE object_id = OBJECT_ID(@Table) AND name LIKE 'fcustom%'",
            new { Table = "dbo." + def.CustomTable }, cancellationToken: ct)))
            .ToDictionary(c => c.Key, c => c.Value, StringComparer.OrdinalIgnoreCase);
        return Enumerable.Range(1, CustomSlots).Select(i => types.GetValueOrDefault($"fcustom{i}", "nvarchar")).ToList();
    }

    public async Task<IReadOnlyList<int>> SubtreeIdsAsync(TreeMasterDefinition def, int groupId, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<int>(new CommandDefinition($"""
            WITH tree AS (
                SELECT fmasterid, 0 AS depth FROM {Q(def.MasterTable)} WHERE fmasterid = @Id AND fmasterid <> 0
                UNION ALL
                SELECT m.fmasterid, t.depth + 1 FROM {Q(def.MasterTable)} m JOIN tree t ON m.fgrpid = t.fmasterid
                WHERE m.fmasterid <> 0 AND m.fmasterid <> m.fgrpid AND t.depth < 100)
            SELECT fmasterid FROM tree ORDER BY depth, fmasterid
            """, new { Id = groupId }, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyDictionary<int, int>> GroupAccountTypesAsync(TreeMasterDefinition def, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int Id, int Type)>(new CommandDefinition(
            $"SELECT fmasterid, ISNULL(fAccounType, 0) FROM {Q(def.MasterTable)} WHERE fIsGrp = 1 AND fmasterid <> 0", cancellationToken: ct));
        return rows.ToDictionary(r => r.Id, r => r.Type);
    }

    public async Task<string> SortGroupAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var sort = await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            $"SELECT TOP (1) fsortgroup FROM {Q(def.PropertyTable)} WHERE fmid = @Id AND fmasterindex = @Index ORDER BY fmasterid",
            new { Id = id, Index = def.MasterIndex }, cancellationToken: ct));
        return sort?.Trim() is "Name" or "Code" ? sort.Trim() : "None";
    }

    public async Task SavePropertiesAsync(TreeMasterDefinition def, int id, string sortGroup, bool inactive, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var args = new { Id = id, Index = def.MasterIndex, Sort = sortGroup, Inactive = inactive ? 1 : 0, Status = inactive ? 0 : 1 };
        // GetPropertyMasteridForMasterindex: one property row per (row, master); insert or update it.
        await conn.ExecuteAsync(new CommandDefinition($"""
            IF EXISTS (SELECT 1 FROM {Q(def.PropertyTable)} WHERE fmid = @Id AND fmasterindex = @Index)
                UPDATE {Q(def.PropertyTable)} SET fsortgroup = @Sort, factive = @Inactive WHERE fmid = @Id AND fmasterindex = @Index
            ELSE
                INSERT INTO {Q(def.PropertyTable)} (fmid, fmasterindex, fsortgroup, factive) VALUES (@Id, @Index, @Sort, @Inactive)
            """, args, tx, cancellationToken: ct));
        // UpdateInactive(GetGroupItemlistMasterUsingComma): the row and everything below it.
        await conn.ExecuteAsync(new CommandDefinition($"""
            WITH tree AS (
                SELECT fmasterid, 0 AS depth FROM {Q(def.MasterTable)} WHERE fmasterid = @Id AND fmasterid <> 0
                UNION ALL
                SELECT m.fmasterid, t.depth + 1 FROM {Q(def.MasterTable)} m JOIN tree t ON m.fgrpid = t.fmasterid
                WHERE m.fmasterid <> 0 AND m.fmasterid <> m.fgrpid AND t.depth < 100)
            UPDATE h SET fstatus = @Status FROM {Q(def.HeaderTable)} h
            WHERE h.fheaderid IN (SELECT m.fheaderid FROM {Q(def.MasterTable)} m JOIN tree t ON t.fmasterid = m.fmasterid)
            """, args, tx, cancellationToken: ct));
        // Re-sort the group's rows within their current block of the tree order.
        var first = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            $"SELECT MIN(fseqid) FROM {Q(def.MasterTable)} WHERE fgrpid = @Id AND fmasterid <> 0 AND fmasterid <> fgrpid", args, tx, cancellationToken: ct));
        if (first is { } seq)
            await SortGroupIfConfiguredAsync(conn, tx, def, id, seq, ct);
        await tx.CommitAsync(ct);
    }

    public async Task MoveAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, int targetGroupId, int targetAccountType, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var table = Q(def.MasterTable);
        var args = new { Ids = ids.ToArray(), Target = targetGroupId, Type = targetAccountType };
        await conn.ExecuteAsync(new CommandDefinition($"""
            DECLARE @moved TABLE (id int PRIMARY KEY);
            -- The chosen rows and everything below them (a group moves with its subtree).
            WITH tree AS (
                SELECT fmasterid, 0 AS depth FROM {table} WHERE fmasterid IN @Ids AND fmasterid <> 0
                UNION ALL
                SELECT m.fmasterid, t.depth + 1 FROM {table} m JOIN tree t ON m.fgrpid = t.fmasterid
                WHERE m.fmasterid <> 0 AND m.fmasterid <> m.fgrpid AND t.depth < 100)
            INSERT @moved SELECT DISTINCT fmasterid FROM tree;

            -- The target group's block: the group and its subtree, without the moved rows; they go after its last row.
            DECLARE @end int;
            WITH target AS (
                SELECT fmasterid, 0 AS depth FROM {table} WHERE fmasterid = @Target
                UNION ALL
                SELECT m.fmasterid, t.depth + 1 FROM {table} m JOIN target t ON m.fgrpid = t.fmasterid
                WHERE m.fmasterid <> 0 AND m.fmasterid <> m.fgrpid AND t.depth < 100)
            SELECT @end = MAX(m.fseqid) FROM {table} m JOIN target t ON t.fmasterid = m.fmasterid WHERE m.fmasterid NOT IN (SELECT id FROM @moved);

            UPDATE {table} SET fgrpid = @Target, fGtype = @Type WHERE fmasterid IN @Ids;

            ;WITH s AS (
                SELECT fseqid, ROW_NUMBER() OVER (ORDER BY
                    CASE WHEN fmasterid IN (SELECT id FROM @moved) THEN @end ELSE fseqid END,
                    CASE WHEN fmasterid IN (SELECT id FROM @moved) THEN 1 ELSE 0 END,
                    fseqid) AS rn
                FROM {table} WHERE fseqid >= 0 AND fmasterid <> 0)
            UPDATE s SET fseqid = rn;
            """, args, tx, cancellationToken: ct));
        var first = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            $"SELECT MIN(fseqid) FROM {table} WHERE fgrpid = @Target AND fmasterid <> 0 AND fmasterid <> fgrpid", args, tx, cancellationToken: ct));
        if (first is { } seq)
            await SortGroupIfConfiguredAsync(conn, tx, def, targetGroupId, seq, ct);
        await tx.CommitAsync(ct);
    }

    public async Task<int> InsertAsync(TreeMasterDefinition def, TreeMasterWrite write, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var parentId = Convert.ToInt32(write.Values["fgrpid"]);
        // GetSeqid(group) + 1: the new row goes straight after its group in the global tree order.
        var seq = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            $"SELECT fseqid FROM {Q(def.MasterTable)} WHERE fmasterid = @Id", new { Id = parentId }, tx, cancellationToken: ct)) ?? 0;
        seq += 1;

        var values = Merge(write, extra: new()
        {
            ["fmasid"] = 0, ["fseqid"] = seq, ["fuserc"] = write.UserId,
            ["fcreationdt"] = write.Now.Date, ["fcreationtime"] = write.Now,
            ["custflg"] = 0, ["headflg"] = 0, ["attflag"] = 0
        });
        var (p, output) = await StoredProcedureParameters.BuildAsync(conn, tx, def.InsertProc, values, PlaceholderImage, write.Now);
        await conn.ExecuteAsync(new CommandDefinition("dbo." + def.InsertProc, p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        var id = output is null ? 0 : p.Get<int?>(output) ?? 0;
        if (id <= 0)
        {
            await tx.RollbackAsync(ct);
            return 0;
        }

        if (write.Product is { } side && def.ProductProfile is { } product)
            await WriteProductSideAsync(conn, tx, product, id, side, ct);

        // UpdateAccountsSequence: shift every later row down by one.
        await conn.ExecuteAsync(new CommandDefinition($"""
            ;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn
                        FROM {Q(def.MasterTable)} WHERE fseqid >= @Seq AND fmasterid <> @Id AND fmasterid <> 0)
            UPDATE s SET fseqid = @Seq + rn
            """, new { Seq = seq, Id = id }, tx, cancellationToken: ct));

        await SortGroupIfConfiguredAsync(conn, tx, def, parentId, seq, ct);
        await tx.CommitAsync(ct);
        return id;
    }

    public async Task<int> UpdateAsync(TreeMasterDefinition def, int id, TreeMasterWrite write, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        // The Update SP only UPDATEs the side tables; create missing rows first (desktop IsMaster*IdExist /
        // InsertEmptyMaster*; its attach variant always wrote to fl_customermasterAttach).
        await conn.ExecuteAsync(new CommandDefinition($"""
            IF NOT EXISTS (SELECT 1 FROM {Q(def.HeaderTable)} WHERE fheaderid = @Id)
                INSERT {Q(def.HeaderTable)} (fheaderid, fuser, fstatus, fcreationdt, fcreationtime, flasteditdt, flastedittime, fuserc)
                VALUES (@Id, @User, 1, '19000101', '19000101', '19000101', '19000101', @User);
            IF NOT EXISTS (SELECT 1 FROM {Q(def.CustomTable)} WHERE fcustomid = @Id)
                INSERT {Q(def.CustomTable)} (fcustomid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10)
                VALUES (@Id, '', '', '', '', '', '', '', '', '', '');
            IF NOT EXISTS (SELECT 1 FROM {Q(def.AttachTable)} WHERE fattid = @Id)
                INSERT {Q(def.AttachTable)} (fattid, fimage1, fimage2, fimage3, fimage4, fimage5)
                VALUES (@Id, @Ph, @Ph, @Ph, @Ph, @Ph);
            """, new { Id = id, User = write.UserId, Ph = PlaceholderImage }, tx, cancellationToken: ct));

        // The Update SP rewrites all five images: fill unchanged slots with what is stored.
        var stored = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT {string.Join(", ", Enumerable.Range(1, ImageSlots).Select(i => $"CAST(fimage{i} AS varbinary(max)) AS fimage{i}"))} FROM {Q(def.AttachTable)} WHERE fattid = @Id",
            new { Id = id }, tx, cancellationToken: ct));
        var images = Enumerable.Range(0, ImageSlots)
            .Select(i => write.Images[i] ?? (stored?[$"fimage{i + 1}"] as byte[]) ?? PlaceholderImage)
            .ToList();

        var values = Merge(write, imagesOverride: images, extra: new() { ["fmasterid"] = id });
        var (p, output) = await StoredProcedureParameters.BuildAsync(conn, tx, def.UpdateProc, values, PlaceholderImage, write.Now);
        await conn.ExecuteAsync(new CommandDefinition("dbo." + def.UpdateProc, p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        var status = output is null ? 1 : p.Get<int?>(output) ?? 0;

        if (status == 1 && write.Product is { } side && def.ProductProfile is { } product)
            await WriteProductSideAsync(conn, tx, product, id, side, ct);

        await tx.CommitAsync(ct);
        return status;
    }

    public async Task<int> DeleteAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, CancellationToken ct = default)
    {
        var targets = ids.Where(i => i > 0).Distinct().ToArray();
        if (targets.Length == 0)
            return 0;

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        try
        {
            var deleted = await conn.ExecuteAsync(new CommandDefinition(
                $"DELETE FROM {Q(def.MasterTable)} WHERE fmasterid IN @Ids", new { Ids = targets }, tx, cancellationToken: ct));
            await conn.ExecuteAsync(new CommandDefinition($"""
                DELETE FROM {Q(def.CustomTable)} WHERE fcustomid IN @Ids;
                DELETE FROM {Q(def.HeaderTable)} WHERE fheaderid IN @Ids;
                DELETE FROM {Q(def.AttachTable)} WHERE fattid IN @Ids;
                """, new { Ids = targets }, tx, cancellationToken: ct));
            if (def.ProductProfile is { } product)
            {
                // ICommonFunctions.DeleteRateMaster / DeleteRateMasterGroup
                await conn.ExecuteAsync(new CommandDefinition($"""
                    DELETE FROM {Q(product.RateTable)} WHERE fprodid IN @Ids;
                    DELETE FROM {Q(product.UnitConversionTable)} WHERE fproductid IN @Ids;
                    """, new { Ids = targets }, tx, cancellationToken: ct));
            }
            // UpdateAccountsSequenceZero: close the gaps.
            await conn.ExecuteAsync(new CommandDefinition($"""
                ;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY fseqid) AS rn
                            FROM {Q(def.MasterTable)} WHERE fseqid >= 0 AND fmasterid <> 0)
                UPDATE s SET fseqid = rn
                """, transaction: tx, cancellationToken: ct));
            await tx.CommitAsync(ct);
            return deleted;
        }
        catch
        {
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<UnitConversion?> GetUnitConversionAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default)
    {
        var product = def.ProductProfile ?? throw new InvalidOperationException($"{def.DisplayName} has no unit conversion.");
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QueryFirstOrDefaultAsync<UnitRow>(new CommandDefinition($"""
            SELECT funit1, funit2, funit3, funit4, funit4rate, funit5, funit5rate, funit6, funit6rate
            FROM {Q(product.UnitConversionTable)} WHERE fproductid = @Id
            """, new { Id = productId }, cancellationToken: ct));
        return row is null ? null : new UnitConversion(row.funit1, row.funit2, row.funit3,
            [row.funit4, row.funit5, row.funit6], [row.funit4rate, row.funit5rate, row.funit6rate]);
    }

    public async Task<EffectiveRates> GetEffectiveRatesAsync(TreeMasterDefinition def, int productId, int priceBookId, DateTime date, CancellationToken ct = default)
    {
        var product = def.ProductProfile ?? throw new InvalidOperationException($"{def.DisplayName} has no rates.");
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var rows = (await conn.QueryAsync<RateRow>(new CommandDefinition($"""
            SELECT r.faccounttype AS Kind, r.fdate AS Date, r.frate AS Rate, r.frate1 AS Rate1, r.frate2 AS Rate2,
                   r.fsalestax AS SalesTax, r.fpurchasetax AS PurchaseTax
            FROM {Q(product.RateTable)} r
            WHERE r.fprodid = @Product AND r.fpricebookid = @Book AND r.faccountid = 0 AND r.fcostcenterid = 0
              AND r.faccounttype IN (1, 2) AND r.fdate <= @Date
              AND r.fmasterid = (SELECT TOP (1) x.fmasterid FROM {Q(product.RateTable)} x
                                 WHERE x.fprodid = r.fprodid AND x.fpricebookid = r.fpricebookid AND x.faccountid = 0
                                   AND x.fcostcenterid = 0 AND x.faccounttype = r.faccounttype AND x.fdate <= @Date
                                 ORDER BY x.fdate DESC, x.fmasterid DESC)
            """, new { Product = productId, Book = priceBookId, Date = date.Date }, cancellationToken: ct))).AsList();
        RateRow? Pick(int kind) => rows.FirstOrDefault(r => r.Kind == kind);
        static RateValues? Values(RateRow? r) => r is null ? null : new RateValues(r.Rate, r.Rate1, r.Rate2, r.SalesTax, r.PurchaseTax);
        return new EffectiveRates(Values(Pick(RateKinds.Selling)), Values(Pick(RateKinds.Buying)),
            Pick(RateKinds.Selling)?.Date, Pick(RateKinds.Buying)?.Date);
    }

    public async Task<int> LastPriceBookAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default)
    {
        var product = def.ProductProfile ?? throw new InvalidOperationException($"{def.DisplayName} has no rates.");
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition($"""
            SELECT TOP (1) fpricebookid FROM {Q(product.RateTable)}
            WHERE fprodid = @Id AND faccountid = 0 AND fcostcenterid = 0 ORDER BY fdate DESC, fmasterid DESC
            """, new { Id = productId }, cancellationToken: ct)) ?? 0;
    }

    public async Task<DateTime?> LastRateDateAsync(TreeMasterDefinition def, int productId, int priceBookId, CancellationToken ct = default)
    {
        var product = def.ProductProfile ?? throw new InvalidOperationException($"{def.DisplayName} has no rates.");
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<DateTime?>(new CommandDefinition($"""
            SELECT MAX(fdate) FROM {Q(product.RateTable)}
            WHERE fprodid = @Id AND fpricebookid = @Book AND fcostcenterid = 0 AND faccountid = 0
            """, new { Id = productId, Book = priceBookId }, cancellationToken: ct));
    }

    public Task<bool> BarcodeExistsAsync(TreeMasterDefinition def, string barcode, bool second, int excludeId, CancellationToken ct = default)
    {
        var product = def.ProductProfile ?? throw new InvalidOperationException($"{def.DisplayName} has no barcodes.");
        return _connections.ExistsAsync(second ? product.Barcode2ExistsProc : product.BarcodeExistsProc, barcode, excludeId, ct);
    }

    /// <summary>
    /// The product form's side-table writes (IProductMaster.Insert/UpdateUnitConversion, IRateMaster.
    /// GetRateExistFlag + InsertRateMaster / UpdateRateMasterThree), parameterised and in the caller's transaction.
    /// </summary>
    private static async Task WriteProductSideAsync(DbConnection conn, DbTransaction tx, ProductProfileDefinition product, int productId, ProductSideWrite side, CancellationToken ct)
    {
        var u = side.Units;
        await conn.ExecuteAsync(new CommandDefinition($"""
            IF EXISTS (SELECT 1 FROM {Q(product.UnitConversionTable)} WHERE fproductid = @Id)
                UPDATE {Q(product.UnitConversionTable)}
                SET funit1 = @U1, funit2 = @U2, funit3 = @U3, funit4 = @U4, funit4rate = @R4, funit5 = @U5, funit5rate = @R5, funit6 = @U6, funit6rate = @R6
                WHERE fproductid = @Id
            ELSE
                INSERT INTO {Q(product.UnitConversionTable)}
                    (fproductid, funit1, funit2, funit3, funit4, funit4rate, funit4decimal, funit5, funit5rate, funit5decimal, funit6, funit6rate, funit6decimal)
                VALUES (@Id, @U1, @U2, @U3, @U4, @R4, 2, @U5, @R5, 2, @U6, @R6, 2)
            """, new
            {
                Id = productId, U1 = u.BaseUnitId, U2 = u.PurchaseUnitId, U3 = u.SaleUnitId,
                U4 = u.ConversionUnitIds[0], R4 = u.ConversionValues[0],
                U5 = u.ConversionUnitIds[1], R5 = u.ConversionValues[1],
                U6 = u.ConversionUnitIds[2], R6 = u.ConversionValues[2]
            }, tx, cancellationToken: ct));

        if (side.Rates is not { } rates)
            return;
        foreach (var (kind, values) in new[] { (RateKinds.Selling, rates.Selling), (RateKinds.Buying, rates.Buying) })
        {
            if (values is null)
                continue;
            var existing = await conn.ExecuteScalarAsync<int?>(new CommandDefinition($"""
                SELECT TOP (1) fmasterid FROM {Q(product.RateTable)}
                WHERE fprodid = @Id AND faccounttype = @Kind AND fdate = @Date AND fpricebookid = @Book AND faccountid = 0 AND fcostcenterid = 0
                ORDER BY fmasterid
                """, new { Id = productId, Kind = kind, Date = rates.Date.Date, Book = rates.PriceBookId }, tx, cancellationToken: ct));
            if (existing is { } rateId)
            {
                await conn.ExecuteAsync(new CommandDefinition($"""
                    UPDATE {Q(product.RateTable)} SET frate = @Rate, frate1 = @Rate1, frate2 = @Rate2, fsalestax = @SalesTax, fpurchasetax = @PurchaseTax
                    WHERE fmasterid = @RateId
                    """, new { values.Rate, values.Rate1, values.Rate2, SalesTax = values.SalesTaxId, PurchaseTax = values.PurchaseTaxId, RateId = rateId },
                    tx, cancellationToken: ct));
            }
            else
            {
                var p = new DynamicParameters();
                p.Add("@fmasid", 0, DbType.Int32);  // SP assigns MAX+1
                p.Add("@fprodid", productId, DbType.Int32);
                p.Add("@fpricebookid", rates.PriceBookId, DbType.Int32);
                p.Add("@faccountid", 0, DbType.Int32);
                p.Add("@faccounttype", kind, DbType.Int32);
                p.Add("@fcostcenterid", 0, DbType.Int32);
                p.Add("@fdate", rates.Date.Date, DbType.Date);
                p.Add("@frate", values.Rate, DbType.Double);
                p.Add("@frate1", values.Rate1, DbType.Double);
                p.Add("@frate2", values.Rate2, DbType.Double);
                for (var i = 3; i <= 8; i++)
                    p.Add($"@frate{i}", 0d, DbType.Double);
                p.Add("@fsalestax", values.SalesTaxId, DbType.Int32);
                p.Add("@fpurchasetax", values.PurchaseTaxId, DbType.Int32);
                p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(new CommandDefinition("dbo.InsertRateMaster", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
        }
    }

    private sealed class UnitRow
    {
        public int funit1 { get; init; }
        public int funit2 { get; init; }
        public int funit3 { get; init; }
        public int funit4 { get; init; }
        public double funit4rate { get; init; }
        public int funit5 { get; init; }
        public double funit5rate { get; init; }
        public int funit6 { get; init; }
        public double funit6rate { get; init; }
    }

    private sealed class RateRow
    {
        public int Kind { get; init; }
        public DateTime Date { get; init; }
        public double Rate { get; init; }
        public double Rate1 { get; init; }
        public double Rate2 { get; init; }
        public int SalesTax { get; init; }
        public int PurchaseTax { get; init; }
    }

    /// <summary>
    /// UpdateAccountsSequenceOrderBy: when the group has a "Name"/"Code" sort property and no sub-groups,
    /// renumber its rows in natural order right after the group.
    /// </summary>
    private static async Task SortGroupIfConfiguredAsync(DbConnection conn, DbTransaction tx, TreeMasterDefinition def, int groupId, int seq, CancellationToken ct)
    {
        var subGroups = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM {Q(def.MasterTable)} WHERE fgrpid = @Id AND fIsGrp = 1 AND fmasterid <> 0", new { Id = groupId }, tx, cancellationToken: ct));
        if (subGroups > 0)
            return;

        var sort = await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            $"SELECT TOP (1) fsortgroup FROM {Q(def.PropertyTable)} WHERE fmid = @Id AND fmasterindex = @Index",
            new { Id = groupId, Index = def.MasterIndex }, tx, cancellationToken: ct));
        var column = sort?.Trim() switch { "Name" => "fname", "Code" => "fcode", _ => null };
        if (column is null)
            return;

        await conn.ExecuteAsync(new CommandDefinition($"""
            ;WITH s AS (SELECT fseqid, ROW_NUMBER() OVER (ORDER BY
                    LEFT({column}, CASE PATINDEX('%[0-9]%', {column}) WHEN 0 THEN LEN({column}) ELSE PATINDEX('%[0-9]%', {column}) - 1 END),
                    RIGHT(REPLICATE('0', 100) + SUBSTRING({column}, CASE PATINDEX('%[0-9]%', {column}) WHEN 0 THEN LEN({column}) ELSE PATINDEX('%[0-9]%', {column}) END, LEN({column})), 100)) AS rn
                FROM {Q(def.MasterTable)} WHERE fgrpid = @Group AND fmasterid <> 0)
            UPDATE s SET fseqid = @Start + rn
            """, new { Group = groupId, Start = seq - 1 }, tx, cancellationToken: ct));
    }

    private static Dictionary<string, object?> Merge(TreeMasterWrite write, Dictionary<string, object?> extra, IReadOnlyList<byte[]>? imagesOverride = null)
    {
        var values = new Dictionary<string, object?>(write.Values, StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < CustomSlots; i++)
            values[$"fcustom{i + 1}"] = i < write.Custom.Count ? write.Custom[i] : "";
        for (var i = 0; i < ImageSlots; i++)
            values[$"fimage{i + 1}"] = imagesOverride?[i] ?? write.Images[i] ?? PlaceholderImage;
        values["fuser"] = write.UserId;
        values["fstatus"] = write.IsActive ? 1 : 0;
        values["flasteditdt"] = write.Now.Date;
        values["flastedittime"] = write.Now;
        foreach (var (k, v) in extra)
            values[k] = v;
        return values;
    }

    private async Task<TreePage> NodesAsync(TreeMasterDefinition def, string where, object? arg, int skip, int take, CancellationToken ct)
    {
        var from = $"""
            FROM {Q(def.MasterTable)} m
            LEFT JOIN {Q(def.HeaderTable)} h ON h.fheaderid = m.fheaderid
            WHERE m.fmasterid <> 0 AND {where}
            """;
        var sql = $"""
            SELECT m.fmasterid AS Id, m.fgrpid AS ParentId, m.fname AS Name, m.fcode AS Code,
                   CAST(CASE WHEN m.fIsGrp = 1 THEN 1 ELSE 0 END AS bit) AS IsGroup, m.fseqid AS SeqId,
                   CAST(CASE WHEN ISNULL(h.fstatus, 1) <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   CAST(CASE WHEN m.fdefaultacc = 1 THEN 1 ELSE 0 END AS bit) AS IsDefault
            {from}
            ORDER BY m.fseqid, m.fname
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
            SELECT COUNT(*) {from};
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new { Arg = arg, Skip = Math.Max(0, skip), Take = Math.Max(1, take) }, cancellationToken: ct));
        var items = (await multi.ReadAsync<TreeNodeItem>()).AsList();
        var total = await multi.ReadSingleAsync<int>();
        return new TreePage(items, total);
    }

    private sealed class LookupItemText
    {
        public string Key { get; init; } = "";
        public string Value { get; init; } = "";
    }

    private sealed class HeaderRow
    {
        public int Status { get; init; }
        public DateTime? Created { get; init; }
        public DateTime? Edited { get; init; }
    }

    private static string Q(string identifier) => "[" + identifier.Replace("]", "]]") + "]";

    private static byte[] LoadPlaceholder()
    {
        using var stream = typeof(TreeMasterRepository).Assembly.GetManifestResourceStream("Manishee.Data.TreeMasters.placeholder-image.bin")
            ?? throw new InvalidOperationException("Embedded placeholder image missing.");
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }
}
