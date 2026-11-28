using System.Data;
using System.Data.Common;
using System.Globalization;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.Vouchers;

namespace Manishee.Data.Vouchers;

public sealed class VoucherFormData
{
    /// <summary>The party box's entries: name and code (shown as "Name (Code)").</summary>
    public IReadOnlyList<MasterOption> Parties { get; init; } = [];
    public IReadOnlyList<LookupItem> Accounts { get; init; } = [];
    public IReadOnlyList<LookupItem> States { get; init; } = [];
    public IReadOnlyList<PaymentTermOption> PaymentTerms { get; init; } = [];
    public IReadOnlyList<LookupItem> PriceBooks { get; init; } = [];
    public IReadOnlyList<LookupItem> Currencies { get; init; } = [];

    /// <summary>fl_currency.fconvrate per currency: the read-only "Conversion" box (LoadConversionForCurrency).</summary>
    public IReadOnlyDictionary<int, double> CurrencyRates { get; init; } = new Dictionary<int, double>();

    /// <summary>
    /// What goes before the invoice total per currency: fl_currency.currSymbol (₹, $), or the currency name when no
    /// usable symbol is stored (blank, or "?" from a symbol saved without Unicode).
    /// </summary>
    public IReadOnlyDictionary<int, string> CurrencySymbols { get; init; } = new Dictionary<int, string>();
    public IReadOnlyList<LookupItem> CostCenters { get; init; } = [];
    public IReadOnlyList<LookupItem> Warehouses { get; init; } = [];

    /// <summary>
    /// Transaction Settings' fdebitAccdef / fcreditAccdef / fcostcenterdef / fwarehousedef as frm_salinv loads them
    /// (LoadChainGroup): a group lists everything under it; a child lists its parent group's records and is the default.
    /// </summary>
    public ChainSetting Party { get; init; } = ChainSetting.All;
    public ChainSetting Account { get; init; } = ChainSetting.All;
    public ChainSetting CostCenter { get; init; } = ChainSetting.All;
    public ChainSetting Warehouse { get; init; } = ChainSetting.All;
    public IReadOnlyList<ProductOption> Products { get; init; } = [];
    public IReadOnlyList<VoucherTaxRates> Taxes { get; init; } = [];
    public int CompanyState { get; init; }
}

/// <summary>
/// One header setting of Transaction Settings (LoadChainGroup / TransactionLoadChainGroup): <paramref name="Group"/> is the
/// group whose records (any depth, not groups) the box lists, 0 = all; <paramref name="Default"/> the record selected on a
/// new voucher, 0 = none. A group chosen in the settings lists its records with none selected; a child chosen lists the
/// records of its parent group with itself selected.
/// </summary>
public sealed record ChainSetting(int Group, int Default)
{
    public static readonly ChainSetting All = new(0, 0);
}

public sealed record PaymentTermOption(int Id, string Name, double CreditDays);
public sealed record ProductOption(int Id, string Name, string PrintName, int TaxId, string Code)
{
    /// <summary>Product Master searches by code: the box shows "Code (Name)".</summary>
    public bool CodeFirst { get; init; }

    /// <summary>The product box's text: "Name (Code)" ("Code (Name)" by code), or the name.</summary>
    public string Text => MasterText.Of(Name, Code, CodeFirst);
    public MasterOption Option => new(Id, Name, Code) { CodeFirst = CodeFirst };
}

/// <summary>What was stored for a voucher, to fill the edit form.</summary>
public sealed class StoredVoucherInput
{
    public required VoucherInput Input { get; init; }
    public required VoucherStatus Status { get; init; }
    public required int FinancialYearId { get; init; }
}

public enum VoucherSaveOutcome { Saved, DuplicateNumber, NotFound, NoNumber, SerialTaken }

/// <param name="Serial">SerialTaken: the serial number another voucher stocked in or issued meanwhile.</param>
public sealed record VoucherSaveResult(VoucherSaveOutcome Outcome, int Id, string Number, string? Serial = null);

/// <summary>A serial number a stock-in voucher brought in that a later voucher has issued (frm_salinv: "Serial No Issued").</summary>
public sealed record IssuedSerial(int ProductId, string No);

/// <summary>Write side of frm_salinv (SaveFunction, btn_delete_Click / ICommonFunctions.DeleteAll).</summary>
public interface IVoucherWriteRepository
{
    /// <param name="cashBankParties">
    /// Contra: with no party group in the settings, the party list is the cash and bank accounts (account types 4, 5 and the
    /// accounts under them) instead of every account.
    /// </param>
    /// <param name="cashBankParties">Contra: with no debit setting the party list is the cash and bank accounts.</param>
    /// <param name="cashBankAccounts">Receipt / Payment / Petty Cash: with no credit setting the account list is the cash and
    /// bank accounts (LoadAccountMaster, voucherfdflg 15-17: TransactionLoadChainGroupPRPC).</param>
    Task<VoucherFormData> FormDataAsync(VoucherSettings settings, CancellationToken ct = default, bool cashBankParties = false, bool cashBankAccounts = false);
    Task<VoucherPartyInfo?> PartyAsync(int id, CancellationToken ct = default);

    /// <summary>Attachment slots (1-5) of a voucher holding a real picture (not the desktop's "no picture" placeholder).</summary>
    Task<IReadOnlyList<int>> AttachmentSlotsAsync(int voucherId, CancellationToken ct = default);

    /// <summary>The picture in an attachment slot; null when empty (the placeholder) or missing.</summary>
    Task<byte[]?> AttachmentAsync(int voucherId, int slot, CancellationToken ct = default);

    /// <summary>ListCustomComboboxVoucher: the values of each Combobox custom field (by slot), from fl_customcomboboxvoucher.</summary>
    Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> CustomOptionsAsync(int voucherIndex, CancellationToken ct = default);

    /// <summary>
    /// ListCustomComboboxVoucherDGV: the values of each Combobox grid column, keyed by the column's settings number (the N of
    /// DBnameN), from fl_customdgvcomboboxvoucher.
    /// </summary>
    Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> GridOptionsAsync(int voucherIndex, CancellationToken ct = default);

    /// <summary>ICommonFunctions.Loadshiptomaster: the ship-to records configured for a customer in Ship To Master.</summary>
    Task<IReadOnlyList<LookupItem>> ShipTosAsync(int customerId, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, VoucherProductInfo>> ProductsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<FinancialYear?> FinancialYearAsync(int id, CancellationToken ct = default);

    /// <summary>fl_inventorysettings column value (ICommonFunctions.Getinventorysetting).</summary>
    Task<int> InventorySettingAsync(string column, CancellationToken ct = default);

    /// <summary>Stock on a date excluding this voucher (ICommonFunctions.UpdateProductQtyChk / flview_StockValue).</summary>
    Task<double> AvailableStockAsync(VoucherDefinition type, int financialYearId, string? number, int productId, DateTime date, int warehouseId, CancellationToken ct = default);

    /// <summary>
    /// ICommonFunctions.GetCustomerOrderno: another voucher of this type and year already carries this order / bill no for
    /// the party (frm_salinv: "Already Bill No Exists" on purchase bills).
    /// </summary>
    Task<bool> PartyBillNoUsedAsync(VoucherDefinition type, int financialYearId, string? number, int partyId, string billNo, CancellationToken ct = default);

    /// <summary>
    /// ICommonFunctions.GetRates (dbo.overallRate): the latest non-zero rate (frate, frate1 … frate8 by <paramref name="value"/>)
    /// on or before the date for the product, price book, selling (1) / buying (2) kind, account and cost center; null when none.
    /// </summary>
    Task<double?> PreloadRateAsync(int productId, DateTime date, int accountId, int costCenterId, int priceBookId, string value, int rateKind, CancellationToken ct = default);

    Task<StoredVoucherInput?> LoadAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>Bills of a party with a balance (all rows of a bill: its new reference + adjustments), excluding one voucher's rows.</summary>
    Task<IReadOnlyList<OpenBill>> OpenBillsAsync(int partyId, int excludeHid, CancellationToken ct = default);

    /// <summary>
    /// Other documents linked to this voucher through the link columns given (CheckDocumentLinkEdit: a link id of its rows in
    /// another voucher type's rows), or whose bill other vouchers adjusted (BillWiseValidation).
    /// </summary>
    Task<(bool Linked, string? AdjustedBy)> GuardsAsync(VoucherDefinition type, int id, IReadOnlyCollection<int> lockedColumns, CancellationToken ct = default);

    // ---- supply chain links (frm_pending, Isearchorder)

    /// <summary>
    /// The flow's source lines with quantity still open - the source quantity less the quantities of the target voucher
    /// type's lines holding the link - leaving out the rows of voucher <paramref name="excludeHid"/> (the one being edited).
    /// Every product line of the source type is listed, whether or not it has a link id yet: one without (saved before the
    /// flow was enabled) is keyed by its fbid negated, and gets its link id when a target voucher linked to it is saved.
    /// <paramref name="links"/>: only these keys (null = all).
    /// </summary>
    Task<IReadOnlyList<PendingLink>> PendingLinksAsync(VoucherLinkFlow flow, int excludeHid, IReadOnlyCollection<int>? links, CancellationToken ct = default);

    /// <summary>Of these link keys (link ids, or fbids negated), those a line of the flow's source voucher type holds.</summary>
    Task<IReadOnlyCollection<int>> SourceLinksAsync(VoucherLinkFlow flow, IReadOnlyCollection<int> links, CancellationToken ct = default);

    /// <summary>The link id the source lines with these fbids now hold in the flow's column (0 = none yet), by fbid.</summary>
    Task<IReadOnlyDictionary<int, int>> SourceLinkIdsAsync(VoucherLinkFlow flow, IReadOnlyCollection<int> bids, CancellationToken ct = default);

    /// <summary>
    /// BillWiseValidation's fAmount: what other vouchers have adjusted against this voucher's bill (frm_salinv on save: "This
    /// Bill Amount Is Adjusted, Not Less than"). 0 when nothing is.
    /// </summary>
    Task<double> AdjustedAmountAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    Task<string?> NextNumberAsync(VoucherDefinition type, int financialYearId, CancellationToken ct = default);
    Task<VoucherSaveResult> SaveAsync(VoucherWrite write, CancellationToken ct = default);
    Task<bool> DeleteAsync(VoucherDefinition type, int id, int userId, int roleId, DateTime now, CancellationToken ct = default);

    // ---- serial number tracking (fl_snotracking; Iserialnotrack)

    /// <summary>
    /// loadatagridview / purchasing: the serials of a product on a warehouse that are in stock (stock-in rows, fstype 0, not
    /// issued by a fstype 1 row) - the issues of voucher <paramref name="voucherId"/> (the one being edited) not counted.
    /// </summary>
    Task<IReadOnlyList<SerialInStock>> SerialsInStockAsync(int productId, int warehouseId, int voucherId, CancellationToken ct = default);

    /// <summary>CheckDuplicateSNOTrack(fstype 0): of these serials, those another voucher has already stocked in.</summary>
    Task<IReadOnlyList<string>> SerialsStockedAsync(IReadOnlyCollection<string> serials, int voucherId, CancellationToken ct = default);

    /// <summary>GetCheck / SNOTrackingFind: the serials voucher <paramref name="voucherId"/> stocked in that are issued.</summary>
    Task<IReadOnlyList<IssuedSerial>> IssuedSerialsAsync(int voucherId, CancellationToken ct = default);
}

public sealed class VoucherWriteRepository(ICompanyConnectionFactory connections) : IVoucherWriteRepository
{
    public static readonly byte[] DesktopPlaceholderImage = LoadPlaceholder();

    /// <summary>SHA-256 of the older 1425-byte placeholder (rewritten as the current one when the desktop edits a voucher).</summary>
    private static readonly byte[] OldPlaceholderHash = Convert.FromHexString("4D3BCA384AC6AF446FA6A0CD920F6DA7E380ABB7B01B96AC47A6EE8F35F6D14E");

    private static readonly string AverageCostSql = LoadText("Manishee.Data.Vouchers.average-cost.sql");

    private static string LoadText(string name)
    {
        using var stream = typeof(VoucherWriteRepository).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException($"Embedded {name} missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static byte[] LoadPlaceholder()
    {
        using var stream = typeof(VoucherWriteRepository).Assembly.GetManifestResourceStream("Manishee.Data.Vouchers.desktop-placeholder-image.bin")
            ?? throw new InvalidOperationException("Embedded voucher placeholder image missing.");
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }

    // ---------------------------------------------------------------- lookups

    public async Task<VoucherFormData> FormDataAsync(VoucherSettings settings, CancellationToken ct = default, bool cashBankParties = false, bool cashBankAccounts = false)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        async Task<IReadOnlyList<LookupItem>> Items(string sql, object? args = null) =>
            (await conn.QueryAsync<LookupItem>(new CommandDefinition(sql, args, cancellationToken: ct))).AsList();

        int Setting(string key) => int.TryParse(settings.Value(key), out var g) ? g : 0;
        // Master Settings › Search by Name / Code: each master's entries are listed (and shown) by name or by code.
        var modes = await Common.MasterSearchSql.ModesAsync(conn, ct);
        string Text(bool byCode) => Common.MasterSearchSql.TextSql(byCode, "Name", "Code");
        string Order(bool byCode) => Common.MasterSearchSql.OrderSql(byCode, "Name", "Code");
        // Each setting is a group or a child of its master (LoadChainGroupCount: GrpChk of the record chosen).
        var party = await ChainAsync(conn, "flview_accountmaster", Setting("fdebitAccdef"), ct);
        var account = await ChainAsync(conn, "flview_accountmaster", Setting("fcreditAccdef"), ct);
        var costCenter = await ChainAsync(conn, "flview_costcentermaster", Setting("fcostcenterdef"), ct);
        var warehouse = await ChainAsync(conn, "flview_warehousemaster", Setting("fwarehousedef"), ct);
        // No setting at all (not a child of the top level) on Contra's party / the cash vouchers' account: cash and bank.
        return new VoucherFormData
        {
            Party = party, Account = account, CostCenter = costCenter, Warehouse = warehouse,
            Parties = (await conn.QueryAsync<MasterOption>(new CommandDefinition(
                    cashBankParties && Setting("fdebitAccdef") == 0 ? CashBankAccountsSql(modes.Account) : AccountsSql(party.Group, modes.Account),
                    new { G = party.Group }, cancellationToken: ct)))
                .Select(p => p with { CodeFirst = modes.Account }).ToList(),
            Accounts = (await conn.QueryAsync<MasterOption>(new CommandDefinition(
                    cashBankAccounts && Setting("fcreditAccdef") == 0 ? CashBankAccountsSql(modes.Account) : AccountsSql(account.Group, modes.Account),
                    new { G = account.Group }, cancellationToken: ct)))
                .Select(a => new LookupItem(a.Id, MasterText.Of(a.Name, modes.Account ? a.Code : "", modes.Account))).ToList(),
            States = await Items("SELECT Id, Name FROM flview_statemastersearch WHERE Id <> 0 ORDER BY Name"),
            PaymentTerms = (await conn.QueryAsync<PaymentTermOption>(new CommandDefinition(
                "SELECT fmasterid AS Id, fname AS Name, CAST(ISNULL(fcreditdays, 0) AS float) AS CreditDays FROM fl_paymentterms WHERE fmasterid <> 0 ORDER BY fname", cancellationToken: ct))).AsList(),
            PriceBooks = await Items("SELECT Id, Name FROM flview_productpricebook WHERE Id <> 0 ORDER BY Name"),
            Currencies = await Items("SELECT currid AS Id, currName AS Name FROM fl_currency WHERE currid <> 0 ORDER BY currName"),
            CurrencyRates = (await conn.QueryAsync<(int Id, double Rate)>(new CommandDefinition(
                "SELECT currid, CAST(ISNULL(fconvrate, 0) AS float) FROM fl_currency WHERE currid <> 0", cancellationToken: ct))).ToDictionary(x => x.Id, x => x.Rate),
            CurrencySymbols = (await conn.QueryAsync<(int Id, string Symbol, string Name)>(new CommandDefinition(
                "SELECT currid, LTRIM(RTRIM(ISNULL(currSymbol, ''))), LTRIM(RTRIM(ISNULL(currName, ''))) FROM fl_currency WHERE currid <> 0", cancellationToken: ct)))
                .ToDictionary(x => x.Id, x => CurrencyLabels.For(x.Symbol, x.Name)),
            // LoadCostCenterMaster / LoadWareHouseMaster: every one, or those under the settings' group (LoadChainGroup).
            CostCenters = await Items(ChainSql("flview_costcentermaster", "fl_costcentermaster", costCenter.Group, modes.CostCenter), new { G = costCenter.Group }),
            Warehouses = await Items(ChainSql("flview_warehousemaster", "fl_warehouse", warehouse.Group, modes.Warehouse), new { G = warehouse.Group }),
            Products = (await conn.QueryAsync<ProductOption>(new CommandDefinition($"""
                SELECT v.mid AS Id, v.Name, ISNULL(p.fprintname, '') AS PrintName, ISNULL(p.ftax, 0) AS TaxId, ISNULL(v.Code, '') AS Code
                FROM flview_productmaster v JOIN fl_productmaster p ON p.fmasterid = v.mid
                WHERE v.GrpChk = 0 AND v.mid <> 0 ORDER BY {Common.MasterSearchSql.OrderSql(modes.Product, "v.Name", "v.Code")}
                """, cancellationToken: ct))).Select(p => p with { CodeFirst = modes.Product }).ToList(),
            Taxes = (await conn.QueryAsync<TaxRow>(new CommandDefinition(
                "SELECT Id, Name, CGST, SGST, IGST, CESS FROM flview_taxmaster WHERE Id <> 0 ORDER BY Name", cancellationToken: ct)))
                .Select(t => t.ToRates()).ToList(),
            CompanyState = await conn.ExecuteScalarAsync<int?>(new CommandDefinition("SELECT fstate FROM fl_companydetails WHERE fmasterid = 1", cancellationToken: ct)) ?? 0
        };
    }

    /// <summary>
    /// ICommonFunctions.LoadChainGroup: the accounts under a group (any depth); all accounts when the group is 0. In
    /// name order, or code order when Account Master searches by code.
    /// </summary>
    private static string AccountsSql(int group, bool byCode = false) => group == 0
        ? $"SELECT mid AS Id, Name, ISNULL(Code, '') AS Code FROM flview_accountmaster WHERE GrpChk = 0 AND mid <> 0 ORDER BY {Common.MasterSearchSql.OrderSql(byCode, "Name", "Code")}"
        : $"""
          WITH t AS (
              SELECT fmasterid FROM fl_customermaster WHERE fmasterid = @G
              UNION ALL
              SELECT c.fmasterid FROM fl_customermaster c JOIN t ON c.fgrpid = t.fmasterid WHERE c.fmasterid <> c.fgrpid AND c.fmasterid <> 0)
          SELECT v.mid AS Id, v.Name, ISNULL(v.Code, '') AS Code FROM flview_accountmaster v JOIN t ON t.fmasterid = v.mid
          WHERE v.GrpChk = 0 AND v.mid <> 0 ORDER BY {Common.MasterSearchSql.OrderSql(byCode, "v.Name", "v.Code")}
          OPTION (MAXRECURSION 200)
          """;

    /// <summary>
    /// ICommonFunctions.TransactionLoadChainGroupPRPC (Contra's accounts): the bank (type 4) and cash (type 5) accounts and
    /// groups, and every account under them at any depth.
    /// </summary>
    private static string CashBankAccountsSql(bool byCode) => $"""
        WITH t AS (
            SELECT fmasterid FROM fl_customermaster WHERE fmasterid IN (SELECT mid FROM flview_accountmaster WHERE AccType IN (4, 5))
            UNION ALL
            SELECT c.fmasterid FROM fl_customermaster c JOIN t ON c.fgrpid = t.fmasterid WHERE c.fmasterid <> c.fgrpid AND c.fmasterid <> 0)
        SELECT v.mid AS Id, v.Name, ISNULL(v.Code, '') AS Code FROM flview_accountmaster v
        WHERE v.GrpChk = 0 AND v.mid <> 0 AND v.mid IN (SELECT fmasterid FROM t)
        ORDER BY {Common.MasterSearchSql.OrderSql(byCode, "v.Name", "v.Code")}
        OPTION (MAXRECURSION 200)
        """;

    /// <summary>
    /// ICommonFunctions.LoadChainGroup for a tree master (cost center, warehouse): its records under a group at any depth,
    /// or every record when the group is 0; shown and ordered by name or code as the master searches.
    /// </summary>
    private static string ChainSql(string view, string table, int group, bool byCode)
    {
        var text = Common.MasterSearchSql.TextSql(byCode, "v.Name", "v.Code");
        var order = Common.MasterSearchSql.OrderSql(byCode, "v.Name", "v.Code");
        return group == 0
            ? $"SELECT v.mid AS Id, {text} AS Name FROM {view} v WHERE v.GrpChk = 0 AND v.mid <> 0 ORDER BY {order}"
            : $"""
              WITH t AS (
                  SELECT fmasterid FROM {table} WHERE fmasterid = @G
                  UNION ALL
                  SELECT c.fmasterid FROM {table} c JOIN t ON c.fgrpid = t.fmasterid WHERE c.fmasterid <> c.fgrpid AND c.fmasterid <> 0)
              SELECT v.mid AS Id, {text} AS Name FROM {view} v JOIN t ON t.fmasterid = v.mid
              WHERE v.GrpChk = 0 AND v.mid <> 0 ORDER BY {order}
              OPTION (MAXRECURSION 200)
              """;
    }

    /// <summary>
    /// LoadChainGroup's choice for a Transaction Settings value: 0 = every record; a group (GrpChk 1) = its records with none
    /// selected; a child (GrpChk 0) = the records of its parent group (LoadChainGroupGrpid) with the child selected. A
    /// record no longer in the master is read as a group, so the list holds nothing it should not.
    /// </summary>
    private static async Task<ChainSetting> ChainAsync(System.Data.Common.DbConnection conn, string view, int id, CancellationToken ct)
    {
        if (id <= 0)
            return ChainSetting.All;
        var row = await conn.QueryFirstOrDefaultAsync<ChainRow>(new CommandDefinition(
            $"SELECT CAST(ISNULL(GrpChk, 0) AS int) AS GrpChk, CAST(ISNULL(Grpid, 0) AS int) AS Grpid FROM {view} WHERE mid = @Id", new { Id = id }, cancellationToken: ct));
        // (A child at the top level, Grpid -1: the whole tree is under its "group", as the desktop's CTE from Grpid = -1 reads.)
        return row is { GrpChk: 0 } ? new ChainSetting(Math.Max(row.Grpid, 0), id) : new ChainSetting(id, 0);
    }

    private sealed record ChainRow(int GrpChk, int Grpid);

    public async Task<VoucherPartyInfo?> PartyAsync(int id, CancellationToken ct = default)
    {
        // GetCustomerMasterinformation
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<VoucherPartyInfo>(new CommandDefinition("""
            SELECT fmasterid AS Id, fname AS Name, ISNULL(fAccounType, 0) AS AccountType, ISNULL(ftypeoftexpayer, 0) AS TaxPayer,
                   ISNULL(fbusinesstype, 0) AS BusinessType, ISNULL(fstate, 0) AS State,
                   CAST(ISNULL(fcreditlimit, 0) AS float) AS CreditLimit, CAST(ISNULL(fcreditdays, 0) AS float) AS CreditDays, ISNULL(fPayTerms, 0) AS PaymentTerms
            FROM fl_customermaster WHERE fmasterid = @Id AND fmasterid <> 0
            """, new { Id = id }, cancellationToken: ct));
    }

    /// <summary>The desktop's "no picture" image (current or older encoding), or nothing at all.</summary>
    public static bool IsPlaceholder(byte[]? image) =>
        image is null || image.Length == 0 || image.AsSpan().SequenceEqual(DesktopPlaceholderImage)
        || System.Security.Cryptography.SHA256.HashData(image).AsSpan().SequenceEqual(OldPlaceholderHash);

    public async Task<IReadOnlyList<int>> AttachmentSlotsAsync(int voucherId, CancellationToken ct = default)
    {
        var slots = new List<int>();
        for (var slot = 1; slot <= 5; slot++)
            if (await AttachmentAsync(voucherId, slot, ct) is not null)
                slots.Add(slot);
        return slots;
    }

    public async Task<byte[]?> AttachmentAsync(int voucherId, int slot, CancellationToken ct = default)
    {
        if (slot is < 1 or > 5 || voucherId <= 0)
            return null;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var image = await conn.ExecuteScalarAsync<byte[]?>(new CommandDefinition(
            $"SELECT CAST(fimage{slot} AS varbinary(max)) FROM fl_attachheader WHERE fattid = @Id", new { Id = voucherId }, cancellationToken: ct));
        return IsPlaceholder(image) ? null : image;
    }

    public async Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> CustomOptionsAsync(int voucherIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int Slot, int Id, string Name)>(new CommandDefinition("""
            SELECT TRY_CAST(fcolumnindex AS int), fmasterid, ISNULL(fname, '') FROM fl_customcomboboxvoucher
            WHERE TRY_CAST(fvoucherindex AS int) = @V AND ISNULL(fview, '') <> 'Hidden' AND fmasterid <> 0
            ORDER BY fmasterid
            """, new { V = voucherIndex }, cancellationToken: ct));
        return rows.GroupBy(r => r.Slot).ToDictionary(g => g.Key, g => (IReadOnlyList<LookupItem>)g.Select(r => new LookupItem(r.Id, r.Name)).ToList());
    }

    public async Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> GridOptionsAsync(int voucherIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int Column, int Id, string Name)>(new CommandDefinition("""
            SELECT TRY_CAST(fcolumnindex AS int), fmasterid, ISNULL(fname, '') FROM fl_customdgvcomboboxvoucher
            WHERE TRY_CAST(fvoucherindex AS int) = @V AND ISNULL(fview, '') <> 'Hidden' AND fmasterid <> 0
            ORDER BY fmasterid
            """, new { V = voucherIndex }, cancellationToken: ct));
        return rows.GroupBy(r => r.Column).ToDictionary(g => g.Key, g => (IReadOnlyList<LookupItem>)g.Select(r => new LookupItem(r.Id, r.Name)).ToList());
    }

    public async Task<IReadOnlyList<LookupItem>> ShipTosAsync(int customerId, CancellationToken ct = default)
    {
        if (customerId <= 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // ShiptoSearch (Ship To Master settings): by name, or by code ("Code (Name)").
        var byCode = (await Common.MasterSearchSql.ModesAsync(conn, ct)).ShipTo;
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition($"""
            SELECT fmasterid AS Id, {Common.MasterSearchSql.TextSql(byCode, "fname", "fcode")} AS Name FROM fl_shiptomaster
            WHERE fcustid = @C AND fIsGrp = 0 AND fmasterid <> 0 ORDER BY {Common.MasterSearchSql.OrderSql(byCode, "fname", "fcode")}
            """, new { C = customerId }, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyDictionary<int, VoucherProductInfo>> ProductsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var list = ids.Where(i => i > 0).Distinct().ToArray();
        if (list.Length == 0)
            return new Dictionary<int, VoucherProductInfo>();
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // GetProduct + flview_unitlist: funit1 (base) - funit3 have no rate (conversion 1); funit4-6 carry their rate.
        var rows = (await conn.QueryAsync<ProductRow>(new CommandDefinition("""
            SELECT p.fmasterid AS Id, p.fname AS Name, ISNULL(p.fprintname, '') AS PrintName, ISNULL(p.ftax, 0) AS TaxId,
                   ISNULL(p.fAccounType, 0) AS ProductType, ISNULL(p.fproductcategory, 0) AS Category, ISNULL(p.fValuationMethod, 0) AS ValuationMethod,
                   ISNULL(p.fcounter, 0) AS Counter, ISNULL(p.fbrand, 0) AS Brand, ISNULL(p.fproductloc, 0) AS Location,
                   ISNULL(p.fmedicalorrestcategory, 0) AS MedicalCategory, ISNULL(p.fSchedule, 0) AS Schedule, ISNULL(p.fpharmcology, 0) AS Pharmacology,
                   ISNULL(p.fformulation, 0) AS Formulation, ISNULL(p.fmanufacturer, 0) AS Manufacturer,
                   ISNULL(u.funit1, 0) AS U1, CAST(0 AS float) AS R1, ISNULL(u.funit2, 0) AS U2, CAST(0 AS float) AS R2,
                   ISNULL(u.funit3, 0) AS U3, CAST(0 AS float) AS R3, ISNULL(u.funit4, 0) AS U4, CAST(ISNULL(u.funit4rate, 0) AS float) AS R4,
                   ISNULL(u.funit5, 0) AS U5, CAST(ISNULL(u.funit5rate, 0) AS float) AS R5, ISNULL(u.funit6, 0) AS U6, CAST(ISNULL(u.funit6rate, 0) AS float) AS R6
            FROM fl_productmaster p
            LEFT JOIN fl_unitconversion u ON u.fproductid = p.fmasterid
            WHERE p.fmasterid IN @Ids AND p.fmasterid <> 0
            """, new { Ids = list }, cancellationToken: ct))).ToList();
        var unitNames = (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT fmasterid AS Id, fname AS Name FROM fl_unitsmaster", cancellationToken: ct))).ToDictionary(u => u.Id, u => u.Name);

        return rows.ToDictionary(r => r.Id, r =>
        {
            var units = new List<VoucherUnitOption>();
            foreach (var (unit, rate) in new[] { (r.U1, r.R1), (r.U2, r.R2), (r.U3, r.R3), (r.U4, r.R4), (r.U5, r.R5), (r.U6, r.R6) })
                if (unit != 0 && units.All(u => u.UnitId != unit) && unitNames.TryGetValue(unit, out var name))
                    units.Add(new VoucherUnitOption(unit, name.Trim(), rate == 0 ? 1 : rate));
            return new VoucherProductInfo
            {
                Id = r.Id, Name = r.Name.Trim(), PrintName = r.PrintName.Trim(), TaxId = r.TaxId, ProductType = r.ProductType, Category = r.Category,
                ValuationMethod = r.ValuationMethod, Counter = r.Counter, Brand = r.Brand, Location = r.Location, MedicalCategory = r.MedicalCategory,
                Schedule = r.Schedule, Pharmacology = r.Pharmacology, Formulation = r.Formulation, Manufacturer = r.Manufacturer,
                BaseUnitId = r.U1, Units = units
            };
        });
    }

    public async Task<FinancialYear?> FinancialYearAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<FinancialYear>(new CommandDefinition(
            "SELECT fmasterid AS Id, fname AS Name, fstdate AS Start, fenddt AS [End] FROM fl_finacialyear WHERE fmasterid = @Id AND fmasterid <> 0",
            new { Id = id }, cancellationToken: ct));
    }

    private static readonly HashSet<string> InventoryColumns = new(StringComparer.OrdinalIgnoreCase)
        { "fdisablestockcheck", "fenablewarehousestock", "fenableserialno", "fenablebatch", "fdisablexpirydate", "fshowalterunit" };

    public async Task<int> InventorySettingAsync(string column, CancellationToken ct = default)
    {
        if (!InventoryColumns.Contains(column))
            throw new ArgumentOutOfRangeException(nameof(column));
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition($"SELECT TOP 1 [{column}] FROM fl_inventorysettings", cancellationToken: ct)) ?? 0;
    }

    public async Task<double?> PreloadRateAsync(int productId, DateTime date, int accountId, int costCenterId, int priceBookId, string value, int rateKind, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fproductid", productId);
        p.Add("@fdate", date.Date, DbType.Date);
        p.Add("@faccountid", accountId);
        p.Add("@fcostcenterid", costCenterId);
        p.Add("@fpricebookid", priceBookId);
        p.Add("@fvalue", value, DbType.AnsiString, size: 20);
        p.Add("@facctype", rateKind);
        p.Add("@frates", dbType: DbType.Double, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.overallRate", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<double?>("@frates");
    }

    public async Task<bool> PartyBillNoUsedAsync(VoucherDefinition type, int financialYearId, string? number, int partyId, string billNo, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            SELECT COUNT(h.fcustomerorderno) FROM fl_header h JOIN fl_data d ON d.fhid = h.hid
            WHERE h.fcustomerorderno = @Bill AND d.fdebitacc = @Party AND d.fvoucherno <> @No AND d.ffinid = @Year AND d.fvchindex = @Type
              AND d.fsuspendflg <> 2
            """, new { Bill = billNo, Party = partyId, No = number ?? "", Year = financialYearId, Type = type.Index }, cancellationToken: ct)) > 0;
    }

    public async Task<double> AvailableStockAsync(VoucherDefinition type, int financialYearId, string? number, int productId, DateTime date, int warehouseId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<double>(new CommandDefinition("""
            SELECT ISNULL(SUM(PostQty), 0) FROM flview_StockValue
            WHERE (fvoucherno <> @No OR ffinid <> @Year OR fvchindex <> @Type)
              AND product = @Product AND Date <= @Date AND fwarehouse = @Warehouse AND finvupdate = 1 AND fsuspendflg = 0
            """, new { No = number ?? "", Year = financialYearId, Type = type.Index, Product = productId, Date = date.Date, Warehouse = warehouseId }, cancellationToken: ct));
    }

    // ---------------------------------------------------------------- load for edit

    public async Task<StoredVoucherInput?> LoadAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = (await conn.QueryAsync(new CommandDefinition($"""
            SELECT d.*, s.*, CAST(e.fextra1 AS nvarchar(max)) AS _description, h.fcurrency AS _currency, h.fcustomerorderno AS _orderno, h.fcustomerorderdate AS _orderdate, (SELECT f.fscreenvalue15 FROM fl_screenfooter f WHERE f.fscreenid = h.hid) AS _roundoff
            FROM fl_header h
            JOIN fl_data d ON d.fhid = h.hid AND d.ffirstrowflag <> 2 AND d.fsuspendflg <> 2
            LEFT JOIN fl_screendata s ON s.fscreenid = d.fbid
            LEFT JOIN {type.ExtraBodyTable} e ON e.feid = d.fbid
            WHERE h.hid = @Id AND h.vind = @Type
            ORDER BY d.fseqid
            """, new { Id = id, Type = type.Index }, cancellationToken: ct)))
            .Select(r => (IDictionary<string, object?>)r).ToList();
        if (rows.Count == 0)
            return null;

        static int I(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToInt32(v, CultureInfo.InvariantCulture) : 0;
        static double F(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;
        static DateTime T(IDictionary<string, object?> r, string k) => r.TryGetValue(k, out var v) && v is DateTime d ? d : DateTime.Today;

        var first = rows[0];
        var custom = new Dictionary<int, string?>();
        var customRow = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT * FROM {type.CustomHeaderTable} WHERE fcustomid = @Id", new { Id = id }, cancellationToken: ct));
        // Typed columns come back as text for the form: dates as yyyy-MM-dd (the 1950 / 1900 "empty" markers dropped),
        // numbers in invariant culture (0 = empty, as the desktop stores an empty number or combobox).
        for (var i = 1; i <= 30; i++)
        {
            if (customRow is null || !customRow.TryGetValue($"fcustom{i}", out var v) || v is null or DBNull)
                continue;
            var text = v switch
            {
                DateTime d => d.Year <= 1950 ? "" : d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                string s => s.StartsWith("1950-01-01", StringComparison.Ordinal) ? "" : s,
                IConvertible n => Convert.ToDouble(n, CultureInfo.InvariantCulture) == 0 ? "" : Convert.ToString(n, CultureInfo.InvariantCulture) ?? "",
                _ => ""
            };
            if (text.Length > 0)
                custom[i] = text;
        }

        var entryColumns = VoucherCalculator.Pairs.Select(p => p.Entry).Where(c => c != "ftaxableper" && c is not ("fcgstper" or "fsgstper" or "figstper" or "fcessper")).ToList();
        var input = new VoucherInput
        {
            Id = id,
            Number = Convert.ToString(first["fvoucherno"], CultureInfo.InvariantCulture),
            Date = T(first, "fdate"), DueDate = T(first, "fduedate"),
            PartyId = type.PartyIsDebit ? I(first, "fdebitacc") : I(first, "fcreditacc"),
            AccountId = type.PartyIsDebit ? I(first, "fcreditacc") : I(first, "fdebitacc"),
            PlaceOfSupplyId = I(first, "fstate"), ShipToId = I(first, "fshipto"), AddShipping = I(first, "fshipto") > 0, PaymentTermsId = I(first, "fpaymentterms"),
            PriceBookId = I(first, "fpricebookid"), CostCenterId = I(first, "fcostcenter"), WarehouseId = I(first, "fwarehouse"),
            CurrencyId = I(first, "_currency"), UpdateStock = I(first, "finvupdate") == 1, RoundOff = F(first, "_roundoff"),
            CustomerOrderNo = Convert.ToString(first["_orderno"], CultureInfo.InvariantCulture) ?? "",
            CustomerOrderDate = first["_orderdate"] as DateTime?,
            Custom = custom,
            Lines = rows.Select(r => new VoucherLineInput
            {
                ProductId = I(r, "fprodid"), Description = Convert.ToString(r["_description"], CultureInfo.InvariantCulture) ?? "",
                UnitId = I(r, "funit"), Quantity = F(r, "fqty"), Rate = F(r, "frate"), TaxId = I(r, "ftax"),
                Entries = entryColumns.Where(c => F(r, c) != 0).ToDictionary(c => c, c => F(r, c)),
                // Each row's own accounts (used when the settings put them in the body).
                PartyId = type.PartyIsDebit ? I(r, "fdebitacc") : I(r, "fcreditacc"), AccountId = type.PartyIsDebit ? I(r, "fcreditacc") : I(r, "fdebitacc"),
                CostCenterId = I(r, "fcostcenter"), WarehouseId = I(r, "fwarehouse"),
                Links = VoucherLinkFlows.Columns(type).Where(c => I(r, VoucherLinkFlows.ColumnName(c)) != 0)
                    .ToDictionary(c => c, c => I(r, VoucherLinkFlows.ColumnName(c)))
            }).ToList()
        };
        // frm_salinv load (flinkstatus0 = LinkName): each linked line shows the voucher it was linked to, "abbr-number".
        foreach (var flow in VoucherLinkFlows.Into(type))
        {
            var ids = input.Lines.Select(l => l.Links.GetValueOrDefault(flow.Column)).Where(v => v != 0).Distinct().ToArray();
            if (ids.Length == 0)
                continue;
            var names = (await conn.QueryAsync<(int Link, string Name)>(new CommandDefinition($"""
                    SELECT d.{flow.LinkColumn}, MAX(ISNULL(vt.fvoucherabr, '') + '-' + d.fvoucherno)
                    FROM fl_data d LEFT JOIN fl_vouchertypes vt ON vt.fvouchertype = d.fvchindex
                    WHERE d.fvchindex = @Source AND d.fsuspendflg <> 2 AND d.{flow.LinkColumn} IN @Ids
                    GROUP BY d.{flow.LinkColumn}
                    """, new { Source = flow.Source.Index, Ids = ids }, cancellationToken: ct)))
                .ToDictionary(n => n.Link, n => n.Name.Trim());
            foreach (var l in input.Lines)
                if (names.TryGetValue(l.Links.GetValueOrDefault(flow.Column), out var name))
                    l.LinkStatus = name;
        }
        // Footer inputs (Getscreenfooter "inputN=" = fscreenperN), reloaded into their boxes as the desktop does.
        var footerRow = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            "SELECT * FROM fl_screenfooter WHERE fscreenid = @Id", new { Id = id }, cancellationToken: ct));
        if (footerRow is not null)
            for (var slot = 0; slot < 15; slot++)
                if (F(footerRow, $"fscreenper{slot}") is var per && per != 0)
                    input.Footer[slot] = per.ToString(CultureInfo.InvariantCulture);
        input.Adjustments = (await conn.QueryAsync<BillAdjustmentInput>(new CommandDefinition("""
            SELECT b.fRef AS BillNo, ABS(b.fAmount) AS Amount FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId
            WHERE d.fhid = @Id AND d.fvchindex = @Type AND b.freftype = 3 ORDER BY b.fRef
            """, new { Id = id, Type = type.Index }, cancellationToken: ct))).AsList();
        // A row's extra fields as the form shows them (dates yyyy-MM-dd, the 1950 empty marker dropped), non-empty only.
        static Dictionary<string, string?> ExtraTexts(IDictionary<string, object?>? extra)
        {
            var texts = new Dictionary<string, string?>();
            for (var i = 1; extra is not null && i <= 15; i++)
            {
                var v = extra.TryGetValue($"fextra{i}", out var x) ? x : null;
                var text = v switch
                {
                    DateTime d when d.Year > 1950 => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DateTime => "",
                    null or DBNull => "",
                    _ => Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? ""
                };
                if (text.Length > 0)
                    texts[$"fextra{i}"] = text;
            }
            return texts;
        }
        // Each row's extra fields (fl_extrabodyN), for the grid's extra columns; fextra1 is the description where it holds it.
        var extras = type.Kind == VoucherKind.CashBank ? new Dictionary<int, IDictionary<string, object?>>()
            : (await conn.QueryAsync(new CommandDefinition(
                    $"SELECT * FROM {type.ExtraBodyTable} WHERE feid IN @Bids", new { Bids = rows.Select(r => I(r, "fbid")).ToArray() }, cancellationToken: ct)))
                .Select(e => (IDictionary<string, object?>)e).ToDictionary(e => I(e, "feid"));
        if (type.Kind == VoucherKind.Inventory)
            for (var i = 0; i < rows.Count; i++)
            {
                var texts = ExtraTexts(extras.GetValueOrDefault(I(rows[i], "fbid")));
                texts.Remove("fextra1");
                input.Lines[i].Extras = texts;
            }
        if (type.Kind == VoucherKind.Inventory)
        {
            // Each row's serial numbers (GetSNOTValue by fl_data.fserialnoid), back into the line as the window fills it.
            var serials = (await conn.QueryAsync<(int Id, string No, string Alias)>(new CommandDefinition(
                    $"SELECT fserialid, LTRIM(RTRIM(fserialno)), LTRIM(RTRIM(ISNULL(faliasno, ''))) FROM fl_snotracking WHERE fserialid IN ({OwnSerialIds})",
                    new { Id = id }, cancellationToken: ct)))
                .GroupBy(s => s.Id).ToDictionary(g => g.Key, g => g.Select(s => new VoucherSerial(s.No, s.Alias == "''" ? "" : s.Alias)).ToList());
            for (var i = 0; i < rows.Count; i++)
                if (serials.TryGetValue(I(rows[i], "fserialnoid"), out var list))
                    input.Lines[i].SerialText = VoucherSerials.Format(list);
        }
        if (type.Kind == VoucherKind.Journal)
        {
            // Each row: its account (fdebitacc), credit − debit in fdebitamount (a debit stored negated), its extra fields.
            input.Lines = rows.Select(r =>
            {
                var amount = F(r, "fdebitamount");
                return new VoucherLineInput
                {
                    PartyId = I(r, "fdebitacc"), Debit = amount < 0 ? -amount : 0, Credit = amount > 0 ? amount : 0,
                    Extras = ExtraTexts(extras.GetValueOrDefault(I(r, "fbid")))
                };
            }).ToList();
            // The first line's bill: the part not adjusted was put on account (no new reference row besides one).
            input.RemainderOnAccount = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
                SELECT CASE WHEN EXISTS (SELECT 1 FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId WHERE d.fhid = @Id AND d.fvchindex = @Type AND b.freftype = 2)
                             AND NOT EXISTS (SELECT 1 FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId WHERE d.fhid = @Id AND d.fvchindex = @Type AND b.freftype = 1)
                       THEN 1 ELSE 0 END
                """, new { Id = id, Type = type.Index }, cancellationToken: ct)) == 1;
        }
        if (type.Kind == VoucherKind.CashBank)
        {
            input.Amount = F(first, "fgross");
            input.Lines = [];
            var extra = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
                $"SELECT * FROM {type.ExtraBodyTable} WHERE feid = @Bid", new { Bid = I(first, "fbid") }, cancellationToken: ct));
            input.Extras = ExtraTexts(extra);
            input.RemainderOnAccount = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId WHERE d.fhid = @Id AND d.fvchindex = @Type AND b.freftype = 1",
                new { Id = id, Type = type.Index }, cancellationToken: ct)) == 0;
        }
        return new StoredVoucherInput { Input = input, Status = (VoucherStatus)I(first, "fsuspendflg"), FinancialYearId = I(first, "ffinid") };
    }

    public async Task<(bool Linked, string? AdjustedBy)> GuardsAsync(VoucherDefinition type, int id, IReadOnlyCollection<int> lockedColumns, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var linked = false;
        foreach (var column in lockedColumns.Select(VoucherLinkFlows.ColumnName))
            linked = linked || await conn.ExecuteScalarAsync<int>(new CommandDefinition($"""
                SELECT COUNT(*) FROM fl_data d JOIN fl_data o ON o.{column} = d.{column} AND o.fvchindex <> d.fvchindex AND o.fsuspendflg <> 2
                WHERE d.fhid = @Id AND d.fvchindex = @Type AND d.{column} <> 0
                """, new { Id = id, Type = type.Index }, cancellationToken: ct)) > 0;
        // BillWiseValidation: rows of other vouchers adjusting this voucher's bill (fRef + 432147483648 = the bill number).
        var adjustedBy = await conn.ExecuteScalarAsync<string?>(new CommandDefinition("""
            SELECT TOP 1 vt.fvoucherabr + ' No:' + od.fvoucherno
            FROM fl_billadjust b
            JOIN fl_data d ON d.fbid = b.fRefId AND d.fhid = @Id AND d.fvchindex = @Type
            JOIN fl_billadjust o ON o.fRef = b.fRef + 432147483648 AND o.fRefId <> b.fRefId
            JOIN fl_data od ON od.fbid = o.fRefId
            LEFT JOIN fl_vouchertypes vt ON vt.fvouchertype = od.fvchindex
            WHERE b.fRef < 0
            """, new { Id = id, Type = type.Index }, cancellationToken: ct));
        return (linked, adjustedBy);
    }

    public async Task<IReadOnlyList<PendingLink>> PendingLinksAsync(VoucherLinkFlow flow, int excludeHid, IReadOnlyCollection<int>? links, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var c = flow.LinkColumn;
        // Source rows count their quantity, target rows take theirs off; a link is pending while the sum is above 0. A source
        // row's key is its link id, or its fbid negated while it has none (no target row can hold that yet). Deleted rows
        // (fsuspendflg 2) are left out.
        var rows = await conn.QueryAsync<PendingLinkRow>(new CommandDefinition($"""
            WITH rowsd AS (
                SELECT CASE WHEN d.fvchindex = @Source AND d.{c} = 0 THEN -d.fbid ELSE d.{c} END AS Link, CASE WHEN d.fvchindex = @Source THEN 1 ELSE 0 END AS Base,
                       CASE WHEN d.fvchindex = @Source THEN ABS(d.fqty) ELSE -ABS(d.fqty) END AS Qty,
                       d.fvchindex, d.fvoucherno, d.fdate, d.fduedate, d.fprodid, d.frate, d.ftax, d.funit, d.fdebitacc, d.fcostcenter, d.fwarehouse,
                       ISNULL(s.fdisper, 0) AS fdisper, ISNULL(s.fpackingper, 0) AS fpackingper, ISNULL(s.ffreightper, 0) AS ffreightper
                FROM fl_data d LEFT JOIN fl_screendata s ON s.fscreenid = d.fbid
                WHERE d.fprodid <> 0 AND d.fsuspendflg <> 2
                  AND (d.fvchindex = @Source OR (d.fvchindex = @Target AND d.{c} <> 0 AND d.fhid <> @Exclude))),
            cte AS (SELECT * FROM rowsd {(links is null ? "" : "WHERE Link IN @Links")}),
            g AS (
                SELECT Link, SUM(Qty) AS Quantity,
                       MAX(CASE WHEN Base = 1 THEN fvchindex END) AS VoucherIndex, MAX(CASE WHEN Base = 1 THEN fvoucherno END) AS VoucherNo,
                       MAX(CASE WHEN Base = 1 THEN fdate END) AS Date, MAX(CASE WHEN Base = 1 THEN fduedate END) AS DueDate,
                       MAX(CASE WHEN Base = 1 THEN fprodid END) AS ProductId, MAX(CASE WHEN Base = 1 THEN frate END) AS Rate,
                       MAX(CASE WHEN Base = 1 THEN ftax END) AS TaxId, MAX(CASE WHEN Base = 1 THEN funit END) AS UnitId,
                       MAX(CASE WHEN Base = 1 THEN fdebitacc END) AS PartyId, MAX(CASE WHEN Base = 1 THEN fcostcenter END) AS CostCenterId,
                       MAX(CASE WHEN Base = 1 THEN fwarehouse END) AS WarehouseId,
                       MAX(CASE WHEN Base = 1 THEN fdisper END) AS Discount, MAX(CASE WHEN Base = 1 THEN fpackingper END) AS Packing,
                       MAX(CASE WHEN Base = 1 THEN ffreightper END) AS Freight
                FROM cte GROUP BY Link HAVING MAX(Base) = 1 AND SUM(Qty) > 0)
            SELECT g.*, ISNULL(vt.fvoucherabr, '') + '-' + g.VoucherNo AS Status, ISNULL(p.fname, '') AS Product,
                   ISNULL(cu.fname, '') AS Party, ISNULL(cc.fname, '') AS CostCenter, ISNULL(w.fname, '') AS Warehouse
            FROM g
            LEFT JOIN fl_vouchertypes vt ON vt.fvouchertype = g.VoucherIndex
            LEFT JOIN fl_productmaster p ON p.fmasterid = g.ProductId
            LEFT JOIN fl_customermaster cu ON cu.fmasterid = g.PartyId
            LEFT JOIN fl_costcentermaster cc ON cc.fmasterid = g.CostCenterId
            LEFT JOIN fl_warehouse w ON w.fmasterid = g.WarehouseId
            ORDER BY g.Date, g.VoucherNo, g.Link
            """, new { Source = flow.Source.Index, Target = flow.Target.Index, Exclude = excludeHid, Links = links?.ToArray() }, cancellationToken: ct));
        return rows.Select(r => new PendingLink(r.Link, r.Status.Trim(), r.VoucherNo.Trim(), r.Date, r.DueDate, r.ProductId, r.Product.Trim(),
            r.Quantity, r.Rate, r.TaxId, r.UnitId, r.PartyId, r.Party.Trim(), r.CostCenterId, r.CostCenter.Trim(), r.WarehouseId, r.Warehouse.Trim(),
            new Dictionary<string, double> { ["fdisper"] = r.Discount, ["fpackingper"] = r.Packing, ["ffreightper"] = r.Freight })).ToList();
    }

    private sealed class PendingLinkRow
    {
        public int Link { get; init; }
        public double Quantity { get; init; }
        public string VoucherNo { get; init; } = "";
        public DateTime Date { get; init; }
        public DateTime DueDate { get; init; }
        public int ProductId { get; init; }
        public double Rate { get; init; }
        public int TaxId { get; init; }
        public int UnitId { get; init; }
        public int PartyId { get; init; }
        public int CostCenterId { get; init; }
        public int WarehouseId { get; init; }
        public double Discount { get; init; }
        public double Packing { get; init; }
        public double Freight { get; init; }
        public string Status { get; init; } = "";
        public string Product { get; init; } = "";
        public string Party { get; init; } = "";
        public string CostCenter { get; init; } = "";
        public string Warehouse { get; init; } = "";
    }

    public async Task<IReadOnlyCollection<int>> SourceLinksAsync(VoucherLinkFlow flow, IReadOnlyCollection<int> links, CancellationToken ct = default)
    {
        if (links.Count == 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var c = flow.LinkColumn;
        return (await conn.QueryAsync<int>(new CommandDefinition($"""
            SELECT DISTINCT CASE WHEN {c} = 0 THEN -fbid ELSE {c} END FROM fl_data
            WHERE fvchindex = @Source AND fsuspendflg <> 2 AND fprodid <> 0 AND ({c} IN @Links OR ({c} = 0 AND -fbid IN @Links))
            """, new { Source = flow.Source.Index, Links = links.ToArray() }, cancellationToken: ct))).ToHashSet();
    }

    public async Task<IReadOnlyDictionary<int, int>> SourceLinkIdsAsync(VoucherLinkFlow flow, IReadOnlyCollection<int> bids, CancellationToken ct = default)
    {
        if (bids.Count == 0)
            return new Dictionary<int, int>();
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<(int Bid, int Link)>(new CommandDefinition(
            $"SELECT fbid, {flow.LinkColumn} FROM fl_data WHERE fvchindex = @Source AND fsuspendflg <> 2 AND fbid IN @Bids",
            new { Source = flow.Source.Index, Bids = bids.ToArray() }, cancellationToken: ct))).ToDictionary(r => r.Bid, r => r.Link);
    }

    public async Task<double> AdjustedAmountAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<double?>(new CommandDefinition("""
            SELECT SUM(ABS(o.fAmount))
            FROM fl_billadjust b
            JOIN fl_data d ON d.fbid = b.fRefId AND d.fhid = @Id AND d.fvchindex = @Type AND d.fsuspendflg <> 2
            JOIN fl_billadjust o ON o.fRef = b.fRef + 432147483648 AND o.fRefId <> b.fRefId
            JOIN fl_data od ON od.fbid = o.fRefId AND od.fsuspendflg <> 2
            WHERE b.fRef < 0
            """, new { Id = id, Type = type.Index }, cancellationToken: ct)) ?? 0;
    }

    public async Task<IReadOnlyList<OpenBill>> OpenBillsAsync(int partyId, int excludeHid, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<OpenBillRow>(new CommandDefinition("""
            WITH b AS (
                SELECT CASE WHEN b.fRef < 0 THEN b.fRef + 432147483648 ELSE b.fRef END AS BillNo, b.fAmount
                FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId
                WHERE b.faccid = @Party AND d.fhid <> @Exclude AND d.fsuspendflg <> 2),
            pending AS (SELECT BillNo, SUM(fAmount) AS Balance FROM b GROUP BY BillNo HAVING ABS(SUM(fAmount)) >= 0.005)
            SELECT o.BillNo, o.Balance, ISNULL(vt.fvoucherabr + ' No:' + od.fvoucherno, 'Bill ' + CAST(o.BillNo AS varchar(20))) AS Voucher,
                   ISNULL(src.fDate_, '1900-01-01') AS Date, ISNULL(src.fDueDate, '1900-01-01') AS DueDate
            FROM pending o
            OUTER APPLY (SELECT TOP 1 s.fRefId, s.fDate_, s.fDueDate FROM fl_billadjust s
                         WHERE s.fRef = o.BillNo - 432147483648 AND s.faccid = @Party ORDER BY s.fRefId) src
            LEFT JOIN fl_data od ON od.fbid = src.fRefId
            LEFT JOIN fl_vouchertypes vt ON vt.fvouchertype = od.fvchindex
            ORDER BY src.fDate_, o.BillNo
            """, new { Party = partyId, Exclude = excludeHid }, cancellationToken: ct));
        return rows.Select(r => new OpenBill(r.BillNo, r.Voucher.Trim(), r.Date, r.DueDate, r.Balance)).ToList();
    }

    private sealed class OpenBillRow
    {
        public long BillNo { get; init; }
        public double Balance { get; init; }
        public string Voucher { get; init; } = "";
        public DateTime Date { get; init; }
        public DateTime DueDate { get; init; }
    }

    // ---------------------------------------------------------------- numbering

    public async Task<string?> NextNumberAsync(VoucherDefinition type, int financialYearId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var n = await NextNumberAsync(conn, tx, type, financialYearId, ct);
        await tx.CommitAsync(ct);
        return n;
    }

    /// <summary>
    /// ICommonFunctions.NextGetVno(lflag 0), driven by the financial year's FinancialYear Setting row only
    /// (fl_financialyearsetting: fvno = starting number, fprefix = prefix): the highest number of that type and year
    /// with the prefix (natural order) + 1 keeping the digit width, else the starting number. Without a prefix the
    /// desktop's "not like" character pattern decides which numbers count. No setting (or no starting number) for the
    /// year: null, as the desktop leaves the number box empty.
    /// </summary>
    private static async Task<string?> NextNumberAsync(DbConnection conn, DbTransaction tx, VoucherDefinition type, int year, CancellationToken ct)
    {
        var setting = await conn.QueryFirstOrDefaultAsync<(string? Start, string? Prefix)>(new CommandDefinition(
            "SELECT TOP 1 fvno, fprefix FROM fl_financialyearsetting WHERE fvind = @Type AND ffinid = @Year ORDER BY fmasterid",
            new { Type = type.Index, Year = year }, tx, cancellationToken: ct));
        var start = setting.Start?.Trim() ?? "";
        if (start.Length == 0)
            return null;
        var prefix = setting.Prefix ?? "";
        // The desktop's pattern verbatim ("$-$" is a range of '$' alone, so '-' is not in the set).
        var like = prefix.Length > 0 ? Common.MasterSql.EscapeLike(prefix) + "%" : "%[^0-9a-zA-Z $@$.$-$''$,]%";
        var max = await conn.ExecuteScalarAsync<string?>(new CommandDefinition($"""
            SELECT TOP 1 MAX(h.vno) FROM fl_header h JOIN fl_data d ON h.hid = d.fhid
            WHERE d.fvchindex = @Type AND d.ffinid = @Year AND h.vno {(prefix.Length > 0 ? "LIKE @Like ESCAPE '\\'" : "NOT LIKE @Like")}
            GROUP BY h.vno
            ORDER BY LEFT(h.vno, CASE PATINDEX('%[0-9]%', h.vno) WHEN 0 THEN LEN(h.vno) ELSE PATINDEX('%[0-9]%', h.vno) - 1 END),
                     RIGHT(REPLICATE('0', 50) + SUBSTRING(h.vno, CASE PATINDEX('%[0-9]%', h.vno) WHEN 0 THEN LEN(h.vno) ELSE PATINDEX('%[0-9]%', h.vno) END, LEN(h.vno)), 50) DESC
            """, new { Type = type.Index, Year = year, Like = like }, tx, cancellationToken: ct));
        return !string.IsNullOrEmpty(max) ? VoucherNumbers.Next(max) : start.ToUpperInvariant();
    }

    // ---------------------------------------------------------------- save

    public async Task<VoucherSaveResult> SaveAsync(VoucherWrite w, CancellationToken ct = default)
    {
        var type = w.Type;
        var h = w.Header;
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        // One writer per voucher type and year at a time: numbering and fbid = MAX + 1 (as the desktop's SPs do) stay unique.
        await conn.ExecuteAsync(new CommandDefinition(
            "EXEC sp_getapplock @Resource = @R, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000",
            new { R = $"manishee-voucher-{type.Index}-{w.FinancialYearId}" }, tx, cancellationToken: ct));
        // fl_data ids are shared by all voucher types.
        await conn.ExecuteAsync(new CommandDefinition(
            "EXEC sp_getapplock @Resource = 'manishee-fl_data', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000",
            transaction: tx, cancellationToken: ct));

        var isEdit = h.Id > 0;
        int hid;
        string number;
        var oldKeys = new List<(int Product, DateTime Date, int Warehouse)>();
        long? keepBillRef = null;
        IReadOnlyList<int> oldBids = [];
        (int WhatsApp, int Email) sendCounts = default;

        if (isEdit)
        {
            var existing = await conn.QuerySingleOrDefaultAsync<(int Hid, string Vno)>(new CommandDefinition(
                "SELECT hid, vno FROM fl_header WHERE hid = @Id AND vind = @Type", new { h.Id, Type = type.Index }, tx, cancellationToken: ct));
            if (existing.Hid == 0)
                return new VoucherSaveResult(VoucherSaveOutcome.NotFound, 0, "");
            hid = existing.Hid;
            number = existing.Vno;
            oldBids = (await conn.QueryAsync<int>(new CommandDefinition(
                "SELECT fbid FROM fl_data WHERE fhid = @Hid AND fvchindex = @Type", new { Hid = hid, Type = type.Index }, tx, cancellationToken: ct))).AsList();
            oldKeys = (await conn.QueryAsync<(int, DateTime, int)>(new CommandDefinition(
                "SELECT fprodid, fdate, fwarehouse FROM fl_data WHERE fhid = @Hid AND fvchindex = @Type AND fprodid <> 0 GROUP BY fprodid, fdate, fwarehouse",
                new { Hid = hid, Type = type.Index }, tx, cancellationToken: ct))).ToList();
            // The bill keeps its number when the party is unchanged (desktop passes the stored fRef back).
            keepBillRef = await conn.ExecuteScalarAsync<long?>(new CommandDefinition("""
                SELECT TOP 1 b.fRef FROM fl_billadjust b JOIN fl_data d ON d.fbid = b.fRefId
                WHERE d.fhid = @Hid AND d.fvchindex = @Type AND b.faccid = @Party AND b.freftype = @RefType AND b.fRef < 0
                """, new { Hid = hid, Type = type.Index, BillSide(w).Party, RefType = w.RemainderRefType }, tx, cancellationToken: ct));
            // WhatsApp / email print counts (Report.cs increments faddition4 / faddition5): kept across edits, as
            // frm_salinv's save does with GetEmailAndWhatsappDataTable.
            sendCounts = await conn.QuerySingleOrDefaultAsync<(int, int)>(new CommandDefinition(
                "SELECT TOP 1 ISNULL(faddition4, 0), ISNULL(faddition5, 0) FROM fl_data WHERE fhid = @Hid AND fvchindex = @Type AND ffirstrowflag = 0",
                new { Hid = hid, Type = type.Index }, tx, cancellationToken: ct));

            await UpdateHeaderAsync(conn, tx, w, hid, number, ct);
            // frm_salinv update: DeleteSNOT(snotgetval) - the old rows' serials go; the lines below write theirs again.
            await conn.ExecuteAsync(new CommandDefinition($"DELETE FROM fl_snotracking WHERE fserialid IN ({OwnSerialIds})",
                new { Id = hid }, tx, cancellationToken: ct));

            // UpdateSUSpendflag(..., 2): the old rows leave the stock ledger before the new rows are valued.
            if (oldBids.Count > 0)
                await conn.ExecuteAsync(new CommandDefinition("UPDATE fl_data SET fsuspendflg = 2 WHERE fbid IN @Bids",
                    new { Bids = oldBids.ToArray() }, tx, cancellationToken: ct));
            // The desktop re-saves the attachment images on edit; its "no image" placeholder comes back re-encoded.
            await conn.ExecuteAsync(new CommandDefinition(
                "UPDATE fl_attachheader SET " + string.Join(", ", Enumerable.Range(1, 5).Select(i =>
                    $"fimage{i} = CASE WHEN HASHBYTES('SHA2_256', CAST(fimage{i} AS varbinary(max))) = @Old THEN @New ELSE fimage{i} END")) + " WHERE fattid = @Hid",
                new { Hid = hid, Old = OldPlaceholderHash, New = DesktopPlaceholderImage }, tx, cancellationToken: ct));
        }
        else
        {
            var next = string.IsNullOrWhiteSpace(h.Number)
                ? await NextNumberAsync(conn, tx, type, w.FinancialYearId, ct)
                : h.Number!.Trim().ToUpperInvariant();
            if (next is null)
            {
                await tx.RollbackAsync(ct);
                return new VoucherSaveResult(VoucherSaveOutcome.NoNumber, 0, "");
            }
            number = next;
            var taken = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM fl_header WHERE vno = @No AND vind = @Type AND ffinid = @Year",
                new { No = number, Type = type.Index, Year = w.FinancialYearId }, tx, cancellationToken: ct));
            if (taken > 0)
            {
                await tx.RollbackAsync(ct);
                return new VoucherSaveResult(VoucherSaveOutcome.DuplicateNumber, 0, number);
            }
            hid = await InsertHeaderAsync(conn, tx, w, number, ct);
        }

        // Lines linked to a source line that has no link id yet (keyed by its fbid negated): the source line gets the next
        // id of the column now, and the lines hold that id.
        var givenLinks = new Dictionary<(int Column, int Key), int>();
        foreach (var (column, key) in w.Lines.SelectMany(l => l.Links.Where(kv => kv.Value < 0).Select(kv => (kv.Key, kv.Value))).Distinct())
        {
            var c = VoucherLinkFlows.ColumnName(column);
            givenLinks[(column, key)] = await conn.ExecuteScalarAsync<int>(new CommandDefinition($"""
                UPDATE fl_data SET {c} = (SELECT ISNULL(MAX({c}), 0) + 1 FROM fl_data) WHERE fbid = @Bid AND {c} = 0;
                SELECT ISNULL(MAX({c}), 0) FROM fl_data WHERE fbid = @Bid;
                """, new { Bid = -key }, tx, cancellationToken: ct));
        }
        IReadOnlyDictionary<int, int> LinksOf(VoucherLineWrite line) => givenLinks.Count == 0 ? line.Links
            : line.Links.ToDictionary(kv => kv.Key, kv => kv.Value < 0 ? givenLinks[(kv.Key, kv.Value)] : kv.Value);

        // Lines first (new fbids above the old ones, as the desktop inserts before it deletes).
        var firstBid = 0;
        var screenColumns = await TableWriter.ColumnNamesAsync(conn, tx, "fl_screendata", ct);
        for (var i = 0; i < w.Lines.Count; i++)
        {
            var line = w.Lines[i];
            var bid = await NextBidAsync(conn, tx, ct);
            if (i == 0) firstBid = bid;
            // A line with serial numbers gets its own set (GetSerialNoTracking: MAX(fserialnoid) + 1).
            var serialId = line.Serials.Count > 0
                ? await conn.ExecuteScalarAsync<int>(new CommandDefinition("SELECT ISNULL(MAX(fserialnoid), 0) + 1 FROM fl_data", transaction: tx, cancellationToken: ct))
                : 0;
            var dataRow = DataRow(w, hid, number, bid, i, line, LinksOf(line));
            if (serialId > 0)
                dataRow["fserialnoid"] = serialId;
            await TableWriter.InsertAsync(conn, tx, "fl_data", dataRow, ct);
            // UpdateSupplyLink: a source line without a link id yet gets the next one of the column.
            if (line.Product.Id != 0)
                foreach (var column in w.NewLinkColumns.Where(c => line.Links.GetValueOrDefault(c) == 0).Select(VoucherLinkFlows.ColumnName))
                    await conn.ExecuteAsync(new CommandDefinition(
                        $"UPDATE fl_data SET {column} = (SELECT ISNULL(MAX({column}), 0) + 1 FROM fl_data) WHERE fbid = @Bid",
                        new { Bid = bid }, tx, cancellationToken: ct));
            if (serialId > 0 && await WriteSerialsAsync(conn, tx, w, line, serialId, number, hid, ct) is { } taken)
            {
                await tx.RollbackAsync(ct);
                return new VoucherSaveResult(VoucherSaveOutcome.SerialTaken, 0, number, taken);
            }

            var screen = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["fscreenid"] = bid };
            foreach (var c in screenColumns)
                if (line.Amounts.Values.TryGetValue(c, out var v))
                    screen[c] = v;
            await TableWriter.InsertAsync(conn, tx, "fl_screendata", screen, ct);
            await TableWriter.InsertAsync(conn, tx, type.ExtraBodyTable, await ExtraRowAsync(conn, tx, type, bid, line, ct), ct);

            // Weighted-average products: stock value from the ledger, right after the row exists (as the desktop's save loop).
            // Stock Excess / Shortage run it for every valuation method, then take the line's rate and gross from it
            // (GetStockValueAndInsertRateGross: frate = fstockvalue / qty, fgross = fstockvalue).
            var postQty = Math.Abs(line.Quantity * line.Unit.Conversion);
            if (!w.Suspended && type.AverageCost && (line.Product.ValuationMethod == 1 || type.RateFromStockValue))
            {
                await conn.ExecuteAsync(new CommandDefinition(AverageCostSql, new
                {
                    p_fprodid = line.Product.Id, p_warehouse = RowAccounts(w, line).Warehouse, p_date = h.Date.Date,
                    p_voucherno = new DbString { Value = number, IsAnsi = true, Length = 50 },
                    p_vindex = type.Index, p_finyid = w.FinancialYearId,
                    p_postqtys = postQty, p_bid = bid
                }, tx, cancellationToken: ct));
                if (type.RateFromStockValue && postQty > 0)
                    await conn.ExecuteAsync(new CommandDefinition(
                        "UPDATE fl_data SET frate = ISNULL(fstockvalue, 0) / @Qty, fgross = ISNULL(fstockvalue, 0) WHERE fbid = @Bid",
                        new { Qty = postQty, Bid = bid }, tx, cancellationToken: ct));
            }
        }

        // Add-to-net footer amounts post on their own rows (frm_salinv's footerlist loop), before the round-off row.
        foreach (var f in w.Footer.Where(f => f.AddToNet && f.Value != 0))
        {
            var bid = await NextBidAsync(conn, tx, ct);
            await TableWriter.InsertAsync(conn, tx, "fl_data", FooterRow(w, hid, number, bid, f), ct);
        }

        if (w.Totals.RoundOff != 0)
        {
            var bid = await NextBidAsync(conn, tx, ct);
            await TableWriter.InsertAsync(conn, tx, "fl_data", RoundOffRow(w, hid, number, bid), ct);
        }

        if (isEdit && oldBids.Count > 0)
        {
            var old = new { Bids = oldBids.ToArray() };
            await conn.ExecuteAsync(new CommandDefinition($"""
                DELETE FROM fl_screendata WHERE fscreenid IN @Bids;
                DELETE FROM {type.ExtraBodyTable} WHERE feid IN @Bids;
                DELETE FROM fl_billadjust WHERE fRefId IN @Bids;
                DELETE FROM fl_data WHERE fbid IN @Bids;
                """, old, tx, cancellationToken: ct));
        }
        if (sendCounts != default)
            await conn.ExecuteAsync(new CommandDefinition(
                "UPDATE fl_data SET faddition4 = @WhatsApp, faddition5 = @Email WHERE fhid = @Hid AND fvchindex = @Type",
                new { sendCounts.WhatsApp, sendCounts.Email, Hid = hid, Type = type.Index }, tx, cancellationToken: ct));

        await WriteFooterAsync(conn, tx, w, hid, ct);
        await WriteCustomAsync(conn, tx, w, hid, ct);
        if (!isEdit)
        {
            // insertattachheader: every slot the chosen picture or the "no picture" placeholder.
            var ph = DesktopPlaceholderImage;
            byte[] Image(int slot) => w.AttachmentChanges.TryGetValue(slot, out var img) && img is not null ? img : ph;
            await TableWriter.InsertAsync(conn, tx, "fl_attachheader", new Dictionary<string, object?>
            {
                ["fattid"] = hid, ["fimage1"] = Image(1), ["fimage2"] = Image(2), ["fimage3"] = Image(3), ["fimage4"] = Image(4), ["fimage5"] = Image(5)
            }, ct);
            await TableWriter.InsertAsync(conn, tx, "fl_headerpost", new Dictionary<string, object?> { ["fhid"] = hid }, ct);
        }
        else if (w.AttachmentChanges.Count > 0)
        {
            // Pictures changed on edit: the new picture, or the placeholder for a removed one; other slots stay.
            await conn.ExecuteAsync(new CommandDefinition("""
                IF NOT EXISTS (SELECT 1 FROM fl_attachheader WHERE fattid = @Hid)
                    INSERT INTO fl_attachheader (fattid, fimage1, fimage2, fimage3, fimage4, fimage5) VALUES (@Hid, @Ph, @Ph, @Ph, @Ph, @Ph)
                """, new { Hid = hid, Ph = DesktopPlaceholderImage }, tx, cancellationToken: ct));
            foreach (var (slot, image) in w.AttachmentChanges.Where(c => c.Key is >= 1 and <= 5))
                await conn.ExecuteAsync(new CommandDefinition($"UPDATE fl_attachheader SET fimage{slot} = @Img WHERE fattid = @Hid",
                    new { Hid = hid, Img = image ?? DesktopPlaceholderImage }, tx, cancellationToken: ct));
        }

        // Bills (Ibilladjust.Insertfl_billadjust): the part not adjusted becomes a new reference (freftype 1, fRef 0 =
        // next number, or the kept one on edit), then one row per adjusted bill (freftype 3, fRef = bill number, its due
        // date). Amounts carry the voucher's sign. Only saved vouchers that post to accounts for a customer / supplier
        // have them (frm_salinv: chk_update_finance and party type 7-9); not stock vouchers, orders or quotations.
        // Journal kind: the first line's account with its own side and amount (only the first line may be a customer /
        // supplier), so the bills hang on that row - the first one.
        if (!w.Suspended && w.BillWise)
        {
            var (billParty, sign, net) = BillSide(w);
            var remainder = VoucherCalculator.Round(net - w.Adjustments.Sum(a => a.Amount), 2);
            if (Math.Abs(remainder) >= 0.005)
                await InsertBillAsync(conn, tx, firstBid, keepBillRef ?? 0L, h.Date, billParty, h.CostCenterId, sign * remainder, h.DueDate, w.RemainderRefType, ct);
            foreach (var (billNo, amount, dueDate) in w.Adjustments)
                await InsertBillAsync(conn, tx, firstBid, billNo, h.Date, billParty, h.CostCenterId, sign * amount, dueDate, 3, ct);
        }

        // fl_stock: recompute every (product, date, warehouse) the old or new rows touch (InsertUpdateStock).
        var keys = oldKeys.Concat(w.Lines.Where(l => l.Product.Id > 0).Select(l => (l.Product.Id, h.Date.Date, RowAccounts(w, l).Warehouse))).Distinct();
        foreach (var (product, date, warehouse) in keys)
            await conn.ExecuteAsync(new CommandDefinition("dbo.InsertUpdateStock",
                new { fprodid = product, fdate = date, fwarehouse = warehouse }, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));

        await tx.CommitAsync(ct);
        return new VoucherSaveResult(VoucherSaveOutcome.Saved, hid, number);
    }

    /// <summary>
    /// fl_extrabodyN row: fextra1 = description for product lines, plus the line's extra fields. Date columns not given
    /// get the desktop's empty marker 1950-01-01 (frm_salinv writes every Date extra).
    /// </summary>
    private static async Task<Dictionary<string, object?>> ExtraRowAsync(DbConnection conn, DbTransaction tx, VoucherDefinition type, int bid, VoucherLineWrite line, CancellationToken ct)
    {
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["feid"] = bid };
        // frm_salinv writes all fifteen fextraN: '' (a number column 0), a date column 1950-01-01 when empty.
        foreach (var (name, typeName) in await TableWriter.ColumnTypesAsync(conn, tx, type.ExtraBodyTable, ct))
        {
            if (!name.StartsWith("fextra", StringComparison.OrdinalIgnoreCase))
                continue;
            values[name] = typeName switch
            {
                "date" or "datetime" or "datetime2" or "smalldatetime" => new DateTime(1950, 1, 1),
                "int" or "bigint" or "smallint" or "tinyint" or "float" or "real" or "decimal" or "numeric" or "money" => 0,
                _ => ""
            };
        }
        if (line.Product.Id != 0)
            values["fextra1"] = line.Description;
        foreach (var (k, v) in line.Extras)
            if (!(v is string text && text.Length == 0 && values.TryGetValue(k, out var current) && current is DateTime))
                values[k] = v;  // an empty value never replaces a date column's 1950-01-01
        return values;
    }

    /// <summary>The account the bills belong to, the sign they carry and the amount they split.</summary>
    private static (int Party, int Sign, double Net) BillSide(VoucherWrite w) =>
        w.JournalBill is { } j ? (j.AccountId, j.Side, j.Amount) : (w.Party.Id, w.Type.Sign, w.Totals.Net);

    private static Task InsertBillAsync(DbConnection conn, DbTransaction tx, int refId, long reference, DateTime date, int party, int costCenter,
        double amount, DateTime dueDate, int refType, CancellationToken ct)
    {
        var p = new DynamicParameters();
        p.Add("@fRefId", refId);
        p.Add("@fRef", reference, DbType.Int64);
        p.Add("@fDate_", date.Date, DbType.Date);
        p.Add("@faccid", party);
        p.Add("@fcostid", costCenter);
        p.Add("@fAmount", amount);
        p.Add("@fDueDate", dueDate.Date, DbType.Date);
        p.Add("@freftype", refType);
        p.Add("@dataid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        return conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_billadjust", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    private static async Task<int> NextBidAsync(DbConnection conn, DbTransaction tx, CancellationToken ct) =>
        await conn.ExecuteScalarAsync<int>(new CommandDefinition("SELECT ISNULL(MAX(fbid), 0) + 1 FROM fl_data", transaction: tx, cancellationToken: ct));

    /// <summary>
    /// A row's party, account, cost center and warehouse: the line's own where the settings put them in the body (frm_salinv
    /// reads each row's fdebitacc / fcreditacc / fcostcenter / fwarehouse cell), else the header's. Rows without a line (round
    /// off, footer postings) take the first line's, as the desktop posts them with row 0's account.
    /// </summary>
    private static (VoucherPartyInfo Party, int Account, int CostCenter, int Warehouse) RowAccounts(VoucherWrite w, VoucherLineWrite? line)
    {
        var l = line ?? w.Lines.FirstOrDefault();
        var h = w.Header;
        return (l?.Party ?? w.Party, l?.AccountId ?? h.AccountId, l?.CostCenterId ?? h.CostCenterId, l?.WarehouseId ?? h.WarehouseId);
    }

    private static Dictionary<string, object?> CommonRow(VoucherWrite w, int hid, string number, int bid, VoucherLineWrite? line = null)
    {
        var h = w.Header;
        var (party, account, costCenter, warehouse) = RowAccounts(w, line);
        return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["fbid"] = bid, ["ffinid"] = w.FinancialYearId, ["fvchindex"] = w.Type.Index, ["fvoucherno"] = number,
            ["fdate"] = h.Date.Date, ["fduedate"] = h.DueDate.Date,
            ["fdebitacc"] = w.Type.PartyIsDebit ? party.Id : account, ["fcreditacc"] = w.Type.PartyIsDebit ? account : party.Id,
            ["fshipto"] = h.ShipToId, ["facctype"] = party.AccountType, ["ftaxpayer"] = party.TaxPayer, ["fbusinesstype"] = party.BusinessType,
            ["fstate"] = h.PlaceOfSupplyId,
            // The desktop fills both from the credit limit (frm_salinv: creddays = int.Parse(flimit)).
            ["flimit"] = party.CreditLimit, ["fcreddays"] = (int)party.CreditLimit,
            ["fpricebookid"] = h.PriceBookId, ["fcostcenter"] = costCenter, ["fwarehouse"] = warehouse, ["fpaymentterms"] = h.PaymentTermsId,
            ["ffinupdate"] = w.UpdateFinance ? 1 : 0, ["finvupdate"] = h.UpdateStock ? 1 : 0, ["fsuspendflg"] = w.Suspended ? 1 : 0,
            ["fexchangrate"] = 1d,
            ["fcustomid"] = bid, ["fscreenid"] = bid, ["fcustombid"] = bid, ["fbatchid"] = bid, ["fhid"] = hid, ["fcreatedate"] = w.Now
        };
    }

    private static Dictionary<string, object?> DataRow(VoucherWrite w, int hid, string number, int bid, int index, VoucherLineWrite line,
        IReadOnlyDictionary<int, int> links)
    {
        var row = CommonRow(w, hid, number, bid, line);
        var p = line.Product;
        var sign = w.Type.Sign;  // sales −1 (stock out), purchase +1 (stock in)
        row["fseqid"] = index + 1;
        row["ffirstrowflag"] = index == 0 ? 0 : 1;
        if (index == 0)
        {
            // The party's side carries Sign x net (credited +), the account's side -Sign x the body total (footers and
            // round-off post on their own rows: creditamount = net − footerval1 − saveroff).
            var partySide = w.Type.Sign * w.Totals.Net;
            var accountSide = -w.Type.Sign * w.Totals.Body;
            row["fdebitamount"] = w.Type.PartyIsDebit ? partySide : accountSide;
            row["fcreditamount"] = w.Type.PartyIsDebit ? accountSide : partySide;
        }
        if (w.Type.Kind == VoucherKind.Journal)
        {
            // Journal / contra / opening balance row (frm_salinv voucherfdflg 18, 19, 22): the line's account against the
            // other account (fcreditacc, from CommonRow), credit − debit in fdebitamount; fcreditamount holds its negation
            // only against a balancing account (opening balance). No product: fprodtype -1, fconv 1, faddition3 1.
            row["fdebitamount"] = line.JournalAmount;
            row["fcreditamount"] = w.Type.BalancingAccount != 0 ? -line.JournalAmount : 0d;
            row["fprodtype"] = p.ProductType;
            row["fconv"] = 1d;
            row["faddition3"] = 1;
            return row;
        }
        if (p.Id == 0)
        {
            // Cash voucher line: no product, the amount in fgross (desktop: fprodtype -1, fconv 1).
            row["fprodtype"] = p.ProductType;
            row["fconv"] = 1d;
            row["fgross"] = line.Amounts["fgross"];
            return row;
        }
        row["fprodid"] = p.Id;
        foreach (var (column, link) in links.Where(l => l.Value > 0))
            row[VoucherLinkFlows.ColumnName(column)] = link;
        row["fprodtype"] = p.ProductType; row["fprodcategory"] = p.Category; row["fvaluationmethod"] = p.ValuationMethod;
        row["fcounter"] = p.Counter; row["fbrand"] = p.Brand; row["fprodloc"] = p.Location; row["fmedicalcategory"] = p.MedicalCategory;
        row["fschedule"] = p.Schedule; row["fpharmacology"] = p.Pharmacology; row["fformulation"] = p.Formulation; row["fmanufacturer"] = p.Manufacturer;
        row["faddition3"] = 1;
        row["ftax"] = line.TaxId;
        row["funit"] = line.Unit.UnitId; row["fconv"] = line.Unit.Conversion; row["fbaseunit"] = p.BaseUnitId;
        row["fqty"] = line.Quantity;
        row["fqty2"] = sign * line.Quantity;
        row["fpostqty"] = sign * line.Quantity * line.Unit.Conversion;
        row["frate"] = line.Amounts["frate"];
        row["fgross"] = line.Amounts["fgross"];
        // Stock-in vouchers store the settings formula fstockvalue (purchase: fgross); stock-out rows keep 0 (weighted average).
        if (w.Type.StockValueFromFormula)
            row["fstockvalue"] = VoucherCalculator.StockValue(w.StockValueColumn, line.Amounts);
        return row;
    }

    private static Dictionary<string, object?> RoundOffRow(VoucherWrite w, int hid, string number, int bid)
    {
        var row = CommonRow(w, hid, number, bid);
        row["ffirstrowflag"] = 2;
        row["fpricebookid"] = 0;  // the desktop's round-off row carries no price book
        // frm_salinv: account = froundoffaccpost (Transaction Settings' Round Off Account), else the voucher's account.
        row[w.Type.PartyIsDebit ? "fcreditacc" : "fdebitacc"] = w.RoundOffAccountId;
        // Sales: +round-off, purchase: −round-off (the footer keeps it as entered).
        row["fcreditamount"] = -w.Type.Sign * w.Totals.RoundOff;
        row["frate"] = CashRate(w, -w.Type.Sign * w.Totals.RoundOff);
        return row;
    }

    /// <summary>
    /// frate of a footer / round-off row: the amount, but 0 on receipts, payments and petty cash (frm_salinv swaps the party
    /// and the account for voucherfdflg 15-17 and sets ffrate = 0 before Insertfl_data).
    /// </summary>
    private static double CashRate(VoucherWrite w, double amount) => w.Type.Kind == VoucherKind.CashBank ? 0 : amount;

    /// <summary>
    /// An add-to-net footer's posting row: shaped like the round-off row (ffirstrowflag 2, no price book), the footer's
    /// account on the account side and the amount with the voucher's sign (sales +, purchase −) in fcreditamount / frate.
    /// </summary>
    private static Dictionary<string, object?> FooterRow(VoucherWrite w, int hid, string number, int bid, VoucherFooterWrite f)
    {
        var row = CommonRow(w, hid, number, bid);
        row["ffirstrowflag"] = 2;
        row["fpricebookid"] = 0;
        row[w.Type.PartyIsDebit ? "fcreditacc" : "fdebitacc"] = f.Account;
        row["fcreditamount"] = -w.Type.Sign * f.Value;
        row["frate"] = CashRate(w, -w.Type.Sign * f.Value);
        return row;
    }

    private static async Task<int> InsertHeaderAsync(DbConnection conn, DbTransaction tx, VoucherWrite w, string number, CancellationToken ct)
    {
        var p = HeaderParameters(w, number);
        p.Add("@creationdate", w.Now.Date, DbType.Date);
        p.Add("@creationtime", w.Now, DbType.DateTime);
        p.Add("@hid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertheader", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@hid") ?? throw new InvalidOperationException("Insertheader returned no id.");
    }

    private static async Task UpdateHeaderAsync(DbConnection conn, DbTransaction tx, VoucherWrite w, int hid, string number, CancellationToken ct)
    {
        // Updateheader rewrites every column; keep the stored values the web does not manage.
        var keep = await conn.QuerySingleAsync<(string Version, int Nofitems, int Fuserid, int Frole, int Fscreeno, int Isprint, int Printlayoutno, string Computername)>(
            new CommandDefinition("SELECT Version, Nofitems, fuserid, frole, fscreeno, isprint, printlayoutno, Computername FROM fl_header WHERE hid = @Hid",
                new { Hid = hid }, tx, cancellationToken: ct));
        var p = HeaderParameters(w, number);
        p.Add("@hid", hid);
        p.Add("@Version", keep.Version);
        p.Add("@Nofitems", keep.Nofitems);
        // updateheader is called with the editing user, role and computer (HeaderParameters).
        p.Add("@fscreeno", keep.Fscreeno);
        p.Add("@isprint", keep.Isprint);
        p.Add("@printlayoutno", keep.Printlayoutno);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Updateheader", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    private static DynamicParameters HeaderParameters(VoucherWrite w, string number)
    {
        var h = w.Header;
        var p = new DynamicParameters();
        p.Add("@Version", "Manishee 1.1");
        p.Add("@Nofitems", 0);
        p.Add("@fcurrency", h.CurrencyId);
        p.Add("@fuserid", w.UserId);
        p.Add("@frole", w.RoleId);
        p.Add("@lasteditdate", w.Now.Date, DbType.Date);
        p.Add("@lastedittime", w.Now, DbType.DateTime);
        foreach (var n in new[] { "@authorflag1", "@authorflag2", "@authorflag3", "@appr0", "@appr1", "@appr2", "@appr3", "@appr4", "@appr5", "@fscreeno", "@isprint", "@printlayoutno" })
            p.Add(n, 0);
        p.Add("@vind", w.Type.Index);
        p.Add("@vno", number);
        p.Add("@fgross", w.Totals.Body);  // fffgross = the first row's credit (body total)
        p.Add("@ftaxable", w.Taxable);
        p.Add("@finvoicetot", w.Type.Sign * w.Totals.Net);
        p.Add("@Computername", w.ComputerName);
        p.Add("@ffinid", w.FinancialYearId);
        p.Add("@fcustomerorderno", h.CustomerOrderNo ?? "");
        // The desktop stores today's date even without an order number.
        p.Add("@fcustomerorderdate", (h.CustomerOrderDate ?? w.Now).Date, DbType.Date);
        return p;
    }

    private static async Task WriteFooterAsync(DbConnection conn, DbTransaction tx, VoucherWrite w, int hid, CancellationToken ct)
    {
        await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_screenfooter WHERE fscreenid = @Hid", new { Hid = hid }, tx, cancellationToken: ct));
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["fscreenid"] = hid,
            [$"fscreenper{VoucherSettings.RoundOffSlot}"] = w.Totals.RoundOff,
            [$"fscreenvalue{VoucherSettings.RoundOffSlot}"] = w.Totals.RoundOff,
            [$"fscreenAccpost{VoucherSettings.RoundOffSlot}"] = w.RoundOffAccountId,
            [$"fscreenper{VoucherSettings.NetSlot}"] = w.Totals.Net,
            [$"fscreenvalue{VoucherSettings.NetSlot}"] = w.Totals.Net
        };
        // Named footer slots: input, amount, account (InsertScreenFooter); unnamed slots are 0.
        foreach (var f in w.Footer.Where(f => f.Slot is >= 0 and < VoucherSettings.RoundOffSlot))
        {
            values[$"fscreenper{f.Slot}"] = f.Input;
            values[$"fscreenvalue{f.Slot}"] = f.Value;
            values[$"fscreenAccpost{f.Slot}"] = f.Account;
        }
        await TableWriter.InsertAsync(conn, tx, "fl_screenfooter", values, ct);
    }

    private static async Task WriteCustomAsync(DbConnection conn, DbTransaction tx, VoucherWrite w, int hid, CancellationToken ct)
    {
        var table = w.Type.CustomHeaderTable;
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["fcustomid"] = hid };
        foreach (var field in w.CustomFields.Where(f => f.Kind != CustomFieldKind.Image))
        {
            var value = w.Header.Custom.TryGetValue(field.Slot, out var v) ? v?.Trim() ?? "" : "";
            // As the desktop: every value a text literal that SQL Server converts to the column's type; empty numbers and
            // comboboxes '0', empty dates the 1950 marker.
            values[$"fcustom{field.Slot}"] = field.Kind switch
            {
                CustomFieldKind.Number or CustomFieldKind.Combobox =>
                    long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n.ToString(CultureInfo.InvariantCulture) : "0",
                CustomFieldKind.Decimal =>
                    double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d.ToString("R", CultureInfo.InvariantCulture) : "0",
                CustomFieldKind.Date or CustomFieldKind.MaskedDate => value.Length > 0 ? value : "1950-01-01",
                _ => value
            };
        }
        await conn.ExecuteAsync(new CommandDefinition($"DELETE FROM {table} WHERE fcustomid = @Hid", new { Hid = hid }, tx, cancellationToken: ct));
        await TableWriter.InsertAsync(conn, tx, table, values, ct);
    }

    // ---------------------------------------------------------------- serial numbers (fl_snotracking)

    /// <summary>The serial sets of a voucher's rows (fl_data.fserialnoid = fl_snotracking.fserialid); none for @Id 0.</summary>
    private const string OwnSerialIds = "SELECT ISNULL(fserialnoid, 0) FROM fl_data WHERE fhid = @Id AND @Id > 0 AND ISNULL(fserialnoid, 0) <> 0";

    /// <summary>Stock-in rows not issued by another voucher (an issue of voucher @Id, the one being edited, does not count).</summary>
    private const string InStockSql = $"""
        SELECT s.fserialno AS No, s.faliasno AS Alias, s.fvoucherno AS VoucherNo, CAST(s.fvoucherdate AS datetime) AS Date,
               s.fvoucherinfo AS Info, s.fcostid AS CostCenter, s.fvindex AS VoucherIndex
        FROM fl_snotracking s
        WHERE s.fstype = 0 AND s.fproductid = @Product AND s.fwarid = @Warehouse
          AND NOT EXISTS (SELECT 1 FROM fl_snotracking i WHERE i.fstype = 1 AND i.fserialno = s.fserialno AND i.fserialid NOT IN ({OwnSerialIds}))
        ORDER BY s.fvoucherdate, s.fserialno
        """;

    public async Task<IReadOnlyList<SerialInStock>> SerialsInStockAsync(int productId, int warehouseId, int voucherId, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<SerialInStock>(new CommandDefinition(InStockSql,
            new { Product = productId, Warehouse = warehouseId, Id = voucherId }, cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<string>> SerialsStockedAsync(IReadOnlyCollection<string> serials, int voucherId, CancellationToken ct = default)
    {
        if (serials.Count == 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await StockedAsync(conn, null, serials, voucherId, ct);
    }

    private static async Task<IReadOnlyList<string>> StockedAsync(DbConnection conn, DbTransaction? tx, IReadOnlyCollection<string> serials, int voucherId, CancellationToken ct)
    {
        var taken = new List<string>();
        // (In chunks: SQL Server takes at most 2100 parameters.)
        foreach (var chunk in serials.Distinct(StringComparer.OrdinalIgnoreCase).Chunk(1000))
            taken.AddRange(await conn.QueryAsync<string>(new CommandDefinition($"""
                SELECT DISTINCT fserialno FROM fl_snotracking
                WHERE fstype = 0 AND fserialno IN @Nos AND fserialid NOT IN ({OwnSerialIds})
                """, new { Nos = chunk, Id = voucherId }, tx, cancellationToken: ct)));
        return taken;
    }

    public async Task<IReadOnlyList<IssuedSerial>> IssuedSerialsAsync(int voucherId, CancellationToken ct = default)
    {
        if (voucherId <= 0)
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<IssuedSerial>(new CommandDefinition($"""
            SELECT DISTINCT s.fproductid AS ProductId, s.fserialno AS No FROM fl_snotracking s
            WHERE s.fstype = 0 AND s.fserialid IN ({OwnSerialIds})
              AND EXISTS (SELECT 1 FROM fl_snotracking i WHERE i.fstype = 1 AND i.fserialno = s.fserialno)
            ORDER BY s.fserialno
            """, new { Id = voucherId }, cancellationToken: ct))).AsList();
    }

    /// <summary>
    /// frm_salinv save loop (SNOT): a line's serials under its own fserialid (MAX(fl_data.fserialnoid) + 1, as
    /// GetSerialNoTracking), each through Insertfl_snotracking. Stock in (fstype 0) records this voucher - its number,
    /// date, party (fvoucherinfo), cost center, type; stock out (fstype 1) carries the stock-in row it issues. fquantity is
    /// the line's quantity and foth1-5 are 1, as the desktop writes them. Returns a serial taken meanwhile, else null.
    /// </summary>
    private static async Task<string?> WriteSerialsAsync(DbConnection conn, DbTransaction tx, VoucherWrite w, VoucherLineWrite line, int serialId,
        string number, int hid, CancellationToken ct)
    {
        var stockIn = !w.Type.StockOut;
        var (party, _, costCenter, warehouse) = RowAccounts(w, line);
        // The desktop checks each serial again as it inserts it ("Duplicate Found").
        if (stockIn)
        {
            if ((await StockedAsync(conn, tx, line.Serials.Select(s => s.No).ToList(), hid, ct)).FirstOrDefault() is { } taken)
                return taken;
        }
        else
        {
            var inStock = (await conn.QueryAsync<SerialInStock>(new CommandDefinition(InStockSql,
                new { Product = line.Product.Id, Warehouse = warehouse, Id = hid }, tx, cancellationToken: ct))).Select(s => s.No).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (line.Serials.FirstOrDefault(s => !inStock.Contains(s.No)) is { } gone)
                return gone.No;
        }
        foreach (var s in line.Serials)
        {
            var source = s.Source;
            var p = new DynamicParameters();
            p.Add("@fserialid", serialId);
            p.Add("@fproductid", line.Product.Id);
            p.Add("@fserialno", s.No, DbType.AnsiString, size: VoucherSerials.MaxLength);
            p.Add("@faliasno", source?.Alias ?? s.Alias, DbType.AnsiString, size: VoucherSerials.MaxLength);
            p.Add("@fvoucherno", source?.VoucherNo ?? number, DbType.AnsiString, size: 50);
            p.Add("@fvoucherdate", (source?.Date ?? w.Header.Date).Date, DbType.Date);
            p.Add("@fvoucherinfo", source?.Info ?? party.Id.ToString(CultureInfo.InvariantCulture), DbType.AnsiString, size: 1000);
            p.Add("@fwarid", warehouse);
            p.Add("@fcostid", source?.CostCenter ?? costCenter);
            p.Add("@fquantity", (int)Math.Round(line.Quantity));
            p.Add("@fstype", stockIn ? 0 : 1);
            foreach (var n in new[] { "@foth1", "@foth2", "@foth3", "@foth4", "@foth5" })
                p.Add(n, 1);
            p.Add("@fvindex", source?.VoucherIndex ?? w.Type.Index);
            p.Add("@dataid", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_snotracking", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }
        return null;
    }

    // ---------------------------------------------------------------- delete

    public async Task<bool> DeleteAsync(VoucherDefinition type, int id, int userId, int roleId, DateTime now, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var header = await conn.QuerySingleOrDefaultAsync<(int Hid, int Year)>(new CommandDefinition(
            "SELECT hid, ffinid FROM fl_header WHERE hid = @Id AND vind = @Type", new { Id = id, Type = type.Index }, tx, cancellationToken: ct));
        if (header.Hid == 0)
            return false;
        await conn.ExecuteAsync(new CommandDefinition(
            "EXEC sp_getapplock @Resource = @R, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000",
            new { R = $"manishee-voucher-{type.Index}-{header.Year}" }, tx, cancellationToken: ct));

        var keys = (await conn.QueryAsync<(int, DateTime, int)>(new CommandDefinition(
            "SELECT fprodid, fdate, fwarehouse FROM fl_data WHERE fhid = @Id AND fvchindex = @Type AND fprodid <> 0 GROUP BY fprodid, fdate, fwarehouse",
            new { Id = id, Type = type.Index }, tx, cancellationToken: ct))).ToList();

        // ICommonFunctions.DeleteAll: archive header (user, role, time of deletion), footer, rows and screen data, then remove everything.
        var stamp = now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var day = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        await TableWriter.CopyAsync(conn, tx, "fl_header", "fl_headerdelete", "hid = @Id", new { Id = id }, new Dictionary<string, string>
        {
            ["fuserid"] = userId.ToString(CultureInfo.InvariantCulture), ["frole"] = roleId.ToString(CultureInfo.InvariantCulture),
            ["creationdate"] = $"'{day}'", ["creationtime"] = $"'{stamp}'", ["lasteditdate"] = $"'{day}'", ["lastedittime"] = $"'{stamp}'"
        }, ct);
        await TableWriter.CopyAsync(conn, tx, "fl_screenfooter", "fl_screenfooterdelete", "fscreenid = @Id", new { Id = id }, null, ct);
        await TableWriter.CopyAsync(conn, tx, "fl_data", "fl_datadelete", "fhid = @Id AND fvchindex = @Type", new { Id = id, Type = type.Index }, null, ct);
        await TableWriter.CopyAsync(conn, tx, "fl_screendata", "fl_screendatadelete",
            "fscreenid IN (SELECT fbid FROM fl_data WHERE fhid = @Id AND fvchindex = @Type)", new { Id = id, Type = type.Index }, null, ct);

        // btn_delete_Click: DeleteSNOT(Getfserialnoid) - the voucher's serial numbers go with it.
        await conn.ExecuteAsync(new CommandDefinition($"DELETE FROM fl_snotracking WHERE fserialid IN ({OwnSerialIds})",
            new { Id = id }, tx, cancellationToken: ct));
        await conn.ExecuteAsync(new CommandDefinition($"""
            DELETE FROM fl_header WHERE hid = @Id;
            DELETE FROM fl_headerpost WHERE fhid = @Id;
            DELETE FROM fl_screenfooter WHERE fscreenid = @Id;
            DELETE FROM {type.CustomHeaderTable} WHERE fcustomid = @Id;
            DELETE FROM fl_attachheader WHERE fattid = @Id;
            DELETE FROM fl_screendata WHERE fscreenid IN (SELECT fbid FROM fl_data WHERE fhid = @Id AND fvchindex = @Type);
            DELETE FROM {type.ExtraBodyTable} WHERE feid IN (SELECT fbid FROM fl_data WHERE fhid = @Id AND fvchindex = @Type);
            DELETE FROM fl_billadjust WHERE fRefId IN (SELECT fbid FROM fl_data WHERE fhid = @Id AND fvchindex = @Type);
            DELETE FROM fl_data WHERE fhid = @Id AND fvchindex = @Type;
            """, new { Id = id, Type = type.Index }, tx, cancellationToken: ct));

        foreach (var (product, date, warehouse) in keys)
            await conn.ExecuteAsync(new CommandDefinition("dbo.InsertUpdateStock",
                new { fprodid = product, fdate = date, fwarehouse = warehouse }, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return true;
    }

    private sealed class TaxRow
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public string? CGST { get; init; }
        public string? SGST { get; init; }
        public string? IGST { get; init; }
        public string? CESS { get; init; }

        private static double P(string? s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;
        public VoucherTaxRates ToRates() => new(Id, Name?.Trim() ?? "", P(CGST), P(SGST), P(IGST), P(CESS));
    }

    private sealed class ProductRow
    {
        public int Id { get; init; }
        public string Name { get; init; } = "";
        public string PrintName { get; init; } = "";
        public int TaxId { get; init; }
        public int ProductType { get; init; }
        public int Category { get; init; }
        public int ValuationMethod { get; init; }
        public int Counter { get; init; }
        public int Brand { get; init; }
        public int Location { get; init; }
        public int MedicalCategory { get; init; }
        public int Schedule { get; init; }
        public int Pharmacology { get; init; }
        public int Formulation { get; init; }
        public int Manufacturer { get; init; }
        public int U1 { get; init; } public double R1 { get; init; }
        public int U2 { get; init; } public double R2 { get; init; }
        public int U3 { get; init; } public double R3 { get; init; }
        public int U4 { get; init; } public double R4 { get; init; }
        public int U5 { get; init; } public double R5 { get; init; }
        public int U6 { get; init; } public double R6 { get; init; }
    }
}

/// <summary>ICommonFunctions.GetMaxPrefix / GetNextCode.</summary>
public static class VoucherNumbers
{
    /// <summary>Everything before the trailing digits ("TE-26-27-0007" → "TE-26-27-").</summary>
    public static string Prefix(string number)
    {
        var i = number.Length;
        while (i > 0 && char.IsDigit(number[i - 1])) i--;
        return number[..i];
    }

    /// <summary>Trailing number + 1, keeping its width ("TE-26-27-0007" → "TE-26-27-0008").</summary>
    public static string Next(string number)
    {
        var upper = number.ToUpperInvariant();
        var prefix = Prefix(upper);
        var digits = upper[prefix.Length..];
        if (digits.Length == 0)
            return upper + "1";
        var value = long.Parse(digits, CultureInfo.InvariantCulture) + 1;
        return prefix + value.ToString("D" + digits.Length, CultureInfo.InvariantCulture);
    }
}
