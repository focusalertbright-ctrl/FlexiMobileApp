import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/pos/pos_reports.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/pos/pos_screen.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

VoucherColumn col(int n, String db, {String formula = '', String type = 'Percentage', bool net = false}) =>
    VoucherColumn(order: n, db: db, formula: formula, formulaType: type, addToNet: net, view: 'Normal');

// A Sales Invoice grid: taxable value, then CGST / SGST / IGST / Cess on it.
final settings = VoucherSettings(values: const {}, footerInputs: const [], customFields: const [], columns: [
  col(1, 'fgross', net: true),
  col(2, 'ftaxableval', formula: 'fgross', type: 'Value'),
  col(3, 'fcgstper', formula: 'ftaxableval'),
  col(4, 'fcgstval', net: true),
  col(5, 'fsgstper', formula: 'ftaxableval'),
  col(6, 'fsgstval', net: true),
  col(7, 'figstper', formula: 'ftaxableval'),
  col(8, 'figstval', net: true),
  col(9, 'fcessper', formula: 'ftaxableval'),
  col(10, 'fcessval', net: true),
]);

const taxes = {
  2: TaxRates(id: 2, name: 'GST 28%', cgst: 14, sgst: 14, igst: 28, cess: 0),
  3: TaxRates(id: 3, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0),
  4: TaxRates(id: 4, name: 'GST 28% + 12% cess', cgst: 14, sgst: 14, igst: 28, cess: 12),
};

PosSettings pos({bool upi = true}) => PosSettings(
      walkIn: const MasterOption(id: 39, name: 'Walk-in Customer'),
      accounts: {
        PayMode.cash: const MasterOption(id: 16, name: 'Cash'),
        PayMode.upi: upi ? const MasterOption(id: 50, name: 'HDFC Bank') : null,
        PayMode.card: null,
        PayMode.other: null,
        PayMode.coupon: const MasterOption(id: 60, name: 'Coupons'),
      },
    );

class FakePos implements PosRepository {
  final saved = <(List<Payment>, double)>[];
  final made = <(String, String)>[];

  /// Whether each saved bill was sent suspended.
  final suspends = <bool>[];

  /// The server's stock check: short until the bill says to continue.
  bool stockShort = false;
  final confirmed = <bool>[];

  /// While set, a save waits for it (the server still working).
  Future<void>? hold;

  /// The request id of every call: one bill's tries share one.
  final requests = <String>[];

  /// Every call of saveBill, answered or not.
  int calls = 0;

  @override
  Future<(RpcResult, PosResult?)> saveBill(VoucherDraft bill, List<Payment> payments, {double redeemPoints = 0, bool suspend = false}) async {
    calls++;
    requests.add(bill.requestId);
    if (hold != null) await hold;
    confirmed.add(bill.confirmNegativeStock);
    if (stockShort && !bill.confirmNegativeStock) {
      return (const RpcResult(ok: false, confirm: 'You do not have enough stock for Prod. You have 0 stock left. Do you want to continue?'), null);
    }
    saved.add((payments, redeemPoints));
    suspends.add(suspend);
    final paid = payments.fold<double>(0, (t, p) => t + p.amount);
    return (
      const RpcResult(ok: true, id: 37),
      PosResult.fromJson({'id': 37, 'number': 'PS-26-27-0001', 'net': 1280, 'paid': paid, 'change': paid > 1280 ? paid - 1280 : 0, 'earned': 12, 'points': 12,
        'credit': payments.where((p) => p.mode == PayMode.credit).fold<double>(0, (t, p) => t + p.amount), 'suspended': suspend}),
    );
  }

  /// The customer's outstanding and limit the payment sheet reads.
  ({double outstanding, double limit}) credit = (outstanding: 0, limit: 0);

  @override
  Future<({double outstanding, double limit})> customerCredit(int customerId) async => credit;

  @override
  Future<List<PosCustomer>> customers(String query) async => [
        const PosCustomer(id: 40, name: 'Ravi Kumar', mobile: '9876543210', points: 12),
      ].where((c) => query.isEmpty || c.mobile.contains(query.replaceAll(' ', '')) || c.name.toLowerCase().contains(query.toLowerCase())).toList();

  @override
  Future<RpcResult> createCustomer(String name, String mobile, {String email = ''}) async {
    if (mobile.replaceAll(RegExp(r'\D'), '').endsWith('9876543210')) {
      return RpcResult.fromJson({'ok': false, 'errors': {'mobile': 'This mobile belongs to Ravi Kumar.'}});
    }
    made.add((name, mobile));
    return const RpcResult(ok: true, id: 41);
  }

  /// The bills a receipt of which was deleted (Entries › Receipt).
  Set<int> receiptsGone = {};

  @override
  Future<bool> receiptsDeleted(int id) async => receiptsGone.contains(id);

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Future<FakePos> pumpPayment(WidgetTester tester,
    {bool walkIn = false, bool upi = true, ({double outstanding, double limit})? credit, double net = 1280, bool editing = false}) async {
  tester.view.physicalSize = const Size(1080, 2400);
  tester.view.devicePixelRatio = 2.5;
  addTearDown(tester.view.reset);
  final repo = FakePos();
  if (credit != null) repo.credit = credit;
  await tester.pumpWidget(ProviderScope(
    overrides: [posRepositoryProvider.overrideWithValue(repo)],
    child: MaterialApp(
      home: Scaffold(
        body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: net, settings: pos(upi: upi), customerId: walkIn ? null : 40, editing: editing),
      ),
    ),
  ));
  await tester.pumpAndSettle();
  return repo;
}

void main() {
  group('a rate with the tax in becomes the rate the bill is saved with', () {
    double excl(double incl, int tax, {bool interState = false}) {
      final draft = VoucherDraft(type: VoucherTypes.pos)..placeOfSupplyId = interState ? 2 : 9;
      final line = DraftLine(product: const MasterOption(id: 1, name: 'P'), quantity: 1, taxId: tax);
      return exclusiveRate(incl, draft, settings, line, taxes: taxes, companyState: 9);
    }

    test('GST within the state (CGST + SGST)', () {
      expect(excl(1280, 2), 1000);
      expect(excl(118, 3), 100);
    });
    test('IGST across states, and cess', () {
      expect(excl(1280, 2, interState: true), 1000);
      expect(excl(1400, 4), 1000);
    });
    test('the bill then comes to the price with tax', () {
      final draft = VoucherDraft(type: VoucherTypes.pos)..placeOfSupplyId = 9;
      final line = DraftLine(product: const MasterOption(id: 1, name: 'P'), quantity: 3, taxId: 3);
      line.rate = exclusiveRate(118, draft, settings, line, taxes: taxes, companyState: 9);
      draft.lines.add(line);
      expect(draft.totals(settings, taxes: taxes, companyState: 9).net, 354);
    });
    test('no tax, or no rate: as it is', () {
      final draft = VoucherDraft(type: VoucherTypes.pos);
      expect(exclusiveRate(50, draft, settings, DraftLine(quantity: 1), taxes: taxes, companyState: 9), 50);
      expect(excl(0, 2), 0);
    });
    test('an edited bill shows its rates with the tax in again (inclusiveRate)', () {
      final draft = VoucherDraft(type: VoucherTypes.pos)..placeOfSupplyId = 9;
      DraftLine line(int tax) => DraftLine(product: const MasterOption(id: 1, name: 'P'), quantity: 1, taxId: tax);
      expect(inclusiveRate(1000, draft, settings, line(2), taxes: taxes, companyState: 9), 1280);
      expect(inclusiveRate(1000, draft, settings, line(4), taxes: taxes, companyState: 9), 1400);
      for (final shown in [118.0, 99.5, 1280.0]) {
        final stored = exclusiveRate(shown, draft, settings, line(3), taxes: taxes, companyState: 9);
        expect(inclusiveRate(stored, draft, settings, line(3), taxes: taxes, companyState: 9), closeTo(shown, .011));
      }
      expect(inclusiveRate(50, draft, settings, DraftLine(quantity: 1), taxes: taxes, companyState: 9), 50);
    });
  });

  test('POS Settings: previous dates and editing are off unless the server says on, and are sent back', () {
    final base = {'walkInId': 39, 'cash': {'id': 16, 'name': 'Cash'}};
    final off = PosSettings.fromJson(base);
    expect((off.backDate, off.allowEdit), (false, false));
    final on = PosSettings.fromJson({...base, 'backDate': true, 'allowEdit': true});
    expect((on.backDate, on.allowEdit), (true, true));
  });

  test('a saved bill opened to edit: its number, date, footer and payments', () {
    final b = PosBillForEdit.fromJson({
      'ok': true,
      'input': {
        'id': 7, 'number': 'PS-26-27-0007', 'date': '2026-11-10', 'partyId': 40, 'currencyId': 1, 'accountId': 27, 'updateStock': true,
        'footer': {'0': 50, '1': 12}, 'lines': [{'productId': 2, 'unitId': 22, 'quantity': 2, 'rate': 1000, 'taxId': 2, 'entries': {'fdisper': 5}}],
      },
      'customer': {'id': 40, 'name': 'Ravi Kumar', 'mobile': '9876543210', 'points': 30},
      'redeemed': 12,
      'payments': [{'mode': 'cash', 'amount': 1000, 'ref': ''}, {'mode': 'upi', 'amount': 1350, 'ref': 'UTR1'}],
    });
    expect((b.id, b.number, b.date, b.partyId), (7, 'PS-26-27-0007', DateTime(2026, 11, 10), 40));
    expect((b.footer(0), b.footer(1), b.footer(5)), (50, 12, 0));
    expect(b.customer?.points, 30);
    expect([for (final p in b.payments) (p.mode, p.amount, p.ref)], [(PayMode.cash, 1000, ''), (PayMode.upi, 1350, 'UTR1')]);
    expect(b.lines.single['quantity'], 2);
  });

  test('points: 1 for every ₹100 of net, none when switched off', () {
    expect(pos().pointsFor(1280), 12);
    final off = PosSettings(walkIn: pos().walkIn, accounts: pos().accounts, pointsPer: 0);
    expect(off.pointsFor(1280), 0);
    expect(pos(upi: false).takes(PayMode.upi), isFalse);
  });

  Map<PayMode, double> sent(FakePos repo) {
    final out = <PayMode, double>{};
    for (final p in repo.saved.single.$1) {
      out[p.mode] = (out[p.mode] ?? 0) + p.amount;
    }
    return out;
  }

  testWidgets('Suspend bill: only on an edited bill, sent suspended; not offered while points are used', (tester) async {
    await pumpPayment(tester);
    expect(find.byKey(const Key('paySuspend')), findsNothing, reason: 'a new sale is only saved');

    final repo = await pumpPayment(tester, editing: true);
    await tester.ensureVisible(find.byKey(const Key('paySuspend')));
    await tester.tap(find.byKey(const Key('paySuspend')));
    await tester.pumpAndSettle();
    expect(repo.suspends, [true]);

    await tester.pumpWidget(ProviderScope(
      key: UniqueKey(),
      overrides: [posRepositoryProvider.overrideWithValue(FakePos())],
      child: MaterialApp(
        home: Scaffold(
            body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: 1280, settings: pos(), customerId: 40, redeemPoints: 10, editing: true)),
      ),
    ));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.byKey(const Key('paySuspend')));
    expect(tester.widget<TextButton>(find.byKey(const Key('paySuspend'))).onPressed, isNull);
    expect(find.textContaining('A bill using points cannot be suspended'), findsOneWidget);
  });

  testWidgets('Use points on the payment sheet: the total and an untouched payment follow it; saved with the points', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakePos();
    final asked = <bool>[];
    final points = PayPoints(
      balance: 12,
      pointValue: 1,
      apply: (on) {
        asked.add(on);
        return (bill: VoucherDraft(type: VoucherTypes.pos), net: on ? 1268.0 : 1280.0, redeem: on ? 12.0 : 0.0);
      },
    );
    await tester.pumpWidget(ProviderScope(
      overrides: [posRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(home: Scaffold(body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: 1280, settings: pos(), customerId: 40, points: points))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Use points (12 = ₹12.00)'), findsOneWidget);
    expect(tester.widget<SwitchListTile>(find.byKey(const Key('payUsePoints'))).value, isFalse);

    await tester.tap(find.byKey(const Key('payUsePoints')));
    await tester.pumpAndSettle();
    expect(asked, [true]);
    expect(tester.widget<Text>(find.byKey(const Key('payNet'))).data, '₹1,268.00');
    expect(find.textContaining('12 points, −₹12.00'), findsOneWidget);
    expect(find.byKey(const Key('payRemaining')), findsNothing, reason: 'the untouched cash line follows the total');
    expect(find.text('Points used'), findsOneWidget);

    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect(repo.saved.single.$2, 12);
    expect(sent(repo), {PayMode.cash: 1268});

    await tester.pumpWidget(ProviderScope(
      key: UniqueKey(),
      overrides: [posRepositoryProvider.overrideWithValue(FakePos())],
      child: MaterialApp(home: Scaffold(body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: 1280, settings: pos(), customerId: 40))),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('payUsePoints')), findsNothing, reason: 'no points to offer');
  });

  test('a suspended bill: its status read, and POS Bills shows a Status column only then', () {
    Map<String, dynamic> row(int status) => {
          'hid': 1, 'vno': 'PS-1', 'fdate': '2026-11-11', 'customer': 'Walk-in Customer', 'mobile': '', 'taxable': 1000, 'cgst': 140, 'sgst': 140,
          'igst': 0, 'cess': 0, 'discount': 0, 'net': 1280, 'cash': 1280, 'upi': 0, 'card': 0, 'other': 0, 'coupon': 0, 'credit': 0,
          'change': 0, 'due': 0, 'earned': 0, 'redeemed': 0, 'status': status,
        };
    final suspended = PosBillRow.fromJson(row(1));
    expect(suspended.suspended, isTrue);
    expect(posBillsTable([PosBillRow.fromJson(row(0))], withTaxes: true).columns.map((c) => c.label), isNot(contains('Status')));
    final t = posBillsTable([suspended], withTaxes: true);
    expect(t.rows.single.last, 'Suspended');
    expect(PosResult.fromJson({'id': 1, 'number': 'PS-1', 'suspended': true}).suspended, isTrue);
    expect(PosBillForEdit.fromJson({'input': {'id': 1}, 'status': 1}).suspended, isTrue);
  });

  testWidgets('split payment: cash, UPI with its reference and a coupon (its number needed)', (tester) async {
    final repo = await pumpPayment(tester);
    expect(find.byKey(const Key('pay-line-0')), findsOneWidget, reason: 'the whole bill in cash to start');
    await tester.enterText(find.byKey(const Key('pay-line-0')), '500');
    await tester.pump();
    expect(find.byKey(const Key('payRemaining')), findsOneWidget);

    await tester.tap(find.byKey(const Key('payAdd')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('payAdd-card')), findsNothing, reason: 'no card account');
    await tester.tap(find.byKey(const Key('payAdd-upi')));
    await tester.pumpAndSettle();
    expect(tester.widget<TextField>(find.byKey(const Key('pay-line-1'))).controller!.text, '780.00', reason: 'what is left of the bill');
    await tester.enterText(find.byKey(const Key('pay-line-1')), '600');
    await tester.enterText(find.byKey(const Key('pay-ref-1')), 'UPI-A');
    await tester.tap(find.byKey(const Key('payAdd')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('payAdd-coupon')));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pump();
    expect(find.text('Enter the coupon number.'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('pay-ref-2')), 'GV-1001');
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect(sent(repo), {PayMode.cash: 500, PayMode.upi: 600, PayMode.coupon: 180});
    expect(repo.saved.single.$1.firstWhere((p) => p.mode == PayMode.upi).ref, 'UPI-A');
  });

  testWidgets('split evenly in 3: the last part takes the paise left over', (tester) async {
    final repo = await pumpPayment(tester);
    await tester.tap(find.byKey(const Key('paySplit')));
    await tester.pumpAndSettle();
    await tester.tap(find.byIcon(Icons.add).last);
    await tester.pump();
    expect(find.textContaining('3 parts'), findsOneWidget);
    await tester.tap(find.byKey(const Key('splitDo')));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect([for (final p in repo.saved.single.$1) p.amount], [426.66, 426.66, 426.68]);
  });

  testWidgets('credit: the rest on the customer, a warning over their credit limit', (tester) async {
    final repo = await pumpPayment(tester, credit: (outstanding: 1200, limit: 1500));
    await tester.enterText(find.byKey(const Key('pay-line-0')), '780');
    await tester.tap(find.byKey(const Key('payAdd')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('payAdd-credit')));
    await tester.pumpAndSettle();
    expect(find.textContaining('over the limit after this'), findsOneWidget);
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('overLimit')), findsOneWidget);
    expect(repo.saved, isEmpty, reason: 'not before it is confirmed');
    await tester.tap(find.byKey(const Key('overLimitGo')));
    await tester.pumpAndSettle();
    expect(sent(repo), {PayMode.cash: 780, PayMode.credit: 500});
  });

  testWidgets('walk-in: no credit, and paid in full', (tester) async {
    final repo = await pumpPayment(tester, walkIn: true);
    await tester.tap(find.byKey(const Key('payAdd')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('payAdd-credit')), findsNothing);
    await tester.tapAt(const Offset(5, 5));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('pay-line-0')), '500');
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pump();
    expect(find.textContaining('must be paid in full'), findsOneWidget);
    expect(repo.saved, isEmpty);
  });

  testWidgets('stock short (the stock check on): asked, and sold on yes', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakePos()..stockShort = true;
    await tester.pumpWidget(ProviderScope(
      overrides: [posRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(home: Scaffold(body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: 1280, settings: pos(), customerId: 40))),
    ));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('posStockConfirm')), findsOneWidget);
    expect(find.textContaining('You have 0 stock left'), findsOneWidget);
    expect(repo.saved, isEmpty);
    await tester.tap(find.byKey(const Key('posStockGo')));
    await tester.pumpAndSettle();
    expect(repo.confirmed, [false, true]);
    expect(repo.saved, hasLength(1));
    expect(repo.requests.toSet(), hasLength(1), reason: 'the retry after the stock question is the same request: one bill however often it arrives');
  });

  String change(WidgetTester tester) =>
      (tester.widget<Text>(find.descendant(of: find.byKey(const Key('payChange')), matching: find.byType(Text)).last)).data!;

  testWidgets('cash notes: the note handed over replaces the bill amount, more notes add; the balance to give back', (tester) async {
    await pumpPayment(tester, net: 320);
    for (final note in [10, 20, 50, 100, 200, 500]) {
      expect(find.byKey(Key('note-$note')), findsOneWidget);
    }
    await tester.tap(find.byKey(const Key('note-500')));
    await tester.pump();
    expect(change(tester), '₹180.00');
    await tester.tap(find.byKey(const Key('note-20')));
    await tester.pump();
    expect(change(tester), '₹200.00');
  });

  testWidgets('any other amount is typed: bill 6, 11 given, 5 back', (tester) async {
    await pumpPayment(tester, net: 6);
    await tester.enterText(find.byKey(const Key('pay-line-0')), '11');
    await tester.pump();
    expect(change(tester), '₹5.00');
  });

  testWidgets('change comes back from cash only', (tester) async {
    final repo = await pumpPayment(tester);
    await tester.tap(find.byKey(const Key('pay-mode-0')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('UPI').last);
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('pay-line-0')), '1300');
    await tester.pump();
    expect(find.byKey(const Key('payChange')), findsOneWidget);
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.pump();
    expect(find.textContaining('Change can only be given back from cash'), findsOneWidget);
    expect(repo.saved, isEmpty);
  });

  testWidgets('customer: found by mobile with points; a new one with a mobile in use is refused', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakePos();
    PosCustomer? chosen;
    await tester.pumpWidget(ProviderScope(
      overrides: [posRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(
        home: Builder(
          builder: (context) => Scaffold(
            body: TextButton(
              onPressed: () async => chosen = await showModalBottomSheet<PosCustomer>(context: context, isScrollControlled: true, builder: (_) => const CustomerSheet()),
              child: const Text('open'),
            ),
          ),
        ),
      ),
    ));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('posCustomerSearch')), '98765');
    await tester.pumpAndSettle();
    expect(find.text('Ravi Kumar'), findsOneWidget);
    expect(find.text('12'), findsOneWidget, reason: 'his points');

    await tester.tap(find.byKey(const Key('posNewCustomer')));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('posCustomerMobile')), '9876543210');
    await tester.enterText(find.byKey(const Key('posCustomerName')), 'Another');
    await tester.tap(find.byKey(const Key('posSaveCustomer')));
    await tester.pumpAndSettle();
    expect(find.text('This mobile belongs to Ravi Kumar.'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('posCustomerMobile')), '9123456780');
    await tester.tap(find.byKey(const Key('posSaveCustomer')));
    await tester.pumpAndSettle();
    expect(repo.made, [('Another', '9123456780')]);
    expect(chosen?.id, 41);
  });
}
