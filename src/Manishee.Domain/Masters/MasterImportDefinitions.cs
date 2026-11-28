namespace Manishee.Domain.Masters;

/// <summary>Which master an Admin › … Master Import screen fills.</summary>
public enum MasterImportKind { Product, CostCenter, Warehouse, Account, ShipTo, Tax, Unit, PaymentTerms }

/// <summary>
/// One of the desktop's master import screens (frm_product_m, frm_costcenter_m, frm_warehousemaster, frm_masterimp,
/// frm_shipto_m, frm_tax, frm_unitm, frm_payterms): the sheet's columns are read by position into the screen's grid, the
/// first row being the header; columns beyond the grid's are not read.
/// </summary>
public sealed record MasterImportDefinition(MasterImportKind Kind, string Slug, string Title, string RightsItem, string SampleName,
    IReadOnlyList<string> Columns)
{
    /// <summary>The screen's icon (_ScreenIcon), by the master it imports into.</summary>
    public string Icon => "MasterImport";
}

public static class MasterImports
{
    private static readonly string[] Contact =
    [
        "Name", "Code", "Grpid", "Printname", "Countrycode", "Mobile", "Extn", "Alterphone", "Email", "Dob", "Annivarsary", "Address"
    ];

    private static string[] Customs(int count) => Enumerable.Range(1, count).Select(i => $"Custom Column{i}").ToArray();

    // The grids' header texts in the Designer's order.
    public static readonly MasterImportDefinition Product = new(MasterImportKind.Product, "Product", "Product Master Import", "Product Master Import", "Productmaster",
    [
        "Name", "Code", "Grpid", "Printname", "Tamilname", "AccounType", "Gtype", "IsGrp", "Productcategory", "HSNCode", "Tax", "Costcenter",
        "Warehouse", "Pricebookid", "Ratetype", "Taxpurchase", "Safe1", "Safe2", "Safe3", "Isalesitem", "AllowNegativeStk", "IsReturnAllow",
        "ValuationMethod", "Roorder", "IgnoreExpiry", "Barcode", "Barcode1", "Barcode2",
        .. Enumerable.Range(1, 10).Select(i => $"Custom{i}"),
        "Base Units", "Purchase Units", "Sales Units",
        "Selling Rate", .. Enumerable.Range(1, 8).Select(i => $"Selling Rate{i}"),
        "Buying Rate", .. Enumerable.Range(1, 8).Select(i => $"Buying Rate{i}"),
        "salestax", "purchasetax", "Date", "Brand", "Counter", "Productloc", "Manufacturer", "Pharmcology", "Medicalorrestcategory",
        "Formulation", "Schedule", "Indication", "Bom", "Setid", "Headerid", "Customid", "Defaultacc"
    ]);

    public static readonly MasterImportDefinition CostCenter = new(MasterImportKind.CostCenter, "CostCenter", "Costcenter Master Import", "Costcenter Master Import", "costcenter",
    [
        .. Contact, "Budget", "Area", "Pincode", "City", "State", "Country", "GSTIN", "Pan", "Typeoftexpayer", "Businesstype", "Shipto",
        "Reffername", "Reffernamemobileno", "Customersource", "Creditdays", "Creditlimit", "Tamilname", "AccounType", "Gtype", "IsGrp",
        "PayTerms", "Costcenter", "Headerid", "Customid", "Defaultacc", "Attid", .. Customs(9)
    ]);

    public static readonly MasterImportDefinition Warehouse = new(MasterImportKind.Warehouse, "Warehouse", "Warehouse Master Import", "Warehouse Master Import", "warehuse",
    [
        .. Contact, "Printer", "Area", "Pincode", "City", "State", "Country", "GSTIN", "Pan", "Typeoftexpayer", "Businesstype", "Shipto",
        "Reffername", "Reffernamemobileno", "Customersource", "Creditdays", "Creditlimit", "Tamilname", "AccounType", "Gtype", "IsGrp",
        "PayTerms", "Costcenter", "Headerid", "Customid", "Defaultacc", "Attid", .. Customs(9)
    ]);

    public static readonly MasterImportDefinition Account = new(MasterImportKind.Account, "Account", "Chart of Accounts Import", "Account Master Import", "AccountMaster",
    [
        "Name", "Code", "Group", "Print Name", "Country Code", "Mobile", "Extension", "Phone", "Email", "Date Of Birth", "Anniversary Date",
        "Address", "Area", "Pin", "City", "State", "Country", "GSTIN", "PAN", "Taxpayer", "Business Type", "Ship To", "Referer Name",
        "Referer Mobile No", "Customer Source", "Credit Days", "Credit Limit", "Tamil Name", "Account Type", "Is Group", "Payment Terms",
        "Cost Center", .. Customs(9)
    ]);

    public static readonly MasterImportDefinition ShipTo = new(MasterImportKind.ShipTo, "ShipTo", "Shipto Master Import", "Shipto Master Import", "shiptomaster",
    [
        .. Contact, "Area", "Pincode", "City", "State", "Country", "GSTIN", "Pan", "Typeoftexpayer", "Businesstype", "Shipto",
        "Reffername", "Reffernamemobileno", "Customersource", "Creditdays", "Creditlimit", "Tamilname", "AccounType", "Gtype", "IsGrp",
        "PayTerms", "Costcenter", "Headerid", "Customid", "Defaultacc", "Attid", "custid", .. Customs(9)
    ]);

    public static readonly MasterImportDefinition Tax = new(MasterImportKind.Tax, "Tax", "Tax Master Import", "Tax Master Import", "taxmstr",
    [
        "Name", "Code", "Grpid", "Printname", "Tamilname", "Taxtype", "CGST", "SGST", "IGST", "CESS",
        .. Enumerable.Range(1, 10).Select(i => $"tax{i}"), "taxvoucher", "user", "status", "creationdt", "creationtime", "lasteditdt"
    ]);

    public static readonly MasterImportDefinition Unit = new(MasterImportKind.Unit, "Unit", "Unit Master Import", "Unit Master Import", "unitsm",
        ["Name", "Code", "Decimalpoints", "user"]);

    public static readonly MasterImportDefinition PaymentTerms = new(MasterImportKind.PaymentTerms, "PaymentTerms", "Payment Terms Master Import", "Payment Terms Master Import", "paymentterms",
        ["Name", "Code", "grpid", "creditdays", "discount", "termtype", "user"]);

    /// <summary>In the desktop's Admin menu order.</summary>
    public static readonly IReadOnlyList<MasterImportDefinition> All = [Product, CostCenter, Warehouse, Account, ShipTo, Tax, Unit, PaymentTerms];

    public static MasterImportDefinition? BySlug(string? slug) =>
        All.FirstOrDefault(d => string.Equals(d.Slug, slug, StringComparison.OrdinalIgnoreCase));
}
