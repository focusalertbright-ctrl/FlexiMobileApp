using System.Globalization;
using Manishee.Data.Settings;
using Manishee.Domain.Common;
using Manishee.Domain.Settings;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>The screen: the flows each tab offers and the chosen flow's rules.</summary>
public sealed class SupplyChainSettingsEdit
{
    public required IReadOnlyList<SupplyChainFlow> SalesFlows { get; init; }

    /// <summary>The PurchaseSupply list (frm_Supplychainsetting_Load: limited once a purchase flow has rules).</summary>
    public required IReadOnlyList<SupplyChainFlow> PurchaseFlows { get; init; }

    /// <summary>The chosen flow's rules (stored, or blank for a flow without any); null before a flow is chosen.</summary>
    public SupplyChainSetting? Setting { get; init; }
}

public interface ISupplyChainSettingsService
{
    /// <summary>The Admin menu right "Supply Chain Settings,view"; the administrator has every right.</summary>
    bool CanView { get; }

    Task<SupplyChainSettingsEdit> GetAsync(bool purchase, int flow, CancellationToken ct = default);

    /// <summary>btn_save_Click: the tab's flow saved (inserted the first time, updated after).</summary>
    Task<Result<bool>> SaveAsync(SupplyChainSetting setting, CancellationToken ct = default);
}

/// <summary>Admin › Supply Chain Settings (frm_Supplychainsetting): the rules of linking sales and purchase documents.</summary>
public sealed class SupplyChainSettingsService(ISupplyChainSettingsRepository repository, ICurrentUser user) : ISupplyChainSettingsService
{
    public const string RightsItem = "Supply Chain Settings";

    /// <summary>Purchase Order into Purchase Bill; the other two purchase flows (via Material Receipt Note) go together.</summary>
    private const int PurchaseOrderWithBill = 4;
    private static readonly int[] ReceiptNoteFlows = [5, 6];

    public bool CanView => user.HasRight(RightsItem, "view");

    public async Task<SupplyChainSettingsEdit> GetAsync(bool purchase, int flow, CancellationToken ct = default)
    {
        var flows = await repository.FlowsAsync(ct);
        var purchaseFlows = await PurchaseFlowsAsync(flows, ct);
        var offered = purchase ? purchaseFlows : flows.Where(f => !f.Purchase).ToList();
        SupplyChainSetting? setting = null;
        if (offered.Any(f => f.Id == flow))
            setting = await repository.GetAsync(flow, purchase, ct) ?? new SupplyChainSetting { Flow = flow, Purchase = purchase };
        return new SupplyChainSettingsEdit { SalesFlows = flows.Where(f => !f.Purchase).ToList(), PurchaseFlows = purchaseFlows, Setting = setting };
    }

    /// <summary>
    /// frm_Supplychainsetting_Load: once a purchase flow has rules, the list keeps to its way of buying - Purchase Order
    /// into Purchase Bill alone, or the two flows through the Material Receipt Note.
    /// </summary>
    private async Task<IReadOnlyList<SupplyChainFlow>> PurchaseFlowsAsync(IReadOnlyList<SupplyChainFlow> flows, CancellationToken ct)
    {
        var purchase = flows.Where(f => f.Purchase).ToList();
        var first = await repository.FirstPurchaseFlowAsync(ct);
        if (first == 0)
            return purchase;
        var allowed = ReceiptNoteFlows.Contains(first) ? ReceiptNoteFlows : [first];
        return purchase.Where(f => allowed.Contains(f.Id)).ToList();
    }

    public async Task<Result<bool>> SaveAsync(SupplyChainSetting setting, CancellationToken ct = default)
    {
        if (!CanView)
            return Result<bool>.From(Result.Forbidden("You dont have rights to change the Supply Chain Settings"));
        var errors = new Dictionary<string, string>();
        var flows = await repository.FlowsAsync(ct);
        var offered = setting.Purchase ? await PurchaseFlowsAsync(flows, ct) : flows.Where(f => !f.Purchase).ToList();
        // "Select Sales" / "Select Purchase", "Select Doclinkvalue", "Enter Tolerance"
        if (offered.All(f => f.Id != setting.Flow))
            errors["Flow"] = setting.Purchase ? "Select Purchase" : "Select Sales";
        if (setting.LinkValue is null)
            errors["LinkValue"] = "Select Doclinkvalue";
        var tolerance = setting.Tolerance?.Trim() ?? "";
        if (tolerance.Length == 0)
            errors["Tolerance"] = "Enter Tolerance";
        else if (!double.TryParse(tolerance, NumberStyles.Float, CultureInfo.InvariantCulture, out var t) || !double.IsFinite(t) || t < 0)
            errors["Tolerance"] = "Enter the tolerance as a number.";
        if (errors.Count > 0)
            return Result<bool>.From(Result.Invalid(errors));
        setting.Tolerance = tolerance;
        // The flow's stored row is updated (the screen loads it when the flow is chosen); a flow without one gets a new row.
        var stored = await repository.GetAsync(setting.Flow, setting.Purchase, ct);
        setting.Id = stored?.Id ?? 0;
        var id = await repository.SaveAsync(setting, ct);
        return id > 0 ? Result<bool>.Ok(stored is null) : Result<bool>.From(Result.Conflict(stored is null ? "Save Failed" : "Update Failed"));
    }
}
