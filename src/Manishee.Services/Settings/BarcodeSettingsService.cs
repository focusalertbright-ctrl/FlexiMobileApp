using System.Globalization;
using Manishee.Data.Settings;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Settings;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>What the Barcode Settings screen shows.</summary>
public sealed class BarcodeSettingsEdit
{
    public required IReadOnlyList<BarcodeLayout> Layouts { get; init; }
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public required IReadOnlyList<string> ProductColumns { get; init; }
    public required IReadOnlyList<BarcodeFileItem> Files { get; init; }

    /// <summary>The voucher types the file part offers (LoadVoucherType: the licensed list).</summary>
    public required IReadOnlyList<LookupItem> FileVoucherTypes { get; init; }
}

/// <summary>A voucher's label sheet: the layout it is printed with and its labels (one per unit of each product line).</summary>
public sealed record BarcodeSheet(BarcodeLayout Layout, IReadOnlyList<BarcodeLabel> Labels, IReadOnlyList<BarcodeLayout> Choices);

public interface IBarcodeSettingsService
{
    /// <summary>The Master menu item "Barcode Settings": its view right; the administrator has every right.</summary>
    bool CanView { get; }
    bool CanAdd { get; }
    bool CanEdit { get; }
    bool CanDelete { get; }

    Task<BarcodeSettingsEdit> GetAsync(string? fileSearch, CancellationToken ct = default);

    /// <summary>frm_barcodesetting btn_save_Click: the layouts grid (new, changed and deleted rows).</summary>
    Task<Result> SaveLayoutsAsync(IReadOnlyList<BarcodeLayout> rows, CancellationToken ct = default);

    Task<Result<BarcodeFile>> FileAsync(int id, CancellationToken ct = default);

    /// <summary>btn_filesve_Click: a file saved under its name for a voucher type (new or changed).</summary>
    Task<Result<int>> SaveFileAsync(BarcodeFile file, CancellationToken ct = default);

    /// <summary>The voucher types with a layout (the voucher's Barcode button shows only for them).</summary>
    Task<IReadOnlySet<int>> VoucherTypesWithLayoutAsync(CancellationToken ct = default);

    /// <summary>
    /// frm_salinv btn_barcode_Click → frm_BrQr: the labels of a saved voucher with its type's layout (the first, or the one
    /// chosen). Needs the voucher's "print" right ("You dont have rights to barcode this ...").
    /// </summary>
    Task<Result<BarcodeSheet>> SheetAsync(VoucherDefinition type, int voucherId, int layoutId, CancellationToken ct = default);
}

/// <summary>
/// Master › Barcode Settings (frm_barcodesetting) and the vouchers' Barcode button (frm_BrQr). Rights as everywhere: the
/// administrator has all of them, other users what their role grants ("Barcode Settings,view/add/edit/delete"; a voucher's
/// labels need its "print").
/// </summary>
public sealed class BarcodeSettingsService(IBarcodeSettingsRepository repository, IVoucherTypeChoices voucherTypes, ICurrentUser user) : IBarcodeSettingsService
{
    public const string RightsItem = "Barcode Settings";

    /// <summary>fl_barcode columns are varchar(50); fl_barcodefile.ffilename too.</summary>
    public const int MaxText = 50;

    /// <summary>The largest label file taken (the desktop reads any XML file whole).</summary>
    public const int MaxFileBytes = 5 * 1024 * 1024;

    public bool CanView => user.HasRight(RightsItem, "view");
    public bool CanAdd => user.HasRight(RightsItem, "add");
    public bool CanEdit => user.HasRight(RightsItem, "edit");
    public bool CanDelete => user.HasRight(RightsItem, "delete");

    public async Task<BarcodeSettingsEdit> GetAsync(string? fileSearch, CancellationToken ct = default)
    {
        var layouts = await repository.LayoutsAsync(ct);
        // getsetting shows each layout's name as its voucher type's abbreviation (fvoucherabr) where the type has one.
        var abbreviations = await repository.VoucherAbbreviationsAsync(ct);
        foreach (var l in layouts.Where(l => string.IsNullOrWhiteSpace(l.Name)))
            l.Name = abbreviations.GetValueOrDefault(l.VoucherType) ?? "";
        return new BarcodeSettingsEdit
        {
            Layouts = layouts,
            VoucherTypes = await repository.VoucherTypesAsync(ct),
            ProductColumns = await repository.ProductColumnsAsync(ct),
            Files = await repository.FilesAsync(fileSearch, ct),
            FileVoucherTypes = await voucherTypes.ListAsync(ct)
        };
    }

    public async Task<Result> SaveLayoutsAsync(IReadOnlyList<BarcodeLayout> rows, CancellationToken ct = default)
    {
        if (!CanView)
            return Result.Forbidden("You dont have rights to change the Barcode Settings");
        var stored = (await repository.LayoutsAsync(ct)).ToDictionary(l => l.Id);
        var errors = new Dictionary<string, string>();
        void Error(string key, string message) => errors.TryAdd(key, message);
        var deleted = new List<int>();
        var writes = new List<BarcodeLayout>();
        var voucherIds = (await repository.VoucherTypesAsync(ct)).Select(v => v.Id).ToHashSet();
        var productColumns = (await repository.ProductColumnsAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var names = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var at = $"Layouts[{i}]";
            if (r.Id > 0 && !stored.ContainsKey(r.Id))
                continue;   // removed meanwhile
            if (r.Remove)
            {
                if (r.Id > 0)
                {
                    if (!CanDelete)
                        return Result.Forbidden("You dont have rights to delete this layout");
                    deleted.Add(r.Id);
                }
                continue;
            }
            if (r.IsBlank)
                continue;
            static string T(string? s) => s?.Trim() ?? "";
            (r.Name, r.Width, r.Height, r.LeftMargin, r.Gap) = (T(r.Name), T(r.Width), T(r.Height), T(r.LeftMargin), T(r.Gap));
            (r.Columns, r.MainColumn, r.Customize1, r.Customize2) = (T(r.Columns), T(r.MainColumn), T(r.Customize1), T(r.Customize2));

            if (r.VoucherType == 0 || !voucherIds.Contains(r.VoucherType))
                Error($"{at}.VoucherType", "Select the Voucher Type.");
            if (r.Name!.Length == 0)
                Error($"{at}.Name", "Enter the Layout Name.");
            else if (r.Name.Length > MaxText)
                Error($"{at}.Name", $"At most {MaxText} characters.");
            // "Duplicate data found in Barlname column: X already inserted"
            else if (!names.TryAdd(r.Name, i))
                Error($"{at}.Name", $"Duplicate data found in Barlname column: {r.Name} already inserted");
            // Width, Height, Left Margin, Gap, Column: "Cell value cannot be empty." / "Please enter a valid number."
            foreach (var (field, value) in new[] { ("Width", r.Width), ("Height", r.Height), ("LeftMargin", r.LeftMargin), ("Gap", r.Gap), ("Columns", r.Columns) })
            {
                if (value!.Length == 0)
                    Error($"{at}.{field}", "Cell value cannot be empty.");
                else if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) || !double.IsFinite(n) || n < 0 || value.Length > MaxText)
                    Error($"{at}.{field}", "Please enter a valid number.");
                else if (field is "Width" or "Height" or "Columns" && n <= 0)
                    Error($"{at}.{field}", "Enter a number above 0.");
                else if (field == "Columns" && (n != Math.Floor(n) || n > 20))
                    Error($"{at}.{field}", "Enter a whole number of labels per row (1-20).");
            }
            if (r.MainColumn!.Length > 0 && !BarcodeFields.MainColumns.Contains(r.MainColumn, StringComparer.OrdinalIgnoreCase))
                Error($"{at}.MainColumn", "Select one of the list's fields.");
            foreach (var (field, value) in new[] { ("Customize1", r.Customize1), ("Customize2", r.Customize2) })
                if (value!.Length > 0 && !productColumns.Contains(value) && BarcodeRate.Parse(value) is null)
                    Error($"{at}.{field}", "Select one of the list's fields.");

            if (r.Id > 0)
            {
                var old = stored[r.Id];
                var changed = old.VoucherType != r.VoucherType || new[] { (old.Name, r.Name), (old.Width, r.Width), (old.Height, r.Height), (old.LeftMargin, r.LeftMargin),
                    (old.Gap, r.Gap), (old.Columns, r.Columns), (old.MainColumn, r.MainColumn), (old.Customize1, r.Customize1), (old.Customize2, r.Customize2) }
                    .Any(p => (p.Item1 ?? "") != (p.Item2 ?? ""));
                if (!changed)
                    continue;
                if (!CanEdit)
                    return Result.Forbidden("You dont have rights to edit this layout");
            }
            else if (!CanAdd)
                return Result.Forbidden("You dont have rights to save this layout");
            writes.Add(r);
        }
        if (errors.Count > 0)
            return Result.Invalid(errors);
        if (writes.Count == 0 && deleted.Count == 0)
            return Result.Ok();
        await repository.SaveLayoutsAsync(writes, deleted, ct);
        return Result.Ok();
    }

    public async Task<Result<BarcodeFile>> FileAsync(int id, CancellationToken ct = default)
    {
        if (!CanView)
            return Result<BarcodeFile>.From(Result.Forbidden("You dont have rights to view the Barcode Settings"));
        return await repository.FileAsync(id, ct) is { } file ? Result<BarcodeFile>.Ok(file) : Result<BarcodeFile>.From(Result.NotFound("File not found."));
    }

    public async Task<Result<int>> SaveFileAsync(BarcodeFile file, CancellationToken ct = default)
    {
        var isEdit = file.Id > 0;
        // (The desktop's add / edit checks on this button are commented out; the web keeps them, as the user asked.)
        if (isEdit ? !CanEdit : !CanAdd)
            return Result<int>.From(Result.Forbidden($"You dont have rights to {(isEdit ? "edit" : "save")} this Name"));
        var stored = isEdit ? await repository.FileAsync(file.Id, ct) : null;
        if (isEdit && stored is null)
            return Result<int>.From(Result.NotFound("File not found."));
        file.Name = file.Name?.Trim() ?? "";
        var errors = new Dictionary<string, string>();
        if (file.Name.Equals("DEFAULT", StringComparison.OrdinalIgnoreCase))
            errors["Name"] = "This name is not allowed";
        else if (file.Name.Length == 0)
            errors["Name"] = "Enter Name";
        else if (file.Name.Length > MaxText)
            errors["Name"] = $"At most {MaxText} characters.";
        // Editing without choosing again keeps the stored file.
        if (string.IsNullOrEmpty(file.Content) && stored is not null)
        {
            file.Content = stored.Content;
            file.FileName = stored.FileName;
        }
        if (string.IsNullOrEmpty(file.Content))
            errors["Content"] = "Choose File";
        if (file.VoucherType == 0 || (await voucherTypes.ListAsync(ct)).All(v => v.Id != file.VoucherType))
            errors["VoucherType"] = "Select VoucherType";
        if (!errors.ContainsKey("Name") && await repository.FileNameExistsAsync(file.Name, file.Id, ct))
            errors["Name"] = "Duplicate Name Found !!!!!";
        if (errors.Count > 0)
            return Result<int>.From(Result.Invalid(errors));
        var id = await repository.SaveFileAsync(file, ct);
        return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Conflict("Save Failed"));
    }

    public async Task<IReadOnlySet<int>> VoucherTypesWithLayoutAsync(CancellationToken ct = default) =>
        (await repository.LayoutsAsync(ct)).Select(l => l.VoucherType).ToHashSet();

    public async Task<Result<BarcodeSheet>> SheetAsync(VoucherDefinition type, int voucherId, int layoutId, CancellationToken ct = default)
    {
        if (!user.HasRight(type.RightsItem, "print"))
            return Result<BarcodeSheet>.From(Result.Forbidden($"You dont have rights to barcode this {type.NumberLabel}."));
        var layouts = (await repository.LayoutsAsync(ct)).Where(l => l.VoucherType == type.Index).ToList();
        if (layouts.Count == 0)
            return Result<BarcodeSheet>.From(Result.NotFound($"No barcode layout is set for {type.Title}: add one in Admin › Barcode Settings."));
        var layout = layouts.FirstOrDefault(l => l.Id == layoutId) ?? layouts[0];
        if (string.IsNullOrWhiteSpace(layout.MainColumn) || !BarcodeFields.MainColumns.Contains(layout.MainColumn, StringComparer.OrdinalIgnoreCase))
            return Result<BarcodeSheet>.From(Result.Conflict($"Choose the MainColumn of the {layout.Name} layout in Admin › Barcode Settings (the field the barcode encodes)."));
        var lines = await repository.VoucherLinesAsync(type.Index, voucherId, ct);
        // frm_BrQr: "product is empty" - nothing to label.
        if (lines.Count == 0)
            return Result<BarcodeSheet>.From(Result.Conflict("product is empty: this voucher has no product lines to label."));

        var productIds = lines.Select(l => l.ProductId).Distinct().ToList();
        var columns = (await repository.ProductColumnsAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var codes = await repository.ProductFieldAsync(productIds, layout.MainColumn.Trim(), ct);
        var fields = new Dictionary<string, IReadOnlyDictionary<int, string>>(StringComparer.OrdinalIgnoreCase);
        async Task<string> Line(string? field, BarcodeLine l)
        {
            field = field?.Trim() ?? "";
            if (field.Length == 0)
                return "";
            if (BarcodeRate.Parse(field) is { } rate)
                return await repository.RateAsync(rate, l.ProductId, l.PartyId, l.CostCenterId, ct);
            if (!columns.Contains(field))
                return "";
            if (!fields.TryGetValue(field, out var values))
                fields[field] = values = await repository.ProductFieldAsync(productIds, field, ct);
            return values.GetValueOrDefault(l.ProductId) ?? "";
        }
        var labels = new List<BarcodeLabel>();
        foreach (var l in lines)
        {
            var code = codes.GetValueOrDefault(l.ProductId) ?? "";
            if (code.Length == 0)
                return Result<BarcodeSheet>.From(Result.Conflict($"product is empty: a product of this voucher has no {layout.MainColumn} to print as its barcode."));
            var label = new BarcodeLabel(code, await Line(layout.Customize1, l), await Line(layout.Customize2, l));
            // One label per unit (frm_BrQr: for j < quantity).
            var count = (int)Math.Round(Math.Abs(l.Quantity), MidpointRounding.AwayFromZero);
            if (labels.Count + count > 5000)
                return Result<BarcodeSheet>.From(Result.Conflict("More than 5000 labels: print them in parts."));
            labels.AddRange(Enumerable.Repeat(label, count));
        }
        return Result<BarcodeSheet>.Ok(new BarcodeSheet(layout, labels, layouts));
    }
}
