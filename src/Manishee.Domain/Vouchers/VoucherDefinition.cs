namespace Manishee.Domain.Vouchers;

/// <summary>
/// One voucher type. The desktop runs all of them through frm_salinv(vouchertype); the
/// type selects the settings row, the side tables and the captions.
/// </summary>
public sealed class VoucherDefinition
{
    /// <summary>fl_vouchertypes.fvouchertype = fl_data.fvchindex = fl_header.vind.</summary>
    public required int Index { get; init; }
    public required string Title { get; init; }

    /// <summary>Menu caption used in rights ("Sales Invoice,view").</summary>
    public required string RightsItem { get; init; }

    /// <summary>MVC controller serving this type.</summary>
    public required string Controller { get; init; }

    public required string PartyLabel { get; init; }
    public required string AccountLabel { get; init; }
    public required string NumberLabel { get; init; }
    public required string OrderNoLabel { get; init; }

    /// <summary>The party control writes fl_data.fdebitacc for every voucher type seen so far (sales and purchase).</summary>
    public required bool PartyIsDebit { get; init; }

    /// <summary>
    /// fl_vouchertypes.AccountSign as a factor: dr (party debited, stock out: sales) = −1, cr (party credited,
    /// stock in: purchase) = +1. First-row debit = Sign × net, credit = −Sign × total, bill = Sign × net,
    /// fl_header.finvoicetot = Sign × net, fqty2 / fpostqty = Sign × qty.
    /// </summary>
    public required int Sign { get; init; }

    public bool StockOut => Sign < 0;

    /// <summary>
    /// Lines of weighted-average products get their stock value from the stock ledger (desktop
    /// GetStockValueForSalesReturn): sales invoice, sales return, purchase return, orders, delivery note.
    /// </summary>
    public required bool AverageCost { get; init; }

    /// <summary>Lines store the settings formula fstockvalue (purchase, opening stock, purchase order, receipt note).</summary>
    public required bool StockValueFromFormula { get; init; }

    public VoucherKind Kind { get; init; } = VoucherKind.Inventory;

    /// <summary>
    /// frm_salinv "Add Shipping" (chkb_add_shipping): only sales-side vouchers have it (voucherfdflg 2, 3); the
    /// desktop forces it off for purchase bills/returns, opening stock and stock vouchers, which keep ship to 0.
    /// </summary>
    public bool AddShipping { get; init; }

    /// <summary>
    /// Bill type of the amount not adjusted against bills: invoices/returns always a new reference (1); cash vouchers
    /// let the user choose on account (2, the default) or a new reference; journal-kind lines too (Frm_billadjustment
    /// flgchk 2 has both boxes; the web defaults to a new reference there).
    /// </summary>
    public bool RemainderChoice => Kind is VoucherKind.CashBank or VoucherKind.Journal;

    /// <summary>
    /// frm_salinv voucherfdflg 4 / 5 / 6 (Opening Stock, Stock Excess, Stock Shortage): stock only. The form hides the
    /// party, the account, due date, place of supply, payment terms, order date, shipping, currency and round off; the
    /// order no box becomes "Narration"; the voucher never posts to accounts (chk_update_finance off) and has no bills.
    /// </summary>
    public bool StockOnly { get; init; }

    /// <summary>
    /// Opening Stock, Opening Balance: dated the day before the financial year starts (GetPreviousDateFromFinYear), not
    /// editable.
    /// </summary>
    public bool FixedOpeningDate { get; init; }

    /// <summary>
    /// Stock Excess / Shortage: each line is valued at the stock ledger's average rate (GetStockValueForSalesReturn, every
    /// valuation method), then its rate = stock value / quantity and gross = stock value (GetStockValueAndInsertRateGross);
    /// the rate typed is not required.
    /// </summary>
    public bool RateFromStockValue { get; init; }

    /// <summary>
    /// A line can need a rate: not on the Stock menu's vouchers (Opening Stock, Stock Excess, Stock Shortage). It needs one
    /// only when Transaction Settings makes the grid's Rate column Mandatory (web only: the desktop always asks for it).
    /// </summary>
    public bool RateRequired => !StockOnly && !RateFromStockValue;

    /// <summary>
    /// frm_salinv hides and clears chk_update_finance: the voucher never posts to accounts and has no bills (Purchase
    /// Order, Good Received Note, Sales Order, Delivery Note, Sales Quotation: voucherfdflg 9-13).
    /// </summary>
    public bool FinanceOff { get; init; }

    /// <summary>
    /// frm_salinv hides and clears chkb_update_stock: the voucher never moves stock (Purchase Order, Sales Order, Sales
    /// Quotation, Debit Note, Credit Note: voucherfdflg 9, 11, 13, 20, 21).
    /// </summary>
    public bool StockOff { get; init; }

    /// <summary>
    /// Journal kind (frm_salinv voucherfdflg 18 / 19: Journal, Contra): the lines' debits must equal their credits ("Debit Does
    /// Not Equal to Credit Amount"). Opening Balance (22) has no such check: its other side is <see cref="BalancingAccount"/>.
    /// </summary>
    public bool MustBalance { get; init; }

    /// <summary>
    /// Journal kind: the account every row posts against instead of another line's (fl_data.fcreditacc), with fcreditamount
    /// the negated amount; 0 = none. Opening Balance: 2, the Opening Balance Control A/c (frm_salinv: fcreditacc = 2).
    /// </summary>
    public int BalancingAccount { get; init; }

    /// <summary>
    /// Contra (LoadCustomerMaster, voucherfdflg 19): with no account group in the settings the lines list the cash and bank
    /// accounts (account types 4 and 5 and the accounts under them: TransactionLoadChainGroupPRPC).
    /// </summary>
    public bool CashBankAccountsOnly { get; init; }

    private readonly string? _reportRightsItem;

    /// <summary>The Report menu item and its right ("Sales Report,view", "Opening Stock Report,view", ...).</summary>
    public string ReportRightsItem { get => _reportRightsItem ?? RightsItem + " Report"; init => _reportRightsItem = value; }

    public string CustomHeaderTable => $"fl_customheader{Index}";
    public string ExtraBodyTable => $"fl_extrabody{Index}";
}

public static class VoucherTypes
{
    public static readonly VoucherDefinition SalesInvoice = new()
    {
        Index = 3000,
        Title = "Sales Invoice",
        RightsItem = "Sales Invoice",
        ReportRightsItem = "Sales Report",
        Controller = "SalesInvoice",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Invoice No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false,
        AddShipping = true
    };

    public static readonly VoucherDefinition PurchaseBill = new()
    {
        Index = 1,
        Title = "Purchase Bill",
        RightsItem = "Purchase Bill",
        Controller = "PurchaseBill",
        PartyLabel = "Supplier",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Bill No",
        OrderNoLabel = "Supplier Bill No",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = true
    };

    public static readonly VoucherDefinition SalesReturn = new()
    {
        Index = 101,
        Title = "Sales Return",
        RightsItem = "Sales Return",
        Controller = "SalesReturn",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Return No",
        OrderNoLabel = "Invoice No",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = true,
        StockValueFromFormula = false,
        AddShipping = true
    };

    /// <summary>Cash vouchers: the cash/bank account is fdebitacc, the party fcreditacc; one line with the amount.</summary>
    public static readonly VoucherDefinition Receipt = new()
    {
        Index = 701,
        Title = "Receipt",
        RightsItem = "Receipt",
        Controller = "Receipt",
        PartyLabel = "Received From",
        AccountLabel = "Cash / Bank",
        NumberLabel = "Receipt No",
        OrderNoLabel = "Reference No",
        PartyIsDebit = false,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.CashBank
    };

    public static readonly VoucherDefinition Payment = new()
    {
        Index = 3701,
        Title = "Payment",
        RightsItem = "Payment",
        Controller = "Payment",
        PartyLabel = "Paid To",
        AccountLabel = "Cash / Bank",
        NumberLabel = "Payment No",
        OrderNoLabel = "Reference No",
        PartyIsDebit = false,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.CashBank
    };

    /// <summary>Petty Cash (voucherfdflg 17, dr / −): a payment from petty cash, with Payment's form and postings.</summary>
    public static readonly VoucherDefinition PettyCash = new()
    {
        Index = 3801,
        Title = "Petty Cash",
        RightsItem = "Petty Cash",
        Controller = "PettyCash",
        PartyLabel = "Paid To",
        AccountLabel = "Cash / Bank",
        NumberLabel = "Petty Cash No",
        OrderNoLabel = "Remarks",
        PartyIsDebit = false,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.CashBank
    };

    // ---- Journal kind (frm_salinv voucherfdflg 18 / 19 / 22; fl_vouchertypes dr): no party or account on the header, a grid
    // of accounts with a debit or a credit each; the order no box is "Narration".

    /// <summary>Journal (3901): any accounts; debits must equal credits.</summary>
    public static readonly VoucherDefinition Journal = new()
    {
        Index = 3901,
        Title = "Journal",
        RightsItem = "Journal",
        Controller = "Journal",
        PartyLabel = "Account",
        AccountLabel = "Account",
        NumberLabel = "Journal No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.Journal,
        MustBalance = true
    };

    /// <summary>Contra (801): transfers between cash and bank accounts; debits must equal credits.</summary>
    public static readonly VoucherDefinition Contra = new()
    {
        Index = 801,
        Title = "Contra",
        RightsItem = "Contra",
        Controller = "Contra",
        PartyLabel = "Account",
        AccountLabel = "Account",
        NumberLabel = "Contra No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.Journal,
        MustBalance = true,
        CashBankAccountsOnly = true
    };

    /// <summary>
    /// Opening Balance (4201): the accounts' balances on the day before the financial year starts, each against the Opening
    /// Balance Control A/c.
    /// </summary>
    public static readonly VoucherDefinition OpeningBalance = new()
    {
        Index = 4201,
        Title = "Opening Balance",
        RightsItem = "Opening Balance",
        Controller = "OpeningBalance",
        PartyLabel = "Account",
        AccountLabel = "Account",
        NumberLabel = "Opening Balance No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        Kind = VoucherKind.Journal,
        FixedOpeningDate = true,
        BalancingAccount = 2
    };

    public static readonly VoucherDefinition PurchaseReturn = new()
    {
        Index = 3101,
        Title = "Purchase Return",
        RightsItem = "Purchase Return",
        Controller = "PurchaseReturn",
        PartyLabel = "Supplier",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Return No",
        OrderNoLabel = "Supplier Bill No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false
    };

    // ---- Purchase menu: Purchase Order (501), Good Received Note (601), Debit Note (4001).

    /// <summary>Purchase Order (voucherfdflg 9, cr / +): no stock, no accounts, no shipping; valued by the settings formula.</summary>
    public static readonly VoucherDefinition PurchaseOrder = new()
    {
        Index = 501,
        Title = "Purchase Order",
        RightsItem = "Purchase Order",
        Controller = "PurchaseOrder",
        PartyLabel = "Vendor",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Purchase Order No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = true,
        FinanceOff = true,
        StockOff = true
    };

    /// <summary>
    /// Good Received Note (desktop "Material Receipt Note", voucherfdflg 10, cr / +): stock in by the settings, no accounts;
    /// Add Shipping stays on the form.
    /// </summary>
    public static readonly VoucherDefinition GoodReceivedNote = new()
    {
        Index = 601,
        Title = "Good Received Note",
        RightsItem = "Good Received Note",
        Controller = "GoodReceivedNote",
        PartyLabel = "Vendor",
        AccountLabel = "Purchase A/c",
        NumberLabel = "MRN No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = true,
        AddShipping = true,
        FinanceOff = true
    };

    /// <summary>Debit Note (voucherfdflg 20, dr / −): the supplier debited ("Debit A/c"), no stock.</summary>
    public static readonly VoucherDefinition DebitNote = new()
    {
        Index = 4001,
        Title = "Debit Note",
        RightsItem = "Debit Note",
        Controller = "DebitNote",
        PartyLabel = "Debit A/c",
        AccountLabel = "Credit A/c",
        NumberLabel = "Debit No",
        OrderNoLabel = "Invoice No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = false,
        StockValueFromFormula = false,
        AddShipping = true,
        StockOff = true
    };

    // ---- Sales menu: Sales Order (3301), Delivery Note (3401), Credit Note (901), Estimation (3201), Sales Quotation (3501).

    /// <summary>Sales Order (voucherfdflg 11, dr / −): no stock, no accounts; Add Shipping kept.</summary>
    public static readonly VoucherDefinition SalesOrder = new()
    {
        Index = 3301,
        Title = "Sales Order",
        RightsItem = "Sales Order",
        Controller = "SalesOrder",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Sales Order No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false,
        AddShipping = true,
        FinanceOff = true,
        StockOff = true
    };

    /// <summary>Delivery Note (voucherfdflg 12, dr / −): stock out by the settings at the average rate, no accounts.</summary>
    public static readonly VoucherDefinition DeliveryNote = new()
    {
        Index = 3401,
        Title = "Delivery Note",
        RightsItem = "Delivery Note",
        Controller = "DeliveryNote",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Delivery Note No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false,
        AddShipping = true,
        FinanceOff = true
    };

    /// <summary>Credit Note (voucherfdflg 21, cr / +): the customer credited ("Credit A/c"), no stock.</summary>
    public static readonly VoucherDefinition CreditNote = new()
    {
        Index = 901,
        Title = "Credit Note",
        RightsItem = "Credit Note",
        Controller = "CreditNote",
        PartyLabel = "Credit A/c",
        AccountLabel = "Debit A/c",
        NumberLabel = "Credit No",
        OrderNoLabel = "Invoice No",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = false,
        AddShipping = true,
        StockOff = true
    };

    /// <summary>Estimation (voucherfdflg 8, dr / −): a sales invoice without shipping; stock and accounts by the settings.</summary>
    public static readonly VoucherDefinition Estimation = new()
    {
        Index = 3201,
        Title = "Estimation",
        RightsItem = "Estimation",
        Controller = "Estimation",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Estimation No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false
    };

    /// <summary>Sales Quotation (voucherfdflg 13, dr / −): no stock, no accounts, no shipping.</summary>
    public static readonly VoucherDefinition SalesQuotation = new()
    {
        Index = 3501,
        Title = "Sales Quotation",
        RightsItem = "Sales Quotation",
        Controller = "SalesQuotation",
        PartyLabel = "Customer",
        AccountLabel = "Sales A/c",
        NumberLabel = "Quotation No",
        OrderNoLabel = "Customer Order No",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false,
        FinanceOff = true,
        StockOff = true
    };

    // ---- Stock menu (frm_salinv 201 / 301 / 1001). The party and account labels are the desktop's (hidden) captions.

    /// <summary>Opening Stock (fl_vouchertypes cr / +): valued by the settings formula, as a purchase bill.</summary>
    public static readonly VoucherDefinition OpeningStock = new()
    {
        Index = 201,
        Title = "Opening Stock",
        RightsItem = "Opening Stock",
        Controller = "OpeningStock",
        PartyLabel = "Vendor",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Document No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = false,
        StockValueFromFormula = true,
        StockOnly = true,
        FixedOpeningDate = true
    };

    /// <summary>Stock Excess (cr / +): stock in at the average rate.</summary>
    public static readonly VoucherDefinition StockExcess = new()
    {
        Index = 301,
        Title = "Stock Excess",
        RightsItem = "Stock Excess",
        Controller = "StockExcess",
        PartyLabel = "Vendor",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Document No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = 1,
        AverageCost = true,
        StockValueFromFormula = false,
        StockOnly = true,
        RateFromStockValue = true
    };

    /// <summary>Every voucher type the web has a screen for (kept after the definitions: static fields initialise in order).</summary>
    public static IReadOnlyList<VoucherDefinition> All =>
    [
        SalesInvoice, PurchaseBill, SalesReturn, Receipt, Payment, PettyCash, Journal, Contra, OpeningBalance, PurchaseReturn,
        PurchaseOrder, GoodReceivedNote, DebitNote, SalesOrder, DeliveryNote, CreditNote, Estimation, SalesQuotation,
        OpeningStock, StockExcess, StockShortage
    ];

    /// <summary>Stock Shortage (dr / −): stock out at the average rate.</summary>
    public static readonly VoucherDefinition StockShortage = new()
    {
        Index = 1001,
        Title = "Stock Shortage",
        RightsItem = "Stock Shortage",
        Controller = "StockShortage",
        PartyLabel = "Vendor",
        AccountLabel = "Purchase A/c",
        NumberLabel = "Document No",
        OrderNoLabel = "Narration",
        PartyIsDebit = true,
        Sign = -1,
        AverageCost = true,
        StockValueFromFormula = false,
        StockOnly = true,
        RateFromStockValue = true
    };
}

public enum VoucherKind
{
    /// <summary>Product lines (invoices, bills, returns): calculator, stock, average cost.</summary>
    Inventory,

    /// <summary>Receipt, payment, petty cash: one amount line, no products or stock.</summary>
    CashBank,

    /// <summary>Journal, contra, opening balance: account lines with a debit or a credit each; no party, products or stock.</summary>
    Journal
}

/// <summary>fl_data.fsuspendflg as frm_salinv shows it (2 = deleted rows, never listed).</summary>
public enum VoucherStatus
{
    Approved = 0,
    Suspended = 1,
    Import = 3
}
