namespace Manishee.Domain.Vouchers;

/// <summary>
/// A supply chain flow (Admin › Supply Chain Settings; fl_supplychainsetting.fcol1 = <see cref="Id"/>): lines of the
/// target voucher are linked to the source voucher's lines they come from. The link is an id in fl_data's
/// <see cref="LinkColumn"/>: a source line gets a new one when it is saved with the flow enabled (frm_salinv →
/// ICommonFunctions.UpdateSupplyLink: MAX + 1), and a target line copies it when linked (frm_salinv btn_link → frm_pending).
/// What a source line still has open is its quantity less the quantities of the target lines holding its link
/// (Isearchorder.GetValue over flview_link0).
/// Web only: a source line saved without a link id (before the flow was enabled) is still pending, keyed by its fbid
/// negated; it gets its link id when a target voucher linked to it is saved.
/// </summary>
public sealed record VoucherLinkFlow(int Id, VoucherDefinition Source, VoucherDefinition Target, int Column)
{
    /// <summary>flink, flink1 ... flink4.</summary>
    public string LinkColumn => Column == 0 ? "flink" : $"flink{Column}";

    /// <summary>Flows 4-6 are on the PurchaseSupply tab (fcol2 1), 1-3 on SalesSupply (fcol2 0).</summary>
    public bool Purchase => Id >= 4;
}

public static class VoucherLinkFlows
{
    /// <summary>The six flows of fl_supplychainsetting1 with the link column frm_salinv uses for each.</summary>
    public static readonly IReadOnlyList<VoucherLinkFlow> All =
    [
        new(1, VoucherTypes.SalesQuotation, VoucherTypes.SalesOrder, 0),
        new(2, VoucherTypes.SalesOrder, VoucherTypes.SalesInvoice, 1),
        new(3, VoucherTypes.DeliveryNote, VoucherTypes.SalesInvoice, 2),
        new(4, VoucherTypes.PurchaseOrder, VoucherTypes.PurchaseBill, 3),
        new(5, VoucherTypes.PurchaseOrder, VoucherTypes.GoodReceivedNote, 3),
        new(6, VoucherTypes.GoodReceivedNote, VoucherTypes.PurchaseBill, 4)
    ];

    /// <summary>The flows whose lines this voucher links to (the Link button's tabs, in the desktop's order).</summary>
    public static IReadOnlyList<VoucherLinkFlow> Into(VoucherDefinition type) => All.Where(f => f.Target.Index == type.Index).ToList();

    /// <summary>The flows this voucher's lines are the source of (they get a link id when saved).</summary>
    public static IReadOnlyList<VoucherLinkFlow> From(VoucherDefinition type) => All.Where(f => f.Source.Index == type.Index).ToList();

    /// <summary>The link columns a voucher type's lines hold: those it links with and those it is linked by.</summary>
    public static IReadOnlyList<int> Columns(VoucherDefinition type) =>
        Into(type).Concat(From(type)).Select(f => f.Column).Distinct().Order().ToList();

    public static string ColumnName(int column) => column == 0 ? "flink" : $"flink{column}";
}

/// <summary>
/// A source line with quantity still open (frm_pending's grid row): its link id, "abbr-number" of its voucher (flinkstatus),
/// what a linked line copies (product, pending quantity, rate, discount / packing / freight %, tax, unit) and the party,
/// cost center and warehouse the "... only" rules compare.
/// </summary>
public sealed record PendingLink(
    int Link, string Status, string VoucherNo, DateTime Date, DateTime DueDate,
    int ProductId, string Product, double Quantity, double Rate, int TaxId, int UnitId,
    int PartyId, string Party, int CostCenterId, string CostCenter, int WarehouseId, string Warehouse,
    IReadOnlyDictionary<string, double> Entries);

/// <summary>
/// What the "... only" rules of a flow compare (frm_salinv btn_link: the header customer, cost center and warehouse, and
/// the line's product). Null = the rule is off.
/// </summary>
public sealed record VoucherLinkFilter(int? PartyId, int? CostCenterId, int? WarehouseId, int? ProductId)
{
    public bool Matches(PendingLink p) =>
        (PartyId is not { } party || p.PartyId == party) && (CostCenterId is not { } cost || p.CostCenterId == cost)
        && (WarehouseId is not { } warehouse || p.WarehouseId == warehouse) && (ProductId is not { } product || p.ProductId == product);
}
