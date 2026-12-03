import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_riverpod/misc.dart' show Override;
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/pos/pos_reports.dart';
import 'package:manishee/features/pos/pos_screen.dart';
import 'package:manishee/features/pos/pos_settings_screen.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

import 'pos_test.dart' show FakePos, col, pos, settings, taxes;

class PosRepo extends FakePos {
  @override
  Future<PosSettings> settings() async => pos();

  /// Whether each bills report asked for the suspended ones.
  final askedSuspended = <bool>[];

  @override
  Future<List<PosBillRow>> bills(Period p, {bool suspended = false}) async {
    askedSuspended.add(suspended);
    if (suspended) {
      return [
        PosBillRow.fromJson({'hid': 38, 'vno': 'PS-26-27-0002', 'fdate': '2026-10-23', 'customer': 'Walk-in Customer', 'mobile': '', 'taxable': 100,
          'cgst': 14, 'sgst': 14, 'igst': 0, 'cess': 0, 'discount': 0, 'net': 128, 'cash': 128, 'upi': 0, 'card': 0, 'other': 0, 'coupon': 0, 'credit': 0,
          'change': 0, 'due': 0, 'earned': 0, 'redeemed': 0, 'status': 1}),
      ];
    }
    return [
        PosBillRow.fromJson({'hid': 37, 'vno': 'PS-26-27-0001', 'fdate': '2026-10-23', 'customer': 'Ravi Kumar', 'mobile': '9876543210', 'taxable': 1000,
          'cgst': 140, 'sgst': 140, 'igst': 0, 'cess': 0, 'discount': 0, 'net': 1280, 'cash': 980, 'upi': 300, 'card': 0, 'other': 0, 'coupon': 0, 'credit': 0, 'change': 20,
          'due': 0, 'earned': 12, 'redeemed': 0}),
      ];
  }

  @override
  Future<List<PointsRow>> points(Period p) async => [
        PointsRow.fromJson({'customer': 5, 'name': 'Asha', 'mobile': '9000000001', 'bills': 2, 'sales': 900, 'earned': 9, 'redeemed': 0, 'balance': 9}),
        PointsRow.fromJson({'customer': 4, 'name': 'Ravi Kumar', 'mobile': '9876543210', 'bills': 1, 'sales': 1280, 'earned': 12, 'redeemed': 2,
          'balance': 40, 'last_bill': '2026-10-23'}),
      ];

  @override
  Future<List<CollectionRow>> collection(Period p) async => [
        CollectionRow.fromJson({'fdate': '2026-10-23', 'mode': 'cash', 'bills': 1, 'amount': 980}),
        CollectionRow.fromJson({'fdate': '2026-10-23', 'mode': 'upi', 'bills': 1, 'amount': 300}),
      ];
}

/// Two approved bills: Ravi Kumar's (cash and UPI) and Meena's (cash).
class TwoBillsPos extends PosRepo {
  @override
  Future<List<PosBillRow>> bills(Period p, {bool suspended = false}) async {
    askedSuspended.add(suspended);
    return [
      ...await super.bills(p),
      PosBillRow.fromJson({'hid': 39, 'vno': 'PS-26-27-0003', 'fdate': '2026-10-23', 'customer': 'Meena', 'mobile': '9111111111', 'taxable': 100,
        'cgst': 14, 'sgst': 14, 'igst': 0, 'cess': 0, 'discount': 0, 'net': 128, 'cash': 128, 'upi': 0, 'card': 0, 'other': 0, 'coupon': 0, 'credit': 0,
        'change': 0, 'due': 0, 'earned': 1, 'redeemed': 0}),
    ];
  }
}

/// POS Settings with both discounts switched on (or off).
class DiscountPos extends PosRepo {
  DiscountPos({required this.on});

  final bool on;

  @override
  Future<PosSettings> settings() async =>
      PosSettings(walkIn: pos().walkIn, accounts: pos().accounts, lineDiscount: on, billDiscount: on);
}

// The Sales Invoice grid with its Disc % (off the gross, before tax) and the POS footer's Discount (off the net).
final discountSettings = VoucherSettings(values: const {}, customFields: const [], footerInputs: const [
  VoucherFooterInput(slot: 0, label: 'Discount', addToNet: true, formula: '-', formulaType: 'Value'),
], columns: [
  col(1, 'fgross', net: true),
  col(2, 'fdisper', formula: '-fgross'),
  col(3, 'fdisval', net: true),
  col(4, 'ftaxableval', formula: 'fgross+fdisval', type: 'Value'),
  col(5, 'fcgstper', formula: 'ftaxableval'),
  col(6, 'fcgstval', net: true),
  col(7, 'fsgstper', formula: 'ftaxableval'),
  col(8, 'fsgstval', net: true),
]);

/// POS Settings with previous dates and editing on; bill 7 (2 x Prod at 1,000 + 28%, paid 2,560 in cash, dated
/// yesterday) to edit. Keeps what is saved.
class EditPos extends PosRepo {
  EditPos({this.backDate = false});

  final bool backDate;
  final edited = <Map<String, dynamic>>[];
  static final yesterday = DateTime.now().subtract(const Duration(days: 1));

  @override
  Future<PosSettings> settings() async => PosSettings(walkIn: pos().walkIn, accounts: pos().accounts, backDate: backDate, allowEdit: true);

  @override
  Future<(RpcResult, PosBillForEdit?)> billForEdit(int id) async => (
        const RpcResult(ok: true),
        PosBillForEdit.fromJson({
          'input': {
            'id': id, 'number': 'PS-26-27-0007', 'date': isoDate(yesterday), 'partyId': 39, 'currencyId': 1, 'accountId': 27, 'updateStock': true,
            'footer': <String, dynamic>{}, 'lines': [{'productId': 2, 'unitId': 22, 'quantity': 2, 'rate': 1000, 'taxId': 2, 'entries': <String, dynamic>{}}],
          },
          'customer': null,
          'redeemed': 0,
          'payments': [{'mode': 'cash', 'amount': 2560, 'ref': ''}],
        }),
      );

  @override
  Future<(RpcResult, PosResult?)> saveBill(VoucherDraft bill, List<Payment> payments, {double redeemPoints = 0, bool suspend = false}) async {
    edited.add(bill.toJson());
    saved.add((payments, redeemPoints));
    return (
      const RpcResult(ok: true, id: 7),
      PosResult.fromJson({'id': 7, 'number': 'PS-26-27-0007', 'net': 2560, 'paid': 2560, 'change': 0, 'earned': 0, 'credit': 0, 'edited': true}),
    );
  }
}

/// Keeps each bill saved (as the server takes it).
class SavingPos extends PosRepo {
  final bills_ = <Map<String, dynamic>>[];

  @override
  Future<(RpcResult, PosResult?)> saveBill(VoucherDraft bill, List<Payment> payments, {double redeemPoints = 0, bool suspend = false}) async {
    bills_.add(bill.toJson());
    return (
      const RpcResult(ok: true, id: 8),
      PosResult.fromJson({'id': 8, 'number': 'PS-26-27-0001', 'net': 1280, 'paid': 1280, 'change': 0, 'earned': 0, 'credit': 0}),
    );
  }
}

/// No POS bill saved yet in the year.
class FirstBillVouchers extends Vouchers {
  @override
  Future<bool> noEntriesYet(VoucherType type) async => true;
}

/// Records the bills suspended from POS Bills.
class SuspendingPos extends PosRepo {
  final suspendedIds = <int>[];

  @override
  Future<RpcResult> suspendBill(int id) async {
    suspendedIds.add(id);
    return const RpcResult(ok: true);
  }
}

class Vouchers implements VoucherRepository {
  @override
  Future<List<MasterOption>> choices(VoucherType type, String box, String query) async =>
      const [MasterOption(id: 24, name: 'SALES ACCOUNT'), MasterOption(id: 27, name: 'GST Sales')];

  @override
  Future<List<VoucherCurrency>> currencies() async => const [VoucherCurrency(id: 1, name: 'INR')];

  @override
  Future<String?> nextNumber(VoucherType type) async => 'PS-26-27-0001';

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class Products implements ProductRepository {
  @override
  Future<List<MasterOption>> search(String query, {int limit = 50}) async => const [MasterOption(id: 2, name: 'Prod', code: 'P1')];

  @override
  Future<ProductForLine?> forLine(int id) async =>
      const ProductForLine(id: 2, name: 'Prod', printName: 'Prod', taxId: 2, units: [ProductUnit(id: 22, name: 'Nos', conversion: 1)]);

  @override
  Future<Map<int, ProductForLine>> forLines(Iterable<int> productIds) async => {for (final id in productIds) id: (await forLine(id))!};

  @override
  Future<double?> rate(int productId, {required int kind, required DateTime date, int priceBookId = 1}) async => 1280;

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('POS opens, adds a product at its price with tax and shows the bill', (tester) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        posRepositoryProvider.overrideWithValue(PosRepo()),
        voucherRepositoryProvider.overrideWithValue(Vouchers()),
        productRepositoryProvider.overrideWithValue(Products()),
        voucherSettingsProvider(VoucherTypes.pos).overrideWith((ref) async => settings),
        taxesProvider.overrideWith((ref) async => taxes),
        companyStateProvider.overrideWith((ref) async => 9),
        accessProvider.overrideWith((ref) async => Access.everything),
      ],
      child: const MaterialApp(home: PosScreen()),
    ));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    expect(find.text('Walk-in Customer'), findsOneWidget);
    expect(find.text('PS-26-27-0001'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('posSearch')), 'pro');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posResult-2')));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    expect(find.text('Pay ₹1,280.00'), findsOneWidget);
  });

  for (final (name, screen) in [('POS Settings', const PosSettingsScreen()), ('POS Bills', const PosBillsScreen()), ('POS Collection', const PosCollectionScreen()),
      ('POS Points Register', const PosPointsScreen())]) {
    testWidgets('$name opens without an error', (tester) async {
      tester.view.physicalSize = const Size(1080, 2412);
      tester.view.devicePixelRatio = 2.75;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(ProviderScope(
        overrides: [
          posRepositoryProvider.overrideWithValue(PosRepo()),
          voucherRepositoryProvider.overrideWithValue(Vouchers()),
          accessProvider.overrideWith((ref) async => Access.everything),
          financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
        ],
        child: MaterialApp(home: screen),
      ));
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
      expect(find.byType(ErrorWidget), findsNothing);
    });
  }
  Future<void> openWithProd(WidgetTester tester, {required bool discounts}) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        posRepositoryProvider.overrideWithValue(DiscountPos(on: discounts)),
        voucherRepositoryProvider.overrideWithValue(Vouchers()),
        productRepositoryProvider.overrideWithValue(Products()),
        voucherSettingsProvider(VoucherTypes.pos).overrideWith((ref) async => discountSettings),
        taxesProvider.overrideWith((ref) async => taxes),
        companyStateProvider.overrideWith((ref) async => 9),
        accessProvider.overrideWith((ref) async => Access.everything),
      ],
      child: const MaterialApp(home: PosScreen()),
    ));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('posSearch')), 'pro');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posResult-2')));
    await tester.pumpAndSettle();
  }

  Future<void> discount(WidgetTester tester, Key opens, String value, {bool rupees = false}) async {
    await tester.tap(find.byKey(opens));
    await tester.pumpAndSettle();
    if (rupees) {
      await tester.tap(find.text('₹').last);
      await tester.pumpAndSettle();
    }
    await tester.enterText(find.byKey(const Key('discountValue')), value);
    await tester.tap(find.byKey(const Key('discountOk')));
    await tester.pumpAndSettle();
  }

  testWidgets('discounts off in POS Settings: none offered', (tester) async {
    await openWithProd(tester, discounts: false);
    expect(find.text('Pay ₹1,280.00'), findsOneWidget);
    expect(find.byKey(const Key('posLineDiscount-2')), findsNothing);
    expect(find.byKey(const Key('posDiscount')), findsNothing);
  });

  testWidgets('discounts on: 10% on the line (before tax), then ₹52 off the bill', (tester) async {
    await openWithProd(tester, discounts: true);
    expect(find.text('+ Discount'), findsOneWidget);
    await discount(tester, const Key('posLineDiscount-2'), '10');
    expect(find.text('Disc 10% = −₹128.00'), findsOneWidget);
    expect(find.text('₹1,152.00'), findsOneWidget, reason: 'the line with its discount');
    expect(find.text('Pay ₹1,152.00'), findsOneWidget, reason: '1,000 less 10% = 900 taxable, with 28% GST');

    await discount(tester, const Key('posDiscount'), '52', rupees: true);
    expect(find.text('−52.00'), findsOneWidget);
    expect(find.text('Pay ₹1,100.00'), findsOneWidget);

    // In rupees on the line: ₹128 is the same 10%.
    await discount(tester, const Key('posLineDiscount-2'), '128', rupees: true);
    expect(find.text('Disc ₹128.00 = −₹128.00'), findsOneWidget);
    expect(find.text('Pay ₹1,100.00'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  test('a discount never takes off more than the amount; in rupees it is the percent of the line', () {
    expect(const Discount(10).of(1280), 128);
    expect(const Discount(500, true).of(300), 300);
    expect(const Discount(128, true).percentOf(1280), 10);
    expect(const Discount().given, isFalse);
  });

  testWidgets('POS Collection: the total for today by mode', (tester) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        posRepositoryProvider.overrideWithValue(PosRepo()),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PosCollectionScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('₹1,280.00'), findsOneWidget);
  });

  List<Override> overridesFor(PosRepository repo) => [
        posRepositoryProvider.overrideWithValue(repo),
        voucherRepositoryProvider.overrideWithValue(Vouchers()),
        productRepositoryProvider.overrideWithValue(Products()),
        voucherSettingsProvider(VoucherTypes.pos).overrideWith((ref) async => settings),
        taxesProvider.overrideWith((ref) async => taxes),
        companyStateProvider.overrideWith((ref) async => 9),
        accessProvider.overrideWith((ref) async => Access.everything),
      ];

  void phone(WidgetTester tester) {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
  }

  testWidgets('POS Bills: a bill suspends from its sheet, after asking', (tester) async {
    phone(tester);
    final repo = SuspendingPos();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        ...overridesFor(repo),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PosBillsScreen()),
    ));
    await tester.pumpAndSettle();
    await tester.tap(find.text('PS-26-27-0001'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posSuspendBill')), findsOneWidget);
    await tester.tap(find.byKey(const Key('posSuspendBill')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posSuspendSure')));
    await tester.pumpAndSettle();
    expect(repo.suspendedIds, [37]);
    expect(find.text('PS-26-27-0001 suspended'), findsOneWidget);
  });

  testWidgets('POS Bills: a bill whose receipt was deleted offers Edit, though editing saved bills is off', (tester) async {
    phone(tester);
    Future<void> open(PosRepo repo) async {
      await tester.pumpWidget(const SizedBox()); // a fresh screen each time
      await tester.pumpWidget(ProviderScope(
        overrides: [
          ...overridesFor(repo),
          financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
        ],
        child: const MaterialApp(home: PosBillsScreen()),
      ));
      await tester.pumpAndSettle();
      await tester.tap(find.text('PS-26-27-0001'));
      await tester.pumpAndSettle();
    }

    await open(PosRepo());
    expect(find.byKey(const Key('posEditBill')), findsNothing);
    expect(find.byKey(const Key('posReceiptsGone')), findsNothing);
    await open(PosRepo()..receiptsGone = {37});
    expect(find.byKey(const Key('posEditBill')), findsOneWidget);
    expect(find.byKey(const Key('posReceiptsGone')), findsOneWidget);
  });

  testWidgets('POS Bills: payment mode filter, search and the customer-wise / payment mode-wise views', (tester) async {
    phone(tester);
    final repo = TwoBillsPos();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        ...overridesFor(repo),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PosBillsScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('PS-26-27-0001'), findsOneWidget);
    expect(find.text('PS-26-27-0003'), findsOneWidget);

    // Paid by UPI: only the bill that took UPI.
    await tester.tap(find.byKey(const Key('posBillsMode')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posMode-upi')));
    await tester.pumpAndSettle();
    expect(find.text('PS-26-27-0001'), findsOneWidget);
    expect(find.text('PS-26-27-0003'), findsNothing);
    expect(repo.askedSuspended.every((s) => !s), isTrue);

    // Cleared, then a search by mobile.
    await tester.tap(find.descendant(of: find.byKey(const Key('posBillsMode')), matching: find.byIcon(Icons.clear)));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('posBillsSearch')), '9111');
    await tester.pumpAndSettle();
    expect(find.text('PS-26-27-0001'), findsNothing);
    expect(find.text('PS-26-27-0003'), findsOneWidget);
    await tester.enterText(find.byKey(const Key('posBillsSearch')), '');
    await tester.pumpAndSettle();

    // Customer-wise: one row per customer; a row opens that customer's bills.
    await tester.tap(find.byKey(const ValueKey('posBillsView-PosBillsView.bill')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Customer-wise').last);
    await tester.pumpAndSettle();
    expect(find.text('Meena'), findsOneWidget);
    expect(find.text('PS-26-27-0001'), findsNothing);
    await tester.tap(find.text('Meena'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posBillsCustomer')), findsOneWidget);
    expect(find.text('PS-26-27-0003'), findsOneWidget);
    expect(find.text('PS-26-27-0001'), findsNothing);

    // Payment mode-wise: Cash taken by both bills.
    await tester.tap(find.descendant(of: find.byKey(const Key('posBillsCustomer')), matching: find.byIcon(Icons.clear)));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const ValueKey('posBillsView-PosBillsView.bill')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Payment mode-wise').last);
    await tester.pumpAndSettle();
    expect(find.text('Cash'), findsWidgets);
    expect(find.text('UPI'), findsWidgets);
    expect(tester.takeException(), isNull);
  });

  testWidgets('POS Points Register: the customers ranked by balance, then by earned', (tester) async {
    phone(tester);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        ...overridesFor(PosRepo()),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PosPointsScreen()),
    ));
    await tester.pumpAndSettle();
    double top(String a, String b) => tester.getTopLeft(find.text(a)).dy - tester.getTopLeft(find.text(b)).dy;
    expect(top('Ravi Kumar', 'Asha'), lessThan(0));
    await tester.enterText(find.byKey(const Key('pointsSearch')), 'asha');
    await tester.pumpAndSettle();
    expect(find.text('Ravi Kumar'), findsNothing);
    expect(find.text('Asha'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  testWidgets('Suspended POS Bills: only the suspended bills, each to approve (not to suspend again)', (tester) async {
    phone(tester);
    final repo = PosRepo();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        ...overridesFor(repo),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PosBillsScreen(suspended: true)),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Suspended POS Bills'), findsOneWidget);
    expect(repo.askedSuspended, [true]);
    expect(find.text('PS-26-27-0001'), findsNothing);
    await tester.tap(find.text('PS-26-27-0002'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posApproveBill')), findsOneWidget);
    expect(find.byKey(const Key('posSuspendBill')), findsNothing);
  });

  testWidgets('the bill date: hidden while previous dates are off, today and changeable when on', (tester) async {
    phone(tester);
    await tester.pumpWidget(ProviderScope(overrides: overridesFor(PosRepo()), child: const MaterialApp(home: PosScreen())));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posDate')), findsNothing);

    await tester.pumpWidget(ProviderScope(key: UniqueKey(), overrides: overridesFor(EditPos(backDate: true)), child: const MaterialApp(home: PosScreen())));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posDate')), findsOneWidget);
    expect(find.textContaining(RegExp(r'^Bill date: .*today$')), findsOneWidget);
    expect(find.text('Change'), findsOneWidget);
  });

  testWidgets('editing a saved bill: loaded with its rates with tax, its date and payments; saved over, then back', (tester) async {
    phone(tester);
    final repo = EditPos();
    await tester.pumpWidget(ProviderScope(
      overrides: overridesFor(repo),
      child: MaterialApp(
        home: Builder(
          builder: (context) => Scaffold(
            body: TextButton(
              onPressed: () async {
                final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => const PosScreen(editBillId: 7)));
                if (saved == true && context.mounted) ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('edited')));
              },
              child: const Text('open'),
            ),
          ),
        ),
      ),
    ));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    expect(find.text('Edit POS bill'), findsOneWidget);
    expect(find.text('PS-26-27-0007'), findsOneWidget);
    expect(find.byTooltip('Numbering'), findsNothing);
    // Its own (earlier) date, shown but not changeable with previous dates off.
    expect(find.textContaining('previous date'), findsOneWidget);
    expect(find.text('Change'), findsNothing);
    expect(find.text('Pay ₹2,560.00'), findsOneWidget);

    await tester.tap(find.byKey(const Key('posPay')));
    await tester.pumpAndSettle();
    expect(find.text('2560.00'), findsOneWidget); // its cash payment, offered again
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    final bill = repo.edited.single;
    expect((bill['id'], bill['number'], bill['date']), (7, 'PS-26-27-0007', isoDate(EditPos.yesterday)));
    expect((bill['lines'] as List).single['rate'], 1000);
    expect((bill['lines'] as List).single['quantity'], 2);

    await tester.tap(find.byKey(const Key('newSale')));
    await tester.pumpAndSettle();
    expect(find.text('Edit POS bill'), findsNothing);
    expect(find.text('edited'), findsOneWidget);
  });

  testWidgets("a line's Remarks (shown when the column is on) are saved with it; the first bill tells the number may be set", (tester) async {
    phone(tester);
    final repo = SavingPos();
    final withRemarks = VoucherSettings(values: const {}, footerInputs: const [], customFields: const [],
        columns: [...settings.columns, const VoucherColumn(order: 129, db: 'fextra2', caption: 'Remarks', view: 'Normal', fieldType: 'Text')]);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        posRepositoryProvider.overrideWithValue(repo),
        voucherRepositoryProvider.overrideWithValue(FirstBillVouchers()),
        productRepositoryProvider.overrideWithValue(Products()),
        voucherSettingsProvider(VoucherTypes.pos).overrideWith((ref) async => withRemarks),
        taxesProvider.overrideWith((ref) async => taxes),
        companyStateProvider.overrideWith((ref) async => 9),
        accessProvider.overrideWith((ref) async => Access.everything),
      ],
      child: const MaterialApp(home: PosScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('numberingHint')), findsOneWidget);
    expect(find.textContaining('set the bill number to whatever you need'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('posSearch')), 'pro');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posResult-2')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posLineRemarks-2')));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('posRemarksField')), 'Gift wrap');
    await tester.tap(find.text('OK'));
    await tester.pumpAndSettle();
    expect(find.text('Remarks: Gift wrap'), findsOneWidget);

    await tester.tap(find.byKey(const Key('posPay')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    expect((repo.bills_.single['lines'] as List).single['extras'], {'fextra2': 'Gift wrap'});
  });

  testWidgets('Remarks hidden in Transaction Settings: not offered; bills already saved: no numbering hint', (tester) async {
    phone(tester);
    await tester.pumpWidget(ProviderScope(overrides: overridesFor(PosRepo()), child: const MaterialApp(home: PosScreen())));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('numberingHint')), findsNothing);
    await tester.enterText(find.byKey(const Key('posSearch')), 'pro');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('posResult-2')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posLineRemarks-2')), findsNothing);
  });
}
