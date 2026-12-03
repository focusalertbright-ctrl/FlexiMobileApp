import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/errors/error_message.dart';
import 'package:manishee/core/format.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/subscription/subscription.dart';
import 'package:manishee/features/subscription/subscription_screens.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

const plans = [
  {'plan': 'standard', 'title': 'Standard', 'price': 250, 'yearlyPrice': 2700, 'limit': 1000},
  {'plan': 'professional', 'title': 'Professional', 'price': 850, 'yearlyPrice': 9180, 'limit': 3500},
  {'plan': 'enterprise', 'title': 'Enterprise', 'price': 1400, 'yearlyPrice': 15120, 'limit': 6000},
  {'plan': 'unlimited', 'title': 'Unlimited', 'price': 3500, 'yearlyPrice': 37800, 'limit': -1},
];

Map<String, dynamic> statusJson({
  String plan = 'trial',
  String status = 'active',
  Duration trialLeft = const Duration(days: 20),
  int limit = -1,
  int used = 0,
  bool canWrite = true,
  Map<String, dynamic>? pending,
  Map<String, dynamic>? next,
  String upiId = 'manishee@okicici',
  String cycle = 'monthly',
  String? paidUntil,
}) =>
    {
      'plan': plan,
      'planTitle': plan == 'trial' ? 'Free Trial' : 'Standard',
      'status': status,
      'trialEndsAt': DateTime.now().add(trialLeft).toUtc().toIso8601String(),
      'periodStart': null,
      'periodEnd': null,
      'paidUntil': paidUntil,
      'cycle': cycle,
      'next': next,
      'limit': limit,
      'used': used,
      'canWrite': canWrite,
      'exempt': false,
      'readOnlyMessage': canWrite ? null : readOnlyText,
      'canPay': true,
      'pending': pending,
      'last': null,
      'plans': plans,
      'upiId': upiId,
      'upiName': 'Manishee Billing',
    };

class FakeSubscriptions implements SubscriptionRepository {
  FakeSubscriptions(this.json);

  Map<String, dynamic> json;
  final submitted = <(String, String)>[];
  final cycles = <BillingCycle>[];

  @override
  Future<SubscriptionStatus> status() async => SubscriptionStatus.fromJson(json);

  @override
  Future<RpcResult> submitPayment(String plan, String utr, {BillingCycle cycle = BillingCycle.monthly}) async {
    if (utr.length < 6) return RpcResult.fromJson({'ok': false, 'errors': {'utr': 'Enter the UPI transaction reference (UTR), as your payment app shows it.'}});
    submitted.add((plan, utr));
    cycles.add(cycle);
    json = statusJson(status: 'pending_verification', canWrite: false, trialLeft: const Duration(days: -1),
        pending: {'id': 'p1', 'plan': plan, 'cycle': cycle.key, 'amount': cycle == BillingCycle.yearly ? 2700 : 250, 'utr': utr,
          'createdAt': DateTime.now().toIso8601String()});
    return RpcResult.fromJson({'ok': true});
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Widget app(FakeSubscriptions repo, Widget home) => ProviderScope(
      overrides: [
        subscriptionRepositoryProvider.overrideWithValue(repo),
        activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-1', name: 'MK Solutions', role: 'owner')),
      ],
      child: MaterialApp(home: home),
    );

void main() {
  test('the status reads the server\'s answer', () {
    final s = SubscriptionStatus.fromJson(statusJson(plan: 'standard', limit: 1000, used: 1000, trialLeft: const Duration(days: -3)));
    expect(s.limitReached, isTrue);
    expect(s.onTrial, isFalse);
    expect(s.plans.map((p) => p.title), ['Standard', 'Professional', 'Enterprise', 'Unlimited']);
    expect(s.planNamed('unlimited')!.unlimited, isTrue);
    expect(SubscriptionStatus.fromJson(statusJson()).trialDaysLeft, inInclusiveRange(19, 20));
  });

  test('a payment during the trial starts its month when the trial ends', () {
    final s = SubscriptionStatus.fromJson(statusJson(trialLeft: const Duration(days: 10)));
    final (from, to) = billingPeriod(s);
    expect(from.difference(s.trialEndsAt).inSeconds.abs(), lessThan(2));
    expect(to.month, (from.month % 12) + 1);
  });

  test('yearly prices: 10% off twelve months', () {
    final s = SubscriptionStatus.fromJson(statusJson());
    expect([for (final p in s.plans) (p.priceFor(BillingCycle.monthly), p.priceFor(BillingCycle.yearly), p.yearlySaving)],
        [(250, 2700, 300), (850, 9180, 1020), (1400, 15120, 1680), (3500, 37800, 4200)]);
  });

  test('a month or a year on: the day kept, else the month\'s last day', () {
    expect(addMonths(DateTime(2027, 1, 31, 10), 1), DateTime(2027, 2, 28, 10));
    expect(addMonths(DateTime(2028, 1, 31), 1), DateTime(2028, 2, 29), reason: 'leap year');
    expect(addMonths(DateTime(2028, 2, 29), 12), DateTime(2029, 2, 28));
    expect(addMonths(DateTime(2026, 12, 31, 23, 30), 1), DateTime(2027, 1, 31, 23, 30));
    expect(addMonths(DateTime(2026, 10, 24, 15), 12), DateTime(2027, 10, 24, 15));
    expect(BillingCycle.yearly.periodEnd(DateTime(2026, 3, 31)), DateTime(2027, 3, 31));
    expect(BillingCycle.monthly.periodEnd(DateTime(2026, 3, 31)), DateTime(2026, 4, 30));
  });

  test('a year bought in the trial starts when the trial ends; one bought ahead starts after the last one bought', () {
    final trial = SubscriptionStatus.fromJson(statusJson(trialLeft: const Duration(days: 10)));
    final (from, to) = billingPeriod(trial, BillingCycle.yearly);
    expect(from.difference(trial.trialEndsAt).inSeconds.abs(), lessThan(2));
    expect(to, addMonths(from, 12));

    final paid = DateTime.now().add(const Duration(days: 200));
    final ahead = SubscriptionStatus.fromJson(statusJson(plan: 'standard', cycle: 'yearly', limit: 1000, trialLeft: const Duration(days: -100),
        paidUntil: paid.toUtc().toIso8601String()));
    final (from2, to2) = billingPeriod(ahead);
    expect(from2.difference(paid).inSeconds.abs(), lessThan(2), reason: 'no day paid for is lost');
    expect(to2, addMonths(from2, 1));

    final lapsed = SubscriptionStatus.fromJson(statusJson(plan: 'standard', limit: 1000, trialLeft: const Duration(days: -100),
        paidUntil: DateTime.now().subtract(const Duration(days: 5)).toUtc().toIso8601String()));
    expect(billingPeriod(lapsed).$1.difference(DateTime.now()).inSeconds.abs(), lessThan(2), reason: 'lapsed: from today');
  });

  test('the transaction limit of each plan: stopped at it, not before; Unlimited and the trial never', () {
    for (final (plan, limit) in [('standard', 1000), ('professional', 3500), ('enterprise', 6000)]) {
      for (final cycle in ['monthly', 'yearly']) {
        SubscriptionStatus at(int used) =>
            SubscriptionStatus.fromJson(statusJson(plan: plan, cycle: cycle, limit: limit, used: used, trialLeft: const Duration(days: -1)));
        expect(at(limit - 1).limitReached, isFalse, reason: '$plan $cycle: ${limit - 1} used');
        expect(at(limit).limitReached, isTrue, reason: '$plan $cycle: $limit used');
        expect(at(limit + 5).limitReached, isTrue, reason: '$plan $cycle: over');
        expect(at(limit).cycle.key, cycle);
      }
    }
    expect(SubscriptionStatus.fromJson(statusJson(plan: 'unlimited', limit: -1, used: 100000, trialLeft: const Duration(days: -1))).limitReached, isFalse);
    expect(SubscriptionStatus.fromJson(statusJson(limit: -1, used: 100000)).limitReached, isFalse, reason: 'the trial');
    expect(transactionsText(1000), '1,000 transactions / month');
    expect(transactionsText(-1), 'Unlimited transactions');
  });

  for (final (plan, limit) in [('standard', 1000), ('professional', 3500), ('enterprise', 6000)]) {
    testWidgets('$plan yearly at $limit: a new transaction is stopped; at ${limit - 1} it goes on', (tester) async {
      var entered = <bool>[];
      Widget screen(FakeSubscriptions repo) => app(repo, Builder(builder: (context) => TextButton(onPressed: () async => entered.add(await ensureCanEnter(context)), child: const Text('New'))));
      await tester.pumpWidget(screen(FakeSubscriptions(statusJson(plan: plan, cycle: 'yearly', limit: limit, used: limit - 1, trialLeft: const Duration(days: -1)))));
      await tester.tap(find.text('New'));
      await tester.pumpAndSettle();
      expect(entered, [true]);

      await tester.pumpWidget(const SizedBox());
      entered = [];
      await tester.pumpWidget(screen(FakeSubscriptions(statusJson(plan: plan, cycle: 'yearly', limit: limit, used: limit, trialLeft: const Duration(days: -1)))));
      await tester.tap(find.text('New'));
      await tester.pumpAndSettle();
      expect(find.text(limitText(limit, limit)), findsOneWidget);
      await tester.tap(find.text('Not now'));
      await tester.pumpAndSettle();
      expect(entered, [false]);
    });
  }

  test('the UPI link for a year: the yearly amount, and the note says so', () {
    final s = SubscriptionStatus.fromJson(statusJson());
    final uri = Uri.parse(upiLink(s, s.plans.first, 'MK Solutions', BillingCycle.yearly));
    expect(uri.queryParameters['am'], '2700.00');
    expect(uri.queryParameters['tn'], 'Flexi-Billing Lite Standard plan (yearly) - MK Solutions');
  });

  testWidgets('a plan bought ahead shows on the summary', (tester) async {
    final start = DateTime.now().add(const Duration(days: 10));
    final repo = FakeSubscriptions(statusJson(next: {'plan': 'standard', 'planTitle': 'Standard', 'cycle': 'yearly',
      'start': start.toUtc().toIso8601String(), 'end': addMonths(start, 12).toUtc().toIso8601String()}));
    await tester.pumpWidget(app(repo, const PlansScreen()));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('nextPeriod')), findsOneWidget);
    expect(find.textContaining('Then Standard · Yearly from'), findsOneWidget);
  });

  testWidgets('yearly: the prices a year with the saving; pay the yearly amount for a year', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakeSubscriptions(statusJson(trialLeft: const Duration(days: 10)));
    await tester.pumpWidget(app(repo, const PlansScreen()));
    await tester.pumpAndSettle();
    expect(find.text('₹250 / month', findRichText: true), findsOneWidget);
    expect(find.byKey(const Key('saving-standard')), findsNothing);

    await tester.tap(find.text('Yearly · save 10%'));
    await tester.pumpAndSettle();
    expect(find.text('₹2,700 / year', findRichText: true), findsOneWidget);
    expect(find.text('₹225 a month · save ₹300 (10%)'), findsOneWidget);
    await tester.scrollUntilVisible(find.byKey(const Key('plan-unlimited')), 200, scrollable: find.byType(Scrollable).first);
    expect(find.text('₹37,800 / year', findRichText: true), findsOneWidget);
    await tester.scrollUntilVisible(find.byKey(const Key('plan-standard')), -200, scrollable: find.byType(Scrollable).first);

    await tester.tap(find.descendant(of: find.byKey(const Key('plan-standard')), matching: find.text('Choose')));
    await tester.pumpAndSettle();
    expect(find.text('Yearly (12 months, 10% off)'), findsOneWidget);
    expect(find.text('−₹300.00'), findsOneWidget);
    expect(find.text('₹2,700.00'), findsOneWidget);
    expect(find.text('Pay ₹2,700.00 with UPI app'), findsOneWidget);
    final trialEnd = SubscriptionStatus.fromJson(repo.json).trialEndsAt;
    final end = addMonths(trialEnd, 12).subtract(const Duration(days: 1));
    expect(find.descendant(of: find.byKey(const Key('payPeriod')), matching: find.text('${day(trialEnd)} to ${day(end)}')), findsOneWidget,
        reason: 'a year from the end of the trial');

    await tester.scrollUntilVisible(find.byKey(const Key('utr')), 200, scrollable: find.byType(Scrollable).first);
    await tester.enterText(find.byKey(const Key('utr')), '412345678902');
    await tester.ensureVisible(find.byKey(const Key('submitPayment')));
    await tester.tap(find.byKey(const Key('submitPayment')));
    await tester.pumpAndSettle();
    expect(repo.submitted, [('standard', '412345678902')]);
    expect(repo.cycles, [BillingCycle.yearly]);
    await tester.tap(find.text('OK'));
    await tester.pumpAndSettle();
    expect(find.textContaining('Standard · Yearly · ₹2,700.00'), findsOneWidget, reason: 'the payment waiting, yearly');
  });

  testWidgets('discounts set by the administrator: 5% monthly and 15% yearly show on the plans and the payment', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    // As app.subscription_plans_json sends them: the prices with the discounts off (to the rupee), the list price and both discounts.
    final json = statusJson(trialLeft: const Duration(days: 10))
      ..['plans'] = [
        {'plan': 'standard', 'title': 'Standard', 'price': 238, 'yearlyPrice': 2550, 'listPrice': 250, 'monthlyDiscount': 5, 'yearlyDiscount': 15, 'limit': 1000},
        {'plan': 'unlimited', 'title': 'Unlimited', 'price': 3325, 'yearlyPrice': 35700, 'listPrice': 3500, 'monthlyDiscount': 5, 'yearlyDiscount': 15, 'limit': -1},
      ];
    final repo = FakeSubscriptions(json);
    await tester.pumpWidget(app(repo, const PlansScreen()));
    await tester.pumpAndSettle();
    expect(find.text('Monthly · save 5%'), findsOneWidget);
    expect(find.text('Yearly · save 15%'), findsOneWidget);
    expect(find.text('₹238 / month', findRichText: true), findsOneWidget);
    expect(find.text('Was ₹250 · save ₹12 (5%)'), findsOneWidget);

    await tester.tap(find.text('Yearly · save 15%'));
    await tester.pumpAndSettle();
    expect(find.text('₹2,550 / year', findRichText: true), findsOneWidget);
    expect(find.textContaining('save ₹450 (15%)'), findsOneWidget);

    await tester.tap(find.text('Monthly · save 5%'));
    await tester.pumpAndSettle();
    await tester.tap(find.descendant(of: find.byKey(const Key('plan-standard')), matching: find.text('Choose')));
    await tester.pumpAndSettle();
    expect(find.text('Monthly · 5% off'), findsOneWidget);
    expect(find.text('Discount 5%'), findsOneWidget);
    expect(find.text('−₹12.00'), findsOneWidget);
    expect(find.text('Pay ₹238.00 with UPI app'), findsOneWidget);
  });

  test('no discount: no saving line, and the cycle named alone', () {
    const p = Plan(plan: 'standard', title: 'Standard', price: 250, yearlyPrice: 3000, listPrice: 250, limit: 1000);
    expect(p.savingFor(BillingCycle.monthly), 0);
    expect(p.savingFor(BillingCycle.yearly), 0);
    expect(cycleLabel(BillingCycle.yearly, 0), 'Yearly');
    expect(billingText(BillingCycle.yearly, 0), 'Yearly (12 months)');
    expect(billingText(BillingCycle.monthly, 7.5), 'Monthly · 7.5% off');
  });

  test('the UPI link carries the payee, amount and note', () {
    final s = SubscriptionStatus.fromJson(statusJson());
    final uri = Uri.parse(upiLink(s, s.plans.first, 'MK Solutions'));
    expect(uri.scheme, 'upi');
    expect(uri.queryParameters, {'pa': 'manishee@okicici', 'pn': 'Manishee Billing', 'am': '250.00', 'cu': 'INR', 'tn': 'Flexi-Billing Lite Standard plan - MK Solutions'});
  });

  testWidgets('read-only: the banner, and a new entry is stopped with the upgrade prompt', (tester) async {
    final repo = FakeSubscriptions(statusJson(status: 'trial_expired', canWrite: false, trialLeft: const Duration(days: -1)));
    var entered = false;
    await tester.pumpWidget(app(
      repo,
      Scaffold(
        body: Column(children: [
          const SubscriptionBanner(),
          Builder(builder: (context) => TextButton(onPressed: () async => entered = await ensureCanEnter(context), child: const Text('New'))),
        ]),
      ),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('bannerReadOnly')), findsOneWidget);
    // The day it ended, then why it is read-only.
    expect(find.textContaining(RegExp(r'^Your free trial expired on .+\. ' + RegExp.escape(readOnlyText) + r'$')), findsOneWidget);

    await tester.tap(find.text('New'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('upgradePrompt')), findsOneWidget);
    await tester.tap(find.byKey(const Key('seePlans')));
    await tester.pumpAndSettle();
    expect(entered, isFalse);
    expect(find.byType(PlansScreen), findsOneWidget);
  });

  testWidgets('plans off (Administrator › Payments): the read-only alert stays, with no way to the plans', (tester) async {
    final repo = FakeSubscriptions({...statusJson(status: 'trial_expired', canWrite: false, trialLeft: const Duration(days: -1)), 'plansEnabled': false});
    var entered = true;
    await tester.pumpWidget(app(
      repo,
      Scaffold(
        body: Column(children: [
          const SubscriptionBanner(),
          Builder(builder: (context) => TextButton(onPressed: () async => entered = await ensureCanEnter(context), child: const Text('New'))),
        ]),
      ),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('bannerReadOnly')), findsOneWidget);
    expect(find.text('Upgrade'), findsNothing);

    await tester.tap(find.text('New'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('upgradePrompt')), findsOneWidget);
    expect(find.byKey(const Key('seePlans')), findsNothing);
    await tester.tap(find.text('OK'));
    await tester.pumpAndSettle();
    expect(entered, isFalse);
    expect(find.byType(PlansScreen), findsNothing);
  });

  testWidgets('plans off: no "Choose plan" as the trial ends; on (the default): it shows', (tester) async {
    final ending = statusJson(trialLeft: const Duration(days: 3));
    expect(SubscriptionStatus.fromJson(ending).plansEnabled, isTrue);
    await tester.pumpWidget(app(FakeSubscriptions({...ending, 'plansEnabled': false}), const Scaffold(body: SubscriptionBanner())));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('bannerTrial')), findsNothing);
    expect(find.text('Choose plan'), findsNothing);

    await tester.pumpWidget(const SizedBox());
    await tester.pumpWidget(app(FakeSubscriptions(ending), const Scaffold(body: SubscriptionBanner())));
    await tester.pumpAndSettle();
    expect(find.text('Choose plan'), findsOneWidget);
  });

  testWidgets('at the month\'s limit a new transaction is stopped', (tester) async {
    final repo = FakeSubscriptions(statusJson(plan: 'standard', limit: 1000, used: 1000, trialLeft: const Duration(days: -1)));
    await tester.pumpWidget(app(repo, Builder(builder: (context) => TextButton(onPressed: () => ensureCanEnter(context), child: const Text('New')))));
    await tester.tap(find.text('New'));
    await tester.pumpAndSettle();
    expect(find.text(limitText(1000, 1000)), findsOneWidget);
  });

  testWidgets('choose a plan, see the QR and link, send the UTR: verification pending', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakeSubscriptions(statusJson(status: 'trial_expired', canWrite: false, trialLeft: const Duration(days: -1)));
    await tester.pumpWidget(app(repo, const PlansScreen()));
    await tester.pumpAndSettle();
    for (final p in ['standard', 'professional', 'enterprise', 'unlimited']) {
      await tester.scrollUntilVisible(find.byKey(Key('plan-$p')), 200, scrollable: find.byType(Scrollable).first);
      expect(find.byKey(Key('plan-$p')), findsOneWidget);
    }
    await tester.scrollUntilVisible(find.byKey(const Key('plan-standard')), -200, scrollable: find.byType(Scrollable).first);
    await tester.tap(find.descendant(of: find.byKey(const Key('plan-standard')), matching: find.text('Choose')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('upiQr')), findsOneWidget);
    expect(find.byKey(const Key('payWithUpi')), findsOneWidget);
    expect(find.text('₹250.00'), findsOneWidget);

    await tester.scrollUntilVisible(find.byKey(const Key('utr')), 200, scrollable: find.byType(Scrollable).first);
    await tester.enterText(find.byKey(const Key('utr')), '12');
    await tester.ensureVisible(find.byKey(const Key('submitPayment')));
    await tester.tap(find.byKey(const Key('submitPayment')));
    await tester.pumpAndSettle();
    expect(find.textContaining('Enter the UPI transaction reference'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('utr')), '412345678901');
    await tester.tap(find.byKey(const Key('submitPayment')));
    await tester.pumpAndSettle();
    expect(repo.submitted, [('standard', '412345678901')]);
    expect(repo.cycles, [BillingCycle.monthly], reason: 'monthly unless Yearly is chosen');
    expect(find.text(pendingText), findsOneWidget);
    await tester.tap(find.text('OK'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('pendingNote')), findsOneWidget, reason: 'back on the plans, the payment waits');
  });

  testWidgets('without a UPI ID set, no QR is offered', (tester) async {
    final repo = FakeSubscriptions(statusJson(upiId: ''));
    await tester.pumpWidget(app(repo, PaymentScreen(plan: SubscriptionStatus.fromJson(statusJson()).plans.first)));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('paymentsNotSetUp')), findsOneWidget);
    expect(find.byKey(const Key('upiQr')), findsNothing);
  });

  testWidgets('a save the server refuses for the subscription is passed to the home shell', (tester) async {
    await tester.pumpWidget(const MaterialApp(home: SizedBox()));
    final message = errorMessage(const PostgrestException(message: 'Monthly transaction limit reached (1000/1000).', code: 'MNQ01'));
    expect(message, 'Monthly transaction limit reached (1000/1000).');
    await tester.pump();
    expect(subscriptionRefusals.value?.limitReached, isTrue);
    expect(errorMessage(const PostgrestException(message: 'x', code: '42501')), 'You do not have access to this company.');
  });

  test('the plan name and the day access runs to, shown to the customer', () {
    final trialEnd = DateTime(2027, 1, 10);
    SubscriptionStatus st(String plan, {DateTime? periodEnd, DateTime? paidUntil}) => SubscriptionStatus(
        plan: plan, planTitle: plan == 'trial' ? 'Trial' : 'Standard', status: 'active', trialEndsAt: trialEnd,
        limit: -1, used: 0, canWrite: true, periodEnd: periodEnd, paidUntil: paidUntil);
    expect(planName(st('trial')), 'Free Trial');
    expect(planName(st('standard')), 'Standard');
    expect(planEndsOn(st('trial')), trialEnd);
    // On the trial with a month bought ahead: access runs to the end of that month.
    expect(planEndsOn(st('trial', paidUntil: DateTime(2027, 2, 10))), DateTime(2027, 2, 10));
    expect(planEndsOn(st('standard', periodEnd: DateTime(2027, 3, 1))), DateTime(2027, 3, 1));
    expect(planEndsOn(st('standard', periodEnd: DateTime(2027, 3, 1), paidUntil: DateTime(2027, 4, 1))), DateTime(2027, 4, 1));
  });

  testWidgets('the banner says the plan expiry from 10 days before, and after it', (tester) async {
    Future<void> show(Map<String, dynamic> json) async {
      await tester.pumpWidget(app(FakeSubscriptions(json), const Scaffold(body: SubscriptionBanner())));
      await tester.pumpAndSettle();
    }

    await show(statusJson(trialLeft: const Duration(days: 12)));
    expect(find.byKey(const Key('bannerTrial')), findsNothing);
    await show(statusJson(trialLeft: const Duration(days: 9, hours: 12)));
    expect(find.byKey(const Key('bannerTrial')), findsOneWidget);
    expect(find.textContaining('Your free trial expires on'), findsOneWidget);
    expect(find.textContaining('9 days left'), findsOneWidget);
    // Expired, still allowed to enter (a grace): the day it ended.
    await show(statusJson(trialLeft: const Duration(days: -2)));
    expect(find.byKey(const Key('bannerExpired')), findsOneWidget);
    expect(find.textContaining('Your free trial expired on'), findsOneWidget);
  });
}
