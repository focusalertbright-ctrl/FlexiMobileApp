import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/domain/voucher_report.dart';
import 'package:manishee/features/reports/presentation/financial_screens.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

import 'pos_screen_test.dart' show Vouchers;

StatementRow row(String section, int id, String name, double amount) =>
    StatementRow.fromJson({'section': section, 'faccid': id, 'accountname': name, 'amount': amount});

/// Profit & Loss as the server answers: with the stock unless asked without.
class Reports implements ReportRepository {
  final asked = <bool>[];

  @override
  Future<List<StatementRow>> profitAndLoss(Period p, {bool withStock = true}) async {
    asked.add(withStock);
    return [
      row('SALES ACCOUNT', 30, 'GST Sales', 10000),
      row('PURCHASE ACCOUNT', 31, 'GST Purchase', -6000),
      if (withStock) ...[row('Opening Stock', 0, 'Opening Stock (inventory)', -2000), row('Closing Stock', 0, 'Closing Stock (inventory)', 3000)],
    ];
  }

  @override
  Future<List<OutstandingRow>> outstanding({required bool receivables, required int partyOrGroup, required Period p}) async => const [];

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Future<void> open(WidgetTester tester, Widget screen, Reports reports, {double width = 1080}) async {
  tester.view.physicalSize = Size(width, 2412);
  tester.view.devicePixelRatio = 2.75;
  addTearDown(tester.view.reset);
  await tester.pumpWidget(ProviderScope(
    overrides: [
      reportRepositoryProvider.overrideWithValue(reports),
      voucherRepositoryProvider.overrideWithValue(Vouchers()),
      accessProvider.overrideWith((ref) async => Access.everything),
      financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
    ],
    child: MaterialApp(home: screen),
  ));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets("Profit & Loss: ticked, no opening or closing stock", (tester) async {
    final reports = Reports();
    await open(tester, const ProfitAndLossScreen(), reports);
    expect(find.textContaining('Opening Stock (inventory)', skipOffstage: false), findsOneWidget);
    expect(find.text('5,000.00'), findsWidgets, reason: 'profit 10,000 − 6,000 − 2,000 + 3,000');

    await tester.tap(find.byKey(const Key('plNoStock')));
    await tester.pumpAndSettle();
    expect(reports.asked.last, isFalse);
    expect(find.textContaining('Opening Stock (inventory)', skipOffstage: false), findsNothing);
    expect(find.textContaining('Closing Stock (inventory)', skipOffstage: false), findsNothing);
    expect(find.text('4,000.00'), findsWidgets, reason: 'profit 10,000 − 6,000');
    expect(tester.takeException(), isNull);
  });

  test('stock lines: the inventory values and the Opening / Closing Stock accounts', () {
    expect(ReportRepository.isStockRow(row('Opening Stock', 0, 'Opening Stock (inventory)', -1)), isTrue);
    expect(ReportRepository.isStockRow(row('TRADING', 21, 'Opening Stock', -1)), isTrue);
    expect(ReportRepository.isStockRow(row('TRADING', 22, 'Closing Stock', 1)), isTrue);
    expect(ReportRepository.isStockRow(row('SALES ACCOUNT', 30, 'GST Sales', 1)), isFalse);
  });

  test('Estimation and Delivery Note reports: no Sales A/c view', () {
    expect(VoucherReportModes.forType(VoucherTypes.estimation), isNot(contains(VoucherReportMode.account)));
    expect(VoucherReportModes.forType(VoucherTypes.deliveryNote), isNot(contains(VoucherReportMode.account)));
    expect(VoucherTypes.deliveryNote.accountHiddenInReports, isTrue);
    expect(VoucherReportModes.forType(VoucherTypes.salesInvoice), contains(VoucherReportMode.account));
    expect(VoucherTypes.estimation.accountHiddenInReports, isTrue);
  });

  test("Estimation's and Delivery Note's report columns: no Sales A/c; a Sales Invoice keeps its account", () {
    const columns = [
      VoucherReportColumn(1, 'Date', 'Date', 1, false, true, 'String', null),
      VoucherReportColumn(2, 'InvoiceNo', 'Estimation NO', 2, false, true, 'String', null),
      VoucherReportColumn(3, 'fdebitacc1', 'Customer', 3, false, true, 'Int32', null),
      VoucherReportColumn(4, 'fcreditacc1', 'Sales A/c', 4, false, true, 'Int32', null),
      VoucherReportColumn(5, 'fgross', 'Gross', 5, true, true, 'Double', null),
    ];
    for (final t in [VoucherTypes.estimation, VoucherTypes.deliveryNote]) {
      final shown = ReportRepository.shownReportColumns(t, columns);
      expect(shown.map((c) => c.label), ['Date', 'Estimation NO', 'Customer', 'Gross'], reason: t.title);
    }
    expect(ReportRepository.shownReportColumns(VoucherTypes.salesInvoice, columns).map((c) => c.label), contains('Sales A/c'));
  });

  testWidgets('Outstanding: Receivables / Payables and Bill-wise / Summary each full width on a narrow phone', (tester) async {
    await open(tester, const OutstandingScreen(), Reports(), width: 990); // 360 wide
    expect(tester.takeException(), isNull);
    final side = tester.getRect(find.byKey(const Key('ageingSide'))), view = tester.getRect(find.byKey(const Key('ageingView')));
    expect(side.width, greaterThan(300));
    expect(view.width, side.width);
    expect(view.top, greaterThan(side.bottom));
    for (final label in ['Receivables', 'Payables', 'Bill-wise', 'Summary']) {
      expect(find.text(label), findsOneWidget);
    }
  });

  test('Profit & Loss is a tree: sub groups with their totals, each level indented', () {
    final t = profitAndLossTable([
      row('INDIRECT EXPENSES', 40, 'Bank charges', -100),
      row('INDIRECT EXPENSES', 41, 'Shop rent', -5000).withPath(['Office Expenses', 'Rent']),
      row('INDIRECT EXPENSES', 42, 'Godown rent', -2000).withPath(['Office Expenses', 'Rent']),
      row('INDIRECT EXPENSES', 43, 'Tea', -300).withPath(['Office Expenses']),
    ]);
    expect([for (final r in t.table.rows) (r[0], r[1])], [
      ('INDIRECT EXPENSES', 7400.0),
      ('    Bank charges', 100.0),
      ('    Office Expenses', 7300.0),
      ('        Tea', 300.0),
      ('        Rent', 7000.0),
      ('            Shop rent', 5000.0),
      ('            Godown rent', 2000.0),
      ('Total income', 0.0),
      ('Total expenses', 7400.0),
    ]);
    expect(t.emphasis, {0, 2, 4, 7, 8});
    expect(t.accounts[5], (41, 'Shop rent'));
  });

  test('the sub groups of an account, up to its primary group', () {
    // 1 primary (INDIRECT EXPENSES), 2 Office Expenses under it, 3 Rent under 2.
    final parent = {1: -1, 2: 1, 3: 2}, name = {1: 'INDIRECT EXPENSES', 2: 'Office Expenses', 3: 'Rent'};
    expect(ReportRepository.subGroupPath(3, parent, name), ['Office Expenses', 'Rent']);
    expect(ReportRepository.subGroupPath(1, parent, name), isEmpty);
    expect(ReportRepository.subGroupPath(null, parent, name), isEmpty);
    expect(ReportRepository.subGroupPath(5, {5: 6, 6: 5}, {5: 'A', 6: 'B'}), isA<List<String>>()); // a loop ends
  });
}
