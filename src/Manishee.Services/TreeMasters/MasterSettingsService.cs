using Manishee.Data.TreeMasters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.Security;

namespace Manishee.Services.TreeMasters;

public interface IMasterSettingsService
{
    /// <summary>The desktop shows Add Fields to user 1 (the administrator) only.</summary>
    bool CanCustomize { get; }

    Task<Result<MasterSettingsInput>> GetAsync(TreeMasterDefinition def, CancellationToken ct = default);
    Task<Result> SaveAsync(TreeMasterDefinition def, MasterSettingsInput input, CancellationToken ct = default);

    /// <summary>The master's groups for Set Default Group (frm_mastersettings' LoadGeneralGroup).</summary>
    Task<IReadOnlyList<TreeNodeItem>> GroupsAsync(TreeMasterDefinition def, CancellationToken ct = default);

    /// <summary>frm_custommaster: the 15 value rows of a Combobox field (stored ones first, then blank ones).</summary>
    Task<Result<IReadOnlyList<ComboValueInput>>> ComboValuesAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default);
    Task<Result> SaveComboValuesAsync(TreeMasterDefinition def, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default);
}

/// <summary>
/// frm_accountsearch.btn_customize_Click + frm_mastersettings.btn_update_Click: only the administrator, only while no
/// desktop node is connected, and only with a Master Title; a column that cannot take a new field type stops the save
/// ("... column datatype cannot be changed"). The Combobox values (frm_custommaster) are kept per field.
/// </summary>
public sealed class MasterSettingsService(IMasterSettingsRepository settings, ITreeMasterRepository tree, ICurrentUser user) : IMasterSettingsService
{
    /// <summary>frm_accountsearch: btn_customize is enabled for usrid "1" only.</summary>
    private const int AdministratorId = 1;

    /// <summary>Title and field names: the settings columns are nvarchar(100).</summary>
    public const int MaxText = 50;

    private static readonly Result NotAllowed = Result.Forbidden("AddFields Is Not Allowed");
    private static readonly Result NodesWorking = Result.Conflict("Some node are working,Please close the node");

    public bool CanCustomize => user.UserId == AdministratorId;

    public async Task<Result<MasterSettingsInput>> GetAsync(TreeMasterDefinition def, CancellationToken ct = default)
    {
        if (!CanCustomize)
            return Result<MasterSettingsInput>.From(NotAllowed);
        return Result<MasterSettingsInput>.Ok(await settings.GetAsync(def, ct));
    }

    public async Task<Result> SaveAsync(TreeMasterDefinition def, MasterSettingsInput input, CancellationToken ct = default)
    {
        if (!CanCustomize)
            return NotAllowed;
        Normalize(input);
        if (!input.Enabled || string.IsNullOrWhiteSpace(input.Title))
            return Result.Invalid(nameof(MasterSettingsInput.Title), "Enter Title");
        // fTitle, fcustomNText and fimageNText are nvarchar(100): 50 characters.
        var tooLong = new Dictionary<string, string>();
        if (input.Title!.Length > MaxText)
            tooLong[nameof(MasterSettingsInput.Title)] = $"Up to {MaxText} characters.";
        for (var i = 0; i < input.Custom.Count; i++)
            if (input.Custom[i].Name!.Length > MaxText) tooLong[$"Custom[{i}].Name"] = $"Up to {MaxText} characters.";
        for (var i = 0; i < input.Attachments.Count; i++)
            if (input.Attachments[i].Name!.Length > MaxText) tooLong[$"Attachments[{i}].Name"] = $"Up to {MaxText} characters.";
        if (tooLong.Count > 0)
            return Result.Invalid(tooLong);
        if (await settings.OtherNodesConnectedAsync(ct) is > 0)
            return NodesWorking;
        if (input.DefaultGroupId > 0 && (await tree.ListGroupsAsync(def, ct)).All(g => g.Id != input.DefaultGroupId))
            return Result.Invalid(nameof(MasterSettingsInput.DefaultGroupId), "Select Group");

        var failed = await settings.SaveAsync(def, input, ct);
        return failed == 0 ? Result.Ok()
            : Result.Invalid($"Custom[{failed - 1}].Type", $"{input.Custom[failed - 1].Name} column datatype cannot be changed");
    }

    public Task<IReadOnlyList<TreeNodeItem>> GroupsAsync(TreeMasterDefinition def, CancellationToken ct = default) => tree.ListGroupsAsync(def, ct);

    public async Task<Result<IReadOnlyList<ComboValueInput>>> ComboValuesAsync(TreeMasterDefinition def, int columnIndex, CancellationToken ct = default)
    {
        if (!CanCustomize)
            return Result<IReadOnlyList<ComboValueInput>>.From(NotAllowed);
        if (columnIndex is < 1 or > MasterSettingsOptions.CustomFields)
            return Result<IReadOnlyList<ComboValueInput>>.From(Result.NotFound("Field not found."));
        // Loadcustomcombobox + Getcustomcombobox: 15 rows numbered 1-15, the stored values over the first ones.
        var stored = (await settings.ComboValuesAsync(def, columnIndex, ct)).Take(MasterSettingsOptions.ComboValues).ToList();
        var rows = Enumerable.Range(1, MasterSettingsOptions.ComboValues)
            .Select(n => n <= stored.Count ? stored[n - 1] : new ComboValueInput { Seq = n })
            .ToList();
        return Result<IReadOnlyList<ComboValueInput>>.Ok(rows);
    }

    public async Task<Result> SaveComboValuesAsync(TreeMasterDefinition def, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default)
    {
        if (!CanCustomize)
            return NotAllowed;
        if (columnIndex is < 1 or > MasterSettingsOptions.CustomFields)
            return Result.NotFound("Field not found.");
        var stored = (await settings.ComboValuesAsync(def, columnIndex, ct)).Select(v => v.Id).ToHashSet();
        var rows = values.Take(MasterSettingsOptions.ComboValues).Select(v => new ComboValueInput
        {
            // Only this field's stored rows can be updated; anything else is a new value.
            Id = stored.Contains(v.Id) ? v.Id : 0,
            Seq = v.Seq,
            Name = (v.Name ?? "").Trim(),
            View = MasterSettingsOptions.ComboViews.Contains(v.View) ? v.View : "Normal"
        }).ToList();
        await settings.SaveComboValuesAsync(def, columnIndex, rows, ct);
        return Result.Ok();
    }

    /// <summary>Exactly 10 fields and 5 attachments, with known types and views.</summary>
    private static void Normalize(MasterSettingsInput input)
    {
        static List<MasterSettingsField> Fill(List<MasterSettingsField>? fields, int count) =>
            Enumerable.Range(0, count).Select(i => fields is not null && i < fields.Count ? fields[i] : new MasterSettingsField()).ToList();
        input.Custom = Fill(input.Custom, MasterSettingsOptions.CustomFields);
        input.Attachments = Fill(input.Attachments, MasterSettingsOptions.Attachments);
        foreach (var f in input.Custom.Concat(input.Attachments))
        {
            f.Name = (f.Name ?? "").Trim();
            if (!MasterSettingsOptions.Types.Contains(f.Type)) f.Type = MasterSettingsOptions.Types[0];
            if (!MasterSettingsOptions.Views.Contains(f.View)) f.View = MasterSettingsOptions.Views[0];
        }
        input.Title = (input.Title ?? "").Trim();
        if (!input.Enabled) input.Title = "";
    }
}
