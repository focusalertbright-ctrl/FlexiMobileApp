import 'dart:convert';
import 'dart:io';

import 'package:manishee/core/format.dart';
import 'package:manishee/core/supabase/company_scoped_db.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/day_book_screen.dart';
import 'package:manishee/features/reports/presentation/financial_screens.dart';
import 'package:manishee/features/reports/presentation/report_frame.dart';
import 'package:manishee/features/reports/presentation/report_output.dart';
import 'package:manishee/features/reports/presentation/stock_summary_screen.dart';
import 'package:archive/archive.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

const company = '11111111-1111-1111-1111-111111111111';

// What the report RPCs returned for Manishee00002, 2025-04-01 .. 2027-03-31 (names anonymised).
final fixture = jsonDecode(File('test/fixtures/reports_server.json').readAsStringSync()) as Map<String, dynamic>;

const rpcFixture = {
  'report_voucher_register': 'register',
  'report_stock_summary': 'stock',
  'report_stock_summary_for': 'stock',
  'report_day_book': 'daybook',
  'report_ledger': 'ledger',
  'report_trial_balance': 'trialbalance',
  'report_profit_and_loss': 'profitandloss',
  'report_balance_sheet': 'balancesheet',
  'report_bill_outstanding': 'outstanding',
};

final period = Period(DateTime(2025, 4, 1), DateTime(2027, 3, 31));

/// The screens' repository: the fixture rows, parsed as the real one parses them (the HTTP path is tested above; large
/// answers are decoded in an isolate, which a widget test's fake clock never runs).
class FakeReports implements ReportRepository {
  List<Map<String, dynamic>> _rows(String key) => [for (final r in fixture[key] as List) Map<String, dynamic>.from(r as Map)];

  // The year the reports run in (financialYearProvider is overridden with it).
  Future<FinancialYear?> financialYear() async => FinancialYear(id: 2, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31));
  @override
  Future<List<RegisterRow>> register(int voucherType, Period p, {int? partyId, bool suspendedOnly = false}) async =>
      _rows('register').map(RegisterRow.fromJson).toList();
  @override
  Future<List<StockRow>> stockSummary(Period p, {int product = 0, int warehouse = 0}) async => _rows('stock').map(StockRow.fromJson).toList();
  @override
  Future<List<StatementRow>> balanceSheet(DateTime asOn) async => _rows('balancesheet').map(StatementRow.fromJson).toList();
  @override
  Future<List<LedgerRow>> ledger(int accountId, Period p) async => _rows('ledger').map(LedgerRow.fromJson).toList();

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class NoVouchers implements VoucherRepository {
  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class NoCustomers implements CustomerRepository {
  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  late List<http.Request> sent;
  late ReportRepository reports;

  setUp(() {
    sent = [];
    final client = SupabaseClient(
      'https://example.supabase.co',
      'key',
      httpClient: MockClient((request) async {
        sent.add(request);
        final function = request.url.pathSegments.last;
        return http.Response(jsonEncode(fixture[rpcFixture[function]]), 200, headers: {'content-type': 'application/json'}, request: request);
      }),
    );
    reports = ReportRepository(CompanyScopedDb(client, company));
  });

  group('ReportRepository on the server\'s own answers', () {
    test('Sales Register: the RPC, its parameters and the totals', () async {
      final rows = await reports.register(3000, period, partyId: 31);
      final body = jsonDecode(sent.single.body) as Map<String, dynamic>;
      expect(sent.single.url.path, '/rest/v1/rpc/report_voucher_register');
      expect(body, {'p_company_id': company, 'p_voucher_type': 3000, 'p_from': '2025-04-01', 'p_to': '2027-03-31', 'p_suspended_only': false, 'p_party': 31});
      // As SQL Server gives them for the same vouchers (docs/migration/supabase.md).
      expect(rows.length, 45);
      expect(rows.fold(0.0, (s, r) => s + r.net), closeTo(562975, 0.005));
      expect(rows.fold(0.0, (s, r) => s + r.taxable), closeTo(490509.07, 0.005));
    });

    test('every report passes the company and parses', () async {
      final stock = await reports.stockSummary(period);
      final day = await reports.dayBook(period);
      final tb = await reports.trialBalance(period);
      final bs = await reports.balanceSheet(period.to);
      final out = await reports.outstanding(receivables: true, partyOrGroup: 18, p: period);
      final ledger = await reports.ledger(7, period);
      for (final r in sent) {
        expect((jsonDecode(r.body) as Map)['p_company_id'], company, reason: r.url.path);
      }
      expect(stock.length, 17);
      expect(day.fold(0.0, (s, r) => s + r.debit), closeTo(day.fold(0.0, (s, r) => s + r.credit), 0.005), reason: 'the day book balances');
      expect(tb.fold(0.0, (s, r) => s + r.closing), closeTo(0, 0.005), reason: 'the trial balance balances');
      double side(String name) => bs.where((r) => r.section == name).fold(0.0, (s, r) => s + r.amount);
      expect(side('Assets'), closeTo(side('Liabilities'), 0.005), reason: 'the balance sheet balances');
      expect(out.length, 34);
      expect(out.fold(0.0, (s, r) => s + r.balance), closeTo(536828.2, 0.005));
      expect(ledger.first.isOpening, isTrue);
      expect(ledger.last.balance, closeTo(ledger.first.balance + ledger.skip(1).fold(0.0, (s, r) => s + r.debit - r.credit), 0.005));
    });
  });

  group('screens', () {
    Widget app(Widget screen) => ProviderScope(
          overrides: [
            reportRepositoryProvider.overrideWithValue(FakeReports()),
            financialYearProvider.overrideWith((ref) => FakeReports().financialYear()),
            voucherRepositoryProvider.overrideWithValue(NoVouchers()),
            customerRepositoryProvider.overrideWithValue(NoCustomers()),
          ],
          child: MaterialApp(home: screen),
        );

    testWidgets('a report opens on the working financial year to date', (tester) async {
      await tester.pumpWidget(app(const StockSummaryScreen()));
      await tester.pumpAndSettle();
      expect(find.text('01/04/2026 – ${day(DateTime(DateTime.now().year, DateTime.now().month, DateTime.now().day))}'), findsOneWidget);
      expect(find.text('Financial year to date'), findsOneWidget);
      expect((tester.widget(find.byKey(const Key('summary-Products'))) as Text).data, '17');
    });

    testWidgets('the graph button shows the graph; export and print wait for the report', (tester) async {
      await tester.pumpWidget(app(const StockSummaryScreen()));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('reportChart')), findsNothing, reason: 'hidden until asked for, as on the web');
      expect(find.byKey(const Key('reportExport')), findsOneWidget);
      expect(tester.widget<IconButton>(find.byKey(const Key('reportPrint'))).onPressed, isNotNull);
      await tester.tap(find.byKey(const Key('reportGraph')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('reportChart')), findsOneWidget);
      expect(find.text('Stock value by product'), findsOneWidget);
      expect(find.byKey(const Key('chartExport')), findsOneWidget, reason: 'the graph alone: image or PDF');
    });

    testWidgets('the period bar offers the web\'s presets', (tester) async {
      tester.view.physicalSize = const Size(1080, 2400);
      tester.view.devicePixelRatio = 2.5;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(app(const StockSummaryScreen()));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('reportPeriod')));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('period-prevFy')));
      await tester.pumpAndSettle();
      expect(find.text('Previous financial year'), findsOneWidget);
      expect(find.text('01/04/2025 – 31/03/2026'), findsOneWidget);
    });

    testWidgets('Ledger asks for the account first', (tester) async {
      await tester.pumpWidget(app(const LedgerScreen()));
      await tester.pumpAndSettle();
      expect(find.text('Choose the account.'), findsOneWidget);
    });

    testWidgets('Balance Sheet: both sides agree', (tester) async {
      await tester.pumpWidget(app(const BalanceSheetScreen()));
      await tester.pumpAndSettle();
      final assets = (tester.widget(find.byKey(const Key('summary-Assets'))) as Text).data;
      final liabilities = (tester.widget(find.byKey(const Key('summary-Liabilities'))) as Text).data;
      expect(assets, liabilities);
      expect(find.textContaining('As on'), findsOneWidget);
    });
  });

  group('output', () {
    List<Map<String, dynamic>> rows(String key) => [for (final r in fixture[key] as List) Map<String, dynamic>.from(r as Map)];
    const heading = ReportHeading(company: 'Manishee', title: 'Sales Invoice Register', period: '01/04/2025 to 31/03/2027', printedBy: 'a@b.c');

    test('presets: the web\'s dates', () {
      final now = DateTime(2026, 10, 22); // a Thursday
      final fy = DateTime(2026, 4, 1);
      String p(String k) {
        final r = presetPeriod(k, now, yearStart: fy)!;
        return '${day(r.from)}-${day(r.to)}';
      }

      expect(p('month'), '01/10/2026-31/10/2026');
      expect(p('prevMonth'), '01/09/2026-30/09/2026');
      expect(p('week'), '18/10/2026-24/10/2026');
      expect(p('prevWeek'), '11/10/2026-17/10/2026');
      expect(p('today'), '22/10/2026-22/10/2026');
      expect(p('yesterday'), '21/10/2026-21/10/2026');
      expect(p('year'), '01/01/2026-31/12/2026');
      expect(p('prevYear'), '01/01/2025-31/12/2025');
      expect(p('fy'), '01/04/2026-31/03/2027');
      expect(p('prevFy'), '01/04/2025-31/03/2026');
      expect(p('quarter'), '01/10/2026-31/12/2026');
      expect(p('prevQuarter'), '01/07/2026-30/09/2026');
      expect(p('asOn'), '01/04/2026-22/10/2026');
      expect(presetPeriod('range', now), isNull);
      expect(reportPeriods.length, 14);
    });

    test('register: CSV, Excel and PDF carry every row and the totals', () async {
      final register = rows('register').map(RegisterRow.fromJson).toList();
      double sum(double Function(RegisterRow) f) => register.fold(0.0, (s, r) => s + f(r));
      final t = ReportTable(
        columns: const [
          ReportColumn('Date'), ReportColumn('No'), ReportColumn('Customer'), ReportColumn('GSTIN'), ReportColumn('Taxable', numeric: true),
          ReportColumn('CGST', numeric: true), ReportColumn('SGST', numeric: true), ReportColumn('IGST', numeric: true), ReportColumn('Cess', numeric: true),
          ReportColumn('Round off', numeric: true), ReportColumn('Net', numeric: true),
        ],
        rows: [for (final r in register) [r.date, r.number, r.party, r.gstin, r.taxable, r.cgst, r.sgst, r.igst, r.cess, r.roundOff, r.net]],
        totals: ['Total', '${register.length}', '', '', sum((r) => r.taxable), sum((r) => r.cgst), sum((r) => r.sgst), sum((r) => r.igst),
            sum((r) => r.cess), sum((r) => r.roundOff), sum((r) => r.net)],
      );
      expect(t.rows.length, register.length);
      expect(t.totals!.last, closeTo(562975, .005));

      final csv = utf8.decode(reportCsv(heading, t).skip(3).toList()).split('\r\n');
      expect(csv[0], 'Manishee');
      expect(csv[3], 'Date,No,Customer,GSTIN,Taxable,CGST,SGST,IGST,Cess,Round off,Net');
      expect(csv.length, 4 + 1 + register.length + 1 - 1, reason: 'heading, blank, columns, rows, totals');
      expect(csv.last, endsWith(',562975.00'));

      final xlsx = ZipDecoder().decodeBytes(reportXlsx(heading, t));
      final sheet = utf8.decode(xlsx.findFile('xl/worksheets/sheet1.xml')!.content as List<int>);
      expect(xlsx.findFile('xl/workbook.xml'), isNotNull);
      expect(sheet, contains('<v>562975'));
      expect('<row '.allMatches(sheet).length, 2 + 1 + register.length + 1, reason: 'heading 2, columns, rows, totals');

      final pdf = await reportPdf(heading, t, chart: ReportChart.sum('Net by party', [for (final r in register) (r.party, r.net)]));
      expect(String.fromCharCodes((await reportChartPdf(heading, ReportChart.sum('Net by party', [for (final r in register) (r.party, r.net)]))).take(5)),
          '%PDF-');
      expect(String.fromCharCodes(pdf.take(5)), '%PDF-');
    });

    test('every report builds its table and graph from the server rows', () async {
      final stock = rows('stock').map(StockRow.fromJson).toList();
      expect(stockTable(stock).rows.length, stock.length);
      expect(ReportChart.top('x', [for (final r in stock) (r.product, r.balanceValue)]).points.length, lessThanOrEqualTo(16));
      final ledger = rows('ledger').map(LedgerRow.fromJson).toList();
      expect(ledgerTable(ledger).rows.first[1], 'Opening balance');
      expect(ledgerChart(ledger).points, isNotEmpty);
      final daybook = rows('daybook').map(DayBookRow.fromJson).toList();
      final d = dayBookTable(daybook);
      expect(d.totals![4], closeTo(d.totals![5] as double, .01), reason: 'the day book balances');
      for (final t in [stockTable(stock), ledgerTable(ledger), d]) {
        expect(String.fromCharCodes((await reportPdf(heading, t)).take(5)), '%PDF-');
        expect(reportXlsx(heading, t), isNotEmpty);
      }
    });
  });
}
