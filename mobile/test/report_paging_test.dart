import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/report_graph.dart';
import 'package:manishee/features/reports/presentation/report_grid.dart';
import 'package:manishee/features/reports/presentation/report_output.dart';
import 'package:manishee/features/reports/presentation/stock_summary_screen.dart';

// What report_stock_ledger answered on the live database (one product: heading, movements, sub total).
final ledgerJson = [
  {'date': '', 'voucher': 'Prod', 'voucherno': 'P1', 'qtyreceived': 0, 'qtyrecvalue': 0, 'qtyissue': 0, 'qtyissuevalue': 0, 'balance': 0, 'balvalue': 0,
   'fprodid': 2, 'warehouse': 'Main', 'fwarehouse': 1, 'row': -3, 'avg_rate': 0, 'fvchindex': 0, 'fhid': 0, 'serialnos': ''},
  {'date': '29/09/2026', 'voucher': 'SaleInvoice', 'voucherno': 'TE-26-27-0004', 'qtyreceived': 0, 'qtyrecvalue': 0, 'qtyissue': -10, 'qtyissuevalue': 0,
   'balance': -10, 'balvalue': 0, 'fprodid': 2, 'warehouse': 'Main', 'fwarehouse': 1, 'row': 1, 'avg_rate': 0, 'fvchindex': 3000, 'fhid': 30, 'serialnos': ''},
  {'date': '22/10/2026', 'voucher': 'PurchaseBill', 'voucherno': '2', 'qtyreceived': 35, 'qtyrecvalue': 20300, 'qtyissue': 0, 'qtyissuevalue': 0,
   'balance': 25, 'balvalue': 20300, 'fprodid': 2, 'warehouse': 'Main', 'fwarehouse': 1, 'row': 2, 'avg_rate': 812, 'fvchindex': 1, 'fhid': 31, 'serialnos': ''},
  {'date': 'Sub Total', 'voucher': '', 'voucherno': '', 'qtyreceived': 35, 'qtyrecvalue': 20300, 'qtyissue': -10, 'qtyissuevalue': 0, 'balance': 0,
   'balvalue': 0, 'fprodid': 2, 'warehouse': '', 'fwarehouse': 1, 'row': 3, 'avg_rate': 0, 'fvchindex': 0, 'fhid': 0, 'serialnos': ''},
];

void main() {
  testWidgets('the grid pages as the web: First / Previous / Next / Last and rows per page', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final t = ReportTable(columns: const [ReportColumn('No'), ReportColumn('Amount', numeric: true)], rows: [for (var i = 1; i <= 45; i++) ['V$i', i * 10]]);
    await tester.pumpWidget(MaterialApp(home: Scaffold(body: ReportGrid(table: t))));
    expect(find.text('1-20 of 45'), findsOneWidget);
    expect(find.text('1 / 3'), findsOneWidget);
    expect(tester.widget<IconButton>(find.byKey(const Key('pagePrevious'))).onPressed, isNull);
    await tester.tap(find.byKey(const Key('pageNext')));
    await tester.pump();
    expect(find.text('21-40 of 45'), findsOneWidget);
    expect(find.text('V21'), findsOneWidget);
    expect(find.text('21'), findsOneWidget, reason: 'serial numbers run on across pages');
    await tester.tap(find.byKey(const Key('pageLast')));
    await tester.pump();
    expect(find.text('41-45 of 45'), findsOneWidget);
    expect(tester.widget<IconButton>(find.byKey(const Key('pageNext'))).onPressed, isNull);
    await tester.tap(find.byKey(const Key('pageSize')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('50 rows').last);
    await tester.pumpAndSettle();
    expect(find.text('1-45 of 45'), findsOneWidget);
  });

  testWidgets('every graph type draws, pies with their shares', (tester) async {
    const chart = ReportChart('Month-wise', [('April-2026', 1180), ('May-2026', 1060)]);
    for (final type in ReportGraphType.values) {
      await tester.pumpWidget(MaterialApp(home: Scaffold(body: SingleChildScrollView(child: ReportGraph(chart, type: type)))));
      expect(find.text('Month-wise'), findsOneWidget, reason: type.label);
      expect(tester.takeException(), isNull, reason: type.label);
    }
    await tester.pumpWidget(MaterialApp(home: Scaffold(body: SingleChildScrollView(child: ReportGraph(chart, type: ReportGraphType.pie)))));
    expect(find.text('52.7%'), findsOneWidget);
    expect(find.text('47.3%'), findsOneWidget);
  });

  test('stock ledger: the desktop grid with values, headings and sub totals', () {
    final rows = [for (final j in ledgerJson) StockLedgerRow.fromJson(j)];
    expect(rows.first.isHeading, isTrue);
    expect(rows.last.isSubTotal, isTrue);
    final t = stockLedgerTable(rows);
    expect([for (final c in t.columns) c.label],
        ['Date', 'Voucher', 'Voucher No', 'Received Qty', 'Received Value', 'Issued Qty', 'Issued Value', 'Balance Qty', 'Balance Value', 'Avg Rate']);
    expect(t.rows.first.sublist(3), everyElement(isNull), reason: 'the heading has no numbers');
    expect(t.rows[2][8], 20300, reason: 'the running balance value');
    expect(t.rows.last[7], isNull, reason: 'the sub total has no balance');
    expect(t.rows.last[4], 20300);
    final chart = stockLedgerChart(rows)!;
    expect(chart.points, [('Prod', 20300.0)]);
    expect(chart.byQuantity.points, [('Prod', 25.0)]);
    expect(stockLedgerTable(rows, warehouseWise: true).columns.map((c) => c.label), contains('Warehouse'));
  });

  test('stock summary: every quantity with its value, the values totalled', () {
    final row = StockRow.fromJson({
      'productname': 'Prod', 'productcode': 'P1', 'warehousename': 'Main', 'unit': 'Nos', 'groupname': 'Items',
      'opening_qty': 2, 'opening_value': 700, 'received_qty': 45, 'received_value': 55300, 'issued_qty': -29, 'issued_value': 0,
      'balance_qty': 18, 'balance_value': 56000, 'avg_rate': 3111.11, 'serialnos': '',
    });
    final t = stockTable([row]);
    expect([for (final c in t.columns) c.label], [
      'SNo', 'Product Name', 'Unit', 'Group Name', 'Opening Qty', 'Opening Value', 'Received Qty', 'Received Value', 'Issued Qty',
      'Issued Value', 'Balance Qty', 'Balance Value', 'Avg Rate',
    ]);
    expect(t.rows.single.sublist(4), [2, 700, 45, 55300, -29, 0, 18, 56000, 3111.11]);
    expect(t.totals![11], 56000);
    expect(stockTable([row], warehouseWise: true).columns[1].label, 'Warehouse');
  });
}
