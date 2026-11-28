import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/domain/ai_reports.dart';
import 'package:manishee/features/reports/domain/report_models.dart';

/// Daily sales from [from] to [to]: [perDay] a day, growing [growth] a day.
List<AiDay> days(DateTime from, DateTime to, double perDay, {double growth = 0, double expenses = 0, double payments = 0}) => [
      for (var d = from, i = 0; !d.isAfter(to); d = DateTime(d.year, d.month, d.day + 1), i++)
        AiDay(d, sales: perDay + growth * i, bills: 1, expenses: expenses, payments: payments),
    ];

AiVoucher v(int id, int type, DateTime date, double amount, {int party = 0, double cash = 0, DateTime? created, bool deleted = false}) =>
    AiVoucher(id: id, type: type, date: date, amount: amount, partyId: party, party: party == 0 ? '' : 'Party $party', cash: cash,
        created: created, deleted: deleted, number: '$id', typeName: 'Type $type');

void main() {
  test('linear fit finds the line', () {
    final (a, b) = linearFit([1, 3, 5, 7]);
    expect(a, closeTo(1, 1e-9));
    expect(b, closeTo(2, 1e-9));
  });

  group('Sales Forecasting', () {
    test('steady sales forecast about the same each month', () {
      final asOn = DateTime(2026, 10, 31);
      final f = salesForecast(days(DateTime(2025, 11, 1), asOn, 1000), asOn);
      expect(f.current, isNull, reason: 'October is complete on the 31st');
      final next = f.future.first;
      expect(next.month, DateTime(2026, 11));
      expect(next.forecast!, closeTo(30000, 1500));
      expect(f.future.length, 3);
      expect(f.monthlyTrend.abs(), lessThan(2));
    });

    test('growing sales forecast above the last month, with a trend', () {
      final asOn = DateTime(2026, 9, 30);
      final f = salesForecast(days(DateTime(2026, 1, 1), asOn, 500, growth: 5), asOn);
      final last = f.history.last.actual!;
      expect(f.future.first.forecast!, greaterThan(last));
      expect(f.monthlyTrend, greaterThan(2));
      expect(f.insights.any((i) => i.title == 'Sales are growing'), isTrue);
    });

    test('the month in progress is projected past what is sold so far', () {
      final asOn = DateTime(2026, 11, 15);
      final f = salesForecast(days(DateTime(2026, 5, 1), asOn, 1000), asOn);
      final cur = f.current!;
      expect(cur.actual, closeTo(15000, .01));
      expect(cur.forecast!, closeTo(30000, 2500));
      expect(f.future.first.month, DateTime(2026, 12));
    });

    test('no sales: no forecast, says so', () {
      final f = salesForecast(const [], DateTime(2026, 11, 15));
      expect(f.future, isEmpty);
      expect(f.insights.single.title, 'Not enough sales yet');
    });
  });

  group('Business Health', () {
    test('a profitable business with cash and few dues scores well', () {
      final asOn = DateTime(2026, 11, 15);
      final d = days(DateTime(2025, 8, 1), asOn, 10000, growth: 5, expenses: 500, payments: 6000);
      final profit = [for (var m = 0; m < 12; m++) (DateTime(2025, 12 + m), 40000.0)];
      final h = businessHealth(d, profit, const AiBalances(receivables: 100000, payables: 50000, cash: 200000, bank: 300000, debtors: 5), asOn);
      expect(h.indicators.length, 6);
      expect(h.score, greaterThan(70));
      expect(h.status, anyOf('Good', 'Excellent'));
    });

    test('losses, slow collections and no cash score low', () {
      final asOn = DateTime(2026, 11, 15);
      final d = days(DateTime(2025, 8, 1), asOn, 10000, growth: -10, expenses: 4000, payments: 12000);
      final profit = [for (var m = 0; m < 12; m++) (DateTime(2025, 12 + m), -20000.0)];
      final h = businessHealth(d, profit, const AiBalances(receivables: 900000, payables: 800000, cash: 1000), asOn);
      expect(h.score, lessThan(40));
      expect(h.insights.where((i) => i.title.startsWith('Needs attention')), isNotEmpty);
    });
  });

  test('Expense Analysis: totals, change, rising and new heads, unusual month', () {
    final p = Period(DateTime(2026, 4, 1), DateTime(2026, 9, 30));
    final rows = [
      for (var m = 4; m <= 9; m++) AiExpenseMonth(1, 'Rent', DateTime(2026, m), 10000),
      for (var m = 4; m <= 9; m++) AiExpenseMonth(2, 'Electricity', DateTime(2026, m), m == 7 ? 20000 : 2000),
      AiExpenseMonth(3, 'Advertising', DateTime(2026, 8), 5000),
    ];
    final before = [AiExpenseMonth(1, 'Rent', DateTime(2025, 12), 60000), AiExpenseMonth(2, 'Electricity', DateTime(2025, 12), 10000)];
    final e = expenseAnalysis(rows, before, 500000, p);
    expect(e.total, 60000 + 30000 + 5000);
    expect(e.previous, 70000);
    expect(e.accounts.first.account, 'Rent');
    final power = e.accounts.firstWhere((a) => a.account == 'Electricity');
    expect(power.spike?.$1, DateTime(2026, 7));
    expect(power.change, closeTo(200, .01));
    expect(e.insights.any((i) => i.title.startsWith('Electricity rose')), isTrue);
    expect(e.insights.any((i) => i.title.startsWith('New expenses: Advertising')), isTrue);
  });

  group('Abnormal Transactions', () {
    final base = DateTime(2026, 10, 1);
    final usual = [for (var i = 0; i < 20; i++) v(i + 1, 3000, base.add(Duration(days: i)), 1000 + i * 10.0, party: i % 4 + 1, created: base.add(Duration(days: i, hours: 11)))];

    test('a huge bill among usual ones is flagged high', () {
      final r = detectAnomalies([...usual, v(99, 3000, base.add(const Duration(days: 5)), 90000, party: 9, created: base.add(const Duration(days: 5, hours: 12)))]);
      final f = r.flagged.firstWhere((f) => f.voucher.id == 99);
      expect(f.flags.map((x) => x.kind), contains(AnomalyKind.largeAmount));
      expect(f.riskLabel, 'High');
      expect(r.checked, 21);
    });

    test('same party, type and amount within three days is a possible duplicate', () {
      final r = detectAnomalies([
        ...usual,
        v(50, 3701, base, 4500, party: 7, created: base.add(const Duration(hours: 10))),
        v(51, 3701, base.add(const Duration(days: 1)), 4500, party: 7, created: base.add(const Duration(days: 1, hours: 10))),
      ]);
      final f = r.flagged.firstWhere((f) => f.voucher.id == 51);
      expect(f.flags.single.kind, AnomalyKind.duplicate);
      expect(r.flagged.any((f) => f.voucher.id == 50), isFalse);
    });

    test('cash limits, back-dated, late night and deleted', () {
      final r = detectAnomalies([
        v(60, 701, base, 250000, party: 3, cash: 250000, created: base.add(const Duration(hours: 12))),
        v(61, 3701, base, 15000, party: 4, cash: 15000, created: base.add(const Duration(hours: 12))),
        v(62, 3000, base, 1000, party: 5, created: base.add(const Duration(days: 40, hours: 12))),
        v(63, 3000, base, 1000, party: 6, created: DateTime(2026, 10, 1, 23, 30)),
        v(64, 3000, base, 20000, party: 6, deleted: true),
      ]);
      Set<AnomalyKind> kinds(int id) => {for (final f in r.flagged.firstWhere((f) => f.voucher.id == id).flags) f.kind};
      expect(kinds(60), contains(AnomalyKind.cashLimit));
      expect(kinds(61), contains(AnomalyKind.cashLimit));
      expect(kinds(62), {AnomalyKind.backDated});
      expect(kinds(63), {AnomalyKind.lateNight});
      expect(kinds(64), {AnomalyKind.deleted});
      expect(r.checked, 4, reason: 'deleted vouchers are listed, not counted as checked');
    });

    test('a check most vouchers trip (old records entered later at night) is left out', () {
      final imported = [
        for (var i = 0; i < 30; i++)
          v(200 + i, 3000, base.add(Duration(days: i)), 1000 + i * 10.0, party: i % 4 + 1, created: DateTime(2026, 11, 15, 2, 17)),
        v(299, 3000, base, 90000, party: 9, created: DateTime(2026, 11, 15, 2, 17)),
      ];
      final r = detectAnomalies(imported);
      expect(r.flagged.map((f) => f.voucher.id), [299], reason: 'only the huge bill');
      expect(r.flagged.single.flags.map((f) => f.kind), [AnomalyKind.largeAmount]);
      expect(r.insights[1].title, startsWith('Not checked: saved long after its date, saved late at night'));
    });

    test('usual vouchers raise nothing', () {
      final r = detectAnomalies(usual);
      expect(r.flagged, isEmpty);
      expect(r.insights.single.title, 'Nothing unusual found');
    });
  });

  test('Customer Insights: at risk, lost, champion, slow payer', () {
    final asOn = DateTime(2026, 11, 15);
    final c = customerInsights([
      AiCustomer(id: 1, name: 'Regular gone quiet', bills: 6, sales: 60000, firstBill: DateTime(2026, 4, 1), lastBill: DateTime(2026, 8, 1),
          lastBillEver: DateTime(2026, 8, 1), lastPaid: DateTime(2026, 8, 5)),
      AiCustomer(id: 2, name: 'Top buyer', bills: 20, sales: 400000, firstBill: DateTime(2026, 4, 1), lastBill: DateTime(2026, 11, 10),
          lastBillEver: DateTime(2026, 11, 10), lastPaid: DateTime(2026, 11, 12)),
      AiCustomer(id: 3, name: 'Old one', bills: 0, lastBillEver: DateTime(2025, 12, 1), balance: 5000, lastPaid: DateTime(2025, 12, 20)),
      AiCustomer(id: 4, name: 'Newcomer', bills: 1, sales: 2000, firstBill: DateTime(2026, 11, 1), lastBill: DateTime(2026, 11, 1),
          lastBillEver: DateTime(2026, 11, 1)),
      for (var i = 5; i < 10; i++)
        AiCustomer(id: i, name: 'C$i', bills: 3, sales: 5000, firstBill: DateTime(2026, 9, 1), lastBill: DateTime(2026, 11, 1), lastBillEver: DateTime(2026, 11, 1)),
    ], asOn);
    String seg(int id) => c.customers.firstWhere((r) => r.customer.id == id).segment;
    expect(seg(1), 'At risk');
    expect(seg(2), 'Champion');
    expect(seg(3), 'Lost');
    expect(seg(4), 'New');
    expect(c.customers.firstWhere((r) => r.customer.id == 3).slowPayer, isTrue);
    expect(c.customers.first.segment, 'Champion');
    expect(c.insights.any((i) => i.title.contains('stopped buying')), isTrue);
  });

  test('Smart Stock Reorder: out of stock, reorder now, dead stock, suggested order', () {
    StockRow s(int id, String name, double qty, double value) => StockRow.fromJson(
        {'fprodid': id, 'productname': name, 'productcode': '', 'warehousename': '', 'unit': 'Nos', 'groupname': '', 'balance_qty': qty, 'balance_value': value});
    final p = Period(DateTime(2026, 9, 1), DateTime(2026, 10, 30)); // 60 days
    final r = stockReorder(
      [s(1, 'Rice', 0, 0), s(2, 'Oil', 10, 1000), s(3, 'Old stock', 50, 5000), s(4, 'Sugar', 300, 3000), s(5, 'Install', 0, 0)],
      {1: (120, DateTime(2026, 10, 29)), 2: (120, DateTime(2026, 10, 30)), 4: (60, DateTime(2026, 10, 20)), 5: (10, DateTime(2026, 10, 20))},
      p,
      stockFree: {5},
    );
    ReorderItem item(int id) => r.items.firstWhere((i) => i.productId == id);
    expect(item(1).status, 'Out of stock');
    expect(item(1).suggested, closeTo(60, 1e-9)); // 2 a day for 30 days
    expect(item(2).status, 'Reorder now'); // 5 days of stock
    expect(item(2).suggested, closeTo(50, 1e-9));
    expect(item(3).status, 'Dead stock');
    expect(item(4).status, 'Overstock'); // 300 days
    expect(r.items.any((i) => i.productId == 5), isFalse);
    expect(r.items.first.productId, 1);
  });
}
