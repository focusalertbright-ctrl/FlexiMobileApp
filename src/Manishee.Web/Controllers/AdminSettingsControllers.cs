using Manishee.Data.Settings;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>Admin › Inventory Settings (frm_inventorysettings).</summary>
public sealed class InventorySettingsController(IAdminSettingsService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!service.CanView(AdminSettingsService.InventoryRight))
            return Forbid();
        var row = await service.InventorySettingsAsync(ct);
        return Show(row, row.Decimal.ToString());
    }

    [HttpPost]
    public async Task<IActionResult> Index(InventorySettingsRow row, string? decimals, CancellationToken ct)
    {
        if (!service.CanView(AdminSettingsService.InventoryRight))
            return Forbid();
        var result = await service.SaveInventorySettingsAsync(decimals, row, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated";
            return RedirectToAction(nameof(Index));
        }
        AdminSettingsErrors.Add(ModelState, result);
        return Show(row, decimals);
    }

    private ViewResult Show(InventorySettingsRow row, string? decimals)
    {
        ViewData["Title"] = "Inventory Settings";
        ViewData["Decimals"] = decimals;
        return View("~/Views/AdminSettings/Inventory.cshtml", row);
    }
}

public sealed class SenderViewModel
{
    public required bool WhatsApp { get; init; }
    public required SenderInput Input { get; init; }
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public string Title => WhatsApp ? "WhatsApp Settings" : "Email Print Settings";
    public string Controller => WhatsApp ? "WhatsApp" : "EmailPrintSettings";
}

/// <summary>Admin › WhatsApp (frm_whatsapp): a voucher type's WhatsApp token and phone id.</summary>
public sealed class WhatsAppController(IAdminSettingsService service) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(int? type, CancellationToken ct) => SenderPages.GetAsync(this, service, true, type, ct);

    [HttpPost]
    public Task<IActionResult> Index([Bind(Prefix = "Input")] SenderInput input, CancellationToken ct) => SenderPages.PostAsync(this, service, true, input, ct);
}

/// <summary>Admin › Email Print Settings (frm_emailprintsettings): a voucher type's mail account and Google Drive.</summary>
public sealed class EmailPrintSettingsController(IAdminSettingsService service) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(int? type, CancellationToken ct) => SenderPages.GetAsync(this, service, false, type, ct);

    [HttpPost]
    public Task<IActionResult> Index([Bind(Prefix = "Input")] SenderInput input, CancellationToken ct) => SenderPages.PostAsync(this, service, false, input, ct);
}

internal static class SenderPages
{
    private static string Right(bool whatsApp) => whatsApp ? AdminSettingsService.WhatsAppRight : AdminSettingsService.EmailPrintRight;

    /// <summary>Choosing the Voucher Name loads its account (com_vind_Leave → LoadingMethod).</summary>
    public static async Task<IActionResult> GetAsync(Controller c, IAdminSettingsService service, bool whatsApp, int? type, CancellationToken ct)
    {
        if (!service.CanView(Right(whatsApp)))
            return c.Forbid();
        return await ShowAsync(c, service, whatsApp, await service.SenderAsync(whatsApp, type ?? 0, ct), ct);
    }

    public static async Task<IActionResult> PostAsync(Controller c, IAdminSettingsService service, bool whatsApp, SenderInput input, CancellationToken ct)
    {
        if (!service.CanView(Right(whatsApp)))
            return c.Forbid();
        var result = await service.SaveSenderAsync(whatsApp, input, ct);
        if (result.Succeeded)
        {
            c.TempData["Success"] = "Saved Sucessfully";
            return c.RedirectToAction("Index");  // Clear(): the screen starts again empty
        }
        AdminSettingsErrors.Add(c.ModelState, result, "Input.");
        return await ShowAsync(c, service, whatsApp, input, ct);
    }

    private static async Task<IActionResult> ShowAsync(Controller c, IAdminSettingsService service, bool whatsApp, SenderInput input, CancellationToken ct)
    {
        var model = new SenderViewModel { WhatsApp = whatsApp, Input = input, VoucherTypes = await service.VoucherTypesAsync(ct) };
        c.ViewData["Title"] = model.Title;
        return c.View("~/Views/AdminSettings/Sender.cshtml", model);
    }
}

public sealed class PrintSettingsManualViewModel
{
    public required PrintSettingInput Input { get; init; }
    public PrintSettingRow? Existing { get; init; }
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public required IReadOnlyList<PrintSettingRow> Rows { get; init; }
    public string? Search { get; init; }
}

/// <summary>
/// Admin › Print Settings Manual (frm_Mprintsetting): upload a voucher type's print layout (.xml), set it active / default.
/// Clicking a row in the list opens it; New clears the form.
/// </summary>
public sealed class PrintSettingsManualController(IAdminSettingsService service) : Controller
{
    private const int MaxLayout = 32 * 1024 * 1024;

    [HttpGet]
    public async Task<IActionResult> Index(int? id, string? search, CancellationToken ct)
    {
        if (!service.CanView(AdminSettingsService.PrintManualRight))
            return Forbid();
        var existing = id is > 0 ? await service.PrintSettingAsync(id.Value, ct) : null;
        var input = existing is null
            ? new PrintSettingInput()
            : new PrintSettingInput { Id = existing.Id, VoucherType = existing.VoucherType, Name = existing.Name, Active = existing.Active, IsDefault = existing.IsDefault };
        return await ShowAsync(input, existing, search, ct);
    }

    [HttpPost]
    [RequestSizeLimit(MaxLayout)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxLayout)]
    public async Task<IActionResult> Index([Bind(Prefix = "Input")] PrintSettingInput input, IFormFile? file, CancellationToken ct)
    {
        if (!service.CanView(AdminSettingsService.PrintManualRight))
            return Forbid();
        LayoutFile? layout = null;
        if (file is { Length: > 0 })
        {
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms, ct);
            layout = new LayoutFile(Path.GetFileName(file.FileName), ms.ToArray());
        }
        var result = await service.SavePrintSettingAsync(input, layout, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = input.Id > 0 ? "Updated Sucessfully" : "Saved Sucessfully";
            return RedirectToAction(nameof(Index));
        }
        AdminSettingsErrors.Add(ModelState, result, "Input.");
        var existing = input.Id > 0 ? await service.PrintSettingAsync(input.Id, ct) : null;
        return await ShowAsync(input, existing, null, ct);
    }

    private async Task<IActionResult> ShowAsync(PrintSettingInput input, PrintSettingRow? existing, string? search, CancellationToken ct)
    {
        ViewData["Title"] = "Print Settings Manual";
        return View("~/Views/AdminSettings/PrintSettingsManual.cshtml", new PrintSettingsManualViewModel
        {
            Input = input, Existing = existing, VoucherTypes = await service.VoucherTypesAsync(ct),
            Rows = await service.PrintSettingsAsync(search, ct), Search = search
        });
    }
}

internal static class AdminSettingsErrors
{
    public static void Add(Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary state, Result result, string prefix = "")
    {
        foreach (var (key, message) in result.FieldErrors)
            state.AddModelError(key is "File" ? "File" : prefix + key, message);
        if (result.Error is not null)
            state.AddModelError("", result.Error);
    }
}
