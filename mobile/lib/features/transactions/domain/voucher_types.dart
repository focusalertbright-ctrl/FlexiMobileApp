/// How a voucher type's lines are entered (app.voucher_definitions.kind).
enum VoucherKind { inventory, cashBank, journal }

/// A voucher type (supabase/migrations/20261019000100_vouchers.sql app.voucher_definitions; VoucherDefinition.cs).
class VoucherType {
  const VoucherType({
    required this.index,
    required this.title,
    required this.partyLabel,
    required this.accountLabel,
    required this.numberLabel,
    required this.orderNoLabel,
    required this.sign,
    this.kind = VoucherKind.inventory,
    this.addShipping = false,
    this.stockOnly = false,
    this.fixedOpeningDate = false,
    this.financeOff = false,
  });

  /// fl_vouchertypes.fvouchertype = fl_header.vind.
  final int index;
  final String title;
  final String partyLabel;
  final String accountLabel;
  final String numberLabel;
  final String orderNoLabel;

  /// dr -1 (sales: party debited, stock out), cr +1 (purchase).
  final int sign;
  final VoucherKind kind;
  final bool addShipping;

  /// Opening Stock, Stock Excess, Stock Shortage: product lines that move stock only, with no party, account or
  /// finance posting (save_voucher's stock_only).
  final bool stockOnly;

  /// Opening Balance and Opening Stock: save_voucher dates them the day before the financial year starts
  /// (fixed_opening_date). Opening Balance lines post against the Opening Balance Control A/c, so debits need not equal
  /// credits.
  final bool fixedOpeningDate;

  /// Delivery Note: stock only moves; no accounts are posted (VoucherDefinition.FinanceOff), so no bills to adjust.
  final bool financeOff;

  /// fl_data.fdebitacc is the party (VoucherDefinition.PartyIsDebit): every type but Receipt, Payment and Petty Cash,
  /// where it is the cash / bank account.
  bool get partyIsDebit => kind != VoucherKind.cashBank;

  /// The open bills this voucher adjusts sit on the other side.
  int get billSide => sign;

  /// Sales Invoice and Purchase Bill take payment terms and a due date (the bill's credit period).
  bool get hasDueDate => index == 3000 || index == 1;

  /// Purchase Bill, Debit Note and Payment: a new party from the voucher is a supplier (Sundry Creditors); Petty Cash:
  /// no group or type (its Paid To takes only Expense and Income/Expense accounts), for the user to pick; else a customer.
  bool? get partyIsSupplier => index == 3801 ? null : index == 1 || index == 3101 || index == 3701;

  /// Purchase Bill and Debit Note: the supplier's bill date beside its bill no (the voucher's date when none is picked,
  /// never after it).
  bool get supplierBillDate => index == 1 || index == 3101;

  /// Opening Balance: one account, its debit or its credit; the other side goes to the Opening Balance Control A/c (the
  /// server's balancing account, not shown), and a customer's / supplier's balance is always a new reference (a bill).
  bool get singleAccount => index == 4201;

  /// Purchase Bill: the supplier's bill number is required (save_voucher refuses it empty).
  bool get orderNoRequired => index == 1;

  /// Sales Invoice, Purchase Bill, Credit Note, Debit Note and Opening Stock lines leave out Freight and Description
  /// (the description stays the product's print name).
  /// Estimation and Delivery Note: the Sales A/c box is hidden (the form keeps the default sales account), and the lines
  /// leave out Discount and Description.
  bool get salesNote => index == 3201 || index == 3401;

  /// The Sales A/c box is hidden (the form keeps the default sales account): Estimation, Delivery Note and Sales Order
  /// (which posts nothing either).
  bool get hidesAccount => salesNote || index == 3301;

  /// Estimation's and Delivery Note's reports have no Sales A/c (the form hides it): no column, no "By Sales A/c"
  /// view, no filter.
  bool get accountHiddenInReports => salesNote;

  bool get simpleLine => index == 3000 || index == 1 || index == 101 || index == 3101 || index == 201;

  /// Petty Cash: the amount and remarks (the Reference No box) alone, no footers (TCS %, overall discount / freight) or Net.
  bool get amountOnly => index == 3801;

  String get dateLabel => numberLabel.endsWith(' No') ? '${numberLabel.substring(0, numberLabel.length - 3)} Date' : 'Date';
}

abstract final class VoucherTypes {
  /// Point of Sale (the desktop's Pos): a sale like a Sales Invoice made on the POS screen, paid there by Cash / UPI /
  /// Card / Others (supabase/migrations/20261216000100_pos.sql). Not in [all]: its own screen makes and deletes it.
  static const pos = VoucherType(index: 4101, title: 'POS Sales', partyLabel: 'Customer', accountLabel: 'Sales A/c',
      numberLabel: 'Bill No', orderNoLabel: 'Customer Order No', sign: -1);
  static const salesInvoice = VoucherType(index: 3000, title: 'Sales Invoice', partyLabel: 'Customer', accountLabel: 'Cost A/c',
      numberLabel: 'Invoice No', orderNoLabel: 'Customer Order No', sign: -1, addShipping: true);
  static const purchaseBill = VoucherType(index: 1, title: 'Purchase Bill', partyLabel: 'Supplier', accountLabel: 'Purchase A/c',
      numberLabel: 'Bill No', orderNoLabel: 'Supplier Bill No', sign: 1);
  static const salesReturn = VoucherType(index: 101, title: 'Credit Note', partyLabel: 'Customer', accountLabel: 'Sales A/c',
      numberLabel: 'Credit Note No', orderNoLabel: 'Invoice No', sign: 1, addShipping: true);
  static const purchaseReturn = VoucherType(index: 3101, title: 'Debit Note', partyLabel: 'Supplier', accountLabel: 'Purchase A/c',
      numberLabel: 'Debit Note No', orderNoLabel: 'Supplier Bill No', sign: -1);
  static const estimation = VoucherType(index: 3201, title: 'Estimation', partyLabel: 'Customer', accountLabel: 'Sales A/c',
      numberLabel: 'Estimation No', orderNoLabel: 'Customer Order No', sign: -1);
  /// Sales Order: what a customer ordered; no stock or accounts move. Shown while Supply Chain Settings turn on Sales
  /// Order into Sales Invoice: invoices are then made from what it still has pending (20270205000100_sales_orders.sql).
  static const salesOrder = VoucherType(index: 3301, title: 'Sales Order', partyLabel: 'Customer', accountLabel: 'Sales A/c',
      numberLabel: 'Sales Order No', orderNoLabel: 'Customer Order No', sign: -1, addShipping: true, financeOff: true);
  static const deliveryNote = VoucherType(index: 3401, title: 'Delivery Note', partyLabel: 'Customer', accountLabel: 'Sales A/c',
      numberLabel: 'Delivery Note No', orderNoLabel: 'Customer Order No', sign: -1, addShipping: true, financeOff: true);
  static const receipt = VoucherType(index: 701, title: 'Receipt', partyLabel: 'Received From', accountLabel: 'Cash / Bank',
      numberLabel: 'Receipt No', orderNoLabel: 'Reference No', sign: 1, kind: VoucherKind.cashBank);
  static const payment = VoucherType(index: 3701, title: 'Payment', partyLabel: 'Paid To', accountLabel: 'Cash / Bank',
      numberLabel: 'Payment No', orderNoLabel: 'Reference No', sign: -1, kind: VoucherKind.cashBank);
  static const pettyCash = VoucherType(index: 3801, title: 'Petty Cash', partyLabel: 'Paid To', accountLabel: 'Cash / Bank',
      numberLabel: 'Petty Cash No', orderNoLabel: 'Remarks', sign: -1, kind: VoucherKind.cashBank);
  static const journal = VoucherType(index: 3901, title: 'Journal', partyLabel: 'Account', accountLabel: 'Account',
      numberLabel: 'Journal No', orderNoLabel: 'Narration', sign: -1, kind: VoucherKind.journal);
  static const openingBalance = VoucherType(index: 4201, title: 'Opening Balance', partyLabel: 'Account', accountLabel: 'Account',
      numberLabel: 'Opening Balance No', orderNoLabel: 'Narration', sign: -1, kind: VoucherKind.journal, fixedOpeningDate: true);
  static const openingStock = VoucherType(index: 201, title: 'Opening Stock', partyLabel: 'Vendor', accountLabel: 'Purchase A/c',
      numberLabel: 'Opening Stock No', orderNoLabel: 'Narration', sign: 1, stockOnly: true, fixedOpeningDate: true);
  // Stock Excess and Stock Shortage, named Stock Adjustment+ / - in the app.
  static const stockExcess = VoucherType(index: 301, title: 'Stock Adjustment+', partyLabel: 'Vendor', accountLabel: 'Purchase A/c',
      numberLabel: 'Stock Adjustment+ No', orderNoLabel: 'Narration', sign: 1, stockOnly: true);
  static const stockShortage = VoucherType(index: 1001, title: 'Stock Adjustment-', partyLabel: 'Vendor', accountLabel: 'Purchase A/c',
      numberLabel: 'Stock Adjustment- No', orderNoLabel: 'Narration', sign: -1, stockOnly: true);

  /// The finance Credit Note (901) and Debit Note (4001) of the web: the app reports on them (their registers) but does
  /// not enter them; the app's "Credit Note" / "Debit Note" entries are the Sales Return (101) / Purchase Return (3101).
  static const creditNoteFinance = VoucherType(index: 901, title: 'Credit Note', partyLabel: 'Credit A/c', accountLabel: 'Debit A/c',
      numberLabel: 'Credit No', orderNoLabel: 'Invoice No', sign: 1);
  static const debitNoteFinance = VoucherType(index: 4001, title: 'Debit Note', partyLabel: 'Debit A/c', accountLabel: 'Credit A/c',
      numberLabel: 'Debit No', orderNoLabel: 'Invoice No', sign: -1);

  /// Every type with a register: those entered, and the finance notes.
  static const reported = [...all, creditNoteFinance, debitNoteFinance];

  /// A register's name in the menus, as the desktop's Report menu calls them.
  static String registerTitle(VoucherType t) => switch (t.index) {
        3000 => 'Sales Register',
        1 => 'Purchase Register',
        101 => 'Sales Return Register',
        3101 => 'Purchase Return Register',
        901 => 'Credit Note Register',
        4001 => 'Debit Note Register',
        _ => '${t.title} Register',
      };

  /// The types the app enters (the server's save_voucher takes the rest too).
  static const all = [salesInvoice, purchaseBill, salesReturn, purchaseReturn, estimation, salesOrder, deliveryNote, receipt, payment, pettyCash, journal, openingBalance,
      openingStock, stockExcess, stockShortage];
}
