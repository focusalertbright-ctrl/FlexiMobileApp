import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import '../../core/widgets/single_flight.dart';
import '../company/application/company_providers.dart';
import 'admin_repository.dart';

/// Company data (platform administrator only): for the company being worked in, delete its transactions, delete all
/// its data (the default masters, its details, users, financial years and settings stay), or delete the company.
/// Each asks for the company's name to be typed.
class CompanyDataScreen extends ConsumerStatefulWidget {
  const CompanyDataScreen({super.key});

  @override
  ConsumerState<CompanyDataScreen> createState() => _CompanyDataScreenState();
}

class _CompanyDataScreenState extends ConsumerState<CompanyDataScreen> with SingleFlight {
  bool _busy = false;

  static const _actions = [
    (
      'transactions',
      'Delete transaction data only',
      'Every voucher of this company: invoices, bills, receipts, payments, journals, stock entries and their bills, stock '
          'and postings. Masters and settings stay; voucher numbers start again.',
      Icons.receipt_long_outlined,
    ),
    (
      'all',
      'Delete all data',
      'Every voucher, and every master this company added (accounts, products, cities, units, reminders, ...). The default '
          'masters stay, as do the company details, users, roles, financial years and all settings.',
      Icons.layers_clear_outlined,
    ),
    (
      'company',
      'Delete company',
      'The company and everything in it. Its members keep their sign-in and can register a company again.',
      Icons.domain_disabled_outlined,
    ),
  ];

  Future<void> _run(String kind, String title) => singleFlight('_run', () async {
      final company = ref.read(activeCompanyProvider);
      final typed = await showDialog<String>(context: context, builder: (_) => _ConfirmDialog(title: title, company: company.name));
      if (typed == null || !mounted) return;
      setState(() => _busy = true);
      try {
        final r = await ref.read(adminRepositoryProvider).delete(kind, company.companyId, typed);
        if (!mounted) return;
        if (!r.ok) {
          ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
          return;
        }
        final messenger = ScaffoldMessenger.of(context);
        final navigator = Navigator.of(context);
        messenger.showSnackBar(SnackBar(
          content: Text(switch (kind) {
            'transactions' => '${company.name}: transactions deleted.',
            'all' => '${company.name}: all data deleted; default masters kept.',
            _ => '${company.name} deleted.',
          }),
        ));
        // Everything shown came from the old data: start again from the company (or the company list).
        navigator.popUntil((route) => route.isFirst);
        await ref.read(companyControllerProvider.notifier).refresh();
      } catch (e) {
        if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
      } finally {
        if (mounted) setState(() => _busy = false);
      }
  });

  Future<void> _block(String id, String name, bool blocked) => singleFlight('_block', () async {
      if (blocked) {
        final yes = await showDialog<bool>(
          context: context,
          builder: (context) => AlertDialog(
            title: Text('Block $name?'),
            content: const Text('Its users cannot work in it until it is unblocked.'),
            actions: [
              TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
              FilledButton(key: const Key('blockConfirm'), onPressed: () => Navigator.pop(context, true), child: const Text('Block')),
            ],
          ),
        );
        if (yes != true || !mounted) return;
      }
      setState(() => _busy = true);
      try {
        final r = await ref.read(adminRepositoryProvider).setBlocked(id, blocked);
        if (!mounted) return;
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.ok ? '$name ${blocked ? 'blocked' : 'unblocked'}.' : r.summary)));
        ref.invalidate(adminCompaniesProvider);
        // Blocking the company being worked in: leave it.
        if (r.ok && blocked && id == ref.read(activeCompanyProvider).companyId) {
          Navigator.of(context).popUntil((route) => route.isFirst);
          await ref.read(companyControllerProvider.notifier).refresh();
        }
      } catch (e) {
        if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
      } finally {
        if (mounted) setState(() => _busy = false);
      }
  });

  @override
  Widget build(BuildContext context) {
    final company = ref.watch(activeCompanyProvider);
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Company data')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Text('Working in ${company.name}', style: theme.textTheme.titleMedium),
          const SizedBox(height: 4),
          Text('Only the platform administrator sees this. The deletes work on the company being worked in (switch company first); they cannot be undone.',
              style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
          const SizedBox(height: 16),
          for (final (kind, title, text, icon) in _actions)
            Card(
              child: ListTile(
                key: Key('admin-$kind'),
                leading: Icon(icon, color: theme.colorScheme.error),
                title: Text(title, style: const TextStyle(fontWeight: FontWeight.w600)),
                subtitle: Text(text),
                isThreeLine: true,
                enabled: !_busy,
                onTap: () => _run(kind, title),
              ),
            ),
          if (_busy) const Padding(padding: EdgeInsets.all(16), child: Center(child: CircularProgressIndicator())),
          const SizedBox(height: 24),
          Text('Block / unblock companies', style: theme.textTheme.titleMedium),
          const SizedBox(height: 4),
          Text('A blocked company cannot be worked in: its users see "Company blocked" when they sign in. Its data stays.',
              style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
          const SizedBox(height: 8),
          ref.watch(adminCompaniesProvider).when(
                loading: () => const Padding(padding: EdgeInsets.all(16), child: Center(child: CircularProgressIndicator())),
                error: (e, _) => Text(errorMessage(e)),
                data: (companies) => Card(
                  child: Column(children: [
                    for (final c in companies)
                      SwitchListTile(
                        key: Key('block-${c.id}'),
                        title: Text(c.name),
                        subtitle: Text(c.blocked ? 'Blocked' : 'Active',
                            style: TextStyle(color: c.blocked ? theme.colorScheme.error : theme.colorScheme.onSurfaceVariant)),
                        secondary: Icon(c.blocked ? Icons.block : Icons.check_circle_outline, color: c.blocked ? theme.colorScheme.error : null),
                        value: c.blocked,
                        onChanged: _busy ? null : (v) => _block(c.id, c.name, v),
                      ),
                  ]),
                ),
              ),
        ],
      ),
    );
  }
}

class _ConfirmDialog extends StatefulWidget {
  const _ConfirmDialog({required this.title, required this.company});

  final String title, company;

  @override
  State<_ConfirmDialog> createState() => _ConfirmDialogState();
}

class _ConfirmDialogState extends State<_ConfirmDialog> {
  String _typed = '';

  @override
  Widget build(BuildContext context) {
    final matches = _typed.trim() == widget.company.trim();
    return AlertDialog(
      title: Text('${widget.title}?'),
      content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
        Text('This cannot be undone. Type the company name to confirm:\n${widget.company}'),
        const SizedBox(height: 12),
        TextField(
          key: const Key('adminConfirmName'),
          autofocus: true,
          decoration: const InputDecoration(border: OutlineInputBorder(), isDense: true, hintText: 'Company name'),
          onChanged: (v) => setState(() => _typed = v),
        ),
      ]),
      actions: [
        TextButton(onPressed: () => Navigator.pop(context), child: const Text('Cancel')),
        FilledButton(
          key: const Key('adminConfirm'),
          style: FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error),
          onPressed: matches ? () => Navigator.pop(context, _typed.trim()) : null,
          child: const Text('Delete'),
        ),
      ],
    );
  }
}
