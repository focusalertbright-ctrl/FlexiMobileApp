import 'dart:convert';
import 'dart:isolate';
import 'dart:typed_data';

import 'package:archive/archive.dart';
import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:pdf/pdf.dart';
import 'package:pdf/widgets.dart' as pw;

import '../../../core/background.dart';
import '../../../core/format.dart';

/// A report column: numbers are right-aligned, exported as numbers, and shown with [decimals] places (2 money,
/// 3 quantity with up to three places, others fixed).
class ReportColumn {
  const ReportColumn(this.label, {this.numeric = false, this.decimals = 2, this.flex = 1});

  final String label;
  final bool numeric;
  final int decimals;

  /// The column's share of the printed width.
  final int flex;

  String format(Object? v) => switch (v) {
        null => '',
        num n when numeric => decimals == 2
            ? money(n.toDouble())
            : decimals == 3
                ? quantity(n.toDouble())
                : NumberFormat(decimals <= 0 ? '#,##,##0' : '#,##,##0.${'0' * decimals}', 'en_IN').format(n),
        DateTime d => day(d),
        _ => '$v',
      };
}

/// What a report exports and prints, as the web's report grid: its columns, rows and an optional totals row. A row
/// cell is a String, a num or a DateTime (null for empty).
class ReportTable {
  const ReportTable({required this.columns, required this.rows, this.totals});

  final List<ReportColumn> columns;
  final List<List<Object?>> rows;
  final List<Object?>? totals;
}

/// A report's graph, as the web's: one bar per point, by value.
class ReportChart {
  const ReportChart(this.title, this.points, {this.quantityPoints});

  /// Sums values by label, in the order the labels come.
  factory ReportChart.sum(String title, Iterable<(String, double)> entries) {
    final sums = <String, double>{};
    for (final (label, value) in entries) {
      sums[label] = (sums[label] ?? 0) + value;
    }
    return ReportChart(title, [for (final e in sums.entries) (e.key, e.value)]);
  }

  /// The [n] largest (by size), the rest summed as "Others".
  factory ReportChart.top(String title, Iterable<(String, double)> entries, {int n = 15}) {
    final all = ReportChart.sum(title, entries).points.toList()..sort((a, b) => b.$2.abs().compareTo(a.$2.abs()));
    if (all.length <= n) return ReportChart(title, all);
    return ReportChart(title, [...all.take(n), ('Others', all.skip(n).fold(0.0, (s, p) => s + p.$2))]);
  }

  final String title;
  final List<(String, double)> points;

  /// The same graph by quantity (inventory vouchers' summary views), shown with Value / Quantity.
  final List<(String, double)>? quantityPoints;

  ReportChart get byQuantity => ReportChart('$title (quantity)', quantityPoints ?? points);

  /// Quantities show with up to three places, values as money.
  /// Counts, not money: quantities, and loyalty points.
  bool get isQuantity => title.endsWith('(quantity)') || title.endsWith('(points)');
}

/// The heading of an exported or printed report.
class ReportHeading {
  const ReportHeading({required this.company, required this.title, required this.period, this.filters = '', this.printedBy = ''});

  final String company, title, period, filters, printedBy;

  /// A file name: the title and the period's dates, without characters a file system refuses.
  String fileName(String extension) => '${'$title $period'.replaceAll(RegExp(r'[\\/:*?"<>|]'), '-').replaceAll(RegExp(r'\s+'), '-')}.$extension';
}

/// Each column's longest text in characters (caption, rows, totals), between 4 and 60: the autofit width of the
/// exports.
List<int> reportColumnChars(ReportTable t) => [
      for (var c = 0; c < t.columns.length; c++)
        [
          t.columns[c].label.length,
          for (final r in t.rows) t.columns[c].format(c < r.length ? r[c] : null).length,
          if (t.totals != null) t.columns[c].format(c < t.totals!.length ? t.totals![c] : null).length,
        ].fold(0, (m, n) => n > m ? n : m).clamp(4, 60),
    ];

String _plain(Object? v, ReportColumn c) => switch (v) {
      null => '',
      num n => c.numeric ? n.toStringAsFixed(c.decimals) : '$n',
      DateTime d => day(d),
      _ => '$v',
    };

/// CSV (UTF-8 with a BOM so Excel reads it right): the heading lines, the columns, the rows and the totals.
/// The most pages a printed report or voucher may run to.
const pdfMaxPages = 2000;

/// [reportCsv] / [reportXlsx] of a big report on a background isolate.
Future<Uint8List> reportCsvInBackground(ReportHeading h, ReportTable t) => inBackground(() => reportCsv(h, t), size: t.rows.length);

Future<Uint8List> reportXlsxInBackground(ReportHeading h, ReportTable t) => inBackground(() => reportXlsx(h, t), size: t.rows.length);

Uint8List reportCsv(ReportHeading h, ReportTable t) {
  String cell(String s) => s.contains(RegExp(r'[",\n\r]')) ? '"${s.replaceAll('"', '""')}"' : s;
  final lines = <String>[
    cell(h.company),
    cell('${h.title} · ${h.period}'),
    if (h.filters.isNotEmpty) cell(h.filters),
    '',
    t.columns.map((c) => cell(c.label)).join(','),
    for (final r in t.rows) [for (var i = 0; i < t.columns.length; i++) cell(_plain(i < r.length ? r[i] : null, t.columns[i]))].join(','),
    if (t.totals != null) [for (var i = 0; i < t.columns.length; i++) cell(_plain(i < t.totals!.length ? t.totals![i] : null, t.columns[i]))].join(','),
  ];
  return Uint8List.fromList([0xEF, 0xBB, 0xBF, ...utf8.encode(lines.join('\r\n'))]);
}

/// Excel (.xlsx): one sheet with the heading, a bold column row, numbers as numbers and a bold totals row.
Uint8List reportXlsx(ReportHeading h, ReportTable t) {
  String esc(String s) => const HtmlEscape(HtmlEscapeMode.element).convert(s).replaceAll(RegExp(r'[\x00-\x08\x0B\x0C\x0E-\x1F]'), '');
  String col(int i) {
    var n = i + 1, s = '';
    while (n > 0) {
      s = String.fromCharCode(65 + (n - 1) % 26) + s;
      n = (n - 1) ~/ 26;
    }
    return s;
  }

  // Styles: 0 normal, 1 bold, 2 number 0.00, 3 bold number 0.00, 4 number 0.000, 5 bold number 0.000.
  String cellXml(int r, int i, Object? v, ReportColumn? c, {bool bold = false}) {
    final ref = '${col(i)}$r';
    if (v is num && (c?.numeric ?? false)) {
      final style = (c!.decimals == 0 ? 0 : c.decimals == 2 ? 2 : 4) + (bold ? 1 : 0);
      // Rounded to the column's places, so 21291.229999 is stored as 21291.23.
      return '<c r="$ref" s="$style"><v>${v.isFinite ? double.parse(v.toStringAsFixed(c.decimals)) : 0}</v></c>';
    }
    final text = c == null ? '${v ?? ''}' : _plain(v, c);
    if (text.isEmpty) return '';
    return '<c r="$ref" t="inlineStr"${bold ? ' s="1"' : ''}><is><t xml:space="preserve">${esc(text)}</t></is></c>';
  }

  final rows = StringBuffer();
  var r = 0;
  void row(List<String> cells) => rows.write('<row r="${++r}">${cells.join()}</row>');
  row([cellXml(1, 0, h.company, null, bold: true)]);
  row([cellXml(2, 0, '${h.title} · ${h.period}', null, bold: true)]);
  if (h.filters.isNotEmpty) row([cellXml(r + 1, 0, h.filters, null)]);
  r++;
  row([for (var i = 0; i < t.columns.length; i++) cellXml(r + 1, i, t.columns[i].label, null, bold: true)]);
  final headerRow = r;
  for (final data in t.rows) {
    row([for (var i = 0; i < t.columns.length; i++) cellXml(r + 1, i, i < data.length ? data[i] : null, t.columns[i])]);
  }
  if (t.totals != null) {
    row([for (var i = 0; i < t.columns.length; i++) cellXml(r + 1, i, i < t.totals!.length ? t.totals![i] : null, t.columns[i], bold: true)]);
  }
  // Autofit: each column as wide as its longest text.
  final fit = reportColumnChars(t);
  final widths = [for (var i = 0; i < t.columns.length; i++) '<col min="${i + 1}" max="${i + 1}" width="${fit[i] + 2}" customWidth="1"/>'];

  final files = <String, String>{
    '[Content_Types].xml': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
        '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
        '<Default Extension="xml" ContentType="application/xml"/>'
        '<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>'
        '<Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>'
        '<Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>'
        '</Types>',
    '_rels/.rels': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">'
        '<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>'
        '</Relationships>',
    'xl/workbook.xml': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">'
        '<sheets><sheet name="Report" sheetId="1" r:id="rId1"/></sheets></workbook>',
    'xl/_rels/workbook.xml.rels': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">'
        '<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>'
        '<Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>'
        '</Relationships>',
    'xl/styles.xml': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">'
        '<numFmts count="2"><numFmt numFmtId="164" formatCode="#,##0.00"/><numFmt numFmtId="165" formatCode="#,##0.000"/></numFmts>'
        '<fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts>'
        '<fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>'
        '<borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders>'
        '<cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>'
        '<cellXfs count="6">'
        '<xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>'
        '<xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/>'
        '<xf numFmtId="164" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>'
        '<xf numFmtId="164" fontId="1" fillId="0" borderId="0" xfId="0" applyNumberFormat="1" applyFont="1"/>'
        '<xf numFmtId="165" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>'
        '<xf numFmtId="165" fontId="1" fillId="0" borderId="0" xfId="0" applyNumberFormat="1" applyFont="1"/>'
        '</cellXfs><cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles></styleSheet>',
    'xl/worksheets/sheet1.xml': '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
        '<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">'
        '<sheetViews><sheetView workbookViewId="0"><pane ySplit="$headerRow" topLeftCell="A${headerRow + 1}" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>'
        '<cols>${widths.join()}</cols><sheetData>$rows</sheetData></worksheet>',
  };
  final archive = Archive();
  for (final e in files.entries) {
    archive.add(ArchiveFile.string(e.key, e.value));
  }
  return ZipEncoder().encodeBytes(archive);
}

/// The report as a PDF (and for printing): the company, title, period and filters, the graph when one is given, and
/// the table on as many pages as it needs; landscape for wide reports.
/// Laid out on a background isolate: a year's report runs to many pages.
Future<Uint8List> reportPdf(ReportHeading h, ReportTable t, {ReportChart? chart, Uint8List? chartImage, PdfPageFormat? format}) =>
    Isolate.run(() => _reportPdf(h, t, chart: chart, chartImage: chartImage, format: format));

Future<Uint8List> _reportPdf(ReportHeading h, ReportTable t, {ReportChart? chart, Uint8List? chartImage, PdfPageFormat? format}) async {
  const brand = PdfColor.fromInt(0xFF4F46E5);
  const muted = PdfColor.fromInt(0xFF6B7280);
  const line = PdfColor.fromInt(0xFFE5E7EB);
  final fit = reportColumnChars(t);
  // Wide reports (by the length of their texts) print landscape.
  final wide = fit.fold(0, (s, n) => s + n) > 110;
  final page = (format ?? PdfPageFormat.a4);
  final doc = pw.Document(title: '${h.title} ${h.period}', author: h.company);
  final small = const pw.TextStyle(fontSize: 7.5, color: muted);
  final body = const pw.TextStyle(fontSize: 8);
  final bold = pw.TextStyle(fontSize: 8, fontWeight: pw.FontWeight.bold);
  final printed = DateFormat('dd/MM/yyyy hh:mm a').format(DateTime.now());

  pw.Widget cell(String text, ReportColumn c, pw.TextStyle style) => pw.Padding(
        padding: const pw.EdgeInsets.symmetric(horizontal: 3, vertical: 2.5),
        child: pw.Text(text, style: style, textAlign: c.numeric ? pw.TextAlign.right : pw.TextAlign.left),
      );

  // Autofit: each column's share of the page by its longest text.
  final widths = {for (var i = 0; i < t.columns.length; i++) i: pw.FlexColumnWidth(fit[i].toDouble())};
  pw.TableRow tableRow(List<Object?> r, pw.TextStyle style, {PdfColor? fill}) => pw.TableRow(
        decoration: fill == null ? null : pw.BoxDecoration(color: fill),
        children: [for (var i = 0; i < t.columns.length; i++) cell(t.columns[i].format(i < r.length ? r[i] : null), t.columns[i], style)],
      );

  doc.addPage(pw.MultiPage(
    // A year's register runs to hundreds of pages (the package stops at 20 unless told).
    maxPages: pdfMaxPages,
    pageFormat: wide ? page.landscape : page.portrait,
    margin: const pw.EdgeInsets.all(28),
    header: (context) => pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
      pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.end, children: [
        pw.Expanded(child: pw.Text(h.company, style: pw.TextStyle(fontSize: 13, fontWeight: pw.FontWeight.bold, color: brand))),
        pw.Text('Printed${h.printedBy.isEmpty ? '' : ' by ${h.printedBy}'} on $printed', style: small),
      ]),
      pw.SizedBox(height: 2),
      pw.Text('${h.title} · ${h.period}', style: pw.TextStyle(fontSize: 11, fontWeight: pw.FontWeight.bold)),
      if (h.filters.isNotEmpty) pw.Text(h.filters, style: small),
      pw.Divider(color: line, height: 10),
    ]),
    footer: (context) => pw.Align(
      alignment: pw.Alignment.centerRight,
      child: pw.Text('Page ${context.pageNumber} of ${context.pagesCount}', style: small),
    ),
    build: (context) => [
      // The graph as drawn on screen (any type), else as bars.
      if (chartImage != null) ...[
        pw.Center(child: pw.Image(pw.MemoryImage(chartImage), height: 240, fit: pw.BoxFit.contain)),
        pw.SizedBox(height: 12),
      ] else if (chart != null && chart.points.isNotEmpty) ...[
        pw.Text(chart.title, style: bold),
        pw.SizedBox(height: 4),
        ..._pdfBars(chart, body, brand),
        pw.SizedBox(height: 12),
      ],
      if (t.rows.isEmpty)
        pw.Padding(padding: const pw.EdgeInsets.all(16), child: pw.Text('Nothing in this period.', style: body))
      else
        pw.Table(
          columnWidths: widths,
          border: const pw.TableBorder(horizontalInside: pw.BorderSide(color: line, width: .5)),
          children: [
            tableRow([for (final c in t.columns) c.label], bold, fill: const PdfColor.fromInt(0xFFEEF2FF)),
            for (final r in t.rows) tableRow(r, body),
            if (t.totals != null) tableRow(t.totals!, bold, fill: const PdfColor.fromInt(0xFFF3F4F6)),
          ],
        ),
    ],
  ));
  return doc.save();
}

/// The graph alone as a PDF with the report's heading (the web's ReportChartExport).
Future<Uint8List> reportChartPdf(ReportHeading h, ReportChart chart, {Uint8List? image}) => Isolate.run(() => _reportChartPdf(h, chart, image: image));

Future<Uint8List> _reportChartPdf(ReportHeading h, ReportChart chart, {Uint8List? image}) async {
  const brand = PdfColor.fromInt(0xFF4F46E5);
  const muted = PdfColor.fromInt(0xFF6B7280);
  final doc = pw.Document(title: '${h.title} ${h.period} graph', author: h.company);
  final small = const pw.TextStyle(fontSize: 7.5, color: muted);
  final printed = DateFormat('dd/MM/yyyy hh:mm a').format(DateTime.now());
  doc.addPage(pw.MultiPage(
    pageFormat: PdfPageFormat.a4,
    margin: const pw.EdgeInsets.all(28),
    header: (context) => pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
      pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.end, children: [
        pw.Expanded(child: pw.Text(h.company, style: pw.TextStyle(fontSize: 13, fontWeight: pw.FontWeight.bold, color: brand))),
        pw.Text('Printed${h.printedBy.isEmpty ? '' : ' by ${h.printedBy}'} on $printed', style: small),
      ]),
      pw.SizedBox(height: 2),
      pw.Text('${h.title} · ${h.period}', style: pw.TextStyle(fontSize: 11, fontWeight: pw.FontWeight.bold)),
      if (h.filters.isNotEmpty) pw.Text(h.filters, style: small),
      pw.Divider(color: const PdfColor.fromInt(0xFFE5E7EB), height: 10),
    ]),
    build: (context) => [
      if (image != null)
        pw.Center(child: pw.Image(pw.MemoryImage(image), height: 600, fit: pw.BoxFit.contain))
      else ...[
        pw.Text(chart.title, style: pw.TextStyle(fontSize: 9, fontWeight: pw.FontWeight.bold)),
        pw.SizedBox(height: 6),
        ..._pdfBars(chart, const pw.TextStyle(fontSize: 8.5), brand),
      ],
    ],
  ));
  return doc.save();
}

List<pw.Widget> _pdfBars(ReportChart chart, pw.TextStyle style, PdfColor brand) {
  final max = chart.points.fold(0.0, (m, p) => p.$2.abs() > m ? p.$2.abs() : m);
  return [
    for (final (label, value) in chart.points)
      pw.Padding(
        padding: const pw.EdgeInsets.symmetric(vertical: 1.5),
        child: pw.Row(children: [
          pw.SizedBox(width: 130, child: pw.Text(label, style: style, maxLines: 1)),
          pw.Expanded(
            child: pw.Align(
              alignment: pw.Alignment.centerLeft,
              child: pw.LayoutBuilder(
                builder: (context, constraints) => pw.Container(
                  height: 8,
                  width: max == 0 ? 0 : (constraints?.maxWidth ?? 200) * value.abs() / max,
                  color: value < 0 ? const PdfColor.fromInt(0xFFDC2626) : brand,
                ),
              ),
            ),
          ),
          pw.SizedBox(width: 80, child: pw.Text(chart.isQuantity ? quantity(value) : money(value), style: style, textAlign: pw.TextAlign.right)),
        ]),
      ),
  ];
}

/// The graph on screen: one horizontal bar per point, longest = largest; negative values in red.
class ReportBars extends StatelessWidget {
  const ReportBars(this.chart, {super.key, this.showTitle = true});

  final ReportChart chart;
  final bool showTitle;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final max = chart.points.fold(0.0, (m, p) => p.$2.abs() > m ? p.$2.abs() : m);
    if (chart.points.isEmpty) return const Padding(padding: EdgeInsets.all(16), child: Text('Nothing to show.'));
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        if (showTitle) ...[Text(chart.title, style: theme.textTheme.titleSmall), const SizedBox(height: 8)],
        for (final (label, value) in chart.points)
          Padding(
            padding: const EdgeInsets.symmetric(vertical: 3),
            child: Row(children: [
              SizedBox(width: 110, child: Text(label, maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.bodySmall)),
              const SizedBox(width: 6),
              Expanded(
                child: Align(
                  alignment: Alignment.centerLeft,
                  child: FractionallySizedBox(
                    widthFactor: max == 0 ? 0 : (value.abs() / max).clamp(0.0, 1.0),
                    child: Container(
                      height: 14,
                      decoration: BoxDecoration(
                        color: value < 0 ? theme.colorScheme.error : theme.colorScheme.primary,
                        borderRadius: BorderRadius.circular(4),
                      ),
                    ),
                  ),
                ),
              ),
              const SizedBox(width: 6),
              SizedBox(width: 92, child: Text(chart.isQuantity ? quantity(value) : money(value), textAlign: TextAlign.right, style: theme.textTheme.bodySmall)),
            ]),
          ),
      ],
    );
  }
}
