import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/format.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import '../domain/voucher_report.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// A stock report's product / warehouse filter chips (a group takes in everything below it), shared by Stock Summary and
/// Stock Ledger; the warehouse only with "Maintain warehouse-wise stock".
class StockFilters extends ConsumerWidget {
  const StockFilters({super.key, required this.product, required this.warehouse, required this.onProduct, required this.onWarehouse, this.extra = const []});

  final ReportFilterOption product, warehouse;
  final ValueChanged<ReportFilterOption> onProduct, onWarehouse;
  final List<Widget> extra;

  static const all = ReportFilterOption(0, '(all)', false);

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    final warehouseWise = ref.watch(_warehouseWiseProvider).value ?? false;
    Future<void> pick(String field, String label, ReportFilterOption current, ValueChanged<ReportFilterOption> done) async {
      final picked = await showModalBottomSheet<ReportFilterOption>(
        context: context,
        isScrollControlled: true,
        builder: (context) => ReportOptionSheet(label: label, selected: current.id, load: () => reports.stockOptions(field)),
      );
      if (picked != null) done(picked);
    }

    String name(ReportFilterOption o) => o.id == 0 ? '(all)' : o.isGroup ? '${o.name} (group)' : o.name;
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      child: Row(children: [
        InputChip(
          key: const Key('filter-product'),
          label: Text('Product: ${name(product)}'),
          selected: product.id > 0,
          showCheckmark: false,
          onPressed: () => pick('product', 'Product', product, onProduct),
          onDeleted: product.id > 0 ? () => onProduct(all) : null,
        ),
        if (warehouseWise) ...[
          const SizedBox(width: 6),
          InputChip(
            key: const Key('filter-warehouse'),
            label: Text('Warehouse: ${name(warehouse)}'),
            selected: warehouse.id > 0,
            showCheckmark: false,
            onPressed: () => pick('warehouse', 'Warehouse', warehouse, onWarehouse),
            onDeleted: warehouse.id > 0 ? () => onWarehouse(all) : null,
          ),
        ],
        for (final w in extra) ...[const SizedBox(width: 6), w],
      ]),
    );
  }
}

final _warehouseWiseProvider = FutureProvider<bool>((ref) => ref.watch(reportRepositoryProvider).warehouseWise());

/// Whether the company keeps stock warehouse-wise (the warehouse column and filter).
final stockWarehouseWiseProvider = _warehouseWiseProvider;

/// Stock Summary Report (frm_stockledger_report fstocktype 2, the web's StockReports: stock-summary.sql): each product
/// (on each warehouse) with its opening, received, issued and balance quantity and value, and the average rate.
class StockSummaryScreen extends ConsumerStatefulWidget {
  const StockSummaryScreen({super.key});

  @override
  ConsumerState<StockSummaryScreen> createState() => _StockSummaryScreenState();
}

class _StockSummaryScreenState extends ConsumerState<StockSummaryScreen> {
  String _query = '';
  bool _negativeOnly = false;
  ReportFilterOption _product = StockFilters.all, _warehouse = StockFilters.all;

  List<StockRow> _filter(List<StockRow> all) => all
      .where((r) => _query.isEmpty || '${r.product} ${r.code} ${r.group}'.toLowerCase().contains(_query))
      .where((r) => !_negativeOnly || r.balanceQty < 0)
      .toList();

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    final warehouseWise = ref.watch(stockWarehouseWiseProvider).value ?? false;
    return ReportFrame<List<StockRow>>(
      title: 'Stock Summary',
      filterKey: (_product.id, _warehouse.id),
      load: (p) => reports.stockSummary(p, product: _product.id, warehouse: _warehouse.id),
      filterText: [
        if (_product.id > 0) 'Product: ${_product.name}',
        if (_warehouse.id > 0) 'Warehouse: ${_warehouse.name}',
        if (_query.isNotEmpty) 'Search: $_query',
        if (_negativeOnly) 'Negative stock only',
      ].join(' · '),
      table: (all) => stockTable(_filter(all), warehouseWise: warehouseWise),
      chart: (all) {
        final rows = _filter(all);
        if (rows.isEmpty) return null;
        final value = ReportChart.top('Stock value by product', [for (final r in rows) (_label(r, warehouseWise), r.balanceValue)]);
        final qty = ReportChart.top('x', [for (final r in rows) (_label(r, warehouseWise), r.balanceQty)]);
        return ReportChart(value.title, value.points, quantityPoints: qty.points);
      },
      filters: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        StockFilters(
          product: _product,
          warehouse: _warehouse,
          onProduct: (o) => setState(() => _product = o),
          onWarehouse: (o) => setState(() => _warehouse = o),
          extra: [FilterChip(label: const Text('Negative'), selected: _negativeOnly, onSelected: (v) => setState(() => _negativeOnly = v))],
        ),
        const SizedBox(height: 8),
        TextField(
          decoration: const InputDecoration(prefixIcon: Icon(Icons.search), hintText: 'Product, code or group', border: OutlineInputBorder(), isDense: true),
          onChanged: (v) => setState(() => _query = v.trim().toLowerCase()),
        ),
      ]),
      builder: (context, all) {
        final rows = _filter(all);
        final value = rows.fold(0.0, (s, r) => s + r.balanceValue);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Products', '${rows.length}'), ('Stock value', money(value)), ('Negative', '${rows.where((r) => r.balanceQty < 0).length}')]),
          Expanded(child: ReportGrid(table: stockTable(rows, warehouseWise: warehouseWise), serial: false)),
        ]);
      },
    );
  }

  static String _label(StockRow r, bool warehouseWise) => warehouseWise && r.warehouse.isNotEmpty ? '${r.product} (${r.warehouse})' : r.product;
}

/// Stock Summary as the web's grid: SNo, (Warehouse,) Product Name, Unit, Group Name, then the opening, received,
/// issued and balance quantity and value and the average rate, two places each; the values totalled.
ReportTable stockTable(List<StockRow> rows, {bool warehouseWise = false}) {
  double sum(double Function(StockRow) f) => rows.fold<double>(0.0, (s, r) => s + f(r));
  final serials = rows.any((r) => r.serials.isNotEmpty);
  return ReportTable(
    columns: [
      const ReportColumn('SNo'),
      if (warehouseWise) const ReportColumn('Warehouse', flex: 2),
      const ReportColumn('Product Name', flex: 3),
      const ReportColumn('Unit'),
      const ReportColumn('Group Name', flex: 2),
      const ReportColumn('Opening Qty', numeric: true),
      const ReportColumn('Opening Value', numeric: true, flex: 2),
      const ReportColumn('Received Qty', numeric: true),
      const ReportColumn('Received Value', numeric: true, flex: 2),
      const ReportColumn('Issued Qty', numeric: true),
      const ReportColumn('Issued Value', numeric: true, flex: 2),
      const ReportColumn('Balance Qty', numeric: true),
      const ReportColumn('Balance Value', numeric: true, flex: 2),
      const ReportColumn('Avg Rate', numeric: true),
      if (serials) const ReportColumn('Serial No', flex: 2),
    ],
    rows: [
      for (var i = 0; i < rows.length; i++)
        [
          '${i + 1}', if (warehouseWise) rows[i].warehouse, rows[i].product, rows[i].unit, rows[i].group,
          rows[i].openingQty, rows[i].openingValue, rows[i].receivedQty, rows[i].receivedValue, rows[i].issuedQty, rows[i].issuedValue,
          rows[i].balanceQty, rows[i].balanceValue, rows[i].averageRate, if (serials) rows[i].serials,
        ],
    ],
    totals: [
      'Total', if (warehouseWise) '', '${rows.length} products', '', '',
      null, sum((r) => r.openingValue), null, sum((r) => r.receivedValue), null, sum((r) => r.issuedValue), null, sum((r) => r.balanceValue), null,
      if (serials) '',
    ],
  );
}

/// Stock Ledger Report (frm_stockledger_report fstocktype 1, the web's StockReports: stock-ledger.sql): each product's
/// movements in the period with the received / issued quantity and value, the running balance quantity and value and
/// the average rate, under the product's heading, after its opening balance and with a sub total. Tapping a movement
/// opens its voucher.
class StockLedgerScreen extends ConsumerStatefulWidget {
  const StockLedgerScreen({super.key});

  @override
  ConsumerState<StockLedgerScreen> createState() => _StockLedgerScreenState();
}

class _StockLedgerScreenState extends ConsumerState<StockLedgerScreen> {
  ReportFilterOption _product = StockFilters.all, _warehouse = StockFilters.all;

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    final warehouseWise = ref.watch(stockWarehouseWiseProvider).value ?? false;
    return ReportFrame<List<StockLedgerRow>>(
      title: 'Stock Ledger',
      filterKey: (_product.id, _warehouse.id),
      load: (p) => reports.stockLedger(p, product: _product.id, warehouse: _warehouse.id),
      filterText: [if (_product.id > 0) 'Product: ${_product.name}', if (_warehouse.id > 0) 'Warehouse: ${_warehouse.name}'].join(' · '),
      table: (rows) => stockLedgerTable(rows, warehouseWise: warehouseWise),
      chart: stockLedgerChart,
      filters: StockFilters(
        product: _product,
        warehouse: _warehouse,
        onProduct: (o) => setState(() => _product = o),
        onWarehouse: (o) => setState(() => _warehouse = o),
      ),
      builder: (context, rows) => ReportGrid(
        table: stockLedgerTable(rows, warehouseWise: warehouseWise),
        serial: false,
        hint: 'Tap a movement to open its voucher',
        emphasis: {for (var i = 0; i < rows.length; i++) if (rows[i].isHeading || rows[i].isSubTotal) i},
        canTap: (i) => rows[i].voucherId > 0,
        onTap: (i) => openVoucher(context, rows[i].voucherType, rows[i].voucherId),
      ),
    );
  }
}

/// The ledger grid as the desktop fills it: the heading's numbers blank, the sub total's balance and rate blank;
/// Warehouse with warehouse-wise stock, Serial No when a row has serial numbers.
ReportTable stockLedgerTable(List<StockLedgerRow> rows, {bool warehouseWise = false}) {
  final serials = rows.any((r) => r.serials.isNotEmpty);
  Object? n(StockLedgerRow r, double v, {bool blankOnSubTotal = false}) => r.isHeading || (blankOnSubTotal && r.isSubTotal) ? null : v;
  return ReportTable(
    columns: [
      const ReportColumn('Date'),
      const ReportColumn('Voucher', flex: 2),
      const ReportColumn('Voucher No'),
      const ReportColumn('Received Qty', numeric: true),
      const ReportColumn('Received Value', numeric: true, flex: 2),
      const ReportColumn('Issued Qty', numeric: true),
      const ReportColumn('Issued Value', numeric: true, flex: 2),
      const ReportColumn('Balance Qty', numeric: true),
      const ReportColumn('Balance Value', numeric: true, flex: 2),
      if (warehouseWise) const ReportColumn('Warehouse', flex: 2),
      const ReportColumn('Avg Rate', numeric: true),
      if (serials) const ReportColumn('Serial No', flex: 2),
    ],
    rows: [
      for (final r in rows)
        [
          r.date, r.voucher, r.voucherNo, n(r, r.received), n(r, r.receivedValue), n(r, r.issued), n(r, r.issuedValue),
          n(r, r.balance, blankOnSubTotal: true), n(r, r.balanceValue, blankOnSubTotal: true), if (warehouseWise) r.warehouse,
          n(r, r.averageRate, blankOnSubTotal: true), if (serials) r.serials,
        ],
    ],
  );
}

/// Each product's closing stock (its last line's balance), by value and by quantity.
ReportChart? stockLedgerChart(List<StockLedgerRow> rows) {
  final names = <(int, int), String>{};
  final last = <(int, int), StockLedgerRow>{};
  for (final r in rows) {
    final key = (r.productId, r.warehouseId);
    if (r.isHeading) names[key] = r.voucher;
    if (!r.isHeading && !r.isSubTotal) last[key] = r;
  }
  if (last.isEmpty) return null;
  final value = ReportChart.top('Closing stock value by product', [for (final e in last.entries) (names[e.key] ?? '${e.key.$1}', e.value.balanceValue)]);
  final qty = ReportChart.top('x', [for (final e in last.entries) (names[e.key] ?? '${e.key.$1}', e.value.balance)]);
  return ReportChart(value.title, value.points, quantityPoints: qty.points);
}
