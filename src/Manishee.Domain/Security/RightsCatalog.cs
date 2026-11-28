namespace Manishee.Domain.Security;

/// <summary>One grantable action: stored token (frm_role checkbox name without "chk_") and its caption.</summary>
public sealed record RightOption(string Token, string Label);

/// <summary>A menu item; rights are stored as "&lt;Item&gt;,&lt;token&gt;".</summary>
public sealed record RightItem(string Name, IReadOnlyList<RightOption> Options);

public sealed record RightSection(string Name, IReadOnlyList<RightItem> Items);

/// <summary>
/// What frm_role offers. The desktop builds its tree from the main menu (Form1.menuStrip1, minus
/// License/Logout) and shows checkboxes per section (frm_role.tree_role_AfterSelect):
/// tree masters get group/move/search/customize, other masters add/edit/delete, Admin/Company/Report/
/// Resave/GST only view, transaction sections add print/suspend/negative-stock/user-control.
/// Item names are the menu captions, which is what each screen checks ("Costcenter Master,addgrp").
/// </summary>
public static class RightsCatalog
{
    public static readonly RightOption View = new("view", "View");
    public static readonly RightOption Add = new("add", "Add");
    public static readonly RightOption Edit = new("edit", "Edit");
    public static readonly RightOption Delete = new("delete", "Delete");
    public static readonly RightOption AddGroup = new("addgrp", "Add Group");
    public static readonly RightOption DeleteGroup = new("delgrp", "Delete Group");
    public static readonly RightOption Move = new("move", "Move");
    public static readonly RightOption DetailedSearch = new("dsearch", "Detailed Search");
    public static readonly RightOption Customize = new("customize", "Add Fields");
    public static readonly RightOption AllowNegativeStock = new("alownegativestock", "Allow Negative Stock");
    public static readonly RightOption Print = new("print", "Print");
    public static readonly RightOption Suspend = new("suspend", "Suspend");
    public static readonly RightOption AllowUserControl = new("allowusercontrol", "Allow User Control");

    private static readonly RightOption[] TreeMasterOptions = [View, Add, Edit, Delete, AddGroup, DeleteGroup, Move, DetailedSearch, Customize];
    private static readonly RightOption[] MasterOptions = [View, Add, Edit, Delete];
    private static readonly RightOption[] ViewOnly = [View];
    private static readonly RightOption[] VoucherOptions = [View, Add, Edit, Delete, AllowNegativeStock, Print, Suspend, AllowUserControl];

    /// <summary>
    /// Master items using the tree browser (frm_accountsearch). The desktop's own list of "simple"
    /// masters misspells "Payement Terms", so Payment Terms wrongly shows tree options there.
    /// </summary>
    private static readonly HashSet<string> TreeMasters =
        ["Account Master", "Shipto Master", "Product Master", "Costcenter Master", "Warehouse Master"];

    private static RightSection Section(string name, RightOption[] options, params string[] items) =>
        new(name, items.Select(i => new RightItem(i, options)).ToList());

    public static readonly IReadOnlyList<RightSection> Sections =
    [
        Section("Company", ViewOnly, "New Company", "Edit Company", "Financial Master", "Delete Company", "Backup", "Restore"),
        new("Master", new[]
            {
                "Account Master", "Shipto Master", "Product Master", "Costcenter Master", "Warehouse Master", "Payment Terms",
                "City Master", "Tax Master", "Unit Master", "Product Price Book", "Price Book Rate", "Sales Price Book",
                "Currency Master", "Area Master", "Sales Man Master", "Bank Master", "Barcode Settings", "Reminder"
            }.Select(i => new RightItem(i, TreeMasters.Contains(i) ? TreeMasterOptions : MasterOptions)).ToList()),
        Section("Purchase", VoucherOptions, "Purchase Order", "Purchase Bill", "Good Received Note", "Purchase Return", "Debit Note"),
        Section("Sales", VoucherOptions, "Sales Order", "Sales Invoice", "Sales Return", "Delivery Note", "Credit Note", "Estimation", "Sales Quotation", "Pos"),
        Section("Cash And Bank", VoucherOptions, "Receipt", "Payment", "Petty Cash", "Journal", "Contra"),
        Section("Stock", VoucherOptions, "Opening Stock", "Stock Excess", "Stock Shortage"),
        Section("Resave", ViewOnly, "Resave Voucher"),
        Section("Report", ViewOnly,
            "Sales Report", "Purchase Bill Report", "Sales Return Report", "Purchase Return Report", "Opening Stock Report",
            "Stock Excess Report", "Stock Shortage Report", "Stock Ledger Report", "Stock Summary Report", "Stock Reconcilation Report",
            "Estimation Report", "Sales Order Report", "Delivery Note Report", "Credit Note Report", "Sales Quotation Report",
            "Purchase Order Report", "Good Received Note Report", "Debit Note Report", "Receipt Report", "Payment Report",
            "Petty Cash Report", "Journal Report", "Contra Report", "Opening Balance Report", "Receivables", "Payables", "Ledger Report"),
        Section("GST", ViewOnly, "GST Configuration", "GST Offline"),
        // "Role" sits under Admin in the menu, but the role screen itself checks Role,add / Role,edit.
        new("Admin",
            new[]
            {
                "Master Setting", "Users", "Master Settings", "Transaction Settings", "FinancialYear Setting", "InventorySettings",
                "Role", "Email Template", "Print Settings", "Product Master Import", "Costcenter Master Import",
                "Warehouse Master Import", "Account Master Import", "Shipto Master Import", "Tax Master Import", "Unit Master Import",
                "Payment Terms Master Import", "Area Master Import", "Sale Master Import", "Currently Loged User",
                "Print Settings Manual", "Transaction Import", "Email Settings", "Email History", "Supply Chain Settings", "Patch",
                "WhatsApp", "Email Print Settings"
            }.Select(i => new RightItem(i, i == "Role" ? MasterOptions : ViewOnly)).ToList())
    ];

    /// <summary>Every grantable "Item,token" entry.</summary>
    public static readonly IReadOnlySet<string> AllEntries =
        Sections.SelectMany(s => s.Items).SelectMany(i => i.Options.Select(o => Entry(i.Name, o.Token))).ToHashSet(StringComparer.Ordinal);

    public static string Entry(string item, string token) => $"{item},{token}";
}
