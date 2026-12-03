import '../../../core/background.dart';
import '../../../core/supabase/company_scoped_db.dart';
import '../../transactions/domain/voucher_draft.dart';
import '../../transactions/domain/voucher_types.dart';
import '../domain/ai_reports.dart';
import '../domain/report_models.dart';
import '../domain/voucher_report.dart';

/// The company's reports, worked out on the server (SECURITY INVOKER RPCs that refuse any company but the locked one;
/// CompanyScopedDb adds p_company_id to every call).
class ReportRepository {
  ReportRepository(this._db);

  final CompanyScopedDb _db;

  Future<List<Map<String, dynamic>>> _rows(String function, Map<String, dynamic> params) async =>
      [for (final r in (await _db.rpc<dynamic>(function, params: params) as List)) Map<String, dynamic>.from(r as Map)];

  /// A report's rows read into [parse]'s type: a year's register or ledger can be thousands of rows, read on a
  /// background isolate (the JSON itself is decoded off the screen's isolate by the Supabase client).
  Future<List<T>> _parsed<T>(String function, Map<String, dynamic> params, T Function(Map<String, dynamic>) parse) async {
    final raw = await _db.rpc<dynamic>(function, params: params) as List? ?? const [];
    return inBackground(() => [for (final r in raw) parse(Map<String, dynamic>.from(r as Map))], size: raw.length);
  }

  Map<String, dynamic> _period(Period p) => {'p_from': isoDate(p.from), 'p_to': isoDate(p.to)};

  /// A voucher type's register; with a party, that party's vouchers only (Invoice History).
  Future<List<RegisterRow>> register(int voucherType, Period p, {int? partyId, bool suspendedOnly = false}) => _parsed(
      'report_voucher_register', {'p_voucher_type': voucherType, ..._period(p), 'p_suspended_only': suspendedOnly, 'p_party': partyId}, RegisterRow.fromJson);

  /// What was posted to Expense, Income/Expense and Trading Expenses accounts in each month of [p] (debit less credit;
  /// report_monthly_expenses): the first day of the month and the amount, months without any left out.
  Future<List<(DateTime, double)>> monthlyExpenses(Period p) => _monthly('report_monthly_expenses', p);

  /// Each month's profit (a loss below zero) in [p]: that month's Profit & Loss, the stock valued from the inventory
  /// (report_monthly_profit), so the months add up to the period's Profit & Loss.
  Future<List<(DateTime, double)>> monthlyProfit(Period p) => _monthly('report_monthly_profit', p);

  Future<List<(DateTime, double)>> _monthly(String function, Period p) async => [
        for (final r in await _rows(function, _period(p))) (DateTime.parse('${r['month']}'), (r['amount'] as num?)?.toDouble() ?? 0),
      ];

  /// Stock Summary of a product / warehouse or group (0: all), with the report's rights (report_stock_summary_for).
  Future<List<StockRow>> stockSummary(Period p, {int product = 0, int warehouse = 0}) =>
      _parsed('report_stock_summary_for', {..._period(p), 'p_product': product, 'p_warehouse': warehouse}, StockRow.fromJson);

  /// Stock Ledger of a product / warehouse or group (0: all).
  Future<List<StockLedgerRow>> stockLedger(Period p, {int product = 0, int warehouse = 0}) =>
      _parsed('report_stock_ledger', {..._period(p), 'p_product': product, 'p_warehouse': warehouse}, StockLedgerRow.fromJson);

  /// The products or warehouses (field 'product' / 'warehouse') a stock report can be narrowed to, groups first.
  Future<List<ReportFilterOption>> stockOptions(String field) async {
    final rows = await _db.select(field == 'warehouse' ? 'fl_warehouse' : 'fl_productmaster', 'fmasterid, fname, fisgrp').neq('fmasterid', 0)
        .order('fisgrp', ascending: false).order('fname');
    return [for (final r in rows) ReportFilterOption((r['fmasterid'] as num).toInt(), '${r['fname'] ?? ''}'.trim(), r['fisgrp'] == 1)];
  }

  /// Inventory settings: "Maintain warehouse-wise stock" (fl_inventorysettings.fenablewarehousestock).
  Future<bool> warehouseWise() async {
    final r = await _db.select('fl_inventorysettings', 'fenablewarehousestock').limit(1).maybeSingle();
    return r?['fenablewarehousestock'] == 1;
  }

  /// Product-wise sales of the period (report_sales_analysis): a product / group narrows to it and below (0: all).
  /// Each product's sales; Service / Asset products marked (SalesAnalysisRow.stockFree).
  Future<List<SalesAnalysisRow>> salesAnalysis(Period p, {int product = 0}) async {
    final (rows, free) = await (
      _parsed('report_sales_analysis', {..._period(p), 'p_product': product}, SalesAnalysisRow.fromJson),
      stockFreeProducts(),
    ).wait;
    for (final r in rows) {
      r.stockFree = free.contains(r.productId);
    }
    return rows;
  }

  /// The company's Service / Asset products, which keep no stock (none if the server cannot say).
  Future<Set<int>> stockFreeProducts() async {
    try {
      final raw = await _db.rpc<dynamic>('stock_free_product_ids') as List? ?? const [];
      return {for (final v in raw) if (v is num) v.toInt() else if (v is Map && v.values.first is num) (v.values.first as num).toInt()};
    } catch (_) {
      return const {};
    }
  }

  // ---------------------------------------------------------------- AI Reports (report_ai_*)

  /// Each day's sales, purchases, expenses, income, receipts and payments, and sales bills.
  Future<List<AiDay>> aiDaily(Period p) => _parsed('report_ai_daily', _period(p), AiDay.fromJson);

  /// Receivables, payables, cash and bank on a date.
  Future<AiBalances> aiBalances(DateTime asOn) async {
    final rows = await _rows('report_ai_balances', {'p_as_on': isoDate(asOn)});
    return rows.isEmpty ? const AiBalances() : AiBalances.fromJson(rows.first);
  }

  /// Each expense account's months.
  Future<List<AiExpenseMonth>> aiExpenses(Period p) => _parsed('report_ai_expenses', _period(p), AiExpenseMonth.fromJson);

  /// The period's vouchers (and those deleted in it) for abnormal transaction detection.
  Future<List<AiVoucher>> aiVouchers(Period p) => _parsed('report_ai_vouchers', _period(p), AiVoucher.fromJson);

  /// Customers' buying and paying.
  Future<List<AiCustomer>> aiCustomers(Period p) => _parsed('report_ai_customers', _period(p), AiCustomer.fromJson);

  Future<List<DayBookRow>> dayBook(Period p) => _parsed('report_day_book', _period(p), DayBookRow.fromJson);

  Future<List<LedgerRow>> ledger(int accountId, Period p) => _parsed('report_ledger', {'p_account': accountId, ..._period(p)}, LedgerRow.fromJson);

  /// Cash Book ([bank] false) or Bank Book: the ledger of every Cash / Bank account ([accountId] 0) or of one.
  Future<List<LedgerRow>> cashBankBook({required bool bank, int accountId = 0, required Period p}) =>
      _parsed('report_cash_bank_book', {'p_bank': bank, 'p_account': accountId, ..._period(p)}, LedgerRow.fromJson);

  Future<List<TrialBalanceRow>> trialBalance(Period p) => _parsed('report_trial_balance', _period(p), TrialBalanceRow.fromJson);

  /// [withStock] false: without the opening and closing stock (no stock valued from the inventory, and the Opening /
  /// Closing Stock accounts left out).
  Future<List<StatementRow>> profitAndLoss(Period p, {bool withStock = true}) async {
    final rows = await _parsed('report_profit_and_loss', {..._period(p), if (!withStock) 'p_stock_from_inventory': false}, StatementRow.fromJson);
    return withSubGroups(withStock ? rows : [for (final r in rows) if (!isStockRow(r)) r]);
  }

  /// Each account's sub groups (Masters › Account groups) between its primary group and itself, so Profit & Loss
  /// shows as a tree. Without them (an error reading the groups) the lines stay under their primary group.
  Future<List<StatementRow>> withSubGroups(List<StatementRow> rows) async {
    final ids = {for (final r in rows) if (r.accountId != 0) r.accountId};
    if (ids.isEmpty) return rows;
    try {
      final (groups, accounts) = await (
        _db.select('fl_customermaster', 'fmasterid, fname, fgrpid').eq('fisgrp', 1),
        _db.select('fl_customermaster', 'fmasterid, fgrpid').inFilter('fmasterid', ids.toList()),
      ).wait;
      int id(Object? v) => (v as num?)?.toInt() ?? 0;
      final parent = {for (final g in groups) id(g['fmasterid']): id(g['fgrpid'])};
      final name = {for (final g in groups) id(g['fmasterid']): '${g['fname'] ?? ''}'.trim()};
      final groupOf = {for (final a in accounts) id(a['fmasterid']): id(a['fgrpid'])};
      return [
        for (final r in rows) r.withPath(subGroupPath(groupOf[r.accountId], parent, name)),
      ];
    } catch (_) {
      return rows;
    }
  }

  /// The groups from [group] up to (not including) its primary group (whose parent is -1 or none), top first.
  static List<String> subGroupPath(int? group, Map<int, int> parent, Map<int, String> name) {
    final path = <String>[];
    final seen = <int>{};
    var g = group;
    while (g != null && g > 0 && seen.add(g)) {
      final up = parent[g];
      if (up == null || up <= 0 || up == g) break; // g is the primary group (or unknown)
      path.add(name[g] ?? '');
      g = up;
    }
    return path.reversed.where((n) => n.isNotEmpty).toList();
  }

  /// An opening or closing stock line of Profit & Loss: the inventory's value, or the Opening Stock (21) / Closing
  /// Stock (22) accounts.
  static bool isStockRow(StatementRow r) =>
      r.accountId == 21 || r.accountId == 22 || const {'opening stock', 'closing stock'}.contains(r.section.trim().toLowerCase());

  Future<List<StatementRow>> balanceSheet(DateTime asOn) => _parsed('report_balance_sheet', {'p_as_on': isoDate(asOn)}, StatementRow.fromJson);

  /// Open bills of a party, or of every party under a group (18 Sundry Debtors, 9 Sundry Creditors).
  Future<List<OutstandingRow>> outstanding({required bool receivables, required int partyOrGroup, required Period p}) =>
      _parsed('report_bill_outstanding', {'p_receivables': receivables, 'p_party': partyOrGroup, ..._period(p)}, OutstandingRow.fromJson);

  Map<String, dynamic> _voucherReportParams(VoucherType type, Period p, VoucherReportFilter f, bool allDates) => {
        'p_voucher_type': type.index,
        ..._period(p),
        'p_all_dates': allDates,
        'p_debit': f.debit,
        'p_credit': f.credit,
        'p_product': f.product,
        'p_cost_center': f.costCenter,
        'p_warehouse': f.warehouse,
        'p_suspended_only': f.suspendedOnly,
      };

  /// The columns of one view of a voucher type's report (fl_reportvchcolumn, fflg = type, fcol2 = view), as the web
  /// reads them. Opening Balance has no report settings on the desktop: it takes the Journal's, its number captioned
  /// "Opening Balance No", or else Date, number, Account and Debit Amount.
  Future<List<VoucherReportColumn>> voucherReportColumns(VoucherType type, VoucherReportMode mode) async {
    Future<List<VoucherReportColumn>> read(int index) async {
      final rows = await _db
          .select('fl_reportvchcolumn', 'freportid, freportcolumn, falies, findex, ftotal, fvisible, fcol1, fdecimal')
          .eq('fflg', '$index')
          .eq('fcol2', VoucherReportModes.key(mode))
          .order('freportid');
      String s(Object? v) => '${v ?? ''}'.trim();
      return [
        for (final r in rows)
          if (s(r['freportcolumn']).isNotEmpty)
            VoucherReportColumn(
              (r['freportid'] as num).toInt(),
              s(r['freportcolumn']),
              s(r['falies']).isNotEmpty ? s(r['falies']) : s(r['freportcolumn']),
              int.tryParse(s(r['findex'])) ?? 0,
              s(r['ftotal']).toLowerCase() == 'yes',
              s(r['fvisible']).toLowerCase() != 'false',
              s(r['fcol1']),
              int.tryParse(s(r['fdecimal'])),
            ),
      ];
    }

    var columns = await read(type.index);
    if (columns.isNotEmpty || type.index != 4201) return shownReportColumns(type, columns);
    columns = await read(3901);
    if (columns.isEmpty) {
      final perVoucher = mode == VoucherReportMode.voucher || mode == VoucherReportMode.detail;
      columns = perVoucher
          ? const [
              VoucherReportColumn(1, 'Date', 'Date', 1, true, true, 'String', null),
              VoucherReportColumn(2, 'InvoiceNo', 'InvoiceNo', 2, true, true, 'String', null),
              VoucherReportColumn(3, 'fdebitacc1', 'Account', 3, true, true, 'Int32', null),
              VoucherReportColumn(4, 'fdebitamount', 'Debit Amount', 4, true, true, 'Double', null),
            ]
          : const [
              VoucherReportColumn(1, 'fdebitacc1', 'Account', 1, true, true, 'Int32', null),
              VoucherReportColumn(2, 'fdebitamount', 'Debit Amount', 2, true, true, 'Double', null),
            ];
    }
    return shownReportColumns(type, columns);
  }

  /// A view's columns as the report shows them: the number captioned as the type names it ("Opening Balance No"), and
  /// Estimation's and Delivery Note's Sales A/c left out.
  static List<VoucherReportColumn> shownReportColumns(VoucherType type, List<VoucherReportColumn> columns) => [
        for (final c in columns)
          if (!(type.accountHiddenInReports && const {'fcreditacc', 'fcreditacc1'}.contains(c.name.toLowerCase())))
            c.name.toLowerCase() == 'invoiceno' && type.index == 4201 ? c.withLabel(type.numberLabel) : c,
      ];

  /// The lines a voucher report is built from (report_voucher_lines), with the text columns [texts] the view shows.
  Future<List<VoucherReportLine>> voucherReportLines(VoucherType type, Period p, VoucherReportFilter f,
      {bool allDates = false, List<String> texts = const []}) async {
    return _parsed('report_voucher_lines', {..._voucherReportParams(type, p, f, allDates), 'p_texts': texts}, VoucherReportLine.fromJson);
  }

  /// A filter's choices for this report run: the masters it covers and the groups above them.
  Future<List<ReportFilterOption>> voucherReportOptions(VoucherType type, String field, Period p, VoucherReportFilter f, {bool allDates = false}) async => [
        for (final r in await _rows('report_voucher_filter_options', {..._voucherReportParams(type, p, f, allDates), 'p_field': field}))
          ReportFilterOption((r['id'] as num).toInt(), '${r['name'] ?? ''}', r['is_group'] == true),
      ];
}
