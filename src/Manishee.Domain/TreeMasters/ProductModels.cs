using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.TreeMasters;

/// <summary>Product-only part of the tree-master input (frm_product_master), bound as Input.Product.*.</summary>
public sealed class ProductInput
{
    // ---- main tab (fl_productmaster)
    [Display(Name = "Product Type")] public int ProductTypeId { get; set; }  // stored in fAccounType
    [Display(Name = "Product Category")] public int CategoryId { get; set; }
    [Display(Name = "Valuation Method")] public int ValuationMethodId { get; set; }

    [Display(Name = "HSN Code")]
    [StringLength(50)]
    public string? HsnCode { get; set; }

    [Display(Name = "Sales Tax")] public int SalesTaxId { get; set; }
    [Display(Name = "Purchase Tax")] public int PurchaseTaxId { get; set; }
    [Display(Name = "Warehouse")] public int WarehouseId { get; set; }

    [Display(Name = "Re-Order Level")]
    [Range(0, 1_000_000_000, ErrorMessage = "Re-Order Level cannot be negative")]
    public double? ReorderLevel { get; set; }

    [Display(Name = "Bar Code")]
    [StringLength(70)]
    public string? Barcode { get; set; }

    /// <summary>Second barcode (txt_barcode1 on the form), stored in fbarcode2.</summary>
    [Display(Name = "Bar Code1")]
    [StringLength(70)]
    public string? Barcode2 { get; set; }

    /// <summary>fratetype: 0 Overall, 1 Account wise, 2 Cost center wise.</summary>
    [Display(Name = "Rate Type")]
    [Range(0, 2)]
    public int RateType { get; set; }

    // ---- unit conversion (fl_unitconversion)
    [Display(Name = "Base Unit")] public int BaseUnitId { get; set; }
    [Display(Name = "Purchase Unit")] public int PurchaseUnitId { get; set; }
    [Display(Name = "Sale Unit")] public int SaleUnitId { get; set; }

    /// <summary>Conversion units 1-3 (funit4-6) and how many base units each holds (funit4rate-6rate).</summary>
    public List<int> ConversionUnitIds { get; set; } = [0, 0, 0];
    public List<double?> ConversionValues { get; set; } = [null, null, null];

    // ---- rates (fl_ratemaster)
    [Display(Name = "Price Book")] public int PriceBookId { get; set; }

    [Display(Name = "Effect From")]
    [DataType(DataType.Date)]
    public DateTime? RateDate { get; set; }

    /// <summary>Selling rate, rate1, rate2 (faccounttype 1).</summary>
    public List<double?> SellingRates { get; set; } = [null, null, null];

    /// <summary>Buying rate, rate1, rate2 (faccounttype 2).</summary>
    public List<double?> BuyingRates { get; set; } = [null, null, null];

    public void Normalize()
    {
        HsnCode = HsnCode?.Trim() ?? "";
        Barcode = Barcode?.Trim() ?? "";
        Barcode2 = Barcode2?.Trim() ?? "";
        static List<T> Three<T>(List<T> list, T fill) => Enumerable.Range(0, 3).Select(i => i < list.Count ? list[i] : fill).ToList();
        ConversionUnitIds = Three(ConversionUnitIds, 0);
        ConversionValues = Three(ConversionValues, null);
        SellingRates = Three(SellingRates, null);
        BuyingRates = Three(BuyingRates, null);
    }
}

/// <summary>frm_product_master.LoadDefault: what a new product or product group starts with.</summary>
public static class ProductDefaults
{
    /// <summary>cmb_product_category / cmb_valuation_method = 1 (Normal / the first method), cmb_pricebook = 1.</summary>
    public const int CategoryId = 1, ValuationMethodId = 1, PriceBookId = 1;

    /// <summary>A group's base, purchase and sale unit (fl_unitsmaster 22, "Nos"): the desktop hides the units for groups.</summary>
    public const int GroupUnitId = 22;
}

/// <summary>A product's fl_unitconversion row.</summary>
public sealed record UnitConversion(int BaseUnitId, int PurchaseUnitId, int SaleUnitId, IReadOnlyList<int> ConversionUnitIds, IReadOnlyList<double> ConversionValues);

/// <summary>One fl_ratemaster row's rate/tax values (frate, frate1, frate2, fsalestax, fpurchasetax).</summary>
public sealed record RateValues(double Rate, double Rate1, double Rate2, int SalesTaxId, int PurchaseTaxId)
{
    public bool SameAs(RateValues other) =>
        Rate.Equals(other.Rate) && Rate1.Equals(other.Rate1) && Rate2.Equals(other.Rate2)
        && SalesTaxId == other.SalesTaxId && PurchaseTaxId == other.PurchaseTaxId;
}

/// <summary>The rates in force for a product, price book and date (latest fdate on or before it).</summary>
public sealed record EffectiveRates(RateValues? Selling, RateValues? Buying, DateTime? SellingFrom, DateTime? BuyingFrom);

/// <summary>Rate rows to upsert for one price book and effective date (null side = leave unchanged).</summary>
public sealed record RateWrite(int PriceBookId, DateTime Date, RateValues? Selling, RateValues? Buying);

/// <summary>Product side-table writes that go in the same transaction as the Insert/Update SP.</summary>
public sealed record ProductSideWrite(UnitConversion Units, RateWrite? Rates);
