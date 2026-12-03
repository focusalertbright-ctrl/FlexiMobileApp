import 'package:barcode/barcode.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';
import 'package:url_launcher/url_launcher.dart';

import '../../app/brand.dart';
import '../../app/theme.dart';
import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../company/application/company_providers.dart';
import 'subscription.dart';

const readOnlyText = 'Your free trial has expired. You are currently in Read-Only mode. Please upgrade your plan to resume data entry.';
const pendingText = 'Payment verification in progress. Full access will be restored shortly upon confirmation.';

/// How many days before the plan or the trial ends the banner starts saying so.
const expiryWarningDays = 10;

String limitText(int used, int limit) => 'Monthly transaction limit reached ($used/$limit). Please upgrade your plan to continue adding transactions.';

String transactionsText(int limit) => limit < 0 ? 'Unlimited transactions' : '${quantity(limit.toDouble())} transactions / month';

Future<void> openPlans(BuildContext context) => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const PlansScreen()));

/// The read-only or limit alert, with the way to the plans (just OK while the plans are off).
Future<void> showUpgradePrompt(BuildContext context, {required bool limitReached, required String message, bool plans = true}) => showDialog<void>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        key: const Key('upgradePrompt'),
        icon: Icon(limitReached ? Icons.speed : Icons.lock_outline, size: 32),
        title: Text(limitReached ? 'Monthly limit reached' : 'Read-only mode'),
        content: Text(message),
        actions: [
          if (!plans)
            FilledButton(onPressed: () => Navigator.pop(dialogContext), child: const Text('OK'))
          else ...[
            TextButton(onPressed: () => Navigator.pop(dialogContext), child: const Text('Not now')),
            FilledButton(
              key: const Key('seePlans'),
              onPressed: () {
                Navigator.pop(dialogContext);
                openPlans(context);
              },
              child: const Text('Upgrade plan'),
            ),
          ],
        ],
      ),
    );

/// Before a new entry: false (with the prompt) when the company is read-only or, for a new transaction, at the
/// month's limit. Without the status (offline), the server decides at Save.
Future<bool> ensureCanEnter(BuildContext context, {bool newTransaction = true}) async {
  final container = ProviderScope.containerOf(context);
  SubscriptionStatus s;
  try {
    s = await container.read(subscriptionProvider.future);
  } catch (_) {
    return true;
  }
  if (s.exempt || !context.mounted) return true;
  if (!s.canWrite) {
    await showUpgradePrompt(context, limitReached: false, message: s.readOnlyMessage ?? readOnlyText, plans: s.plansEnabled);
    return false;
  }
  if (newTransaction && s.limitReached) {
    await showUpgradePrompt(context, limitReached: true, message: limitText(s.used, s.limit), plans: s.plansEnabled);
    return false;
  }
  return true;
}

/// The persistent strip above every tab: read-only, payment waiting, trial ending, the month's limit near.
class SubscriptionBanner extends ConsumerWidget {
  const SubscriptionBanner({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final s = ref.watch(subscriptionProvider).value;
    if (s == null || s.exempt) return const SizedBox.shrink();
    final scheme = Theme.of(context).colorScheme;
    Widget strip({required Key key, required IconData icon, required String text, required Color background, required Color foreground, String? action}) {
      if (!s.plansEnabled) action = null; // the plans are off: the alert only
      return Material(
        key: key,
        color: background,
        child: SafeArea(
          top: false,
          bottom: false,
          child: InkWell(
            onTap: action == null ? null : () => openPlans(context),
            child: Padding(
              padding: const EdgeInsets.fromLTRB(16, 10, 8, 10),
              child: Row(children: [
                Icon(icon, color: foreground, size: 20),
                const SizedBox(width: 12),
                Expanded(child: Text(text, style: TextStyle(color: foreground, fontWeight: FontWeight.w600, height: 1.25))),
                if (action != null) TextButton(onPressed: () => openPlans(context), style: TextButton.styleFrom(foregroundColor: foreground), child: Text(action)),
              ]),
            ),
          ),
        ),
      );
    }
    if (s.pending != null) {
      return strip(
          key: const Key('bannerPending'),
          icon: Icons.hourglass_top,
          text: pendingText,
          background: scheme.tertiaryContainer,
          foreground: scheme.onTertiaryContainer,
          action: s.canWrite ? null : 'Details');
    }
    final ends = planEndsOn(s);
    final expired = ends != null && !DateTime.now().isBefore(ends);
    if (!s.canWrite) {
      return strip(
          key: const Key('bannerReadOnly'),
          icon: Icons.lock_outline,
          // After expiry: the day it ended first.
          text: [if (expired) '${s.plan == 'trial' ? 'Your free trial' : 'Your ${s.planTitle} plan'} expired on ${day(ends)}.', s.readOnlyMessage ?? readOnlyText]
              .join(' '),
          background: scheme.errorContainer,
          foreground: scheme.onErrorContainer,
          action: 'Upgrade');
    }
    if (s.limitReached) {
      return strip(
          key: const Key('bannerLimit'),
          icon: Icons.speed,
          text: limitText(s.used, s.limit),
          background: scheme.errorContainer,
          foreground: scheme.onErrorContainer,
          action: 'Upgrade');
    }
    if (!s.unlimited && s.used >= s.limit * .9) {
      return strip(
          key: const Key('bannerNearLimit'),
          icon: Icons.speed,
          text: '${s.used} of ${s.limit} transactions used this month.',
          background: scheme.secondaryContainer,
          foreground: scheme.onSecondaryContainer,
          action: 'Upgrade');
    }
    if (!s.plansEnabled) return const SizedBox.shrink(); // trial ending and renewal only point to the plans
    // From 10 days before the plan (or the trial) ends: the day it ends and the days left.
    final left = ends == null || expired ? null : ends.difference(DateTime.now()).inDays;
    if (left != null && left < expiryWarningDays) {
      final what = s.plan == 'trial' ? 'Your free trial' : 'Your ${s.planTitle} plan';
      return strip(
          key: Key(s.plan == 'trial' ? 'bannerTrial' : 'bannerRenew'),
          icon: Icons.timer_outlined,
          text: left == 0
              ? '$what expires today (${day(ends!)}).'
              : '$what expires on ${day(ends!)} - $left day${left == 1 ? '' : 's'} left.',
          background: left <= 3 ? scheme.errorContainer : scheme.secondaryContainer,
          foreground: left <= 3 ? scheme.onErrorContainer : scheme.onSecondaryContainer,
          action: s.plan == 'trial' ? 'Choose plan' : 'Renew');
    }
    // Expired but still open (a grace the platform administrator gave): say so all the same.
    if (expired) {
      return strip(
          key: const Key('bannerExpired'),
          icon: Icons.event_busy,
          text: '${s.plan == 'trial' ? 'Your free trial' : 'Your ${s.planTitle} plan'} expired on ${day(ends)}.',
          background: scheme.errorContainer,
          foreground: scheme.onErrorContainer,
          action: 'Renew');
    }
    return const SizedBox.shrink();
  }
}

/// The plan in use and the month's count: Home's card and the top of the plans.
class SubscriptionSummary extends StatelessWidget {
  const SubscriptionSummary(this.s, {super.key, this.onTap});

  final SubscriptionStatus s;
  final VoidCallback? onTap;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    final (label, color) = switch (s.status) {
      _ when s.exempt => ('Administrator', scheme.primary),
      'pending_verification' => ('Verifying payment', const Color(0xFFD97706)),
      'trial_expired' || 'expired' || 'cancelled' => ('Read-only', scheme.error),
      _ when s.onTrial && s.plan == 'trial' => ('Free trial', const Color(0xFF0284C7)),
      _ => ('Active', const Color(0xFF16A34A)),
    };
    final ends = planEndsOn(s);
    final when = s.exempt || ends == null
        ? ''
        : DateTime.now().isBefore(ends)
            ? 'Valid till ${day(ends)}${_daysLeft(ends)}'
            : 'Expired on ${day(ends)}';
    return Card(
      child: InkWell(
        onTap: onTap,
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
            Row(children: [
              const IconBadge(Icons.workspace_premium_outlined, size: 40),
              const SizedBox(width: 12),
              Expanded(
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text(s.plan == 'trial' ? 'Free Trial' : '${s.planTitle} plan · ${s.cycle.label}',
                      style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
                  if (when.isNotEmpty) Text(when, style: theme.textTheme.bodySmall),
                  if (s.next case final n?)
                    Text('Then ${n.planTitle} · ${n.cycle.label} from ${day(n.start)}',
                        key: const Key('nextPeriod'), style: theme.textTheme.bodySmall?.copyWith(color: scheme.primary, fontWeight: FontWeight.w600)),
                ]),
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(color: color.withValues(alpha: .12), borderRadius: BorderRadius.circular(20)),
                child: Text(label, style: theme.textTheme.labelSmall?.copyWith(color: color, fontWeight: FontWeight.w700)),
              ),
            ]),
            const SizedBox(height: 14),
            Row(children: [
              Expanded(child: Text('Transactions this month', style: theme.textTheme.labelMedium)),
              Text(s.unlimited ? '${s.used} · Unlimited' : '${s.used} / ${s.limit}', style: theme.textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w700)),
            ]),
            const SizedBox(height: 6),
            ClipRRect(
              borderRadius: BorderRadius.circular(6),
              child: LinearProgressIndicator(
                minHeight: 8,
                value: s.unlimited ? 0 : (s.used / (s.limit == 0 ? 1 : s.limit)).clamp(0, 1).toDouble(),
                color: s.limitReached ? scheme.error : null,
              ),
            ),
            // Straight to the plans from More (the plans screen itself lists them below).
            if (onTap != null && s.plansEnabled && !s.exempt) ...[
              const SizedBox(height: 12),
              Align(
                alignment: Alignment.centerRight,
                child: FilledButton.icon(
                  key: const Key('upgradePlan'),
                  onPressed: onTap,
                  icon: const Icon(Icons.upgrade, size: 18),
                  label: Text(s.plan == 'trial' || !s.canWrite ? 'Upgrade plan' : 'Upgrade / renew plan'),
                ),
              ),
            ],
          ]),
        ),
      ),
    );
  }
}

/// " (12 days left)" while a fortnight or less is left.
String _daysLeft(DateTime ends) {
  final left = ends.difference(DateTime.now()).inDays;
  return left > 14 ? '' : left == 0 ? ' (last day)' : ' ($left day${left == 1 ? '' : 's'} left)';
}

/// Subscription & upgrade: the plan in use, a payment waiting or turned down, and the four plans, billed monthly or
/// yearly, each at the discount the platform administrator sets.
class PlansScreen extends ConsumerStatefulWidget {
  const PlansScreen({super.key});

  @override
  ConsumerState<PlansScreen> createState() => _PlansScreenState();
}

class _PlansScreenState extends ConsumerState<PlansScreen> {
  BillingCycle _cycle = BillingCycle.monthly;

  @override
  Widget build(BuildContext context) {
    final status = ref.watch(subscriptionProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Plans & billing')),
      body: switch (status) {
        AsyncData(:final value) => RefreshIndicator(
            onRefresh: () => ref.refresh(subscriptionProvider.future),
            child: _plans(context, value),
          ),
        AsyncError(:final error) => Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(error)))),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }

  Widget _plans(BuildContext context, SubscriptionStatus s) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    if (!s.plansEnabled && !s.exempt) {
      return ListView(padding: const EdgeInsets.all(24), children: const [Text('Plans are not available right now.', textAlign: TextAlign.center)]);
    }
    final blockedWhy = s.pending != null
        ? 'A payment is waiting for verification.'
        : !s.canPay
            ? 'Only the company\'s owner or an admin can pay for a plan.'
            : null;
    return ListView(
      padding: const EdgeInsets.fromLTRB(16, 4, 16, 32),
      children: [
        SubscriptionSummary(s),
        if (!s.canWrite && !s.exempt) ...[
          const SizedBox(height: 12),
          _Note(icon: Icons.lock_outline, color: scheme.error, text: s.readOnlyMessage ?? readOnlyText),
        ],
        if (s.pending case final p?) ...[
          const SizedBox(height: 12),
          _Note(
            key: const Key('pendingNote'),
            icon: Icons.hourglass_top,
            color: const Color(0xFFD97706),
            text: '$pendingText\n${s.planNamed(p.plan)?.title ?? p.plan} · ${p.cycle.label} · ₹${money(p.amount)} · UTR ${p.utr}',
          ),
        ] else if (s.last case final l? when l.status == 'rejected') ...[
          const SizedBox(height: 12),
          _Note(
            icon: Icons.error_outline,
            color: scheme.error,
            text: 'Your payment with UTR ${l.utr} could not be verified${l.note.isEmpty ? '' : ': ${l.note}'}. Please check the reference and send it again.',
          ),
        ],
        Padding(
          padding: const EdgeInsets.fromLTRB(4, 24, 4, 4),
          child: Text('Choose a plan', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
        ),
        Padding(
          padding: const EdgeInsets.fromLTRB(4, 0, 4, 12),
          child: Text(
              'Pay by UPI; access starts once the payment is confirmed. A new plan starts when your trial or the period you have paid for ends, so no day is lost. '
              'The transaction limit is per month on monthly and yearly billing.',
              style: theme.textTheme.bodySmall),
        ),
        SegmentedButton<BillingCycle>(
          key: const Key('billingCycle'),
          showSelectedIcon: false,
          segments: [
            for (final c in BillingCycle.values)
              ButtonSegment(value: c, label: Text(cycleLabel(c, s.plans.firstOrNull?.discountFor(c) ?? 0))),
          ],
          selected: {_cycle},
          onSelectionChanged: (v) => setState(() => _cycle = v.first),
        ),
        const SizedBox(height: 12),
        for (final p in s.plans) ...[
          _PlanCard(
            plan: p,
            cycle: _cycle,
            current: s.plan == p.plan && s.cycle == _cycle && s.periodEnd != null && DateTime.now().isBefore(s.periodEnd!),
            popular: p.plan == 'professional',
            enabled: blockedWhy == null,
            onChoose: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => PaymentScreen(plan: p, cycle: _cycle))),
          ),
          const SizedBox(height: 10),
        ],
        if (blockedWhy != null) Padding(padding: const EdgeInsets.all(8), child: Text(blockedWhy, textAlign: TextAlign.center, style: theme.textTheme.bodySmall)),
        const SizedBox(height: 8),
        Text('Reports, printing and export stay available on every plan, and after a plan ends.',
            textAlign: TextAlign.center, style: theme.textTheme.bodySmall?.copyWith(color: scheme.onSurfaceVariant)),
      ],
    );
  }
}

class _Note extends StatelessWidget {
  const _Note({super.key, required this.icon, required this.color, required this.text});

  final IconData icon;
  final Color color;
  final String text;

  @override
  Widget build(BuildContext context) => Container(
        padding: const EdgeInsets.all(14),
        decoration: BoxDecoration(color: color.withValues(alpha: .08), borderRadius: BorderRadius.circular(16), border: Border.all(color: color.withValues(alpha: .3))),
        child: Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Icon(icon, color: color, size: 20),
          const SizedBox(width: 10),
          Expanded(child: Text(text, style: const TextStyle(height: 1.3))),
        ]),
      );
}

class _PlanCard extends StatelessWidget {
  const _PlanCard({required this.plan, required this.cycle, required this.current, required this.popular, required this.enabled, required this.onChoose});

  final Plan plan;
  final BillingCycle cycle;
  final bool current, popular, enabled;
  final VoidCallback onChoose;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    return Card(
      key: Key('plan-${plan.plan}'),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(18),
        side: BorderSide(color: popular ? scheme.primary : scheme.outlineVariant.withValues(alpha: .5), width: popular ? 2 : 1),
      ),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 14, 12, 14),
        child: Row(children: [
          Expanded(
            child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Row(children: [
                Flexible(child: Text(plan.title, maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700))),
                if (popular || current) ...[
                  const SizedBox(width: 8),
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
                    decoration: BoxDecoration(color: scheme.primary.withValues(alpha: .12), borderRadius: BorderRadius.circular(10)),
                    child: Text(current ? 'Current' : 'Popular', style: theme.textTheme.labelSmall?.copyWith(color: scheme.primary, fontWeight: FontWeight.w700)),
                  ),
                ],
              ]),
              const SizedBox(height: 4),
              Text(transactionsText(plan.limit), style: theme.textTheme.bodySmall),
              const SizedBox(height: 8),
              Text.rich(TextSpan(children: [
                TextSpan(text: '₹${quantity(plan.priceFor(cycle))}', style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w800)),
                TextSpan(text: ' / ${cycle.unit}', style: theme.textTheme.bodySmall),
              ])),
              if (plan.savingFor(cycle) > 0)
                Text(
                    cycle == BillingCycle.yearly
                        ? '₹${quantity(plan.yearlyPrice / 12)} a month · save ₹${quantity(plan.savingFor(cycle))} (${percentText(plan.yearlyDiscount)}%)'
                        : 'Was ₹${quantity(plan.listPrice)} · save ₹${quantity(plan.savingFor(cycle))} (${percentText(plan.monthlyDiscount)}%)',
                    key: Key('saving-${plan.plan}'),
                    style: theme.textTheme.bodySmall?.copyWith(color: const Color(0xFF16A34A), fontWeight: FontWeight.w600)),
            ]),
          ),
          FilledButton(onPressed: enabled ? onChoose : null, style: FilledButton.styleFrom(minimumSize: const Size(96, 44)), child: Text(current ? 'Renew' : 'Choose')),
        ]),
      ),
    );
  }
}

/// Paying for a plan: what is bought, the UPI QR code and link, then the UTR to send.
class PaymentScreen extends ConsumerStatefulWidget {
  const PaymentScreen({super.key, required this.plan, this.cycle = BillingCycle.monthly});

  final Plan plan;
  final BillingCycle cycle;

  @override
  ConsumerState<PaymentScreen> createState() => _PaymentScreenState();
}

class _PaymentScreenState extends ConsumerState<PaymentScreen> {
  final _utr = TextEditingController();
  RpcResult? _result;
  bool _busy = false;

  @override
  void dispose() {
    _utr.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(subscriptionRepositoryProvider).submitPayment(widget.plan.plan, _utr.text, cycle: widget.cycle);
      if (!mounted) return;
      setState(() => _result = r);
      if (!r.ok) {
        if (r.message != null) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.message!)));
        return;
      }
      ref.invalidate(subscriptionProvider);
      await showDialog<void>(
        context: context,
        builder: (c) => AlertDialog(
          key: const Key('paymentSent'),
          icon: const Icon(Icons.hourglass_top, size: 32),
          title: const Text('Payment sent'),
          content: const Text(pendingText),
          actions: [FilledButton(onPressed: () => Navigator.pop(c), child: const Text('OK'))],
        ),
      );
      if (mounted) Navigator.of(context).pop();
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final status = ref.watch(subscriptionProvider);
    final s = status.value;
    final theme = Theme.of(context);
    final plan = widget.plan;
    if (s == null) {
      return Scaffold(
        appBar: AppBar(title: Text('Pay for ${plan.title}')),
        body: Center(
          child: status.hasError
              ? Padding(
                  padding: const EdgeInsets.all(32),
                  child: Column(mainAxisSize: MainAxisSize.min, children: [
                    Text(errorMessage(status.error!), textAlign: TextAlign.center),
                    const SizedBox(height: 16),
                    FilledButton(onPressed: () => ref.invalidate(subscriptionProvider), child: const Text('Try again')),
                  ]),
                )
              : const CircularProgressIndicator(),
        ),
      );
    }
    final company = ref.watch(activeCompanyProvider).name;
    final cycle = widget.cycle;
    final price = plan.priceFor(cycle);
    final (from, to) = billingPeriod(s, cycle);
    final link = s.upiId.isEmpty ? null : upiLink(s, plan, company, cycle);
    return Scaffold(
      appBar: AppBar(title: Text('Pay for ${plan.title}')),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 4, 16, 32),
        children: [
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(children: [
                _line(context, 'Plan', '${plan.title} · ${transactionsText(plan.limit)}'),
                _line(context, 'Billing', billingText(cycle, plan.discountFor(cycle)), key: const Key('payCycle')),
                _line(context, 'Billing period', '${day(from)} to ${day(to.subtract(const Duration(days: 1)))}', key: const Key('payPeriod')),
                if (plan.savingFor(cycle) > 0) ...[
                  _line(context, cycle == BillingCycle.yearly ? '12 months' : 'Price', '₹${money(plan.listPriceFor(cycle))}'),
                  _line(context, 'Discount ${percentText(plan.discountFor(cycle))}%', '−₹${money(plan.savingFor(cycle))}'),
                ],
                const Divider(height: 24),
                _line(context, 'Total', '₹${money(price)}', strong: true),
              ]),
            ),
          ),
          const SizedBox(height: 16),
          if (link == null)
            _Note(
              key: const Key('paymentsNotSetUp'),
              icon: Icons.info_outline,
              color: theme.colorScheme.error,
              text: 'Online payment is not set up yet. Please contact $appName support to upgrade.',
            )
          else ...[
            Card(
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Column(children: [
                  Text('Scan with any UPI app', style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
                  const SizedBox(height: 12),
                  Container(
                    padding: const EdgeInsets.all(12),
                    decoration: BoxDecoration(color: Colors.white, borderRadius: BorderRadius.circular(16)),
                    child: SizedBox.square(key: const Key('upiQr'), dimension: 200, child: QrCode(link)),
                  ),
                  const SizedBox(height: 12),
                  Row(mainAxisAlignment: MainAxisAlignment.center, children: [
                    Flexible(child: SelectableText(s.upiId, style: theme.textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600))),
                    IconButton(
                      tooltip: 'Copy UPI ID',
                      icon: const Icon(Icons.copy, size: 18),
                      onPressed: () {
                        Clipboard.setData(ClipboardData(text: s.upiId));
                        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('UPI ID copied')));
                      },
                    ),
                  ]),
                  if (s.upiName.isNotEmpty) Text(s.upiName, style: theme.textTheme.bodySmall),
                  const SizedBox(height: 12),
                  FilledButton.icon(
                    key: const Key('payWithUpi'),
                    onPressed: () async {
                      final ok = await launchUrl(Uri.parse(link), mode: LaunchMode.externalApplication).catchError((_) => false);
                      if (!ok && context.mounted) {
                        ScaffoldMessenger.of(context)
                            .showSnackBar(const SnackBar(content: Text('No UPI app found on this phone. Scan the QR code from another phone instead.')));
                      }
                    },
                    icon: const Icon(Icons.account_balance_wallet_outlined),
                    label: Text('Pay ₹${money(price)} with UPI app'),
                  ),
                ]),
              ),
            ),
            const SizedBox(height: 16),
            Text('After paying', style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 6),
            for (final (i, step) in const [
              'Pay the exact amount with Google Pay, PhonePe, Paytm or any UPI app.',
              'Open the payment in the app and copy its UPI transaction ID / UTR (12 digits).',
              'Paste it below and tap Submit. Full access returns once it is confirmed.',
            ].indexed)
              Padding(
                padding: const EdgeInsets.only(bottom: 6),
                child: Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  CircleAvatar(radius: 10, child: Text('${i + 1}', style: const TextStyle(fontSize: 11))),
                  const SizedBox(width: 10),
                  Expanded(child: Text(step)),
                ]),
              ),
            const SizedBox(height: 10),
            TextField(
              key: const Key('utr'),
              controller: _utr,
              textCapitalization: TextCapitalization.characters,
              decoration: InputDecoration(
                labelText: 'UPI transaction reference (UTR)',
                hintText: 'e.g. 412345678901',
                errorText: _result?.error('utr'),
                prefixIcon: const Icon(Icons.tag),
              ),
            ),
            const SizedBox(height: 16),
            FilledButton(key: const Key('submitPayment'), onPressed: _busy ? null : _submit, child: Text(_busy ? 'Sending...' : 'Submit payment reference')),
          ],
        ],
      ),
    );
  }

  Widget _line(BuildContext context, String label, String value, {bool strong = false, Key? key}) {
    final style = strong ? Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w800) : null;
    return Padding(
      key: key,
      padding: const EdgeInsets.symmetric(vertical: 4),
      child: Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
        SizedBox(width: 110, child: Text(label, style: Theme.of(context).textTheme.bodySmall)),
        Expanded(child: Text(value, textAlign: TextAlign.end, style: style)),
      ]),
    );
  }
}

/// A QR code of [data], drawn black on the white it sits on.
class QrCode extends StatelessWidget {
  const QrCode(this.data, {super.key});

  final String data;

  @override
  Widget build(BuildContext context) => CustomPaint(painter: _QrPainter(data));
}

class _QrPainter extends CustomPainter {
  _QrPainter(this.data);

  final String data;

  @override
  void paint(Canvas canvas, Size size) {
    final paint = Paint()..color = Colors.black;
    for (final e in Barcode.qrCode(errorCorrectLevel: BarcodeQRCorrectionLevel.medium).make(data, width: size.width, height: size.height)) {
      if (e is BarcodeBar && e.black) canvas.drawRect(Rect.fromLTWH(e.left, e.top, e.width, e.height), paint);
    }
  }

  @override
  bool shouldRepaint(_QrPainter old) => old.data != data;
}

// ---------------------------------------------------------------- the platform administrator

/// A payment a company sent, as the platform administrator reviews it.
class PaymentRequest {
  PaymentRequest.fromJson(Map<String, dynamic> j)
      : id = '${j['id']}',
        companyName = '${j['company_name'] ?? ''}',
        planTitle = '${j['plan_title'] ?? j['plan']}',
        amount = (j['amount'] as num).toDouble(),
        utr = '${j['utr']}',
        status = '${j['status']}',
        submittedBy = '${j['submitted_by'] ?? ''}',
        note = '${j['note'] ?? ''}',
        createdAt = DateTime.parse('${j['created_at']}').toLocal();

  final String id, companyName, planTitle, utr, status, submittedBy, note;
  final double amount;
  final DateTime createdAt;
}

class PaymentAdminRepository {
  PaymentAdminRepository(this._client);

  final SupabaseClient _client;

  Future<List<PaymentRequest>> requests({bool all = false}) async => [
        for (final r in await _client.rpc<dynamic>('admin_payment_requests', params: {'p_status': all ? 'all' : 'pending'}) as List)
          PaymentRequest.fromJson(Map<String, dynamic>.from(r as Map)),
      ];

  Future<RpcResult> review(String id, {required bool approve, String note = ''}) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_review_payment', params: {'p_id': id, 'p_approve': approve, 'p_note': note}));

  Future<RpcResult> setPaymentDetails(String upiId, String upiName) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_set_payment_details', params: {'p_upi_id': upiId, 'p_upi_name': upiName}));

  /// Plans offered to every company, or hidden (admin_set_plans_enabled).
  Future<RpcResult> setPlansEnabled(bool enabled) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_set_plans_enabled', params: {'p_enabled': enabled}));

  /// The percentage off monthly and off yearly billing, 0 to 90 (admin_set_plan_discounts).
  Future<RpcResult> setDiscounts({required double monthly, required double yearly}) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_set_plan_discounts', params: {'p_monthly': monthly, 'p_yearly': yearly}));
}

/// "Yearly (12 months, 10% off)", "Monthly · 5% off", "Monthly": what the payment buys.
String billingText(BillingCycle c, double discount) {
  final off = discount > 0 ? '${percentText(discount)}% off' : '';
  if (c == BillingCycle.yearly) return off.isEmpty ? 'Yearly (12 months)' : 'Yearly (12 months, $off)';
  return off.isEmpty ? 'Monthly' : 'Monthly · $off';
}

/// "Monthly", "Yearly · save 10%": a billing cycle with its discount, if any.
String cycleLabel(BillingCycle c, double discount) => discount > 0 ? '${c.label} · save ${percentText(discount)}%' : c.label;

final paymentAdminRepositoryProvider = Provider<PaymentAdminRepository>((ref) => PaymentAdminRepository(ref.watch(supabaseClientProvider)));

/// Administrator › Payments: the UTRs companies sent, to approve (a month of the plan starts) or reject; where payments
/// go (the UPI ID); and the discounts on monthly and yearly billing.
class PaymentsAdminScreen extends ConsumerStatefulWidget {
  const PaymentsAdminScreen({super.key});

  @override
  ConsumerState<PaymentsAdminScreen> createState() => _PaymentsAdminScreenState();
}

class _PaymentsAdminScreenState extends ConsumerState<PaymentsAdminScreen> {
  bool _all = false;
  late Future<List<PaymentRequest>> _load = _fetch();

  Future<List<PaymentRequest>> _fetch() => ref.read(paymentAdminRepositoryProvider).requests(all: _all);

  void _reload() => setState(() => _load = _fetch());

  Future<void> _review(PaymentRequest r, bool approve) async {
    String note = '';
    if (!approve) {
      final typed = await showDialog<String>(
        context: context,
        builder: (c) {
          final controller = TextEditingController();
          return AlertDialog(
            title: const Text('Reject payment'),
            content: TextField(controller: controller, decoration: const InputDecoration(labelText: 'Reason (the company sees it)')),
            actions: [
              TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
              FilledButton(onPressed: () => Navigator.pop(c, controller.text), child: const Text('Reject')),
            ],
          );
        },
      );
      if (typed == null) return;
      note = typed;
    } else {
      final sure = await showDialog<bool>(
        context: context,
        builder: (c) => AlertDialog(
          title: const Text('Approve payment'),
          content: Text('Confirm ₹${money(r.amount)} with UTR ${r.utr} has reached your account. ${r.companyName} gets a month of ${r.planTitle}.'),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Approve')),
          ],
        ),
      );
      if (sure != true) return;
    }
    try {
      final result = await ref.read(paymentAdminRepositoryProvider).review(r.id, approve: approve, note: note);
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(result.ok ? (approve ? 'Approved: ${r.companyName}' : 'Rejected') : result.summary)));
      _reload();
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  Future<void> _paymentDetails() async {
    final s = ref.read(subscriptionProvider).value;
    final upi = TextEditingController(text: s?.upiId ?? '');
    final name = TextEditingController(text: s?.upiName ?? '');
    RpcResult? result;
    await showDialog<void>(
      context: context,
      builder: (c) => StatefulBuilder(
        builder: (c, setDialog) => AlertDialog(
          title: const Text('Where payments go'),
          content: Column(mainAxisSize: MainAxisSize.min, children: [
            TextField(
                key: const Key('upiId'),
                controller: upi,
                keyboardType: TextInputType.emailAddress,
                decoration: InputDecoration(labelText: 'UPI ID', hintText: 'name@bank', errorText: result?.error('upiId'))),
            const SizedBox(height: 12),
            TextField(controller: name, decoration: InputDecoration(labelText: 'Name payers see', errorText: result?.error('upiName'))),
          ]),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
            FilledButton(
              onPressed: () async {
                try {
                  final r = await ref.read(paymentAdminRepositoryProvider).setPaymentDetails(upi.text, name.text);
                  if (r.ok) {
                    ref.invalidate(subscriptionProvider);
                    if (c.mounted) Navigator.pop(c);
                  } else {
                    setDialog(() => result = r);
                  }
                } catch (e) {
                  if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
                }
              },
              child: const Text('Save'),
            ),
          ],
        ),
      ),
    );
  }

  Future<void> _setPlans(bool enabled) async {
    try {
      final r = await ref.read(paymentAdminRepositoryProvider).setPlansEnabled(enabled);
      ref.invalidate(subscriptionProvider);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(
            content: Text(!r.ok ? r.summary : enabled ? 'Plans are on: every company can choose a plan.' : 'Plans are off: hidden in every company.')));
      }
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  /// The percentage off monthly and off yearly billing; every plan's price for the cycle follows.
  Future<void> _discounts() async {
    final plan = ref.read(subscriptionProvider).value?.plans.firstOrNull;
    final monthly = TextEditingController(text: percentText(plan?.monthlyDiscount ?? 0));
    final yearly = TextEditingController(text: percentText(plan?.yearlyDiscount ?? 10));
    RpcResult? result;
    String? local(String text) {
      final v = double.tryParse(text.trim());
      return v == null || v < 0 || v > 90 ? 'Enter 0 to 90.' : null;
    }

    await showDialog<void>(
      context: context,
      builder: (c) => StatefulBuilder(
        builder: (c, setDialog) => AlertDialog(
          title: const Text('Plan discounts'),
          content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
            const Text('A percentage off each plan for the billing a customer chooses. New payments use it; one already sent keeps its amount.'),
            const SizedBox(height: 16),
            TextField(
                key: const Key('discountMonthly'),
                controller: monthly,
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                decoration: InputDecoration(labelText: 'Monthly discount', suffixText: '%', errorText: result?.error('monthly'))),
            const SizedBox(height: 12),
            TextField(
                key: const Key('discountYearly'),
                controller: yearly,
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                decoration: InputDecoration(labelText: 'Yearly discount', suffixText: '%', errorText: result?.error('yearly'))),
          ]),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
            FilledButton(
              key: const Key('discountSave'),
              onPressed: () async {
                final m = local(monthly.text), y = local(yearly.text);
                if (m != null || y != null) {
                  setDialog(() => result = RpcResult(ok: false, errors: {'monthly': ?m, 'yearly': ?y}));
                  return;
                }
                try {
                  final r = await ref
                      .read(paymentAdminRepositoryProvider)
                      .setDiscounts(monthly: double.parse(monthly.text.trim()), yearly: double.parse(yearly.text.trim()));
                  if (r.ok) {
                    ref.invalidate(subscriptionProvider);
                    if (c.mounted) Navigator.pop(c);
                    if (mounted) ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Discounts saved. The plans show the new prices.')));
                  } else {
                    setDialog(() => result = r);
                  }
                } catch (e) {
                  if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
                }
              },
              child: const Text('Save'),
            ),
          ],
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Payments'), actions: [
        IconButton(key: const Key('planDiscounts'), tooltip: 'Plan discounts', icon: const Icon(Icons.percent), onPressed: _discounts),
        IconButton(tooltip: 'Where payments go', icon: const Icon(Icons.qr_code_2), onPressed: _paymentDetails),
      ]),
      body: Column(children: [
        SwitchListTile(
          key: const Key('plansEnabled'),
          secondary: const Icon(Icons.workspace_premium_outlined),
          title: const Text('Enable plans'),
          subtitle: const Text('Every company sees Choose plan; off hides the plans (the trial and limits still apply)'),
          value: ref.watch(subscriptionProvider).value?.plansEnabled ?? true,
          onChanged: _setPlans,
        ),
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 4, 16, 8),
          child: SegmentedButton<bool>(
            segments: const [ButtonSegment(value: false, label: Text('Waiting')), ButtonSegment(value: true, label: Text('All'))],
            selected: {_all},
            onSelectionChanged: (v) {
              _all = v.first;
              _reload();
            },
          ),
        ),
        Expanded(
          child: FutureBuilder<List<PaymentRequest>>(
            future: _load,
            builder: (context, snap) {
              if (snap.hasError) return Center(child: Text(errorMessage(snap.error!)));
              if (!snap.hasData) return const Center(child: CircularProgressIndicator());
              final rows = snap.data!;
              if (rows.isEmpty) return Center(child: Text(_all ? 'No payments yet.' : 'No payments waiting.'));
              return RefreshIndicator(
                onRefresh: () async => _reload(),
                child: ListView.separated(
                  padding: const EdgeInsets.fromLTRB(16, 0, 16, 24),
                  itemCount: rows.length,
                  separatorBuilder: (_, _) => const SizedBox(height: 10),
                  itemBuilder: (context, i) {
                    final r = rows[i];
                    return Card(
                      child: Padding(
                        padding: const EdgeInsets.all(14),
                        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                          Row(children: [
                            Expanded(child: Text(r.companyName, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700))),
                            Text('₹${money(r.amount)}', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w800)),
                          ]),
                          Text('${r.planTitle} · ${day(r.createdAt)}${r.submittedBy.isEmpty ? '' : ' · ${r.submittedBy}'}', style: theme.textTheme.bodySmall),
                          const SizedBox(height: 6),
                          SelectableText('UTR ${r.utr}', style: theme.textTheme.bodyLarge?.copyWith(fontWeight: FontWeight.w600)),
                          if (r.status != 'pending')
                            Text('${r.status[0].toUpperCase()}${r.status.substring(1)}${r.note.isEmpty ? '' : ': ${r.note}'}', style: theme.textTheme.bodySmall)
                          else
                            Padding(
                              padding: const EdgeInsets.only(top: 8),
                              child: Row(mainAxisAlignment: MainAxisAlignment.end, children: [
                                OutlinedButton(onPressed: () => _review(r, false), child: const Text('Reject')),
                                const SizedBox(width: 8),
                                FilledButton(key: Key('approve-${r.id}'), onPressed: () => _review(r, true), child: const Text('Approve')),
                              ]),
                            ),
                        ]),
                      ),
                    );
                  },
                ),
              );
            },
          ),
        ),
      ]),
    );
  }
}
