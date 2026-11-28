import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/sales_analysis_screen.dart';

SalesAnalysisRow row(int id, String name, {double qty = 0, double value = 0, double cost = 0, double retQty = 0, double retValue = 0, String group = ''}) =>
    SalesAnalysisRow.fromJson({
      'fprodid': id, 'productname': name, 'productcode': 'P$id', 'unit': 'Nos', 'groupid': 1, 'groupname': group,
      'sold_qty': qty, 'sold_value': value, 'sold_amount': value * 1.18, 'return_qty': retQty, 'return_value': retValue,
      'return_amount': retValue * 1.18, 'cost': cost, 'bills': 2, 'customers': 1, 'first_sale': '2026-04-02', 'last_sale': '2026-10-01',
    });

void main() {
  final rows = [
    row(1, 'Rice', qty: 100, value: 5000, cost: 4000, group: 'Grocery'),
    row(2, 'Pen', qty: 500, value: 2500, cost: 1000, group: 'Stationery'),
    row(3, 'Soap', qty: 40, value: 2000, cost: 1900, retQty: 10, retValue: 500, group: 'Grocery'),
    row(4, 'Gum', qty: 5, value: 100, cost: 50),
  ];

  test('Service / Asset products: out of top and least selling, kept in profit, group and detail', () {
    expect([for (final v in SalesAnalysisView.values) if (salesAnalysisSkipsStockFree(v)) v],
        [SalesAnalysisView.value, SalesAnalysisView.quantity, SalesAnalysisView.slow]);
    final service = row(9, 'Installation', qty: 1, value: 9000)..stockFree = true;
    expect(service.stockFree, isTrue);
    expect(rows.any((r) => r.stockFree), isFalse);
  });

  test('net figures take off the returns', () {
    final soap = rows[2];
    expect(soap.netQty, 30);
    expect(soap.netValue, 1500);
    expect(soap.profit, -400);
    expect(soap.averageRate, 50);
    expect(rows[0].margin, 20);
  });

  test('each view ranks the products its own way', () {
    List<String> names(SalesAnalysisView v) => [for (final r in salesAnalysisOrder(v, rows)) r.product];
    expect(names(SalesAnalysisView.value), ['Rice', 'Pen', 'Soap', 'Gum']);
    expect(names(SalesAnalysisView.quantity), ['Pen', 'Rice', 'Soap', 'Gum']);
    expect(names(SalesAnalysisView.profit), ['Pen', 'Rice', 'Gum', 'Soap']);
    expect(names(SalesAnalysisView.slow), ['Gum', 'Soap', 'Pen', 'Rice']);
  });

  test('ABC: the first 70% of the value is A, the next 20% B, the rest C', () {
    // Total 9100: Rice starts at 0% (A), Pen at 54.9% (A), Soap at 82.4% (B), Gum at 98.9% (C).
    expect(salesAbcClasses(rows), {1: 'A', 2: 'A', 3: 'B', 4: 'C'});
  });

  test('group view sums the products, those without a group together', () {
    final groups = salesGroups(rows);
    expect([for (final g in groups) g.name], ['Grocery', 'Stationery', '(no group)']);
    expect(groups.first.products, 2);
    expect(groups.first.netValue, 6500);
    final t = salesAnalysisTable(SalesAnalysisView.group, rows);
    expect(t.rows.length, 3);
    expect(t.totals![4], 9100);
  });

  test('value view: share and cumulative share of the sales', () {
    final t = salesAnalysisTable(SalesAnalysisView.value, rows);
    expect(t.rows.first[1], 'Rice');
    expect((t.rows.first[5] as double).toStringAsFixed(2), '54.95');
    expect((t.rows.last[6] as double).round(), 100);
    expect(t.rows.last[7], 'C');
    for (final v in SalesAnalysisView.values) {
      final table = salesAnalysisTable(v, rows);
      expect(table.columns.map((c) => c.label), isNot(contains('Product Code')), reason: v.label);
      for (final r in table.rows) {
        expect(r.length, table.columns.length, reason: v.label);
      }
      expect(table.totals!.length, table.columns.length, reason: v.label);
    }
  });

  test('graphs: by value with quantity, by quantity, least selling first', () {
    final value = salesAnalysisChart(SalesAnalysisView.value, rows)!;
    expect(value.points.first, ('Rice', 5000.0));
    expect(value.quantityPoints!.first, ('Pen', 500.0));
    final qty = salesAnalysisChart(SalesAnalysisView.quantity, rows)!;
    expect(qty.isQuantity, isTrue);
    expect(qty.points.first, ('Pen', 500.0));
    expect(salesAnalysisChart(SalesAnalysisView.slow, rows)!.points.first, ('Gum', 100.0));
    expect(salesAnalysisChart(SalesAnalysisView.value, const []), isNull);
  });
}
