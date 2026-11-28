namespace Manishee.Domain.TreeMasters;

/// <summary>"View" values in the *mastersettings tables.</summary>
public enum FieldMode
{
    Normal,
    Hidden,
    ReadOnly,
    Mandatory,
    ReadOnlyMandatory
}

public static class FieldModes
{
    public static FieldMode Parse(string? value) => value?.Trim() switch
    {
        "Hidden" => FieldMode.Hidden,
        "ReadOnly" => FieldMode.ReadOnly,
        "Mandatory" => FieldMode.Mandatory,
        "ReadOnly and Mandatory" => FieldMode.ReadOnlyMandatory,
        _ => FieldMode.Normal
    };

    public static bool IsHidden(this FieldMode mode) => mode == FieldMode.Hidden;
    public static bool IsReadOnly(this FieldMode mode) => mode is FieldMode.ReadOnly or FieldMode.ReadOnlyMandatory;
    public static bool IsMandatory(this FieldMode mode) => mode is FieldMode.Mandatory or FieldMode.ReadOnlyMandatory;

    /// <summary>The user can type into the field.</summary>
    public static bool IsEditable(this FieldMode mode) => !mode.IsHidden() && !mode.IsReadOnly();
}

/// <summary>fcustomNdtype values.</summary>
public enum CustomFieldType
{
    Text,
    MultilineText,
    Number,
    Decimal,
    Combobox,
    Date,
    MaskedDate
}

public sealed record CustomFieldDefinition(int Index, string Label, CustomFieldType Type, FieldMode Mode)
{
    public static CustomFieldType ParseType(string? value) => value?.Trim() switch
    {
        "Multiline Text" => CustomFieldType.MultilineText,
        "Number" => CustomFieldType.Number,
        "Decimal" => CustomFieldType.Decimal,
        "Combobox" => CustomFieldType.Combobox,
        "Date" => CustomFieldType.Date,
        "Masked Date" => CustomFieldType.MaskedDate,
        _ => CustomFieldType.Text
    };
}

public sealed record ImageSlotDefinition(int Index, string Label, FieldMode Mode);

/// <summary>
/// The fmasterid = 0 row of a *mastersettings table, interpreted the way frm_costcenter_master /
/// ICommonFunctions.GetCustomization do.
/// </summary>
public sealed class TreeMasterSettings
{
    /// <summary>fTitle. Custom fields are only used when this is set (GetCustomData checks title != "").</summary>
    public string Title { get; init; } = "";

    /// <summary>Main-field modes keyed by the settings column without "View" (e.g. "fmobile", "fGSTIN").</summary>
    public IReadOnlyDictionary<string, FieldMode> FieldModes { get; init; } = new Dictionary<string, FieldMode>();

    /// <summary>fset2 = 1 shows the Tamil name field.</summary>
    public bool ShowTamilName { get; init; }

    /// <summary>
    /// fcustomer = 1: Search by Code (frm_mastersettings rb_code) — the master's lists and searches go by code;
    /// otherwise by name.
    /// </summary>
    public bool SearchByCode { get; init; }

    /// <summary>Custom fields that have a label (fcustomNText != ""); empty when <see cref="Title"/> is blank.</summary>
    public IReadOnlyList<CustomFieldDefinition> CustomFields { get; init; } = [];

    /// <summary>Attachment slots that have a label (fimageNText != "").</summary>
    public IReadOnlyList<ImageSlotDefinition> ImageSlots { get; init; } = [];

    /// <summary>fset1..fset15 switches; their meaning is per master (product: fset3/fset4 = barcode 1/2 required).</summary>
    public IReadOnlyDictionary<int, string> Sets { get; init; } = new Dictionary<int, string>();

    public bool IsSet(int n) => Sets.TryGetValue(n, out var v) && v == "1";

    /// <summary>Set Default Group (fset1): the group the master's list opens at; 0 = none.</summary>
    public int DefaultGroupId => Sets.TryGetValue(1, out var v) && int.TryParse(v, out var id) && id > 0 ? id : 0;

    /// <summary>
    /// DontrefreshDescAccMaster = 1: leaving the Name box does not copy it into the Print Name
    /// (frm_account_master.txt_Account_Name_Leave).
    /// </summary>
    public bool DontRefreshPrintName { get; init; }

    public FieldMode ModeOf(string settingsKey) =>
        FieldModes.TryGetValue(settingsKey, out var mode) ? mode : FieldMode.Normal;
}
