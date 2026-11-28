import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/theme.dart';
import '../../../core/errors/error_message.dart';
import '../../auth/application/auth_providers.dart';
import '../application/company_providers.dart';
import '../domain/company.dart';

/// Choose the company to work in, or create the first one.
class CompanyPickerScreen extends ConsumerWidget {
  const CompanyPickerScreen({super.key, required this.memberships});

  final List<Membership> memberships;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final canCreate = ref.watch(canCreateCompanyProvider).value ?? false;
    return Scaffold(
      appBar: AppBar(
        title: const Text('Select company'),
        actions: [
          IconButton(
            tooltip: 'Refresh',
            icon: const Icon(Icons.refresh),
            onPressed: () => _run(context, () => ref.read(companyControllerProvider.notifier).refresh()),
          ),
          IconButton(
            tooltip: 'Sign out',
            icon: const Icon(Icons.logout),
            onPressed: () => ref.read(authRepositoryProvider).signOut(),
          ),
        ],
      ),
      body: memberships.isEmpty
          ? _NoCompany(canCreate: canCreate)
          : ListView.separated(
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 96),
              itemCount: memberships.length,
              separatorBuilder: (_, _) => const SizedBox(height: 10),
              itemBuilder: (context, i) {
                final m = memberships[i];
                return Card(
                  child: ListTile(
                    contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
                    leading: CircleAvatar(radius: 24, child: Text(initials(m.name), style: const TextStyle(fontWeight: FontWeight.w700))),
                    title: Text(m.name, style: const TextStyle(fontWeight: FontWeight.w600)),
                    subtitle: Text(roleLabel(m.role)),
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => _run(context, () => ref.read(companyControllerProvider.notifier).switchTo(m.companyId)),
                  ),
                );
              },
            ),
      floatingActionButton: canCreate
          ? FloatingActionButton.extended(
              onPressed: () => createCompanyDialog(context, ref),
              icon: const Icon(Icons.add),
              label: const Text('New company'),
            )
          : null,
    );
  }
}

class _NoCompany extends StatelessWidget {
  const _NoCompany({required this.canCreate});

  final bool canCreate;

  @override
  Widget build(BuildContext context) => Center(
        child: Padding(
          padding: const EdgeInsets.all(32),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const IconBadge(Icons.apartment_outlined, size: 88),
              const SizedBox(height: 24),
              Text(canCreate ? 'No company yet' : 'Waiting for access',
                  style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
              const SizedBox(height: 8),
              Text(
                canCreate
                    ? 'Create the first one.'
                    : 'Your e-mail is not in any company yet.\n\nAsk your administrator to add your e-mail to your company, then tap refresh.',
                textAlign: TextAlign.center,
                style: TextStyle(color: Theme.of(context).colorScheme.onSurfaceVariant),
              ),
            ],
          ),
        ),
      );
}

String roleLabel(String role) => switch (role) { 'owner' => 'Owner', 'admin' => 'Administrator', _ => 'Member' };

Future<void> _run(BuildContext context, Future<void> Function() action) async {
  final messenger = ScaffoldMessenger.of(context);
  try {
    await action();
  } catch (e) {
    messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
  }
}

/// Company › New Company (platform administrators): its name and, optionally, the customer's e-mail who will own it.
Future<void> createCompanyDialog(BuildContext context, WidgetRef ref) async {
  final name = TextEditingController();
  final owner = TextEditingController();
  final ok = await showDialog<bool>(
    context: context,
    builder: (context) => AlertDialog(
      title: const Text('New company'),
      content: Column(mainAxisSize: MainAxisSize.min, children: [
        TextField(
          controller: name,
          autofocus: true,
          textCapitalization: TextCapitalization.words,
          decoration: const InputDecoration(labelText: 'Company name'),
        ),
        const SizedBox(height: 12),
        TextField(
          controller: owner,
          keyboardType: TextInputType.emailAddress,
          decoration: const InputDecoration(labelText: "Customer's e-mail (owner, optional)"),
        ),
      ]),
      actions: [
        TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
        FilledButton(onPressed: () => Navigator.pop(context, true), child: const Text('Create')),
      ],
    ),
  );
  final companyName = name.text.trim();
  final ownerEmail = owner.text.trim();
  name.dispose();
  owner.dispose();
  if (ok != true || companyName.isEmpty || !context.mounted) return;
  await _run(context, () => ref.read(companyControllerProvider.notifier).create(companyName, ownerEmail: ownerEmail));
}
