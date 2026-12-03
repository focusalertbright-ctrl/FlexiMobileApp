import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../core/errors/error_message.dart';
import '../core/format.dart';
import '../core/l10n/app_language.dart';
import '../features/company/application/company_providers.dart';
import '../features/company/data/financial_year_repository.dart';
import '../features/company/domain/company.dart';
import '../features/company/presentation/company_logo_card.dart';
import '../features/company/presentation/company_picker_screen.dart';
import '../features/reminders/application/reminder_providers.dart';
import '../features/reminders/presentation/reminder_screens.dart';
import '../features/auth/application/auth_providers.dart';
import '../features/pos/pos_reports.dart';
import '../features/reports/domain/report_models.dart';
import '../features/reports/presentation/monthly_chart.dart';
import '../features/security/rights.dart';
import '../features/subscription/subscription.dart';
import '../features/subscription/subscription_screens.dart';
import '../features/transactions/application/voucher_providers.dart';
import '../features/transactions/domain/voucher_types.dart';
import '../features/transactions/presentation/voucher_form_screen.dart';
import 'brand.dart';
import 'dashboard_graphs.dart';
import 'home_tabs.dart';
import 'menu_catalog.dart';
import 'theme.dart';

/// The signed-in shell for the locked company: Home (quick entries, the year's chart, recent entries), Masters,
/// Entries, Reports and More, with New entry always one tap away.
class HomeScreen extends ConsumerStatefulWidget {
  const HomeScreen({super.key});

  @override
  ConsumerState<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends ConsumerState<HomeScreen> {
  int _tab = 0;

  /// The tabs opened so far: each is built on its first visit, then kept (with its scroll and search).
  final _visited = {0};

  @override
  void initState() {
    super.initState();
    subscriptionRefusals.addListener(_refused);
  }

  @override
  void dispose() {
    subscriptionRefusals.removeListener(_refused);
    super.dispose();
  }

  /// The server refused a save for the subscription (whichever screen it came from): offer the plans.
  void _refused() {
    final r = subscriptionRefusals.value;
    if (r == null || !mounted) return;
    subscriptionRefusals.value = null;
    final plans = ref.read(subscriptionProvider).value?.plansEnabled ?? true;
    ref.invalidate(subscriptionProvider);
    showUpgradePrompt(context, limitReached: r.limitReached, message: r.message, plans: plans);
  }

  void _go(int tab) => setState(() {
        _tab = tab;
        _visited.add(tab);
      });

  static const _titles = [appName, 'Masters', 'Entries', 'Reports', 'More'];

  @override
  Widget build(BuildContext context) {
    final company = ref.watch(activeCompanyProvider);
    // Only the platform administrator moves between companies (and creates them); everyone else has one.
    final canSwitch = ref.watch(canCreateCompanyProvider).value ?? false;
    // Opening the company rolls over to a new financial year when one has arrived; say so once.
    final year = ref.watch(workingYearProvider).value;
    ref.listen(workingYearProvider, (_, next) {
      final started = next.value?.started ?? const [];
      if (started.isNotEmpty) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Financial year ${started.first} started. Voucher numbers carry on with its year.')));
      }
    });
    final switchCompany = canSwitch ? () => _switchCompany(context, ref) : null;
    // The user's rights decide every menu: wait for them, so nothing shows that the role does not allow.
    final access = ref.watch(accessProvider);
    if (access.value == null) {
      return Scaffold(appBar: AppBar(title: const Text(appName)), body: const Center(child: CircularProgressIndicator()));
    }
    if (access.value!.blocked) return const _Blocked();
    final extra = [...companyItems, if (canSwitch) ...adminItemsFor(ref)];
    return PopScope(
      // Back on another tab returns to Home before leaving the app.
      canPop: _tab == 0,
      onPopInvokedWithResult: (didPop, _) {
        if (!didPop) _go(0);
      },
      child: Scaffold(
        appBar: AppBar(
          title: Text(context.tr(_titles[_tab])),
          actions: [
            IconButton(key: const Key('menuSearch'), tooltip: context.tr('Search'), icon: const Icon(Icons.search), onPressed: () => showMenuSearch(context, extra: extra)),
            // Reminders due (overdue, or within their Remind before days): a badge with their number.
            const ReminderBell(),
            if (canSwitch) IconButton(tooltip: context.tr('Switch company'), icon: const Icon(Icons.swap_horiz), onPressed: switchCompany),
            const SizedBox(width: 4),
          ],
        ),
        body: Column(children: [
          // Read-only, a payment waiting, the trial or the month's limit running out: above every tab.
          const SubscriptionBanner(),
          Expanded(
            child: IndexedStack(
              index: _tab,
              children: [
                for (final (i, tab) in <Widget>[
                  _HomeTab(
                    company: company,
                    onSwitch: switchCompany,
                    yearLabel: year?.current?.label,
                    onYear: year == null ? null : () => _switchYear(context, ref, year),
                    onSearch: () => showMenuSearch(context, extra: extra),
                    onAllReports: () => _go(3),
                  ),
                  const MastersTab(),
                  const EntriesTab(),
                  const ReportsTab(),
                  MoreTab(onSwitchCompany: switchCompany),
                ].indexed)
                  _visited.contains(i) ? tab : const SizedBox.shrink(),
              ],
            ),
          ),
        ]),
        // New entry, when the role may add any.
        floatingActionButton: (_tab == 0 || _tab == 2) && VoucherTypes.all.any((t) => access.value!.can(voucherRight(t), 'add'))
            ? FloatingActionButton.extended(
                key: const Key('newEntry'),
                onPressed: () => showNewEntrySheet(context),
                icon: const Icon(Icons.add),
                label: Text(context.tr('New entry')),
              )
            : null,
        bottomNavigationBar: NavigationBar(
          selectedIndex: _tab,
          onDestinationSelected: _go,
          destinations: [
            NavigationDestination(key: const Key('nav-home'), icon: const Icon(Icons.home_outlined), selectedIcon: const Icon(Icons.home), label: context.tr('Home')),
            NavigationDestination(
                key: const Key('nav-masters'), icon: const Icon(Icons.folder_copy_outlined), selectedIcon: const Icon(Icons.folder_copy), label: context.tr('Masters')),
            NavigationDestination(
                key: const Key('nav-entries'), icon: const Icon(Icons.edit_note_outlined), selectedIcon: const Icon(Icons.edit_note), label: context.tr('Entries')),
            NavigationDestination(
                key: const Key('nav-reports'), icon: const Icon(Icons.insert_chart_outlined), selectedIcon: const Icon(Icons.insert_chart), label: context.tr('Reports')),
            NavigationDestination(key: const Key('nav-more'), icon: const Icon(Icons.grid_view_outlined), selectedIcon: const Icon(Icons.grid_view), label: context.tr('More')),
          ],
        ),
      ),
    );
  }

  /// The company's working financial year (e.g. back to the old year for late entries); it is the company's, so it
  /// changes for everyone working in it.
  Future<void> _switchYear(BuildContext context, WidgetRef ref, WorkingYear year) async {
    final chosen = await showModalBottomSheet<int>(
      context: context,
      builder: (context) => SafeArea(
        child: ListView(
          shrinkWrap: true,
          padding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
          children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(12, 0, 12, 4),
              child: Text('Financial year', style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            ),
            Padding(
              padding: const EdgeInsets.fromLTRB(12, 0, 12, 8),
              child: Text('Vouchers are dated and numbered in the working year. It changes for everyone in this company.',
                  style: Theme.of(context).textTheme.bodySmall),
            ),
            for (final y in year.years)
              ListTile(
                leading: const Icon(Icons.event_outlined),
                title: Text(y.label),
                subtitle: Text('${day(y.start)} - ${day(y.end)}'),
                trailing: y.id == year.currentId ? Icon(Icons.check_circle, color: Theme.of(context).colorScheme.primary) : null,
                selected: y.id == year.currentId,
                onTap: () => Navigator.pop(context, y.id),
              ),
          ],
        ),
      ),
    );
    if (chosen == null || chosen == year.currentId || !context.mounted) return;
    try {
      await ref.read(financialYearRepositoryProvider).select(chosen);
      ref.invalidate(workingYearProvider);
      if (context.mounted) {
        final label = year.years.firstWhere((y) => y.id == chosen).label;
        ScaffoldMessenger.of(context)
          ..hideCurrentSnackBar()
          ..showSnackBar(SnackBar(content: Text('Working in financial year $label')));
      }
    } catch (e) {
      if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  Future<void> _switchCompany(BuildContext context, WidgetRef ref) async {
    final state = ref.read(companyControllerProvider).value;
    final memberships = state is CompanyActive ? state.memberships : const <Membership>[];
    final current = ref.read(activeCompanyProvider).companyId;
    final canCreate = ref.read(canCreateCompanyProvider).value ?? false;
    final chosen = await showModalBottomSheet<String>(
      context: context,
      builder: (context) => SafeArea(
        child: ListView(
          shrinkWrap: true,
          padding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
          children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(12, 0, 12, 8),
              child: Text('Switch company', style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            ),
            for (final m in memberships.where((m) => m.companyActive))
              ListTile(
                leading: CircleAvatar(child: Text(initials(m.name))),
                title: Text(m.name),
                subtitle: Text(roleLabel(m.role)),
                trailing: m.companyId == current ? Icon(Icons.check_circle, color: Theme.of(context).colorScheme.primary) : null,
                selected: m.companyId == current,
                onTap: () => Navigator.pop(context, m.companyId),
              ),
            if (canCreate)
              ListTile(
                leading: const CircleAvatar(child: Icon(Icons.add)),
                title: const Text('New company'),
                onTap: () => Navigator.pop(context, ''),
              ),
          ],
        ),
      ),
    );
    if (chosen == null || chosen == current || !context.mounted) return;
    if (chosen.isEmpty) return createCompanyDialog(context, ref);
    try {
      await ref.read(companyControllerProvider.notifier).switchTo(chosen);
    } catch (e) {
      if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }
}

/// Home: the company and year, the menu search, Quick entry, the year's chart, recent entries and report shortcuts.
class _HomeTab extends ConsumerWidget {
  const _HomeTab({required this.company, required this.onSwitch, required this.yearLabel, required this.onYear, required this.onSearch, required this.onAllReports});

  final CompanySession company;
  final VoidCallback? onSwitch, onYear;
  final String? yearLabel;
  final VoidCallback onSearch, onAllReports;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final access = accessOf(ref);
    final quick = ref.watch(quickEntriesProvider).where((t) => access.can(voucherRight(t), 'add')).toList();
    final reports = favouriteReports.where((r) => r.allowedFor(access)).toList();
    final canAdd = VoucherTypes.all.any((t) => access.can(voucherRight(t), 'add'));
    return RefreshIndicator(
      onRefresh: () async {
        ref.invalidate(recentVouchersProvider);
        ref.invalidate(monthlyTradeProvider);
        ref.invalidate(monthlyExpensesProvider);
        ref.invalidate(monthlyProfitProvider);
        refreshDashboardGraphs(ref);
        ref.invalidate(dueRemindersProvider);
        ref.invalidate(subscriptionProvider);
        ref.invalidate(accessProvider);
        await ref.read(recentVouchersProvider.future).catchError((_) => const <Never>[]);
      },
      child: ListView(
        padding: const EdgeInsets.fromLTRB(16, 4, 16, 96),
        children: [
          _CompanyHeader(company: company, onSwitch: onSwitch, yearLabel: yearLabel, onYear: onYear),
          const SizedBox(height: 14),
          // The menu search, where the eye starts.
          Material(
            color: theme.colorScheme.surfaceContainerHigh,
            borderRadius: BorderRadius.circular(28),
            child: InkWell(
              key: const Key('homeSearch'),
              borderRadius: BorderRadius.circular(28),
              onTap: onSearch,
              child: Padding(
                padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 14),
                child: Row(children: [
                  Icon(Icons.search, color: theme.colorScheme.onSurfaceVariant),
                  const SizedBox(width: 12),
                  Expanded(
                    child: Text(context.tr('Search entries, reports, masters'),
                        maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.bodyLarge?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                  ),
                ]),
              ),
            ),
          ),
          if (canAdd)
            SectionHeading(
              'Quick entry',
              action: TextButton.icon(key: const Key('editQuick'), onPressed: () => showQuickEntryEditor(context), icon: const Icon(Icons.tune, size: 18), label: Text(context.tr('Edit'))),
            ),
          if (!canAdd)
            const SizedBox.shrink()
          else if (quick.isEmpty)
            Card(
              child: ListTile(
                leading: const Icon(Icons.push_pin_outlined),
                title: const Text('Pin the entries you make every day'),
                subtitle: const Text('They open here in one tap.'),
                onTap: () => showQuickEntryEditor(context),
              ),
            )
          else ...[
            TileGrid(children: [
              for (final t in quick)
                EntryTile(t, key: Key('quick-entry-${t.index}'), onTap: () => openNewVoucher(context, t), onLongPress: () => openVoucherList(context, t)),
            ]),
            Padding(
              padding: const EdgeInsets.only(top: 6, left: 4),
              child: Text(context.tr('Tap for a new one · hold for the list'), style: theme.textTheme.labelSmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
            ),
          ],
          const SectionHeading('Recent entries'),
          const _RecentEntries(),
          // The graphs picked for this phone (Edit): the year's monthly card, top customers, items, dues and more. Below
          // the recent entries, so a few graphs do not push them off the screen.
          DashboardGraphsSection(heading: (action) => SectionHeading('Graphs', action: action)),
          if (reports.isNotEmpty) SectionHeading('Reports at hand', action: TextButton(onPressed: onAllReports, child: Text(context.tr('All reports')))),
          if (reports.isNotEmpty)
            SizedBox(
            height: 92,
            child: ListView.separated(
              scrollDirection: Axis.horizontal,
              itemCount: reports.length,
              separatorBuilder: (_, _) => const SizedBox(width: 10),
              itemBuilder: (context, i) {
                final r = reports[i];
                return SizedBox(
                  width: 132,
                  child: Card(
                    child: InkWell(
                      onTap: () => r.open(context),
                      child: Padding(
                        padding: const EdgeInsets.all(12),
                        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                          IconBadge(r.icon, color: r.color, size: 30),
                          const Spacer(),
                          Text(context.tr(r.title), maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w700)),
                        ]),
                      ),
                    ),
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }
}

/// The last vouchers made this year: a tap opens one.
class _RecentEntries extends ConsumerWidget {
  const _RecentEntries();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final access = accessOf(ref);
    // Only the types the role may see.
    final recent = ref.watch(recentVouchersProvider).whenData((rows) => [for (final r in rows) if (access.can(voucherRight(r.$1))) r]);
    return switch (recent) {
      AsyncData(:final value) when value.isEmpty => Card(
          child: Padding(
            padding: const EdgeInsets.all(20),
            child: Row(children: [
              Icon(Icons.inbox_outlined, color: theme.colorScheme.onSurfaceVariant),
              const SizedBox(width: 12),
              const Expanded(child: Text('No entries this financial year yet. Tap New entry to make one.')),
            ]),
          ),
        ),
      AsyncData(:final value) => GroupCard(children: [
          for (final (t, v) in value)
            ListTile(
              shape: const RoundedRectangleBorder(),
              leading: IconBadge(voucherLook(t).$1, color: voucherLook(t).$2, size: 40),
              title: Text(v.party.isEmpty ? v.number : v.party, maxLines: 1, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.w600)),
              subtitle: Text('${context.tr(t.title)} · ${v.number} · ${day(v.date)}${v.status == 1 ? ' · Suspended' : ''}',
                  maxLines: 1, overflow: TextOverflow.ellipsis),
              trailing: Text(money(v.net), style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
              onTap: () async {
                final container = ProviderScope.containerOf(context);
                // A POS bill opens in POS Bills (it is not edited in the voucher form).
                await Navigator.of(context).push(MaterialPageRoute(
                    builder: (_) => t == VoucherTypes.pos
                        // A suspended POS bill is in Suspended POS Bills.
                        ? PosBillsScreen(period: Period(v.date, v.date), suspended: v.status == 1)
                        : VoucherFormScreen(type: t, id: v.id)));
                container.invalidate(recentVouchersProvider);
              },
            ),
        ]),
      AsyncError(:final error) => Card(child: Padding(padding: const EdgeInsets.all(16), child: Text(errorMessage(error)))),
      _ => const Card(child: SizedBox(height: 96, child: Center(child: CircularProgressIndicator()))),
    };
  }
}

/// The gradient card naming the locked company, its role and working year.
class _CompanyHeader extends StatelessWidget {
  const _CompanyHeader({required this.company, required this.onSwitch, this.yearLabel, this.onYear});

  final CompanySession company;
  final VoidCallback? onSwitch;

  /// The working financial year (2026-27); tapping it picks another.
  final String? yearLabel;
  final VoidCallback? onYear;

  @override
  Widget build(BuildContext context) {
    final text = Theme.of(context).textTheme;
    Widget pill(Widget child) => Container(
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
          decoration: BoxDecoration(color: Colors.white.withValues(alpha: .18), borderRadius: BorderRadius.circular(20)),
          child: child,
        );
    return DecoratedBox(
      decoration: BoxDecoration(
        gradient: AppTheme.gradient,
        borderRadius: BorderRadius.circular(24),
        boxShadow: [BoxShadow(color: AppTheme.brand.withValues(alpha: .25), blurRadius: 20, offset: const Offset(0, 8))],
      ),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 14, 12, 14),
        child: Row(
          children: [
            // The company's logo (Company details), else its initials.
            CompanyLogoImage(
              size: 48,
              fallback: Container(
                width: 48,
                height: 48,
                alignment: Alignment.center,
                decoration: BoxDecoration(color: Colors.white.withValues(alpha: .18), borderRadius: BorderRadius.circular(14)),
                child: Text(initials(company.name), style: text.titleMedium?.copyWith(color: Colors.white, fontWeight: FontWeight.w800)),
              ),
            ),
            const SizedBox(width: 14),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(company.name, maxLines: 1, overflow: TextOverflow.ellipsis, style: text.titleMedium?.copyWith(color: Colors.white, fontWeight: FontWeight.w700)),
                  const SizedBox(height: 6),
                  Wrap(spacing: 6, runSpacing: 6, children: [
                    pill(Text(roleLabel(company.role), style: text.labelSmall?.copyWith(color: Colors.white, fontWeight: FontWeight.w600))),
                    if (yearLabel != null)
                      InkWell(
                        key: const Key('financialYear'),
                        onTap: onYear,
                        borderRadius: BorderRadius.circular(20),
                        child: pill(Row(mainAxisSize: MainAxisSize.min, children: [
                          const Icon(Icons.event_outlined, color: Colors.white, size: 14),
                          const SizedBox(width: 4),
                          Text('FY $yearLabel', style: text.labelSmall?.copyWith(color: Colors.white, fontWeight: FontWeight.w600)),
                          const Icon(Icons.arrow_drop_down, color: Colors.white, size: 16),
                        ])),
                      ),
                    // The plan and the day it runs to; tapping it opens Plans & billing to upgrade.
                    const _PlanPill(),
                  ]),
                ],
              ),
            ),
            if (onSwitch != null)
              IconButton(
                tooltip: 'Change company',
                onPressed: onSwitch,
                icon: const Icon(Icons.unfold_more, color: Colors.white),
                style: IconButton.styleFrom(backgroundColor: Colors.white.withValues(alpha: .15)),
              ),
          ],
        ),
      ),
    );
  }
}

/// "Standard · till 12 Jan 2027" on Home's header: the customer's plan and its expiry, a tap from the upgrade.
/// Hidden for the platform administrator and while the plans are off.
class _PlanPill extends ConsumerWidget {
  const _PlanPill();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final s = ref.watch(subscriptionProvider).value;
    if (s == null || s.exempt || !s.plansEnabled) return const SizedBox.shrink();
    final text = Theme.of(context).textTheme;
    final ends = planEndsOn(s);
    final expired = ends != null && !DateTime.now().isBefore(ends);
    return InkWell(
      key: const Key('planPill'),
      onTap: () => openPlans(context),
      borderRadius: BorderRadius.circular(20),
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
        decoration: BoxDecoration(
            color: expired ? Colors.red.withValues(alpha: .55) : Colors.white.withValues(alpha: .18), borderRadius: BorderRadius.circular(20)),
        child: Row(mainAxisSize: MainAxisSize.min, children: [
          const Icon(Icons.workspace_premium_outlined, color: Colors.white, size: 14),
          const SizedBox(width: 4),
          Text(
            [planName(s), if (ends != null) '${expired ? 'expired' : 'till'} ${day(ends)}'].join(' · '),
            style: text.labelSmall?.copyWith(color: Colors.white, fontWeight: FontWeight.w600),
          ),
        ]),
      ),
    );
  }
}

/// A blocked user: nothing of the company, only signing out.
class _Blocked extends ConsumerWidget {
  const _Blocked();

  @override
  Widget build(BuildContext context, WidgetRef ref) => Scaffold(
        key: const Key('userBlocked'),
        body: Center(
          child: Padding(
            padding: const EdgeInsets.all(32),
            child: Column(mainAxisSize: MainAxisSize.min, children: [
              Icon(Icons.block, size: 56, color: Theme.of(context).colorScheme.error),
              const SizedBox(height: 16),
              Text('Your user is blocked', style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
              const SizedBox(height: 8),
              const Text('Ask your company\'s administrator to unblock you.', textAlign: TextAlign.center),
              const SizedBox(height: 24),
              FilledButton(onPressed: () => ref.read(authRepositoryProvider).signOut(), child: const Text('Sign out')),
            ]),
          ),
        ),
      );
}
