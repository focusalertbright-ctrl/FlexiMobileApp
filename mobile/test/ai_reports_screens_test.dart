import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/menu_catalog.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/ai_reports.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/ai_reports_screens.dart';

/// A shop with a year and a half of sales, a few expenses, customers, vouchers and stock.
class Reports implements ReportRepository {
  @override
  Future<List<AiDay>> aiDaily(Period p) async => [
        for (var d = p.from, i = 0; !d.isAfter(p.to); d = DateTime(d.year, d.month, d.day + 1), i++)
          AiDay(d, sales: 2000 + (i % 7) * 300 + i * 2, bills: 4, expenses: 150, payments: 1500, receipts: 1800),
      ];

  @override
  Future<AiBalances> aiBalances(DateTime asOn) async => const AiBalances(receivables: 80000, payables: 40000, cash: 25000, bank: 90000, debtors: 6);

  @override
  Future<List<(DateTime, double)>> monthlyProfit(Period p) async => [for (var m = 0; m < 12; m++) (DateTime(p.from.year, p.from.month + m), 9000.0)];

  @override
  Future<List<AiExpenseMonth>> aiExpenses(Period p) async => [
        for (var m = DateTime(p.from.year, p.from.month); !m.isAfter(p.to); m = DateTime(m.year, m.month + 1)) ...[
          AiExpenseMonth(1, 'Rent', m, 8000, group: 'Indirect Expenses'),
          AiExpenseMonth(2, 'Electricity', m, m.month == 6 ? 9000 : 1500, group: 'Indirect Expenses'),
        ],
      ];

  @override
  Future<List<AiVoucher>> aiVouchers(Period p) async => [
        for (var i = 0; i < 30; i++)
          AiVoucher(id: i + 1, type: 3000, typeName: 'Sales Invoice', number: '${i + 1}', date: p.from.add(Duration(days: i)), amount: 1000 + i * 5.0,
              partyId: i % 3 + 1, party: 'Customer ${i % 3 + 1}', created: p.from.add(Duration(days: i, hours: 11)), createdBy: 'Owner'),
        AiVoucher(id: 99, type: 3000, typeName: 'Sales Invoice', number: '99', date: p.from, amount: 95000, partyId: 4, party: 'Big buyer',
            created: p.from.add(const Duration(hours: 23, minutes: 40)), belowCostLines: 1, belowCost: 900),
        AiVoucher(id: 100, type: 3000, typeName: 'Sales Invoice', number: '100', date: p.from, amount: 5000, partyId: 2, party: 'Customer 2', deleted: true),
      ];

  @override
  Future<List<AiCustomer>> aiCustomers(Period p) async => [
        AiCustomer(id: 1, name: 'Regular', mobile: '9000000001', bills: 8, sales: 50000, firstBill: p.from, lastBill: p.from.add(const Duration(days: 60)),
            lastBillEver: p.from.add(const Duration(days: 60)), balance: 12000),
        AiCustomer(id: 2, name: 'Top', bills: 30, sales: 300000, firstBill: p.from, lastBill: p.to, lastBillEver: p.to, lastPaid: p.to),
        AiCustomer(id: 3, name: 'New', bills: 1, sales: 900, firstBill: p.to, lastBill: p.to, lastBillEver: p.to),
      ];

  @override
  Future<List<StockRow>> stockSummary(Period p, {int product = 0, int warehouse = 0}) async => [
        StockRow.fromJson({'fprodid': 1, 'productname': 'Rice', 'unit': 'Kg', 'balance_qty': 4, 'balance_value': 200}),
        StockRow.fromJson({'fprodid': 2, 'productname': 'Old soap', 'unit': 'Nos', 'balance_qty': 40, 'balance_value': 1200}),
      ];

  @override
  Future<List<SalesAnalysisRow>> salesAnalysis(Period p, {int product = 0}) async => [
        SalesAnalysisRow.fromJson({'fprodid': 1, 'productname': 'Rice', 'unit': 'Kg', 'sold_qty': 300, 'sold_value': 15000, 'bills': 40, 'last_sale': p.to.toIso8601String()}),
      ];

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  test('AI Reports is a section of the Reports menu with its six reports', () {
    final s = reportSections.firstWhere((s) => s.title == 'AI Reports');
    expect([for (final i in s.items) i.title], [
      'Sales Forecasting',
      'Business Health',
      'Expense Analysis',
      'Abnormal Transactions',
      'Customer Insights',
      'Smart Stock Reorder',
    ]);
  });

  for (final (name, screen) in [
    ('Sales Forecasting', const SalesForecastScreen()),
    ('Business Health', const BusinessHealthScreen()),
    ('Expense Analysis', const ExpenseAnalysisScreen()),
    ('Abnormal Transactions', const AbnormalTransactionsScreen()),
    ('Customer Insights', const CustomerInsightsScreen()),
    ('Smart Stock Reorder', const StockReorderScreen()),
  ]) {
    testWidgets('$name shows its insights and details', (tester) async {
      tester.view.physicalSize = const Size(1080, 2400);
      tester.view.devicePixelRatio = 2.75;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(ProviderScope(
        overrides: [
          reportRepositoryProvider.overrideWithValue(Reports()),
          financialYearProvider.overrideWith((ref) async => FinancialYear(id: 2, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
        ],
        child: MaterialApp(home: screen),
      ));
      await tester.pumpAndSettle();
      expect(find.text(name), findsOneWidget);
      expect(find.byType(AiInsightCard), findsWidgets);
      await tester.tap(find.text('Details'));
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
    });
  }
}
