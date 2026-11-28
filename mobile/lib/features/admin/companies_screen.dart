import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../../core/widgets/single_flight.dart';
import '../subscription/subscription.dart';

// Administrator › Companies (supabase/migrations/20270108000100_admin_companies.sql): every company in one list with
// its owner, plan and trial; the trial's end date can be changed. Platform administrator only.

class AdminCompany {
  const AdminCompany({
    required this.id,
    required this.name,
    this.code = '',
    required this.createdAt,
    this.blocked = false,
    this.ownerEmail = '',
    this.users = 0,
    this.plan = 'trial',
    this.planTitle = 'Free Trial',
    this.status = 'active',
    required this.trialEndsAt,
    this.periodEnd,
    this.paidUntil,
    this.canWrite = true,
    this.used = 0,
  });

  factory AdminCompany.fromJson(Map<String, dynamic> j) {
    DateTime? time(Object? v) => v == null ? null : DateTime.parse('$v').toLocal();
    return AdminCompany(
      id: '${j['id']}',
      name: '${j['name'] ?? ''}',
      code: '${j['code'] ?? ''}',
      createdAt: time(j['createdAt']) ?? DateTime.now(),
      blocked: j['blocked'] == true,
      ownerEmail: '${j['ownerEmail'] ?? ''}',
      users: (j['users'] as num?)?.toInt() ?? 0,
      plan: '${j['plan'] ?? 'trial'}',
      planTitle: '${j['planTitle'] ?? ''}',
      status: '${j['status'] ?? ''}',
      trialEndsAt: time(j['trialEndsAt']) ?? DateTime.now(),
      periodEnd: time(j['periodEnd']),
      paidUntil: time(j['paidUntil']),
      canWrite: j['canWrite'] != false,
      used: (j['used'] as num?)?.toInt() ?? 0,
    );
  }

  final String id, name, code, ownerEmail, plan, planTitle, status;
  final DateTime createdAt, trialEndsAt;
  final DateTime? periodEnd, paidUntil;
  final bool blocked, canWrite;
  final int users, used;

  bool get onTrial => DateTime.now().isBefore(trialEndsAt);

  /// Calendar days from today to the trial's last day (0: it ends today).
  int get trialDaysLeft {
    final now = DateTime.now();
    return DateTime.utc(trialEndsAt.year, trialEndsAt.month, trialEndsAt.day).difference(DateTime.utc(now.year, now.month, now.day)).inDays;
  }

  /// What the list filters by; the same as [planLine] says.
  String get group => blocked ? 'blocked' : !canWrite ? 'readOnly' : onTrial ? 'trial' : 'paid';

  /// One line on the plan: the trial or the paid period, and how it stands.
  String get planLine {
    if (blocked) return 'Blocked';
    if (plan == 'trial' || onTrial) {
      final left = trialDaysLeft;
      if (!onTrial) return 'Trial ended ${day(trialEndsAt)}${canWrite ? '' : ' · read-only'}';
      return 'Trial ends ${day(trialEndsAt)} (${left <= 0 ? 'last day' : '$left day${left == 1 ? '' : 's'} left'})';
    }
    final title = planTitle.isEmpty ? plan : planTitle;
    // Paid on: to the end of the last period bought (a renewal paid ahead follows on), not just the one running.
    final end = canWrite ? (paidUntil != null && (periodEnd == null || paidUntil!.isAfter(periodEnd!)) ? paidUntil : periodEnd) : periodEnd;
    if (end == null) return title;
    return canWrite ? '$title, paid till ${day(end)}' : '$title ended ${day(end)} · read-only';
  }
}

class AdminCompaniesRepository {
  AdminCompaniesRepository(this._client);

  final SupabaseClient _client;

  Future<List<AdminCompany>> load() async => [
        for (final r in await _client.rpc<dynamic>('admin_companies') as List) AdminCompany.fromJson(Map<String, dynamic>.from(r as Map)),
      ];

  /// The trial runs to the end of [date] (India's time); periods paid for ahead move with it ([TrialChange.moved]).
  Future<TrialChange> setTrialEnd(String companyId, DateTime date) async => TrialChange.fromJson(await _client.rpc<dynamic>('admin_set_trial_end', params: {
        'p_company_id': companyId,
        'p_date': '${date.year.toString().padLeft(4, '0')}-${date.month.toString().padLeft(2, '0')}-${date.day.toString().padLeft(2, '0')}',
      }));
}

/// What admin_set_trial_end did: the result, and how many periods paid for ahead moved (the first now starting [paidFrom]).
class TrialChange {
  const TrialChange(this.result, {this.moved = 0, this.paidFrom});

  factory TrialChange.fromJson(Object? json) {
    final map = json is Map ? json : const {};
    return TrialChange(
      RpcResult.fromJson(json),
      moved: (map['moved'] as num?)?.toInt() ?? 0,
      paidFrom: map['paidFrom'] == null ? null : DateTime.parse('${map['paidFrom']}').toLocal(),
    );
  }

  final RpcResult result;
  final int moved;
  final DateTime? paidFrom;
}

final adminCompaniesRepositoryProvider = Provider<AdminCompaniesRepository>((ref) => AdminCompaniesRepository(ref.watch(supabaseClientProvider)));

final adminCompanyListProvider = FutureProvider.autoDispose<List<AdminCompany>>((ref) => ref.watch(adminCompaniesRepositoryProvider).load());

const _filters = [('all', 'All'), ('trial', 'On trial'), ('paid', 'Paid'), ('readOnly', 'Read-only'), ('blocked', 'Blocked')];

class CompaniesScreen extends ConsumerStatefulWidget {
  const CompaniesScreen({super.key});

  @override
  ConsumerState<CompaniesScreen> createState() => _CompaniesScreenState();
}

class _CompaniesScreenState extends ConsumerState<CompaniesScreen> with SingleFlight {
  String _filter = 'all';
  String _query = '';

  Future<void> _changeTrial(AdminCompany c) => singleFlight('_changeTrial', () async {
        final now = DateTime.now();
        final current = DateTime(c.trialEndsAt.year, c.trialEndsAt.month, c.trialEndsAt.day);
        final first = DateTime(2020);
        final last = DateTime(now.year + 10, 12, 31);
        final picked = await showDatePicker(
          context: context,
          initialDate: current.isBefore(first) ? first : current.isAfter(last) ? last : current,
          firstDate: first,
          lastDate: last,
          helpText: 'Trial of ${c.name} ends on',
          confirmText: 'Next',
        );
        if (picked == null || !mounted) return;
        final today = DateTime(now.year, now.month, now.day);
        final yes = await showDialog<bool>(
          context: context,
          builder: (context) => AlertDialog(
            title: Text('Trial to ${day(picked)}?'),
            content: Text([
              '${c.name}: the free trial will run to the end of ${day(picked)} (was ${day(c.trialEndsAt)}).',
              if (picked.isBefore(today)) 'That day is past: the trial ends now and the company becomes read-only unless a paid plan is running.',
              if (c.paidUntil != null && c.paidUntil!.isAfter(now)) 'If a plan paid for has not started yet, it moves to start when the new trial ends.',
            ].join('\n\n')),
            actions: [
              TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
              FilledButton(key: const Key('trialConfirm'), onPressed: () => Navigator.pop(context, true), child: const Text('Change')),
            ],
          ),
        );
        if (yes != true || !mounted) return;
        try {
          final change = await ref.read(adminCompaniesRepositoryProvider).setTrialEnd(c.id, picked);
          final r = change.result;
          if (!mounted) return;
          final moved = change.moved == 0 || change.paidFrom == null ? '' : ' Paid plan now starts ${day(change.paidFrom!)}.';
          ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.ok ? '${c.name}: trial now ends ${day(picked)}.$moved' : r.summary)));
          if (r.ok) {
            ref.invalidate(adminCompanyListProvider);
            // The company being worked in may be this one: its banner and plan card follow.
            ref.invalidate(subscriptionProvider);
          }
        } catch (e) {
          if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
        }
      });

  void _details(AdminCompany c) {
    showModalBottomSheet<void>(
      context: context,
      isScrollControlled: true,
      showDragHandle: true,
      builder: (sheet) {
        final theme = Theme.of(sheet);
        Widget line(String label, String value) => Padding(
              padding: const EdgeInsets.symmetric(vertical: 4),
              child: Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
                SizedBox(width: 130, child: Text(label, style: theme.textTheme.bodyMedium?.copyWith(color: theme.colorScheme.onSurfaceVariant))),
                Expanded(child: Text(value.isEmpty ? '-' : value, style: theme.textTheme.bodyMedium)),
              ]),
            );
        return SafeArea(
          child: Padding(
            padding: const EdgeInsets.fromLTRB(20, 0, 20, 20),
            child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
              Text(c.name, style: theme.textTheme.titleLarge),
              const SizedBox(height: 12),
              line('Owner', c.ownerEmail),
              if (c.code.isNotEmpty) line('Code', c.code),
              line('Signed up', day(c.createdAt)),
              line('Users', '${c.users}'),
              line('Plan', c.planTitle.isEmpty ? c.plan : c.planTitle),
              line('Trial ends', day(c.trialEndsAt)),
              if (c.paidUntil != null) line('Paid until', day(c.paidUntil!)),
              line('This month', '${c.used} transaction${c.used == 1 ? '' : 's'}'),
              line('Data entry', c.blocked ? 'Blocked' : c.canWrite ? 'Allowed' : 'Read-only'),
              const SizedBox(height: 16),
              FilledButton.icon(
                key: const Key('changeTrial'),
                icon: const Icon(Icons.event_outlined),
                label: const Text('Change trial end date'),
                onPressed: () {
                  Navigator.pop(sheet);
                  _changeTrial(c);
                },
              ),
            ]),
          ),
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    final rows = ref.watch(adminCompanyListProvider);
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Companies'),
        actions: [IconButton(tooltip: 'Refresh', icon: const Icon(Icons.refresh), onPressed: () => ref.invalidate(adminCompanyListProvider))],
      ),
      body: switch (rows) {
        AsyncData(:final value) => () {
            final q = _query.trim().toLowerCase();
            final shown = value
                .where((c) => _filter == 'all' || c.group == _filter)
                .where((c) => q.isEmpty || c.name.toLowerCase().contains(q) || c.ownerEmail.toLowerCase().contains(q) || c.code.toLowerCase().contains(q))
                .toList();
            int count(String g) => g == 'all' ? value.length : value.where((c) => c.group == g).length;
            return RefreshIndicator(
              onRefresh: () => ref.refresh(adminCompanyListProvider.future),
              child: ListView(
                padding: const EdgeInsets.only(bottom: 24),
                children: [
                  Padding(
                    padding: const EdgeInsets.fromLTRB(16, 12, 16, 4),
                    child: TextField(
                      key: const Key('companySearch'),
                      decoration: const InputDecoration(prefixIcon: Icon(Icons.search), hintText: 'Name, owner e-mail or code', isDense: true),
                      onChanged: (v) => setState(() => _query = v),
                    ),
                  ),
                  Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 4),
                    child: Wrap(spacing: 8, runSpacing: 4, children: [
                      for (final (key, label) in _filters)
                        ChoiceChip(
                          key: Key('companyFilter-$key'),
                          label: Text('$label (${count(key)})'),
                          selected: _filter == key,
                          onSelected: (_) => setState(() => _filter = key),
                        ),
                    ]),
                  ),
                  Padding(
                    padding: const EdgeInsets.fromLTRB(16, 8, 16, 4),
                    child: Text('${shown.length} compan${shown.length == 1 ? 'y' : 'ies'}', style: theme.textTheme.labelLarge),
                  ),
                  if (shown.isEmpty) const Padding(padding: EdgeInsets.all(32), child: Text('No company here.', textAlign: TextAlign.center)),
                  for (final c in shown) ...[
                    ListTile(
                      key: Key('company-${c.id}'),
                      leading: Icon(
                        c.blocked ? Icons.block : !c.canWrite ? Icons.lock_outline : c.group == 'trial' ? Icons.hourglass_bottom : Icons.workspace_premium_outlined,
                        color: c.blocked || !c.canWrite ? theme.colorScheme.error : theme.colorScheme.primary,
                      ),
                      title: Text(c.name, style: const TextStyle(fontWeight: FontWeight.w600)),
                      subtitle: Text([if (c.ownerEmail.isNotEmpty) c.ownerEmail, c.planLine].join('\n')),
                      isThreeLine: c.ownerEmail.isNotEmpty,
                      trailing: IconButton(tooltip: 'Change trial end date', icon: const Icon(Icons.edit_calendar_outlined), onPressed: () => _changeTrial(c)),
                      onTap: () => _details(c),
                    ),
                    const Divider(height: 1),
                  ],
                ],
              ),
            );
          }(),
        AsyncError(:final error) => Center(
            child: Padding(
              padding: const EdgeInsets.all(32),
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                Text(errorMessage(error), textAlign: TextAlign.center),
                const SizedBox(height: 16),
                FilledButton(onPressed: () => ref.invalidate(adminCompanyListProvider), child: const Text('Try again')),
              ]),
            ),
          ),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }
}
