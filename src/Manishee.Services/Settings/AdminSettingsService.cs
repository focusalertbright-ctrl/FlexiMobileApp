using System.Text;
using Manishee.Data.Settings;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>What WhatsApp / Email Print Settings show for a voucher type.</summary>
public sealed class SenderInput
{
    public int VoucherType { get; set; }

    /// <summary>WhatsApp: Token; Email Print Settings: Username.</summary>
    public string? First { get; set; }

    /// <summary>WhatsApp: Phone Id; Email Print Settings: Password.</summary>
    public string? Second { get; set; }

    /// <summary>Email Print Settings: Google Drive.</summary>
    public string? Extra { get; set; }
    public bool Active { get; set; } = true;
}

/// <summary>Print Settings Manual's form.</summary>
public sealed class PrintSettingInput
{
    public int Id { get; set; }
    public int VoucherType { get; set; }
    public string? Name { get; set; }
    public bool Active { get; set; } = true;
    public bool IsDefault { get; set; } = true;
}

/// <summary>An uploaded layout file (Choose Files).</summary>
public sealed record LayoutFile(string FileName, byte[] Content);

public interface IAdminSettingsService
{
    bool CanView(string rightsItem);

    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);

    Task<InventorySettingsRow> InventorySettingsAsync(CancellationToken ct = default);

    /// <summary>frm_inventorysettings.btn_update_Click: Decimal is required, 0 to 6.</summary>
    Task<Result> SaveInventorySettingsAsync(string? decimals, InventorySettingsRow row, CancellationToken ct = default);

    /// <summary>LoadingMethod: the voucher type's account, else the first one saved for any voucher type (active).</summary>
    Task<SenderInput> SenderAsync(bool whatsApp, int voucherType, CancellationToken ct = default);
    Task<Result> SaveSenderAsync(bool whatsApp, SenderInput input, CancellationToken ct = default);

    Task<IReadOnlyList<PrintSettingRow>> PrintSettingsAsync(string? search, CancellationToken ct = default);
    Task<PrintSettingRow?> PrintSettingAsync(int id, CancellationToken ct = default);

    /// <summary>frm_Mprintsetting.btn_save_Click.</summary>
    Task<Result<int>> SavePrintSettingAsync(PrintSettingInput input, LayoutFile? file, CancellationToken ct = default);
}

/// <summary>Admin › Inventory Settings, WhatsApp, Email Print Settings and Print Settings Manual.</summary>
public sealed class AdminSettingsService(IAdminSettingsRepository repository, IVoucherTypeChoices voucherTypes, ICurrentUser user) : IAdminSettingsService
{
    public const string InventoryRight = "InventorySettings", WhatsAppRight = "WhatsApp", EmailPrintRight = "Email Print Settings",
        PrintManualRight = "Print Settings Manual";

    public bool CanView(string rightsItem) => user.HasRight(rightsItem, "view");

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => voucherTypes.ListAsync(ct);

    public Task<InventorySettingsRow> InventorySettingsAsync(CancellationToken ct = default) => repository.InventorySettingsAsync(ct);

    public async Task<Result> SaveInventorySettingsAsync(string? decimals, InventorySettingsRow row, CancellationToken ct = default)
    {
        var text = decimals?.Trim() ?? "";
        if (text.Length == 0)
            return Result.Invalid(nameof(InventorySettingsRow.Decimal), "Enter Decimal");
        if (!int.TryParse(text, out var dec))
            return Result.Invalid(nameof(InventorySettingsRow.Decimal), "Please enter valid decimal");
        if (dec > 6)
            return Result.Invalid(nameof(InventorySettingsRow.Decimal), "decimal cannot be exceed more than 6");
        if (dec < 0)
            return Result.Invalid(nameof(InventorySettingsRow.Decimal), "negative decimal value");
        row.Decimal = dec;
        await repository.SaveInventorySettingsAsync(row, ct);
        return Result.Ok();
    }

    public async Task<SenderInput> SenderAsync(bool whatsApp, int voucherType, CancellationToken ct = default)
    {
        var input = new SenderInput { VoucherType = voucherType };
        if (voucherType <= 0)
            return input;
        var (own, any) = await repository.SenderAsync(whatsApp, voucherType, ct);
        var s = own ?? any;
        if (s is not null)
        {
            input.First = s.First;
            input.Second = s.Second;
            input.Extra = s.Extra;
            input.Active = own?.Active ?? true;
        }
        return input;
    }

    public async Task<Result> SaveSenderAsync(bool whatsApp, SenderInput input, CancellationToken ct = default)
    {
        if (input.VoucherType <= 0)
            return Result.Invalid(nameof(SenderInput.VoucherType), "Select Voucher Name");
        var first = input.First?.Trim() ?? "";
        var second = input.Second?.Trim() ?? "";
        if (first.Length == 0)
            return Result.Invalid(nameof(SenderInput.First), whatsApp ? "Please Enter Token" : "Please Enter Username");
        if (second.Length == 0)
            return Result.Invalid(nameof(SenderInput.Second), whatsApp ? "Please Enter Phone Id" : "Please Enter Password");
        await repository.SaveSenderAsync(whatsApp, input.VoucherType, new SenderSettings(first, second, input.Active, whatsApp ? "" : input.Extra?.Trim() ?? ""), ct);
        return Result.Ok();
    }

    public Task<IReadOnlyList<PrintSettingRow>> PrintSettingsAsync(string? search, CancellationToken ct = default) => repository.PrintSettingsAsync(search, ct);

    public Task<PrintSettingRow?> PrintSettingAsync(int id, CancellationToken ct = default) => repository.PrintSettingAsync(id, ct);

    public async Task<Result<int>> SavePrintSettingAsync(PrintSettingInput input, LayoutFile? file, CancellationToken ct = default)
    {
        static Result<int> Bad(string field, string message) => Result<int>.From(Result.Invalid(field, message));
        var existing = input.Id > 0 ? await repository.PrintSettingAsync(input.Id, ct) : null;
        if (input.Id > 0 && existing is null)
            return Result<int>.From(Result.NotFound("Print setting not found."));

        // A layout designed in Print Settings keeps its name, voucher type and file: only Active / Set Default change.
        if (existing is { Flag: 2 })
        {
            await repository.SetPrintSettingFlagsAsync(existing.Id, input.IsDefault, input.Active, ct);
            return Result<int>.Ok(existing.Id);
        }

        var name = input.Name?.Trim() ?? "";
        // "Default" keeps its name and voucher type (the box is read-only).
        if (existing is not null && existing.Name == "Default")
        {
            name = "Default";
            input.VoucherType = existing.VoucherType;
        }
        if (name.Equals("DEFAULT", StringComparison.OrdinalIgnoreCase))
            name = "Default";
        if (name.Length == 0)
            return Bad(nameof(PrintSettingInput.Name), "Enter Name");

        string? layout = null;
        if (file is not null)
        {
            if (!Path.GetExtension(file.FileName).Equals(".xml", StringComparison.OrdinalIgnoreCase))
                return Bad("File", "File must be XML file");
            layout = Encoding.UTF8.GetString(file.Content);
        }
        if (layout is null && existing is not { HasContent: true })
            return Bad("File", "Choose File");

        if (input.VoucherType <= 0)
            return Bad(nameof(PrintSettingInput.VoucherType), "Please select vouchertype");
        if (await repository.PrintSettingNameExistsAsync(name, input.VoucherType, input.Id, ct))
            return Bad(nameof(PrintSettingInput.Name), "Duplicate Name Found !!!!!");

        var flag = name == "Default" ? 0 : 1;
        var id = await repository.SavePrintSettingAsync(input.Id, input.VoucherType, name, layout, file?.FileName, flag, input.IsDefault, input.Active, ct);
        return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Conflict(input.Id > 0 ? "Update Failed" : "Save Failed"));
    }
}
