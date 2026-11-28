import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/domain/voucher_report.dart';
import 'package:manishee/features/reports/presentation/voucher_report_screen.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

// The web's VoucherReportBuilderTests (tests/Manishee.Tests/Reports), case for case.

VoucherReportLine line(int hid, int seq, String no, DateTime date, int party, int product, double qty, double gross, double cgstPer, double cgst,
        double net, double roff, {int costCenter = 1}) =>
    VoucherReportLine(
      headerId: hid,
      lineId: hid * 10 + seq,
      sequence: seq,
      number: no,
      date: date,
      status: 0,
      isFirst: seq == 1,
      debit: (party, 'Party$party'),
      credit: (9, 'Sales'),
      product: (product, 'Item$product'),
      costCenter: (costCenter, 'CC$costCenter'),
      warehouse: (1, 'Main'),
      values: {'fqty': qty, 'fgross': gross, 'fcgstper': cgstPer, 'fcgstval': cgst, 'fscreenvalue16': net, 'fscreenper16': net, 'fscreenvalue15': roff},
    );

VoucherReportColumn col(int index, String name, String label, [String type = 'Double']) => VoucherReportColumn(index, name, label, index, true, true, type, null);

final columns = [
  col(1, 'Date', 'Date', 'String'), col(2, 'InvoiceNo', 'Invoice No', 'String'), col(3, 'fdebitacc1', 'Customer', 'Int32'),
  col(4, 'fqty', 'Quantity'), col(5, 'fgross', 'Gross'), col(6, 'fcgstper', 'CGST'), col(7, 'fcgstval', 'CGST Value'),
  col(8, 'fscreenvalue15', 'Roff'), col(9, 'fscreenper16', 'Net Amount'),
];

// Two invoices: ST/2 with two lines (net 1,180 incl. -0.2 round-off), ST/10 with one line.
final lines = [
  line(1, 1, 'ST/2', DateTime(2026, 4, 5), 7, 100, 2, 600, 9, 54, 1180, -0.2),
  line(1, 2, 'ST/2', DateTime(2026, 4, 5), 7, 101, 1, 400, 9, 36, 1180, -0.2),
  line(2, 1, 'ST/10', DateTime(2026, 5, 1), 8, 100, 5, 1000, 6, 60, 1060, 0),
];

double lineNet(VoucherReportLine l) => l['fgross'] + 2 * l['fcgstval'];

List<String> texts(VoucherReportRow row) => [for (final c in row.cells) c.text];

VoucherReportResult build(VoucherReportMode mode, [List<VoucherReportLine>? ls, List<VoucherReportColumn>? cols]) =>
    VoucherReportBuilder.build(mode, cols ?? columns, ls ?? lines, lineNet);

class FakeReports implements ReportRepository {
  final requests = <(VoucherReportMode, VoucherReportFilter, Period)>[];
  VoucherReportMode _mode = VoucherReportMode.voucher;

  // The year the reports run in (financialYearProvider is overridden with it).
  Future<FinancialYear?> financialYear() async => FinancialYear(id: 2, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31));

  @override
  Future<List<VoucherReportColumn>> voucherReportColumns(VoucherType type, VoucherReportMode mode) async {
    _mode = mode;
    return switch (mode) {
      VoucherReportMode.voucher || VoucherReportMode.detail => columns,
      VoucherReportMode.month => [col(1, 'Date', 'Month', 'String'), col(4, 'fqty', 'Quantity'), col(9, 'fscreenvalue16', 'Net Amount')],
      _ => [col(1, 'fdebitacc1', 'Account', 'Int32'), col(4, 'fqty', 'Quantity'), col(9, 'fscreenvalue16', 'Net Amount')],
    };
  }

  @override
  Future<List<VoucherReportLine>> voucherReportLines(VoucherType type, Period p, VoucherReportFilter f,
      {bool allDates = false, List<String> texts = const []}) async {
    requests.add((_mode, f, p));
    return [
      for (final l in lines)
        if ((f.debit == 0 || l.debit.$1 == f.debit) && (allDates || (!l.date.isBefore(p.from) && !l.date.isAfter(p.to)))) l,
    ];
  }

  @override
  Future<List<ReportFilterOption>> voucherReportOptions(VoucherType type, String field, Period p, VoucherReportFilter f, {bool allDates = false}) async =>
      const [ReportFilterOption(18, 'SUNDRY DEBTORS', true), ReportFilterOption(7, 'Party7', false), ReportFilterOption(8, 'Party8', false)];

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class FakeVouchers implements VoucherRepository {
  @override
  Future<VoucherSettings> settings(VoucherType type) async => VoucherSettings(values: const {}, footerInputs: const [], customFields: const [], columns: const [
        VoucherColumn(order: 1, db: 'fgross', addToNet: true),
        VoucherColumn(order: 2, db: 'fcgstval', addToNet: true),
        VoucherColumn(order: 3, db: 'fsgstval', addToNet: true),
      ]);

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  group('builder (the web\'s cases)', () {
    test('voucher-wise sums the lines and counts the net once', () {
      final r = build(VoucherReportMode.voucher);
      expect(r.rows.length, 2);
      expect(texts(r.rows[0]), ['05/04/2026', 'ST/2', 'Party7', '3', '1,000.00', '9.00', '90.00', '-0.20', '1,180.00']);
      expect(r.rows[0].voucherId, 1);
      expect(r.totals[8]!.number, 2240, reason: '1,180 + 1,060, not 1,180 x 2 lines');
      expect(r.totals[4]!.number, 2000);
      expect(r.totals[5], isNull, reason: 'rates are not totalled');
    });

    test('summary views graph net value and quantity per row', () {
      final month = build(VoucherReportMode.month).chart!;
      expect(month.byPeriod, isTrue);
      expect(month.hasQuantity, isTrue);
      expect([for (final p in month.points) p.label], ['April-2026', 'May-2026']);
      expect([for (final p in month.points) p.value], [1180, 1060]);
      expect([for (final p in month.points) p.quantity], [3, 5]);

      final product = build(VoucherReportMode.product).chart!;
      expect(product.byPeriod, isFalse);
      expect([for (final p in product.points) p.label], ['Item100', 'Item101']);
      expect([for (final p in product.points) p.value], [708 + 1120, 472]);

      expect(build(VoucherReportMode.voucher).chart, isNull);
    });

    test('bars by master are largest first with the rest as others', () {
      final points = [for (var i = 1; i <= 20; i++) VoucherReportChartPoint('P$i', i * 10, i.toDouble())];
      final bars = VoucherReportChart(points, byPeriod: false, hasQuantity: true).bars(quantity: true);
      expect(bars.length, VoucherReportChart.top + 1);
      expect(bars.first, ('P20', 20.0));
      expect(bars.last, ('Others (5)', 15.0));
      final periods = VoucherReportChart(points, byPeriod: true, hasQuantity: true).bars();
      expect([for (final b in periods) b.$1], [for (final p in points) p.label]);
    });

    test('voucher numbers sort naturally', () {
      final r = build(VoucherReportMode.voucher, lines.reversed.toList());
      expect([for (final x in r.rows) x.cells[1].text], ['ST/2', 'ST/10']);
    });

    test('detail rows carry their own net and the round-off on the first line', () {
      final r = build(VoucherReportMode.detail);
      expect(r.rows.length, 3);
      expect(r.rows[0].cells[8].text, '708.00');
      expect(r.rows[0].cells[7].text, '-0.20');
      expect(r.rows[1].cells[7].text, '');
    });

    test('month rows use the desktop label and sum each voucher once', () {
      final r = build(VoucherReportMode.month);
      expect([for (final x in r.rows) x.cells[0].text], ['April-2026', 'May-2026']);
      expect(r.rows[0].cells[8].number, 1180);
      expect(r.rows[0].cells[2].text, 'Party7');
      final both = build(VoucherReportMode.year).rows.single;
      expect(both.cells[1].text, '');
      expect(both.cells[2].text, '');
    });

    test('party rows are by name and mixed rates are left blank', () {
      final r = build(VoucherReportMode.party, [...lines, line(3, 1, 'ST/11', DateTime(2026, 5, 2), 7, 102, 1, 100, 6, 6, 112, 0)]);
      expect([for (final x in r.rows) x.cells[2].text], ['Party7', 'Party8']);
      expect(r.rows[0].cells[5].text, '');
      expect(r.rows[0].cells[8].number, 1292);
    });

    test('product rows use line nets, not whole vouchers', () {
      final cols = [col(1, 'fprodid1', 'Item', 'Int32'), col(2, 'fqty', 'Quantity'), col(3, 'fscreenvalue15', 'Roff'), col(4, 'fscreenvalue16', 'Net Amount')];
      final r = build(VoucherReportMode.product, null, cols);
      expect([for (final x in r.rows) x.cells[0].text], ['Item100', 'Item101']);
      expect(r.rows[0].cells[3].number, 708 + 1120);
      expect(r.rows[0].cells[1].number, 7);
      expect(r.rows[0].cells[2].text, '');
      expect(r.rows[0].voucherId, isNull);
    });

    test('week numbers match SQL Server', () {
      expect(VoucherReportBuilder.sqlWeek(DateTime(2026, 1, 1)), 1);
      expect(VoucherReportBuilder.sqlWeek(DateTime(2026, 1, 3)), 1);
      expect(VoucherReportBuilder.sqlWeek(DateTime(2026, 1, 4)), 2);
      expect(VoucherReportBuilder.sqlWeek(DateTime(2026, 4, 5)), 15);
    });

    test('year rows are financial years from April', () {
      final r = build(VoucherReportMode.year, [...lines, line(4, 1, 'ST/1', DateTime(2026, 3, 31), 7, 100, 1, 10, 0, 0, 10, 0)]);
      expect([for (final x in r.rows) x.cells[0].text], ['2025-2026', '2026-2027']);
      expect(VoucherReportBuilder.weekLabel(2026, 4, 15), '2026-April(15week)');
    });

    test('hidden columns are left out, in settings order', () {
      final cols = [col(2, 'fgross', 'Gross'), VoucherReportColumn(1, 'Date', 'Date', 1, true, true, 'String', null),
          const VoucherReportColumn(3, 'fqty', 'Qty', 3, true, false, 'Double', null)];
      expect([for (final c in build(VoucherReportMode.voucher, null, cols).columns) c.label], ['Date', 'Gross']);
    });

    test('drill-down keys: masters, months, weeks within the month, financial years', () {
      expect([for (final x in build(VoucherReportMode.party).rows) x.group!.masterId], [7, 8]);
      final months = build(VoucherReportMode.month).rows;
      expect((months[0].group!.from, months[0].group!.to), (DateTime(2026, 4, 1), DateTime(2026, 4, 30)));
      expect((months[1].group!.from, months[1].group!.to), (DateTime(2026, 5, 1), DateTime(2026, 5, 31)));
      final weeks = build(VoucherReportMode.week).rows;
      expect((weeks[0].group!.from, weeks[0].group!.to), (DateTime(2026, 4, 5), DateTime(2026, 4, 11)));
      expect((weeks[1].group!.from, weeks[1].group!.to), (DateTime(2026, 5, 1), DateTime(2026, 5, 2)));
      final year = build(VoucherReportMode.year).rows.single;
      expect((year.group!.from, year.group!.to), (DateTime(2026, 4, 1), DateTime(2027, 3, 31)));
    });

    test('week days contain every day of that week', () {
      for (final d in [DateTime(2026, 1, 1), DateTime(2026, 1, 3), DateTime(2026, 1, 4), DateTime(2026, 4, 5), DateTime(2026, 12, 31), DateTime(2028, 2, 29)]) {
        final (from, to) = VoucherReportBuilder.sqlWeekDays(d.year, VoucherReportBuilder.sqlWeek(d));
        expect(!d.isBefore(from) && !d.isAfter(to), isTrue, reason: '$d');
        expect(VoucherReportBuilder.sqlWeek(from), VoucherReportBuilder.sqlWeek(to));
      }
    });

    test('export table and graph follow the web', () {
      final t = voucherReportTable(build(VoucherReportMode.voucher));
      expect([for (final c in t.columns) c.label], [for (final c in columns) c.label]);
      expect(t.totals!.first, 'Total');
      expect(t.totals![8], 2240);
      expect(voucherReportChart(build(VoucherReportMode.voucher), 'Voucher-wise'), isNull, reason: 'no graph voucher-wise');
      final g = voucherReportChart(build(VoucherReportMode.month), 'Month-wise')!;
      expect(g.points, [('April-2026', 1180.0), ('May-2026', 1060.0)]);
      expect(g.byQuantity.points, [('April-2026', 3.0), ('May-2026', 5.0)]);
    });

    test('server lines parse: names, numbers by column, dates of text columns', () {
      final l = VoucherReportLine.fromJson({
        'hid': 30, 'bid': 47, 'seq': 1, 'no': 'TE-26-27-0004', 'date': '2026-09-29', 'status': 0, 'first': true, 'orderNo': 'PO-1',
        'debit': [34, 'Max solutions'], 'credit': [27, 'GST Sales'], 'product': [2, 'Item'], 'costCenter': [0, ''], 'warehouse': [1, 'Main'],
        'values': {'fQty': 10, 'fgross': 45800, 'fscreenvalue16': 0}, 'texts': {'fhsncode': '7563286', 'fduedate': '2026-10-29'},
      });
      expect(l.debit, (34, 'Max solutions'));
      expect(l['fqty'], 10);
      expect(l['fdisval'], 0, reason: 'a missing number is 0');
      expect(l.has('fscreenvalue16'), isTrue, reason: 'a footer net of 0 is still the footer net');
      expect(l.text('fduedate'), '29/10/2026');
    });
  });

  group('screen', () {
    Widget app(FakeReports reports, [Widget? screen]) => ProviderScope(
          overrides: [
            reportRepositoryProvider.overrideWithValue(reports),
            financialYearProvider.overrideWith((ref) => reports.financialYear()),
            voucherRepositoryProvider.overrideWithValue(FakeVouchers()),
          ],
          child: MaterialApp(home: screen ?? const VoucherReportScreen()),
        );

    void bigScreen(WidgetTester tester) {
      tester.view.physicalSize = const Size(1080, 2400);
      tester.view.devicePixelRatio = 2.5;
      addTearDown(tester.view.reset);
    }

    testWidgets('voucher-wise: the settings columns, rows and totals; no graph button', (tester) async {
      bigScreen(tester);
      await tester.pumpWidget(app(FakeReports(), VoucherReportScreen(period: Period(DateTime(2026, 4, 1), DateTime(2026, 5, 31)))));
      await tester.pumpAndSettle();
      expect(find.text('Net Amount'), findsOneWidget);
      expect(find.text('ST/2'), findsOneWidget);
      expect(find.text('ST/10'), findsOneWidget);
      expect(find.descendant(of: find.byKey(const Key('reportGridTotals')), matching: find.text('2,240.00')), findsOneWidget);
      expect(find.byKey(const Key('reportGraph')), findsNothing, reason: 'voucher-wise has no graph, as on the web');
      expect(find.byKey(const Key('filter-debit')), findsOneWidget);
      expect(find.text('Customer: (all)'), findsOneWidget);
      expect(find.text('Product: (all)'), findsOneWidget);
    });

    testWidgets('month-wise: graph by value and quantity; a month drills to its vouchers', (tester) async {
      bigScreen(tester);
      final reports = FakeReports();
      await tester.pumpWidget(
          app(reports, VoucherReportScreen(mode: VoucherReportMode.month, period: Period(DateTime(2026, 4, 1), DateTime(2026, 5, 31)))));
      await tester.pumpAndSettle();
      expect(find.text('April-2026'), findsOneWidget);
      await tester.tap(find.byKey(const Key('reportGraph')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('reportChart')), findsOneWidget);
      expect(find.byKey(const Key('chartMeasure')), findsOneWidget);
      expect(find.byKey(const Key('chartExport')), findsOneWidget);
      await tester.tap(find.descendant(of: find.byKey(const Key('chartMeasure')), matching: find.text('Quantity')));
      await tester.pumpAndSettle();
      expect(find.text('Month-wise (quantity)'), findsOneWidget);

      await tester.tap(find.byKey(const Key('reportRow-0')));
      await tester.pumpAndSettle();
      final last = reports.requests.last;
      expect(last.$1, VoucherReportMode.voucher);
      expect((last.$3.from, last.$3.to), (DateTime(2026, 4, 1), DateTime(2026, 4, 30)));
      expect(find.text('ST/2'), findsOneWidget);
      expect(find.text('ST/10'), findsNothing);
    });

    testWidgets('a party filter from the choices; a party row drills to it month-wise', (tester) async {
      bigScreen(tester);
      final reports = FakeReports();
      await tester.pumpWidget(
          app(reports, VoucherReportScreen(mode: VoucherReportMode.party, period: Period(DateTime(2026, 4, 1), DateTime(2026, 5, 31)))));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('filter-debit')));
      await tester.pumpAndSettle();
      expect(find.text('SUNDRY DEBTORS (group)'), findsOneWidget);
      await tester.tap(find.byKey(const Key('option-8')));
      await tester.pumpAndSettle();
      expect(reports.requests.last.$2.debit, 8);
      expect(find.text('Customer: Party8'), findsOneWidget);

      await tester.tap(find.byKey(const Key('reportRow-0')));
      await tester.pumpAndSettle();
      expect(reports.requests.last.$1, VoucherReportMode.month);
      expect(reports.requests.last.$2.debit, 8);
      expect(find.text('May-2026'), findsOneWidget);
    });
  });
}
