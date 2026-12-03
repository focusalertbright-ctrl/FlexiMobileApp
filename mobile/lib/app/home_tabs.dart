import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../core/format.dart';
import '../core/l10n/app_language.dart';
import '../features/account/account_deletion.dart';
import '../features/auth/application/auth_providers.dart';
import '../features/auth/presentation/change_password_screen.dart';
import '../features/company/application/company_providers.dart';
import '../features/company/presentation/company_logo_card.dart';
import '../features/company/presentation/company_picker_screen.dart';
import '../features/pos/pos_reports.dart';
import '../features/security/rights.dart';
import '../features/subscription/subscription.dart';
import '../features/subscription/subscription_screens.dart';
import '../features/transactions/application/voucher_providers.dart';
import '../features/transactions/domain/voucher_types.dart';
import '../features/transactions/presentation/estimation_paper.dart';
import '../features/sales_orders/sales_order_screens.dart';
import '../features/transactions/presentation/voucher_list_screen.dart';
import 'brand.dart';
import 'menu_catalog.dart';
import 'theme.dart';

/// A new voucher of [t] (unless the user lacks the right to add one, or the company is read-only or at the month's
/// limit); the home screen's recent entries and the month's count refresh after it.
Future<void> openNewVoucher(BuildContext context, VoucherType t) async {
  final container = ProviderScope.containerOf(context);
  final access = container.read(accessProvider).value ?? Access.everything;
  if (!access.can(voucherRight(t), 'add')) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Your role does not allow adding a ${t.title}.')));
    return;
  }
  if (!await ensureCanEnter(context) || !context.mounted) return;
  await newVoucher(context, t);
  container.invalidate(recentVouchersProvider);
  container.invalidate(subscriptionProvider);
}

/// [t]'s vouchers of the working year (POS: the POS bills).
Future<void> openVoucherList(BuildContext context, VoucherType t) async {
  final container = ProviderScope.containerOf(context);
  await Navigator.of(context).push(MaterialPageRoute(
      builder: (_) => switch (t.index) {
            4101 => const PosBillsScreen(),
            // Each order with how far it is invoiced, delivered, closed.
            3301 => const SalesOrdersScreen(),
            _ => VoucherListScreen(type: t),
          }));
  container.invalidate(recentVouchersProvider);
  container.invalidate(subscriptionProvider);
}

/// The section heading of a tab: tinted icon and name, with an optional action at the end.
class SectionHeading extends StatelessWidget {
  const SectionHeading(this.title, {super.key, this.icon, this.color, this.action});

  final String title;
  final IconData? icon;
  final Color? color;
  final Widget? action;

  @override
  Widget build(BuildContext context) => Padding(
        padding: const EdgeInsets.fromLTRB(4, 20, 0, 8),
        child: Row(children: [
          if (icon != null) ...[IconBadge(icon!, color: color, size: 28), const SizedBox(width: 10)],
          Expanded(child: Text(context.tr(title), style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700))),
          ?action,
        ]),
      );
}

/// A row leading to a report, master or setting.
class MenuRow extends StatelessWidget {
  const MenuRow(this.item, {super.key, this.trailing});

  final MenuItem item;
  final Widget? trailing;

  @override
  Widget build(BuildContext context) => ListTile(
        key: item.key,
        shape: const RoundedRectangleBorder(),
        leading: IconBadge(item.icon, color: item.color, size: 40),
        title: Text(context.tr(item.title), style: const TextStyle(fontWeight: FontWeight.w600)),
        subtitle: item.subtitle == null ? null : Text(item.subtitle!, maxLines: 2, overflow: TextOverflow.ellipsis),
        trailing: trailing ?? const Icon(Icons.chevron_right),
        onTap: () => item.open(context),
      );
}

/// Rows in one rounded card, divided.
class GroupCard extends StatelessWidget {
  const GroupCard({super.key, required this.children});

  final List<Widget> children;

  @override
  Widget build(BuildContext context) => Card(
        child: Column(children: [
          for (var i = 0; i < children.length; i++) ...[if (i > 0) const Divider(indent: 72), children[i]],
        ]),
      );
}

/// A voucher type as a square tile: the quick entries and the New entry sheet.
class EntryTile extends StatelessWidget {
  const EntryTile(this.type, {super.key, required this.onTap, this.onLongPress});

  final VoucherType type;
  final VoidCallback onTap;
  final VoidCallback? onLongPress;

  @override
  Widget build(BuildContext context) {
    final (icon, color) = voucherLook(type);
    final text = Theme.of(context).textTheme;
    return Material(
      color: color.withValues(alpha: .08),
      borderRadius: BorderRadius.circular(18),
      child: InkWell(
        borderRadius: BorderRadius.circular(18),
        onTap: onTap,
        onLongPress: onLongPress,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(4, 10, 4, 8),
          child: Column(mainAxisAlignment: MainAxisAlignment.center, children: [
            Container(
              width: 40,
              height: 40,
              decoration: BoxDecoration(color: color, borderRadius: BorderRadius.circular(13)),
              child: Icon(icon, color: Colors.white, size: 22),
            ),
            const SizedBox(height: 8),
            Text(context.tr(type.title),
                textAlign: TextAlign.center,
                maxLines: 2,
                overflow: TextOverflow.ellipsis,
                style: text.labelMedium?.copyWith(fontWeight: FontWeight.w600, height: 1.15)),
          ]),
        ),
      ),
    );
  }
}

/// Square tiles, [columns] to a row.
class TileGrid extends StatelessWidget {
  const TileGrid({super.key, required this.children, this.columns = 4, this.aspect = .95});

  final List<Widget> children;
  final int columns;
  final double aspect;

  @override
  Widget build(BuildContext context) => GridView.count(
        crossAxisCount: columns,
        mainAxisSpacing: 10,
        crossAxisSpacing: 10,
        childAspectRatio: aspect,
        shrinkWrap: true,
        padding: EdgeInsets.zero,
        physics: const NeverScrollableScrollPhysics(),
        children: children,
      );
}

/// Every entry the app makes, by menu: a tap opens a new one.
Future<void> showNewEntrySheet(BuildContext context) async {
  final access = ProviderScope.containerOf(context).read(accessProvider).value ?? Access.everything;
  final sections = [
    for (final s in entrySections)
      if (s.items.where((t) => access.can(voucherRight(t), 'add')).toList() case final types when types.isNotEmpty) MenuSection(s.title, s.icon, s.color, types),
  ];
  final chosen = await showModalBottomSheet<VoucherType>(
    context: context,
    isScrollControlled: true,
    builder: (context) => DraggableScrollableSheet(
      expand: false,
      initialChildSize: .7,
      maxChildSize: .92,
      builder: (context, scroll) => ListView(
        controller: scroll,
        padding: const EdgeInsets.fromLTRB(16, 0, 16, 24),
        children: [
          Text(context.tr('New entry'), style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
          if (sections.isEmpty) const Padding(padding: EdgeInsets.all(24), child: Text('Your role does not allow adding entries.')),
          for (final s in sections) ...[
            SectionHeading(s.title, icon: s.icon, color: s.color),
            TileGrid(children: [for (final t in s.items) EntryTile(t, key: Key('new-${t.index}'), onTap: () => Navigator.pop(context, t))]),
          ],
        ],
      ),
    ),
  );
  if (chosen != null && context.mounted) await openNewVoucher(context, chosen);
}

/// Which entries Quick entry shows, ticked in the order they are wanted.
Future<void> showQuickEntryEditor(BuildContext context) => showModalBottomSheet<void>(
      context: context,
      isScrollControlled: true,
      builder: (context) => DraggableScrollableSheet(
        expand: false,
        initialChildSize: .75,
        maxChildSize: .92,
        builder: (context, scroll) => Consumer(builder: (context, ref, _) {
          final chosen = ref.watch(quickEntriesProvider);
          final controller = ref.read(quickEntriesProvider.notifier);
          final access = accessOf(ref);
          return ListView(
            controller: scroll,
            padding: const EdgeInsets.fromLTRB(8, 0, 8, 24),
            children: [
              Padding(
                padding: const EdgeInsets.symmetric(horizontal: 16),
                child: Text(context.tr('Quick entry'), style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
              ),
              Padding(
                padding: const EdgeInsets.fromLTRB(16, 4, 16, 0),
                child: Text('Tick the entries you make every day (up to ${QuickEntriesController.max}). They show on Home in this order.',
                    style: Theme.of(context).textTheme.bodySmall),
              ),
              for (final s in entrySections)
                if (s.items.where((t) => access.can(voucherRight(t), 'add')).toList() case final types when types.isNotEmpty) ...[
                Padding(padding: const EdgeInsets.symmetric(horizontal: 8), child: SectionHeading(s.title, icon: s.icon, color: s.color)),
                for (final t in types)
                  CheckboxListTile(
                    key: Key('quick-${t.index}'),
                    value: controller.contains(t),
                    secondary: IconBadge(voucherLook(t).$1, color: voucherLook(t).$2, size: 36),
                    title: Text(context.tr(t.title)),
                    subtitle: controller.contains(t) ? Text('#${chosen.indexWhere((c) => c.index == t.index) + 1} on Home') : null,
                    onChanged: (_) async {
                      if (!await controller.toggle(t) && context.mounted) {
                        ScaffoldMessenger.of(context).showSnackBar(
                            SnackBar(content: Text('Quick entry holds ${QuickEntriesController.max}. Untick one first.')));
                      }
                    },
                  ),
              ],
              Padding(
                padding: const EdgeInsets.fromLTRB(16, 12, 16, 0),
                child: OutlinedButton.icon(
                  onPressed: () => controller.save(QuickEntriesController.usual),
                  icon: const Icon(Icons.restart_alt),
                  label: const Text('Back to the usual four'),
                ),
              ),
            ],
          );
        }),
      ),
    );

/// The Entries tab: every entry by menu; a tap lists its vouchers, + makes a new one, the pin puts it on Quick entry.
class EntriesTab extends ConsumerWidget {
  const EntriesTab({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    ref.watch(quickEntriesProvider);
    final quick = ref.read(quickEntriesProvider.notifier);
    final access = accessOf(ref);
    final sections = [
      for (final s in entrySections)
        if (s.items.where((t) => canEnter(access, t)).toList() case final types when types.isNotEmpty) MenuSection(s.title, s.icon, s.color, types),
    ];
    return ListView(
      padding: const EdgeInsets.fromLTRB(16, 0, 16, 96),
      children: [
        if (sections.isEmpty) const Padding(padding: EdgeInsets.all(32), child: Text('Your role has no entries. Ask your administrator.', textAlign: TextAlign.center)),
        for (final s in sections) ...[
          SectionHeading(s.title, icon: s.icon, color: s.color),
          GroupCard(children: [
            for (final t in s.items)
              ListTile(
                key: Key('entry-${t.index}'),
                shape: const RoundedRectangleBorder(),
                contentPadding: const EdgeInsets.only(left: 16, right: 8),
                leading: IconBadge(voucherLook(t).$1, color: voucherLook(t).$2, size: 40),
                title: Text(context.tr(t.title), style: const TextStyle(fontWeight: FontWeight.w600)),
                subtitle: Text(context.tr(quick.contains(t) ? 'On Quick entry' : 'Tap for the list')),
                onTap: () => openVoucherList(context, t),
                trailing: Row(mainAxisSize: MainAxisSize.min, children: [
                  if (access.can(voucherRight(t), 'add')) ...[
                  IconButton(
                    tooltip: quick.contains(t) ? 'Remove from Quick entry' : 'Add to Quick entry',
                    icon: Icon(quick.contains(t) ? Icons.push_pin : Icons.push_pin_outlined),
                    color: quick.contains(t) ? Theme.of(context).colorScheme.primary : null,
                    onPressed: () async {
                      if (!await quick.toggle(t) && context.mounted) {
                        ScaffoldMessenger.of(context).showSnackBar(
                            SnackBar(content: Text('Quick entry holds ${QuickEntriesController.max}. Unpin one first.')));
                      }
                    },
                  ),
                  IconButton.filledTonal(tooltip: 'New ${t.title}', icon: const Icon(Icons.add), onPressed: () => openNewVoucher(context, t)),
                  ],
                ]),
              ),
          ]),
        ],
      ],
    );
  }
}

/// The Reports tab: every report by menu, with a search.
class ReportsTab extends ConsumerStatefulWidget {
  const ReportsTab({super.key});

  @override
  ConsumerState<ReportsTab> createState() => _ReportsTabState();
}

class _ReportsTabState extends ConsumerState<ReportsTab> {
  final _search = TextEditingController();
  String _query = '';

  @override
  void dispose() {
    _search.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final q = _query.trim().toLowerCase();
    final access = accessOf(ref);
    bool match(MenuItem i) => i.allowedFor(access) && (q.isEmpty || i.title.toLowerCase().contains(q) || context.tr(i.title).toLowerCase().contains(q));
    final sections = [
      for (final s in reportSections)
        if (s.items.where(match).toList() case final items when items.isNotEmpty) MenuSection(s.title, s.icon, s.color, items),
    ];
    return ListView(
      padding: const EdgeInsets.fromLTRB(16, 4, 16, 32),
      children: [
        TextField(
          key: const Key('reportSearch'),
          decoration: InputDecoration(
            hintText: context.tr('Search reports'),
            prefixIcon: const Icon(Icons.search),
            suffixIcon: _query.isEmpty
                ? null
                : IconButton(
                    tooltip: 'Clear',
                    icon: const Icon(Icons.close),
                    onPressed: () => setState(() {
                          _search.clear();
                          _query = '';
                        })),
          ),
          controller: _search,
          onChanged: (v) => setState(() => _query = v),
        ),
        if (sections.isEmpty)
          Padding(
              padding: const EdgeInsets.all(32),
              child: Text(q.isEmpty ? 'Your role has no reports. Ask your administrator.' : 'No report called "$_query".', textAlign: TextAlign.center)),
        for (final s in sections) ...[
          SectionHeading(s.title, icon: s.icon, color: s.color),
          GroupCard(children: [for (final i in s.items) MenuRow(i)]),
        ],
      ],
    );
  }
}

/// The Masters tab: accounts, products, cities, payment terms, units, banks and reminders the role may open.
class MastersTab extends ConsumerWidget {
  const MastersTab({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final allowed = masters.where((m) => m.allowedFor(accessOf(ref))).toList();
    if (allowed.isEmpty) {
      return const Center(child: Padding(padding: EdgeInsets.all(32), child: Text('Your role does not include any masters.', textAlign: TextAlign.center)));
    }
    return ListView(
      key: const Key('mastersList'),
      padding: const EdgeInsets.fromLTRB(16, 8, 16, 32),
      children: [
        GroupCard(children: [for (final m in allowed) MenuRow(m, key: Key('master-${m.title}'))]),
      ],
    );
  }
}

/// The More tab: the company, this phone's settings, the administrator's tools, signing out.
class MoreTab extends ConsumerWidget {
  const MoreTab({super.key, required this.onSwitchCompany});

  /// Null unless the user may move between companies.
  final VoidCallback? onSwitchCompany;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final company = ref.watch(activeCompanyProvider);
    final access = accessOf(ref);
    // A staff user's own address is the app's, not one to show: their name and user name instead.
    final email = access.userName == null ? ref.read(authRepositoryProvider).currentUser?.email ?? '' : '';
    final who = access.userName == null ? email : (access.name ?? access.userName!);
    final theme = Theme.of(context);
    final allowedCompany = companyItems.where((i) => i.allowedFor(access)).toList();
    return ListView(
      key: const Key('moreList'),
      padding: const EdgeInsets.fromLTRB(16, 0, 16, 32),
      children: [
        Card(
          child: ListTile(
            contentPadding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
            leading: CircleAvatar(
              radius: 24,
              backgroundColor: theme.colorScheme.primaryContainer,
              child: Text(initials(who.split('@').first), style: TextStyle(color: theme.colorScheme.onPrimaryContainer, fontWeight: FontWeight.w700)),
            ),
            title: Text(who.isEmpty ? company.name : who, style: const TextStyle(fontWeight: FontWeight.w700)),
            subtitle: Text([
              company.name,
              if (access.userName != null) 'User name: ${access.userName}',
              access.all ? roleLabel(company.role) : 'Role: ${access.role ?? 'none yet'}',
            ].join(' · ')),
            trailing: const CompanyLogoImage(size: 44, radius: 10, fallback: SizedBox.shrink()),
          ),
        ),
        // Hidden while the platform administrator has the plans off.
        if (ref.watch(subscriptionProvider).value case final s? when !s.plansEnabled && !s.exempt)
          const SizedBox.shrink()
        else ...[
          const SectionHeading('Plans & billing'),
          switch (ref.watch(subscriptionProvider)) {
            AsyncData(:final value) => SubscriptionSummary(value, key: const Key('subscriptionSummary'), onTap: () => openPlans(context)),
            AsyncError() => Card(child: ListTile(leading: const Icon(Icons.workspace_premium_outlined), title: const Text('Plans & billing'), onTap: () => openPlans(context))),
            _ => const Card(child: SizedBox(height: 96, child: Center(child: CircularProgressIndicator()))),
          },
        ],
        if (allowedCompany.isNotEmpty) ...[
          const SectionHeading('Company', key: Key('menu-company')),
          GroupCard(children: [for (final i in allowedCompany) MenuRow(i)]),
        ],
        const SectionHeading('Settings'),
        GroupCard(children: [
          MenuRow(MenuItem(languageItem.title, languageItem.icon, languageItem.open, subtitle: languageOf(ref.watch(languageProvider)).native)),
          if (accessOf(ref).canOpen(voucherRight(VoucherTypes.estimation)))
            MenuRow(MenuItem('Estimation print', Icons.print_outlined, showEstimationPaperSheet, subtitle: paperText(ref.watch(estimationPaperProvider))),
                key: const Key('menu-estimationPaper')),
          MenuRow(MenuItem('Change password', Icons.password, (c) => push(c, const ChangePasswordScreen()),
              subtitle: 'Set a new password for this sign-in'), key: const Key('menu-changePassword')),
          MenuRow(MenuItem('Delete account', Icons.person_remove_outlined, (c) => push(c, const DeleteAccountScreen()),
              subtitle: 'Delete your sign-in and your data', color: theme.colorScheme.error), key: const Key('menu-deleteAccount')),
        ]),
        const SectionHeading('Help'),
        GroupCard(children: [MenuRow(supportItem)]),
        if (onSwitchCompany != null) ...[
          const SectionHeading('Administrator', key: Key('menu-admin')),
          GroupCard(children: [
            for (final i in adminItemsFor(ref)) MenuRow(i),
            ListTile(
              shape: const RoundedRectangleBorder(),
              leading: const IconBadge(Icons.swap_horiz, size: 40),
              title: Text(context.tr('Switch company'), style: const TextStyle(fontWeight: FontWeight.w600)),
              trailing: const Icon(Icons.chevron_right),
              onTap: onSwitchCompany,
            ),
          ]),
        ],
        const SizedBox(height: 20),
        GroupCard(children: [
          ListTile(
            key: const Key('signOut'),
            shape: const RoundedRectangleBorder(),
            leading: IconBadge(Icons.logout, color: theme.colorScheme.error, size: 40),
            title: Text(context.tr('Sign out'), style: TextStyle(fontWeight: FontWeight.w600, color: theme.colorScheme.error)),
            onTap: () => ref.read(authRepositoryProvider).signOut(),
          ),
        ]),
        // Which build this is, and when it was last updated.
        Padding(
          padding: const EdgeInsets.only(top: 16),
          child: Text('$appName\n${appVersionLine(day)}',
              key: const Key('appVersionLine'),
              textAlign: TextAlign.center,
              style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
        ),
      ],
    );
  }
}

/// Finds any entry, report, master or setting by name.
/// Closes with what to open, run with the home screen's context ([showMenuSearch]).
class MenuSearch extends SearchDelegate<void Function(BuildContext)?> {
  MenuSearch({required this.extra, this.access = Access.everything}) : super(searchFieldLabel: 'Search entries, reports, masters');

  /// The company's and the administrator's items, when the user has them.
  final List<MenuItem> extra;

  /// What the user's role shows.
  final Access access;

  @override
  List<Widget>? buildActions(BuildContext context) => [if (query.isNotEmpty) IconButton(tooltip: 'Clear', icon: const Icon(Icons.close), onPressed: () => query = '')];

  @override
  Widget? buildLeading(BuildContext context) => BackButton(onPressed: () => close(context, null));

  @override
  Widget buildResults(BuildContext context) => buildSuggestions(context);

  @override
  Widget buildSuggestions(BuildContext context) {
    final q = query.trim().toLowerCase();
    bool match(String title) => q.isEmpty || title.toLowerCase().contains(q) || context.tr(title).toLowerCase().contains(q);
    final entries = [for (final s in entrySections) ...s.items.where((t) => canEnter(access, t) && match(t.title))];
    final others = [
      for (final s in reportSections) ...s.items,
      ...masters,
      ...extra,
      languageItem,
      supportItem,
    ].where((i) => i.allowedFor(access) && match(i.title)).toList();
    if (entries.isEmpty && others.isEmpty) return Center(child: Padding(padding: const EdgeInsets.all(32), child: Text('Nothing called "$query".')));
    return ListView(padding: const EdgeInsets.symmetric(vertical: 8), children: [
      if (entries.isNotEmpty) const Padding(padding: EdgeInsets.symmetric(horizontal: 16), child: SectionHeading('Entries')),
      for (final t in entries)
        ListTile(
          leading: IconBadge(voucherLook(t).$1, color: voucherLook(t).$2, size: 40),
          title: Text(context.tr(t.title)),
          subtitle: const Text('Tap for the list'),
          trailing: access.can(voucherRight(t), 'add')
              ? IconButton.filledTonal(tooltip: 'New ${t.title}', icon: const Icon(Icons.add), onPressed: () => close(context, (c) => openNewVoucher(c, t)))
              : null,
          onTap: () => close(context, (c) => openVoucherList(c, t)),
        ),
      if (others.isNotEmpty) const Padding(padding: EdgeInsets.symmetric(horizontal: 16), child: SectionHeading('Reports, masters and settings')),
      for (final i in others)
        MenuRow(MenuItem(i.title, i.icon, (_) => close(context, i.open), subtitle: i.subtitle, color: i.color)),
    ]);
  }
}

/// The menu search; what is picked opens from [context].
Future<void> showMenuSearch(BuildContext context, {required List<MenuItem> extra}) async {
  final access = ProviderScope.containerOf(context).read(accessProvider).value ?? Access.everything;
  final open = await showSearch(context: context, delegate: MenuSearch(extra: extra, access: access));
  if (open != null && context.mounted) open(context);
}
