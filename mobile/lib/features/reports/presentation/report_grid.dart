import 'package:flutter/material.dart';

import '../../../core/errors/error_message.dart';
import '../domain/voucher_report.dart';
import 'report_output.dart';

/// Rows per page, as the web's reports (VoucherViewService.PageSizes); 20 to start.
const reportPageSizes = [20, 30, 40, 50];

/// The web's pager under a report: "1-20 of 45", First / Previous / Page n of m / Next / Last, and rows per page.
class ReportPagerBar extends StatelessWidget {
  const ReportPagerBar({super.key, required this.count, required this.page, required this.size, required this.onPage, required this.onSize});

  final int count, page, size;
  final ValueChanged<int> onPage;
  final ValueChanged<int> onSize;

  int get pages => count == 0 ? 1 : (count + size - 1) ~/ size;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final first = count == 0 ? 0 : (page - 1) * size + 1;
    final last = (page * size).clamp(0, count);
    final small = theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant);
    return Material(
      key: const Key('reportPager'),
      color: theme.colorScheme.surfaceContainer,
      child: SafeArea(
        top: false,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(8, 2, 8, 2),
          child: Row(children: [
            Expanded(child: Text('$first-$last of $count', style: small, overflow: TextOverflow.ellipsis)),
            IconButton(key: const Key('pageFirst'), tooltip: 'First', visualDensity: VisualDensity.compact, icon: const Icon(Icons.first_page),
                onPressed: page > 1 ? () => onPage(1) : null),
            IconButton(key: const Key('pagePrevious'), tooltip: 'Previous', visualDensity: VisualDensity.compact, icon: const Icon(Icons.chevron_left),
                onPressed: page > 1 ? () => onPage(page - 1) : null),
            Text('$page / $pages', key: const Key('pageOf'), style: theme.textTheme.labelMedium),
            IconButton(key: const Key('pageNext'), tooltip: 'Next', visualDensity: VisualDensity.compact, icon: const Icon(Icons.chevron_right),
                onPressed: page < pages ? () => onPage(page + 1) : null),
            IconButton(key: const Key('pageLast'), tooltip: 'Last', visualDensity: VisualDensity.compact, icon: const Icon(Icons.last_page),
                onPressed: page < pages ? () => onPage(pages) : null),
            PopupMenuButton<int>(
              key: const Key('pageSize'),
              tooltip: 'Rows per page',
              initialValue: size,
              onSelected: onSize,
              itemBuilder: (context) => [for (final n in reportPageSizes) PopupMenuItem(value: n, child: Text('$n rows'))],
              child: Padding(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 8),
                child: Row(mainAxisSize: MainAxisSize.min, children: [Text('$size', style: theme.textTheme.labelMedium), const Icon(Icons.arrow_drop_down, size: 18)]),
              ),
            ),
          ]),
        ),
      ),
    );
  }
}

/// A page of [count] items: the page and rows per page live here and go back to page 1 when the items change.
class PagedReport extends StatefulWidget {
  const PagedReport({super.key, required this.count, required this.builder});

  final int count;

  /// The page's items, [start] (inclusive) to [end] (exclusive).
  final Widget Function(BuildContext context, int start, int end) builder;

  @override
  State<PagedReport> createState() => _PagedReportState();
}

class _PagedReportState extends State<PagedReport> {
  int _page = 1;
  int _size = reportPageSizes.first;

  @override
  void didUpdateWidget(PagedReport old) {
    super.didUpdateWidget(old);
    if (old.count != widget.count) _page = 1;
  }

  @override
  Widget build(BuildContext context) {
    final pages = widget.count == 0 ? 1 : (widget.count + _size - 1) ~/ _size;
    final page = _page.clamp(1, pages);
    final start = (page - 1) * _size;
    final end = (start + _size).clamp(0, widget.count);
    final content = Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
      Expanded(child: widget.builder(context, start, end)),
      if (widget.count > 0)
        ReportPagerBar(
          count: widget.count,
          page: page,
          size: _size,
          onPage: (p) => setState(() => _page = p),
          onSize: (s) => setState(() {
            _size = s;
            _page = 1;
          }),
        ),
    ]);
    // Squeezed by the filters, totals and graph: the page keeps a usable height and scrolls as a whole.
    return LayoutBuilder(
      builder: (context, constraints) => constraints.maxHeight >= 280
          ? content
          : SingleChildScrollView(child: SizedBox(height: 360, child: content)),
    );
  }
}

/// A report as a grid, as on the web: S.No, the columns (numbers right-aligned), a page of rows and the totals; it
/// scrolls sideways. [emphasis] rows (headings, sub totals) are bold and not numbered; [onTap] drills into a row.
class ReportGrid extends StatelessWidget {
  const ReportGrid({super.key, required this.table, this.hint = '', this.emphasis = const {}, this.canTap, this.onTap, this.serial = true});

  final ReportTable table;
  final String hint;
  final Set<int> emphasis;
  final bool Function(int row)? canTap;
  final void Function(int row)? onTap;

  /// The web's S.No column.
  final bool serial;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final t = table;
    if (t.columns.isEmpty) return emptyReportList('This view has no columns. Set them in the web app\'s report Setting.');
    if (t.rows.isEmpty) return emptyReportList('Nothing in this period');
    final small = theme.textTheme.bodySmall!;
    final bold = small.copyWith(fontWeight: FontWeight.w700);
    final scale = MediaQuery.textScalerOf(context);
    // Autofit: each column as wide as its widest text (caption, rows, totals), within reason.
    final widths = autofitWidths(t, small, bold, emphasis: emphasis, scaler: scale);
    final sno = serial ? autofitWidth(['S.No', 'Total', '${t.rows.length}'], bold, scaler: scale) : 0.0;
    final width = sno + widths.fold(0.0, (s, w) => s + w) + 16;
    Widget cell(String text, double w, {bool right = false, TextStyle? style}) => SizedBox(
          width: w,
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: _cellPad, vertical: 8),
            child: Text(text, style: style ?? small, textAlign: right ? TextAlign.right : TextAlign.left, maxLines: 1, softWrap: false,
                overflow: TextOverflow.ellipsis),
          ),
        );
    // Serial numbers count the data rows only, and run on across pages.
    final serials = <int>[];
    var n = 0;
    for (var i = 0; i < t.rows.length; i++) {
      serials.add(emphasis.contains(i) ? 0 : ++n);
    }
    return PagedReport(
      count: t.rows.length,
      builder: (context, start, end) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        if (hint.isNotEmpty)
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 4),
            child: Text('${t.rows.length} row(s) · $hint', style: small.copyWith(color: theme.colorScheme.onSurfaceVariant)),
          ),
        Expanded(
          child: Scrollbar(
            child: SingleChildScrollView(
              scrollDirection: Axis.horizontal,
              padding: const EdgeInsets.symmetric(horizontal: 8),
              child: SizedBox(
                width: width,
                child: Column(children: [
                  Container(
                    color: theme.colorScheme.surfaceContainerHighest,
                    child: Row(children: [
                      if (serial) cell('S.No', sno, style: bold),
                      for (var i = 0; i < t.columns.length; i++) cell(t.columns[i].label, widths[i], right: t.columns[i].numeric, style: bold),
                    ]),
                  ),
                  Expanded(
                    child: ListView.separated(
                      key: const Key('reportGridRows'),
                      itemCount: end - start,
                      separatorBuilder: (_, _) => const Divider(height: 1),
                      itemBuilder: (context, k) {
                        final i = start + k;
                        final row = t.rows[i];
                        final strong = emphasis.contains(i);
                        final tappable = onTap != null && (canTap?.call(i) ?? true);
                        return InkWell(
                          key: Key('reportRow-$i'),
                          onTap: tappable ? () => onTap!(i) : null,
                          child: Container(
                            color: strong ? theme.colorScheme.surfaceContainerLow : null,
                            child: Row(children: [
                              if (serial) cell(serials[i] == 0 ? '' : '${serials[i]}', sno, style: small.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                              for (var c = 0; c < t.columns.length; c++)
                                cell(t.columns[c].format(c < row.length ? row[c] : null), widths[c],
                                    right: t.columns[c].numeric,
                                    style: strong
                                        ? bold
                                        : c == 0 && tappable
                                            ? small.copyWith(color: theme.colorScheme.primary, fontWeight: FontWeight.w600)
                                            : null),
                            ]),
                          ),
                        );
                      },
                    ),
                  ),
                  if (t.totals != null)
                    Container(
                      key: const Key('reportGridTotals'),
                      color: theme.colorScheme.surfaceContainerHighest,
                      child: Row(children: [
                        if (serial) cell('Total', sno, style: bold),
                        for (var c = 0; c < t.columns.length; c++)
                          cell(serial && c == 0 && t.totals![c] == 'Total' ? '' : t.columns[c].format(c < t.totals!.length ? t.totals![c] : null), widths[c],
                              right: t.columns[c].numeric, style: bold),
                      ]),
                    ),
                ]),
              ),
            ),
          ),
        ),
      ]),
    );
  }
}

const _cellPad = 6.0;

/// The width of the widest of [texts] in [style], with the cell's padding, kept between 40 and 360.
double autofitWidth(Iterable<String> texts, TextStyle style, {TextScaler scaler = TextScaler.noScaling}) {
  final painter = TextPainter(textDirection: TextDirection.ltr, maxLines: 1, textScaler: scaler);
  var widest = 0.0;
  for (final t in texts) {
    if (t.isEmpty) continue;
    painter.text = TextSpan(text: t, style: style);
    painter.layout();
    if (painter.width > widest) widest = painter.width;
  }
  return (widest + 2 * _cellPad + 4).clamp(40.0, 360.0);
}

/// Each column's autofit width over its caption, every row (bold ones in [bold]) and the totals.
List<double> autofitWidths(ReportTable t, TextStyle normal, TextStyle bold, {Set<int> emphasis = const {}, TextScaler scaler = TextScaler.noScaling}) => [
      for (var c = 0; c < t.columns.length; c++)
        [
          autofitWidth([t.columns[c].label], bold, scaler: scaler),
          autofitWidth([for (var i = 0; i < t.rows.length; i++) if (!emphasis.contains(i)) t.columns[c].format(c < t.rows[i].length ? t.rows[i][c] : null)], normal,
              scaler: scaler),
          autofitWidth([
            for (var i = 0; i < t.rows.length; i++) if (emphasis.contains(i)) t.columns[c].format(c < t.rows[i].length ? t.rows[i][c] : null),
            if (t.totals != null) t.columns[c].format(c < t.totals!.length ? t.totals![c] : null),
          ], bold, scaler: scaler),
        ].reduce((a, b) => a > b ? a : b),
    ];

/// A list report a page at a time: [header] (totals) on every page, then the page's [items]. An item that starts a
/// group carries its heading, so a heading never sits alone at a page's end.
Widget pagedList({List<Widget> header = const [], required List<Widget> items}) => PagedReport(
      count: items.length,
      builder: (context, start, end) => ListView(children: [...header, ...items.sublist(start, end)]),
    );

/// "Nothing here" that still pulls to refresh.
Widget emptyReportList(String text) => ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Center(child: Text(text)))]);

/// A filter's choices: "(all)", then the groups and masters; a search box narrows them.
class ReportOptionSheet extends StatefulWidget {
  const ReportOptionSheet({super.key, required this.label, required this.selected, required this.load});

  final String label;
  final int selected;
  final Future<List<ReportFilterOption>> Function() load;

  @override
  State<ReportOptionSheet> createState() => _ReportOptionSheetState();
}

class _ReportOptionSheetState extends State<ReportOptionSheet> {
  late final Future<List<ReportFilterOption>> _options = widget.load();
  String _query = '';

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Padding(
        padding: EdgeInsets.only(bottom: MediaQuery.of(context).viewInsets.bottom),
        child: SizedBox(
          height: MediaQuery.of(context).size.height * .7,
          child: Column(children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
              child: TextField(
                decoration: InputDecoration(prefixIcon: const Icon(Icons.search), hintText: widget.label, border: const OutlineInputBorder(), isDense: true),
                onChanged: (v) => setState(() => _query = v.trim().toLowerCase()),
              ),
            ),
            Expanded(
              child: FutureBuilder<List<ReportFilterOption>>(
                future: _options,
                builder: (context, snap) {
                  if (snap.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
                  if (snap.hasError) return Center(child: Text(errorMessage(snap.error!)));
                  final all = [const ReportFilterOption(0, '(all)', false), ...snap.data!];
                  final shown = all.where((o) => o.id == 0 || _query.isEmpty || o.name.toLowerCase().contains(_query)).toList();
                  return ListView.builder(
                    itemCount: shown.length,
                    itemBuilder: (context, i) {
                      final o = shown[i];
                      return ListTile(
                        key: Key('option-${o.id}'),
                        dense: true,
                        leading: Icon(o.id == 0 ? Icons.select_all : o.isGroup ? Icons.folder_outlined : Icons.label_outline, size: 20),
                        title: Text(o.isGroup ? '${o.name} (group)' : o.name),
                        selected: o.id == widget.selected,
                        onTap: () => Navigator.pop(context, o),
                      );
                    },
                  );
                },
              ),
            ),
          ]),
        ),
      ),
    );
  }
}
