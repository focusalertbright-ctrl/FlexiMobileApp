using Manishee.Data.Common;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.TreeMasters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Manishee.Web.Controllers;

public sealed class TreeIndexViewModel
{
    public required TreeMasterDefinition Definition { get; init; }
    public required string Title { get; init; }
    public required TreeBrowse Browse { get; init; }
    public string? Search { get; init; }
    public MasterSearchField Field { get; init; }

    /// <summary>Master Settings › Search by Code: the master's lists and searches go by code.</summary>
    public bool SearchByCode { get; init; }

    /// <summary>The Add Fields button (frm_accountsearch btn_customize): the administrator only.</summary>
    public bool CanCustomize { get; init; }
}

/// <summary>Add Fields (frm_mastersettings): the settings and the master's groups for Set Default Group.</summary>
public sealed class MasterSettingsViewModel
{
    public required TreeMasterDefinition Definition { get; init; }
    public required MasterSettingsInput Input { get; init; }
    public required IReadOnlyList<TreeNodeItem> Groups { get; init; }
}

/// <summary>A Combobox field's values (frm_custommaster).</summary>
public sealed class ComboValuesViewModel
{
    public required TreeMasterDefinition Definition { get; init; }
    public required int Column { get; init; }
    public required string FieldName { get; init; }
    public required IReadOnlyList<ComboValueInput> Values { get; init; }
}

public sealed class TreeFormViewModel
{
    public required TreeMasterDefinition Definition { get; init; }
    public required TreeMasterSettings Settings { get; init; }
    public required TreeMasterInput Input { get; init; }
    public TreeMasterRecord? Record { get; init; }
    public required SelectList Parents { get; init; }
    public required SelectList Cities { get; init; }
    public required SelectList States { get; init; }
    public required SelectList Countries { get; init; }
    public required IReadOnlyDictionary<int, SelectList> ComboOptions { get; init; }

    // Account profile (null when the master has none)
    public SelectList? AccountTypes { get; init; }
    public SelectList? Taxpayers { get; init; }
    public SelectList? BusinessTypes { get; init; }
    public SelectList? PaymentTerms { get; init; }
    public SelectList? Customers { get; init; }
    public SelectList? CostCenters { get; init; }
    public SelectList? ShipTos { get; init; }

    // Product (null when the master is not Product)
    public ProductLookups? Product { get; init; }

    /// <summary>Rates in force for the price book/date the form was opened with (edit only).</summary>
    public EffectiveRates? CurrentRates { get; init; }

    /// <summary>New accounts: each group's account type, so choosing another group selects its type.</summary>
    public IReadOnlyDictionary<int, int> GroupAccountTypes { get; init; } = new Dictionary<int, int>();

    /// <summary>Each city's state: choosing a city selects its state (frm_account_master.cmb_city_SelectedIndexChanged).</summary>
    public IReadOnlyDictionary<int, int> CityStates { get; init; } = new Dictionary<int, int>();

    public bool IsEdit => Input.Id > 0;
    public FieldMode Mode(string settingsKey) => Settings.ModeOf(settingsKey);
}

public sealed class ProductLookups
{
    public required IReadOnlyList<LookupItem> ProductTypes { get; init; }
    public required IReadOnlyList<LookupItem> Categories { get; init; }
    public required IReadOnlyList<LookupItem> ValuationMethods { get; init; }
    public required IReadOnlyList<LookupItem> Units { get; init; }
    public required IReadOnlyList<LookupItem> Taxes { get; init; }
    public required IReadOnlyList<LookupItem> PriceBooks { get; init; }
    public required IReadOnlyList<LookupItem> Warehouses { get; init; }
    public required IReadOnlyList<LookupItem> CostCenters { get; init; }

    public static SelectList Select(IReadOnlyList<LookupItem> items, int selected) => new(items, "Id", "Name", selected);
}

/// <summary>
/// Web replacement for frm_accountsearch + the family's master form (frm_costcenter_master, ...).
/// Derived controllers only name their <see cref="TreeMasterDefinition"/>.
/// </summary>
public abstract class TreeMasterController(ITreeMasterService service, ILookupRepository lookups) : Controller
{
    /// <summary>5 images of up to 2 MB plus the form.</summary>
    private const long MaxRequestBytes = 12 * 1024 * 1024;

    protected abstract TreeMasterDefinition Definition { get; }

    [HttpGet]
    public async Task<IActionResult> Index(int? group, string? q, MasterSearchField field, [FromServices] IMasterSettingsService masterSettings,
        CancellationToken ct, int page = 1, int size = TreeMasterService.PageSize)
    {
        var settings = await service.GetSettingsAsync(Definition, ct);
        // No search field chosen: the master's setting — by code, or by name or code.
        if (!Request.Query.ContainsKey("field"))
            field = settings.SearchByCode ? MasterSearchField.Code : MasterSearchField.NameOrCode;
        // Opened from the menu: Add Fields › Set Default Group (frm_accountsearch selects that node on load).
        if (group is null && string.IsNullOrWhiteSpace(q) && settings.DefaultGroupId > 0)
            group = settings.DefaultGroupId;
        return View("TreeIndex", new TreeIndexViewModel
        {
            Definition = Definition,
            // The settings' own title when it names the screen; a bare "Master" (saved so in some companies) or none
            // gives "Account Master", "Ship To Master", ...
            Title = settings.Title.Length > 0 && !settings.Title.Equals("Master", StringComparison.OrdinalIgnoreCase)
                ? settings.Title : Definition.DisplayName + " Master",
            Browse = await service.BrowseAsync(Definition, group, q, field, page, size, ct),
            Search = q,
            Field = field,
            SearchByCode = settings.SearchByCode,
            CanCustomize = masterSettings.CanCustomize
        });
    }

    /// <summary>Add Fields (frm_mastersettings): the master's custom fields, attachments and general settings.</summary>
    [HttpGet]
    public async Task<IActionResult> Fields([FromServices] IMasterSettingsService masterSettings, CancellationToken ct)
    {
        var result = await masterSettings.GetAsync(Definition, ct);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        return await FieldsViewAsync(masterSettings, result.Value!, ct);
    }

    [HttpPost]
    public async Task<IActionResult> Fields([Bind(Prefix = "Input")] MasterSettingsInput input, [FromServices] IMasterSettingsService masterSettings, CancellationToken ct)
    {
        var result = await masterSettings.SaveAsync(Definition, input, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated";
            return RedirectToAction(nameof(Fields));
        }
        if (result.Status == ResultStatus.Forbidden)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        foreach (var (key, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + key, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        return await FieldsViewAsync(masterSettings, input, ct);
    }

    /// <summary>A Combobox field's values (frm_custommaster, opened from Add Fields).</summary>
    [HttpGet]
    public async Task<IActionResult> FieldValues(int id, [FromServices] IMasterSettingsService masterSettings, CancellationToken ct)
    {
        var result = await masterSettings.ComboValuesAsync(Definition, id, ct);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(result.Status == ResultStatus.Forbidden ? nameof(Index) : nameof(Fields));
        }
        return await FieldValuesViewAsync(masterSettings, id, result.Value!, ct);
    }

    [HttpPost]
    public async Task<IActionResult> FieldValues(int id, [Bind(Prefix = "Values")] List<ComboValueInput> values, [FromServices] IMasterSettingsService masterSettings,
        CancellationToken ct)
    {
        var result = await masterSettings.SaveComboValuesAsync(Definition, id, values ?? [], ct);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Saved" : result.Error ?? "Not Saved";
        return RedirectToAction(result.Status == ResultStatus.Forbidden ? nameof(Index) : nameof(Fields));
    }

    private async Task<IActionResult> FieldsViewAsync(IMasterSettingsService masterSettings, MasterSettingsInput input, CancellationToken ct)
    {
        while (input.Custom.Count < MasterSettingsOptions.CustomFields) input.Custom.Add(new MasterSettingsField());
        while (input.Attachments.Count < MasterSettingsOptions.Attachments) input.Attachments.Add(new MasterSettingsField());
        ViewData["Title"] = $"{Definition.DisplayName} Master Settings";
        return View("MasterSettings", new MasterSettingsViewModel { Definition = Definition, Input = input, Groups = await masterSettings.GroupsAsync(Definition, ct) });
    }

    private async Task<IActionResult> FieldValuesViewAsync(IMasterSettingsService masterSettings, int column, IReadOnlyList<ComboValueInput> values, CancellationToken ct)
    {
        var settings = await masterSettings.GetAsync(Definition, ct);
        var name = settings.Value?.Custom.ElementAtOrDefault(column - 1)?.Name;
        ViewData["Title"] = "Combobox Values";
        return View("ComboValues", new ComboValuesViewModel
        {
            Definition = Definition, Column = column, FieldName = string.IsNullOrWhiteSpace(name) ? $"fcustom{column}" : name, Values = values
        });
    }

    /// <summary>Saved from a transaction screen's label (popup): hand the record back to it; null otherwise.</summary>
    private IActionResult? PopupSaved(int id, TreeMasterInput input) =>
        Manishee.Web.Infrastructure.MasterPopup.IsPopup(Request) && id > 0
            ? View(Manishee.Web.Infrastructure.MasterPopup.SavedView, new Manishee.Web.Infrastructure.MasterPopupSaved(id, input.Name?.Trim() ?? "", input.Code?.Trim() ?? ""))
            : null;

    /// <summary>
    /// A new account from the point of sale's New customer (popup, <c>from=pos</c>): it starts as a Customer in the
    /// Sundry Debtors group, a Normal Tax Payer, B2B (all can be changed), and the mobile number is required.
    /// </summary>
    private bool PosCustomer => ReferenceEquals(Definition, TreeMasters.Account) && Manishee.Web.Infrastructure.MasterPopup.IsFromPos(Request);

    /// <summary>The Sundry Debtors group (by name, as companies number their groups differently); 0 when there is none.</summary>
    private async Task<int> SundryDebtorsAsync(CancellationToken ct) =>
        (await service.ParentChoicesAsync(Definition, 0, ct))
            .FirstOrDefault(g => string.Equals(g.Name?.Trim(), "Sundry Debtors", StringComparison.OrdinalIgnoreCase))?.Id ?? 0;

    private async Task ApplyPosCustomerAsync(TreeMasterInput input, CancellationToken ct)
    {
        if (await SundryDebtorsAsync(ct) is > 0 and var debtors)
            input.ParentId = debtors;
        input.AccountTypeId = AccountTypes.Customer;
        input.TaxpayerId = AccountTypes.NormalTaxpayer;
        input.BusinessTypeId = AccountTypes.B2B;
    }

    /// <summary>frm_accountsearch Move: the ticked rows to another group; then that group is shown.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int[]? ids, int target, string? targetText, int? group, string? q, MasterSearchField field, int page, int size, CancellationToken ct)
    {
        // The searchable box posts "Name (Code)"; without script the hidden id stays 0, so resolve the text.
        if (target <= 0 && !string.IsNullOrWhiteSpace(targetText))
            target = MasterText.Resolve(targetText, (await service.ParentChoicesAsync(Definition, 0, ct)).Select(g => new MasterOption(g.Id, g.Name, g.Code)).ToList());
        var result = await service.MoveAsync(Definition, ids ?? [], target, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
        {
            TempData["Success"] = result.Value == 1 ? "Selected Account Moved" : $"{result.Value} selected rows moved";
            return RedirectToAction(nameof(Index), new { group = target, size });
        }
        TempData["Error"] = result.Error ?? result.FieldErrors.Values.FirstOrDefault() ?? "Not moved.";
        return RedirectToAction(nameof(Index), new { group, q, field, page, size });
    }

    /// <summary>frm_accountproperties ("Settings" on a row): Sort Group By (groups) and Inactive.</summary>
    [HttpGet]
    public async Task<IActionResult> Settings(int id, CancellationToken ct)
    {
        var result = await service.GetPropertiesAsync(Definition, id, ct);
        if (!result.Succeeded)
            return NotFound();
        ViewData["Title"] = $"{Definition.DisplayName} Settings";
        ViewData["Definition"] = Definition;
        return View("TreeSettings", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(int id, string? sortGroup, bool inactive, CancellationToken ct)
    {
        var result = await service.SavePropertiesAsync(Definition, id, sortGroup, inactive, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Status == ResultStatus.NotFound)
            return NotFound();
        var saved = await service.GetPropertiesAsync(Definition, id, ct);
        TempData["Success"] = "Saved Successfully";
        // Back to the group the row was opened from (a group's own list, to show its new order).
        return RedirectToAction(nameof(Index), new { group = saved.Value!.IsGroup ? saved.Value.Id : saved.Value.ParentId });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int parent, bool group, int customer, CancellationToken ct)
    {
        // Opened from a transaction screen, the "parent" is the settings' default (e.g. fdebitAccdef), which may be an
        // account rather than a group: use its group; nothing valid -> the root group.
        var groups = await service.ParentChoicesAsync(Definition, 0, ct);
        if (groups.All(g => g.Id != parent))
        {
            var given = parent > 0 ? await service.GetAsync(Definition, parent, ct) : null;
            parent = given is { Succeeded: true } && groups.Any(g => g.Id == given.Value!.ParentId)
                ? given.Value!.ParentId
                : groups.FirstOrDefault(g => g.ParentId < 0)?.Id ?? groups.FirstOrDefault()?.Id ?? 0;
        }
        var countries = await lookups.CountriesAsync(ct);
        // frm_costcenter_master selects the first country for a new record.
        var input = new TreeMasterInput { ParentId = parent, IsGroup = group, CountryId = countries.FirstOrDefault()?.Id ?? 0 };
        // A ship to added from an invoice belongs to the invoice's customer.
        if (Definition.AccountProfile is { LinkCustomer: true } && customer > 0 && !group)
            input.CustomerId = customer;
        if (Definition.AccountProfile is not null)
        {
            // frm_account_master.LoadDefault: the group's account type, Normal Tax Payer, B2B.
            input.AccountTypeId = (await service.GroupAccountTypesAsync(Definition, ct)).GetValueOrDefault(parent);
            if (!group)
            {
                input.TaxpayerId = AccountTypes.NormalTaxpayer;
                input.BusinessTypeId = AccountTypes.B2B;
            }
        }
        if (Definition.ProductProfile is not null)
        {
            // frm_product_master.LoadDefault: the group's product type, category and valuation 1, price book 1, and
            // Effect From the financial year's start (loaddate).
            var p = input.Product;
            p.ProductTypeId = (await service.GroupAccountTypesAsync(Definition, ct)).GetValueOrDefault(parent);
            p.CategoryId = ProductDefaults.CategoryId;
            p.ValuationMethodId = ProductDefaults.ValuationMethodId;
            var books = await lookups.PriceBooksAsync(ct);
            p.PriceBookId = books.Any(b => b.Id == ProductDefaults.PriceBookId) ? ProductDefaults.PriceBookId : books.FirstOrDefault()?.Id ?? 0;
            p.RateDate = await lookups.FinancialYearFromAsync(ct) ?? DateTime.Today;
        }
        if (PosCustomer && !group)
            await ApplyPosCustomerAsync(input, ct);
        return await FormAsync(input, record: null, ct);
    }

    [HttpPost]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] TreeMasterInput input, CancellationToken ct)
    {
        input.Id = 0;
        if (PosCustomer && !input.IsGroup && string.IsNullOrWhiteSpace(input.Mobile))
            ModelState.AddModelError("Input.Mobile", "Enter the mobile number");
        if (ModelState.IsValid)
        {
            var result = await service.CreateAsync(Definition, input, await ReadImagesAsync(ct), ct);
            if (result.Succeeded)
                return PopupSaved(result.Value, input) ?? Saved("Saved Successfully", input.ParentId);
            AddErrors(result);
        }
        return await FormAsync(input, record: null, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await service.GetAsync(Definition, id, ct);
        if (!result.Succeeded)
            return NotFound();

        var record = result.Value!;
        var settings = await service.GetSettingsAsync(Definition, ct);
        var input = new TreeMasterInput
        {
            Id = record.Id, ParentId = record.ParentId, IsGroup = record.IsGroup,
            Name = record.Text("fname"), Code = record.Text("fcode"), PrintName = record.Text("fprintname"),
            CountryCode = record.Text("fcountrycode"), Mobile = record.Text("fmobile"), Extension = record.Text("fextn"),
            Phone = record.Text("falterphone"), Email = record.Text("femail"), Address = record.Text("faddress"),
            Pin = record.Text("fpincode"), CityId = record.Int("fcity"), StateId = record.Int("fstate"),
            CountryId = record.Int("fcountry"), Gstin = record.Text("fGSTIN"), Pan = record.Text("fpan"),
            TamilName = record.Text("ftamilname"), IsActive = record.IsActive,
            Extra = Definition.ExtraField is { } extra ? record.Number(extra.Column) : null,
            AccountTypeId = record.Int("fAccounType"), TaxpayerId = record.Int("ftypeoftexpayer"),
            BusinessTypeId = record.Int("fbusinesstype"), CreditLimit = record.Number("fcreditlimit"),
            CreditDays = (int)record.Number("fcreditdays"), PaymentTermsId = record.Int("fPayTerms"),
            CustomerId = record.Int("fcustid"), CostCenterId = record.Int("fcostcenter"), ShipToId = record.Int("fshipto"),
            Custom = Enumerable.Range(0, 10).Select(i =>
            {
                var def = settings.CustomFields.FirstOrDefault(c => c.Index == i + 1);
                return (string?)(def is null ? record.Custom[i] : CustomFieldFormat.ToInput(def.Type, record.Custom[i]));
            }).ToList()
        };

        EffectiveRates? rates = null;
        if (Definition.ProductProfile is not null && record.IsGroup)
            input.Product.ProductTypeId = record.Int("fAccounType");
        if (Definition.ProductProfile is not null && !record.IsGroup)
        {
            var p = input.Product;
            p.ProductTypeId = record.Int("fAccounType");
            p.CategoryId = record.Int("fproductcategory");
            p.ValuationMethodId = record.Int("fValuationMethod");
            p.HsnCode = record.Text("fHSNCode");
            p.SalesTaxId = record.Int("ftax");
            p.PurchaseTaxId = record.Int("ftaxpurchase");
            p.WarehouseId = record.Int("fwarehouse");
            p.ReorderLevel = record.Number("fRoorder");
            p.Barcode = record.Text("fbarcode");
            p.Barcode2 = record.Text("fbarcode2");
            p.RateType = record.Int("fratetype");
            input.CostCenterId = record.Int("fcostcenter");

            if (await service.GetUnitConversionAsync(Definition, id, ct) is { } units)
            {
                p.BaseUnitId = units.BaseUnitId;
                p.PurchaseUnitId = units.PurchaseUnitId;
                p.SaleUnitId = units.SaleUnitId;
                p.ConversionUnitIds = units.ConversionUnitIds.ToList();
                p.ConversionValues = units.ConversionValues.Select((v, i) => units.ConversionUnitIds[i] == 0 ? (double?)null : v).ToList();
            }

            // The product's latest price book, and Effect From its last overall rate date (IRateMaster.GetLastDate), so
            // an update changes that rate row as on the desktop; no rates yet: the financial year's start (loaddate).
            p.PriceBookId = await service.LastPriceBookAsync(Definition, id, ct);
            if (p.PriceBookId == 0)
                p.PriceBookId = (await lookups.PriceBooksAsync(ct)).FirstOrDefault()?.Id ?? 0;
            p.RateDate = await service.LastRateDateAsync(Definition, id, p.PriceBookId, ct)
                ?? await lookups.FinancialYearFromAsync(ct) ?? DateTime.Today;
            rates = await service.GetEffectiveRatesAsync(Definition, id, p.PriceBookId, p.RateDate.Value, ct);
            if (rates.Selling is { } s) p.SellingRates = [s.Rate, s.Rate1, s.Rate2];
            if (rates.Buying is { } b) p.BuyingRates = [b.Rate, b.Rate1, b.Rate2];
            // The taxes shown are the rate rows' (frm_product_master loads cmb_tax / cmb_purchasetax from them).
            if ((rates.Buying ?? rates.Selling) is { } taxes)
            {
                p.SalesTaxId = taxes.SalesTaxId;
                p.PurchaseTaxId = taxes.PurchaseTaxId;
            }
        }
        return await FormAsync(input, record, ct, rates);
    }

    [HttpPost]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Input")] TreeMasterInput input, CancellationToken ct)
    {
        input.Id = id;
        var existing = await service.GetAsync(Definition, id, ct);
        if (!existing.Succeeded)
            return NotFound();

        if (ModelState.IsValid)
        {
            var result = await service.UpdateAsync(Definition, input, await ReadImagesAsync(ct), ct);
            if (result.Succeeded)
                return PopupSaved(id, input) ?? Saved("Updated Successfully", input.ParentId);
            if (result.Status == ResultStatus.NotFound)
                return NotFound();
            AddErrors(result);
        }
        return await FormAsync(input, existing.Value, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.GetAsync(Definition, id, ct);
        if (!result.Succeeded)
            return NotFound();

        var record = result.Value!;
        var count = await service.DeleteCountAsync(Definition, id, ct);
        IReadOnlyList<(string, string)> details = record.IsGroup
            ? [("Code", record.Text("fcode")), ("Will delete", $"this group and everything in it ({count} item{(count == 1 ? "" : "s")})")]
            : [("Code", record.Text("fcode")), ("Mobile", record.Text("fmobile")), ("GSTIN", record.Text("fGSTIN"))];
        ViewData["ReturnGroup"] = record.ParentId;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = record.IsGroup ? $"{Definition.DisplayName} Group" : Definition.DisplayName,
            Id = record.Id,
            Name = record.Text("fname"),
            Details = details
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var record = await service.GetAsync(Definition, id, ct);
        var result = await service.DeleteAsync(Definition, id, ct);
        if (result.Succeeded)
            TempData["Success"] = "Deleted Successfully";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index), new { group = record.Value?.ParentId });
    }

    /// <summary>Attachment slot image (404 when empty or the desktop placeholder).</summary>
    [HttpGet]
    public async Task<IActionResult> Image(int id, int slot, CancellationToken ct)
    {
        var bytes = await service.GetImageAsync(Definition, id, slot, ct);
        if (bytes is null)
            return NotFound();
        var type = bytes[0] switch { 0x89 => "image/png", 0x47 => "image/gif", 0x42 => "image/bmp", _ => "image/jpeg" };
        Response.Headers.CacheControl = "private, no-store";
        return File(bytes, type);
    }

    private async Task<IReadOnlyList<ImageChange>> ReadImagesAsync(CancellationToken ct)
    {
        var changes = new List<ImageChange>();
        for (var i = 1; i <= 5; i++)
        {
            byte[]? bytes = null;
            var file = Request.Form.Files[$"Image{i}"];
            if (file is { Length: > 0 })
            {
                if (file.Length > TreeMasterService.MaxImageBytes)
                    bytes = new byte[TreeMasterService.MaxImageBytes + 1];  // let the service report the size error
                else
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms, ct);
                    bytes = ms.ToArray();
                }
            }
            var remove = Request.Form[$"RemoveImage{i}"] == "true";
            if (bytes is not null || remove)
                changes.Add(new ImageChange(i, bytes, remove && bytes is null));
        }
        return changes;
    }

    private async Task<IActionResult> FormAsync(TreeMasterInput input, TreeMasterRecord? record, CancellationToken ct, EffectiveRates? currentRates = null)
    {
        var settings = await service.GetSettingsAsync(Definition, ct);
        while (input.Custom.Count < 10)
            input.Custom.Add("");

        var combos = new Dictionary<int, SelectList>();
        foreach (var field in settings.CustomFields.Where(f => f.Type == CustomFieldType.Combobox))
            combos[field.Index] = new SelectList(await service.ComboOptionsAsync(Definition, field.Index, ct), "Id", "Name", input.Custom[field.Index - 1]);

        var parents = await service.ParentChoicesAsync(Definition, input.Id, ct);
        ViewData["Title"] = $"{(input.Id > 0 ? "Edit" : "New")} {Definition.DisplayName}{(input.IsGroup ? " Group" : "")}";
        var profile = Definition.AccountProfile;
        async Task<SelectList?> Lookup(bool wanted, Func<CancellationToken, Task<IReadOnlyList<LookupItem>>> list, int selected) =>
            wanted ? new SelectList(await list(ct), "Id", "Name", selected) : null;

        return View("TreeForm", new TreeFormViewModel
        {
            AccountTypes = await Lookup(profile is not null, lookups.AccountTypesAsync, input.AccountTypeId),
            Taxpayers = await Lookup(profile is not null && !input.IsGroup, lookups.TaxpayersAsync, input.TaxpayerId),
            BusinessTypes = await Lookup(profile is not null && !input.IsGroup, lookups.BusinessTypesAsync, input.BusinessTypeId),
            PaymentTerms = await Lookup(profile is not null && !input.IsGroup, lookups.PaymentTermsAsync, input.PaymentTermsId),
            Customers = await Lookup(profile is { LinkCustomer: true } && !input.IsGroup, lookups.AccountsAsync, input.CustomerId),
            CostCenters = await Lookup(profile is { LinkCostCenterAndShipTo: true } && !input.IsGroup, lookups.CostCentersAsync, input.CostCenterId),
            ShipTos = await Lookup(profile is { LinkCostCenterAndShipTo: true } && !input.IsGroup, lookups.ShipTosAsync, input.ShipToId),
            // Groups use the product types only (the group form shows Product Type, as frm_product_master does).
            Product = Definition.ProductProfile is null ? null : new ProductLookups
            {
                ProductTypes = await lookups.ProductTypesAsync(ct),
                Categories = await lookups.ProductCategoriesAsync(ct),
                ValuationMethods = await lookups.ValuationMethodsAsync(ct),
                Units = await lookups.UnitsAsync(ct),
                Taxes = await lookups.TaxesAsync(ct),
                PriceBooks = await lookups.PriceBooksAsync(ct),
                Warehouses = await lookups.WarehousesAsync(ct),
                CostCenters = await lookups.CostCentersAsync(ct)
            },
            CurrentRates = currentRates,
            GroupAccountTypes = (profile is not null || Definition.ProductProfile is not null) && input.Id == 0
                ? await service.GroupAccountTypesAsync(Definition, ct) : new Dictionary<int, int>(),
            CityStates = Definition.HasContactFields && !input.IsGroup ? await lookups.CityStatesAsync(ct) : new Dictionary<int, int>(),
            Definition = Definition,
            Settings = settings,
            Input = input,
            Record = record,
            Parents = new SelectList(parents, nameof(TreeNodeItem.Id), nameof(TreeNodeItem.Name), input.ParentId),
            Cities = new SelectList(await lookups.CitiesAsync(ct), "Id", "Name", input.CityId),
            States = new SelectList(await lookups.StatesAsync(ct), "Id", "Name", input.StateId),
            Countries = new SelectList(await lookups.CountriesAsync(ct), "Id", "Name", input.CountryId),
            ComboOptions = combos
        });
    }

    private void AddErrors(Result result)
    {
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError(field.Length == 0 ? "" : field.StartsWith("Image", StringComparison.Ordinal) ? field : "Input." + field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
    }

    private IActionResult Saved(string message, int group)
    {
        TempData["Success"] = message;
        return RedirectToAction(nameof(Index), new { group });
    }
}

/// <summary>Web replacement for frm_accountsearch("4") + frm_costcenter_master.</summary>
public sealed class CostCenterController(ITreeMasterService service, ILookupRepository lookups)
    : TreeMasterController(service, lookups)
{
    protected override TreeMasterDefinition Definition => TreeMasters.CostCenter;
}

public sealed class RatesViewModel
{
    public required RateSheet Sheet { get; init; }
    public required RateSheetInput Input { get; init; }
    public required IReadOnlyList<LookupItem> PriceBooks { get; init; }
    public required IReadOnlyList<LookupItem> Taxes { get; init; }

    /// <summary>Account-wise: type-to-search list (one shared datalist instead of 3,400 options per row).</summary>
    public IReadOnlyList<LookupItem> Accounts { get; init; } = [];
    public IReadOnlyList<LookupItem> CostCenters { get; init; } = [];

    /// <summary>Blank rows offered for new account / cost center rates.</summary>
    public const int SpareRows = 5;

    /// <summary>The account box text: "Name (Code)" (the lookup already joins the code to the name).</summary>
    public static string AccountText(LookupItem a) => a.Name;
}

/// <summary>
/// Web replacement for frm_accountsearch("3") + frm_product_master (with unit conversion and rates), and
/// frm_rate_master (Rates actions: account-wise / cost-center-wise / overall rates per price book and date).
/// </summary>
public sealed class ProductMasterController(ITreeMasterService service, ILookupRepository lookups, IRateService rateService)
    : TreeMasterController(service, lookups)
{
    private readonly ILookupRepository _lookups = lookups;

    protected override TreeMasterDefinition Definition => TreeMasters.Product;

    [HttpGet]
    public async Task<IActionResult> Rates(int id, int? book, DateTime? date, CancellationToken ct)
    {
        var result = await rateService.GetAsync(id, book, date, ct);
        return result.Succeeded ? await RatesView(result.Value!, result.Value!.Input, ct) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Rates(int id, [Bind(Prefix = "Sheet")] RateSheetInput sheet, CancellationToken ct)
    {
        sheet.ProductId = id;
        ResolveAccounts(sheet, await _lookups.AccountsAsync(ct));
        if (ModelState.IsValid)
        {
            var saved = await rateService.SaveAsync(sheet, ct);
            if (saved.Succeeded)
            {
                TempData["Success"] = "Rates saved";
                return RedirectToAction(nameof(Rates), new { id, book = sheet.PriceBookId, date = sheet.Date?.ToString("yyyy-MM-dd") });
            }
            if (saved.Status == ResultStatus.NotFound)
                return NotFound();
            foreach (var (field, message) in saved.FieldErrors)
                ModelState.AddModelError("Sheet." + field, message);
            if (saved.Error is not null)
                ModelState.AddModelError("", saved.Error);
        }
        var info = await rateService.GetAsync(id, sheet.PriceBookId, sheet.Date, ct);
        return info.Succeeded ? await RatesView(info.Value!, sheet, ct) : NotFound();
    }

    /// <summary>Account-wise rows post the account's "Name (Code)" (or its name / code) from the datalist.</summary>
    private static void ResolveAccounts(RateSheetInput sheet, IReadOnlyList<LookupItem> accounts)
    {
        // The lookup's names already carry " (Code)": match the whole text first, then the plain name or the code.
        // (When accounts search by code the text is "Code (Name)": the two parts come out swapped, and the whole
        // text, the name alone and the code alone still each find the account.)
        var options = accounts.Select(a =>
        {
            var open = a.Name.LastIndexOf(" (", StringComparison.Ordinal);
            var hasCode = open > 0 && a.Name.EndsWith(')');
            return new MasterOption(a.Id, hasCode ? a.Name[..open] : a.Name, hasCode ? a.Name[(open + 2)..^1] : "");
        }).ToList();
        foreach (var row in sheet.Selling.Concat(sheet.Buying))
        {
            if (row.PartyText is null)
                continue;
            var text = row.PartyText.Trim();
            row.PartyId = text.Length == 0 ? 0 : MasterText.Resolve(text, options) is var accountId and > 0 ? accountId
                : -1;  // typed something that is not a list entry -> "Select Account"
        }
    }

    private async Task<IActionResult> RatesView(RateSheet sheet, RateSheetInput input, CancellationToken ct)
    {
        ViewData["Title"] = $"Rates - {sheet.ProductName}";
        return View("Rates", new RatesViewModel
        {
            Sheet = sheet,
            Input = input,
            PriceBooks = await _lookups.PriceBooksAsync(ct),
            Taxes = await _lookups.TaxesAsync(ct),
            Accounts = sheet.Scope == RateScope.Account ? await _lookups.AccountsAsync(ct) : [],
            CostCenters = sheet.Scope == RateScope.CostCenter ? await _lookups.CostCentersAsync(ct) : []
        });
    }
}

/// <summary>
/// Web replacement for frm_accountsearch("1") + frm_account_master. Routed as /AccountMaster:
/// AccountController is the sign-in controller.
/// </summary>
public sealed class AccountMasterController(ITreeMasterService service, ILookupRepository lookups)
    : TreeMasterController(service, lookups)
{
    protected override TreeMasterDefinition Definition => TreeMasters.Account;
}

/// <summary>Web replacement for frm_accountsearch("2") + frm_shipto_master.</summary>
public sealed class ShipToController(ITreeMasterService service, ILookupRepository lookups)
    : TreeMasterController(service, lookups)
{
    protected override TreeMasterDefinition Definition => TreeMasters.ShipTo;
}

/// <summary>Web replacement for frm_accountsearch("5") + frm_warehouse_master.</summary>
public sealed class WarehouseController(ITreeMasterService service, ILookupRepository lookups)
    : TreeMasterController(service, lookups)
{
    protected override TreeMasterDefinition Definition => TreeMasters.Warehouse;
}
