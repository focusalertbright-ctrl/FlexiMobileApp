namespace Manishee.Domain.Settings;

/// <summary>
/// A document flow of Admin › Supply Chain Settings (fl_supplychainsetting1): Sales Quotation into Sales Order, Sales
/// Order into Sales Invoice, Delivery Note into Sales Invoice (fflg 0, the SalesSupply tab); Purchase Order into Purchase
/// Bill, Purchase Order into Material Receipt Note, Material Receipt Note into Purchase Bill (fflg 1, PurchaseSupply).
/// </summary>
public sealed record SupplyChainFlow(int Id, string Name, bool Purchase);

/// <summary>
/// The rules of one flow (fl_supplychainsetting; fcol1 = the flow, fcol2 = 0 sales / 1 purchase), as frm_Supplychainsetting
/// shows them: what a linked document must share with the one it is linked from (customer, cost center, warehouse,
/// product), whether linking is mandatory, the linked value (fqty) and its tolerance, whether a linked document is locked
/// and whether a link may exceed the value.
/// </summary>
public sealed class SupplyChainSetting
{
    public int Id { get; set; }
    public int Flow { get; set; }
    public bool Purchase { get; set; }
    public bool CustomerOnly { get; set; }
    public bool CostCenterOnly { get; set; }
    public bool WarehouseOnly { get; set; }
    public bool ProductOnly { get; set; }

    /// <summary>fmandatory ("Manitory" on the desktop form).</summary>
    public bool Mandatory { get; set; }
    public bool Enable { get; set; }

    /// <summary>fdocumenteenable: "Document Cannot be edited after link is enable".</summary>
    public bool DocumentLocked { get; set; }

    /// <summary>flinkex: "Link Cannot be Exceed the Value".</summary>
    public bool LinkCannotExceed { get; set; }

    /// <summary>
    /// flinkval ("Doclinkvalue"): "" or "fqty". The form posts <see cref="SupplyChainLinkValues.None"/> for the empty
    /// choice; null = nothing chosen.
    /// </summary>
    public string? LinkValue { get; set; }

    /// <summary>ftolerance, as typed (a number).</summary>
    public string? Tolerance { get; set; }
}

/// <summary>The Doclinkvalue list of the desktop form: an empty entry and fqty.</summary>
public static class SupplyChainLinkValues
{
    /// <summary>The form's value for the desktop's empty entry (an empty field would post as nothing chosen).</summary>
    public const string None = "none";

    public static readonly IReadOnlyList<string> All = ["", "fqty"];

    /// <summary>The stored value of what the form posted; null when it is not one of the list.</summary>
    public static string? FromForm(string? posted) => posted == None ? "" : posted is not null && All.Contains(posted) ? posted : null;

    public static string ToForm(string? stored) => string.IsNullOrEmpty(stored) ? None : stored;
}
