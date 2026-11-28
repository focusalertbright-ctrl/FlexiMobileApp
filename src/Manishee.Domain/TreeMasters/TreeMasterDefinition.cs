namespace Manishee.Domain.TreeMasters;

/// <summary>
/// One member of the account-style master family (Cost Center, Warehouse, Ship To, Account, Product).
/// The desktop drives a single form + tree browser (frm_accountsearch) with these same names
/// (master_table, master_tableheader, ... set in Form1's menu handlers).
/// </summary>
public sealed record TreeMasterDefinition
{
    /// <summary>Route/key, e.g. "CostCenter".</summary>
    public required string Key { get; init; }

    /// <summary>Singular display name, e.g. "Cost Center".</summary>
    public required string DisplayName { get; init; }

    /// <summary>Rights prefix, e.g. "Costcenter Master" ("Costcenter Master,addgrp").</summary>
    public required string RightsModule { get; init; }

    public required string MasterTable { get; init; }
    public required string HeaderTable { get; init; }
    public required string CustomTable { get; init; }
    public required string AttachTable { get; init; }
    public required string SettingsTable { get; init; }

    /// <summary>Per-group sort settings (fsortgroup), shared by several masters and keyed by <see cref="MasterIndex"/>.</summary>
    public required string PropertyTable { get; init; }

    public required string NameExistsProc { get; init; }
    public required string CodeExistsProc { get; init; }
    public required string InsertProc { get; init; }
    public required string UpdateProc { get; init; }

    /// <summary>frm_accountsearch master index ("4" = cost center).</summary>
    public required int MasterIndex { get; init; }

    /// <summary>fl_customcombobox.fmasterindex used for custom dropdown options.</summary>
    public required string ComboMasterIndex { get; init; }

    /// <summary>The one column that differs between family members (Budget / Printer / Customer).</summary>
    public ExtraFieldDefinition? ExtraField { get; init; }

    /// <summary>Value stored in fAccounType for new records (cost center form always sends 0).</summary>
    public int DefaultAccountType { get; init; }

    /// <summary>
    /// Account-style fields and rules (account type, taxpayer, business type, credit terms, GSTIN/PAN checks),
    /// as on frm_shipto_master / frm_account_master. Null for Cost Center and Warehouse.
    /// </summary>
    public AccountProfileDefinition? AccountProfile { get; init; }

    /// <summary>Product fields, barcodes, unit conversion and rates (frm_product_master). Null for other masters.</summary>
    public ProductProfileDefinition? ProductProfile { get; init; }

    /// <summary>
    /// The form shows the contact/address block (Email, Mobile, Phone, GSTIN, PAN, Address, City, State, Country,
    /// Pin). Off for Cost Center and Warehouse, whose stored values are then kept as they are.
    /// </summary>
    public bool ContactFields { get; init; } = true;

    public bool HasContactFields => ProductProfile is null && ContactFields;
}

/// <param name="RateTable">frm_accountsearch.rate_mastertable.</param>
/// <param name="UnitConversionTable">frm_accountsearch.unit_convtable.</param>
public sealed record ProductProfileDefinition(
    string RateTable,
    string UnitConversionTable,
    string BarcodeExistsProc,
    string Barcode2ExistsProc);

/// <summary>fl_ratemaster.faccounttype for the two rate rows the product form maintains.</summary>
public static class RateKinds
{
    public const int Selling = 1;
    public const int Buying = 2;
}

/// <summary>Account-profile options; each flag mirrors a difference between frm_shipto_master and frm_account_master.</summary>
public sealed record AccountProfileDefinition
{
    /// <summary>Customer (fcustid) dropdown (Ship To).</summary>
    public bool LinkCustomer { get; init; }

    /// <summary>Cost Center (fcostcenter) and Ship To (fshipto) dropdowns (Account Master).</summary>
    public bool LinkCostCenterAndShipTo { get; init; }

    /// <summary>"Invalid Email" check (frm_account_master.txt_email_Leave).</summary>
    public bool ValidateEmail { get; init; }

    /// <summary>
    /// "Group Type Mismatch Cannot be Added": balance-sheet types (1-12) and income/expense types (13-18)
    /// cannot be placed under a group of the other kind (frm_account_master).
    /// </summary>
    public bool CheckGroupTypeFamily { get; init; }

    /// <summary>
    /// "Select Bank/Cash Account Group": Bank and Cash/Petty Cash accounts must sit under a group of the same
    /// type (frm_shipto_master; frm_account_master dropped this check in the 2026 desktop code).
    /// </summary>
    public bool CheckBankCashGroup { get; init; }

    /// <summary>Desktop gating: settings-Mandatory fields (custom, attachments) are enforced only for these account types.</summary>
    public required IReadOnlySet<int> MandatoryAccountTypes { get; init; }
}

/// <summary>fl_accountype / fl_taxpayer ids the desktop rules refer to.</summary>
public static class AccountTypes
{
    public const int Bank = 4, Cash = 5, PettyCash = 6, Customer = 7, Supplier = 8, CustomerSupplier = 9, Purchase = 16, Sales = 17;

    /// <summary>Customer, Supplier, Customer/Supplier: GSTIN/PAN and location rules apply.</summary>
    public static bool IsParty(int accountType) => accountType is Customer or Supplier or CustomerSupplier;

    public static readonly IReadOnlySet<int> Parties = new HashSet<int> { Customer, Supplier, CustomerSupplier };

    /// <summary>13-18 are income/expense types (Income ... Trading Expenses); 1-12 balance-sheet types.</summary>
    public static bool IsIncomeExpense(int accountType) => accountType > 12;

    /// <summary>fl_taxpayer 10 = UIN Holder (PAN instead of GSTIN).</summary>
    public const int UinHolderTaxpayer = 10;

    /// <summary>fl_taxpayer 1 = Normal Tax Payer (frm_account_master.LoadDefault), 11 = Exporter/Importer.</summary>
    public const int NormalTaxpayer = 1, ExporterImporterTaxpayer = 11;

    /// <summary>fl_businesstype 1 = B2B (the default), 2 = B2C.</summary>
    public const int B2B = 1, B2C = 2;

    /// <summary>
    /// frm_account_master.cmb_type_of_taxpayer_SelectedIndexChanged: UIN Holder → B2C, Exporter/Importer → none,
    /// any other taxpayer → B2B.
    /// </summary>
    public static int BusinessTypeFor(int taxpayer) => taxpayer switch { UinHolderTaxpayer => B2C, ExporterImporterTaxpayer => 0, _ => B2B };
}

public sealed record ExtraFieldDefinition(string Column, string Label);

public static class TreeMasters
{
    public static readonly TreeMasterDefinition CostCenter = new()
    {
        Key = "CostCenter",
        DisplayName = "Cost Center",
        RightsModule = "Costcenter Master",
        MasterTable = "fl_costcentermaster",
        HeaderTable = "fl_costcenterheader",
        CustomTable = "fl_costcentermastercustom",
        AttachTable = "fl_costcentermasterAttach",
        SettingsTable = "fl_costcentermastersettings",
        PropertyTable = "fl_customerpropertyy",
        NameExistsProc = "CostcentermasterExists",
        CodeExistsProc = "CostcentermasterExistsCode",
        InsertProc = "InsertCostcenterMaster",
        UpdateProc = "UpdateCostcenterMasterdetails",
        MasterIndex = 4,
        // frm_costcenter_master calls ListCustomCombobox(cmb, i + 1, "1"): it shares account master's options.
        ComboMasterIndex = "1",
        ExtraField = new ExtraFieldDefinition("fbudget", "Budget"),
        DefaultAccountType = 0,
        ContactFields = false
    };

    /// <summary>
    /// frm_accountsearch("5") + frm_warehouse_master. Same form as Cost Center without Budget; its
    /// fprinter column is never set by the desktop (always 0) and is kept as stored on edit.
    /// </summary>
    public static readonly TreeMasterDefinition Warehouse = new()
    {
        Key = "Warehouse",
        DisplayName = "Warehouse",
        RightsModule = "Warehouse Master",
        MasterTable = "fl_warehouse",
        HeaderTable = "fl_warehouseheader",
        CustomTable = "fl_warehousemastercustom",
        AttachTable = "fl_warehousemasterAttach",
        SettingsTable = "fl_warehousemastersettings",
        PropertyTable = "fl_customerpropertyy",
        NameExistsProc = "WarehousemasterExists",
        CodeExistsProc = "WarehousemasterExistsCode",
        InsertProc = "InsertWarehouseMaster",
        UpdateProc = "UpdateWarehouseMasterdetails",
        MasterIndex = 5,
        ComboMasterIndex = "1",  // frm_warehouse_master: ListCustomCombobox(cmb, i + 1, "1")
        ExtraField = null,
        DefaultAccountType = 0,
        ContactFields = false
    };

    /// <summary>
    /// frm_accountsearch("2") + frm_shipto_master: the Account Master form with a Customer link.
    /// Rights are "Shipto Master,*" (the desktop form checks "Product Master,add/edit", a copy-paste slip).
    /// </summary>
    public static readonly TreeMasterDefinition ShipTo = new()
    {
        Key = "ShipTo",
        DisplayName = "Ship To",
        RightsModule = "Shipto Master",
        MasterTable = "fl_shiptomaster",
        HeaderTable = "fl_shiptoheader",
        CustomTable = "fl_shiptomastercustom",
        AttachTable = "fl_shiptomasterAttach",
        SettingsTable = "fl_shipTomastersettings",
        PropertyTable = "fl_customerpropertyy",
        NameExistsProc = "ShipToExists",
        CodeExistsProc = "ShipToExistsCode",
        InsertProc = "InsertShiptomaster",
        UpdateProc = "UpdateShiptoMasterdetails",
        MasterIndex = 2,
        ComboMasterIndex = "1",  // frm_shipto_master: ListCustomCombobox(cmb, i + 1, "1")
        ExtraField = null,
        AccountProfile = new AccountProfileDefinition
        {
            LinkCustomer = true,
            CheckBankCashGroup = true,
            MandatoryAccountTypes = AccountTypes.Parties
        }
    };

    /// <summary>
    /// frm_accountsearch("3") + frm_product_master, with its side tables fl_unitconversion (one row per
    /// product) and fl_ratemaster (selling/buying rates per price book and effective date).
    /// </summary>
    public static readonly TreeMasterDefinition Product = new()
    {
        Key = "ProductMaster",
        DisplayName = "Product",
        RightsModule = "Product Master",
        MasterTable = "fl_productmaster",
        HeaderTable = "fl_productheader",
        CustomTable = "fl_productmastercustom",
        AttachTable = "fl_productmasterAttach",
        SettingsTable = "fl_productmastersettings",
        PropertyTable = "fl_customerpropertyy",
        NameExistsProc = "ProductmasterExists",
        CodeExistsProc = "ProductmasterExistsCode",
        InsertProc = "InsertProductmaster",
        UpdateProc = "UpdateProductMasterdetails",
        MasterIndex = 3,
        ComboMasterIndex = "1",  // frm_product_master: ListCustomCombobox(cmb, i + 1, "1")
        ProductProfile = new ProductProfileDefinition(
            RateTable: "fl_ratemaster",
            UnitConversionTable: "fl_unitconversion",
            BarcodeExistsProc: "ProductmasterbarcodeExists",
            Barcode2ExistsProc: "Productmasterbarcode1Exists")
    };

    /// <summary>frm_accountsearch("1") + frm_account_master: the chart of accounts (customers, suppliers, ledgers).</summary>
    public static readonly TreeMasterDefinition Account = new()
    {
        Key = "AccountMaster",
        DisplayName = "Account",
        RightsModule = "Account Master",
        MasterTable = "fl_customermaster",
        HeaderTable = "fl_customerheader",
        CustomTable = "fl_customermastercustom",
        AttachTable = "fl_customermasterAttach",
        SettingsTable = "fl_customermastersettings",
        PropertyTable = "fl_customerpropertyy",
        NameExistsProc = "CustomermasterExists",
        CodeExistsProc = "CustomermasterExistsCode",
        InsertProc = "InsertCustomermaster",
        UpdateProc = "UpdateCustomerMasterdetails",
        MasterIndex = 1,
        ComboMasterIndex = "1",
        ExtraField = null,
        AccountProfile = new AccountProfileDefinition
        {
            LinkCostCenterAndShipTo = true,
            ValidateEmail = true,
            CheckGroupTypeFamily = true,
            MandatoryAccountTypes = AccountTypes.Parties
        }
    };
}

/// <summary>Tree-master rights actions (Form1 builds these from "&lt;module&gt;,&lt;action&gt;").</summary>
public static class TreeRightActions
{
    public const string Add = "add";
    public const string Edit = "edit";
    public const string Delete = "delete";
    public const string AddGroup = "addgrp";
    public const string DeleteGroup = "delgrp";

    /// <summary>frm_accountsearch btn_move: move rows or a group to another group.</summary>
    public const string Move = "move";
}
