namespace Manishee.Domain.TreeMasters;

/// <summary>
/// Add Fields (frm_accountsearch btn_customize → frm_mastersettings "Custom Settings"): the master's title, its ten
/// custom fields and five attachments, and the general switches, kept in the fmasterid = 0 row of its *mastersettings
/// table. Field types and views are the desktop's texts, stored as they are.
/// </summary>
public sealed class MasterSettingsInput
{
    /// <summary>"Enable" + Master Title (fTitle): required to update, and custom fields show only when it is set.</summary>
    public bool Enabled { get; set; }
    public string? Title { get; set; }

    /// <summary>fcustom1..fcustom10: Field Name (fcustomNText), Field Type (fcustomNdtype), Field View (fcustomNView).</summary>
    public List<MasterSettingsField> Custom { get; set; } = [];

    /// <summary>fimage1..fimage5: Field Name (fimageNText) and Field View (fimageNView).</summary>
    public List<MasterSettingsField> Attachments { get; set; } = [];

    /// <summary>Set Default Group (fset1): the group the master's list opens at; 0 = none.</summary>
    public int DefaultGroupId { get; set; }

    /// <summary>Enable Tamilname (fset2).</summary>
    public bool TamilName { get; set; }

    /// <summary>Search: Code (fcustomer = 1) or Name (0).</summary>
    public bool SearchByCode { get; set; }

    /// <summary>Dont Refresh Print Name (DontrefreshDescAccMaster): the print name is not copied from the name.</summary>
    public bool DontRefreshPrintName { get; set; }

    /// <summary>Product Master only: Barcode (fset3) and Barcode1 (fset4) switches.</summary>
    public bool Barcode1 { get; set; }
    public bool Barcode2 { get; set; }
}

public sealed class MasterSettingsField
{
    public string? Name { get; set; }
    public string Type { get; set; } = MasterSettingsOptions.Types[0];
    public string View { get; set; } = MasterSettingsOptions.Views[0];
}

public static class MasterSettingsOptions
{
    public const int CustomFields = 10, Attachments = 5, ComboValues = 15;

    /// <summary>
    /// frm_mastersettings' Field Type list, the types the master forms handle (its Image, File, Acc / Prod / CC Master
    /// entries are never handled by them, and SetCustomTableDtype refuses them).
    /// </summary>
    public static readonly IReadOnlyList<string> Types = ["Text", "Multiline Text", "Number", "Decimal", "Combobox", "Date", "Masked Date"];

    /// <summary>Field View (its "Unique" entry is never handled by the master forms).</summary>
    public static readonly IReadOnlyList<string> Views = ["Normal", "Mandatory", "ReadOnly and Mandatory", "ReadOnly", "Hidden"];

    /// <summary>A combobox value's Item View (frm_custommaster).</summary>
    public static readonly IReadOnlyList<string> ComboViews = ["Normal", "Hidden"];

    /// <summary>ICommonFunctions.SetCustomTableDtype: the custom column's SQL type for a field type.</summary>
    public static string? SqlType(string type) => type switch
    {
        "Text" => "varchar(200)",
        "Number" or "Combobox" => "int",
        "Decimal" => "float",
        "Multiline Text" => "varchar(max)",
        "Date" or "Masked Date" => "date",
        _ => null
    };
}

/// <summary>One value of a Combobox custom field (fl_customcombobox): SNo, Item Name, Item View; Id 0 for a new row.</summary>
public sealed class ComboValueInput
{
    public int Id { get; set; }
    public int Seq { get; set; }
    public string? Name { get; set; }
    public string View { get; set; } = "Normal";
}
