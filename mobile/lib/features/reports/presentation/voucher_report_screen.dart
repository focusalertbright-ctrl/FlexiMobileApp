import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/background.dart';
import '../../transactions/application/voucher_providers.dart';
import '../../transactions/domain/voucher_types.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import '../domain/voucher_report.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// A report run: the period it covers and the grouped rows.
typedef VoucherReportRun = ({Period period, VoucherReportResult result});

/// The web's voucher report (Reports/{type}): a voucher type's vouchers in a period, voucher-wise or summarised by
/// detail line, period or master, with the columns of the company's report settings; narrowed by debit / credit
/// account, product, cost center, warehouse (a group takes in everything below it) and suspended only. Tapping a row
/// drills down as the web's double-click: a voucher opens; a master row shows that master month-wise; a month or week
/// its vouchers; a year its months.
/// The rows of a view from the report's lines; a line's net is its add-to-net columns [netColumns] (the voucher's body
/// total), else its gross. A year's lines are grouped on a background isolate (only these plain values go with it).
Future<VoucherReportResult> buildVoucherReport(
    VoucherReportMode mode, List<VoucherReportColumn> columns, List<VoucherReportLine> lines, List<String> netColumns) {
  double lineNet(VoucherReportLine l) => netColumns.isEmpty ? l['fgross'] : netColumns.fold(0.0, (s, c) => s + l[c]);
  return inBackground(() => VoucherReportBuilder.build(mode, columns, lines, lineNet), size: lines.length);
}

class VoucherReportScreen extends ConsumerStatefulWidget {
  const VoucherReportScreen({
    super.key,
    this.type = VoucherTypes.salesInvoice,
    this.mode = VoucherReportMode.voucher,
    this.filter = const VoucherReportFilter(),
    this.names = const {},
    this.period,
    this.preset,
  });

  final VoucherType type;
  final VoucherReportMode mode;
  final VoucherReportFilter filter;

  /// The chosen filters' names, by field.
  final Map<String, String> names;
  final Period? period;
  final String? preset;

  @override
  ConsumerState<VoucherReportScreen> createState() => _VoucherReportScreenState();
}

class _VoucherReportScreenState extends ConsumerState<VoucherReportScreen> {
  late VoucherType _type = widget.type;
  late VoucherReportMode _mode = widget.mode;
  late VoucherReportFilter _filter = widget.filter;
  late final Map<String, String> _names = {...widget.names};

  /// The voucher types the app enters, as the web's report menu lists them.
  static final _types = VoucherTypes.reported;

  bool get _allDates => _mode == VoucherReportMode.year;

  List<(String, String)> get _fields => [
        ('debit', VoucherReportModes.debitLabel(_type)),
        if (!_type.accountHiddenInReports) ('credit', VoucherReportModes.creditLabel(_type)),
        if (_type.kind == VoucherKind.inventory) ('product', 'Product'),
        ('costCenter', 'Cost Center'),
        if (_type.kind == VoucherKind.inventory) ('warehouse', 'Warehouse'),
      ];

  Future<VoucherReportRun> _load(Period p) async {
    final reports = ref.read(reportRepositoryProvider);
    final (columns, settings) = await (reports.voucherReportColumns(_type, _mode), ref.read(voucherRepositoryProvider).settings(_type)).wait;
    // Text columns beyond the line's own (address, HSN code, custom fields): read from where they are.
    final texts = {for (final c in columns) if (c.visible && c.isText && !VoucherReportBuilder.isBuiltIn(c.name)) c.name}.toList();
    final lines = await reports.voucherReportLines(_type, p, _filter, allDates: _allDates, texts: texts);
    // A line's net: its add-to-net columns (the voucher's body total), else its gross.
    final net = [for (final c in settings.columns) if (c.addToNet) c.db];
    return (period: p, result: await buildVoucherReport(_mode, columns, lines, net));
  }

  void _setType(VoucherType t) => setState(() {
        _type = t;
        if (!VoucherReportModes.forType(t).contains(_mode)) _mode = VoucherReportMode.voucher;
        _filter = VoucherReportFilter(suspendedOnly: _filter.suspendedOnly);
        _names.clear();
      });

  Future<void> _pickFilter(String field, String label, Period period) async {
    final reports = ref.read(reportRepositoryProvider);
    final picked = await showModalBottomSheet<ReportFilterOption>(
      context: context,
      isScrollControlled: true,
      builder: (context) => ReportOptionSheet(
        label: label,
        selected: _filter.of(field),
        load: () => reports.voucherReportOptions(_type, field, period, _filter, allDates: _allDates),
      ),
    );
    if (picked == null) return;
    setState(() {
      _filter = _filter.withField(field, picked.id);
      if (picked.id == 0) {
        _names.remove(field);
      } else {
        _names[field] = picked.isGroup ? '${picked.name} (group)' : picked.name;
      }
    });
  }

  String get _filterText => [
        VoucherReportModes.title(_mode, _type),
        for (final (field, label) in _fields)
          if (_filter.of(field) > 0) '$label: ${_names[field] ?? _filter.of(field)}',
        if (_filter.suspendedOnly) 'Suspended only',
        if (_allDates) 'All years',
      ].join(' · ');

  void _drill(VoucherReportRow row, Period period) {
    if (row.voucherId != null) return openVoucher(context, _type.index, row.voucherId!);
    final g = row.group;
    if (g == null) return;
    if (g.masterId > 0) {
      final field = switch (_mode) {
        VoucherReportMode.party => 'debit',
        VoucherReportMode.account => 'credit',
        VoucherReportMode.product => 'product',
        VoucherReportMode.costCenter => 'costCenter',
        VoucherReportMode.warehouse => 'warehouse',
        _ => null,
      };
      if (field == null) return;
      final name = row.cells.isEmpty ? '' : row.cells.first.text;
      _open(VoucherReportMode.month, _filter.withField(field, g.masterId), {..._names, field: name}, period, null);
    } else if (g.from != null && g.to != null) {
      var from = g.from!, to = g.to!;
      // The days never go beyond the report's period (the year-wise view covers every year).
      if (!_allDates) {
        if (from.isBefore(period.from)) from = period.from;
        if (to.isAfter(period.to)) to = period.to;
      }
      _open(_mode == VoucherReportMode.year ? VoucherReportMode.month : VoucherReportMode.voucher, _filter, _names, Period(from, to), null);
    }
  }

  void _open(VoucherReportMode mode, VoucherReportFilter filter, Map<String, String> names, Period period, String? preset) =>
      Navigator.of(context).push(MaterialPageRoute(
        builder: (_) => VoucherReportScreen(type: _type, mode: mode, filter: filter, names: names, period: period, preset: preset),
      ));

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return ReportFrame<VoucherReportRun>(
      title: VoucherTypes.registerTitle(_type),
      filterKey: (_type.index, _mode, _filter),
      initialPeriod: widget.period,
      initialPreset: widget.preset,
      load: _load,
      filterText: _filterText,
      table: (run) => voucherReportTable(run.result),
      chart: (run) => voucherReportChart(run.result, VoucherReportModes.title(_mode, _type)),
      filterBuilder: (context, period) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        Row(children: [
          Expanded(
            child: DropdownButtonFormField<int>(
              key: const Key('reportType'),
              initialValue: _type.index,
              isExpanded: true,
              decoration: const InputDecoration(labelText: 'Voucher', border: OutlineInputBorder(), isDense: true),
              items: [for (final t in _types) DropdownMenuItem(value: t.index, child: Text(VoucherTypes.registerTitle(t), overflow: TextOverflow.ellipsis))],
              onChanged: (i) => _setType(_types.firstWhere((t) => t.index == i)),
            ),
          ),
          const SizedBox(width: 8),
          Expanded(
            child: DropdownButtonFormField<VoucherReportMode>(
              key: ValueKey('reportMode-${_type.index}-$_mode'),
              initialValue: _mode,
              isExpanded: true,
              decoration: const InputDecoration(labelText: 'View', border: OutlineInputBorder(), isDense: true),
              items: [
                for (final m in VoucherReportModes.forType(_type))
                  DropdownMenuItem(value: m, child: Text(VoucherReportModes.title(m, _type), overflow: TextOverflow.ellipsis)),
              ],
              onChanged: (m) => setState(() => _mode = m ?? VoucherReportMode.voucher),
            ),
          ),
        ]),
        const SizedBox(height: 8),
        SingleChildScrollView(
          scrollDirection: Axis.horizontal,
          child: Row(children: [
            for (final (field, label) in _fields) ...[
              InputChip(
                key: Key('filter-$field'),
                label: Text(_filter.of(field) > 0 ? '$label: ${_names[field] ?? _filter.of(field)}' : '$label: (all)'),
                selected: _filter.of(field) > 0,
                showCheckmark: false,
                onPressed: () => _pickFilter(field, label, period),
                onDeleted: _filter.of(field) > 0 ? () => setState(() {
                      _filter = _filter.withField(field, 0);
                      _names.remove(field);
                    }) : null,
              ),
              const SizedBox(width: 6),
            ],
            FilterChip(
              key: const Key('filter-suspended'),
              label: const Text('Suspended only'),
              selected: _filter.suspendedOnly,
              onSelected: (v) => setState(() => _filter = _filter.withSuspended(v)),
            ),
          ]),
        ),
        if (_allDates)
          Padding(
            padding: const EdgeInsets.only(top: 6),
            child: Text('The year-wise view covers every financial year (April to March); the dates are not applied.',
                style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
          ),
      ]),
      builder: (context, run) => ReportGrid(
        table: voucherReportTable(run.result),
        hint: switch (_mode) {
          VoucherReportMode.voucher || VoucherReportMode.detail => 'Tap a row to open the voucher',
          VoucherReportMode.month || VoucherReportMode.week => 'Tap a row to see its vouchers',
          _ => 'Tap a row to see it month-wise',
        },
        canTap: (i) => run.result.rows[i].voucherId != null || run.result.rows[i].group != null,
        onTap: (i) => _drill(run.result.rows[i], run.period),
      ),
    );
  }
}

/// The report as the web's export has it: the view's columns, every row, and the totals ("Total" in the first cell).
ReportTable voucherReportTable(VoucherReportResult r) {
  final columns = [
    for (final c in r.columns)
      ReportColumn(c.label, numeric: c.isNumeric, decimals: const {'fqty', 'fqty2', 'fpostqty', 'ffreeqty'}.contains(c.name.toLowerCase()) ? 3 : (c.decimals ?? 2).clamp(0, 6),
          flex: c.isNumeric ? 1 : 2),
  ];
  Object? value(VoucherReportCell? cell) => cell == null ? null : cell.number ?? cell.text;
  final hasTotals = r.rows.isNotEmpty && r.totals.any((t) => t != null);
  return ReportTable(
    columns: columns,
    rows: [for (final row in r.rows) [for (final cell in row.cells) value(cell)]],
    totals: hasTotals ? [for (var i = 0; i < r.totals.length; i++) r.totals[i] == null ? (i == 0 ? 'Total' : null) : value(r.totals[i])] : null,
  );
}

/// A summary view's graph by value, and by quantity when the lines have quantities; null for voucher-wise and detail.
ReportChart? voucherReportChart(VoucherReportResult r, String view) {
  final chart = r.chart;
  if (chart == null || chart.points.isEmpty) return null;
  return ReportChart(view, chart.bars(), quantityPoints: chart.hasQuantity ? chart.bars(quantity: true) : null);
}
