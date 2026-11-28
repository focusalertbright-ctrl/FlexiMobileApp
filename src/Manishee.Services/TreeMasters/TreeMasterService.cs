using Manishee.Data.Common;
using Manishee.Data.TreeMasters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.Security;
using Microsoft.Data.SqlClient;

namespace Manishee.Services.TreeMasters;

/// <summary>What the tree browser page shows (frm_accountsearch).</summary>
public sealed class TreeBrowse
{
    public required IReadOnlyList<TreeNodeItem> Groups { get; init; }
    public required TreeNodeItem? CurrentGroup { get; init; }
    public required IReadOnlyList<TreeNodeItem> Path { get; init; }
    public required IReadOnlyList<TreeNodeItem> Items { get; init; }
    public bool IsSearch { get; init; }

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = TreeMasterService.PageSize;

    /// <summary>All matching rows (Items is one page of them).</summary>
    public int Total { get; init; }
    public int PageCount => Math.Max(1, (Total + PageSize - 1) / PageSize);
}

/// <summary>The settings of one row (frm_accountproperties): Sort Group By (groups only) and Inactive.</summary>
public sealed record TreeProperties(int Id, string Name, bool IsGroup, int ParentId, string SortGroup, bool Inactive);

public interface ITreeMasterService
{
    Task<TreeMasterSettings> GetSettingsAsync(TreeMasterDefinition def, CancellationToken ct = default);

    Task<TreeBrowse> BrowseAsync(TreeMasterDefinition def, int? groupId, string? search, MasterSearchField field, int page = 1, CancellationToken ct = default);

    /// <summary>One page of <paramref name="pageSize"/> rows (one of <see cref="TreeMasterService.PageSizes"/>, otherwise the default).</summary>
    Task<TreeBrowse> BrowseAsync(TreeMasterDefinition def, int? groupId, string? search, MasterSearchField field, int page, int pageSize, CancellationToken ct = default);
    Task<Result<TreeMasterRecord>> GetAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);

    /// <summary>Each group's account type, by group id (frm_account_master.LoadDefault: a new account takes its group's).</summary>
    Task<IReadOnlyDictionary<int, int>> GroupAccountTypesAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>frm_accountproperties ("Account Settings"): a row's sort-group setting and inactive switch.</summary>
    Task<Result<TreeProperties>> GetPropertiesAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);

    /// <summary>Saves the settings; a group's inactive switch covers everything below it, and its sort applies at once.</summary>
    Task<Result> SavePropertiesAsync(TreeMasterDefinition def, int id, string? sortGroup, bool inactive, CancellationToken ct = default);

    /// <summary>
    /// frm_accountsearch Move: records, or one group with its subtree, to the end of another group (rows count moved).
    /// Needs the master's "move" right; refuses mixing groups and records, several groups, moving a group into its own
    /// subtree, and balance-sheet / income-expense mismatches.
    /// </summary>
    Task<Result<int>> MoveAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, int targetGroupId, CancellationToken ct = default);

    /// <summary>Groups a record/group may be placed under (active groups, excluding the item's own subtree).</summary>
    Task<IReadOnlyList<TreeNodeItem>> ParentChoicesAsync(TreeMasterDefinition def, int editingId, CancellationToken ct = default);

    Task<IReadOnlyList<LookupItem>> ComboOptionsAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default);
    Task<byte[]?> GetImageAsync(TreeMasterDefinition def, int id, int slot, CancellationToken ct = default);

    // Product side tables, for the edit form
    Task<UnitConversion?> GetUnitConversionAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default);
    Task<EffectiveRates> GetEffectiveRatesAsync(TreeMasterDefinition def, int productId, int priceBookId, DateTime date, CancellationToken ct = default);
    Task<int> LastPriceBookAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default);
    Task<DateTime?> LastRateDateAsync(TreeMasterDefinition def, int productId, int priceBookId, CancellationToken ct = default);

    Task<Result<int>> CreateAsync(TreeMasterDefinition def, TreeMasterInput input, IReadOnlyList<ImageChange> images, CancellationToken ct = default);
    Task<Result> UpdateAsync(TreeMasterDefinition def, TreeMasterInput input, IReadOnlyList<ImageChange> images, CancellationToken ct = default);

    /// <summary>Number of rows a delete would remove (1, or the whole subtree for a group).</summary>
    Task<int> DeleteCountAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);
    Task<Result> DeleteAsync(TreeMasterDefinition def, int id, CancellationToken ct = default);
}

/// <summary>
/// Rules from frm_costcenter_master.btn_save_Click and frm_accountsearch (btn_delete / btn_delgrp),
/// shared by every account-style master.
/// </summary>
public sealed class TreeMasterService(ITreeMasterRepository repository, ILookupRepository lookups, ICurrentUser user, TimeProvider clock)
    : ITreeMasterService
{
    public const int MaxImageBytes = 2 * 1024 * 1024;

    /// <summary>Default rows per page in the tree browser (Sundry Debtors alone holds thousands of accounts).</summary>
    public const int PageSize = 20;

    /// <summary>Rows-per-page choices offered under the list.</summary>
    public static readonly IReadOnlyList<int> PageSizes = [20, 50, 100];
    private const int SqlPrimaryKeyViolation = 2627;
    private const int SqlForeignKeyViolation = 547;

    /// <summary>Main-tab field → settings key ("fmobile" for fmobileView).</summary>
    private static readonly (string SettingsKey, string Field)[] FieldSettings =
    [
        ("fCode", nameof(TreeMasterInput.Code)), ("fgrpid", nameof(TreeMasterInput.ParentId)),
        ("fprintname", nameof(TreeMasterInput.PrintName)), ("fmobile", nameof(TreeMasterInput.Mobile)),
        ("falterphone", nameof(TreeMasterInput.Phone)), ("femail", nameof(TreeMasterInput.Email)),
        ("faddress", nameof(TreeMasterInput.Address)), ("fpincode", nameof(TreeMasterInput.Pin)),
        ("fcity", nameof(TreeMasterInput.CityId)), ("fstate", nameof(TreeMasterInput.StateId)),
        ("fcountry", nameof(TreeMasterInput.CountryId)), ("fGSTIN", nameof(TreeMasterInput.Gstin)),
        ("fpan", nameof(TreeMasterInput.Pan)), ("ftamilname", nameof(TreeMasterInput.TamilName)),
        ("fstatus", nameof(TreeMasterInput.IsActive)),
        // account profile
        ("fAccounType", nameof(TreeMasterInput.AccountTypeId)), ("ftypeoftexpayer", nameof(TreeMasterInput.TaxpayerId)),
        ("fbusinesstype", nameof(TreeMasterInput.BusinessTypeId)), ("fcreditlimit", nameof(TreeMasterInput.CreditLimit)),
        ("fcreditdays", nameof(TreeMasterInput.CreditDays)), ("fPaymentTerms", nameof(TreeMasterInput.PaymentTermsId)),
        ("fCostcenter", nameof(TreeMasterInput.CostCenterId))
    ];

    public Task<TreeMasterSettings> GetSettingsAsync(TreeMasterDefinition def, CancellationToken ct = default) =>
        repository.GetSettingsAsync(def, ct);

    public async Task<TreeBrowse> BrowseAsync(TreeMasterDefinition def, int? groupId, string? search, MasterSearchField field, int page = 1, CancellationToken ct = default) =>
        await BrowseAsync(def, groupId, search, field, page, PageSize, ct);

    public async Task<TreeBrowse> BrowseAsync(TreeMasterDefinition def, int? groupId, string? search, MasterSearchField field, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        if (!PageSizes.Contains(pageSize))
            pageSize = PageSize;
        var groups = await repository.ListGroupsAsync(def, ct);
        var byId = groups.ToDictionary(g => g.Id);
        var current = groupId is { } id && byId.TryGetValue(id, out var g) ? g : groups.FirstOrDefault(x => x.ParentId < 0);

        var path = new List<TreeNodeItem>();
        for (var node = current; node is not null && path.Count < 100; node = byId.GetValueOrDefault(node.ParentId))
            path.Insert(0, node);

        var isSearch = !string.IsNullOrWhiteSpace(search);
        async Task<TreePage> Load(int p) => isSearch
            ? await repository.SearchAsync(def, search!, field, (p - 1) * pageSize, pageSize, ct)
            : current is null ? new TreePage([], 0) : await repository.ListChildrenAsync(def, current.Id, (p - 1) * pageSize, pageSize, ct);
        var result = await Load(page);
        // Past the end (e.g. after choosing more rows per page on a late page): show the last page.
        if (result.Items.Count == 0 && result.Total > 0 && page > 1)
        {
            page = (result.Total + pageSize - 1) / pageSize;
            result = await Load(page);
        }

        return new TreeBrowse
        {
            Groups = groups, CurrentGroup = current, Path = path, Items = result.Items, IsSearch = isSearch,
            Page = page, PageSize = pageSize, Total = result.Total
        };
    }

    public async Task<Result<TreeMasterRecord>> GetAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        var record = id > 0 ? await repository.GetAsync(def, id, ct) : null;
        return record is null ? Result<TreeMasterRecord>.From(NotFound(def)) : Result<TreeMasterRecord>.Ok(record);
    }

    public Task<IReadOnlyDictionary<int, int>> GroupAccountTypesAsync(TreeMasterDefinition def, CancellationToken ct = default) =>
        repository.GroupAccountTypesAsync(def, ct);

    /// <summary>Sort-group options of frm_accountproperties.cmb_sort.</summary>
    public static readonly IReadOnlyList<string> SortGroupOptions = ["None", "Name", "Code"];

    public async Task<Result<TreeProperties>> GetPropertiesAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        var record = id > 0 ? await repository.GetAsync(def, id, ct) : null;
        if (record is null)
            return Result<TreeProperties>.From(NotFound(def));
        return Result<TreeProperties>.Ok(new TreeProperties(record.Id, record.Text("fname"), record.IsGroup, record.ParentId,
            record.IsGroup ? await repository.SortGroupAsync(def, id, ct) : "None", !record.IsActive));
    }

    public async Task<Result> SavePropertiesAsync(TreeMasterDefinition def, int id, string? sortGroup, bool inactive, CancellationToken ct = default)
    {
        if (!user.HasRight(def.RightsModule, TreeRightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");
        var record = id > 0 ? await repository.GetAsync(def, id, ct) : null;
        if (record is null)
            return NotFound(def);
        // cmb_sort is enabled for groups only; a record keeps "None".
        var sort = record.IsGroup && SortGroupOptions.Contains(sortGroup ?? "") ? sortGroup! : "None";
        await repository.SavePropertiesAsync(def, id, sort, inactive, ct);
        return Result.Ok();
    }

    public async Task<Result<int>> MoveAsync(TreeMasterDefinition def, IReadOnlyList<int> ids, int targetGroupId, CancellationToken ct = default)
    {
        if (!user.HasRight(def.RightsModule, TreeRightActions.Move))
            return Result<int>.From(Result.Forbidden("You dont have rights to Move"));
        ids = ids.Where(i => i > 0).Distinct().ToList();
        if (ids.Count == 0)
            return Result<int>.From(Result.Invalid("Move", "Select Account to Move"));
        var rows = new List<TreeMasterRecord>();
        foreach (var id in ids)
        {
            var record = await repository.GetAsync(def, id, ct);
            if (record is null)
                return Result<int>.From(NotFound(def));
            rows.Add(record);
        }
        // btn_move_Click: records, or a single group, never both.
        if (rows.Any(r => r.IsGroup) && rows.Any(r => !r.IsGroup))
            return Result<int>.From(Result.Invalid("Move", "Cannot Move Group and Child at Same Time"));
        if (rows.Count(r => r.IsGroup) > 1)
            return Result<int>.From(Result.Invalid("Move", "Cannot Move Multiple Groups At the Same Time"));
        var target = await repository.GetAsync(def, targetGroupId, ct);
        if (target is null || !target.IsGroup)
            return Result<int>.From(Result.Invalid("Move", "Select the group to move to."));
        if (rows.Any(r => r.Id == target.Id))
            return Result<int>.From(Result.Invalid("Move", "Selecting Same Account for Moving"));
        if (rows.All(r => r.ParentId == target.Id))
            return Result<int>.From(Result.Invalid("Move", "The selected rows are already in that group."));
        foreach (var group in rows.Where(r => r.IsGroup))
            if ((await repository.SubtreeIdsAsync(def, group.Id, ct)).Contains(target.Id))
                return Result<int>.From(Result.Invalid("Move", "A group cannot be moved into itself or one of its sub-groups."));
        // "Group Type Mismatch Cannot be Added": balance-sheet and income/expense types do not mix (accounts).
        var targetType = target.Int("fAccounType");
        if (def.AccountProfile is { CheckGroupTypeFamily: true } && targetType != 0
            && rows.Any(r => r.Int("fAccounType") != 0 && AccountTypes.IsIncomeExpense(r.Int("fAccounType")) != AccountTypes.IsIncomeExpense(targetType)))
            return Result<int>.From(Result.Invalid("Move", "Group Type Mismatch Cannot be Added"));
        await repository.MoveAsync(def, ids, target.Id, targetType, ct);
        return Result<int>.Ok(ids.Count);
    }

    public async Task<IReadOnlyList<TreeNodeItem>> ParentChoicesAsync(TreeMasterDefinition def, int editingId, CancellationToken ct = default)
    {
        var groups = await repository.ListGroupsAsync(def, ct);
        var excluded = editingId > 0 ? (await repository.SubtreeIdsAsync(def, editingId, ct)).ToHashSet() : [];
        return groups.Where(g => g.IsActive && !excluded.Contains(g.Id)).ToList();
    }

    public Task<IReadOnlyList<LookupItem>> ComboOptionsAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default) =>
        repository.ComboOptionsAsync(def, columnIndex, ct);

    public Task<byte[]?> GetImageAsync(TreeMasterDefinition def, int id, int slot, CancellationToken ct = default) =>
        repository.GetImageAsync(def, id, slot, ct);

    public Task<UnitConversion?> GetUnitConversionAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default) =>
        repository.GetUnitConversionAsync(def, productId, ct);

    public Task<EffectiveRates> GetEffectiveRatesAsync(TreeMasterDefinition def, int productId, int priceBookId, DateTime date, CancellationToken ct = default) =>
        repository.GetEffectiveRatesAsync(def, productId, priceBookId, date, ct);

    public Task<int> LastPriceBookAsync(TreeMasterDefinition def, int productId, CancellationToken ct = default) =>
        repository.LastPriceBookAsync(def, productId, ct);

    public Task<DateTime?> LastRateDateAsync(TreeMasterDefinition def, int productId, int priceBookId, CancellationToken ct = default) =>
        repository.LastRateDateAsync(def, productId, priceBookId, ct);

    public async Task<Result<int>> CreateAsync(TreeMasterDefinition def, TreeMasterInput input, IReadOnlyList<ImageChange> images, CancellationToken ct = default)
    {
        var right = input.IsGroup ? TreeRightActions.AddGroup : TreeRightActions.Add;
        if (!user.HasRight(def.RightsModule, right))
            return Result<int>.From(Result.Forbidden(input.IsGroup ? "You don't have rights to add a group." : "You don't have rights to save this Name."));

        input.Id = 0;
        var prepared = await PrepareAsync(def, input, images, existing: null, ct);
        if (prepared.Failure is not null)
            return Result<int>.From(prepared.Failure);

        try
        {
            var id = await repository.InsertAsync(def, prepared.Write!, ct);
            return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Invalid(nameof(TreeMasterInput.Name), "Duplicate Name Found."));
        }
        catch (SqlException ex) when (ex.Number == SqlPrimaryKeyViolation)
        {
            return Result<int>.From(Result.Conflict("Not saved because another user saved at the same time. Please save again."));
        }
    }

    public async Task<Result> UpdateAsync(TreeMasterDefinition def, TreeMasterInput input, IReadOnlyList<ImageChange> images, CancellationToken ct = default)
    {
        if (!user.HasRight(def.RightsModule, TreeRightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");

        var existing = input.Id > 0 ? await repository.GetAsync(def, input.Id, ct) : null;
        if (existing is null)
            return NotFound(def);
        input.IsGroup = existing.IsGroup;  // a record cannot be turned into a group (or back) by posting

        var prepared = await PrepareAsync(def, input, images, existing, ct);
        if (prepared.Failure is not null)
            return prepared.Failure;

        return await repository.UpdateAsync(def, existing.Id, prepared.Write!, ct) == 1 ? Result.Ok() : Result.Conflict("Update Failed.");
    }

    public async Task<int> DeleteCountAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        var record = id > 0 ? await repository.GetAsync(def, id, ct) : null;
        if (record is null) return 0;
        return record.IsGroup ? (await repository.SubtreeIdsAsync(def, id, ct)).Count : 1;
    }

    public async Task<Result> DeleteAsync(TreeMasterDefinition def, int id, CancellationToken ct = default)
    {
        var record = id > 0 ? await repository.GetAsync(def, id, ct) : null;
        if (record is null)
            return NotFound(def);

        if (record.IsGroup ? !user.HasRight(def.RightsModule, TreeRightActions.DeleteGroup) : !user.HasRight(def.RightsModule, TreeRightActions.Delete))
            return Result.Forbidden(record.IsGroup ? "You don't have rights to delete group." : "You don't have rights to delete this Name.");
        if (record.IsDefault || record.ParentId < 0)
            return Result.Conflict("Default Account Cannot be Delete");

        // btn_delgrp: a group is deleted together with everything below it.
        IReadOnlyList<int> ids = record.IsGroup ? await repository.SubtreeIdsAsync(def, id, ct) : [id];
        try
        {
            await repository.DeleteAsync(def, ids, ct);
            return Result.Ok();
        }
        catch (SqlException ex) when (ex.Number == SqlForeignKeyViolation)
        {
            return Result.Conflict("Unable To Delete, There are some transactions tagged in.");
        }
    }

    private async Task<(TreeMasterWrite? Write, Result? Failure)> PrepareAsync(
        TreeMasterDefinition def, TreeMasterInput input, IReadOnlyList<ImageChange> images, TreeMasterRecord? existing, CancellationToken ct)
    {
        var settings = await repository.GetSettingsAsync(def, ct);
        input.Normalize();

        // Groups only carry name, code, parent, status (and account type on account-style masters);
        // settings modes apply to records.
        var product = def.ProductProfile;
        if (!input.IsGroup)
        {
            ApplyFieldModes(settings, input, existing);
            // Masters whose form has no contact block (Cost Center, Warehouse, Product) keep what is stored.
            if (!def.HasContactFields)
                KeepContactFields(input, existing);
        }
        else if (existing is not null)
        {
            // A product group's form has a Print Description (frm_product_master shows it for groups too).
            var printName = input.PrintName;
            KeepRecordFields(input, existing);
            if (product is not null)
                input.PrintName = printName;
        }
        if (def.AccountProfile is null)
            input.AccountTypeId = existing?.Int("fAccounType") ?? def.DefaultAccountType;

        if (product is not null)
        {
            input.Product.Normalize();
            // Product type lives in fAccounType and follows the fAccounTypeView setting.
            if (!input.IsGroup && existing is not null && !settings.ModeOf("fAccounType").IsEditable())
                input.Product.ProductTypeId = existing.Int("fAccounType");
            // txt_Account_Name_Leave: a product group's name is kept in capitals.
            if (input.IsGroup)
                input.Name = input.Name!.ToUpperInvariant();
        }

        var enforceMandatory = EnforceMandatory(def, input);
        var invalid = MasterRulesValidate(input)
            ?? (product is not null && !input.IsGroup ? ValidateProductAnnotations(input.Product) : null)
            ?? (enforceMandatory ? MandatoryMissing(settings, input, def.HasContactFields) : null);
        if (invalid is not null)
            return (null, invalid);

        // Parent group (desktop: "Select Group").
        var parentUnchanged = existing is not null && existing.ParentId == input.ParentId;
        if (!parentUnchanged)
        {
            var choices = await ParentChoicesAsync(def, existing?.Id ?? 0, ct);
            if (!choices.Any(g => g.Id == input.ParentId))
                return (null, Result.Invalid(nameof(TreeMasterInput.ParentId), "Select Group"));
        }

        var excludeId = existing?.Id ?? 0;
        if (await repository.NameExistsAsync(def, input.Name!, excludeId, ct))
            return (null, Result.Invalid(nameof(TreeMasterInput.Name), "Duplicate Name Found."));
        if (input.Code!.Length > 0 && await repository.CodeExistsAsync(def, input.Code, excludeId, ct))
            return (null, Result.Invalid(nameof(TreeMasterInput.Code), "Duplicate Code Found."));

        if (!input.IsGroup)
        {
            var lookupError = await ValidateLookupsAsync(input, existing, ct);
            if (lookupError is not null)
                return (null, lookupError);
        }

        var parent = await repository.GetAsync(def, input.ParentId, ct);
        var groupAccountType = parent?.Int("fAccounType") ?? 0;
        if (def.AccountProfile is not null)
        {
            var accountError = await AccountRulesAsync(def, input, existing, groupAccountType, ct);
            if (accountError is not null)
                return (null, accountError);
        }

        ProductSideWrite? productSide = null;
        if (product is not null && !input.IsGroup)
        {
            var (side, productError) = await ProductRulesAsync(def, settings, input, existing, ct);
            if (productError is not null)
                return (null, productError);
            productSide = side;
        }
        else if (product is not null)
        {
            // A product group has a Product Type too ("Select Product Type"); a new one gets the desktop's hidden
            // defaults: units 22 / 22 / 22 (its category and valuation are set below).
            var type = input.Product.ProductTypeId;
            if (type == 0 || (type != existing?.Int("fAccounType") && !(await lookups.ProductTypesAsync(ct)).Any(x => x.Id == type)))
                return (null, Result.Invalid("Product." + nameof(ProductInput.ProductTypeId), "Select Product Type"));
            if (existing is null)
                productSide = new ProductSideWrite(
                    new UnitConversion(ProductDefaults.GroupUnitId, ProductDefaults.GroupUnitId, ProductDefaults.GroupUnitId, [0, 0, 0], [0, 0, 0]),
                    Rates: null);
        }

        var (custom, customError) = await BuildCustomAsync(def, settings, input, existing, enforceMandatory, ct);
        if (customError is not null)
            return (null, customError);

        var (imageBytes, imageError) = BuildImages(settings, input, images, existing, enforceMandatory);
        if (imageError is not null)
            return (null, imageError);

        var values = existing is null
            ? new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, object?>(existing.Row, StringComparer.OrdinalIgnoreCase);
        values["fname"] = input.Name;
        values["fcode"] = input.Code;
        values["fgrpid"] = input.ParentId;
        values["fprintname"] = input.PrintName;
        values["fcountrycode"] = input.CountryCode;
        values["fmobile"] = input.Mobile;
        values["fextn"] = input.Extension;
        values["falterphone"] = input.Phone;
        values["femail"] = input.Email;
        values["faddress"] = input.Address;
        values["fpincode"] = input.Pin;
        values["fcity"] = input.CityId;
        values["fstate"] = input.StateId;
        values["fcountry"] = input.CountryId;
        values["fGSTIN"] = input.Gstin;
        values["fpan"] = input.Pan;
        values["ftamilname"] = input.TamilName;
        values["fIsGrp"] = input.IsGroup ? 1 : 0;
        if (def.ExtraField is { } extra)
            values[extra.Column] = input.Extra ?? 0;
        values["fAccounType"] = input.AccountTypeId;
        if (existing is null)
            values["fdefaultacc"] = 0;
        if (!parentUnchanged)
            values["fGtype"] = groupAccountType;  // GetAccountTypeUsingID(parent group)
        if (def.AccountProfile is { } profile)
        {
            values["ftypeoftexpayer"] = input.TaxpayerId;
            values["fbusinesstype"] = input.BusinessTypeId;
            values["fcreditlimit"] = input.CreditLimit ?? 0;
            values["fcreditdays"] = input.CreditDays ?? 0;
            values["fPayTerms"] = input.PaymentTermsId;
            if (profile.LinkCustomer)
                values["fcustid"] = input.CustomerId;
            if (profile.LinkCostCenterAndShipTo)
            {
                values["fcostcenter"] = input.CostCenterId;
                values["fshipto"] = input.ShipToId;
            }
        }

        if (product is not null)
        {
            if (!input.IsGroup)
            {
                var p = input.Product;
                values["fAccounType"] = p.ProductTypeId;
                values["fproductcategory"] = p.CategoryId;
                values["fValuationMethod"] = p.ValuationMethodId;
                values["fHSNCode"] = p.HsnCode;
                values["ftax"] = p.SalesTaxId;
                values["ftaxpurchase"] = p.PurchaseTaxId;
                values["fwarehouse"] = p.WarehouseId;
                values["fcostcenter"] = input.CostCenterId;
                values["fRoorder"] = p.ReorderLevel ?? 0;
                values["fbarcode"] = p.Barcode;
                values["fbarcode2"] = p.Barcode2;
                values["fratetype"] = p.RateType;
            }
            else
            {
                values["fAccounType"] = input.Product.ProductTypeId;
                if (existing is null)
                {
                    values["fproductcategory"] = ProductDefaults.CategoryId;
                    values["fValuationMethod"] = ProductDefaults.ValuationMethodId;
                }
            }
            if (existing is null)
                values["fpricebookid"] = 0;  // the desktop keeps the price book on the rate rows only
        }

        return (new TreeMasterWrite
        {
            Values = values,
            Custom = custom,
            Images = imageBytes,
            UserId = user.UserId,
            IsActive = input.IsActive,
            Now = clock.GetLocalNow().DateTime,
            Product = productSide
        }, null);
    }

    private static Result? ValidateProductAnnotations(ProductInput product)
    {
        var errors = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        if (System.ComponentModel.DataAnnotations.Validator.TryValidateObject(product, new(product), errors, validateAllProperties: true))
            return null;
        var fieldErrors = new Dictionary<string, string>();
        foreach (var e in errors)
            foreach (var m in e.MemberNames)
                fieldErrors.TryAdd("Product." + m, e.ErrorMessage ?? "Invalid value.");
        return Result.Invalid(fieldErrors);
    }

    /// <summary>
    /// frm_product_master.btn_save_Click / btn_ok_Click rules, plus the unit-conversion and rate rows to
    /// write. Rates are only written when they differ from the ones in force: the desktop never loads rates
    /// into the form, so any edit re-wrote them (zeroing prices when the fields were left blank).
    /// </summary>
    private async Task<(ProductSideWrite? Side, Result? Error)> ProductRulesAsync(
        TreeMasterDefinition def, TreeMasterSettings settings, TreeMasterInput input, TreeMasterRecord? existing, CancellationToken ct)
    {
        var p = input.Product;
        var excludeId = existing?.Id ?? 0;
        static (ProductSideWrite?, Result?) Bad(string field, string message) => (null, Result.Invalid("Product." + field, message));

        async Task<bool> Valid(int id, string? column, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list) =>
            id != 0 && ((column is not null && id == existing?.Int(column)) || (await list(ct)).Any(x => x.Id == id));
        async Task<bool> ValidOrNone(int id, string? column, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list) =>
            id == 0 || await Valid(id, column, list);

        // Barcodes: required per settings (fset3 / fset4), distinct, not used by another product.
        if (settings.IsSet(3) && p.Barcode!.Length == 0) return Bad(nameof(p.Barcode), "Enter barcode");
        if (settings.IsSet(4) && p.Barcode2!.Length == 0) return Bad(nameof(p.Barcode2), "Enter barcode1");
        if (p.Barcode!.Length > 0 && p.Barcode == p.Barcode2) return Bad(nameof(p.Barcode2), "Duplicate barcode1 Found.");
        if (p.Barcode.Length > 0 && await repository.BarcodeExistsAsync(def, p.Barcode, second: false, excludeId, ct))
            return Bad(nameof(p.Barcode), "Duplicate barcode Found.");
        if (p.Barcode2!.Length > 0 && await repository.BarcodeExistsAsync(def, p.Barcode2, second: true, excludeId, ct))
            return Bad(nameof(p.Barcode2), "Duplicate barcode1 Found.");

        if (!await Valid(p.ProductTypeId, "fAccounType", lookups.ProductTypesAsync)) return Bad(nameof(p.ProductTypeId), "Select Product Type");
        if (!await Valid(p.CategoryId, "fproductcategory", lookups.ProductCategoriesAsync)) return Bad(nameof(p.CategoryId), "Select Product Category");
        if (!await Valid(p.ValuationMethodId, "fValuationMethod", lookups.ValuationMethodsAsync)) return Bad(nameof(p.ValuationMethodId), "Select Valuation Method");
        if (p.RateDate is null) return Bad(nameof(p.RateDate), "Enter Effect From Date");
        if (!await Valid(p.PriceBookId, null, lookups.PriceBooksAsync)) return Bad(nameof(p.PriceBookId), "Select PriceBook");
        if (!await Valid(p.BaseUnitId, null, lookups.UnitsAsync)) return Bad(nameof(p.BaseUnitId), "Select Base Unit");
        if (!await ValidOrNone(p.PurchaseUnitId, null, lookups.UnitsAsync)) return Bad(nameof(p.PurchaseUnitId), "Select Purchase Unit");
        if (!await ValidOrNone(p.SaleUnitId, null, lookups.UnitsAsync)) return Bad(nameof(p.SaleUnitId), "Select Sale Unit");

        for (var i = 0; i < 3; i++)
        {
            var unit = p.ConversionUnitIds[i];
            var value = p.ConversionValues[i];
            var n = i + 1;
            if (unit != 0 && !await Valid(unit, null, lookups.UnitsAsync))
                return Bad($"ConversionUnitIds[{i}]", $"Select Conversion Unit{n}");
            if (unit != 0 && (value is null || value <= 0 || !double.IsFinite(value.Value)))
                return Bad($"ConversionValues[{i}]", $"Enter Conversion Unit Value{n} (greater than 0) for Conversion Unit{n}");
            if (unit == 0 && value is { } v && v != 0)
                return Bad($"ConversionUnitIds[{i}]", $"Select Conversion Unit{n} For Conversion Unit Value{n}");
        }

        if (!await ValidOrNone(p.WarehouseId, "fwarehouse", lookups.WarehousesAsync)) return Bad(nameof(p.WarehouseId), "Select Warehouse");
        if (!await ValidOrNone(input.CostCenterId, "fcostcenter", lookups.CostCentersAsync))
            return (null, Result.Invalid(nameof(TreeMasterInput.CostCenterId), "Select Cost Center"));

        foreach (var (rates, label) in new[] { (p.SellingRates, "Selling"), (p.BuyingRates, "Buying") })
            if (rates.Any(r => r is { } x && (x < 0 || !double.IsFinite(x))))
                return Bad($"{label}Rates[0]", $"{label} rates cannot be negative");

        var units = new UnitConversion(p.BaseUnitId, p.PurchaseUnitId, p.SaleUnitId,
            p.ConversionUnitIds.ToList(),
            p.ConversionUnitIds.Select((u, i) => u == 0 ? 0 : p.ConversionValues[i] ?? 0).ToList());

        var date = p.RateDate.Value.Date;
        var current = existing is null ? null : await repository.GetEffectiveRatesAsync(def, existing.Id, p.PriceBookId, date, ct);

        // Sales / Purchase Tax are read-only on the product form (cmb_tax, cmb_purchasetax disabled): they are the
        // rate rows' taxes (GetTextboxItemsSelling, then GetTextboxItemsBuying), set in Rate Master. Whatever is
        // posted is ignored; with no rate row the stored ones stay (none for a new product).
        var taxSource = current?.Buying ?? current?.Selling;
        p.SalesTaxId = taxSource?.SalesTaxId ?? existing?.Int("ftax") ?? 0;
        p.PurchaseTaxId = taxSource?.PurchaseTaxId ?? existing?.Int("ftaxpurchase") ?? 0;

        RateValues Values(List<double?> r) => new(r[0] ?? 0, r[1] ?? 0, r[2] ?? 0, p.SalesTaxId, p.PurchaseTaxId);
        RateValues? selling = Values(p.SellingRates);
        RateValues? buying = Values(p.BuyingRates);
        if (current is not null)
        {
            if (current.Selling is { } s && s.SameAs(selling)) selling = null;
            if (current.Buying is { } b && b.SameAs(buying)) buying = null;
        }
        var rateWrite = selling is null && buying is null ? null : new RateWrite(p.PriceBookId, date, selling, buying);
        return (new ProductSideWrite(units, rateWrite), null);
    }

    /// <summary>
    /// Hidden/ReadOnly fields keep their stored value (or default on create); Mandatory editable fields
    /// must be filled. The desktop cost-center form reads these settings but never applies them to the
    /// main tab; the web form does, so an administrator's settings take effect.
    /// </summary>
    private static void ApplyFieldModes(TreeMasterSettings settings, TreeMasterInput input, TreeMasterRecord? existing)
    {
        if (!settings.ShowTamilName)
            input.TamilName = existing?.Text("ftamilname") ?? "";

        foreach (var (key, field) in FieldSettings)
        {
            var mode = settings.ModeOf(key);
            if (mode.IsEditable())
                continue;
            switch (field)
            {
                case nameof(TreeMasterInput.Code): input.Code = existing?.Text("fcode") ?? ""; break;
                case nameof(TreeMasterInput.ParentId): if (existing is not null) input.ParentId = existing.ParentId; break;
                case nameof(TreeMasterInput.PrintName): input.PrintName = existing?.Text("fprintname") ?? ""; break;
                case nameof(TreeMasterInput.Mobile): input.Mobile = existing?.Text("fmobile") ?? ""; break;
                case nameof(TreeMasterInput.Phone): input.Phone = existing?.Text("falterphone") ?? ""; break;
                case nameof(TreeMasterInput.Email): input.Email = existing?.Text("femail") ?? ""; break;
                case nameof(TreeMasterInput.Address): input.Address = existing?.Text("faddress") ?? ""; break;
                case nameof(TreeMasterInput.Pin): input.Pin = existing?.Text("fpincode") ?? ""; break;
                case nameof(TreeMasterInput.CityId): input.CityId = existing?.Int("fcity") ?? 0; break;
                case nameof(TreeMasterInput.StateId): input.StateId = existing?.Int("fstate") ?? 0; break;
                case nameof(TreeMasterInput.CountryId): input.CountryId = existing?.Int("fcountry") ?? 0; break;
                case nameof(TreeMasterInput.Gstin): input.Gstin = existing?.Text("fGSTIN") ?? ""; break;
                case nameof(TreeMasterInput.Pan): input.Pan = existing?.Text("fpan") ?? ""; break;
                case nameof(TreeMasterInput.TamilName): input.TamilName = existing?.Text("ftamilname") ?? ""; break;
                case nameof(TreeMasterInput.IsActive): input.IsActive = existing?.IsActive ?? true; break;
                case nameof(TreeMasterInput.AccountTypeId): if (existing is not null) input.AccountTypeId = existing.Int("fAccounType"); break;
                case nameof(TreeMasterInput.TaxpayerId): if (existing is not null) input.TaxpayerId = existing.Int("ftypeoftexpayer"); break;
                case nameof(TreeMasterInput.BusinessTypeId): if (existing is not null) input.BusinessTypeId = existing.Int("fbusinesstype"); break;
                case nameof(TreeMasterInput.CreditLimit): input.CreditLimit = existing?.Number("fcreditlimit") ?? 0; break;
                case nameof(TreeMasterInput.CreditDays): input.CreditDays = (int)(existing?.Number("fcreditdays") ?? 0); break;
                case nameof(TreeMasterInput.PaymentTermsId): input.PaymentTermsId = existing?.Int("fPayTerms") ?? 0; break;
                case nameof(TreeMasterInput.CostCenterId): input.CostCenterId = existing?.Int("fcostcenter") ?? 0; break;
            }
        }
    }

    /// <summary>The contact/address columns as stored (empty on create): the form does not show them.</summary>
    private static void KeepContactFields(TreeMasterInput input, TreeMasterRecord? existing)
    {
        input.CountryCode = existing?.Text("fcountrycode") ?? ""; input.Mobile = existing?.Text("fmobile") ?? "";
        input.Extension = existing?.Text("fextn") ?? ""; input.Phone = existing?.Text("falterphone") ?? "";
        input.Email = existing?.Text("femail") ?? ""; input.Address = existing?.Text("faddress") ?? "";
        input.Pin = existing?.Text("fpincode") ?? ""; input.CityId = existing?.Int("fcity") ?? 0;
        input.StateId = existing?.Int("fstate") ?? 0; input.CountryId = existing?.Int("fcountry") ?? 0;
        input.Gstin = existing?.Text("fGSTIN") ?? ""; input.Pan = existing?.Text("fpan") ?? "";
    }

    /// <summary>Editing a group must not wipe record-only columns it may hold.</summary>
    private static void KeepRecordFields(TreeMasterInput input, TreeMasterRecord existing)
    {
        input.PrintName = existing.Text("fprintname"); input.CountryCode = existing.Text("fcountrycode");
        input.Mobile = existing.Text("fmobile"); input.Extension = existing.Text("fextn"); input.Phone = existing.Text("falterphone");
        input.Email = existing.Text("femail"); input.Address = existing.Text("faddress"); input.Pin = existing.Text("fpincode");
        input.CityId = existing.Int("fcity"); input.StateId = existing.Int("fstate"); input.CountryId = existing.Int("fcountry");
        input.Gstin = existing.Text("fGSTIN"); input.Pan = existing.Text("fpan"); input.TamilName = existing.Text("ftamilname");
        input.TaxpayerId = existing.Int("ftypeoftexpayer"); input.BusinessTypeId = existing.Int("fbusinesstype");
        input.CreditLimit = existing.Number("fcreditlimit"); input.CreditDays = (int)existing.Number("fcreditdays");
        input.PaymentTermsId = existing.Int("fPayTerms"); input.CustomerId = existing.Int("fcustid");
        input.CostCenterId = existing.Int("fcostcenter"); input.ShipToId = existing.Int("fshipto");
    }

    /// <summary>
    /// Desktop gating: on account-style masters, settings-Mandatory fields are only enforced for
    /// Customer/Supplier-type records (frm_shipto_master: "acctype &gt; 6 &amp;&amp; acctype &lt; 10").
    /// </summary>
    private static bool EnforceMandatory(TreeMasterDefinition def, TreeMasterInput input) =>
        !input.IsGroup && (def.AccountProfile is null || def.AccountProfile.MandatoryAccountTypes.Contains(input.AccountTypeId));

    /// <summary>frm_shipto_master / frm_account_master save rules for account-style records and groups.</summary>
    private async Task<Result?> AccountRulesAsync(TreeMasterDefinition def, TreeMasterInput input, TreeMasterRecord? existing, int groupAccountType, CancellationToken ct)
    {
        async Task<bool> Valid(int id, string column, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list) =>
            id != 0 && (id == existing?.Int(column) || (await list(ct)).Any(x => x.Id == id));
        async Task<bool> ValidOrNone(int id, string column, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list) =>
            id == 0 || await Valid(id, column, list);

        if (!await Valid(input.AccountTypeId, "fAccounType", lookups.AccountTypesAsync))
            return Result.Invalid(nameof(TreeMasterInput.AccountTypeId), "Select Account Type");

        var profile = def.AccountProfile!;
        // Applies to groups and records alike (frm_account_master checks it whenever both types are set).
        if (profile.CheckGroupTypeFamily && input.AccountTypeId != 0 && groupAccountType != 0
            && AccountTypes.IsIncomeExpense(input.AccountTypeId) != AccountTypes.IsIncomeExpense(groupAccountType))
            return Result.Invalid(nameof(TreeMasterInput.ParentId), "Group Type Mismatch Cannot be Added");
        if (input.IsGroup)
            return null;

        if (profile.ValidateEmail && input.Email!.Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(input.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return Result.Invalid(nameof(TreeMasterInput.Email), "Invalid Email");

        if (!await Valid(input.TaxpayerId, "ftypeoftexpayer", lookups.TaxpayersAsync))
            return Result.Invalid(nameof(TreeMasterInput.TaxpayerId), "Select Taxpayer");
        if (!await Valid(input.BusinessTypeId, "fbusinesstype", lookups.BusinessTypesAsync))
            return Result.Invalid(nameof(TreeMasterInput.BusinessTypeId), "Select Business Type");

        var acc = input.AccountTypeId;
        var party = AccountTypes.IsParty(acc);
        var uin = input.TaxpayerId == AccountTypes.UinHolderTaxpayer;
        static bool Hold(string s) => s.Equals("HOLD", StringComparison.OrdinalIgnoreCase);

        if (party && !uin && input.Gstin!.Length == 0)
            return Result.Invalid(nameof(TreeMasterInput.Gstin), "Enter GSTIN");
        if (party && !uin && input.Gstin!.Length != 15 && !Hold(input.Gstin))
            return Result.Invalid(nameof(TreeMasterInput.Gstin), "Invalid GSTIN");
        if (party && uin && input.Pan!.Length == 0)
            return Result.Invalid(nameof(TreeMasterInput.Pan), "Enter PAN");
        // Desktop checks the PAN length only for UIN-holder Bank accounts; kept as is.
        if (uin && acc == AccountTypes.Bank && input.Pan!.Length != 10 && !Hold(input.Pan))
            return Result.Invalid(nameof(TreeMasterInput.Pan), "Invalid PAN");

        if (party && input.CityId == 0) return Result.Invalid(nameof(TreeMasterInput.CityId), "Select City");
        if (party && input.StateId == 0) return Result.Invalid(nameof(TreeMasterInput.StateId), "Select State");
        if (party && input.CountryId == 0) return Result.Invalid(nameof(TreeMasterInput.CountryId), "Select Country");

        if ((input.Extension!.Length == 0) != (input.Phone!.Length == 0))
            return Result.Invalid(nameof(TreeMasterInput.Phone), "Extn Or Phone No Must be Enter");
        if ((input.CountryCode!.Length == 0) != (input.Mobile!.Length == 0))
            return Result.Invalid(nameof(TreeMasterInput.Mobile), "CountryCode Or Mobile No Must be Enter");

        // Account type must match the group's type. The desktop's Cash/Petty Cash pair of checks
        // contradict each other (no Petty Cash record could ever be saved); the evident intent is
        // kept: Petty Cash belongs under a Cash group, which also holds Cash accounts.
        var g = groupAccountType;
        if (profile.CheckBankCashGroup && (acc == AccountTypes.Bank) != (g == AccountTypes.Bank))
            return Result.Invalid(nameof(TreeMasterInput.ParentId), "Select Bank Account Group");
        if (profile.CheckBankCashGroup && ((acc is AccountTypes.Cash or AccountTypes.PettyCash) != (g == AccountTypes.Cash) || g == AccountTypes.PettyCash))
            return Result.Invalid(nameof(TreeMasterInput.ParentId), "Select Cash Account Group");
        if ((acc == AccountTypes.Purchase) != (g == AccountTypes.Purchase))
            return Result.Invalid(nameof(TreeMasterInput.ParentId), "Select Purchase Account Group");
        if ((acc == AccountTypes.Sales) != (g == AccountTypes.Sales))
            return Result.Invalid(nameof(TreeMasterInput.ParentId), "Select Sales Account Group");

        if (!await ValidOrNone(input.PaymentTermsId, "fPayTerms", lookups.PaymentTermsAsync))
            return Result.Invalid(nameof(TreeMasterInput.PaymentTermsId), "Select Payment Terms");
        if (profile.LinkCustomer && !await ValidOrNone(input.CustomerId, "fcustid", lookups.AccountsAsync))
            return Result.Invalid(nameof(TreeMasterInput.CustomerId), "Select Customer");
        if (profile.LinkCostCenterAndShipTo)
        {
            if (!await ValidOrNone(input.CostCenterId, "fcostcenter", lookups.CostCentersAsync))
                return Result.Invalid(nameof(TreeMasterInput.CostCenterId), "Select Cost Center");
            if (!await ValidOrNone(input.ShipToId, "fshipto", lookups.ShipTosAsync))
                return Result.Invalid(nameof(TreeMasterInput.ShipToId), "Select Ship To");
        }
        return null;
    }

    /// <summary>Annotations plus Mandatory main fields (only for records).</summary>
    private Result? MasterRulesValidate(TreeMasterInput input)
    {
        var errors = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(input, new(input), errors, validateAllProperties: true))
        {
            var fieldErrors = new Dictionary<string, string>();
            foreach (var e in errors)
                foreach (var m in e.MemberNames)
                    fieldErrors.TryAdd(m, e.ErrorMessage ?? "Invalid value.");
            return Result.Invalid(fieldErrors);
        }
        return null;
    }

    private async Task<Result?> ValidateLookupsAsync(TreeMasterInput input, TreeMasterRecord? existing, CancellationToken ct)
    {
        // Ids must be active choices, or the value already stored (it may have been deactivated since).
        async Task<bool> Ok(int id, string column, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list) =>
            id == 0 || id == existing?.Int(column) || (await list(ct)).Any(x => x.Id == id);

        if (!await Ok(input.CityId, "fcity", lookups.CitiesAsync)) return Result.Invalid(nameof(TreeMasterInput.CityId), "Select City");
        if (!await Ok(input.StateId, "fstate", lookups.StatesAsync)) return Result.Invalid(nameof(TreeMasterInput.StateId), "Select State");
        if (!await Ok(input.CountryId, "fcountry", lookups.CountriesAsync)) return Result.Invalid(nameof(TreeMasterInput.CountryId), "Select Country");
        return null;
    }

    /// <summary>First Mandatory (and editable) main field left empty, as "Enter X" / "Select X".</summary>
    private static Result? MandatoryMissing(TreeMasterSettings settings, TreeMasterInput input, bool contactFields = true)
    {
        if (!contactFields)
        {
            // Product: only the fields its form has (the settings table repeats the account columns).
            if (settings.ModeOf("fCode") is var codeMode && codeMode.IsMandatory() && codeMode.IsEditable() && input.Code!.Length == 0)
                return Result.Invalid(nameof(TreeMasterInput.Code), "Enter Code");
            if (settings.ModeOf("fprintname") is var printMode && printMode.IsMandatory() && printMode.IsEditable() && input.PrintName!.Length == 0)
                return Result.Invalid(nameof(TreeMasterInput.PrintName), "Enter Print Description");
            return null;
        }
        (string Key, string Field, string Message, bool Empty)[] checks =
        [
            ("fCode", nameof(TreeMasterInput.Code), "Enter Code", input.Code!.Length == 0),
            ("fprintname", nameof(TreeMasterInput.PrintName), "Enter Print Description", input.PrintName!.Length == 0),
            ("fmobile", nameof(TreeMasterInput.Mobile), "Enter Mobile", input.Mobile!.Length == 0),
            ("falterphone", nameof(TreeMasterInput.Phone), "Enter Phone", input.Phone!.Length == 0),
            ("femail", nameof(TreeMasterInput.Email), "Enter Email", input.Email!.Length == 0),
            ("faddress", nameof(TreeMasterInput.Address), "Enter Address", input.Address!.Length == 0),
            ("fpincode", nameof(TreeMasterInput.Pin), "Enter Pin", input.Pin!.Length == 0),
            ("fcity", nameof(TreeMasterInput.CityId), "Select City", input.CityId == 0),
            ("fstate", nameof(TreeMasterInput.StateId), "Select State", input.StateId == 0),
            ("fcountry", nameof(TreeMasterInput.CountryId), "Select Country", input.CountryId == 0),
            ("fGSTIN", nameof(TreeMasterInput.Gstin), "Enter GSTIN", input.Gstin!.Length == 0),
            ("fpan", nameof(TreeMasterInput.Pan), "Enter PAN", input.Pan!.Length == 0),
            ("ftamilname", nameof(TreeMasterInput.TamilName), "Enter Tamil Name", settings.ShowTamilName && input.TamilName!.Length == 0)
        ];
        foreach (var (key, field, message, empty) in checks)
        {
            var mode = settings.ModeOf(key);
            if (empty && mode.IsMandatory() && mode.IsEditable())
                return Result.Invalid(field, message);
        }
        return null;
    }

    private async Task<(IReadOnlyList<string> Custom, Result? Error)> BuildCustomAsync(
        TreeMasterDefinition def, TreeMasterSettings settings, TreeMasterInput input, TreeMasterRecord? existing, bool enforceMandatory, CancellationToken ct)
    {
        // Start from what is stored: slots that are undefined, hidden or read-only keep their value
        // (the desktop overwrites them with ""/"0", losing data when customization is switched off).
        var values = Enumerable.Range(0, 10).Select(i => existing?.Custom[i] ?? "").ToList();
        if (input.IsGroup)
            return (values, null);  // groups have no custom tab; keep what is stored
        var columnTypes = settings.CustomFields.Count > 0 ? await repository.CustomColumnTypesAsync(def, ct) : [];

        foreach (var field in settings.CustomFields)
        {
            var slot = field.Index - 1;
            if (!field.Mode.IsEditable())
            {
                if (existing is null && field.Type != CustomFieldType.Text && field.Type != CustomFieldType.MultilineText)
                    values[slot] = CustomFieldFormat.ToStored(field.Type, "") ?? "";
                continue;
            }

            var stored = CustomFieldFormat.ToStored(field.Type, input.Custom[slot]);
            if (stored is null || !FitsColumn(columnTypes[slot], stored))
                return (values, Result.Invalid($"Custom[{slot}]", $"Enter a valid {field.Label}"));
            if (field.Type == CustomFieldType.Combobox && stored != "0"
                && !(await repository.ComboOptionsAsync(def, field.Index, ct)).Any(o => o.Id.ToString() == stored))
                return (values, Result.Invalid($"Custom[{slot}]", $"Select {field.Label}"));
            if (enforceMandatory && field.Mode.IsMandatory() && CustomFieldFormat.IsEmpty(field.Type, stored))
                return (values, Result.Invalid($"Custom[{slot}]", field.Type == CustomFieldType.Combobox ? $"Select {field.Label}" : $"Enter {field.Label}"));
            values[slot] = stored;
        }
        return (values, null);
    }

    private static (IReadOnlyList<byte[]?> Images, Result? Error) BuildImages(
        TreeMasterSettings settings, TreeMasterInput input, IReadOnlyList<ImageChange> changes, TreeMasterRecord? existing, bool enforceMandatory)
    {
        var result = new byte[]?[5];  // null = keep stored (placeholder on create)
        foreach (var change in changes)
        {
            var slot = settings.ImageSlots.FirstOrDefault(s => s.Index == change.Index);
            if (slot is null || !slot.Mode.IsEditable())
                continue;  // not on the form: ignore anything posted for it
            if (change.Remove)
                result[change.Index - 1] = TreeMasterRepository.PlaceholderImage;
            else if (change.NewImage is { } bytes)
            {
                if (bytes.Length > MaxImageBytes)
                    return (result, Result.Invalid($"Image{change.Index}", $"{slot.Label}: image must be 2 MB or smaller"));
                if (!LooksLikeImage(bytes))
                    return (result, Result.Invalid($"Image{change.Index}", $"{slot.Label}: only JPG, PNG, GIF or BMP images"));
                result[change.Index - 1] = bytes;
            }
        }

        if (enforceMandatory)
        {
            foreach (var slot in settings.ImageSlots.Where(s => s.Mode.IsMandatory() && !s.Mode.IsReadOnly()))
            {
                var i = slot.Index - 1;
                var has = result[i] is { } b ? !TreeMasterRepository.IsPlaceholderOrEmpty(b) : existing?.HasImage[i] == true;
                if (!has)
                    return (result, Result.Invalid($"Image{slot.Index}", $"{slot.Label} Attachment Mandatory"));
            }
        }
        return (result, null);
    }

    /// <summary>A value the (possibly retyped) fcustomN column can hold; "" is always allowed.</summary>
    private static bool FitsColumn(string sqlType, string value) => value.Length == 0 || sqlType.ToLowerInvariant() switch
    {
        // Any real date, including the desktop's 1950-01-01 "empty" marker.
        "date" or "datetime" or "datetime2" or "smalldatetime" => DateTime.TryParseExact(value, ["yyyy-M-d", "yyyy-MM-dd"],
            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _),
        "int" or "bigint" or "smallint" => long.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _),
        "float" or "real" or "decimal" or "numeric" or "money" => double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _),
        _ => true
    };

    /// <summary>Formats the desktop can load back into a PictureBox.</summary>
    internal static bool LooksLikeImage(byte[] b) =>
        b.Length > 4 && (
            (b[0] == 0xFF && b[1] == 0xD8) ||                                   // JPEG
            (b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) ||   // PNG
            (b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46) ||                   // GIF
            (b[0] == 0x42 && b[1] == 0x4D));                                    // BMP

    private static Result NotFound(TreeMasterDefinition def) => Result.NotFound($"{def.DisplayName} not found. It may have been deleted.");
}
