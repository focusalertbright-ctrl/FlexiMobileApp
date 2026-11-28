import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/format.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import '../domain/voucher_report.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// The ways Sales Analysis looks at the products sold.
enum SalesAnalysisView { value, quantity, profit, group, slow, detail }

extension SalesAnalysisViewLook on SalesAnalysisView {
  String get label => switch (this) {
    SalesAnalysisView.value => 'Top selling by value',
    SalesAnalysisView.quantity => 'Top selling by quantity',
    SalesAnalysisView.profit => 'Profit by product',
    SalesAnalysisView.group => 'Product group-wise',
    SalesAnalysisView.slow => 'Least selling',
    SalesAnalysisView.detail => 'Product-wise detail',
  };
}

/// Top selling (value, quantity) and least selling leave out Service / Asset products, as the stock reports do.
bool salesAnalysisSkipsStockFree(SalesAnalysisView view) =>
    view == SalesAnalysisView.value || view == SalesAnalysisView.quantity || view == SalesAnalysisView.slow;

/// The products in the view's order: value, quantity or profit, highest first; least selling lowest value first;
/// the detail and group views by value.
List<SalesAnalysisRow> salesAnalysisOrder(SalesAnalysisView view, List<SalesAnalysisRow> rows) {
  int byName(SalesAnalysisRow a, SalesAnalysisRow b) => a.product.toLowerCase().compareTo(b.product.toLowerCase());
  final sorted = [...rows];
  sorted.sort(switch (view) {
    SalesAnalysisView.quantity => (a, b) => b.netQty.compareTo(a.netQty) != 0 ? b.netQty.compareTo(a.netQty) : byName(a, b),
    SalesAnalysisView.profit => (a, b) => b.profit.compareTo(a.profit) != 0 ? b.profit.compareTo(a.profit) : byName(a, b),
    SalesAnalysisView.slow => (a, b) => a.netValue.compareTo(b.netValue) != 0 ? a.netValue.compareTo(b.netValue) : byName(a, b),
    _ => (a, b) => b.netValue.compareTo(a.netValue) != 0 ? b.netValue.compareTo(a.netValue) : byName(a, b),
  });
  return sorted;
}

/// ABC class by value: the products making the first 70% of the sales are A, the next 20% B, the rest C.
Map<int, String> salesAbcClasses(List<SalesAnalysisRow> rows) {
  final total = rows.fold(0.0, (s, r) => s + (r.netValue > 0 ? r.netValue : 0));
  final classes = <int, String>{};
  var running = 0.0;
  for (final r in salesAnalysisOrder(SalesAnalysisView.value, rows)) {
    // A product's class is where its sales start, so the one that crosses 70% is still A.
    final before = total <= 0 ? 100.0 : running / total * 100;
    classes[r.productId] = r.netValue <= 0
        ? 'C'
        : before < 70
        ? 'A'
        : before < 90
        ? 'B'
        : 'C';
    running += r.netValue > 0 ? r.netValue : 0;
  }
  return classes;
}

/// A product group's sales: its products summed.
class SalesGroupRow {
  SalesGroupRow(this.name);

  final String name;
  int products = 0;
  double netQty = 0, netValue = 0, netAmount = 0, cost = 0;

  double get profit => netValue - cost;
}

/// The groups by value, highest first; products without a group under "(no group)".
List<SalesGroupRow> salesGroups(List<SalesAnalysisRow> rows) {
  final groups = <String, SalesGroupRow>{};
  for (final r in rows) {
    final name = r.group.isEmpty ? '(no group)' : r.group;
    final g = groups.putIfAbsent(name, () => SalesGroupRow(name));
    g.products++;
    g.netQty += r.netQty;
    g.netValue += r.netValue;
    g.netAmount += r.netAmount;
    g.cost += r.cost;
  }
  return groups.values.toList()..sort((a, b) => b.netValue.compareTo(a.netValue));
}

double _share(double part, double total) => total.abs() < 0.005 ? 0 : part / total * 100;

/// The view as a grid (and for Export / Print).
ReportTable salesAnalysisTable(SalesAnalysisView view, List<SalesAnalysisRow> all) {
  double sum(double Function(SalesAnalysisRow) f) => all.fold(0.0, (s, r) => s + f(r));
  final value = sum((r) => r.netValue), qty = sum((r) => r.netQty), cost = sum((r) => r.cost), amount = sum((r) => r.netAmount);
  const pct = ReportColumn('Share %', numeric: true);
  if (view == SalesAnalysisView.group) {
    final groups = salesGroups(all);
    return ReportTable(
      columns: const [
        ReportColumn('Rank'),
        ReportColumn('Product Group', flex: 3),
        ReportColumn('Products', numeric: true, decimals: 0),
        ReportColumn('Net Qty', numeric: true, decimals: 3),
        ReportColumn('Net Value', numeric: true, flex: 2),
        pct,
        ReportColumn('Amount with Tax', numeric: true, flex: 2),
        ReportColumn('Profit', numeric: true, flex: 2),
      ],
      rows: [
        for (var i = 0; i < groups.length; i++)
          [
            '${i + 1}',
            groups[i].name,
            groups[i].products,
            groups[i].netQty,
            groups[i].netValue,
            _share(groups[i].netValue, value),
            groups[i].netAmount,
            groups[i].profit,
          ],
      ],
      totals: ['Total', '${groups.length} groups', all.length, qty, value, value.abs() < 0.005 ? null : 100.0, amount, value - cost],
    );
  }
  final rows = salesAnalysisOrder(view, all);
  final abc = salesAbcClasses(all);
  switch (view) {
    case SalesAnalysisView.value:
      var running = 0.0;
      return ReportTable(
        columns: const [
          ReportColumn('Rank'),
          ReportColumn('Product Name', flex: 3),
          ReportColumn('Group Name', flex: 2),
          ReportColumn('Net Qty', numeric: true, decimals: 3),
          ReportColumn('Net Value', numeric: true, flex: 2),
          pct,
          ReportColumn('Cumulative %', numeric: true),
          ReportColumn('Class'),
        ],
        rows: [
          for (var i = 0; i < rows.length; i++)
            [
              '${i + 1}',
              rows[i].product,
              rows[i].group,
              rows[i].netQty,
              rows[i].netValue,
              _share(rows[i].netValue, value),
              _share(running += rows[i].netValue, value),
              abc[rows[i].productId],
            ],
        ],
        totals: ['Total', '${rows.length} products', '', qty, value, value.abs() < 0.005 ? null : 100.0, null, ''],
      );
    case SalesAnalysisView.quantity:
      return ReportTable(
        columns: const [
          ReportColumn('Rank'),
          ReportColumn('Product Name', flex: 3),
          ReportColumn('Unit'),
          ReportColumn('Net Qty', numeric: true, decimals: 3),
          ReportColumn('Share %', numeric: true),
          ReportColumn('Bills', numeric: true, decimals: 0),
          ReportColumn('Avg Rate', numeric: true),
          ReportColumn('Net Value', numeric: true, flex: 2),
        ],
        rows: [
          for (var i = 0; i < rows.length; i++)
            [
              '${i + 1}',
              rows[i].product,
              rows[i].unit,
              rows[i].netQty,
              _share(rows[i].netQty, qty),
              rows[i].bills,
              rows[i].averageRate,
              rows[i].netValue,
            ],
        ],
        totals: ['Total', '${rows.length} products', '', qty, qty.abs() < 0.0005 ? null : 100.0, null, null, value],
      );
    case SalesAnalysisView.profit:
      return ReportTable(
        columns: const [
          ReportColumn('Rank'),
          ReportColumn('Product Name', flex: 3),
          ReportColumn('Net Qty', numeric: true, decimals: 3),
          ReportColumn('Net Value', numeric: true, flex: 2),
          ReportColumn('Cost', numeric: true, flex: 2),
          ReportColumn('Profit', numeric: true, flex: 2),
          ReportColumn('Margin %', numeric: true),
        ],
        rows: [
          for (var i = 0; i < rows.length; i++)
            ['${i + 1}', rows[i].product, rows[i].netQty, rows[i].netValue, rows[i].cost, rows[i].profit, rows[i].margin],
        ],
        totals: ['Total', '${rows.length} products', qty, value, cost, value - cost, _share(value - cost, value)],
      );
    case SalesAnalysisView.slow:
      return ReportTable(
        columns: const [
          ReportColumn('Rank'),
          ReportColumn('Product Name', flex: 3),
          ReportColumn('Group Name', flex: 2),
          ReportColumn('Net Qty', numeric: true, decimals: 3),
          ReportColumn('Net Value', numeric: true, flex: 2),
          ReportColumn('Bills', numeric: true, decimals: 0),
          ReportColumn('Last Sale'),
        ],
        rows: [
          for (var i = 0; i < rows.length; i++)
            ['${i + 1}', rows[i].product, rows[i].group, rows[i].netQty, rows[i].netValue, rows[i].bills, rows[i].lastSale],
        ],
        totals: ['Total', '${rows.length} products', '', qty, value, null, ''],
      );
    case SalesAnalysisView.detail || SalesAnalysisView.group:
      return ReportTable(
        columns: const [
          ReportColumn('SNo'),
          ReportColumn('Product Name', flex: 3),
          ReportColumn('Unit'),
          ReportColumn('Group Name', flex: 2),
          ReportColumn('Bills', numeric: true, decimals: 0),
          ReportColumn('Customers', numeric: true, decimals: 0),
          ReportColumn('Sold Qty', numeric: true, decimals: 3),
          ReportColumn('Sold Value', numeric: true, flex: 2),
          ReportColumn('Return Qty', numeric: true, decimals: 3),
          ReportColumn('Return Value', numeric: true, flex: 2),
          ReportColumn('Net Qty', numeric: true, decimals: 3),
          ReportColumn('Net Value', numeric: true, flex: 2),
          ReportColumn('Amount with Tax', numeric: true, flex: 2),
          ReportColumn('Avg Rate', numeric: true),
          ReportColumn('Cost', numeric: true, flex: 2),
          ReportColumn('Profit', numeric: true, flex: 2),
          ReportColumn('Margin %', numeric: true),
          ReportColumn('Class'),
          ReportColumn('Last Sale'),
        ],
        rows: [
          for (var i = 0; i < rows.length; i++)
            [
              '${i + 1}',
              rows[i].product,
              rows[i].unit,
              rows[i].group,
              rows[i].bills,
              rows[i].customers,
              rows[i].soldQty,
              rows[i].soldValue,
              rows[i].returnQty,
              rows[i].returnValue,
              rows[i].netQty,
              rows[i].netValue,
              rows[i].netAmount,
              rows[i].averageRate,
              rows[i].cost,
              rows[i].profit,
              rows[i].margin,
              abc[rows[i].productId],
              rows[i].lastSale,
            ],
        ],
        totals: [
          'Total',
          '${rows.length} products',
          '',
          '',
          null,
          null,
          sum((r) => r.soldQty),
          sum((r) => r.soldValue),
          sum((r) => r.returnQty),
          sum((r) => r.returnValue),
          qty,
          value,
          amount,
          null,
          cost,
          value - cost,
          _share(value - cost, value),
          '',
          '',
        ],
      );
  }
}

/// The view's graph: the top 15 products (the rest as "Others") by value, with Value / Quantity; by quantity for the
/// quantity view; profit for the profit view; the groups; the 15 least selling.
ReportChart? salesAnalysisChart(SalesAnalysisView view, List<SalesAnalysisRow> rows) {
  if (rows.isEmpty) return null;
  switch (view) {
    case SalesAnalysisView.quantity:
      return ReportChart.top('Top products (quantity)', [for (final r in rows) (r.product, r.netQty)]);
    case SalesAnalysisView.profit:
      return ReportChart.top('Profit by product', [for (final r in rows) (r.product, r.profit)]);
    case SalesAnalysisView.group:
      final groups = salesGroups(rows);
      return ReportChart(
        'Sales by product group',
        [for (final g in groups) (g.name, g.netValue)],
        quantityPoints: [for (final g in groups) (g.name, g.netQty)],
      );
    case SalesAnalysisView.slow:
      final least = salesAnalysisOrder(view, rows).take(15).toList();
      return ReportChart(
        'Least selling products',
        [for (final r in least) (r.product, r.netValue)],
        quantityPoints: [for (final r in least) (r.product, r.netQty)],
      );
    case SalesAnalysisView.value || SalesAnalysisView.detail:
      final value = ReportChart.top('Top products by value', [for (final r in rows) (r.product, r.netValue)]);
      final qty = ReportChart.top('x', [for (final r in rows) (r.product, r.netQty)]);
      return ReportChart(value.title, value.points, quantityPoints: qty.points);
  }
}

/// Sales Analysis: what sold in the period, product by product (Sales Invoice and POS, less Credit Note returns),
/// ranked by value or quantity, by profit, by product group, least selling first, or every figure; with a graph.
class SalesAnalysisScreen extends ConsumerStatefulWidget {
  const SalesAnalysisScreen({super.key, this.view = SalesAnalysisView.value});

  final SalesAnalysisView view;

  @override
  ConsumerState<SalesAnalysisScreen> createState() => _SalesAnalysisScreenState();
}

class _SalesAnalysisScreenState extends ConsumerState<SalesAnalysisScreen> {
  late SalesAnalysisView _view = widget.view;
  ReportFilterOption _product = const ReportFilterOption(0, '(all)', false);
  String _query = '';

  /// The search's products; the top and least selling views without Service / Asset products.
  List<SalesAnalysisRow> _filter(List<SalesAnalysisRow> all) => [
        for (final r in all)
          if ((!r.stockFree || !salesAnalysisSkipsStockFree(_view)) &&
              (_query.isEmpty || '${r.product} ${r.code} ${r.group}'.toLowerCase().contains(_query)))
            r,
      ];

  Future<void> _pickProduct() async {
    final reports = ref.read(reportRepositoryProvider);
    final picked = await showModalBottomSheet<ReportFilterOption>(
      context: context,
      isScrollControlled: true,
      builder: (context) => ReportOptionSheet(label: 'Product', selected: _product.id, load: () => reports.stockOptions('product')),
    );
    if (picked != null) setState(() => _product = picked);
  }

  static String _short(String name) => name.length > 24 ? '${name.substring(0, 23)}…' : name;

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<SalesAnalysisRow>>(
      title: 'Sales Analysis',
      filterKey: _product.id,
      load: (p) => reports.salesAnalysis(p, product: _product.id),
      filterText: [_view.label, if (_product.id > 0) 'Product: ${_product.name}', if (_query.isNotEmpty) 'Search: $_query'].join(' · '),
      table: (all) => salesAnalysisTable(_view, _filter(all)),
      chart: (all) => salesAnalysisChart(_view, _filter(all)),
      filters: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          DropdownButtonFormField<SalesAnalysisView>(
            key: const Key('salesAnalysisView'),
            initialValue: _view,
            isExpanded: true,
            decoration: const InputDecoration(labelText: 'View', border: OutlineInputBorder(), isDense: true),
            items: [for (final v in SalesAnalysisView.values) DropdownMenuItem(value: v, child: Text(v.label))],
            onChanged: (v) => setState(() => _view = v ?? SalesAnalysisView.value),
          ),
          const SizedBox(height: 8),
          Row(
            children: [
              InputChip(
                key: const Key('filter-product'),
                label: Text(
                  'Product: ${_product.id == 0
                      ? '(all)'
                      : _product.isGroup
                      ? '${_product.name} (group)'
                      : _product.name}',
                ),
                selected: _product.id > 0,
                showCheckmark: false,
                onPressed: _pickProduct,
                onDeleted: _product.id > 0 ? () => setState(() => _product = const ReportFilterOption(0, '(all)', false)) : null,
              ),
              const SizedBox(width: 8),
              Expanded(
                child: TextField(
                  decoration: const InputDecoration(
                    prefixIcon: Icon(Icons.search),
                    hintText: 'Product, code or group',
                    border: OutlineInputBorder(),
                    isDense: true,
                  ),
                  onChanged: (v) => setState(() => _query = v.trim().toLowerCase()),
                ),
              ),
            ],
          ),
        ],
      ),
      builder: (context, all) {
        final rows = _filter(all);
        final value = rows.fold(0.0, (s, r) => s + r.netValue);
        final profit = rows.fold(0.0, (s, r) => s + r.profit);
        final top = salesAnalysisOrder(_view == SalesAnalysisView.quantity ? SalesAnalysisView.quantity : SalesAnalysisView.value, rows);
        return Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            SummaryTiles([
              ('Products', '${rows.length}'),
              ('Net sales', money(value)),
              ('Profit', money(profit)),
              ('Top product', top.isEmpty ? '-' : _short(top.first.product)),
            ]),
            Expanded(child: ReportGrid(table: salesAnalysisTable(_view, rows), serial: false)),
          ],
        );
      },
    );
  }
}
