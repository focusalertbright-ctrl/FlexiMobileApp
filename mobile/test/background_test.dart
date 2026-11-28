import 'dart:isolate';

import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/background.dart';
import 'package:manishee/features/reports/domain/voucher_report.dart';
import 'package:manishee/features/reports/presentation/report_output.dart';
import 'package:manishee/features/reports/presentation/voucher_report_screen.dart';

import 'voucher_report_test.dart' show columns, line;

// Work that grows with the data runs off the screen's isolate: these push enough rows through the real background
// path to prove what is sent can cross to the other isolate, and that the results are the same as here.

void main() {
  test('small work runs here; big work on another isolate', () async {
    final here = Isolate.current.debugName;
    expect(await inBackground(() => Isolate.current.debugName, size: 10), here);
    expect(await inBackground(() => Isolate.current.debugName, size: 5000), isNot(here));
  });

  test('a year of voucher lines is grouped in the background, as it is here', () async {
    final year = [
      for (var i = 0; i < 1500; i++)
        line(i + 1, 1, 'ST/${i + 1}', DateTime(2026, 4 + i % 12 > 12 ? 4 : 4 + i % 9, 1 + i % 28), 7 + i % 5, 100 + i % 7, 1 + i % 3, 100.0 + i, 9,
            9 + i * .09, 118.0 + i, 0),
    ];
    for (final mode in [VoucherReportMode.voucher, VoucherReportMode.month, VoucherReportMode.party, VoucherReportMode.product]) {
      final background = await buildVoucherReport(mode, columns, year, const []);
      final here = VoucherReportBuilder.build(mode, columns, year, (l) => l['fgross']);
      expect([for (final r in background.rows) for (final c in r.cells) c.text], [for (final r in here.rows) for (final c in r.cells) c.text],
          reason: '$mode: the same rows');
      expect([for (final c in background.totals) c?.text], [for (final c in here.totals) c?.text], reason: '$mode: the same totals');
    }
  });

  test('a big report exports to Excel, CSV and PDF in the background', () async {
    const heading = ReportHeading(company: 'MK Solutions', title: 'Sales Register', period: '01/04/2026 to 31/03/2027');
    final table = ReportTable(
      columns: const [ReportColumn('Date'), ReportColumn('Party', flex: 3), ReportColumn('Net', numeric: true)],
      rows: [for (var i = 0; i < 2000; i++) [DateTime(2026, 4, 1).add(Duration(days: i % 365)), 'Customer ${i % 40}', 1000.0 + i]],
      totals: const [null, 'Total', 2001000.0],
    );
    final xlsx = await reportXlsxInBackground(heading, table);
    expect(String.fromCharCodes(xlsx.take(2)), 'PK', reason: 'an Excel file is a zip');
    final csv = await reportCsvInBackground(heading, table);
    expect(csv, reportCsv(heading, table), reason: 'the same file as made here');
    final pdf = await reportPdf(heading, table);
    expect(String.fromCharCodes(pdf.take(5)), '%PDF-');
    expect(RegExp(r'/Type\s*/Page\b').allMatches(String.fromCharCodes(pdf)).length, greaterThan(10), reason: 'many pages');
  });
}
