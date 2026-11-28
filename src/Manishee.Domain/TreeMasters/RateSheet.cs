using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.TreeMasters;

/// <summary>Product fratetype: which rate rows the Rate Master grids hold.</summary>
public enum RateScope
{
    Overall = 0,
    Account = 1,
    CostCenter = 2
}

/// <summary>Nine rate columns per row: frate, frate1..frate8 (frm_rate_master grids).</summary>
public static class RateColumns
{
    public const int Count = 9;
}

/// <summary>One grid row as posted.</summary>
public sealed class RateRowInput
{
    /// <summary>fl_ratemaster.fmasterid of an existing row; 0 for a new row.</summary>
    public int MasterId { get; set; }

    /// <summary>Account id (account-wise) or cost center id (cost-center-wise); 0 for overall.</summary>
    public int PartyId { get; set; }

    /// <summary>Type-to-search text for account-wise rows ("Name (Code) #id"); resolved to <see cref="PartyId"/>.</summary>
    public string? PartyText { get; set; }

    public List<double?> Rates { get; set; } = [];
}

/// <summary>frm_rate_master: rates of one product for a price book and date.</summary>
public sealed class RateSheetInput
{
    public int ProductId { get; set; }

    [Display(Name = "Price Book")]
    public int PriceBookId { get; set; }

    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateTime? Date { get; set; }

    [Display(Name = "Sales Tax")]
    public int SalesTaxId { get; set; }

    [Display(Name = "Purchase Tax")]
    public int PurchaseTaxId { get; set; }

    public List<RateRowInput> Selling { get; set; } = [];
    public List<RateRowInput> Buying { get; set; } = [];
}

/// <summary>An fl_ratemaster row as stored.</summary>
public sealed record StoredRateRow(int MasterId, int AccountId, int CostCenterId, IReadOnlyList<double> Rates, int SalesTaxId, int PurchaseTaxId);

/// <summary>Column headings: fl_mastersettings frate1-9 (selling) / frate10-18 (buying) when fisenable = 1.</summary>
public sealed record RateLabels(IReadOnlyList<string> Selling, IReadOnlyList<string> Buying)
{
    public static readonly IReadOnlyList<string> DefaultSelling = ["Selling Rate", "Rate1", "Rate2", "Rate3", "Rate4", "Rate5", "Rate6", "Rate7", "Rate8"];
    public static readonly IReadOnlyList<string> DefaultBuying = ["Buying Rate", "Rate1", "Rate2", "Rate3", "Rate4", "Rate5", "Rate6", "Rate7", "Rate8"];
}

/// <summary>A validated row to save.</summary>
public sealed record RateRowWrite(int MasterId, int AccountId, int CostCenterId, IReadOnlyList<double> Rates);
