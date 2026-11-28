using Manishee.Domain.Common;
using Manishee.Domain.Settings;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class SupplyChainSettingsViewModel
{
    public required SupplyChainSettingsEdit Edit { get; init; }

    /// <summary>The tab shown: false SalesSupply, true PurchaseSupply.</summary>
    public required bool Purchase { get; init; }

    /// <summary>The chosen flow's rules as shown (after a refused Save: what was posted).</summary>
    public SupplyChainSetting? Setting { get; init; }
}

/// <summary>Admin › Supply Chain Settings (frm_Supplychainsetting).</summary>
public sealed class SupplyChainSettingsController(ISupplyChainSettingsService service) : Controller
{
    /// <param name="side">"sales" (SalesSupply) or "purchase" (PurchaseSupply).</param>
    /// <param name="flow">The flow chosen in the tab's list (its rules load, as cmb_sales / cmb_purchase do).</param>
    [HttpGet]
    public async Task<IActionResult> Index(string? side, int flow, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var purchase = string.Equals(side, "purchase", StringComparison.OrdinalIgnoreCase);
        var edit = await service.GetAsync(purchase, flow, ct);
        return Show(edit, purchase, edit.Setting);
    }

    [HttpPost]
    public async Task<IActionResult> Index(string? side, [Bind(Prefix = "Setting")] SupplyChainSetting setting, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        setting.Purchase = string.Equals(side, "purchase", StringComparison.OrdinalIgnoreCase);
        setting.LinkValue = SupplyChainLinkValues.FromForm(setting.LinkValue);
        var result = await service.SaveAsync(setting, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = result.Value ? "Saved Sucessfully" : "Updated Sucessfully";
            return RedirectToAction(nameof(Index), new { side = setting.Purchase ? "purchase" : "sales", flow = setting.Flow });
        }
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        foreach (var (key, message) in result.FieldErrors)
            ModelState.AddModelError($"Setting.{key}", message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        var edit = await service.GetAsync(setting.Purchase, setting.Flow, ct);
        return Show(edit, setting.Purchase, setting);
    }

    private ViewResult Show(SupplyChainSettingsEdit edit, bool purchase, SupplyChainSetting? setting)
    {
        ViewData["Title"] = "Supply Chain Settings";
        return View("Index", new SupplyChainSettingsViewModel { Edit = edit, Purchase = purchase, Setting = setting });
    }
}
