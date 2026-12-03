import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/sales_orders/sales_order_screens.dart';
import 'package:manishee/features/sales_orders/sales_orders.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/voucher_form_screen.dart';

import 'voucher_form_test.dart' show FakeProducts, FakeVouchers;

Map<String, dynamic> _pending(int link, double pending) => {
      'link': link, 'hid': 7, 'vno': 'SO-3', 'fdate': '2026-11-20', 'party': 31, 'customer': 'Customer1', 'product': 4, 'product_name': 'Apple',
      'unit': 1, 'tax': 4, 'rate': 90, 'ordered': 10, 'pending': pending, 'entries': {'fdisper': 5},
    };

/// Sales Orders in memory: one order part invoiced, one closed; the actions asked for.
class FakeOrders implements SalesOrderRepository {
  FakeOrders({this.on = true});

  final bool on;
  final actions = <(int, String)>[];
  final saved = <SupplyChainSettings>[];

  @override
  Future<SupplyChainSettings> settings() async => SupplyChainSettings(salesOrders: on, canEdit: true);

  @override
  Future<RpcResult> saveSettings(SupplyChainSettings s) async {
    saved.add(s);
    return const RpcResult(ok: true);
  }

  @override
  Future<List<SalesOrderRow>> orders(Period p) async => [
        SalesOrderRow.fromJson({'hid': 7, 'vno': 'SO-3', 'fdate': '2026-11-20', 'party': 31, 'customer': 'Customer1', 'net': 1000, 'ordered': 10,
          'invoiced': 4, 'pending': 6, 'status': 'part', 'delivered': false, 'invoices': 'TE-12'}),
        SalesOrderRow.fromJson({'hid': 8, 'vno': 'SO-4', 'fdate': '2026-11-21', 'party': 31, 'customer': 'Customer1', 'net': 500, 'ordered': 5,
          'invoiced': 0, 'pending': 5, 'status': 'closed', 'delivered': true, 'delivered_on': '2026-11-22', 'closed_on': '2026-11-23'}),
      ];

  @override
  Future<List<PendingOrderLine>> pending({int partyId = 0, int excludeId = 0, int orderId = 0}) async =>
      [PendingOrderLine.fromJson(_pending(101, 6))];

  @override
  Future<RpcResult> setState(int orderId, String action) async {
    actions.add((orderId, action));
    return const RpcResult(ok: true);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  test('Sales Order is hidden while Supply Chain Settings have it off', () async {
    Future<Access> access(bool on) async {
      final c = ProviderContainer(overrides: [
        salesOrderRepositoryProvider.overrideWithValue(FakeOrders(on: on)),
        companyDbProvider.overrideWith((ref) => throw StateError('no server')),
      ]);
      addTearDown(c.dispose);
      return c.read(accessProvider.future);
    }

    final off = await access(false), on = await access(true);
    expect(off.can('Sales Order', 'add'), isFalse);
    expect(off.can('Sales Invoice', 'add'), isTrue, reason: 'only the order is turned off');
    expect(on.can('Sales Order', 'add'), isTrue);
  });

  testWidgets('Sales Orders: status and delivered shown; an order is marked delivered and closed', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final orders = FakeOrders();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        salesOrderRepositoryProvider.overrideWithValue(orders),
        accessProvider.overrideWith((ref) async => Access.everything),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: SalesOrdersScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Part invoiced'), findsWidgets);
    expect(find.text('Delivered'), findsOneWidget, reason: 'SO-4 is marked delivered');

    // Only the closed ones.
    await tester.tap(find.byKey(const Key('orderStatus-closed')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('order-7')), findsNothing);
    expect(find.byKey(const Key('order-8')), findsOneWidget);
    await tester.tap(find.byKey(const Key('orderStatus-all')));
    await tester.pumpAndSettle();

    await tester.tap(find.byKey(const Key('order-7')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('order-invoice')), findsOneWidget, reason: 'something is pending');
    await tester.tap(find.byKey(const Key('order-deliver')));
    await tester.pumpAndSettle();
    expect(orders.actions, [(7, 'deliver')]);

    await tester.tap(find.byKey(const Key('order-7')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('order-close')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('orderCloseSure')));
    await tester.pumpAndSettle();
    expect(orders.actions.last, (7, 'close'));

    // A closed order is reopened, not invoiced.
    await tester.tap(find.byKey(const Key('order-8')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('order-invoice')), findsNothing);
    await tester.tap(find.byKey(const Key('order-reopen')));
    await tester.pumpAndSettle();
    expect(orders.actions.last, (8, 'reopen'));
  });

  testWidgets('a Sales Invoice made from an order: its customer and pending lines, saved with their links', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final vouchers = FakeVouchers();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        customerRepositoryProvider.overrideWithValue(_Customers()),
        salesOrderRepositoryProvider.overrideWithValue(FakeOrders()),
        taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
      ],
      child: MaterialApp(
          home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.salesInvoice, fromOrder: 7)))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Customer1'), findsOneWidget, reason: "the order's customer");
    expect(find.textContaining('SO SO-3'), findsOneWidget, reason: 'the line says which order it is from');
    expect(find.byKey(const Key('fromSalesOrder')), findsOneWidget, reason: 'more can be taken from orders');

    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();
    if (find.byKey(const Key('printAfterSaveNo')).evaluate().isNotEmpty) {
      await tester.tap(find.byKey(const Key('printAfterSaveNo')));
      await tester.pumpAndSettle();
    }
    final line = (vouchers.saved.single['lines'] as List).single as Map;
    expect(line['link'], 101);
    expect(line['quantity'], 6, reason: 'the pending quantity');
    expect(line['rate'], 90);
    expect((line['entries'] as Map)['fdisper'], 5, reason: 'the discount as ordered');
    expect(vouchers.saved.single['partyId'], 31);
  });

  test('Pending Sales Orders: line, order, customer and product-wise totals', () {
    PendingOrderLine l(int link, int order, String customer, String product, double pending, double rate) => PendingOrderLine.fromJson({
          ..._pending(link, pending), 'hid': order, 'vno': 'SO-$order', 'customer': customer, 'product_name': product, 'rate': rate,
        });
    final lines = [l(1, 7, 'Ravi', 'Apple', 6, 90), l(2, 7, 'Ravi', 'Mango', 2, 50), l(3, 8, 'Meena', 'Apple', 10, 90)];
    expect(pendingGroups(lines, PendingView.line).length, 3);
    final orders = pendingGroups(lines, PendingView.order);
    expect([for (final g in orders) (g.lines.first.orderNo, g.pending, g.value)], [('SO-7', 8.0, 640.0), ('SO-8', 10.0, 900.0)]);
    final customers = pendingGroups(lines, PendingView.customer);
    expect([for (final g in customers) g.key], ['Meena', 'Ravi'], reason: 'largest pending value first');
    final products = pendingGroups(lines, PendingView.product);
    expect([for (final g in products) (g.key, g.orders, g.pending)], [('Apple', 2, 16.0), ('Mango', 1, 2.0)]);
    final t = pendingOrdersTable(lines, PendingView.line, DateTime(2026, 11, 30));
    expect(t.rows.first[2], 10, reason: 'days since 20 Nov');
    expect(t.totals!.last, 1540.0);
  });

  testWidgets('Pending Sales Orders opens with the pending lines and their value', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        salesOrderRepositoryProvider.overrideWithValue(FakeOrders()),
        accessProvider.overrideWith((ref) async => Access.everything),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PendingSalesOrdersScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Apple'), findsOneWidget);
    expect(find.textContaining('Pending 6 of 10'), findsOneWidget);
    await tester.tap(find.byKey(const Key('pendingView-order')));
    await tester.pumpAndSettle();
    expect(find.text('SO-3 · Customer1'), findsOneWidget);
    await tester.tap(find.byKey(const Key('pendingRow-0')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('pendingMakeInvoice')), findsOneWidget);
  });
  test('pending lines carry the customer order and are valued as ordered', () {
    final l = PendingOrderLine.fromJson({..._pending(101, 6), 'order_no': 'PO-77', 'order_date': '2026-11-18', 'line_value': 1100});
    expect(l.customerOrderNo, 'PO-77');
    expect(l.customerOrderDate, DateTime(2026, 11, 18));
    expect(l.orderedValue, 1100);
    expect(l.pendingValue, closeTo(660, 1e-9));
    final old = PendingOrderLine.fromJson(_pending(102, 4));
    expect(old.pendingValue, 360, reason: 'an older server: quantity x rate');
    expect(customerOrderOf([l, old]), ('PO-77', DateTime(2026, 11, 18)));
    expect(customerOrderOf([old]), ('', null));
  });

  test('Pending Delivery: orders not delivered and not closed', () async {
    final rows = undelivered(await FakeOrders().orders(Period(DateTime(2026, 4), DateTime(2027, 3, 31))));
    expect(rows.map((r) => r.number), ['SO-3']);
    final t = pendingDeliveryTable(rows, byCustomer: true, today: DateTime(2026, 11, 30));
    expect(t.rows.single, ['Customer1', 1, 10, 1000.0]);
  });
}

class _Customers implements CustomerRepository {
  @override
  Future<MasterOption?> option(int id) async => MasterOption(id: id, name: 'Customer1', tag: 33);

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}
