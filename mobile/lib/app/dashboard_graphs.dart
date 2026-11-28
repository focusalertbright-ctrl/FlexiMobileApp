import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../core/errors/error_message.dart';
import '../core/format.dart';
import '../core/l10n/app_language.dart';
import '../features/pos/pos_repository.dart';
import '../features/reports/application/report_providers.dart';
import '../features/reports/domain/report_models.dart';
import '../features/reports/presentation/graph_view.dart';
import '../features/reports/presentation/monthly_chart.dart';
import '../features/reports/presentation/report_graph.dart';
import '../features/reports/presentation/report_output.dart';
import '../features/security/rights.dart';
import '../features/transactions/domain/voucher_types.dart';

/// The home screen's graphs: the year's monthly card and the cards below it, each shown only to those whose role may
/// see the report behind it, and picked per phone (Edit).
enum DashboardGraph {
  monthly('Sales & purchases by month', Icons.calendar_month_outlined),
  topCustomers('Top customers', Icons.people_outline),
  topItems('Top selling items', Icons.inventory_2_outlined),
  topPoints('Top customers by points', Icons.loyalty_outlined),
  topSuppliers('Top suppliers', Icons.local_shipping_outlined),
  receivables('Receivables by customer', Icons.call_received),
  payables('Payables by supplier', Icons.call_made),
  cashFlow('Receipts & payments by month', Icons.swap_vert);

  const DashboardGraph(this.title, this.icon);

  final String title;
  final IconData icon;

  /// The role may see the report this graph is drawn from.
  bool allowedFor(Access a) => switch (this) {
        monthly => a.can('Sales Report') || a.can('Purchase Bill Report') || a.can('Profit & Loss'),
        topCustomers => a.can('Sales Report'),
        topItems => a.can('Sales Report') || a.can('POS Report') || a.can('Pos'),
        topPoints => a.can('POS Report') || a.can('Pos'),
        topSuppliers => a.can('Purchase Bill Report'),
        receivables => a.can('Receivables'),
        payables => a.can('Payables'),
        cashFlow => a.can('Receipt Report') || a.can('Payment Report'),
      };
}

/// The graphs picked for the home screen on this phone, in the menu's order.
class DashboardGraphsController extends Notifier<List<DashboardGraph>> {
  static const _key = 'dashboardGraphs';
  static const defaults = [DashboardGraph.monthly, DashboardGraph.topCustomers, DashboardGraph.topItems, DashboardGraph.topPoints, DashboardGraph.receivables];

  /// Graphs added after phones had saved their pick: shown once on such a phone (it can untick them in Edit).
  static const _introduced = [DashboardGraph.topPoints];
  static const _seenKey = 'dashboardGraphs.seen';

  /// Set once the user changes the list, so a late restore does not undo it.
  bool _changed = false;

  @override
  List<DashboardGraph> build() {
    _restore();
    return defaults;
  }

  Future<void> _restore() async {
    try {
      final prefs = await SharedPreferences.getInstance();
      final saved = prefs.getStringList(_key);
      final seen = prefs.getStringList(_seenKey) ?? const [];
      final added = [for (final g in _introduced) if (!seen.contains(g.name)) g.name];
      if (saved != null && !_changed) {
        state = _ordered([...saved, ...added]);
        if (added.isNotEmpty) await prefs.setStringList(_key, [for (final g in state) g.name]);
      }
      if (added.isNotEmpty) await prefs.setStringList(_seenKey, [...seen, ...added]);
    } catch (_) {
      // No storage (tests): the defaults.
    }
  }

  static List<DashboardGraph> _ordered(Iterable<String> names) => [for (final g in DashboardGraph.values) if (names.contains(g.name)) g];

  Future<void> save(Iterable<DashboardGraph> graphs) async {
    _changed = true;
    state = _ordered(graphs.map((g) => g.name));
    try {
      await (await SharedPreferences.getInstance()).setStringList(_key, [for (final g in state) g.name]);
    } catch (_) {
      // Kept for this run only.
    }
  }
}

final dashboardGraphsProvider = NotifierProvider<DashboardGraphsController, List<DashboardGraph>>(DashboardGraphsController.new);

/// How many names a "top" graph shows; the rest are summed as "Others".
const _top = 8;

/// The working year as a report period, or null when the company has none.
Future<Period?> _year(Ref ref) async {
  final fy = await ref.watch(financialYearProvider.future);
  return fy == null ? null : Period(fy.start, fy.end);
}

Future<List<RegisterRow>> _register(Ref ref, VoucherType t) => ref.watch(yearRegisterProvider(t.index).future);

String _party(RegisterRow r) => r.party.trim().isEmpty ? 'Cash sale' : r.party.trim();

/// This year's sales (invoices and POS bills, less credit notes) by customer.
final topCustomersProvider = FutureProvider.autoDispose<ReportChart?>((ref) async {
  if (await _year(ref) == null) return null;
  final (sales, pos, returns) =
      await (_register(ref, VoucherTypes.salesInvoice), _register(ref, VoucherTypes.pos), _register(ref, VoucherTypes.salesReturn)).wait;
  return ReportChart.top('Top customers (this year)', [
    for (final r in [...sales, ...pos]) (_party(r), r.net),
    for (final r in returns) (_party(r), -r.net),
  ], n: _top);
});

/// This year's purchases (less debit notes) by supplier.
final topSuppliersProvider = FutureProvider.autoDispose<ReportChart?>((ref) async {
  if (await _year(ref) == null) return null;
  final (bills, returns) = await (_register(ref, VoucherTypes.purchaseBill), _register(ref, VoucherTypes.purchaseReturn)).wait;
  return ReportChart.top('Top suppliers (this year)', [
    for (final r in bills) (_party(r), r.net),
    for (final r in returns) (_party(r), -r.net),
  ], n: _top);
});

/// This year's best-selling items by amount, less returns (Sales Analysis); the Quantity view ranks by units sold.
final topItemsProvider = FutureProvider.autoDispose<ReportChart?>((ref) async {
  final year = await _year(ref);
  if (year == null) return null;
  final rows = await ref.watch(reportRepositoryProvider).salesAnalysis(year);
  // Service / Asset products are not stock items: not among the top selling.
  final items = [for (final r in rows) if (!r.stockFree) r];
  final value = ReportChart.top('Top selling items (this year)', [for (final r in items) (r.product, r.soldAmount - r.returnAmount)], n: _top);
  // Quantity is ranked on its own: the most units sold first, not the value order.
  final qty = ReportChart.top('x', [for (final r in items) (r.product, r.soldQty - r.returnQty)], n: _top);
  return ReportChart(value.title, value.points, quantityPoints: qty.points);
});

/// This year's customers with the most loyalty points (POS Points Register: the balance as on the year's end).
final topPointsProvider = FutureProvider.autoDispose<ReportChart?>((ref) async {
  final year = await _year(ref);
  if (year == null) return null;
  final rows = await ref.watch(posRepositoryProvider).points(year);
  return ReportChart.top('Points balance, this year (points)', [for (final r in rows) if (r.balance != 0) (r.name, r.balance)], n: _top);
});

/// Open bills by party: receivables of Sundry Debtors (18), payables of Sundry Creditors (9).
final outstandingByPartyProvider = FutureProvider.autoDispose.family<ReportChart?, bool>((ref, receivables) async {
  final year = await _year(ref);
  if (year == null) return null;
  final rows = await ref.watch(reportRepositoryProvider).outstanding(receivables: receivables, partyOrGroup: receivables ? 18 : 9, p: year);
  return ReportChart.top(receivables ? 'Receivables by customer' : 'Payables by supplier', [for (final r in rows) (r.account, r.balance)], n: _top);
});

/// This year's receipts and payments, month by month.
final cashFlowProvider = FutureProvider.autoDispose<(List<DateTime>, List<double>, List<double>)?>((ref) async {
  final fy = await ref.watch(financialYearProvider.future);
  if (fy == null) return null;
  final (receipts, payments) = await (_register(ref, VoucherTypes.receipt), _register(ref, VoucherTypes.payment)).wait;
  return (
    [for (var i = 0; i < 12; i++) DateTime(fy.start.year, fy.start.month + i, 1)],
    MonthlyTrade.sumIntoMonths(fy.start, [for (final r in receipts) (r.date, r.net)]),
    MonthlyTrade.sumIntoMonths(fy.start, [for (final r in payments) (r.date, r.net)]),
  );
});

/// Reads the dashboard's graphs again (pull to refresh).
void refreshDashboardGraphs(WidgetRef ref) {
  ref.invalidate(yearRegisterProvider);
  ref.invalidate(topCustomersProvider);
  ref.invalidate(topSuppliersProvider);
  ref.invalidate(topItemsProvider);
  ref.invalidate(topPointsProvider);
  ref.invalidate(outstandingByPartyProvider);
  ref.invalidate(cashFlowProvider);
}

/// The home screen's graphs section: a heading with Edit, then each picked graph the role allows.
class DashboardGraphsSection extends ConsumerWidget {
  const DashboardGraphsSection({super.key, required this.heading});

  /// Builds the section heading with its action (the home screen's own heading style).
  final Widget Function(Widget action) heading;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final access = accessOf(ref);
    final allowed = DashboardGraph.values.where((g) => g.allowedFor(access)).toList();
    if (allowed.isEmpty) return const SizedBox.shrink();
    final shown = ref.watch(dashboardGraphsProvider).where(allowed.contains).toList();
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
      heading(TextButton.icon(
        key: const Key('editGraphs'),
        onPressed: () => showDashboardGraphsEditor(context, ref, allowed),
        icon: const Icon(Icons.tune, size: 18),
        label: Text(context.tr('Edit')),
      )),
      if (shown.isEmpty)
        Card(
          margin: EdgeInsets.zero,
          child: ListTile(
            leading: const Icon(Icons.insert_chart_outlined),
            title: const Text('Pick the graphs to see here'),
            onTap: () => showDashboardGraphsEditor(context, ref, allowed),
          ),
        ),
      for (final (i, g) in shown.indexed) ...[
        if (i > 0) const SizedBox(height: 12),
        if (g == DashboardGraph.monthly)
          MonthlyTradeCard(key: const Key('dash-monthly'), expenses: access.can('Profit & Loss'))
        else if (g == DashboardGraph.cashFlow)
          _CashFlowCard(key: const Key('dash-cashFlow'), receipts: access.can('Receipt Report'), payments: access.can('Payment Report'))
        else
          DashboardChartCard(g, key: Key('dash-${g.name}')),
      ],
    ]);
  }
}

/// Ticks the graphs to show on this phone's home screen.
Future<void> showDashboardGraphsEditor(BuildContext context, WidgetRef ref, List<DashboardGraph> allowed) => showModalBottomSheet<void>(
      context: context,
      showDragHandle: true,
      isScrollControlled: true,
      builder: (context) {
        var picked = ref.read(dashboardGraphsProvider).toSet();
        return StatefulBuilder(
          builder: (context, setState) => SafeArea(
            child: SingleChildScrollView(
              child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                Padding(
                  padding: const EdgeInsets.fromLTRB(20, 0, 20, 4),
                  child: Text(context.tr('Graphs on the home screen'), style: Theme.of(context).textTheme.titleMedium),
                ),
                for (final g in allowed)
                  CheckboxListTile(
                    key: Key('pickGraph-${g.name}'),
                    value: picked.contains(g),
                    secondary: Icon(g.icon),
                    title: Text(context.tr(g.title)),
                    onChanged: (v) {
                      setState(() => picked = v == true ? {...picked, g} : ({...picked}..remove(g)));
                      // Graphs the role does not allow stay as they were (another user on this phone may see them).
                      ref.read(dashboardGraphsProvider.notifier).save({...ref.read(dashboardGraphsProvider).where((x) => !allowed.contains(x)), ...picked});
                    },
                  ),
                const SizedBox(height: 12),
              ]),
            ),
          ),
        );
      },
    );

/// A dashboard card for one of the "top" / outstanding graphs: its type menu (Multiple too), zoom, and Value / Quantity
/// where the graph has quantities.
class DashboardChartCard extends ConsumerStatefulWidget {
  const DashboardChartCard(this.graph, {super.key});

  final DashboardGraph graph;

  @override
  ConsumerState<DashboardChartCard> createState() => _DashboardChartCardState();
}

class _DashboardChartCardState extends ConsumerState<DashboardChartCard> {
  // Who owes what reads best as shares; the top lists as bars.
  late Set<ReportGraphType> _types = {
    widget.graph == DashboardGraph.receivables || widget.graph == DashboardGraph.payables ? ReportGraphType.doughnut : ReportGraphType.bar,
  };
  bool _quantity = false;

  AsyncValue<ReportChart?> _watch() => switch (widget.graph) {
        DashboardGraph.topCustomers => ref.watch(topCustomersProvider),
        DashboardGraph.topSuppliers => ref.watch(topSuppliersProvider),
        DashboardGraph.topItems => ref.watch(topItemsProvider),
        DashboardGraph.topPoints => ref.watch(topPointsProvider),
        DashboardGraph.receivables => ref.watch(outstandingByPartyProvider(true)),
        DashboardGraph.payables => ref.watch(outstandingByPartyProvider(false)),
        DashboardGraph.monthly || DashboardGraph.cashFlow => const AsyncData(null),
      };

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final data = _watch();
    final full = data.value;
    final chart = full == null ? null : (_quantity && full.quantityPoints != null ? full.byQuantity : full);
    final total = chart?.points.fold(0.0, (s, p) => s + p.$2);
    return Card(
      margin: EdgeInsets.zero,
      child: Padding(
        padding: const EdgeInsets.fromLTRB(12, 4, 4, 12),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            Icon(widget.graph.icon, size: 18, color: theme.colorScheme.primary),
            const SizedBox(width: 8),
            Expanded(
              child: Text(context.tr(widget.graph.title),
                  maxLines: 2, overflow: TextOverflow.ellipsis, style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
            ),
            GraphTypeButton(key: Key('dashType-${widget.graph.name}'), types: _types, onChanged: (t) => setState(() => _types = t)),
            if (chart != null && chart.points.isNotEmpty)
              GraphZoomButton(
                key: Key('dashZoom-${widget.graph.name}'),
                title: context.tr(widget.graph.title),
                builder: (context, viewport) => ReportGraphs(chart, types: _types, showTitle: false, viewport: viewport),
              ),
          ]),
          if (full?.quantityPoints != null)
            Padding(
              padding: const EdgeInsets.only(bottom: 6, right: 8),
              child: SegmentedButton<bool>(
                showSelectedIcon: false,
                style: const ButtonStyle(visualDensity: VisualDensity.compact),
                segments: const [ButtonSegment(value: false, label: Text('Value')), ButtonSegment(value: true, label: Text('Quantity'))],
                selected: {_quantity},
                onSelectionChanged: (v) => setState(() => _quantity = v.first),
              ),
            ),
          Padding(
            padding: const EdgeInsets.only(right: 8),
            child: switch (data) {
              AsyncData() when chart == null => const Padding(padding: EdgeInsets.all(16), child: Text('No financial year is set for this company.')),
              AsyncData() => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                  if (total != null && chart!.points.isNotEmpty)
                    Padding(
                      padding: const EdgeInsets.only(bottom: 8),
                      child: Text('${context.tr('Total')} ${chart.isQuantity ? quantity(total) : money(total)}',
                          style: theme.textTheme.labelLarge?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                    ),
                  ReportGraphs(chart!, types: _types, showTitle: false),
                ]),
              AsyncError(:final error) => Padding(padding: const EdgeInsets.all(16), child: Text(errorMessage(error))),
              _ => const SizedBox(height: 120, child: Center(child: CircularProgressIndicator())),
            },
          ),
        ]),
      ),
    );
  }
}

/// Receipts and payments by month, as columns or lines, with zoom.
class _CashFlowCard extends ConsumerStatefulWidget {
  const _CashFlowCard({super.key, required this.receipts, required this.payments});

  /// The role may see the Receipt / Payment report: that series is shown.
  final bool receipts, payments;

  @override
  ConsumerState<_CashFlowCard> createState() => _CashFlowCardState();
}

class _CashFlowCardState extends ConsumerState<_CashFlowCard> {
  bool _line = false;
  bool _separate = false;

  static const receiptColor = Color(0xFF16A34A);
  static const paymentColor = Color(0xFFDC2626);

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final data = ref.watch(cashFlowProvider);
    List<(String, List<double>, Color)> series((List<DateTime>, List<double>, List<double>) v) => [
          if (widget.receipts) (context.tr('Receipts'), v.$2, receiptColor),
          if (widget.payments) (context.tr('Payments'), v.$3, paymentColor),
        ];
    final title = context.tr(DashboardGraph.cashFlow.title);
    return Card(
      margin: EdgeInsets.zero,
      child: Padding(
        padding: const EdgeInsets.fromLTRB(12, 4, 4, 12),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            Icon(DashboardGraph.cashFlow.icon, size: 18, color: theme.colorScheme.primary),
            const SizedBox(width: 8),
            Expanded(child: Text(title, maxLines: 2, overflow: TextOverflow.ellipsis, style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700))),
            IconButton(
              key: const Key('cashFlowType'),
              tooltip: _line ? 'Columns' : 'Lines',
              icon: Icon(_line ? Icons.bar_chart : Icons.show_chart, size: 20),
              onPressed: () => setState(() => _line = !_line),
            ),
            IconButton(
              key: const Key('cashFlowSeparate'),
              tooltip: _separate ? 'Together' : 'Separate',
              isSelected: _separate,
              icon: const Icon(Icons.view_agenda_outlined, size: 20),
              selectedIcon: const Icon(Icons.view_agenda, size: 20),
              onPressed: () => setState(() => _separate = !_separate),
            ),
            if (data.value case final v?)
              GraphZoomButton(
                key: const Key('cashFlowZoom'),
                title: title,
                builder: (context, viewport) => MonthlySeriesChart(v.$1, series(v), line: _line, separate: _separate, viewport: viewport),
              ),
          ]),
          Padding(
            padding: const EdgeInsets.only(right: 8),
            child: switch (data) {
              AsyncData(:final value) when value != null =>
                MonthlySeriesChart(value.$1, series(value), line: _line, separate: _separate, legend: true, keyPrefix: 'cashFlowChart'),
              AsyncData() => const Padding(padding: EdgeInsets.all(16), child: Text('No financial year is set for this company.')),
              AsyncError(:final error) => Padding(padding: const EdgeInsets.all(16), child: Text(errorMessage(error))),
              _ => const SizedBox(height: 120, child: Center(child: CircularProgressIndicator())),
            },
          ),
        ]),
      ),
    );
  }
}
