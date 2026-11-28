using System.Globalization;
using System.Text.RegularExpressions;
using Manishee.Data.Security;
using Manishee.Data.Vouchers;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Vouchers;

/// <summary>A preload column's value for a line: the column, the rate (null = none: the cell is emptied) and "$" (always).</summary>
public sealed record VoucherPreloadValue(string Column, double? Value, bool Always);

/// <summary>
/// frm_salinv StockCheck: a product (on a warehouse) the voucher takes more of than is in stock. <paramref name="Line"/> is
/// its first line's index in the posted lines.
/// </summary>
public sealed record StockShortage(int Line, int ProductId, string Product, double Available, string Message);

/// <summary>
/// The Save / Update button's stock check (frm_salinv btn_save_Click → StockCheck), product by product. Blocked: the user
/// holds the "alownegativestock" right, so each shortage is an OK message and nothing is saved; otherwise each one asks
/// Yes / No.
/// </summary>
public sealed record VoucherStockCheck(bool Blocked, IReadOnlyList<StockShortage> Shortages);

/// <summary>
/// One tab of the Link window (frm_pending): an enabled flow into the voucher type with its Supply Chain Settings rules.
/// </summary>
public sealed record VoucherLinkTab(VoucherLinkFlow Flow, Manishee.Domain.Settings.SupplyChainSetting Setting)
{
    /// <summary>ftolerance: how far a linked quantity may go over what is pending when the link may not exceed it.</summary>
    public double Tolerance => double.TryParse(Setting.Tolerance, NumberStyles.Float, CultureInfo.InvariantCulture, out var t) && double.IsFinite(t) ? Math.Abs(t) : 0;
}

/// <summary>
/// What the Link window asks for: the flow (tab), the voucher being edited (0 = new) and what the "... only" rules compare
/// - the header party, cost center and warehouse, and the line's product.
/// </summary>
public sealed record VoucherLinkQuery(int Flow, int VoucherId, int PartyId, int CostCenterId, int WarehouseId, int ProductId);

public sealed record VoucherRights(bool View, bool Add, bool Edit, bool Delete, bool Suspend, bool AllowNegativeStockRight, bool Print = false, bool AllowUserControl = false);

public interface IVoucherWriteService
{
    VoucherRights Rights(VoucherDefinition type);
    Task<VoucherSettings> SettingsAsync(VoucherDefinition type, CancellationToken ct = default);
    Task<VoucherFormData> FormDataAsync(VoucherDefinition type, CancellationToken ct = default);
    Task<VoucherInput> NewAsync(VoucherDefinition type, CancellationToken ct = default);
    Task<Result<StoredVoucherInput>> LoadAsync(VoucherDefinition type, int id, CancellationToken ct = default);
    Task<VoucherProductInfo?> ProductAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// ActivateDgvForPreload: each preload column's value for a product on a line (null = the cell is cleared), with whether
    /// it always replaces what is there ("$").
    /// </summary>
    Task<IReadOnlyList<VoucherPreloadValue>> PreloadAsync(VoucherDefinition type, int productId, DateTime date, int partyId, int costCenterId, int priceBookId, CancellationToken ct = default);
    Task<VoucherPartyInfo?> PartyAsync(int id, CancellationToken ct = default);

    /// <summary>The picture in an attachment slot of a voucher; null when the slot is empty.</summary>
    Task<byte[]?> AttachmentAsync(int voucherId, int slot, CancellationToken ct = default);

    /// <summary>Attachment slots of a voucher that hold a picture.</summary>
    Task<IReadOnlyList<int>> AttachmentSlotsAsync(int voucherId, CancellationToken ct = default);

    /// <summary>Values of the Combobox custom fields, by slot.</summary>
    Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> CustomOptionsAsync(VoucherDefinition type, CancellationToken ct = default);

    /// <summary>Values of the Combobox grid columns, by the column's settings number.</summary>
    Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> GridOptionsAsync(VoucherDefinition type, CancellationToken ct = default);

    /// <summary>The ship-to records of a party (Ship To Master, linked customer); none for types without Add Shipping.</summary>
    Task<IReadOnlyList<LookupItem>> ShipTosAsync(VoucherDefinition type, int partyId, CancellationToken ct = default);
    Task<IReadOnlyList<OpenBill>> OpenBillsAsync(VoucherDefinition type, int partyId, int voucherId, CancellationToken ct = default);

    /// <summary>
    /// Journal kind (frm_salinv voucherfdflg 18 / 19 / 22 opening Frm_billadjustment with flgchk 2): whether the line's
    /// account takes bills - a customer / supplier (type 7, 8, 9) on a voucher with Update Finance - and its open bills on
    /// the other side of <paramref name="side"/> (a debit line, -1, adjusts credit bills).
    /// </summary>
    Task<(bool BillWise, IReadOnlyList<OpenBill> Bills)> LineBillsAsync(VoucherDefinition type, int accountId, int side, int voucherId, CancellationToken ct = default);
    Task<Result<VoucherSaveResult>> SaveAsync(VoucherDefinition type, VoucherInput input, bool suspend, CancellationToken ct = default);

    /// <summary>
    /// The stock check of Save (a new voucher) and Update (an edited one), run before posting so the form can ask the
    /// desktop's Yes / No for each product. Nothing is saved. No shortages when the check is off, Update Stock is not
    /// ticked, the voucher does not take stock out, or the form has other errors (the save reports those).
    /// </summary>
    Task<VoucherStockCheck> CheckStockAsync(VoucherDefinition type, VoucherInput input, CancellationToken ct = default);

    /// <summary>
    /// Every check of Save, Update or Suspend (rights, header, lines, custom fields, bill adjustments) without saving, run
    /// before the E_Way Bill / E-Invoice "Select Option" question so it is asked only of a voucher that can be saved. Ok
    /// when every check passes, otherwise the save's own refusal. The stock question is left to <see cref="CheckStockAsync"/>.
    /// </summary>
    Task<Result> CheckAsync(VoucherDefinition type, VoucherInput input, bool suspend, CancellationToken ct = default);

    /// <summary>
    /// Resave Voucher (frm_salinv opened with continrflg 1): the stored voucher saved again as it is, so its postings, stock
    /// and values are rewritten. No stock check; a suspended voucher stays suspended.
    /// </summary>
    Task<Result<VoucherSaveResult>> ResaveAsync(VoucherDefinition type, int id, CancellationToken ct = default);
    Task<Result> DeleteAsync(VoucherDefinition type, int id, CancellationToken ct = default);

    /// <summary>
    /// Serial number tracking applies to this voucher: Inventory Settings "Enable Serial No" (fenableserialno 1), a voucher
    /// with product lines that can move stock (frm_salinv: not receipts / payments / journals; not orders, quotations, notes).
    /// </summary>
    Task<bool> SerialTrackingAsync(VoucherDefinition type, CancellationToken ct = default);

    /// <summary>
    /// frm_serialnotracking's list: the serials of a product on a warehouse that a stock-out line can issue (those this voucher
    /// issued when it was saved count as in stock again).
    /// </summary>
    Task<IReadOnlyList<SerialInStock>> SerialsInStockAsync(VoucherDefinition type, int productId, int warehouseId, int voucherId, CancellationToken ct = default);

    /// <summary>
    /// frm_salinv btn_link: the flows this voucher type links its lines to that Supply Chain Settings enables (none = no
    /// Link button). Sales Order: Sales Quotation; Sales Invoice: Sales Order and Delivery Note; Good Received Note:
    /// Purchase Order; Purchase Bill: Good Received Note when that flow is enabled, else Purchase Order.
    /// </summary>
    Task<IReadOnlyList<VoucherLinkTab>> LinkTabsAsync(VoucherDefinition type, CancellationToken ct = default);

    /// <summary>
    /// frm_pending's list: the source lines of a flow with quantity still open, narrowed by the flow's "... only" rules
    /// (Customer / Cost Center / Warehouse / Product only). Invalid when a rule needs a value the form has not chosen yet.
    /// </summary>
    Task<Result<IReadOnlyList<PendingLink>>> PendingLinksAsync(VoucherDefinition type, VoucherLinkQuery query, CancellationToken ct = default);
}

/// <summary>
/// frm_salinv's save rules (btn_save_Click / SaveFunction) for the web. Amounts come from <see cref="VoucherCalculator"/>;
/// what is written follows the desktop's rows exactly (docs/migration/vouchers.md).
/// </summary>
public sealed partial class VoucherWriteService(
    IVoucherWriteRepository vouchers, IVoucherRepository reader, IUserAdminRepository users, ICurrentUser user, TimeProvider clock,
    Manishee.Data.Settings.ISupplyChainSettingsRepository supplyChain) : IVoucherWriteService
{
    public const string ConfirmField = nameof(VoucherInput.ConfirmNegativeStock);
    private const int Decimals = 2;

    public VoucherRights Rights(VoucherDefinition type) => new(
        user.HasRight(type.RightsItem, "view"), user.HasRight(type.RightsItem, "add"), user.HasRight(type.RightsItem, "edit"),
        user.HasRight(type.RightsItem, "delete"), user.HasRight(type.RightsItem, "suspend"),
        // frm_salinv (userid 1): the Administrator gets every right but user_allow_negative_stock = 0 - a shortage asks
        // Yes / No rather than blocking. Other users: what their role grants.
        user.UserId != UserAdminService.AdministratorId && user.HasRight(type.RightsItem, RightsCatalog.AllowNegativeStock.Token),
        user.HasRight(type.RightsItem, RightsCatalog.Print.Token),
        user.HasRight(type.RightsItem, RightsCatalog.AllowUserControl.Token));

    public Task<VoucherSettings> SettingsAsync(VoucherDefinition type, CancellationToken ct = default) => reader.SettingsAsync(type.Index, ct);

    /// <summary>The financial year selected in the header (numbering, date range and register all follow it).</summary>
    /// <summary>frm_salinv: cmb_pricebook.SelectedValue = 1 (the box is hidden).</summary>
    public const int DefaultPriceBook = 1;

    private async Task<int> SelectedYearAsync(CancellationToken ct) =>
        user.FinancialYearId > 0 ? user.FinancialYearId : await reader.CurrentFinancialYearAsync(ct);

    public async Task<VoucherFormData> FormDataAsync(VoucherDefinition type, CancellationToken ct = default) =>
        await FormDataAsync(type, await reader.SettingsAsync(type.Index, ct), ct);

    /// <summary>The form's lists: Contra's party and the cash vouchers' account are cash / bank when no setting narrows them.</summary>
    private Task<VoucherFormData> FormDataAsync(VoucherDefinition type, VoucherSettings settings, CancellationToken ct) =>
        vouchers.FormDataAsync(settings, ct, type.CashBankAccountsOnly, type.Kind == VoucherKind.CashBank);

    public async Task<VoucherInput> NewAsync(VoucherDefinition type, CancellationToken ct = default)
    {
        var settings = await reader.SettingsAsync(type.Index, ct);
        var today = clock.GetLocalNow().Date;
        // Shown like the desktop's invoice-number box; taken again at save time if left unchanged (see SaveAsync).
        var year = await SelectedYearAsync(ct);
        var next = year > 0 ? await vouchers.NextNumberAsync(type, year, ct) : null;
        // Working in another financial year: start on today's date clamped into that year (dates outside it are refused).
        var date = today;
        if (year > 0 && await vouchers.FinancialYearAsync(year, ct) is { } fy)
        {
            date = today < fy.Start.Date ? fy.Start.Date : today > fy.End.Date ? fy.End.Date : today;
            // Opening Stock: the day before the year starts (frm_salinv: GetPreviousDateFromFinYear, box disabled).
            if (type.FixedOpeningDate)
                date = fy.Start.Date.AddDays(-1);
        }
        var h = settings.Header;
        var form = await FormDataAsync(type, settings, ct);
        // The user's own warehouse (frm_main.lbl_warehouse_master) when the header holds one (view Normal / Hidden);
        // otherwise the warehouse chosen as a child in Transaction Settings (LoadChainGroup selects it).
        var me = await users.GetAsync(user.UserId, ct);
        // (Journal-kind rows carry no warehouse.)
        var headerWarehouse = type.Kind != VoucherKind.Journal && h.WarehouseMode is PlaceFieldMode.Normal or PlaceFieldMode.ReadOnly or PlaceFieldMode.Hidden;
        var warehouse = !headerWarehouse ? 0
            : me is { WarehouseId: > 0 } && form.Warehouses.Any(w => w.Id == me.WarehouseId) ? me.WarehouseId
            : Listed(form.Warehouse.Default, form.Warehouses.Select(w => w.Id));
        // A child chosen in Transaction Settings is selected on a new voucher (TransactionLoadChainGroup / LoadChainGroup:
        // SelectedValue = the child); a group selects nothing. Not for boxes on the lines ("Body").
        var header = type.Kind != VoucherKind.Journal && !type.StockOnly;
        var partyId = header && h.PartyMode != AccountFieldMode.Body ? Listed(form.Party.Default, form.Parties.Select(p => p.Id)) : 0;
        var accountId = header && h.AccountMode != AccountFieldMode.Body ? Listed(form.Account.Default, form.Accounts.Select(a => a.Id)) : 0;
        var costCenterId = type.Kind != VoucherKind.Journal && h.CostCenterMode != PlaceFieldMode.Body
            ? Listed(form.CostCenter.Default, form.CostCenters.Select(c => c.Id)) : 0;
        var party = partyId > 0 ? await vouchers.PartyAsync(partyId, ct) : null;
        return new VoucherInput
        {
            PartyId = partyId, AccountId = accountId, CostCenterId = costCenterId,
            Number = next, SuggestedNumber = next,
            // Stock and journal vouchers have no due date box: it is the date (dt_duedate.Value = dt_invoice_date.Value).
            Date = date, DueDate = type.StockOnly || type.Kind == VoucherKind.Journal ? date : date.AddDays(1),
            CurrencyId = Math.Max(h.CurrencyDefault, 1),
            // frm_salinv: the price book box is hidden and set to 1 (the Default price book).
            PriceBookId = DefaultPriceBook,
            // LoadSettings: fpaymenttermsdef (not for receipts / payments) and fplaceofsupplydef when set; with neither, the
            // default party's own (what picking it fills in: its state, its payment terms).
            PaymentTermsId = type.Kind != VoucherKind.Inventory ? 0
                : form.PaymentTerms.Any(t => t.Id == h.PaymentTermsDefault) ? h.PaymentTermsDefault
                : party is not null && form.PaymentTerms.Any(t => t.Id == party.PaymentTerms) ? party.PaymentTerms : 0,
            PlaceOfSupplyId = form.States.Any(s => s.Id == h.PlaceOfSupplyDefault) ? h.PlaceOfSupplyDefault
                : party is not null && form.States.Any(s => s.Id == party.State) ? party.State : 0,
            WarehouseId = warehouse,
            // fupdatestockdef "1" ticks Update Stock; orders, quotations and notes never move stock (box hidden and cleared).
            UpdateStock = !type.StockOff && h.UpdateStockDefault,
            // fshiptodef: anything but "0" ticks Add Shipping.
            AddShipping = type.AddShipping && h.ShipToDefault,
            // A journal line's bill not adjusted is a new reference unless the user puts it on account (Frm_billadjustment
            // leaves both boxes to the user; the desktop's own journal bills are new references).
            RemainderOnAccount = type.Kind != VoucherKind.Journal,
            // A journal starts with two account lines (a debit and a credit).
            Lines = type.Kind switch
            {
                VoucherKind.Inventory => [new VoucherLineInput()],
                VoucherKind.Journal => [new VoucherLineInput(), new VoucherLineInput()],
                _ => []
            },
            // Date pickers show today, as the desktop's DateTimePicker does on a new voucher.
            Custom = settings.CustomFields.Where(f => f.Visible && f.Kind == CustomFieldKind.Date)
                .ToDictionary(f => f.Slot, f => (string?)today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
        };
    }

    /// <summary>The id when the list offers it, else 0.</summary>
    private static int Listed(int id, IEnumerable<int> ids) => id > 0 && ids.Contains(id) ? id : 0;

    public async Task<Result<StoredVoucherInput>> LoadAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        var stored = id > 0 ? await vouchers.LoadAsync(type, id, ct) : null;
        return stored is null ? Result<StoredVoucherInput>.From(Result.NotFound($"{type.Title} not found.")) : Result<StoredVoucherInput>.Ok(stored);
    }

    public Task<VoucherPartyInfo?> PartyAsync(int id, CancellationToken ct = default) => vouchers.PartyAsync(id, ct);

    public Task<byte[]?> AttachmentAsync(int voucherId, int slot, CancellationToken ct = default) => vouchers.AttachmentAsync(voucherId, slot, ct);

    public Task<IReadOnlyList<int>> AttachmentSlotsAsync(int voucherId, CancellationToken ct = default) => vouchers.AttachmentSlotsAsync(voucherId, ct);

    /// <summary>Largest picture accepted per attachment slot.</summary>
    public const int MaxAttachmentBytes = 5 * 1024 * 1024;

    public Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> CustomOptionsAsync(VoucherDefinition type, CancellationToken ct = default) =>
        vouchers.CustomOptionsAsync(type.Index, ct);

    public Task<IReadOnlyDictionary<int, IReadOnlyList<LookupItem>>> GridOptionsAsync(VoucherDefinition type, CancellationToken ct = default) =>
        vouchers.GridOptionsAsync(type.Index, ct);

    public async Task<IReadOnlyList<LookupItem>> ShipTosAsync(VoucherDefinition type, int partyId, CancellationToken ct = default) =>
        type.AddShipping && partyId > 0 ? await vouchers.ShipTosAsync(partyId, ct) : [];

    public async Task<VoucherProductInfo?> ProductAsync(int id, CancellationToken ct = default) =>
        (await vouchers.ProductsAsync([id], ct)).GetValueOrDefault(id);

    public async Task<IReadOnlyList<VoucherPreloadValue>> PreloadAsync(VoucherDefinition type, int productId, DateTime date, int partyId, int costCenterId, int priceBookId, CancellationToken ct = default) =>
        await PreloadValuesAsync(await reader.SettingsAsync(type.Index, ct), productId, date, partyId, costCenterId, priceBookId, ct);

    /// <summary>
    /// SettingvalueforRates / SettingvalueforRatesWithDollar: "ovr" reads the overall row (account and cost center 0), "acc"
    /// the line's account and "cos" its cost center — none chosen leaves the cell empty, as does an unknown rate letter.
    /// </summary>
    private async Task<IReadOnlyList<VoucherPreloadValue>> PreloadValuesAsync(VoucherSettings settings, int productId, DateTime date, int partyId, int costCenterId,
        int priceBookId, CancellationToken ct)
    {
        var values = new List<VoucherPreloadValue>();
        if (productId <= 0)
            return values;
        foreach (var column in settings.Columns)
        {
            if (column.Preload is not { } p)
                continue;
            double? value = null;
            var (account, costCenter) = p.Scope switch
            {
                PreloadScope.Account => (partyId, 0),
                PreloadScope.CostCenter => (0, costCenterId),
                _ => (0, 0)
            };
            var missing = p.RateKind == 0 || (p.Scope == PreloadScope.Account && partyId == 0) || (p.Scope == PreloadScope.CostCenter && costCenterId == 0);
            if (!missing)
                value = await vouchers.PreloadRateAsync(productId, date, account, costCenter, priceBookId, p.Value, p.RateKind, ct);
            values.Add(new VoucherPreloadValue(column.DbName, value, p.Always));
        }
        return values;
    }

    /// <summary>The party's open bills this voucher can adjust: those on the opposite side (a return adjusts invoices).</summary>
    public Task<IReadOnlyList<OpenBill>> OpenBillsAsync(VoucherDefinition type, int partyId, int voucherId, CancellationToken ct = default) =>
        OpenBillsAsync(partyId, type.Sign, voucherId, ct);

    /// <summary>The account's open bills on the other side of <paramref name="side"/> (the sign this voucher's bill carries).</summary>
    private async Task<IReadOnlyList<OpenBill>> OpenBillsAsync(int partyId, int side, int voucherId, CancellationToken ct) =>
        partyId <= 0 || side == 0 ? [] : (await vouchers.OpenBillsAsync(partyId, voucherId, ct)).Where(b => Math.Sign(b.Balance) == -side).ToList();

    public async Task<(bool BillWise, IReadOnlyList<OpenBill> Bills)> LineBillsAsync(VoucherDefinition type, int accountId, int side, int voucherId, CancellationToken ct = default)
    {
        if (type.Kind != VoucherKind.Journal || accountId <= 0 || !await JournalUpdatesFinanceAsync(type, ct)
            || await vouchers.PartyAsync(accountId, ct) is not { AccountType: 7 or 8 or 9 })
            return (false, []);
        return (true, await OpenBillsAsync(accountId, Math.Sign(side), voucherId, ct));
    }

    /// <summary>frm_salinv chk_update_finance on a journal-kind voucher: ticked only by the settings' fupdatefinance "1".</summary>
    private async Task<bool> JournalUpdatesFinanceAsync(VoucherDefinition type, CancellationToken ct) =>
        !type.FinanceOff && (await reader.SettingsAsync(type.Index, ct)).Header.UpdateFinance;

    public Task<Result<VoucherSaveResult>> SaveAsync(VoucherDefinition type, VoucherInput input, bool suspend, CancellationToken ct = default) =>
        SaveAsync(type, input, suspend, resave: false, ct);

    public async Task<VoucherStockCheck> CheckStockAsync(VoucherDefinition type, VoucherInput input, CancellationToken ct = default)
    {
        // The same checks as the save (lines, units, warehouse, ...), stopping at the stock step.
        var probe = new StockProbe();
        await SaveAsync(type, input, suspend: false, resave: false, ct, probe);
        return new VoucherStockCheck(Rights(type).AllowNegativeStockRight, probe.Shortages);
    }

    public async Task<Result> CheckAsync(VoucherDefinition type, VoucherInput input, bool suspend, CancellationToken ct = default)
    {
        var probe = new StockProbe { ChecksOnly = true };
        var result = await SaveAsync(type, input, suspend, resave: false, ct, probe);
        return probe.Passed ? Result.Ok() : result;
    }

    /// <summary>
    /// Collects the shortages of a <see cref="CheckStockAsync"/> run; a save with one never writes. With ChecksOnly (a
    /// <see cref="CheckAsync"/> run) the stock is skipped, the save stops just before writing, and Passed says it got there.
    /// </summary>
    private sealed class StockProbe
    {
        public List<StockShortage> Shortages { get; } = [];
        public bool ChecksOnly { get; init; }
        public bool Passed { get; set; }
    }

    public async Task<Result<VoucherSaveResult>> ResaveAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        var stored = id > 0 ? await vouchers.LoadAsync(type, id, ct) : null;
        if (stored is null)
            return Result<VoucherSaveResult>.From(Result.NotFound($"{type.Title} not found. It may have been deleted."));
        // Frm_billadjustment with continrflg 1: an imported voucher's whole amount is a new reference (no adjustments).
        if (stored.Status == VoucherStatus.Import)
            stored.Input.Adjustments = [];
        // btn_save_Click with continrflg 1: a suspended voucher is kept suspended without asking; an imported one is saved
        // approved (lbl_pending "Import" is neither suspended nor kept).
        return await SaveAsync(type, stored.Input, stored.Status == VoucherStatus.Suspended, resave: true, ct);
    }

    private async Task<Result<VoucherSaveResult>> SaveAsync(VoucherDefinition type, VoucherInput input, bool suspend, bool resave, CancellationToken ct,
        StockProbe? probe = null)
    {
        var isEdit = input.Id > 0;
        // Resave only saves vouchers already stored ("New save is not allowed").
        if (resave && !isEdit)
            return Result<VoucherSaveResult>.From(Result.Conflict("New save is not allowed"));
        // The suggested number is cleared below so the next number is assigned at save time; a failed save gives the
        // form back what the user saw, not an empty number box.
        var shownNumber = input.Number;
        Result<VoucherSaveResult> Fail(Result r)
        {
            if (!isEdit)
                input.Number = shownNumber;
            return Result<VoucherSaveResult>.From(r);
        }
        var rights = Rights(type);
        // btn_save_Click: "You dont have rights to save / edit this"; Suspend needs its own right.
        if (isEdit ? !rights.Edit : !rights.Add)
            return Fail(Result.Forbidden($"You don't have rights to {(isEdit ? "edit" : "save")} this {type.Title}."));
        // (Keeping an already suspended voucher suspended - "No" to approving it on Save - needs no Suspend right.)
        if (suspend && !rights.Suspend && !(isEdit && (await vouchers.LoadAsync(type, input.Id, ct))?.Status == VoucherStatus.Suspended))
            return Fail(Result.Forbidden($"You don't have rights to suspend this {type.Title}."));

        var settings = await reader.SettingsAsync(type.Index, ct);
        var unsupported = Unsupported(type, settings);
        if (unsupported is not null)
            return Fail(Result.Conflict(unsupported));

        StoredVoucherInput? stored = null;
        int year;
        // The document number is read-only: taken from the FinancialYear Setting's series at save time. Typed only
        // when the voucher has no series there (no starting number set).
        var noNumber = false;
        if (isEdit)
        {
            stored = await vouchers.LoadAsync(type, input.Id, ct);
            if (stored is null)
                return Fail(Result.NotFound($"{type.Title} not found. It may have been deleted."));
            // Resave is how the desktop completes an imported voucher (lbl_pending "Import"): it is saved, approved.
            if (stored.Status == VoucherStatus.Import && !resave)
                return Fail(Result.Conflict("Imported vouchers cannot be edited here."));
            var (linked, adjustedBy) = await vouchers.GuardsAsync(type, input.Id, await LockedLinkColumnsAsync(type, ct), ct);
            if (linked)
                return Fail(Result.Conflict("Not allowed to change: other documents are linked to this voucher (Supply Chain Settings: Document Cannot be edited after link is enable)."));
            // Resave keeps the bill (same number, same party), so others' adjustments stay; only a smaller amount is refused below.
            if (adjustedBy is not null && !resave)
                return Fail(Result.Conflict($"This Bill No already adjusted with {adjustedBy}. Use the desktop app to change adjusted bills."));
            year = stored.FinancialYearId;
            input.Number = stored.Input.Number;
        }
        else
        {
            year = await SelectedYearAsync(ct);
            // With a series, whatever was posted is ignored and the next number is assigned at save time (another
            // user may have taken the one shown). Checked here, not from the posted SuggestedNumber.
            var series = year > 0 ? await vouchers.NextNumberAsync(type, year, ct) : null;
            // Allow User ("A", frm_salinv btn_allowuser): a user with the "allowusercontrol" right types the number (a gap
            // in the series, say); it must not exist yet.
            if (input.UserNumber && rights.AllowUserControl)
                noNumber = string.IsNullOrWhiteSpace(input.Number);
            else if (series is not null)
                input.Number = null;
            else
                noNumber = string.IsNullOrWhiteSpace(input.Number);
        }

        var fy = await vouchers.FinancialYearAsync(year, ct);
        if (fy is null)
            return Fail(Result.Conflict("No working financial year is set (Financial Master)."));

        // ---- header (btn_save_Click / SaveFunction checks)
        var errors = new Dictionary<string, string>();
        void Error(string field, string message) => errors.TryAdd(field, message);
        var h = settings.Header;
        // finvoicedate "1": the date box is disabled - today (within the year) on a new voucher, the stored date on edit.
        if (h.DateReadOnly && !type.FixedOpeningDate)
        {
            var today = clock.GetLocalNow().Date;
            input.Date = stored is not null ? stored.Input.Date : today < fy.Start.Date ? fy.Start.Date : today > fy.End.Date ? fy.End.Date : today;
        }
        input.Date = input.Date.Date;
        input.DueDate = input.DueDate.Date;
        input.CustomerOrderNo = input.CustomerOrderNo?.Trim() ?? "";
        if (type.StockOff)
            input.UpdateStock = false;
        if (type.FixedOpeningDate)
            input.Date = fy.Start.Date.AddDays(-1);  // Opening Stock / Balance: always the day before the year (the box is locked)
        // Journal kind: no header party or account; each line has its own account (frm_salinv voucherfdflg 18, 19, 22).
        var journal = type.Kind == VoucherKind.Journal;
        if (type.StockOnly || journal)
            input.DueDate = input.Date;
        if (!type.FixedOpeningDate && (input.Date < fy.Start.Date || input.Date > fy.End.Date))
            Error(nameof(input.Date), $"Date must be within the financial year {fy.Name}.");
        // frm_salinv save (2026): "<date label> cannot be a future date."
        if (input.Date > clock.GetLocalNow().Date)
            Error(nameof(input.Date), $"{DateLabel(type)} cannot be a future date.");
        if (input.DueDate < input.Date)
            Error(nameof(input.DueDate), "Duedate Error: the due date cannot be before the invoice date.");
        if (noNumber)
            Error(nameof(input.Number), $"Enter the {type.NumberLabel}: no starting number is set for this voucher in FinancialYear Setting ({fy.Name}).");
        if (!isEdit && !string.IsNullOrWhiteSpace(input.Number) && !NumberPattern().IsMatch(input.Number.Trim()))
            Error(nameof(input.Number), "Use letters, digits, '/', '-' or '.' only.");

        // Transaction Settings view "Body": the party / account / cost center / warehouse is chosen on each line instead
        // of the header (frm_salinv custmerflag, accountflag, costcenterflag, warehouseflag = 1). Product lines only.
        var inventory = type.Kind == VoucherKind.Inventory;
        var partyInBody = inventory && !type.StockOnly && h.PartyMode == AccountFieldMode.Body;
        var accountInBody = inventory && !type.StockOnly && h.AccountMode == AccountFieldMode.Body;
        var costCenterInBody = inventory && h.CostCenterMode == PlaceFieldMode.Body;
        var warehouseInBody = inventory && h.WarehouseMode == PlaceFieldMode.Body;
        var form = await FormDataAsync(type, settings, ct);
        // The party / account must be one the form's list offers (Transaction Settings' group, or the parent group of the
        // child chosen there). Journal lines take their accounts from the party list (Contra: cash and bank accounts).
        var partyIds = type.StockOnly ? [] : form.Parties.Select(p => p.Id).ToList();
        var accountIds = type.StockOnly || journal ? [] : form.Accounts.Select(a => a.Id).ToList();

        if (type.StockOnly || journal)
        {
            // Stock and journal vouchers: no party or account on the header (frm_salinv skips both checks for voucherfdflg
            // 4, 5, 6 and hides both boxes for 18, 19, 22).
            input.PartyId = 0;
            input.PartyText = null;
            input.AccountId = 0;
        }
        else
        {
            // The party box is a type-to-search field ("Name #id"); without script the typed text is resolved here.
            if (!partyInBody && input.PartyId == 0 && !string.IsNullOrWhiteSpace(input.PartyText))
                input.PartyId = ResolveParty(input.PartyText!, form.Parties, partyIds);
            if (!partyInBody && (input.PartyId == 0 || !partyIds.Contains(input.PartyId)))
                Error(nameof(input.PartyId), $"Please Select Values: {type.PartyLabel}");
            if (!accountInBody && (input.AccountId == 0 || !accountIds.Contains(input.AccountId)))
                Error(nameof(input.AccountId), $"Please Select Values: {type.AccountLabel}");
            // (Checked on the header, or on the first line below when either is in the body.)
            if (!partyInBody && !accountInBody && input.PartyId != 0 && input.PartyId == input.AccountId)
                Error(nameof(input.AccountId), $"Please change {type.AccountLabel} or {type.PartyLabel}");
        }
        if (type.StockOnly || journal)
        {
            // Hidden on the stock and journal forms: place of supply, payment terms, currency (rate 1) and round off. (A
            // journal keeps the settings' default place of supply, as the desktop's hidden box does.)
            if (type.StockOnly)
                input.PlaceOfSupplyId = 0;
            input.PaymentTermsId = 0;
            input.RoundOff = 0;
            if (form.Currencies.All(c => c.Id != input.CurrencyId))
                input.CurrencyId = form.Currencies.Count > 0 ? form.Currencies.Min(c => c.Id) : 1;
            // (A journal's bills are its first line's, checked with the lines.)
            if (type.StockOnly)
                input.Adjustments = [];
        }
        // A chosen value must be one the list offers; none of these boxes is required on the desktop.
        void Pick(int value, IEnumerable<int> allowed, string field, string label)
        {
            if (value != 0 && !allowed.Contains(value))
                Error(field, $"Select a valid {label}.");
        }
        // Add Shipping (frm_salinv): unticked clears the ship to; ticked needs one of the customer's ship-to records. A
        // party chosen per line has no ship to (custmerflag 1: shiptoid = 0).
        if (!type.AddShipping || !input.AddShipping || partyInBody)
            input.ShipToId = 0;
        else if (input.ShipToId <= 0)
            Error(nameof(input.ShipToId), "Please select shipto");
        else if (input.PartyId > 0 && (await vouchers.ShipTosAsync(input.PartyId, ct)).All(x => x.Id != input.ShipToId))
            Error(nameof(input.ShipToId), $"Select a ship to configured for this {type.PartyLabel.ToLowerInvariant()} in Ship To Master.");
        if (!type.StockOnly)
        {
            Pick(input.PlaceOfSupplyId, form.States.Select(x => x.Id), nameof(input.PlaceOfSupplyId), "place of supply");
            Pick(input.PaymentTermsId, form.PaymentTerms.Select(x => x.Id), nameof(input.PaymentTermsId), "payment terms");
        }
        // Cost center / warehouse from the settings' group (fcostcenterdef / fwarehousedef); per line when in the body.
        if (!costCenterInBody)
            Pick(input.CostCenterId, form.CostCenters.Select(x => x.Id), nameof(input.CostCenterId), "cost center");
        if (!warehouseInBody)
            Pick(input.WarehouseId, form.Warehouses.Select(x => x.Id), nameof(input.WarehouseId), "warehouse");
        Pick(input.PriceBookId, form.PriceBooks.Select(x => x.Id), nameof(input.PriceBookId), "price book");
        // Stock and journal vouchers have no currency box and always use exchange rate 1 (exchanggerate = 1).
        if (!type.StockOnly && !journal && (input.CurrencyId == 0 || form.Currencies.All(c => c.Id != input.CurrencyId)))
            Error(nameof(input.CurrencyId), "Please Select currency");
        // The desktop multiplies amounts by the currency's conversion rate; the web calculates at rate 1 only.
        else if (!type.StockOnly && !journal && form.CurrencyRates.TryGetValue(input.CurrencyId, out var rate) && Math.Abs(rate - 1) > 1e-9)
            Error(nameof(input.CurrencyId), $"This currency has conversion {rate.ToString(CultureInfo.InvariantCulture)}: vouchers in a converted currency must be entered in the desktop app for now.");
        // frm_salinv (purchase bill, the supplier on the header): "Enter Bill No", and "Already Bill No Exists" when this
        // supplier's bill number is on another purchase bill of the year (GetCustomerOrderno).
        if (type.Index == VoucherTypes.PurchaseBill.Index && !partyInBody)
        {
            if (input.CustomerOrderNo.Length == 0)
                Error(nameof(input.CustomerOrderNo), "Enter Bill No");
            else if (input.PartyId > 0 && await vouchers.PartyBillNoUsedAsync(type, year, isEdit ? input.Number : "", input.PartyId, input.CustomerOrderNo, ct))
                Error(nameof(input.CustomerOrderNo), "Already Bill No Exists");
        }
        if (input.CustomerOrderNo.Length > 100)
            Error(nameof(input.CustomerOrderNo), "At most 100 characters.");
        // Custom header fields (frm_salinv Custom / Custom1 tabs), checked per data type as the desktop's boxes allow.
        var customOptions = await vouchers.CustomOptionsAsync(type.Index, ct);
        foreach (var field in settings.CustomFields.Where(f => f.Visible && f.Kind != CustomFieldKind.Image))
        {
            var key = $"Custom[{field.Slot}]";
            var v = input.Custom.TryGetValue(field.Slot, out var s) ? s?.Trim() ?? "" : "";
            if (field.Kind == CustomFieldKind.Combobox && v == "0")
                v = "";
            // A Date picker always holds a date (frm_salinv stores its value; today unless changed).
            if (v.Length == 0 && field.Kind == CustomFieldKind.Date)
                v = clock.GetLocalNow().Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (v.Length == 0)
            {
                if (field.Mandatory)
                    Error(key, $"Enter {field.Label}");
                input.Custom[field.Slot] = "";
                continue;
            }
            switch (field.Kind)
            {
                case CustomFieldKind.Number when !long.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out _):
                    Error(key, $"{field.Label}: enter a whole number."); break;
                case CustomFieldKind.Decimal when !double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out _):
                    Error(key, $"{field.Label}: enter a number."); break;
                case CustomFieldKind.Date or CustomFieldKind.MaskedDate when !DateTime.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _):
                    Error(key, $"{field.Label}: enter a date."); break;
                case CustomFieldKind.Combobox when !(int.TryParse(v, out var opt) && customOptions.TryGetValue(field.Slot, out var opts) && opts.Any(o => o.Id == opt)):
                    Error(key, $"{field.Label}: select one of its values."); break;
            }
            if (v.Length > field.MaxLength)
                Error(key, $"{field.Label}: at most {field.MaxLength} characters.");
            input.Custom[field.Slot] = v;
        }

        // ---- Attachment tab (frm_salinv tab_attachments): a picture per slot; "{label} Attachment Mandatory".
        var attachmentChanges = new Dictionary<int, byte[]?>();
        var storedPictures = isEdit ? await vouchers.AttachmentSlotsAsync(input.Id, ct) : [];
        foreach (var a in settings.Attachments.Where(a => a.Visible))
        {
            var key = $"Attachments[{a.Slot}]";
            var has = storedPictures.Contains(a.Slot);
            if (!a.ReadOnly)
            {
                if (input.UploadedAttachments.TryGetValue(a.Slot, out var img) && img.Length > 0)
                {
                    if (img.Length > MaxAttachmentBytes)
                        Error(key, $"{a.Label}: the picture is larger than {MaxAttachmentBytes / (1024 * 1024)} MB.");
                    else if (Manishee.Data.Companies.CompanyLogoRepository.ContentType(img) is not ("image/jpeg" or "image/png" or "image/gif" or "image/bmp"))
                        Error(key, $"{a.Label}: choose a picture (JPEG, PNG, GIF or BMP).");
                    else
                    {
                        attachmentChanges[a.Slot] = img;
                        has = true;
                    }
                }
                else if (has && input.RemoveAttachments.Contains(a.Slot))
                {
                    attachmentChanges[a.Slot] = null;
                    has = false;
                }
            }
            if (a.Mandatory && !has)
                Error(key, $"{a.Label} Attachment Mandatory");
        }

        // ---- "Body" accounts: each line's own party / account / cost center / warehouse (the grid's fdebitacc, fcreditacc,
        // fcostcenter, fwarehouse cells; "Please Select {column}" when a party or account is missing).
        var lineParties = new Dictionary<int, VoucherPartyInfo>();
        if (inventory && (partyInBody || accountInBody || costCenterInBody || warehouseInBody))
        {
            var bodyLines = input.Lines.Where(l => !l.IsBlank).ToList();
            for (var i = 0; i < bodyLines.Count; i++)
            {
                var l = bodyLines[i];
                var at = $"Lines[{input.Lines.IndexOf(l)}]";
                if (partyInBody)
                {
                    // The line's party box posts its text only: what is typed decides.
                    if (!string.IsNullOrWhiteSpace(l.PartyText))
                        l.PartyId = ResolveParty(l.PartyText!, form.Parties, partyIds);
                    if (l.PartyId == 0 || !partyIds.Contains(l.PartyId))
                        Error($"{at}.PartyText", $"Line {i + 1}: Please Select {type.PartyLabel}");
                    else if (!lineParties.ContainsKey(l.PartyId) && await vouchers.PartyAsync(l.PartyId, ct) is { } lp)
                        lineParties[l.PartyId] = lp;
                }
                if (accountInBody && (l.AccountId == 0 || !accountIds.Contains(l.AccountId)))
                    Error($"{at}.AccountId", $"Line {i + 1}: Please Select {type.AccountLabel}");
                if (costCenterInBody && l.CostCenterId != 0 && form.CostCenters.All(c => c.Id != l.CostCenterId))
                    Error($"{at}.CostCenterId", $"Line {i + 1}: select a valid cost center.");
                if (warehouseInBody && l.WarehouseId != 0 && form.Warehouses.All(w => w.Id != l.WarehouseId))
                    Error($"{at}.WarehouseId", $"Line {i + 1}: select a valid warehouse.");
            }
            // The header keeps the first line's (the desktop reads row 0 for postings, round off and footers).
            if (bodyLines.FirstOrDefault() is { } firstLine)
            {
                if (partyInBody) input.PartyId = firstLine.PartyId;
                if (accountInBody) input.AccountId = firstLine.AccountId;
                if (costCenterInBody) input.CostCenterId = firstLine.CostCenterId;
                if (warehouseInBody) input.WarehouseId = firstLine.WarehouseId;
                // Row 0: party and account cannot be the same account.
                if ((partyInBody || accountInBody) && input.PartyId != 0 && input.PartyId == input.AccountId)
                    Error($"Lines[{input.Lines.IndexOf(firstLine)}].AccountId", $"Please change {type.AccountLabel} or {type.PartyLabel}");
            }
        }

        var party = type.StockOnly || journal ? VoucherPartyInfo.None
            : partyInBody ? lineParties.GetValueOrDefault(input.PartyId)
            : input.PartyId > 0 ? await vouchers.PartyAsync(input.PartyId, ct) : null;
        if (party is null && !partyInBody && !errors.ContainsKey(nameof(input.PartyId)))
            Error(nameof(input.PartyId), $"Please Select Values: {type.PartyLabel}");
        // Place of supply decides CGST+SGST vs IGST: always required. Left empty, it is the party's state (what picking
        // the party fills in). Stock vouchers have none.
        if (input.PlaceOfSupplyId == 0 && party is { Id: > 0 })
            input.PlaceOfSupplyId = party.State;
        // Product vouchers need it for the GST split; receipts / payments have no such box. (The desktop does not ask for
        // it: a resave without one is within the state.)
        if (input.PlaceOfSupplyId == 0 && inventory && !type.StockOnly && !resave)
            Error(nameof(input.PlaceOfSupplyId), "Please select place of supply");

        // ---- lines
        var writes = new List<VoucherLineWrite>();
        // Supply chain: the link columns whose flow from this voucher is enabled (its lines get link ids when saved).
        IReadOnlyList<int> newLinkColumns = [];
        // Journal kind: the first line when it takes bills (a customer / supplier account).
        JournalBillLine? journalBill = null;
        // The grid as the settings lay it out (VoucherGrid): its extra columns and the Mandatory ones.
        var grid = VoucherGrid.Layout(settings, type);
        var rateMandatory = type.RateRequired && grid.Any(c => c.Role == GridRole.Rate && c.Mandatory);
        var gridOptions = grid.Any(c => c.Role == GridRole.Extra && c.FieldType == ExtraFieldType.Combobox)
            ? await vouchers.GridOptionsAsync(type.Index, ct) : new Dictionary<int, IReadOnlyList<LookupItem>>();
        // A line's extra fields (Cheque No, Cheque Date, Narration, ...), stored as frm_salinv stores them by field type
        // (ExtraFields.Parse); "Please Give the Values in {caption}" for an empty Mandatory one. Errors go to
        // "<at>Extras[column]"; <lineLabel> starts the message ("Line 2: ").
        Dictionary<string, object?> ExtraValues(Dictionary<string, string?> typed, string at, string lineLabel = "")
        {
            var extras = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var col in grid.Where(c => c.Role == GridRole.Extra))
            {
                var raw = typed.TryGetValue(col.DbName, out var x) ? x?.Trim() ?? "" : "";
                var key = $"{at}Extras[{col.DbName}]";
                if (col.Mandatory && ExtraFields.IsEmpty(col.FieldType, raw))
                {
                    Error(key, $"{lineLabel}Please Give the Values in {col.Caption}");
                    continue;
                }
                var (value, problem) = ExtraFields.Parse(col.FieldType, raw, col.Caption);
                if (problem is not null)
                {
                    Error(key, lineLabel + problem);
                    continue;
                }
                if (col.FieldType == ExtraFieldType.Combobox && value is string id && id != "0"
                    && !(gridOptions.TryGetValue(col.Setting.Order, out var opts) && opts.Any(o => o.Id.ToString(CultureInfo.InvariantCulture) == id)))
                {
                    Error(key, $"{lineLabel}{col.Caption}: select one of its values.");
                    continue;
                }
                extras[col.DbName] = value;
            }
            return extras;
        }
        if (type.Kind == VoucherKind.CashBank)
        {
            // One amount line; no stock, due date or round-off. The price book defaults to the default one (the
            // desktop's combo); place of supply (required, filled from the party) and payment terms are what the form shows.
            if (input.PriceBookId == 0 && form.PriceBooks.Count > 0)
                input.PriceBookId = form.PriceBooks.Min(b => b.Id);
            input.DueDate = input.Date;
            input.UpdateStock = false;
            input.RoundOff = 0;
            var amount = VoucherCalculator.Round(input.Amount, Decimals);
            if (!double.IsFinite(amount) || amount <= 0 || amount > 1e12)
                Error(nameof(input.Amount), "Enter the amount.");
            writes.Add(new VoucherLineWrite
            {
                Product = VoucherProductInfo.None, Description = "", Unit = new VoucherUnitOption(0, "", 1), TaxId = 0, Quantity = 0,
                Amounts = new VoucherLineAmounts { Values = new Dictionary<string, double> { ["fgross"] = amount }, Net = amount },
                Extras = ExtraValues(input.Extras, "")
            });
        }
        else if (journal)
        {
            // frm_salinv voucherfdflg 18 / 19 / 22: rows with an account (fdebitacc), each with a debit or a credit amount
            // ("Please Enter <debit> Or <credit>"); no stock or round-off. Bills only on a customer / supplier line (below).
            if (input.PriceBookId == 0 && form.PriceBooks.Count > 0)
                input.PriceBookId = form.PriceBooks.Min(b => b.Id);
            input.UpdateStock = false;
            input.RoundOff = 0;
            input.WarehouseId = 0;
            string Caption(string db, string fallback) =>
                settings.Columns.FirstOrDefault(c => c.DbName.Equals(db, StringComparison.OrdinalIgnoreCase)) is { Caption.Length: > 0 } c ? c.Caption : fallback;
            var accountCaption = Caption("fdebitacc", "Account");
            var debitCaption = Caption("fdebitamount", "Debit Amount");
            var creditCaption = Caption("fcreditamount", "Credit Amount");
            var lines = input.Lines.Where(l => !l.IsBlankEntry).ToList();
            if (lines.Count == 0)
                Error("Lines", $"Enter at least one {accountCaption.ToLowerInvariant()} with its {debitCaption.ToLowerInvariant()} or {creditCaption.ToLowerInvariant()}.");
            var accounts = new Dictionary<int, VoucherPartyInfo>();
            var entries = new List<(VoucherPartyInfo Account, double Amount, Dictionary<string, object?> Extras)>();
            double debits = 0, credits = 0;
            for (var i = 0; i < lines.Count; i++)
            {
                var l = lines[i];
                var at = $"Lines[{input.Lines.IndexOf(l)}].";
                // The account box posts its text: what is typed decides.
                if (!string.IsNullOrWhiteSpace(l.PartyText))
                    l.PartyId = ResolveParty(l.PartyText!, form.Parties, partyIds);
                VoucherPartyInfo? account = null;
                if (l.PartyId == 0 || !partyIds.Contains(l.PartyId))
                    Error($"{at}PartyText", $"Line {i + 1}: Please Select {accountCaption}");
                else if (accounts.TryGetValue(l.PartyId, out account) || (account = await vouchers.PartyAsync(l.PartyId, ct)) is not null)
                    accounts[l.PartyId] = account;
                else
                    Error($"{at}PartyText", $"Line {i + 1}: Please Select {accountCaption}");
                // frm_salinv (2026): a customer / supplier account (type 7, 8, 9) on a later line is cleared - it may only
                // be the first line's.
                if (i > 0 && account is { AccountType: 7 or 8 or 9 })
                    Error($"{at}PartyText", $"Line {i + 1}: {account.Name} is a customer / supplier account; it can only be on the first line.");
                var debit = VoucherCalculator.Round(l.Debit, Decimals);
                var credit = VoucherCalculator.Round(l.Credit, Decimals);
                if (!double.IsFinite(debit) || !double.IsFinite(credit) || debit < 0 || credit < 0 || debit > 1e12 || credit > 1e12)
                    Error($"{at}Debit", $"Line {i + 1}: enter a valid amount.");
                else if (debit == 0 && credit == 0)
                    Error($"{at}Debit", $"Line {i + 1}: Please Enter {debitCaption} Or {creditCaption}");
                else if (debit != 0 && credit != 0)
                    Error($"{at}Debit", $"Line {i + 1}: enter the {debitCaption.ToLowerInvariant()} or the {creditCaption.ToLowerInvariant()}, not both.");
                debits += debit;
                credits += credit;
                var extras = ExtraValues(l.Extras, at, $"Line {i + 1}: ");
                if (account is not null)
                    entries.Add((account, VoucherCalculator.Round(credit - debit, Decimals), extras));
            }
            if (type.MustBalance && lines.Count > 0 && Math.Abs(VoucherCalculator.Round(debits - credits, Decimals)) >= 0.005)
                Error("Lines", $"Debit Does Not Equal to Credit Amount (debit {debits.ToString("0.00", CultureInfo.InvariantCulture)}, credit {credits.ToString("0.00", CultureInfo.InvariantCulture)}).");
            // fcreditacc: the balancing account (opening balance), else the first row posts against the second row's account
            // and every other row against the first's (frm_salinv dgvcrflg / dgvdrflg).
            for (var i = 0; i < entries.Count; i++)
            {
                var (account, amount, extras) = entries[i];
                var other = type.BalancingAccount != 0 ? type.BalancingAccount
                    : i == 0 ? (entries.Count > 1 ? entries[1].Account.Id : 0)
                    : entries[0].Account.Id;
                writes.Add(new VoucherLineWrite
                {
                    Product = VoucherProductInfo.None, Description = "", Unit = new VoucherUnitOption(0, "", 1), TaxId = 0, Quantity = 0,
                    Amounts = new VoucherLineAmounts { Values = new Dictionary<string, double>(), Net = 0 },
                    Extras = extras, Party = account, AccountId = other, JournalAmount = amount
                });
            }
            // Bill-wise adjustment (frm_salinv dgv_salinv_CellEndEdit on fdebitamount / fcreditamount: Frm_billadjustment
            // flgchk 2 for an account of type 7, 8 or 9 with Update Finance ticked, kept in the row's faddition1 and written
            // by Insertfl_billadjust on that row with refformula "dr" / "cr"). Only the first line can hold such an account.
            // The desktop's save tests "voucherfdflg == 18 && voucherfdflg == 22", which is never true, so current builds
            // drop the bills; the web writes them, as earlier builds did (Journal 1 of 31-03-2026: a debit of 100000 is a
            // new reference of -100000).
            if (entries.Count > 0 && entries[0] is { Account.AccountType: 7 or 8 or 9 } first && first.Amount != 0
                && !type.FinanceOff && h.UpdateFinance)
                journalBill = new JournalBillLine(first.Account.Id, Math.Sign(first.Amount), Math.Abs(first.Amount));
        }
        else
        {
        var lines = input.Lines.Where(l => !l.IsBlank).ToList();        foreach (var l in lines.Where(l => l.ProductId == 0 && !string.IsNullOrWhiteSpace(l.ProductText)))
            l.ProductId = ResolveProduct(l.ProductText!, form.Products);
        if (lines.Count == 0)
            Error("Lines", "Add at least one product line.");
        var products = await vouchers.ProductsAsync(lines.Select(l => l.ProductId), ct);
        var interState = input.PlaceOfSupplyId != 0 && form.CompanyState != 0 && input.PlaceOfSupplyId != form.CompanyState;
        var userEntries = settings.Columns.Where(c => c.Visible && c.AmountColumn is not null
                && c.DbName is not ("fcgstper" or "fsgstper" or "figstper" or "fcessper"))
            .Select(c => c.DbName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // frm_salinv save loop ("enable Warehouse checking concept"): with Update Stock ticked, Maintain warehouse-wise stock
        // (fenablewarehousestock 1) needs each product line's warehouse - "Please select Warehouse" - and without it the
        // warehouse must be left empty - "Please unselect Warehouse". Not when suspending or on a resave.
        bool? warehouseWise = !suspend && !resave && input.UpdateStock ? await vouchers.InventorySettingAsync("fenablewarehousestock", ct) == 1 : null;
        var warehouseCaption = grid.FirstOrDefault(c => c.Role == GridRole.Warehouse) is { Caption.Length: > 0 } wc ? wc.Caption : "Warehouse";
        // Serial numbers (frm_salinv SNOT): Inventory Settings "Enable Serial No" with Update Stock ticked, not suspending.
        // A stock-in voucher types them (frm_Serialnotrack fstype 0), a stock-out voucher picks them from those in stock on
        // the line's product and warehouse (fstype 1).
        var serialTracking = await SerialTrackingAsync(type, ct);
        var serialMode = serialTracking && input.UpdateStock && !suspend;
        var stockIn = !type.StockOut;
        var serialKeys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);   // serial -> the line's error key
        var serialLabels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // serial -> "Line n: "
        var lineSerials = new Dictionary<VoucherLineInput, List<VoucherSerialWrite>>();
        var (lineLinks, linkColumnsToFill) = await LineLinksAsync(type, input, lines, stored, resave,
            l => (partyInBody ? l.PartyId : input.PartyId, costCenterInBody ? l.CostCenterId : input.CostCenterId, warehouseInBody ? l.WarehouseId : input.WarehouseId),
            Error, ct);
        newLinkColumns = linkColumnsToFill;

        for (var i = 0; i < lines.Count; i++)
        {
            var l = lines[i];
            var at = $"Lines[{input.Lines.IndexOf(l)}]";
            if (!products.TryGetValue(l.ProductId, out var product))
            {
                Error($"{at}.ProductText", $"Line {i + 1}: select a product from the list.");
                continue;
            }
            // Stock values for FIFO/LIFO products are not ported yet (GetandInsertTransactionFIFO/LIFOStockValue). Stock
            // Excess / Shortage value every method through the ledger routine, which is.
            if (product.ValuationMethod is 2 or 3 or 4 && !type.RateFromStockValue)
            {
                Error($"{at}.ProductText", $"Line {i + 1}: {product.Name} uses FIFO/LIFO valuation, which the web cannot save yet. Use the desktop app.");
                continue;
            }
            // Unit is mandatory on every line (no silent default unit); rate too, except on the Stock menu's vouchers.
            var unit = product.Units.FirstOrDefault(u => u.UnitId == l.UnitId);
            // A stored line without a unit (an imported one) is resaved in the product's base unit (fconv 1), as the desktop.
            if (unit is null && resave)
                unit = product.Units.FirstOrDefault(u => u.Conversion == 1) ?? product.Units.FirstOrDefault();
            if (unit is null)
            {
                Error($"{at}.UnitId", $"Line {i + 1}: select the unit of {product.Name}.");
                continue;
            }
            // "$" preloads are read again on save and replace what the line holds (frm_salinv save loop:
            // SettingvalueforRatesWithDollar with the row's account and cost center).
            var rateFromPreload = false;
            foreach (var pv in await PreloadValuesAsync(settings, product.Id, input.Date, partyInBody ? l.PartyId : input.PartyId,
                         costCenterInBody ? l.CostCenterId : input.CostCenterId, input.PriceBookId, ct))
            {
                if (!pv.Always)
                    continue;
                if (pv.Column.Equals("frate", StringComparison.OrdinalIgnoreCase))
                {
                    // No rate in Rate Master: the desktop empties the cell and saves the line at 0.
                    l.Rate = pv.Value ?? 0;
                    rateFromPreload = true;
                }
                else if (userEntries.Contains(pv.Column))
                    l.Entries[pv.Column] = pv.Value ?? 0;
            }
            if (l.Quantity == 0 || double.IsNaN(l.Quantity) || Math.Abs(l.Quantity) > 1e9)
                Error($"{at}.Quantity", $"Line {i + 1}: enter a quantity.");
            if (l.Quantity < 0)
                Error($"{at}.Quantity", $"Line {i + 1}: the quantity cannot be negative.");
            if (warehouseWise is { } wise && l.Quantity != 0)
            {
                var warehouse = warehouseInBody ? l.WarehouseId : input.WarehouseId;
                var word = wise ? "select" : "unselect";
                if (wise == (warehouse == 0))
                {
                    if (warehouseInBody)
                        Error($"{at}.WarehouseId", $"Line {i + 1}: Please {word} {warehouseCaption}");
                    else if (h.WarehouseMode is PlaceFieldMode.Normal or PlaceFieldMode.ReadOnly)
                        Error(nameof(input.WarehouseId), $"Please {word} Warehouse");
                    else
                        Error("Lines", $"Please {word} Warehouse (the box is hidden in Transaction Settings).");
                }
            }
            if (serialMode && l.Quantity > 0)
                lineSerials[l] = await LineSerialsAsync(l, product, $"{at}.SerialText", $"Line {i + 1}: ", warehouseInBody ? l.WarehouseId : input.WarehouseId);
            // A rate is needed only where Transaction Settings makes the Rate column Mandatory, a preloaded one too (Rate
            // Master has none for the line); never on the Stock menu's vouchers (Stock Excess / Shortage take it from the
            // stock value). (A resave keeps a line saved at 0.)
            if (l.Rate == 0 && rateMandatory && !resave)
                Error($"{at}.Rate", rateFromPreload
                    ? $"Line {i + 1}: enter the rate (Rate Master has no rate for {product.Name})."
                    : $"Line {i + 1}: enter the rate.");
            else if (double.IsNaN(l.Rate) || l.Rate < 0 || l.Rate > 1e12)
                Error($"{at}.Rate", $"Line {i + 1}: enter a valid rate.");
            var tax = form.Taxes.FirstOrDefault(t => t.Id == (l.TaxId == 0 ? product.TaxId : l.TaxId));
            if (l.TaxId != 0 && tax is null)
                Error($"{at}.TaxId", $"Line {i + 1}: select a valid tax.");

            // Entries the user may type (visible percentage/value columns) + the tax rates (LoadSGSTCGSTIGST).
            var entries = l.Entries.Where(e => userEntries.Contains(e.Key) && double.IsFinite(e.Value)).ToDictionary(e => e.Key, e => Math.Abs(e.Value));
            if (tax is not null)
            {
                if (interState) entries["figstper"] = tax.Igst;
                else { entries["fcgstper"] = tax.Cgst; entries["fsgstper"] = tax.Cgst; }  // the desktop reads CGST into both
                if (tax.Cess != 0) entries["fcessper"] = tax.Cess;
            }
            var amounts = VoucherCalculator.CalculateLine(settings, new VoucherLineEntry { Quantity = l.Quantity, Rate = l.Rate, Entries = entries }, Decimals);
            var description = string.IsNullOrWhiteSpace(l.Description) ? product.PrintName : l.Description.Trim();
            if (description.Length > 4000)
                Error($"{at}.Description", $"Line {i + 1}: description too long.");
            // Grid columns whose view is "Mandatory" (frm_salinv mandatorychk: "Please Give the Values in {column}"). Product,
            // unit and quantity are required anyway, the rate above; extra fields are checked with their values below.
            foreach (var col in grid.Where(c => c.Mandatory))
            {
                var empty = col.Role switch
                {
                    GridRole.Description => string.IsNullOrWhiteSpace(l.Description),
                    GridRole.Tax => tax is null,
                    GridRole.Entry => !l.Entries.ContainsKey(col.DbName),
                    GridRole.CostCenter => costCenterInBody && l.CostCenterId == 0,
                    GridRole.Warehouse => warehouseInBody && l.WarehouseId == 0,
                    _ => false
                };
                if (empty)
                    Error($"{at}.{(col.Role == GridRole.Entry ? $"Entries[{col.DbName}]" : col.Role.ToString() switch { "Tax" => "TaxId", "CostCenter" => "CostCenterId", "Warehouse" => "WarehouseId", var r => r })}",
                        $"Line {i + 1}: Please Give the Values in {col.Caption}");
            }
            writes.Add(new VoucherLineWrite
            {
                Product = product, Description = description, Unit = unit, TaxId = tax?.Id ?? 0, Quantity = l.Quantity, Amounts = amounts,
                // The grid's extra columns (fextra2..15; fextra1 is the description).
                Extras = ExtraValues(l.Extras ?? [], at + ".", $"Line {i + 1}: "),
                // The line's own accounts where the settings put them in the body; otherwise the header's.
                Party = partyInBody ? lineParties.GetValueOrDefault(l.PartyId) : null,
                AccountId = accountInBody ? l.AccountId : null,
                CostCenterId = costCenterInBody ? l.CostCenterId : null,
                WarehouseId = warehouseInBody ? l.WarehouseId : null,
                LineIndex = input.Lines.IndexOf(l),
                Serials = lineSerials.GetValueOrDefault(l) ?? [],
                Links = lineLinks.GetValueOrDefault(l) ?? new Dictionary<int, int>()
            });
        }

        // frm_Serialnotrack fstype 0 / the save's CheckDuplicateSNOTrack: a serial another voucher has already stocked in.
        if (serialMode && stockIn && serialKeys.Count > 0)
            foreach (var taken in await vouchers.SerialsStockedAsync(serialKeys.Keys.ToList(), input.Id, ct))
                Error(serialKeys[taken], $"{serialLabels[taken]}Duplicate Found: serial number {taken} is already in stock (entered on another voucher).");
        // A stock-in voucher whose serials were issued since (frm_salinv "Serial Number Issued Please check", "Serial No
        // Issued Cannot Be Suspended"): those serials stay on it, on their product.
        if (serialTracking && stockIn && isEdit && await vouchers.IssuedSerialsAsync(input.Id, ct) is { Count: > 0 } issued)
        {
            if (suspend)
                return Fail(Result.Conflict($"Serial No Issued Cannot Be Suspended: {string.Join(", ", issued.Take(5).Select(s => s.No))} already issued by other vouchers."));
            static string Key(int product, string no) => $"{product}|{no.ToUpperInvariant()}";
            var kept = writes.SelectMany(w => w.Serials.Select(s => Key(w.Product.Id, s.No))).ToHashSet();
            if (issued.FirstOrDefault(s => !kept.Contains(Key(s.ProductId, s.No))) is { } missing)
                Error("Lines", $"Serial Number Issued Please check: {missing.No} has been issued by another voucher, so it must stay on this voucher with its product (and Update Stock ticked).");
        }

        // One line's serial numbers, checked as frm_Serialnotrack's OK button and the save loop check them.
        async Task<List<VoucherSerialWrite>> LineSerialsAsync(VoucherLineInput l, VoucherProductInfo product, string key, string label, int warehouse)
        {
            var serials = VoucherSerials.Parse(l.SerialText);
            var qty = l.Quantity;
            // "Please Enter Serial Number"
            if (serials.Count == 0)
            {
                Error(key, $"{label}Please Enter Serial Number");
                return [];
            }
            // The window has one row per unit.
            if (qty != Math.Floor(qty))
            {
                Error(key, $"{label}the quantity must be a whole number to enter serial numbers.");
                return [];
            }
            // Stock in: every row filled ("Empty row found"); stock out: up to the quantity.
            if (stockIn ? serials.Count != qty : serials.Count > qty)
            {
                Error(key, stockIn
                    ? $"{label}enter {qty.ToString(CultureInfo.InvariantCulture)} serial numbers, one for each unit ({serials.Count} entered)."
                    : $"{label}choose at most {qty.ToString(CultureInfo.InvariantCulture)} serial numbers ({serials.Count} chosen).");
                return [];
            }
            foreach (var s in serials)
            {
                if (VoucherSerials.HasSpecialCharacters(s.No) || VoucherSerials.HasSpecialCharacters(s.Alias))
                {
                    Error(key, $"{label}The string contains special characters (; ' ,): {s.No}");
                    return [];
                }
                if (s.No.Length > VoucherSerials.MaxLength || s.Alias.Length > VoucherSerials.MaxLength)
                {
                    Error(key, $"{label}a serial or alias number is longer than {VoucherSerials.MaxLength} characters.");
                    return [];
                }
                // "Duplicate data found in Serial Number column: X already inserted" (on this voucher, any line).
                if (!serialKeys.TryAdd(s.No, key))
                {
                    Error(key, $"{label}Duplicate data found in Serial Number column: {s.No} already inserted");
                    return [];
                }
                serialLabels[s.No] = label;
            }
            if (stockIn)
                return serials.Select(s => new VoucherSerialWrite(s.No, s.Alias, null)).ToList();
            // Stock out: each one in stock on the line's product and warehouse ("this serial number is not found").
            var inStock = (await vouchers.SerialsInStockAsync(product.Id, warehouse, input.Id, ct))
                .GroupBy(s => s.No, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            var picked = new List<VoucherSerialWrite>();
            foreach (var s in serials)
            {
                if (!inStock.TryGetValue(s.No, out var source))
                {
                    Error(key, $"{label}this serial number is not found: {s.No} is not in stock for {product.Name} on this warehouse.");
                    return [];
                }
                picked.Add(new VoucherSerialWrite(source.No, source.Alias, source));
            }
            return picked;
        }
        }

        // ---- footer inputs (GetCustomizationForFooter / btn_save_Click footer validation / FooterCalculation)
        var footer = new List<VoucherFooterWrite>();
        foreach (var f in settings.FooterInputs.Where(f => f.Label.Length > 0))
        {
            var key = $"Footer[{f.Slot}]";
            var account = f.AddToNet && f.AccountPosting == 0 ? input.AccountId : f.AccountPosting;
            // The TCS / overall discount / overall freight boxes (input12-14) are saved, checked and posted like the others;
            // only their amount is worked out differently (VoucherCalculator.FooterValue).
            // Hidden and read-only boxes cannot be typed in: they keep what the voucher had (the desktop reloads them).
            string? raw;
            if (!f.Visible || f.ReadOnly)
                raw = stored is not null && stored.Input.Footer.TryGetValue(f.Slot, out var kept) ? kept : null;
            else
                raw = input.Footer.TryGetValue(f.Slot, out var typed) ? typed : null;
            raw = raw?.Trim().Replace(",", "") ?? "";
            var value = 0d;
            if (raw.Length > 0 && !(double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value) && Math.Abs(value) < 1e12))
            {
                Error(key, $"{f.Label}: enter a number.");
                continue;
            }
            value = VoucherCalculator.Round(value, Decimals);
            input.Footer[f.Slot] = value == 0 ? "" : value.ToString(CultureInfo.InvariantCulture);
            if (f.Mandatory && value == 0)
                Error(key, $"Enter {f.Label}");
            // account: faccountpostingN; an add-to-net amount without one posts to the voucher's account (cmb_sales_ac).
            footer.Add(new VoucherFooterWrite(f.Slot, value, VoucherCalculator.FooterValue(f, value, writes.Select(w => w.Amounts).ToList(), Decimals), account, f.AddToNet));
        }

        if (!double.IsFinite(input.RoundOff) || Math.Abs(input.RoundOff) >= 100)
            Error(nameof(input.RoundOff), "Round off must be less than 100.");

        if (errors.Count > 0)
            return Fail(Result.Invalid(errors));

        // ---- stock (frm_salinv btn_save_Click → StockCheck), the same for Save (insert) and Update (edit): fdisablestockcheck
        // = 1 runs the check; the "alownegativestock" right blocks with an OK message, otherwise each product asks "you want
        // to continue" - No goes back to the line's quantity, Yes to the next product, and all Yes saves. Not when suspending
        // or on a resave (continrflg 1). An edit leaves its own stored rows out (UpdateProductQtyChk: fvoucherno not in vno).
        if (!suspend && !resave && probe is not { ChecksOnly: true } && input.UpdateStock && type.StockOut && await StockCheckEnabledAsync(ct))
        {
            var shortages = await StockShortagesAsync(type, year, isEdit ? input.Number : null, input, writes, ct);
            if (probe is not null)
            {
                probe.Shortages.AddRange(shortages);
                return Fail(Result.Conflict("Stock check only: nothing saved."));
            }
            if (shortages.FirstOrDefault() is { } first)
            {
                if (rights.AllowNegativeStockRight)
                    return Fail(Result.Invalid("Lines", first.Message));
                // The Yes of the form's dialogs (or of the warning shown without script) covers every product.
                if (!input.ConfirmNegativeStock)
                    return Fail(Result.Invalid(ConfirmField, first.Message + " Do you want to continue?"));
            }
        }
        // A stock check run never goes on to write.
        if (probe is { ChecksOnly: false })
            return Fail(Result.Conflict("Stock check only: nothing saved."));

        // ---- bill-wise adjustment (frm_billadjust): only on saved, not suspended, vouchers that post to accounts, for a
        // customer / supplier party (frm_salinv: chk_update_finance ticked and the party's type 7, 8 or 9).
        // chk_update_finance is ticked only by fupdatefinance "1". A party chosen per line has no bill-wise adjustment
        // (frm_salinv opens frm_billadjust only for the header customer: custmerflag 0).
        var updateFinance = !type.StockOnly && !type.FinanceOff && h.UpdateFinance;
        // (Receipts / payments keep their own bill rule: always a reference for the party.)
        // Journal kind: the first line's customer / supplier account, on its own side (see the lines above).
        var billWise = journal ? journalBill is not null
            : type.Kind == VoucherKind.CashBank || (updateFinance && !partyInBody && party is { AccountType: 7 or 8 or 9 });
        var (billParty, billSide) = journalBill is { } jb ? (jb.AccountId, jb.Side) : (input.PartyId, type.Sign);
        var billPartyLabel = journal ? "account" : type.PartyLabel.ToLowerInvariant();
        var adjustments = new List<(long BillNo, double Amount, DateTime DueDate)>();
        // Every open bill is posted with its number; only those with an amount are adjustments.
        var requested = suspend || !billWise ? [] : input.Adjustments.Where(a => a.Amount != 0).ToList();
        if (requested.Count > 0)
        {
            var open = (await OpenBillsAsync(billParty, billSide, input.Id, ct)).ToDictionary(b => b.BillNo);
            foreach (var a in requested)
            {
                var amount = VoucherCalculator.Round(a.Amount, Decimals);
                if (!open.TryGetValue(a.BillNo, out var bill))
                    return Fail(Result.Invalid("Adjustments", $"Bill {a.BillNo} is not an open bill of this {billPartyLabel}."));
                if (!double.IsFinite(amount) || amount <= 0 || amount > Math.Abs(bill.Balance) + 0.005)
                    return Fail(Result.Invalid("Adjustments", $"Invalid Bill Adjustment: {bill.Voucher} has {Math.Abs(bill.Balance).ToString("0.00", CultureInfo.InvariantCulture)} pending."));
                if (adjustments.Any(x => x.BillNo == a.BillNo))
                    return Fail(Result.Invalid("Adjustments", $"{bill.Voucher} is adjusted twice."));
                adjustments.Add((a.BillNo, amount, bill.DueDate));
            }
        }

        // frm_salinv save: froundoff 1 rounds the net whatever the voucher (the box is hidden on stock and cash vouchers, the
        // rounding is not). A journal's net is 0, so there is nothing to round.
        var autoRoundOff = settings.Value("froundoffauto") == "1" && !journal;
        var footerToNet = footer.Where(f => f.AddToNet).Sum(f => f.Value);
        var totals = VoucherCalculator.Totals(settings, writes.Select(w => w.Amounts).ToList(), footerToNet, autoRoundOff, Decimals, autoRoundOff ? 0 : input.RoundOff);
        // Resave of a bill others have adjusted (frm_salinv BillWiseValidation): it may not drop below what they adjusted.
        // The amount the bills split: the net, or the journal line's debit / credit.
        var billAmount = journalBill?.Amount ?? totals.Net;
        if (resave && billWise && !suspend && await vouchers.AdjustedAmountAsync(type, input.Id, ct) is var adjusted and > 0.005
            && billAmount + 0.005 < adjusted)
            return Fail(Result.Conflict($"This Bill Amount Is Adjusted, Not Less than {adjusted.ToString("0.00", CultureInfo.InvariantCulture)}"));
        // Frm_billadjustment: "Adjusted Amount Is Not Equal To Bill Amount" - what is not adjusted is the new reference /
        // on account part, so only more than the amount is refused.
        if (adjustments.Sum(a => a.Amount) > billAmount + 0.005)
            return Fail(Result.Invalid("Adjustments", $"Adjusted amount {adjustments.Sum(a => a.Amount).ToString("0.00", CultureInfo.InvariantCulture)} is more than the {(journal ? "line's" : "net")} amount {billAmount.ToString("0.00", CultureInfo.InvariantCulture)}."));
        // A check run (before the e-way bill / e-invoice question) stops here: every check passed.
        if (probe is not null)
        {
            probe.Passed = true;
            return Fail(Result.Conflict("Checks only: nothing saved."));
        }
        int.TryParse(settings.Value("froundoffaccpost"), out var roundOffAccount);
        var me = await users.GetAsync(user.UserId, ct);
        var write = new VoucherWrite
        {
            Type = type, FinancialYearId = year, Header = input, Party = party!, Lines = writes, Totals = totals,
            Taxable = writes.Sum(w => w.Amounts["ftaxableval"]), Suspended = suspend,
            // Stock vouchers, orders, notes and quotations never post to accounts (chk_update_finance cleared).
            UpdateFinance = updateFinance, BillWise = billWise,
            RoundOffAccountId = roundOffAccount != 0 ? roundOffAccount : input.AccountId,
            StockValueColumn = settings.Value("fstockvalue"), Adjustments = adjustments,
            RemainderRefType = type.RemainderChoice && input.RemainderOnAccount ? 2 : 1, JournalBill = journalBill, NewLinkColumns = newLinkColumns,
            CustomFields = settings.CustomFields, Footer = footer, AttachmentChanges = attachmentChanges, UserId = user.UserId, RoleId = me?.RoleId ?? 0,
            Now = clock.GetLocalNow().DateTime, ComputerName = "Manishee Web"
        };
        var saved = await vouchers.SaveAsync(write, ct);
        return saved.Outcome switch
        {
            VoucherSaveOutcome.Saved => Result<VoucherSaveResult>.Ok(saved),
            VoucherSaveOutcome.DuplicateNumber => Fail(Result.Invalid(nameof(input.Number), $"Already Bill No Exists: {saved.Number}")),
            VoucherSaveOutcome.NoNumber => Fail(Result.Invalid(nameof(input.Number), $"Enter the {type.NumberLabel}: no starting number is set for this voucher in FinancialYear Setting.")),
            // Another voucher stocked in / issued the serial between the checks and the save (the desktop's "Duplicate Found").
            VoucherSaveOutcome.SerialTaken => Fail(Result.Invalid("Lines", $"Duplicate Found: serial number {saved.Serial} was just stocked in or issued by another voucher. Check the serial numbers and save again.")),
            _ => Fail(Result.NotFound($"{type.Title} not found. It may have been deleted."))
        };
    }

    public async Task<bool> SerialTrackingAsync(VoucherDefinition type, CancellationToken ct = default) =>
        type.Kind == VoucherKind.Inventory && !type.StockOff && await vouchers.InventorySettingAsync("fenableserialno", ct) == 1;

    public async Task<IReadOnlyList<SerialInStock>> SerialsInStockAsync(VoucherDefinition type, int productId, int warehouseId, int voucherId, CancellationToken ct = default)
    {
        var rights = Rights(type);
        if (!(rights.Add || rights.Edit) || productId <= 0 || !await SerialTrackingAsync(type, ct))
            return [];
        return await vouchers.SerialsInStockAsync(productId, Math.Max(warehouseId, 0), Math.Max(voucherId, 0), ct);
    }

    public async Task<IReadOnlyList<VoucherLinkTab>> LinkTabsAsync(VoucherDefinition type, CancellationToken ct = default)
    {
        var into = VoucherLinkFlows.Into(type);
        if (into.Count == 0)
            return [];
        var settings = await supplyChain.AllAsync(ct);
        var tabs = into.Where(f => settings.TryGetValue(f.Id, out var s) && s.Enable).Select(f => new VoucherLinkTab(f, settings[f.Id])).ToList();
        // frm_salinv btn_link (voucherfdflg 1): with Material Receipt Note into Purchase Bill enabled, a bill links to receipt
        // notes only (fromindex 601 replaces 501).
        if (tabs.Any(t => t.Flow.Id == 6))
            tabs.RemoveAll(t => t.Flow.Id == 4);
        return tabs;
    }

    public async Task<Result<IReadOnlyList<PendingLink>>> PendingLinksAsync(VoucherDefinition type, VoucherLinkQuery query, CancellationToken ct = default)
    {
        var rights = Rights(type);
        if (query.VoucherId > 0 ? !rights.Edit : !rights.Add)
            return Result<IReadOnlyList<PendingLink>>.From(Result.Forbidden($"You don't have rights to link this {type.Title}."));
        var tab = (await LinkTabsAsync(type, ct)).FirstOrDefault(t => t.Flow.Id == query.Flow);
        if (tab is null)
            return Result<IReadOnlyList<PendingLink>>.From(Result.NotFound("This link is not enabled in Admin › Supply Chain Settings."));
        var s = tab.Setting;
        // btn_link compares cmb_customer / the row's fprodid; with nothing chosen the desktop finds nothing - say why instead.
        if (s.CustomerOnly && query.PartyId <= 0)
            return Result<IReadOnlyList<PendingLink>>.From(Result.Conflict($"Select the {type.PartyLabel.ToLowerInvariant()} first: this link lists only the {type.PartyLabel.ToLowerInvariant()}'s {tab.Flow.Source.Title.ToLowerInvariant()}s (Supply Chain Settings: Customer Only)."));
        // Product Only compares the line's product: a line still empty (or the Link button) brings the source line's own
        // product in, so every product is listed then.
        var filter = LinkFilter(s, query.PartyId, query.CostCenterId, query.WarehouseId, query.ProductId) with
        {
            ProductId = s.ProductOnly && query.ProductId > 0 ? query.ProductId : null
        };
        var pending = await vouchers.PendingLinksAsync(tab.Flow, Math.Max(query.VoucherId, 0), null, ct);
        return Result<IReadOnlyList<PendingLink>>.Ok(pending.Where(filter.Matches).ToList());
    }

    /// <summary>
    /// The save's supply chain links (frm_salinv: the flink cells written by Insertfl_data, "Link Validation" →
    /// GetToleranceFunc). Each line keeps only the link columns of this voucher type:
    /// <list type="bullet">
    /// <item>its own link id as a source (Sales Quotation, Sales Order, Delivery Note, Purchase Order, Good Received Note): kept
    /// when the stored voucher had it (once), else 0 so the save gives it a new one;</item>
    /// <item>the id of the source line it is linked to: that line must exist; for an enabled flow it must match the "... only"
    /// rules, and with "Link Cannot be Exceed the Value" the voucher's lines on it may take no more than is pending plus the
    /// tolerance. "Mandatory" needs every line linked.</item>
    /// </list>
    /// Returns the checked links per line and the columns to give new link ids in.
    /// </summary>
    private async Task<(Dictionary<VoucherLineInput, Dictionary<int, int>> Links, IReadOnlyList<int> NewColumns)> LineLinksAsync(
        VoucherDefinition type, VoucherInput input, List<VoucherLineInput> lines, StoredVoucherInput? stored, bool resave,
        Func<VoucherLineInput, (int Party, int CostCenter, int Warehouse)> places, Action<string, string> error, CancellationToken ct)
    {
        var columns = VoucherLinkFlows.Columns(type);
        // A link to a source line without a link id yet comes as its fbid negated (into this voucher's flows only).
        var intoColumns = VoucherLinkFlows.Into(type).Select(f => f.Column).ToHashSet();
        var result = lines.ToDictionary(l => l, l => (l.Links ?? [])
            .Where(kv => columns.Contains(kv.Key) && (kv.Value > 0 || kv.Value < 0 && intoColumns.Contains(kv.Key))).ToDictionary(kv => kv.Key, kv => kv.Value));
        if (columns.Count == 0)
            return (result, []);
        var settings = await supplyChain.AllAsync(ct);
        var newColumns = VoucherLinkFlows.From(type).Where(f => settings.TryGetValue(f.Id, out var s) && s.Enable).Select(f => f.Column).Distinct().ToList();
        // What the stored voucher's lines held, by column.
        var storedLinks = columns.ToDictionary(c => c, c => (stored?.Input.Lines ?? []).Select(x => x.Links.GetValueOrDefault(c)).Where(v => v != 0).ToHashSet());
        string Key(VoucherLineInput l) => $"Lines[{input.Lines.IndexOf(l)}].ProductText";
        string Label(VoucherLineInput l) => $"Line {lines.IndexOf(l) + 1}: ";

        // As the source: the voucher's own ids, each once (a copied id would be shared by two lines).
        foreach (var c in VoucherLinkFlows.From(type).Select(f => f.Column).Distinct())
        {
            var seen = new HashSet<int>();
            foreach (var links in result.Values)
                if (links.TryGetValue(c, out var v) && (!storedLinks[c].Contains(v) || !seen.Add(v)))
                    links.Remove(c);
        }

        // As the target: lines linked to another voucher's lines.
        var into = VoucherLinkFlows.Into(type);
        if (into.Count == 0)
            return (result, newColumns);
        var tabs = await LinkTabsAsync(type, ct);
        foreach (var l in lines.Where(l => into.Count(f => result[l].ContainsKey(f.Column)) > 1))
            error(Key(l), $"{Label(l)}it is linked to both a {string.Join(" and a ", into.Where(f => result[l].ContainsKey(f.Column)).Select(f => f.Source.Title))}; keep one link.");
        foreach (var flow in into)
        {
            var linked = lines.Where(l => result[l].ContainsKey(flow.Column)).ToList();
            if (linked.Count == 0)
                continue;
            // A source line keyed by its fbid that has been given a link id since (another voucher linked to it): use that id.
            var bids = linked.Select(l => result[l][flow.Column]).Where(v => v < 0).Select(v => -v).Distinct().ToList();
            if (bids.Count > 0)
            {
                var now = await vouchers.SourceLinkIdsAsync(flow, bids, ct);
                foreach (var l in linked)
                    if (result[l][flow.Column] is < 0 and var key && now.GetValueOrDefault(-key) is > 0 and var id)
                        result[l][flow.Column] = id;
            }
            var ids = linked.Select(l => result[l][flow.Column]).Distinct().ToList();
            var existing = await vouchers.SourceLinksAsync(flow, ids, ct);
            foreach (var l in linked.Where(l => !existing.Contains(result[l][flow.Column]) && !storedLinks[flow.Column].Contains(result[l][flow.Column])))
                error(Key(l), $"{Label(l)}the {flow.Source.Title} line it was linked to no longer exists. Link it again or remove the link.");
            // A resave keeps the links as stored; a flow switched off is not checked (btn_save: fedit1 = 0).
            if (resave || tabs.FirstOrDefault(t => t.Flow.Id == flow.Id) is not { } tab)
                continue;
            var s = tab.Setting;
            var pending = (await vouchers.PendingLinksAsync(flow, Math.Max(input.Id, 0), ids, ct)).ToDictionary(p => p.Link);
            foreach (var group in linked.GroupBy(l => result[l][flow.Column]))
            {
                pending.TryGetValue(group.Key, out var p);
                foreach (var l in group)
                {
                    var (party, costCenter, warehouse) = places(l);
                    if (p is null || LinkFilter(s, party, costCenter, warehouse, l.ProductId).Matches(p))
                        continue;
                    var what = s.CustomerOnly && p.PartyId != party ? type.PartyLabel.ToLowerInvariant()
                        : s.CostCenterOnly && p.CostCenterId != costCenter ? "cost center"
                        : s.WarehouseOnly && p.WarehouseId != warehouse ? "warehouse" : "product";
                    error(Key(l), $"{Label(l)}{p.Status} is for another {what} (Supply Chain Settings: {char.ToUpperInvariant(what[0])}{what[1..]} Only).");
                }
                // "Exceed the Quantity Value": what this voucher's lines take of the link against what is pending.
                var taken = group.Sum(l => Math.Abs(l.Quantity));
                var open = p?.Quantity ?? 0;
                if (s.LinkCannotExceed && taken > open + tab.Tolerance + 1e-9)
                    error(Key(group.Last()), $"{Label(group.Last())}Exceed the Quantity Value: {(p?.Status is { Length: > 0 } st ? st : $"the {flow.Source.Title} line")} has {open.ToString("0.##", CultureInfo.InvariantCulture)} pending{(tab.Tolerance > 0 ? $" (tolerance {tab.Tolerance.ToString("0.##", CultureInfo.InvariantCulture)})" : "")}, the lines take {taken.ToString("0.##", CultureInfo.InvariantCulture)}.");
            }
        }
        // Mandatory: every product line linked through one of the enabled flows.
        if (!resave && tabs.Where(t => t.Setting.Mandatory).ToList() is { Count: > 0 } mandatory)
            foreach (var l in lines.Where(l => !tabs.Any(t => result[l].ContainsKey(t.Flow.Column))))
                error(Key(l), $"{Label(l)}link it to a {string.Join(" or a ", mandatory.Select(t => t.Flow.Source.Title))} (Supply Chain Settings: Mandatory).");
        return (result, newColumns);
    }

    /// <summary>The flow's "... only" rules with the values they compare (btn_link: " and Max(cte.fdebitacc) = customer" ...).</summary>
    private static VoucherLinkFilter LinkFilter(Manishee.Domain.Settings.SupplyChainSetting s, int party, int costCenter, int warehouse, int product) =>
        new(s.CustomerOnly ? party : null, s.CostCenterOnly ? costCenter : null, s.WarehouseOnly ? warehouse : null, s.ProductOnly ? product : null);

    /// <summary>
    /// Columns whose links lock this voucher (frm_salinv save / delete with loadingflag 1 → CheckDocumentLinkEdit): its flows
    /// to other vouchers that are enabled with "Document Cannot be edited after link is enable".
    /// </summary>
    private async Task<IReadOnlyList<int>> LockedLinkColumnsAsync(VoucherDefinition type, CancellationToken ct)
    {
        var from = VoucherLinkFlows.From(type);
        if (from.Count == 0)
            return [];
        var settings = await supplyChain.AllAsync(ct);
        return from.Where(f => settings.TryGetValue(f.Id, out var s) && s.Enable && s.DocumentLocked).Select(f => f.Column).Distinct().ToList();
    }

    public async Task<Result> DeleteAsync(VoucherDefinition type, int id, CancellationToken ct = default)
    {
        if (!Rights(type).Delete)
            return Result.Forbidden($"You don't have rights to delete this {type.Title}.");
        var stored = id > 0 ? await vouchers.LoadAsync(type, id, ct) : null;
        if (stored is null)
            return Result.NotFound($"{type.Title} not found. It may have already been deleted.");
        var (linked, adjustedBy) = await vouchers.GuardsAsync(type, id, await LockedLinkColumnsAsync(type, ct), ct);
        if (linked)
            return Result.Conflict("Not allowed to delete: other documents are linked to this voucher (Supply Chain Settings: Document Cannot be edited after link is enable).");
        if (adjustedBy is not null)
            return Result.Conflict($"This Bill No already adjusted with {adjustedBy}.");
        // btn_delete_Click (inventorysign "+"): a stock-in voucher whose serial numbers were issued stays ("Serial No Issued").
        if (type.Kind == VoucherKind.Inventory && !type.StockOut && await vouchers.IssuedSerialsAsync(id, ct) is { Count: > 0 } issued)
            return Result.Conflict($"Serial No Issued: {string.Join(", ", issued.Take(5).Select(s => s.No))} already issued by other vouchers, so this voucher cannot be deleted.");
        var me = await users.GetAsync(user.UserId, ct);
        return await vouchers.DeleteAsync(type, id, user.UserId, me?.RoleId ?? 0, clock.GetLocalNow().DateTime, ct)
            ? Result.Ok()
            : Result.NotFound($"{type.Title} not found.");
    }

    /// <summary>Settings the web save does not handle yet; the desktop must be used for such companies.</summary>
    /// <remarks>
    /// Footer inputs, the TCS / overall discount / overall freight boxes among them, work on product and cash vouchers. On
    /// journal, contra and opening balance vouchers the desktop has no net to add them to (each line posts its own amount)
    /// and its footer rows would not balance, so the web does not save footers there.
    /// </remarks>
    private static string? Unsupported(VoucherDefinition type, VoucherSettings settings)
    {
        if (type.Kind == VoucherKind.Journal && settings.FooterInputs.FirstOrDefault(f => f.Visible) is { } f)
            return $"This voucher has the footer box \"{f.Label}\" in Transaction Settings; footer charges do not apply to {type.Title} vouchers (their lines post their own amounts). Hide it in Transaction Settings to save on the web.";
        return null;
    }

    private async Task<bool> StockCheckEnabledAsync(CancellationToken ct) => await vouchers.InventorySettingAsync("fdisablestockcheck", ct) == 1;

    /// <summary>
    /// UpdateProductQtyChk per product and warehouse (a line's own warehouse when the settings put it in the body), in line
    /// order: the stock up to the voucher date without this voucher's own rows, against what all its lines take (in the
    /// base unit, as fpostqty is stored).
    /// </summary>
    private async Task<List<StockShortage>> StockShortagesAsync(VoucherDefinition type, int year, string? number, VoucherInput input,
        IReadOnlyList<VoucherLineWrite> writes, CancellationToken ct)
    {
        var shortages = new List<StockShortage>();
        foreach (var group in writes.Where(w => w.Product.Id > 0).GroupBy(w => (w.Product.Id, Warehouse: w.WarehouseId ?? input.WarehouseId)))
        {
            var needed = group.Sum(w => w.Quantity * w.Unit.Conversion);
            var available = await vouchers.AvailableStockAsync(type, year, number, group.Key.Id, input.Date, group.Key.Warehouse, ct);
            if (needed <= available + 1e-9)
                continue;
            var name = group.First().Product.Name;
            shortages.Add(new StockShortage(group.First().LineIndex, group.Key.Id, name, available,
                $"You do not have enough stock for {name}. You have {available.ToString("0.##", CultureInfo.InvariantCulture)} stock left."));
        }
        return shortages;
    }

    /// <summary>frm_salinv's lab_invoice_date caption: "Invoice Date", "Bill Date", "Return Date", ...</summary>
    private static string DateLabel(VoucherDefinition type) =>
        type.NumberLabel.EndsWith(" No", StringComparison.Ordinal) ? type.NumberLabel[..^3] + " Date" : "Date";

    private static int Group(VoucherSettings s, string key) => int.TryParse(s.Value(key), out var g) ? g : 0;

    /// <summary>The party box text ("Name (Code)", a name or a code) within the allowed group.</summary>
    private static int ResolveParty(string text, IReadOnlyList<Manishee.Domain.Masters.MasterOption> list, IReadOnlyList<int> allowed)
    {
        var id = Manishee.Domain.Masters.MasterText.Resolve(text, list.Where(p => allowed.Contains(p.Id)).ToList());
        return id;
    }

    /// <summary>The product box text ("Name (Code)", a name or a code).</summary>
    private static int ResolveProduct(string text, IReadOnlyList<ProductOption> products) =>
        Manishee.Domain.Masters.MasterText.Resolve(text, products.Select(p => p.Option).ToList());

    [GeneratedRegex(@"^[A-Za-z0-9/\-\.]{1,50}$")]
    private static partial Regex NumberPattern();
}
