import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart' show PostgrestException;

import '../../app/brand.dart';
import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../company/application/company_providers.dart';

// The company's subscription (supabase/migrations/20261209000100_subscriptions.sql, 20261221000100_yearly_billing.sql,
// 20270103000100_plan_discounts.sql): a 30-day trial, then a paid plan a month or a year at a time, each cycle at the
// discount the platform administrator sets (0% monthly and 10% yearly to start), paid by UPI and approved by the
// platform administrator. The transaction limit is a month's, whichever the billing.

/// Paid for a month or for a year.
enum BillingCycle {
  monthly('monthly', 'Monthly', 'month'),
  yearly('yearly', 'Yearly', 'year');

  const BillingCycle(this.key, this.label, this.unit);

  final String key, label;

  /// "month" / "year": what a price is for.
  final String unit;

  static BillingCycle of(Object? key) => key == 'yearly' ? yearly : monthly;

  /// The end of a period of this cycle starting at [start] (Jan 31 + a month = Feb 28; Feb 29 + a year = Feb 28).
  DateTime periodEnd(DateTime start) => addMonths(start, this == yearly ? 12 : 1);
}

/// [d] [months] months on, the day kept or the month's last day when it has fewer.
DateTime addMonths(DateTime d, int months) {
  final first = DateTime(d.year, d.month + months);
  final last = DateTime(first.year, first.month + 1, 0).day;
  return DateTime(first.year, first.month, d.day > last ? last : d.day, d.hour, d.minute, d.second);
}

/// A paid plan: its price a month and a year (each discount taken off), and transactions a month (-1: unlimited).
class Plan {
  const Plan(
      {required this.plan,
      required this.title,
      required this.price,
      required this.limit,
      double? yearlyPrice,
      double? listPrice,
      this.monthlyDiscount = 0,
      double? yearlyDiscount})
      : yearlyPrice = yearlyPrice ?? price * 12,
        listPrice = listPrice ?? price,
        yearlyDiscount = yearlyDiscount ?? 0;

  factory Plan.fromJson(Map<String, dynamic> j) => Plan(
        plan: '${j['plan']}',
        title: '${j['title']}',
        price: (j['price'] as num).toDouble(),
        yearlyPrice: (j['yearlyPrice'] as num?)?.toDouble(),
        listPrice: (j['listPrice'] as num?)?.toDouble(),
        monthlyDiscount: (j['monthlyDiscount'] as num?)?.toDouble() ?? 0,
        // Without it (an older server), the percentage the yearly price is below twelve months.
        yearlyDiscount: (j['yearlyDiscount'] as num?)?.toDouble() ?? _percentOff((j['price'] as num).toDouble() * 12, (j['yearlyPrice'] as num?)?.toDouble()),
        limit: (j['limit'] as num).toInt(),
      );

  final String plan;
  final String title;

  /// A month's price and a year's, each with its cycle's discount taken off.
  final double price, yearlyPrice;

  /// A month's price before any discount.
  final double listPrice;

  /// The percentage off monthly and off yearly billing (Administrator › Payments › Discounts).
  final double monthlyDiscount, yearlyDiscount;
  final int limit;

  bool get unlimited => limit < 0;

  double priceFor(BillingCycle c) => c == BillingCycle.yearly ? yearlyPrice : price;

  double discountFor(BillingCycle c) => c == BillingCycle.yearly ? yearlyDiscount : monthlyDiscount;

  /// The price of the cycle before its discount: a month's, or twelve months'.
  double listPriceFor(BillingCycle c) => c == BillingCycle.yearly ? listPrice * 12 : listPrice;

  /// What the cycle's discount takes off.
  double savingFor(BillingCycle c) => listPriceFor(c) - priceFor(c);

  /// What a year costs less than twelve months at the list price.
  double get yearlySaving => savingFor(BillingCycle.yearly);
}

double _percentOff(double list, double? price) => price == null || list <= 0 ? 0 : ((1 - price / list) * 1000).round() / 10;

/// 10, 7.5: a discount as it is said.
String percentText(double v) => v == v.roundToDouble() ? v.toStringAsFixed(0) : v.toStringAsFixed(1);

/// A payment sent for a plan: waiting for verification, or (the last one) approved / rejected with a note.
class PaymentInfo {
  const PaymentInfo(
      {required this.plan, required this.amount, required this.utr, this.cycle = BillingCycle.monthly, this.status = 'pending', this.note = '', this.at});

  factory PaymentInfo.fromJson(Map<String, dynamic> j) => PaymentInfo(
        plan: '${j['plan']}',
        cycle: BillingCycle.of(j['cycle']),
        amount: (j['amount'] as num).toDouble(),
        utr: '${j['utr']}',
        status: '${j['status'] ?? 'pending'}',
        note: '${j['note'] ?? ''}',
        at: _time(j['reviewedAt'] ?? j['createdAt']),
      );

  final String plan, utr, status, note;
  final BillingCycle cycle;
  final double amount;
  final DateTime? at;
}

/// A period bought ahead: the plan that takes over on [start] (when the trial or the period before ends).
class NextPeriod {
  const NextPeriod({required this.plan, required this.planTitle, required this.cycle, required this.start, required this.end});

  factory NextPeriod.fromJson(Map<String, dynamic> j) => NextPeriod(
        plan: '${j['plan']}',
        planTitle: '${j['planTitle'] ?? j['plan']}',
        cycle: BillingCycle.of(j['cycle']),
        start: _time(j['start'])!,
        end: _time(j['end'])!,
      );

  final String plan, planTitle;
  final BillingCycle cycle;
  final DateTime start, end;
}

DateTime? _time(Object? v) => v == null ? null : DateTime.tryParse('$v')?.toLocal();

class SubscriptionStatus {
  const SubscriptionStatus({
    required this.plan,
    required this.planTitle,
    required this.status,
    required this.trialEndsAt,
    required this.limit,
    required this.used,
    required this.canWrite,
    this.periodStart,
    this.periodEnd,
    this.paidUntil,
    this.cycle = BillingCycle.monthly,
    this.next,
    this.exempt = false,
    this.readOnlyMessage,
    this.canPay = false,
    this.pending,
    this.last,
    this.plans = const [],
    this.upiId = '',
    this.upiName = '',
    this.plansEnabled = true,
  });

  factory SubscriptionStatus.fromJson(Map<String, dynamic> j) => SubscriptionStatus(
        plan: '${j['plan']}',
        planTitle: '${j['planTitle'] ?? j['plan']}',
        status: '${j['status']}',
        trialEndsAt: _time(j['trialEndsAt']) ?? DateTime.now(),
        periodStart: _time(j['periodStart']),
        periodEnd: _time(j['periodEnd']),
        paidUntil: _time(j['paidUntil']),
        cycle: BillingCycle.of(j['cycle']),
        next: j['next'] is Map ? NextPeriod.fromJson(Map<String, dynamic>.from(j['next'] as Map)) : null,
        limit: (j['limit'] as num?)?.toInt() ?? -1,
        used: (j['used'] as num?)?.toInt() ?? 0,
        canWrite: j['canWrite'] == true,
        exempt: j['exempt'] == true,
        readOnlyMessage: j['readOnlyMessage'] as String?,
        canPay: j['canPay'] == true,
        pending: j['pending'] is Map ? PaymentInfo.fromJson(Map<String, dynamic>.from(j['pending'] as Map)) : null,
        last: j['last'] is Map ? PaymentInfo.fromJson(Map<String, dynamic>.from(j['last'] as Map)) : null,
        plans: [for (final p in (j['plans'] as List? ?? const [])) Plan.fromJson(Map<String, dynamic>.from(p as Map))],
        upiId: '${j['upiId'] ?? ''}'.trim(),
        upiName: '${j['upiName'] ?? ''}'.trim(),
        plansEnabled: j['plansEnabled'] != false,
      );

  /// trial, standard, professional, enterprise, unlimited.
  final String plan, planTitle;

  /// active, trial_expired, expired, pending_verification, cancelled.
  final String status;
  final DateTime trialEndsAt;

  /// The running (or last) paid period, and the end of the last one bought (a period bought ahead included).
  final DateTime? periodStart, periodEnd, paidUntil;

  /// How the running plan is billed.
  final BillingCycle cycle;

  /// A period bought ahead, waiting to start.
  final NextPeriod? next;

  /// Transactions this month and the month's limit (-1: unlimited, as in the trial).
  final int limit, used;

  /// Whether data may be entered now; [readOnlyMessage] says why not.
  final bool canWrite;

  /// The platform administrator: never stopped.
  final bool exempt;
  final String? readOnlyMessage;

  /// The owner or an admin of the company: may pay for a plan.
  final bool canPay;
  final PaymentInfo? pending, last;
  final List<Plan> plans;

  /// Where payments go (set by the platform administrator); blank until set.
  final String upiId, upiName;

  /// The platform administrator offers the plans (Administrator › Payments › Plans); off, the app hides them.
  final bool plansEnabled;

  bool get onTrial => DateTime.now().isBefore(trialEndsAt);
  bool get unlimited => limit < 0;
  bool get limitReached => !exempt && !unlimited && used >= limit;

  /// Whole days of the trial left (0 on its last day), or null when it is over.
  int? get trialDaysLeft => onTrial ? trialEndsAt.difference(DateTime.now()).inDays : null;

  /// Days of the paid month left, or null without one.
  int? get periodDaysLeft => periodEnd != null && DateTime.now().isBefore(periodEnd!) ? periodEnd!.difference(DateTime.now()).inDays : null;

  Plan? planNamed(String name) => plans.where((p) => p.plan == name).firstOrNull;
}

/// "Free Trial", "Standard": the customer's plan as Home and More show it.
String planName(SubscriptionStatus s) => s.plan == 'trial' ? 'Free Trial' : s.planTitle;

/// The day access runs to: the end of the trial or of the last period paid for (one bought ahead included),
/// whichever is later; null when neither is known.
DateTime? planEndsOn(SubscriptionStatus s) {
  final paid = s.paidUntil ?? (s.plan != 'trial' ? s.periodEnd : null);
  final trial = s.plan == 'trial' || paid == null ? s.trialEndsAt : null;
  if (paid == null) return trial;
  if (trial == null) return paid;
  return paid.isAfter(trial) ? paid : trial;
}

/// The month or year a payment buys, as the server will give it on approval: from the end of the trial or of the
/// last period bought (a period bought ahead included), else today.
(DateTime, DateTime) billingPeriod(SubscriptionStatus s, [BillingCycle cycle = BillingCycle.monthly]) {
  var start = DateTime.now();
  if (s.trialEndsAt.isAfter(start)) start = s.trialEndsAt;
  final paid = s.paidUntil ?? (s.plan != 'trial' ? s.periodEnd : null);
  if (paid != null && paid.isAfter(start)) start = paid;
  return (start, cycle.periodEnd(start));
}

/// The UPI payment link for [plan] (upi://pay): opens a payment app with the payee, amount and note filled in; the QR
/// code carries the same link.
String upiLink(SubscriptionStatus s, Plan plan, String company, [BillingCycle cycle = BillingCycle.monthly]) =>
    Uri(scheme: 'upi', host: 'pay', queryParameters: {
      'pa': s.upiId,
      'pn': s.upiName.isEmpty ? appName : s.upiName,
      'am': plan.priceFor(cycle).toStringAsFixed(2),
      'cu': 'INR',
      'tn': '$appName ${plan.title} plan${cycle == BillingCycle.yearly ? ' (yearly)' : ''} - $company',
    }).toString();

class SubscriptionRepository {
  SubscriptionRepository(this._db);

  final CompanyScopedDb _db;

  Future<SubscriptionStatus> status() async {
    final (status, plans) = await (_db.rpc<dynamic>('subscription_status'), _plansEnabled()).wait;
    return SubscriptionStatus.fromJson({...Map<String, dynamic>.from(status as Map), 'plansEnabled': plans});
  }

  /// Plans on unless the server says off (an older server without plans_enabled: on).
  Future<bool> _plansEnabled() async {
    try {
      return await _db.rpc<dynamic>('plans_enabled') != false;
    } on PostgrestException catch (e) {
      if (e.code == 'PGRST202') return true;
      rethrow;
    }
  }

  /// Sends the UTR of a UPI payment for [plan] billed [cycle], with the app's version; the subscription waits for
  /// verification.
  Future<RpcResult> submitPayment(String plan, String utr, {BillingCycle cycle = BillingCycle.monthly}) async => RpcResult.fromJson(
      await _db.rpc<dynamic>('submit_payment', params: {'p_plan': plan, 'p_utr': utr, 'p_app_version': appVersion, 'p_cycle': cycle.key}));
}

final subscriptionRepositoryProvider = Provider<SubscriptionRepository>((ref) => SubscriptionRepository(ref.watch(companyDbProvider)));

/// The locked company's subscription; invalidate after a save, a payment or a server refusal.
final subscriptionProvider = FutureProvider<SubscriptionStatus>((ref) => ref.watch(subscriptionRepositoryProvider).status());
