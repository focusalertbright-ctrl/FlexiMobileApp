// Rows of the report RPCs (supabase/migrations/20261018000400_reports.sql, 20261020000100_report_registers.sql).

double _d(Object? v) => (v as num?)?.toDouble() ?? 0;
int _i(Object? v) => (v as num?)?.toInt() ?? 0;
String _s(Object? v) => '${v ?? ''}'.trim();
DateTime _date(Object? v) => DateTime.parse('$v');

/// A period of a report; defaults to the working financial year up to today.
class Period {
  const Period(this.from, this.to);

  final DateTime from;
  final DateTime to;
}

/// The company's working financial year (fl_companydetails.ffyear -> fl_finacialyear).
class FinancialYear {
  const FinancialYear({required this.id, required this.name, required this.start, required this.end});

  final int id;
  final String name;
  final DateTime start;
  final DateTime end;

  /// From the year's start to today (or its end, for a past year).
  Period get toDate {
    final today = DateTime.now();
    final t = DateTime(today.year, today.month, today.day);
    return Period(start, t.isAfter(end) ? end : t.isBefore(start) ? start : t);
  }
}

/// One voucher of a register (Sales Register, Purchase Register, Invoice History, ...).
class RegisterRow {
  RegisterRow.fromJson(Map<String, dynamic> j)
      : id = _i(j['fhid']),
        number = _s(j['fvoucherno']),
        date = _date(j['fdate']),
        partyId = _i(j['partyid']),
        party = _s(j['partyname']),
        gstin = _s(j['partygstin']),
        taxable = _d(j['taxable']),
        cgst = _d(j['cgst']),
        sgst = _d(j['sgst']),
        igst = _d(j['igst']),
        cess = _d(j['cess']),
        roundOff = _d(j['roundoff']),
        net = _d(j['net']),
        status = _s(j['status']);

  final int id;
  final String number;
  final DateTime date;
  final int partyId;
  final String party;
  final String gstin;
  final double taxable, cgst, sgst, igst, cess, roundOff, net;
  final String status;

  double get tax => cgst + sgst + igst + cess;
}

/// One product on one warehouse of Stock Summary.
class StockRow {
  StockRow.fromJson(Map<String, dynamic> j)
      : productId = _i(j['fprodid']),
        product = _s(j['productname']),
        code = _s(j['productcode']),
        warehouse = _s(j['warehousename']),
        unit = _s(j['unit']),
        group = _s(j['groupname']),
        openingQty = _d(j['opening_qty']),
        openingValue = _d(j['opening_value']),
        receivedQty = _d(j['received_qty']),
        receivedValue = _d(j['received_value']),
        issuedQty = _d(j['issued_qty']),
        issuedValue = _d(j['issued_value']),
        balanceQty = _d(j['balance_qty']),
        balanceValue = _d(j['balance_value']),
        averageRate = _d(j['avg_rate']),
        serials = _s(j['serialnos']);

  final int productId;
  final String product, code, warehouse, unit, group;
  final double openingQty, openingValue, receivedQty, receivedValue, issuedQty, issuedValue, balanceQty, balanceValue, averageRate;

  /// Serial numbers in stock at the period's end.
  final String serials;
}

/// A row of the Stock Ledger (report_stock_ledger, the desktop's stock-ledger.sql): a product heading (row -3), the
/// opening balance (row 0), the movements (1..) and the "Sub Total".
class StockLedgerRow {
  StockLedgerRow.fromJson(Map<String, dynamic> j)
      : date = _s(j['date']),
        voucher = _s(j['voucher']),
        voucherNo = _s(j['voucherno']),
        received = _d(j['qtyreceived']),
        receivedValue = _d(j['qtyrecvalue']),
        issued = _d(j['qtyissue']),
        issuedValue = _d(j['qtyissuevalue']),
        balance = _d(j['balance']),
        balanceValue = _d(j['balvalue']),
        productId = _i(j['fprodid']),
        warehouse = _s(j['warehouse']),
        warehouseId = _i(j['fwarehouse']),
        row = _i(j['row']),
        averageRate = _d(j['avg_rate']),
        voucherType = _i(j['fvchindex']),
        voucherId = _i(j['fhid']),
        serials = _s(j['serialnos']);

  final String date, voucher, voucherNo;
  final double received, receivedValue, issued, issuedValue, balance, balanceValue;
  final int productId;
  final String warehouse;
  final int warehouseId, row;
  final double averageRate;
  final int voucherType, voucherId;
  final String serials;

  bool get isHeading => row == -3;
  bool get isSubTotal => date == 'Sub Total';
  bool get isOpening => row == 0;
}

/// One account movement of a voucher in the Day Book.
class DayBookRow {
  DayBookRow.fromJson(Map<String, dynamic> j)
      : date = _date(j['fdate']),
        voucherType = _i(j['fvchindex']),
        voucherName = _s(j['vouchername']),
        number = _s(j['fvoucherno']),
        voucherId = _i(j['fhid']),
        account = _s(j['accountname']),
        debit = _d(j['debit']),
        credit = _d(j['credit']);

  final DateTime date;
  final int voucherType;
  final String voucherName, number;
  final int voucherId;
  final String account;
  final double debit, credit;
}

/// One line of an account's Ledger; the first is the opening balance (no voucher).
class LedgerRow {
  LedgerRow.fromJson(Map<String, dynamic> j)
      : date = _date(j['fdate']),
        voucherType = _i(j['fvchindex']),
        voucherName = _s(j['vouchername']),
        number = _s(j['fvoucherno']),
        voucherId = _i(j['fhid']),
        particulars = _s(j['particulars']),
        account = _s(j['accountname']),
        debit = _d(j['debit']),
        credit = _d(j['credit']),
        balance = _d(j['balance']);

  final DateTime date;
  final int voucherType;
  final String voucherName, number;
  final int voucherId;
  final String particulars;

  /// The ledger account the line posts to (Cash Book / Bank Book of every account: which cash or bank account).
  final String account;
  final double debit, credit;

  /// Running balance, debit − credit (positive = Dr).
  final double balance;

  bool get isOpening => voucherId == 0;
}

class TrialBalanceRow {
  TrialBalanceRow.fromJson(Map<String, dynamic> j)
      : accountId = _i(j['faccid']),
        code = _s(j['fcode']),
        account = _s(j['accountname']),
        group = _s(j['groupname']),
        root = _s(j['rootname']),
        statement = _s(j['statement']),
        opening = _d(j['opening']),
        debit = _d(j['debit']),
        credit = _d(j['credit']),
        closing = _d(j['closing']);

  final int accountId;
  final String code, account, group, root, statement;

  /// Debit − credit.
  final double opening, debit, credit, closing;
}

/// A line of Profit & Loss (amount: income +, expense −) or of the Balance Sheet (amount positive on its side).
class StatementRow {
  StatementRow.fromJson(Map<String, dynamic> j)
      : section = _s(j['section'] ?? j['side']),
        group = _s(j['groupname']),
        accountId = _i(j['faccid']),
        account = _s(j['accountname']),
        amount = _d(j['amount']),
        path = const [];

  StatementRow._withPath(StatementRow r, this.path)
      : section = r.section,
        group = r.group,
        accountId = r.accountId,
        account = r.account,
        amount = r.amount;

  /// The same line under the sub groups [path] (top first, the primary group left out).
  StatementRow withPath(List<String> path) => StatementRow._withPath(this, path);

  /// P&L: the primary group ("SALES ACCOUNT", "Closing Stock"); Balance Sheet: "Assets" / "Liabilities".
  final String section;
  final String group;
  final int accountId;
  final String account;
  final double amount;

  /// P&L: the sub groups between the primary group and the account, top first (empty: right under the primary group).
  final List<String> path;
}

/// An open bill of Bill Outstanding.
class OutstandingRow {
  OutstandingRow.fromJson(Map<String, dynamic> j)
      : accountId = _i(j['accountid']),
        account = _s(j['accountname']),
        billNo = _s(j['billno']),
        date = _s(j['date']),
        dueDate = _s(j['duedate']),
        invoiceAmount = _d(j['invoiceamount']),
        adjustAmount = _d(j['adjustamount']),
        balance = _d(j['balanceamount']),
        tds = _d(j['tds']),
        debit = _d(j['debit']),
        days = _i(j['ageingdays']),
        voucherNo = _s(j['voucherno']),
        voucherType = _i(j['voucherindex']),
        voucherId = _i(j['headerid']);

  final int accountId;
  final String account, billNo, date, dueDate;
  final double invoiceAmount, adjustAmount, balance, tds, debit;
  final int days;
  final String voucherNo;
  final int voucherType, voucherId;
}

/// A product's sales in a period (report_sales_analysis): Sales Invoice and POS sold, Credit Note returned; quantity in
/// the base unit, value taxable (before tax), amount with tax, cost the stock value moved.
class SalesAnalysisRow {
  SalesAnalysisRow.fromJson(Map<String, dynamic> j)
      : productId = _i(j['fprodid']),
        product = _s(j['productname']),
        code = _s(j['productcode']),
        unit = _s(j['unit']),
        groupId = _i(j['groupid']),
        group = _s(j['groupname']),
        soldQty = _d(j['sold_qty']),
        soldValue = _d(j['sold_value']),
        soldAmount = _d(j['sold_amount']),
        returnQty = _d(j['return_qty']),
        returnValue = _d(j['return_value']),
        returnAmount = _d(j['return_amount']),
        cost = _d(j['cost']),
        bills = _i(j['bills']),
        customers = _i(j['customers']),
        lastSale = j['last_sale'] == null ? null : _date(j['last_sale']);

  final int productId, groupId, bills, customers;
  final String product, code, unit, group;
  final double soldQty, soldValue, soldAmount, returnQty, returnValue, returnAmount, cost;
  final DateTime? lastSale;

  /// A Service / Asset product (stock_free_product_ids): left out of the top and least selling lists.
  bool stockFree = false;

  double get netQty => soldQty - returnQty;
  double get netValue => soldValue - returnValue;
  double get netAmount => soldAmount - returnAmount;
  double get profit => netValue - cost;

  /// Profit as a share of the value sold (0 with nothing sold).
  double get margin => netValue.abs() < 0.005 ? 0 : profit / netValue * 100;

  /// The value per unit sold (0 with nothing sold).
  double get averageRate => netQty.abs() < 0.0005 ? 0 : netValue / netQty;
}
