import 'dart:typed_data';
import 'dart:ui' as ui;

import 'package:flutter/material.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:share_plus/share_plus.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/widgets/print_preview.dart';
import '../../../core/format.dart';
import '../../../core/l10n/app_language.dart';
import '../../audit/audit_repository.dart';
import '../../auth/application/auth_providers.dart';
import '../../company/application/company_providers.dart';
import '../../transactions/domain/voucher_types.dart';
import '../../transactions/presentation/voucher_form_screen.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import 'graph_view.dart';
import 'report_graph.dart';
import 'report_output.dart';

/// The period presets, as the web's (ReportPeriods / report-page.js, the desktop's cmb_dtformat) and in its order;
/// "range" asks for dates. Weeks run Sunday to Saturday; the financial year is the company's working one.
const reportPeriods = [
  ('range', 'Date range'), ('asOn', 'As on date'), ('month', 'Current month'), ('prevMonth', 'Previous month'),
  ('week', 'Current week'), ('prevWeek', 'Previous week'), ('today', 'Today'), ('year', 'Current year'),
  ('prevYear', 'Previous year'), ('fy', 'Current financial year'), ('prevFy', 'Previous financial year'),
  ('yesterday', 'Yesterday'), ('quarter', 'Current quarter'), ('prevQuarter', 'Previous quarter'),
];

/// The dates of a preset on [now] (as on date: the financial year's start to today); null for "range".
Period? presetPeriod(String key, DateTime now, {DateTime? yearStart}) {
  final y = now.year, m = now.month, today = DateTime(y, m, now.day);
  DateTime d(int n) => DateTime(y, m, now.day + n);
  final fy = yearStart?.year ?? (m >= 4 ? y : y - 1);
  final q = m - (m - 1) % 3;
  final sunday = now.weekday % 7;
  return switch (key) {
    'asOn' => Period(DateTime(fy, 4, 1), today),
    'month' => Period(DateTime(y, m, 1), DateTime(y, m + 1, 0)),
    'prevMonth' => Period(DateTime(y, m - 1, 1), DateTime(y, m, 0)),
    'week' => Period(d(-sunday), d(6 - sunday)),
    'prevWeek' => Period(d(-sunday - 7), d(-sunday - 1)),
    'today' => Period(today, today),
    'yesterday' => Period(d(-1), d(-1)),
    'year' => Period(DateTime(y, 1, 1), DateTime(y, 12, 31)),
    'prevYear' => Period(DateTime(y - 1, 1, 1), DateTime(y - 1, 12, 31)),
    'fy' => Period(DateTime(fy, 4, 1), DateTime(fy + 1, 3, 31)),
    'prevFy' => Period(DateTime(fy - 1, 4, 1), DateTime(fy, 3, 31)),
    'quarter' => Period(DateTime(y, q, 1), DateTime(y, q + 3, 0)),
    'prevQuarter' => Period(DateTime(y, q - 3, 1), DateTime(y, q, 0)),
    _ => null,
  };
}

/// A report screen: the period (the working financial year to date until changed), optional filters, and the report
/// worked out on the server for them. Pull down to refresh.
class ReportFrame<T> extends ConsumerStatefulWidget {
  const ReportFrame({
    super.key,
    required this.title,
    required this.load,
    required this.builder,
    this.filters,
    this.filterKey,
    this.asOn = false,
    this.ready = true,
    this.notReady = '',
    this.table,
    this.chart,
    this.filterText = '',
    this.filterBuilder,
    this.initialPeriod,
    this.initialPreset,
    this.noPeriod = false,
  });

  final String title;

  /// Works out the report for a period (a balance sheet: as on its end).
  final Future<T> Function(Period period) load;
  final Widget Function(BuildContext context, T data) builder;

  /// Widgets under the period bar (an account, a voucher type, ...).
  final Widget? filters;

  /// The filters' values: the report reloads when it changes.
  final Object? filterKey;

  /// One date instead of a range.
  final bool asOn;

  /// False while a required filter is missing; [notReady] says what to choose.
  final bool ready;
  final String notReady;

  /// The report as a table, for Export (Excel, PDF, CSV) and Print.
  final ReportTable Function(T data)? table;

  /// The report's graph, shown with the graph button (and in the PDF / print while shown); null for a report (or
  /// view) without one.
  final ReportChart? Function(T data)? chart;

  /// The filters in words for the exported / printed heading ("Customer: ABC Traders").
  final String filterText;

  /// Filters that need the period (their choices are what the period covers); used instead of [filters].
  final Widget Function(BuildContext context, Period period)? filterBuilder;

  /// The period to open with (a drill-down's), instead of the financial year to date, and its preset label.
  final Period? initialPeriod;
  final String? initialPreset;

  /// A list with no dates (a master's records): no period bar, and "As on" today in the exported heading.
  final bool noPeriod;

  @override
  ConsumerState<ReportFrame<T>> createState() => _ReportFrameState<T>();
}

class _ReportFrameState<T> extends ConsumerState<ReportFrame<T>> {
  Period? _period;
  Future<T>? _future;

  /// The preset's label shown on the period bar (a picked range: none).
  late String? _preset = widget.initialPeriod == null ? 'Financial year to date' : widget.initialPreset;

  /// The report last shown, which Export and Print use.
  T? _data;
  bool _showChart = false;

  /// The graph by quantity instead of value (inventory vouchers' summary views).
  bool _chartQuantity = false;
  /// One type, or several shown together (Multiple…).
  Set<ReportGraphType> _graphTypes = const {ReportGraphType.bar};
  final _chartKey = GlobalKey();

  /// The graph as shown (by value or by quantity), or null when this report or view has none.
  ReportChart? _chartOf(T data) {
    final chart = widget.chart?.call(data);
    if (chart == null) return null;
    return _chartQuantity && chart.quantityPoints != null ? chart.byQuantity : chart;
  }

  void _run() {
    // Export and Print wait for the report of the new period or filters.
    _data = null;
    if (_period != null && widget.ready) {
      _future = widget.load(_period!);
      _logView(_period!, _future!);
    }
  }

  /// The audit's "Viewed" for this report, its period and filters, once it has shown (once per period and filters).
  String? _logged;
  void _logView(Period p, Future<T> shown) {
    final detail = [if (!widget.noPeriod) '${day(p.from)} to ${day(p.to)}', if (widget.filterText.isNotEmpty) widget.filterText].join(' · ');
    if (detail == _logged) return;
    _logged = detail;
    shown.then((_) {
      try {
        ref.read(auditRepositoryProvider).reportViewed(widget.title, detail);
      } catch (_) {
        // Outside a company (tests), or the screen closed: nothing to log.
      }
    }, onError: (_) {});
  }

  @override
  void didUpdateWidget(ReportFrame<T> old) {
    super.didUpdateWidget(old);
    if (old.ready != widget.ready || old.filterKey != widget.filterKey) _run();
  }

  void _setPeriod(Period p, String? preset) => setState(() {
        _period = p;
        _preset = preset;
        _run();
      });

  /// The period presets, then "Date range" (or "As on date") to pick dates.
  Future<void> _pickPeriod(FinancialYear? fy) async {
    final p = _period!;
    final key = await showModalBottomSheet<String>(
      context: context,
      isScrollControlled: true,
      builder: (context) => SafeArea(
        child: ConstrainedBox(
          constraints: BoxConstraints(maxHeight: MediaQuery.of(context).size.height * .75),
          child: ListView(shrinkWrap: true, children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(24, 0, 24, 8),
              child: Text('Period', style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            ),
            for (final (k, label) in reportPeriods)
              // A balance sheet is as on a date: no range to pick.
              if (!widget.asOn || k != 'range')
                ListTile(
                  key: Key('period-$k'),
                  leading: Icon(k == 'range' || k == 'asOn' ? Icons.edit_calendar_outlined : Icons.event_outlined),
                  title: Text(label),
                  selected: _preset == label,
                  onTap: () => Navigator.pop(context, k),
                ),
          ]),
        ),
      ),
    );
    if (key == null || !mounted) return;
    final first = DateTime(2000);
    final last = DateTime.now().add(const Duration(days: 366));
    if (key == 'asOn') {
      final d = await showDatePicker(context: context, initialDate: p.to, firstDate: first, lastDate: last, helpText: 'As on');
      if (d != null) _setPeriod(Period(fy?.start ?? presetPeriod('asOn', d)!.from, d), null);
      return;
    }
    if (key == 'range') {
      final r = await showDateRangePicker(context: context, initialDateRange: DateTimeRange(start: p.from, end: p.to), firstDate: first, lastDate: last);
      if (r != null) _setPeriod(Period(r.start, r.end), null);
      return;
    }
    final period = presetPeriod(key, DateTime.now(), yearStart: fy?.start);
    if (period != null) _setPeriod(period, reportPeriods.firstWhere((e) => e.$1 == key).$2);
  }

  String get _periodText => widget.noPeriod
      ? 'As on ${day(DateTime.now())}'
      : widget.asOn ? 'As on ${day(_period!.to)}' : '${day(_period!.from)} to ${day(_period!.to)}';

  ReportHeading _heading() => ReportHeading(
        company: ref.read(activeCompanyProvider).name,
        title: widget.title,
        period: _periodText,
        filters: widget.filterText,
        printedBy: ref.read(authRepositoryProvider).currentUser?.email ?? '',
      );

  /// Excel, PDF or CSV of the report shown, handed to the phone's share sheet (save to Files, mail, WhatsApp, ...).
  Future<void> _export(String kind) async {
    final data = _data;
    if (data == null || widget.table == null) return;
    final h = _heading();
    final t = widget.table!(data);
    try {
      final (bytes, mime, ext) = switch (kind) {
        'xlsx' => (await reportXlsxInBackground(h, t), 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'xlsx'),
        'csv' => (await reportCsvInBackground(h, t), 'text/csv', 'csv'),
        _ => (await reportPdf(h, t, chart: _showChart ? _chartOf(data) : null, chartImage: _showChart ? await _chartPngOrNull() : null), 'application/pdf', 'pdf'),
      };
      final name = h.fileName(ext);
      await SharePlus.instance.share(ShareParams(files: [XFile.fromData(bytes, mimeType: mime, name: name)], fileNameOverrides: [name], title: name));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  /// The phone's print screen (a printer, or Save as PDF), with the graph while it is shown.
  Future<void> _print() async {
    final data = _data;
    if (data == null || widget.table == null) return;
    final h = _heading();
    final t = widget.table!(data);
    final chart = _showChart ? _chartOf(data) : null;
    final image = _showChart ? await _chartPngOrNull() : null;
    try {
      // Full screen first, to zoom into; Print or Share from there.
      if (!mounted) return;
      await showPrintPreview(context, title: h.fileName('pdf').replaceAll('.pdf', ''),
          build: (format) => reportPdf(h, t, chart: chart, chartImage: image, format: format));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  /// The graph as shown, alone: an image of it from the screen, or a PDF with the report's heading (the web's graph
  /// export).
  Future<void> _exportChart(String kind) async {
    final data = _data;
    final chart = data == null ? null : _chartOf(data);
    if (chart == null) return;
    final h = _heading();
    final measure = _chartQuantity ? 'quantity' : 'value';
    try {
      final (bytes, mime, ext) = switch (kind) {
        'png' => (await _chartPng(), 'image/png', 'png'),
        _ => (await reportChartPdf(h, chart, image: await _chartPngOrNull()), 'application/pdf', 'pdf'),
      };
      final name = h.fileName(ext).replaceFirst(RegExp(r'\.\w+$'), '-graph-$measure.$ext');
      await SharePlus.instance.share(ShareParams(files: [XFile.fromData(bytes, mimeType: mime, name: name)], fileNameOverrides: [name], title: name));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  /// The graph as drawn, or null when it is not on screen.
  Future<Uint8List?> _chartPngOrNull() async {
    try {
      return _chartKey.currentContext == null ? null : await _chartPng();
    } catch (_) {
      return null;
    }
  }

  Future<Uint8List> _chartPng() async {
    final boundary = _chartKey.currentContext!.findRenderObject() as RenderRepaintBoundary;
    final image = await boundary.toImage(pixelRatio: 3);
    final png = await image.toByteData(format: ui.ImageByteFormat.png);
    return png!.buffer.asUint8List();
  }

  Widget _chartCard(BuildContext context, T data, ReportChart chart) {
    final full = widget.chart!(data)!;
    return Card(
      key: const Key('reportChart'),
      margin: const EdgeInsets.fromLTRB(16, 12, 16, 0),
      child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(12, 4, 4, 0),
          // Value / Quantity and the graph's buttons on one line when they fit; on a narrow phone the buttons go under it.
          child: OverflowBar(
            alignment: full.quantityPoints != null ? MainAxisAlignment.spaceBetween : MainAxisAlignment.end,
            overflowAlignment: OverflowBarAlignment.end,
            children: [
              if (full.quantityPoints != null)
                SegmentedButton<bool>(
                  key: const Key('chartMeasure'),
                  showSelectedIcon: false,
                  style: const ButtonStyle(visualDensity: VisualDensity.compact),
                  segments: const [ButtonSegment(value: false, label: Text('Value')), ButtonSegment(value: true, label: Text('Quantity'))],
                  selected: {_chartQuantity},
                  onSelectionChanged: (v) => setState(() => _chartQuantity = v.first),
                ),
              Row(mainAxisSize: MainAxisSize.min, children: [
                GraphTypeButton(key: const Key('chartType'), types: _graphTypes, onChanged: (t) => setState(() => _graphTypes = t)),
                GraphZoomButton(
                  key: const Key('chartZoom'),
                  title: chart.title,
                  builder: (context, viewport) => ReportGraphs(chart, types: _graphTypes, viewport: viewport),
                ),
                PopupMenuButton<String>(
                  key: const Key('chartExport'),
                  tooltip: 'Export graph',
                  icon: const Icon(Icons.ios_share, size: 20),
                  onSelected: _exportChart,
                  itemBuilder: (context) => const [
                    PopupMenuItem(value: 'png', child: ListTile(leading: Icon(Icons.image_outlined), title: Text('Image (.png)'))),
                    PopupMenuItem(value: 'pdf', child: ListTile(leading: Icon(Icons.picture_as_pdf_outlined), title: Text('PDF'))),
                  ],
                ),
              ]),
          ]),
        ),
        Flexible(
          child: SingleChildScrollView(
            padding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
            child: RepaintBoundary(
              key: _chartKey,
              child: ColoredBox(
                color: Theme.of(context).colorScheme.surface,
                child: Padding(padding: const EdgeInsets.all(4), child: ReportGraphs(chart, types: _graphTypes)),
              ),
            ),
          ),
        ),
      ]),
    );
  }

  @override
  Widget build(BuildContext context) {
    final fy = ref.watch(financialYearProvider);
    return Scaffold(
      appBar: AppBar(title: Text(context.tr(widget.title)), actions: [
        // Hidden for a view without a graph (voucher-wise, detail), as on the web.
        if (widget.chart != null && (_data == null || widget.chart!(_data as T) != null))
          IconButton(
            key: const Key('reportGraph'),
            tooltip: _showChart ? 'Hide graph' : 'Show graph',
            isSelected: _showChart,
            icon: const Icon(Icons.bar_chart_outlined),
            selectedIcon: const Icon(Icons.bar_chart),
            onPressed: () => setState(() => _showChart = !_showChart),
          ),
        if (widget.table != null) ...[
          PopupMenuButton<String>(
            key: const Key('reportExport'),
            tooltip: context.tr('Export'),
            icon: const Icon(Icons.file_download_outlined),
            enabled: _data != null,
            onSelected: _export,
            itemBuilder: (context) => const [
              PopupMenuItem(value: 'xlsx', child: ListTile(leading: Icon(Icons.grid_on_outlined), title: Text('Excel (.xlsx)'))),
              PopupMenuItem(value: 'pdf', child: ListTile(leading: Icon(Icons.picture_as_pdf_outlined), title: Text('PDF'))),
              PopupMenuItem(value: 'csv', child: ListTile(leading: Icon(Icons.description_outlined), title: Text('CSV'))),
            ],
          ),
          IconButton(key: const Key('reportShare'), tooltip: 'Share PDF', icon: const Icon(Icons.share_outlined), onPressed: _data == null ? null : () => _export('pdf')),
          IconButton(key: const Key('reportPrint'), tooltip: context.tr('Print'), icon: const Icon(Icons.print_outlined), onPressed: _data == null ? null : _print),
        ],
      ]),
      body: switch (fy) {
        AsyncError(:final error) => Center(child: Text(errorMessage(error))),
        AsyncData(:final value) => _body(context, value),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }

  Widget _body(BuildContext context, FinancialYear? fy) {
    if (_period == null && widget.initialPeriod != null) {
      _period = widget.initialPeriod;
      _run();
    }
    if (_period == null) {
      final today = DateTime.now();
      _period = fy?.toDate ?? Period(DateTime(today.month >= 4 ? today.year : today.year - 1, 4, 1), DateTime(today.year, today.month, today.day));
      _run();
    }
    final p = _period!;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        if (!widget.noPeriod)
        Material(
          color: Theme.of(context).colorScheme.surfaceContainerHighest,
          child: InkWell(
            key: const Key('reportPeriod'),
            onTap: () => _pickPeriod(fy),
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
              child: Row(children: [
                const Icon(Icons.date_range, size: 20),
                const SizedBox(width: 8),
                Expanded(
                  child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    if (_preset != null) Text(_preset!, style: Theme.of(context).textTheme.labelSmall),
                    Text(widget.asOn ? 'As on ${day(p.to)}' : '${day(p.from)} – ${day(p.to)}'),
                  ]),
                ),
                if (fy != null) Text(fy.name, style: Theme.of(context).textTheme.bodySmall),
                const Icon(Icons.arrow_drop_down),
              ]),
            ),
          ),
        ),
        if (widget.filterBuilder != null || widget.filters != null)
          Padding(padding: const EdgeInsets.fromLTRB(16, 12, 16, 0), child: widget.filterBuilder?.call(context, p) ?? widget.filters),
        Expanded(
          child: !widget.ready
              ? Center(child: Padding(padding: const EdgeInsets.all(32), child: Text(widget.notReady, textAlign: TextAlign.center)))
              : RefreshIndicator(
                  onRefresh: () async {
                    setState(_run);
                    try {
                      await _future;
                    } catch (_) {
                      // shown by the FutureBuilder
                    }
                  },
                  child: FutureBuilder<T>(
                    future: _future,
                    builder: (context, snap) {
                      if (snap.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
                      if (snap.hasError) return ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Text(errorMessage(snap.error!)))]);
                      final data = snap.data as T;
                      if (!identical(_data, data)) {
                        // Export and Print take the report shown; the app bar enables them once it is here.
                        WidgetsBinding.instance.addPostFrameCallback((_) {
                          if (mounted) setState(() => _data = data);
                        });
                      }
                      final report = widget.builder(context, data);
                      final chart = _showChart ? _chartOf(data) : null;
                      if (chart == null) return report;
                      return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                        ConstrainedBox(
                          constraints: BoxConstraints(maxHeight: MediaQuery.of(context).size.height * .4),
                          child: _chartCard(context, data, chart),
                        ),
                        Expanded(child: report),
                      ]);
                    },
                  ),
                ),
        ),
      ],
    );
  }
}

/// Totals at the head of a report: label over amount, in a wrap that fits a phone.
class SummaryTiles extends StatelessWidget {
  const SummaryTiles(this.items, {super.key});

  final List<(String, String)> items;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Card(
      margin: const EdgeInsets.fromLTRB(16, 12, 16, 4),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Wrap(
          spacing: 24,
          runSpacing: 12,
          children: [
            for (final (label, value) in items)
              Column(crossAxisAlignment: CrossAxisAlignment.start, mainAxisSize: MainAxisSize.min, children: [
                Text(label, style: theme.textTheme.bodySmall),
                Text(value, key: Key('summary-$label'), style: theme.textTheme.titleMedium),
              ]),
          ],
        ),
      ),
    );
  }
}

/// A "nothing in this period" list (still pull-to-refresh).
Widget emptyReport(String text) => ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Center(child: Text(text)))]);

/// Opens the voucher behind a report line when the app enters that voucher type.
void openVoucher(BuildContext context, int voucherType, int id) {
  final type = VoucherTypes.all.where((t) => t.index == voucherType).firstOrNull;
  if (type == null || id == 0) {
    ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Open this voucher in the web app.')));
    return;
  }
  Navigator.of(context).push(MaterialPageRoute(builder: (_) => VoucherFormScreen(type: type, id: id)));
}
