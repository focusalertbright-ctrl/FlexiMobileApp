import 'dart:convert';
import 'dart:io';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/master_search.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/day_book_screen.dart';
import 'package:manishee/features/reports/presentation/financial_screens.dart';
import 'package:manishee/features/reports/presentation/monthly_chart.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/reports/presentation/report_grid.dart';
import 'package:manishee/features/reports/presentation/report_output.dart';

final fixture = jsonDecode(File('test/fixtures/reports_server.json').readAsStringSync()) as Map<String, dynamic>;
List<Map<String, dynamic>> rows(String key) => [for (final r in fixture[key] as List) Map<String, dynamic>.from(r as Map)];

class Reports implements ReportRepository {
  // The year the reports run in (financialYearProvider is overridden with it).
  Future<FinancialYear?> financialYear() async => FinancialYear(id: 2, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31));

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

/// The Account Master's search, recording what it was asked for.
class Customers implements CustomerRepository {
  Set<int>? types;
  List<int>? except;

  @override
  Future<List<MasterOption>> search(String query, {Set<int>? accountTypes, List<int> except = const [], int limit = 50}) async {
    types = accountTypes;
    this.except = except;
    return const [MasterOption(id: 31, name: 'Account 5')];
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  test('autofit: each column as wide as its widest text', () {
    const style = TextStyle(fontSize: 12);
    final t = ReportTable(columns: const [ReportColumn('No'), ReportColumn('Party')], rows: [
      ['1', 'A'],
      ['2', 'A much longer party name than the caption'],
    ]);
    final w = autofitWidths(t, style, style);
    expect(w[1], greaterThan(w[0] * 3), reason: 'the long name widens its column');
    expect(autofitWidth(['x' * 500], style), 360, reason: 'within reason');
    final chars = reportColumnChars(t);
    expect(chars, [4, 'A much longer party name than the caption'.length], reason: 'exports autofit too');
  });

  test('bill outstanding: bill-wise with sub totals and summary, for receivables and payables', () {
    final bills = rows('outstanding').map(OutstandingRow.fromJson).toList();
    final parties = bills.map((b) => b.accountId).toSet().length;
    final total = bills.fold(0.0, (s, b) => s + b.balance);

    final billWise = AgeingTable.build(bills, receivables: true, billWise: true);
    expect(billWise.table.rows.length, bills.length + parties, reason: 'every bill, and a sub total per party');
    expect(billWise.emphasis.length, parties);
    expect(billWise.table.rows[billWise.emphasis.first][0], 'Sub Total');
    expect(billWise.table.columns.map((c) => c.label), containsAll(['Bill No', 'Due Date', 'Customer Name', 'TCS', 'Credit Amount', 'Ageing Days']));
    expect(billWise.table.totals![7], closeTo(total, .01));
    expect(billWise.bills.whereType<OutstandingRow>().length, bills.length);

    final summary = AgeingTable.build(bills, receivables: true, billWise: false);
    expect(summary.table.rows.length, parties, reason: 'one row per party');
    expect(summary.table.columns.map((c) => c.label), isNot(contains('Bill No')));
    expect(summary.table.totals![4], closeTo(total, .01));
    final buckets = summary.table.totals!.sublist(7).fold<double>(0.0, (s, v) => s + (v as double));
    expect(buckets, closeTo(total, .05), reason: 'the age buckets add up to the balance');

    final payables = AgeingTable.build(bills, receivables: false, billWise: false);
    expect(payables.table.columns.map((c) => c.label), containsAll(['Vendor Name', 'TDS', 'Debit Amount']));
    expect(AgeingTable.title(false, false), 'Vendor Ageing Summary');
    expect(AgeingTable.title(true, true), 'Customer Billwise Ageing');
  });

  test('profit & loss: groups and their totals in bold, net profit or loss as the bold total', () {
    final pl = rows('profitandloss').map(StatementRow.fromJson).toList();
    final s = profitAndLossTable(pl);
    final profit = pl.fold(0.0, (t, r) => t + r.amount);
    expect(s.table.totals![0], profit >= 0 ? 'Net profit' : 'Net loss');
    expect(s.table.totals![1], closeTo(profit.abs(), .01));
    expect(s.emphasis, contains(0), reason: 'the first group heading is bold');
    expect([for (final i in s.emphasis) s.table.rows[i][0]], containsAll(['Total income', 'Total expenses']));
    for (final r in s.table.rows) {
      expect(r[1] is! num || (r[1] as num) >= 0, isTrue, reason: 'no minus sign: ${r[0]}');
    }
    expect(s.accounts.where((a) => a.$1 != 0).length, pl.where((r) => r.accountId != 0).length, reason: 'every account opens its ledger');
  });

  testWidgets('ledger: the accounts as the Account Master lists them', (tester) async {
    final customers = Customers();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        reportRepositoryProvider.overrideWithValue(Reports()),
        financialYearProvider.overrideWith((ref) => Reports().financialYear()),
        customerRepositoryProvider.overrideWithValue(customers),
      ],
      child: const MaterialApp(home: LedgerScreen()),
    ));
    await tester.pumpAndSettle();
    await tester.tap(find.byType(MasterField));
    await tester.pumpAndSettle();
    expect(customers.types, CustomerRepository.groupTypes.toSet());
    expect(customers.except, CustomerRepository.stockAccounts);
  });

  test('the home graph: this year\'s sales and purchases by month', () {
    final reg = rows('register').map(RegisterRow.fromJson).toList();
    final t = MonthlyTrade.of(DateTime(2026, 4, 1), reg, reg.take(3).toList());
    expect(t.months.first, DateTime(2026, 4, 1));
    expect(t.months.last, DateTime(2027, 3, 1));
    final inYear = reg.where((r) => !r.date.isBefore(DateTime(2026, 4, 1)) && r.date.isBefore(DateTime(2027, 4, 1)));
    expect(t.totalSales, closeTo(inYear.fold(0.0, (s, r) => s + r.net), .01));
    expect(compactAmount(1250), '1.3K');
    expect(compactAmount(562975), '5.6L');
    expect(compactAmount(25000000), '2.5Cr');
  });

  test('the home graph: POS bills add to the sales; credit notes come off them and debit notes off the purchases', () {
    final reg = rows('register').map(RegisterRow.fromJson).toList();
    final start = DateTime(2026, 4, 1);
    final plain = MonthlyTrade.of(start, reg, reg);
    final returned = reg.take(2).toList();
    final t = MonthlyTrade.of(start, reg, reg, creditNotes: returned, debitNotes: returned.take(1).toList());
    final withPos = MonthlyTrade.of(start, reg, reg, posBills: returned);
    double inYear(Iterable<RegisterRow> rows) =>
        rows.where((r) => !r.date.isBefore(start) && r.date.isBefore(DateTime(2027, 4, 1))).fold(0.0, (s, r) => s + r.net);
    expect(withPos.totalSales, closeTo(plain.totalSales + inYear(returned), .01), reason: 'POS bills are sales too');
    expect(t.totalSales, closeTo(plain.totalSales - inYear(returned), .01));
    expect(t.totalPurchases, closeTo(plain.totalPurchases - inYear(returned.take(1)), .01));
  });

  testWidgets('the home graph with expenses and profit: a loss month draws below zero, together and separate', (tester) async {
    final months = [for (var i = 0; i < 12; i++) DateTime(2026, 4 + i, 1)];
    List<double> twelve(Map<int, double> m) => [for (var i = 0; i < 12; i++) m[i] ?? 0];
    await tester.pumpWidget(ProviderScope(
      overrides: [
        monthlyTradeProvider.overrideWith((ref) async =>
            MonthlyTrade(months: months, sales: twelve({0: 70800, 6: 2950}), purchases: twelve({0: 50000, 6: 900}))),
        monthlyExpensesProvider.overrideWith((ref) async => twelve({0: 22500, 6: 5200})),
        monthlyProfitProvider.overrideWith((ref) async => twelve({0: 12000, 6: -8354})),
      ],
      child: const MaterialApp(home: Scaffold(body: SingleChildScrollView(child: MonthlyTradeCard(expenses: true)))),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('monthlyProfit')), findsOneWidget);
    expect(find.textContaining('3,646'), findsOneWidget, reason: "the profit chip's year total, a loss month taken off");
    expect(find.byKey(const Key('monthlyChart')), findsOneWidget);
    await tester.tap(find.byKey(const Key('monthlySeparate')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('monthlyChart-Profit')), findsOneWidget);
    expect(find.byKey(const Key('monthlyChart-Expenses')), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  test('the home graph\'s expenses: each month\'s amounts in its place in the year, other years left out', () {
    final e = MonthlyTrade.sumIntoMonths(DateTime(2026, 4, 1), [
      (DateTime(2026, 4, 1), 22500),
      (DateTime(2026, 10, 1), 5200),
      (DateTime(2026, 10, 1), -200), // a refund credited back
      (DateTime(2027, 3, 1), 100),
      (DateTime(2026, 3, 1), 999), // the year before
      (DateTime(2027, 4, 1), 999), // the year after
    ]);
    expect(e.length, 12);
    expect(e[0], 22500);
    expect(e[6], 5000);
    expect(e[11], 100);
    expect(e.fold(0.0, (s, v) => s + v), 27600);
  });

  test('registers are named as the desktop\'s Report menu', () {
    expect(VoucherTypes.registerTitle(VoucherTypes.purchaseBill), 'Purchase Register');
    expect(VoucherTypes.registerTitle(VoucherTypes.salesReturn), 'Sales Return Register');
    expect(VoucherTypes.registerTitle(VoucherTypes.purchaseReturn), 'Purchase Return Register');
    expect(VoucherTypes.registerTitle(VoucherTypes.creditNoteFinance), 'Credit Note Register');
    expect(VoucherTypes.registerTitle(VoucherTypes.debitNoteFinance), 'Debit Note Register');
    expect(VoucherTypes.registerTitle(VoucherTypes.stockExcess), 'Stock Adjustment+ Register');
    expect(VoucherTypes.reported, containsAll([VoucherTypes.creditNoteFinance, VoucherTypes.debitNoteFinance]));
    expect(VoucherTypes.all, isNot(contains(VoucherTypes.creditNoteFinance)), reason: 'reported on, not entered');
  });
}
