import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

import '../../../core/format.dart';
import '../application/report_providers.dart';
import '../domain/ai_reports.dart';
import '../domain/report_models.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

// Reports › AI Reports: Sales Forecasting, Business Health, Expense Analysis, Abnormal Transactions, Customer
// Insights and Smart Stock Reorder. Each opens on its findings in plain words (Insights) with the figures behind them
// (Details, which Export and Print take). The analysis is in ../domain/ai_reports.dart.

const aiColor = Color(0xFF7C3AED);

(IconData, Color) _look(AiLevel l) => switch (l) {
      AiLevel.good => (Icons.check_circle_outline, const Color(0xFF16A34A)),
      AiLevel.info => (Icons.lightbulb_outline, const Color(0xFF2563EB)),
      AiLevel.warning => (Icons.warning_amber_rounded, const Color(0xFFD97706)),
      AiLevel.alert => (Icons.error_outline, const Color(0xFFDC2626)),
    };

class AiInsightCard extends StatelessWidget {
  const AiInsightCard(this.insight, {super.key});

  final AiInsight insight;

  @override
  Widget build(BuildContext context) {
    final (icon, color) = _look(insight.level);
    return Card(
      margin: const EdgeInsets.only(bottom: 8),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12), side: BorderSide(color: color.withValues(alpha: .35))),
      child: ListTile(
        leading: Icon(icon, color: color),
        title: Text(insight.title, style: const TextStyle(fontWeight: FontWeight.w600)),
        subtitle: insight.detail.isEmpty ? null : Text(insight.detail),
      ),
    );
  }
}

/// An AI report's body: the totals, then Insights (the findings, with [header] above them) or Details (the grid).
class AiReportBody extends StatefulWidget {
  const AiReportBody({
    super.key,
    required this.tiles,
    required this.insights,
    required this.table,
    this.header,
    this.extra = const [],
    this.hint = '',
    this.canTap,
    this.onTap,
  });

  final List<(String, String)> tiles;
  final List<AiInsight> insights;
  final ReportTable table;
  final Widget? header;

  /// Shown under the insights (an indicator list, a weekday chart...).
  final List<Widget> extra;
  final String hint;
  final bool Function(int row)? canTap;
  final void Function(int row)? onTap;

  @override
  State<AiReportBody> createState() => _AiReportBodyState();
}

class _AiReportBodyState extends State<AiReportBody> {
  bool _details = false;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        SummaryTiles(widget.tiles),
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 8, 16, 4),
          child: SegmentedButton<bool>(
            key: const Key('aiReportView'),
            segments: const [
              ButtonSegment(value: false, icon: Icon(Icons.auto_awesome, size: 18), label: Text('Insights')),
              ButtonSegment(value: true, icon: Icon(Icons.table_rows_outlined, size: 18), label: Text('Details')),
            ],
            selected: {_details},
            onSelectionChanged: (s) => setState(() => _details = s.first),
          ),
        ),
        Expanded(
          child: _details
              ? ReportGrid(table: widget.table, hint: widget.hint, canTap: widget.canTap, onTap: widget.onTap, serial: false)
              : ListView(
                  padding: const EdgeInsets.fromLTRB(16, 8, 16, 32),
                  children: [
                    if (widget.header != null) ...[widget.header!, const SizedBox(height: 8)],
                    for (final i in widget.insights) AiInsightCard(i),
                    ...widget.extra,
                    const SizedBox(height: 12),
                    Row(children: [
                      const Icon(Icons.auto_awesome, size: 14, color: aiColor),
                      const SizedBox(width: 6),
                      Expanded(
                        child: Text('Worked out from your own entries. A guide, not a guarantee: check before you act.',
                            style: theme.textTheme.bodySmall),
                      ),
                    ]),
                  ],
                ),
        ),
      ],
    );
  }
}

DateTime _today() {
  final n = DateTime.now();
  return DateTime(n.year, n.month, n.day);
}

/// A period's end, not after today: forecasts and rates work from what has happened.
DateTime _upToToday(DateTime d) => d.isAfter(_today()) ? _today() : d;

String _short(String s, [int n = 22]) => s.length > n ? '${s.substring(0, n - 1)}…' : s;

// ======================================================================= Sales Forecasting

ReportTable salesForecastTable(SalesForecast f) => ReportTable(
      columns: const [
        ReportColumn('Month'),
        ReportColumn('Actual Sales', numeric: true, flex: 2),
        ReportColumn('Forecast', numeric: true, flex: 2),
        ReportColumn('Low', numeric: true, flex: 2),
        ReportColumn('High', numeric: true, flex: 2),
        ReportColumn('Bills', numeric: true, decimals: 0),
        ReportColumn('Avg Bill', numeric: true),
        ReportColumn('Note'),
      ],
      rows: [
        for (final m in f.months.reversed)
          [
            DateFormat('MMM yyyy').format(m.month),
            m.actual,
            m.forecast,
            m.low,
            m.high,
            m.actual == null ? null : m.bills,
            m.averageBill,
            m.partial ? 'So far; forecast is the month' : m.actual == null ? 'Forecast' : '',
          ],
      ],
    );

ReportChart? salesForecastChart(SalesForecast f) {
  final shown = f.months.length > 16 ? f.months.sublist(f.months.length - 16) : f.months;
  if (shown.isEmpty) return null;
  return ReportChart('Sales by month, * forecast', [
    for (final m in shown) ('${monthLabel(m.month)}${m.actual == null || m.partial ? '*' : ''}', m.partial ? m.forecast! : m.actual ?? m.forecast ?? 0),
  ]);
}

class SalesForecastScreen extends ConsumerWidget {
  const SalesForecastScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    Future<(List<AiDay>, DateTime)> load(Period p) async {
      final asOn = _upToToday(p.to);
      return (await reports.aiDaily(Period(DateTime(asOn.year - 2, asOn.month, 1), asOn)), asOn);
    }

    return ReportFrame<(List<AiDay>, DateTime)>(
      title: 'Sales Forecasting',
      asOn: true,
      load: load,
      filterText: 'Forecast from two years of sales',
      table: (d) => salesForecastTable(salesForecast(d.$1, d.$2)),
      chart: (d) => salesForecastChart(salesForecast(d.$1, d.$2)),
      builder: (context, d) {
        final f = salesForecast(d.$1, d.$2);
        final next = f.future.firstOrNull;
        final cur = f.current;
        final max = f.weekdayAverage.fold(0.0, (a, b) => b > a ? b : a);
        const names = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
        return AiReportBody(
          tiles: [
            if (cur != null) ('This month (projected)', money(cur.forecast!)),
            if (next != null) ('Next month', money(next.forecast!)),
            ('Next 30 days', money(f.next30Days)),
            ('Trend a month', pct(f.monthlyTrend)),
          ],
          insights: f.insights,
          table: salesForecastTable(f),
          extra: [
            if (max > 0)
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(12),
                  child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    Text('Average sales by weekday (last 12 weeks)', style: Theme.of(context).textTheme.titleSmall),
                    const SizedBox(height: 8),
                    for (var w = 0; w < 7; w++)
                      Padding(
                        padding: const EdgeInsets.symmetric(vertical: 3),
                        child: Row(children: [
                          SizedBox(width: 36, child: Text(names[w])),
                          Expanded(
                            child: ClipRRect(
                              borderRadius: BorderRadius.circular(4),
                              child: LinearProgressIndicator(value: f.weekdayAverage[w] / max, minHeight: 10, color: aiColor),
                            ),
                          ),
                          SizedBox(width: 96, child: Text(money(f.weekdayAverage[w]), textAlign: TextAlign.end)),
                        ]),
                      ),
                  ]),
                ),
              ),
          ],
        );
      },
    );
  }
}

// ======================================================================= Business Health

ReportTable businessHealthTable(BusinessHealth h) => ReportTable(
      columns: const [
        ReportColumn('Measure', flex: 2),
        ReportColumn('Value', flex: 2),
        ReportColumn('Score', numeric: true, decimals: 0),
        ReportColumn('Status'),
        ReportColumn('What it means', flex: 4),
        ReportColumn('What to do', flex: 4),
      ],
      rows: [for (final i in h.indicators) [i.name, i.value, i.score, i.status, i.meaning, i.advice]],
      totals: ['Health score', '', h.score, h.status, '', ''],
    );

class _ScoreDial extends StatelessWidget {
  const _ScoreDial(this.health);

  final BusinessHealth health;

  @override
  Widget build(BuildContext context) {
    final s = health.score;
    final color = s >= 65 ? const Color(0xFF16A34A) : s >= 45 ? const Color(0xFFD97706) : const Color(0xFFDC2626);
    final theme = Theme.of(context);
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Row(children: [
          SizedBox(
            width: 92,
            height: 92,
            child: Stack(alignment: Alignment.center, children: [
              SizedBox.expand(
                child: CircularProgressIndicator(value: s / 100, strokeWidth: 9, color: color, backgroundColor: color.withValues(alpha: .15)),
              ),
              Text('${s.round()}', key: const Key('healthScore'), style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold, color: color)),
            ]),
          ),
          const SizedBox(width: 16),
          Expanded(
            child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Text(health.status, style: theme.textTheme.titleLarge?.copyWith(color: color)),
              const SizedBox(height: 4),
              for (final i in health.indicators)
                Padding(
                  padding: const EdgeInsets.symmetric(vertical: 2),
                  child: Row(children: [
                    Expanded(child: Text(i.name, style: theme.textTheme.bodySmall)),
                    SizedBox(
                      width: 70,
                      child: LinearProgressIndicator(
                        value: i.score / 100,
                        minHeight: 6,
                        color: i.score >= 65 ? const Color(0xFF16A34A) : i.score >= 45 ? const Color(0xFFD97706) : const Color(0xFFDC2626),
                      ),
                    ),
                  ]),
                ),
            ]),
          ),
        ]),
      ),
    );
  }
}

typedef _HealthData = (List<AiDay>, List<(DateTime, double)>?, AiBalances, DateTime);

class BusinessHealthScreen extends ConsumerWidget {
  const BusinessHealthScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    Future<_HealthData> load(Period p) async {
      final asOn = _upToToday(p.to);
      final (days, profit, balances) = await (
        reports.aiDaily(Period(asOn.subtract(const Duration(days: 455)), asOn)),
        reports.monthlyProfit(Period(DateTime(asOn.year, asOn.month - 11, 1), asOn)).then<List<(DateTime, double)>?>((v) => v, onError: (_) => null),
        reports.aiBalances(asOn),
      ).wait;
      return (days, profit, balances, asOn);
    }

    BusinessHealth of(_HealthData d) => businessHealth(d.$1, d.$2, d.$3, d.$4);
    return ReportFrame<_HealthData>(
      title: 'Business Health',
      asOn: true,
      load: load,
      filterText: 'Last 12 months',
      table: (d) => businessHealthTable(of(d)),
      chart: (d) {
        final h = of(d);
        return h.indicators.isEmpty ? null : ReportChart('Score by measure (points)', [for (final i in h.indicators) (i.name, i.score)]);
      },
      builder: (context, d) {
        final h = of(d);
        return AiReportBody(
          tiles: [
            ('Health score', '${h.score.round()} / 100'),
            ('Sales, 12 months', money(h.sales12)),
            if (h.profit12 != null) ('Net profit, 12 months', money(h.profit12!)),
            ('Cash & bank', money(h.balances.inHand)),
            ('Receivables', money(h.balances.receivables)),
            ('Payables', money(h.balances.payables)),
          ],
          header: h.indicators.isEmpty ? null : _ScoreDial(h),
          insights: h.insights,
          table: businessHealthTable(h),
        );
      },
    );
  }
}

// ======================================================================= Expense Analysis

ReportTable expenseAnalysisTable(ExpenseAnalysis e) => ReportTable(
      columns: const [
        ReportColumn('Expense Account', flex: 3),
        ReportColumn('Group', flex: 2),
        ReportColumn('Amount', numeric: true, flex: 2),
        ReportColumn('Share %', numeric: true),
        ReportColumn('Period Before', numeric: true, flex: 2),
        ReportColumn('Change %', numeric: true),
        ReportColumn('Entries', numeric: true, decimals: 0),
        ReportColumn('Highest Month', flex: 2),
        ReportColumn('Trend'),
        ReportColumn('Flag', flex: 2),
      ],
      rows: [
        for (final a in e.accounts)
          [
            a.account,
            a.group,
            a.total,
            share(a.total, e.total),
            a.previous,
            a.change,
            a.entries,
            a.peak == null ? '' : '${monthLabel(a.peak!.$1)}: ${money(a.peak!.$2)}',
            a.trend,
            [
              if (a.spike != null) 'Unusual month',
              if ((a.change ?? 0) > 20 && a.previous > 0) 'Rising fast',
              if (a.previous.abs() < 0.005) 'New',
            ].join(', '),
          ],
      ],
      totals: ['Total', '${e.accounts.length} accounts', e.total, e.total.abs() < 0.005 ? null : 100.0, e.previous, pctChange(e.total, e.previous), null, '', '', ''],
    );

typedef _ExpenseData = (List<AiExpenseMonth>, List<AiExpenseMonth>, double, Period);

class ExpenseAnalysisScreen extends ConsumerStatefulWidget {
  const ExpenseAnalysisScreen({super.key});

  @override
  ConsumerState<ExpenseAnalysisScreen> createState() => _ExpenseAnalysisScreenState();
}

class _ExpenseAnalysisScreenState extends ConsumerState<ExpenseAnalysisScreen> {
  bool _monthly = false;

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    Future<_ExpenseData> load(Period p) async {
      final length = p.to.difference(p.from).inDays + 1;
      final before = Period(p.from.subtract(Duration(days: length)), p.from.subtract(const Duration(days: 1)));
      final (now, prev, days) = await (reports.aiExpenses(p), reports.aiExpenses(before), reports.aiDaily(p)).wait;
      return (now, prev, days.fold(0.0, (s, d) => s + d.sales), p);
    }

    ExpenseAnalysis of(_ExpenseData d) => expenseAnalysis(d.$1, d.$2, d.$3, d.$4);
    return ReportFrame<_ExpenseData>(
      title: 'Expense Analysis',
      load: load,
      filterText: _monthly ? 'Graph: month by month' : 'Against the same length of time before',
      table: (d) => expenseAnalysisTable(of(d)),
      chart: (d) {
        final e = of(d);
        if (e.accounts.isEmpty) return null;
        return _monthly
            ? ReportChart('Expenses by month', [for (final (m, v) in e.monthTotals) (monthLabel(m), v)])
            : ReportChart.top('Expenses by account', [for (final a in e.accounts) (a.account, a.total)], n: 12);
      },
      filters: SwitchListTile(
        contentPadding: EdgeInsets.zero,
        dense: true,
        title: const Text('Graph month by month'),
        value: _monthly,
        onChanged: (v) => setState(() => _monthly = v),
      ),
      builder: (context, d) {
        final e = of(d);
        return AiReportBody(
          tiles: [
            ('Expenses', money(e.total)),
            ('Period before', money(e.previous)),
            ('Change', pct(pctChange(e.total, e.previous))),
            if (e.sales > 0) ('Of sales', pct(share(e.total, e.sales), sign: false)),
          ],
          insights: e.insights,
          table: expenseAnalysisTable(e),
        );
      },
    );
  }
}

// ======================================================================= Abnormal Transactions

ReportTable anomalyTable(List<FlaggedVoucher> rows) => ReportTable(
      columns: const [
        ReportColumn('Risk'),
        ReportColumn('Date'),
        ReportColumn('Voucher', flex: 2),
        ReportColumn('No'),
        ReportColumn('Party', flex: 3),
        ReportColumn('Amount', numeric: true, flex: 2),
        ReportColumn('Why it was flagged', flex: 5),
        ReportColumn('Saved by', flex: 2),
      ],
      rows: [
        for (final f in rows)
          [
            f.riskLabel,
            f.voucher.date,
            f.voucher.deleted ? '${f.voucher.name} (deleted)' : f.voucher.name,
            f.voucher.number,
            f.voucher.party,
            f.voucher.amount,
            f.reasons,
            f.voucher.createdBy,
          ],
      ],
      totals: ['Total', '', '${rows.length} vouchers', '', '', rows.fold<double>(0.0, (s, f) => s + f.voucher.amount), '', ''],
    );

class AbnormalTransactionsScreen extends ConsumerStatefulWidget {
  const AbnormalTransactionsScreen({super.key});

  @override
  ConsumerState<AbnormalTransactionsScreen> createState() => _AbnormalTransactionsScreenState();
}

class _AbnormalTransactionsScreenState extends ConsumerState<AbnormalTransactionsScreen> {
  String _risk = 'All';
  AnomalyKind? _kind;

  List<FlaggedVoucher> _filter(AnomalyReport r) => [
        for (final f in r.flagged)
          if ((_risk == 'All' || f.riskLabel == _risk) && (_kind == null || f.flags.any((x) => x.kind == _kind))) f,
      ];

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<AiVoucher>>(
      title: 'Abnormal Transactions',
      load: reports.aiVouchers,
      filterText: [if (_risk != 'All') 'Risk: $_risk', if (_kind != null) _kind!.label].join(' · '),
      table: (v) => anomalyTable(_filter(detectAnomalies(v))),
      chart: (v) {
        final rows = _filter(detectAnomalies(v));
        if (rows.isEmpty) return null;
        return ReportChart.sum('Flagged vouchers by reason (points)', [for (final f in rows) for (final k in {for (final x in f.flags) x.kind}) (k.label, 1.0)]);
      },
      filters: Row(children: [
        Expanded(
          child: DropdownButtonFormField<String>(
            key: const Key('anomalyRisk'),
            initialValue: _risk,
            isExpanded: true,
            decoration: const InputDecoration(labelText: 'Risk', border: OutlineInputBorder(), isDense: true),
            items: [for (final r in const ['All', 'High', 'Medium', 'Low']) DropdownMenuItem(value: r, child: Text(r))],
            onChanged: (v) => setState(() => _risk = v ?? 'All'),
          ),
        ),
        const SizedBox(width: 8),
        Expanded(
          flex: 2,
          child: DropdownButtonFormField<AnomalyKind?>(
            key: const Key('anomalyKind'),
            initialValue: _kind,
            isExpanded: true,
            decoration: const InputDecoration(labelText: 'Reason', border: OutlineInputBorder(), isDense: true),
            items: [
              const DropdownMenuItem<AnomalyKind?>(value: null, child: Text('All reasons')),
              for (final k in AnomalyKind.values) DropdownMenuItem(value: k, child: Text(k.label, overflow: TextOverflow.ellipsis)),
            ],
            onChanged: (v) => setState(() => _kind = v),
          ),
        ),
      ]),
      builder: (context, vouchers) {
        final report = detectAnomalies(vouchers);
        final rows = _filter(report);
        return AiReportBody(
          tiles: [
            ('Checked', '${report.checked}'),
            ('Flagged', '${report.flagged.length}'),
            ('High risk', '${report.flagged.where((f) => f.riskLabel == 'High').length}'),
            ('Amount flagged', money(report.flagged.fold(0.0, (s, f) => s + f.voucher.amount))),
          ],
          insights: report.insights,
          table: anomalyTable(rows),
          extra: [
            if (rows.isNotEmpty) ...[
              const SizedBox(height: 8),
              Text('Riskiest vouchers', style: Theme.of(context).textTheme.titleSmall),
              const SizedBox(height: 4),
              for (final f in rows.take(15))
                Card(
                  margin: const EdgeInsets.only(bottom: 6),
                  child: ListTile(
                    leading: CircleAvatar(
                      backgroundColor: (f.riskLabel == 'High' ? const Color(0xFFDC2626) : f.riskLabel == 'Medium' ? const Color(0xFFD97706) : const Color(0xFF64748B))
                          .withValues(alpha: .15),
                      child: Text(f.riskLabel[0]),
                    ),
                    title: Text('${f.voucher.name} ${f.voucher.number} · ${money(f.voucher.amount)}'),
                    subtitle: Text('${day(f.voucher.date)}${f.voucher.party.isEmpty ? '' : ' · ${f.voucher.party}'}\n${f.reasons}'),
                    isThreeLine: true,
                    onTap: f.voucher.deleted ? null : () => openVoucher(context, f.voucher.type, f.voucher.id),
                  ),
                ),
            ],
          ],
          hint: 'Tap a row to open its voucher',
          canTap: (i) => !rows[i].voucher.deleted,
          onTap: (i) => openVoucher(context, rows[i].voucher.type, rows[i].voucher.id),
        );
      },
    );
  }
}

// ======================================================================= Customer Insights

ReportTable customerInsightsTable(List<CustomerInsight> rows) => ReportTable(
      columns: const [
        ReportColumn('Customer', flex: 3),
        ReportColumn('Mobile', flex: 2),
        ReportColumn('Segment'),
        ReportColumn('Bills', numeric: true, decimals: 0),
        ReportColumn('Net Sales', numeric: true, flex: 2),
        ReportColumn('Buys Every (days)', numeric: true, decimals: 0),
        ReportColumn('Last Bill'),
        ReportColumn('Days Since', numeric: true, decimals: 0),
        ReportColumn('Next Expected'),
        ReportColumn('Balance', numeric: true, flex: 2),
        ReportColumn('Last Paid'),
        ReportColumn('Action', flex: 4),
      ],
      rows: [
        for (final c in rows)
          [
            c.customer.name,
            c.customer.mobile,
            c.segment,
            c.customer.bills,
            c.customer.net,
            c.gap,
            c.customer.lastBillEver,
            c.daysSince,
            c.nextExpected,
            c.customer.balance.abs() < 0.005 ? null : c.customer.balance,
            c.customer.lastPaid,
            c.action,
          ],
      ],
      totals: ['Total', '${rows.length} customers', '', rows.fold<int>(0, (s, c) => s + c.customer.bills), rows.fold<double>(0.0, (s, c) => s + c.customer.net), null, '',
          null, '', rows.fold<double>(0.0, (s, c) => s + c.customer.balance), '', ''],
    );

class CustomerInsightsScreen extends ConsumerStatefulWidget {
  const CustomerInsightsScreen({super.key});

  @override
  ConsumerState<CustomerInsightsScreen> createState() => _CustomerInsightsScreenState();
}

class _CustomerInsightsScreenState extends ConsumerState<CustomerInsightsScreen> {
  String? _segment;
  bool _slowOnly = false;

  List<CustomerInsight> _filter(CustomerInsights c) => [
        for (final r in c.customers)
          if ((_segment == null || r.segment == _segment) && (!_slowOnly || r.slowPayer)) r,
      ];

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    CustomerInsights of((List<AiCustomer>, DateTime) d) => customerInsights(d.$1, d.$2);
    return ReportFrame<(List<AiCustomer>, DateTime)>(
      title: 'Customer Insights',
      load: (p) async => (await reports.aiCustomers(p), _upToToday(p.to)),
      filterText: [if (_segment != null) 'Segment: $_segment', if (_slowOnly) 'Slow payers'].join(' · '),
      table: (d) => customerInsightsTable(_filter(of(d))),
      chart: (d) {
        final c = of(d);
        if (c.customers.isEmpty) return null;
        return ReportChart.sum('Net sales by segment', [for (final r in c.customers) (r.segment, r.customer.net)]);
      },
      filters: Wrap(spacing: 6, runSpacing: 4, children: [
        for (final s in customerSegments)
          ChoiceChip(
            label: Text(s),
            selected: _segment == s,
            onSelected: (on) => setState(() => _segment = on ? s : null),
          ),
        FilterChip(label: const Text('Slow payers'), selected: _slowOnly, onSelected: (v) => setState(() => _slowOnly = v)),
      ]),
      builder: (context, d) {
        final c = of(d);
        final rows = _filter(c);
        int count(String s) => c.customers.where((r) => r.segment == s).length;
        return AiReportBody(
          tiles: [
            ('Customers', '${c.customers.length}'),
            ('Champions', '${count('Champion')}'),
            ('At risk', '${count('At risk')}'),
            ('Slow payers', '${c.customers.where((r) => r.slowPayer).length}'),
          ],
          insights: c.insights,
          table: customerInsightsTable(rows),
          extra: [
            if (rows.isNotEmpty) ...[
              const SizedBox(height: 8),
              Text(_segment == null && !_slowOnly ? 'Who to call first' : 'Customers', style: Theme.of(context).textTheme.titleSmall),
              const SizedBox(height: 4),
              for (final r in (_segment == null && !_slowOnly
                      ? rows.where((r) => r.segment == 'At risk' || r.slowPayer || r.action.startsWith('Due'))
                      : rows)
                  .take(15))
                Card(
                  margin: const EdgeInsets.only(bottom: 6),
                  child: ListTile(
                    title: Text(_short(r.customer.name, 40)),
                    subtitle: Text('${r.segment} · ${r.action}'),
                    trailing: Text(money(r.customer.net)),
                  ),
                ),
            ],
          ],
        );
      },
    );
  }
}

// ======================================================================= Smart Stock Reorder

ReportTable stockReorderTable(List<ReorderItem> rows, int targetDays) => ReportTable(
      columns: [
        const ReportColumn('Product', flex: 3),
        const ReportColumn('Unit'),
        const ReportColumn('Status', flex: 2),
        const ReportColumn('Stock', numeric: true, decimals: 3),
        const ReportColumn('Sold a Day', numeric: true, decimals: 3),
        const ReportColumn('Days of Stock', numeric: true, decimals: 0),
        const ReportColumn('Last Sale'),
        ReportColumn('Order for $targetDays days', numeric: true, decimals: 3),
        const ReportColumn('Stock Value', numeric: true, flex: 2),
      ],
      rows: [
        for (final i in rows) [i.product, i.unit, i.status, i.stock, i.perDay, i.daysOfCover, i.lastSale, i.suggested == 0 ? null : i.suggested, i.stockValue],
      ],
      totals: ['Total', '', '${rows.length} products', null, null, null, '', null, rows.fold<double>(0.0, (s, i) => s + i.stockValue)],
    );

typedef _ReorderData = (List<StockRow>, List<SalesAnalysisRow>, Period);

class StockReorderScreen extends ConsumerStatefulWidget {
  const StockReorderScreen({super.key});

  @override
  ConsumerState<StockReorderScreen> createState() => _StockReorderScreenState();
}

class _StockReorderScreenState extends ConsumerState<StockReorderScreen> {
  int _target = 30;
  String? _status;

  StockReorder _of(_ReorderData d) => stockReorder(
        d.$1,
        {for (final s in d.$2) s.productId: (s.netQty, s.lastSale)},
        d.$3,
        targetDays: _target,
        stockFree: {for (final s in d.$2) if (s.stockFree) s.productId},
      );

  List<ReorderItem> _filter(StockReorder r) => [for (final i in r.items) if (_status == null || i.status == _status) i];

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    Future<_ReorderData> load(Period p) async {
      final q = Period(p.from, _upToToday(p.to));
      final (stock, sales) = await (reports.stockSummary(q), reports.salesAnalysis(q)).wait;
      return (stock, sales, q);
    }

    return ReportFrame<_ReorderData>(
      title: 'Smart Stock Reorder',
      load: load,
      filterText: ['Stock for $_target days', ?_status].join(' · '),
      table: (d) => stockReorderTable(_filter(_of(d)), _target),
      chart: (d) {
        final r = _of(d);
        if (r.items.isEmpty) return null;
        return ReportChart.sum('Stock value by status', [for (final i in r.items) (i.status, i.stockValue)]);
      },
      filters: Row(children: [
        Expanded(
          child: DropdownButtonFormField<int>(
            key: const Key('reorderTarget'),
            initialValue: _target,
            decoration: const InputDecoration(labelText: 'Keep stock for', border: OutlineInputBorder(), isDense: true),
            items: [for (final t in const [7, 15, 30, 45, 60, 90]) DropdownMenuItem(value: t, child: Text('$t days'))],
            onChanged: (v) => setState(() => _target = v ?? 30),
          ),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: DropdownButtonFormField<String?>(
            key: const Key('reorderStatus'),
            initialValue: _status,
            isExpanded: true,
            decoration: const InputDecoration(labelText: 'Status', border: OutlineInputBorder(), isDense: true),
            items: [
              const DropdownMenuItem<String?>(value: null, child: Text('All')),
              for (final s in reorderStatuses.where((s) => s != 'No sales')) DropdownMenuItem(value: s, child: Text(s)),
            ],
            onChanged: (v) => setState(() => _status = v),
          ),
        ),
      ]),
      builder: (context, d) {
        final r = _of(d);
        final rows = _filter(r);
        int count(String s) => r.items.where((i) => i.status == s).length;
        return AiReportBody(
          tiles: [
            ('Out of stock', '${count('Out of stock')}'),
            ('Reorder now', '${count('Reorder now')}'),
            ('Reorder soon', '${count('Reorder soon')}'),
            ('Dead stock value', money(r.items.where((i) => i.status == 'Dead stock').fold(0.0, (s, i) => s + i.stockValue))),
          ],
          insights: r.insights,
          table: stockReorderTable(rows, _target),
          extra: [
            if (rows.any((i) => i.suggested > 0)) ...[
              const SizedBox(height: 8),
              Text('Order list', style: Theme.of(context).textTheme.titleSmall),
              const SizedBox(height: 4),
              for (final i in rows.where((i) => i.suggested > 0).take(20))
                Card(
                  margin: const EdgeInsets.only(bottom: 6),
                  child: ListTile(
                    title: Text(_short(i.product, 40)),
                    subtitle: Text('${i.status} · ${quantity(i.stock)} in stock · ${quantity(i.perDay)} ${i.unit} a day'),
                    trailing: Text('Order ${quantity(i.suggested)}'),
                  ),
                ),
            ],
          ],
        );
      },
    );
  }
}
