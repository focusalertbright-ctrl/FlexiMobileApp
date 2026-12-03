import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../../../core/format.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/master_search.dart';
import '../../transactions/application/voucher_providers.dart';
import '../../transactions/domain/voucher_types.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import '../domain/voucher_report.dart';
import 'day_book_screen.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

void _openLedger(BuildContext context, int accountId, String name) {
  if (accountId == 0) return;
  Navigator.of(context).push(MaterialPageRoute(builder: (_) => LedgerScreen(account: MasterOption(id: accountId, name: name))));
}

/// A statement laid out for the grid: the table, its bold rows (headings, sub totals) and the account behind each row
/// (0 for headings), which a tap opens in the Ledger.
class StatementTable {
  StatementTable(this.table, this.emphasis, this.accounts);

  final ReportTable table;
  final Set<int> emphasis;
  final List<(int, String)> accounts;
}

Widget _statementGrid(BuildContext context, StatementTable s) => ReportGrid(
      table: s.table,
      serial: false,
      hint: 'Tap an account to see its ledger',
      emphasis: s.emphasis,
      canTap: (i) => s.accounts[i].$1 != 0,
      onTap: (i) => _openLedger(context, s.accounts[i].$1, s.accounts[i].$2),
    );

/// Trial Balance as a grid: each primary group in bold with its debit and credit, its accounts under it, the totals.
StatementTable trialBalanceTable(List<TrialBalanceRow> rows) {
  final out = <List<Object?>>[], bold = <int>{}, accounts = <(int, String)>[];
  final groups = <String, List<TrialBalanceRow>>{};
  for (final r in rows) {
    groups.putIfAbsent(r.root, () => []).add(r);
  }
  double dr(Iterable<TrialBalanceRow> rs) => rs.where((r) => r.closing > 0).fold<double>(0.0, (s, r) => s + r.closing);
  double cr(Iterable<TrialBalanceRow> rs) => rs.where((r) => r.closing < 0).fold<double>(0.0, (s, r) => s - r.closing);
  for (final g in groups.entries) {
    bold.add(out.length);
    out.add([g.key, '', dr(g.value), cr(g.value)]);
    accounts.add((0, ''));
    for (final r in g.value) {
      out.add(['    ${r.account}', r.code, r.closing > 0 ? r.closing : null, r.closing < 0 ? -r.closing : null]);
      accounts.add((r.accountId, r.account));
    }
  }
  return StatementTable(
    ReportTable(
      columns: const [ReportColumn('Particulars', flex: 3), ReportColumn('Code'), ReportColumn('Debit', numeric: true), ReportColumn('Credit', numeric: true)],
      rows: out,
      totals: ['Total', '', dr(rows), cr(rows)],
    ),
    bold,
    accounts,
  );
}

/// Trial Balance: every account with movements, by its primary group; debit and credit agree.
class TrialBalanceScreen extends ConsumerWidget {
  const TrialBalanceScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<TrialBalanceRow>>(
      title: 'Trial Balance',
      load: reports.trialBalance,
      table: (rows) => trialBalanceTable(rows).table,
      chart: (rows) => ReportChart.sum('Closing by group (Dr +, Cr -)', [for (final r in rows) (r.root, r.closing)]),
      builder: (context, rows) {
        final s = trialBalanceTable(rows);
        final dr = s.table.totals![2] as double, cr = s.table.totals![3] as double;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Debit', money(dr)), ('Credit', money(cr)), ('Difference', money(dr - cr))]),
          Expanded(child: _statementGrid(context, s)),
        ]);
      },
    );
  }
}

/// Profit & Loss as a tree: each primary group in bold with its total, its sub groups (Masters › Account groups) under
/// it in bold with theirs, each level indented further, and the accounts under their own group; then Total income,
/// Total expenses, and the net profit or net loss as the bold total. Amounts show without a minus sign (the Dr/Cr
/// column says income or expense).
StatementTable profitAndLossTable(List<StatementRow> rows) {
  final out = <List<Object?>>[], bold = <int>{}, accounts = <(int, String)>[];
  final groups = <String, List<StatementRow>>{};
  for (final r in rows) {
    groups.putIfAbsent(r.section, () => []).add(r);
  }
  // Income is a credit (Cr), an expense a debit (Dr): amount is income +, expense −.
  String side(double amount) => amount.abs() < 0.005 ? '' : amount > 0 ? 'Cr' : 'Dr';
  String indent(int level) => '    ' * level;
  // The lines under a group at [level] (the primary group is 0): accounts right under it first, then each sub group.
  void tree(List<StatementRow> lines, int level) {
    final direct = [for (final r in lines) if (r.path.length < level) r];
    final subs = <String, List<StatementRow>>{};
    for (final r in lines) {
      if (r.path.length >= level) subs.putIfAbsent(r.path[level - 1], () => []).add(r);
    }
    for (final r in direct) {
      out.add(['${indent(level)}${r.account}', r.amount.abs(), side(r.amount)]);
      accounts.add((r.accountId, r.account));
    }
    for (final g in subs.entries) {
      final total = g.value.fold<double>(0.0, (s, r) => s + r.amount);
      bold.add(out.length);
      out.add(['${indent(level)}${g.key}', total.abs(), side(total)]);
      accounts.add((0, ''));
      tree(g.value, level + 1);
    }
  }
  for (final g in groups.entries) {
    final total = g.value.fold<double>(0.0, (s, r) => s + r.amount);
    bold.add(out.length);
    out.add([g.key, total.abs(), side(total)]);
    accounts.add((0, ''));
    tree(g.value, 1);
  }
  final income = rows.where((r) => r.amount > 0).fold<double>(0.0, (s, r) => s + r.amount);
  final expense = rows.where((r) => r.amount < 0).fold<double>(0.0, (s, r) => s - r.amount);
  for (final (label, value, dc) in [('Total income', income, 'Cr'), ('Total expenses', expense, 'Dr')]) {
    bold.add(out.length);
    out.add([label, value, value == 0 ? '' : dc]);
    accounts.add((0, ''));
  }
  final profit = income - expense;
  return StatementTable(
    ReportTable(
      columns: const [ReportColumn('Particulars', flex: 3), ReportColumn('Amount', numeric: true), ReportColumn('Dr/Cr')],
      rows: out,
      // Net profit: income above expenses, a credit; net loss a debit.
      totals: [profit >= 0 ? 'Net profit' : 'Net loss', profit.abs(), side(profit)],
    ),
    bold,
    accounts,
  );
}

/// Profit & Loss: each income / expense account by its primary group, and the stock valued by Stock Summary; with
/// "Don't include opening and closing stock" ticked (remembered on the phone), without them.
class ProfitAndLossScreen extends ConsumerStatefulWidget {
  const ProfitAndLossScreen({super.key});

  @override
  ConsumerState<ProfitAndLossScreen> createState() => _ProfitAndLossScreenState();
}

class _ProfitAndLossScreenState extends ConsumerState<ProfitAndLossScreen> {
  static const _key = 'report.profitLoss.noStock';
  bool _noStock = false;

  @override
  void initState() {
    super.initState();
    SharedPreferences.getInstance().then((p) {
      if (mounted && p.getBool(_key) == true) setState(() => _noStock = true);
    }).catchError((_) {});
  }

  void _setNoStock(bool v) {
    setState(() => _noStock = v);
    SharedPreferences.getInstance().then((p) => p.setBool(_key, v)).catchError((_) => false);
  }

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<StatementRow>>(
      title: 'Profit & Loss',
      filterKey: _noStock,
      filterText: _noStock ? 'Without opening and closing stock' : '',
      filters: CheckboxListTile(
        key: const Key('plNoStock'),
        contentPadding: EdgeInsets.zero,
        controlAffinity: ListTileControlAffinity.leading,
        dense: true,
        value: _noStock,
        onChanged: (v) => _setNoStock(v ?? false),
        title: const Text("Don't include opening and closing stock"),
      ),
      load: (p) => reports.profitAndLoss(p, withStock: !_noStock),
      table: (rows) => profitAndLossTable(rows).table,
      chart: (rows) {
        final byGroup = ReportChart.sum('By group', [for (final r in rows) (r.section, r.amount)]);
        return ReportChart(byGroup.title, [for (final (g, v) in byGroup.points) (g, v.abs())]);
      },
      builder: (context, rows) {
        final income = rows.where((r) => r.amount > 0).fold<double>(0.0, (s, r) => s + r.amount);
        final expense = rows.where((r) => r.amount < 0).fold<double>(0.0, (s, r) => s - r.amount);
        final profit = income - expense;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Income', money(income)), ('Expenses', money(expense)), (profit >= 0 ? 'Net profit' : 'Net loss', money(profit.abs()))]),
          Expanded(child: _statementGrid(context, profitAndLossTable(rows))),
        ]);
      },
    );
  }
}

/// Balance Sheet as a grid: Liabilities then Assets in bold with their totals, each group in bold with its total, its
/// accounts under it.
StatementTable balanceSheetTable(List<StatementRow> rows) {
  final out = <List<Object?>>[], bold = <int>{}, accounts = <(int, String)>[];
  for (final side in ['Liabilities', 'Assets']) {
    final ofSide = rows.where((r) => r.section == side).toList();
    bold.add(out.length);
    out.add([side.toUpperCase(), ofSide.fold<double>(0.0, (s, r) => s + r.amount)]);
    accounts.add((0, ''));
    final groups = <String, List<StatementRow>>{};
    for (final r in ofSide) {
      groups.putIfAbsent(r.group, () => []).add(r);
    }
    for (final g in groups.entries) {
      bold.add(out.length);
      out.add(['  ${g.key}', g.value.fold<double>(0.0, (s, r) => s + r.amount)]);
      accounts.add((0, ''));
      for (final r in g.value) {
        out.add(['      ${r.account}', r.amount]);
        accounts.add((r.accountId, r.account));
      }
    }
  }
  return StatementTable(
    ReportTable(columns: const [ReportColumn('Particulars', flex: 3), ReportColumn('Amount', numeric: true)], rows: out),
    bold,
    accounts,
  );
}

/// Balance Sheet as on a date: assets and liabilities, the profit to date and the closing stock.
class BalanceSheetScreen extends ConsumerWidget {
  const BalanceSheetScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<StatementRow>>(
      title: 'Balance Sheet',
      asOn: true,
      load: (p) => reports.balanceSheet(p.to),
      table: (rows) => balanceSheetTable(rows).table,
      chart: (rows) => ReportChart.sum('By group', [for (final r in rows) ('${r.section == 'Assets' ? 'A' : 'L'}: ${r.group}', r.amount)]),
      builder: (context, rows) {
        final assets = rows.where((r) => r.section == 'Assets').fold<double>(0.0, (s, r) => s + r.amount);
        final liabilities = rows.where((r) => r.section == 'Liabilities').fold<double>(0.0, (s, r) => s + r.amount);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Assets', money(assets)), ('Liabilities', money(liabilities))]),
          Expanded(child: _statementGrid(context, balanceSheetTable(rows))),
        ]);
      },
    );
  }
}

/// The web's ageing report (AgeingReportBuilder): bill-wise, each party's bills (by voucher type and number) and a bold
/// "Sub Total"; summary, one row per party; both by account, with the balance by age (days since the bill date) and the
/// totals. Customers' TDS and debit columns are captioned TCS and Credit Amount.
class AgeingTable {
  AgeingTable(this.table, this.emphasis, this.bills, this.parties);

  final ReportTable table;
  final Set<int> emphasis;

  /// Per row: its bill (bill-wise rows), else null.
  final List<OutstandingRow?> bills;

  /// Per row: its party (sub total and summary rows), else null.
  final List<(int, String)?> parties;

  static const buckets = [('0-30 days', 0, 30), ('31-60 days', 31, 60), ('61-90 days', 61, 90), ('91-120 days', 91, 120), ('121-180 days', 121, 180),
      ('Above 180 days', 181, 1 << 30)];

  static String title(bool receivables, bool billWise) => (receivables ? 'Customer ' : 'Vendor ') + (billWise ? 'Billwise Ageing' : 'Ageing Summary');

  factory AgeingTable.build(List<OutstandingRow> all, {required bool receivables, required bool billWise}) {
    final columns = [
      const ReportColumn('S.No'),
      if (billWise) ...const [ReportColumn('Bill No'), ReportColumn('Date'), ReportColumn('Due Date')],
      ReportColumn(receivables ? 'Customer Name' : 'Vendor Name', flex: 3),
      const ReportColumn('Invoice Amount', numeric: true),
      const ReportColumn('Adjust Amount', numeric: true),
      const ReportColumn('Balance Amount', numeric: true),
      ReportColumn(receivables ? 'TCS' : 'TDS', numeric: true),
      ReportColumn(receivables ? 'Credit Amount' : 'Debit Amount', numeric: true),
      if (billWise) const ReportColumn('Ageing Days', numeric: true, decimals: 0),
      for (final b in buckets) ReportColumn(b.$1, numeric: true),
    ];
    double round(double v) => double.parse(v.toStringAsFixed(2));
    List<Object?> amounts(List<OutstandingRow> bs) => [
          round(bs.fold(0.0, (s, b) => s + b.invoiceAmount)), round(bs.fold(0.0, (s, b) => s + b.adjustAmount)),
          round(bs.fold(0.0, (s, b) => s + b.balance)), round(bs.fold(0.0, (s, b) => s + b.tds)), round(bs.fold(0.0, (s, b) => s + b.debit)),
        ];
    List<Object?> bucketCells(List<OutstandingRow> bs) => [
          for (final k in buckets) round(bs.where((b) => b.days >= k.$2 && b.days <= k.$3).fold(0.0, (s, b) => s + b.balance)),
        ];

    // By account, voucher type and voucher number in natural order.
    final ordered = [...all]..sort((a, b) {
        if (a.accountId != b.accountId) return a.accountId.compareTo(b.accountId);
        if (a.voucherType != b.voucherType) return a.voucherType.compareTo(b.voucherType);
        return VoucherReportBuilder.numberKey(a.voucherNo).compareTo(VoucherReportBuilder.numberKey(b.voucherNo));
      });
    final byParty = <int, List<OutstandingRow>>{};
    for (final b in ordered) {
      byParty.putIfAbsent(b.accountId, () => []).add(b);
    }
    final rows = <List<Object?>>[], bold = <int>{}, bills = <OutstandingRow?>[], parties = <(int, String)?>[];
    var n = 0;
    for (final list in byParty.values) {
      if (billWise) {
        for (final b in list) {
          rows.add(['${++n}', b.billNo, b.date, b.dueDate, b.account, ...amounts([b]), b.days, ...bucketCells([b])]);
          bills.add(b);
          parties.add(null);
        }
        bold.add(rows.length);
        rows.add(['Sub Total', '', '', '', '', ...amounts(list), null, ...bucketCells(list)]);
      } else {
        rows.add(['${++n}', list.first.account, ...amounts(list), ...bucketCells(list)]);
      }
      if (!billWise || bold.contains(rows.length - 1)) {
        bills.add(null);
        parties.add((list.first.accountId, list.first.account));
      }
    }
    final totals = ordered.isEmpty
        ? null
        : billWise
            ? <Object?>['Total', '', '', '', '', ...amounts(ordered), null, ...bucketCells(ordered)]
            : <Object?>['Total', '', ...amounts(ordered), ...bucketCells(ordered)];
    return AgeingTable(ReportTable(columns: columns, rows: rows, totals: totals), bold, bills, parties);
  }
}

/// Bill Outstanding (Report › Receivables / Payables, the web's ageing report): bill-wise or summary, for a customer /
/// supplier or a group (all Sundry Debtors / Sundry Creditors to start). A bill opens its voucher; a party's sub
/// total or summary row opens its bills.
class OutstandingScreen extends ConsumerStatefulWidget {
  const OutstandingScreen({super.key, this.receivables = true, this.billWise = true, this.party, this.period, this.preset});

  final bool receivables, billWise;
  final MasterOption? party;
  final Period? period;
  final String? preset;

  @override
  ConsumerState<OutstandingScreen> createState() => _OutstandingScreenState();
}

class _OutstandingScreenState extends ConsumerState<OutstandingScreen> {
  late bool _receivables = widget.receivables;
  late bool _billWise = widget.billWise;
  late MasterOption? _party = widget.party;

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    final vouchers = ref.watch(voucherRepositoryProvider);
    // Sundry Debtors (18) / Sundry Creditors (9) when no party is chosen.
    final target = _party?.id ?? (_receivables ? 18 : 9);
    AgeingTable build(List<OutstandingRow> rows) => AgeingTable.build(rows, receivables: _receivables, billWise: _billWise);
    return ReportFrame<({Period period, List<OutstandingRow> rows})>(
      title: AgeingTable.title(_receivables, _billWise),
      filterKey: (_receivables, target),
      initialPeriod: widget.period,
      initialPreset: widget.preset,
      load: (p) async => (period: p, rows: await reports.outstanding(receivables: _receivables, partyOrGroup: target, p: p)),
      filterText: _party == null ? (_receivables ? 'All Sundry Debtors' : 'All Sundry Creditors') : '${_receivables ? 'Customer' : 'Vendor'}: ${_party!.name}',
      table: (run) => build(run.rows).table,
      chart: (run) => ReportChart('Balance by age', [
        for (final (label, lo, hi) in AgeingTable.buckets)
          (label, run.rows.where((r) => r.days >= lo && r.days <= hi).fold<double>(0.0, (s, r) => s + r.balance)),
      ]),
      // Receivables / Payables, then Bill-wise / Summary: each full width on its own line (side by side the labels did
      // not fit a phone).
      filters: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        SegmentedButton<bool>(
          key: const Key('ageingSide'),
          showSelectedIcon: false,
          segments: const [
            ButtonSegment(value: true, icon: Icon(Icons.call_received, size: 18), label: Text('Receivables')),
            ButtonSegment(value: false, icon: Icon(Icons.call_made, size: 18), label: Text('Payables')),
          ],
          selected: {_receivables},
          onSelectionChanged: (v) => setState(() {
            _receivables = v.first;
            _party = null;
          }),
        ),
        const SizedBox(height: 8),
        SegmentedButton<bool>(
          key: const Key('ageingView'),
          showSelectedIcon: false,
          segments: const [
            ButtonSegment(value: true, icon: Icon(Icons.receipt_long_outlined, size: 18), label: Text('Bill-wise')),
            ButtonSegment(value: false, icon: Icon(Icons.summarize_outlined, size: 18), label: Text('Summary')),
          ],
          selected: {_billWise},
          onSelectionChanged: (v) => setState(() => _billWise = v.first),
        ),
        const SizedBox(height: 8),
        MasterField(
          label: _receivables ? 'Customer (all Sundry Debtors)' : 'Vendor (all Sundry Creditors)',
          value: _party,
          clearable: true,
          search: (q) => vouchers.choices(_receivables ? VoucherTypes.salesInvoice : VoucherTypes.purchaseBill, 'party', q),
          onChanged: (p) => setState(() => _party = p),
        ),
      ]),
      builder: (context, run) {
        final rows = run.rows;
        final a = build(rows);
        final balance = rows.fold<double>(0.0, (s, r) => s + r.balance);
        final overdue = rows.where((r) => r.days > 30).fold<double>(0.0, (s, r) => s + r.balance);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Bills', '${rows.length}'), ('Outstanding', money(balance)), ('Over 30 days', money(overdue))]),
          Expanded(
            child: ReportGrid(
              table: a.table,
              serial: false,
              hint: _billWise ? 'Tap a bill to open it; a sub total, the party\'s bills' : 'Tap a party to see its bills',
              emphasis: a.emphasis,
              canTap: (i) => a.bills[i] != null || a.parties[i] != null,
              onTap: (i) {
                final bill = a.bills[i];
                if (bill != null) return openVoucher(context, bill.voucherType, bill.voucherId);
                final party = a.parties[i]!;
                if (_billWise && _party?.id == party.$1) return;
                Navigator.of(context).push(MaterialPageRoute(
                  builder: (_) => OutstandingScreen(
                      receivables: _receivables, billWise: true, party: MasterOption(id: party.$1, name: party.$2), period: run.period, preset: null),
                ));
              },
            ),
          ),
        ]);
      },
    );
  }
}
