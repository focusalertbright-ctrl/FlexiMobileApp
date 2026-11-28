import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/format.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../../admin/admin_repository.dart';
import '../application/reminder_providers.dart';
import '../data/reminder_repository.dart';

/// Master › Reminders of the locked company.
class RemindersScreen extends ConsumerStatefulWidget {
  const RemindersScreen({super.key});

  @override
  ConsumerState<RemindersScreen> createState() => _RemindersScreenState();
}

class _RemindersScreenState extends ConsumerState<RemindersScreen> {
  int _reload = 0;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => ReminderFormScreen(id: id)));
    if (saved == true) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(reminderRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Reminders')),
      body: SearchList<Reminder>(
        hint: 'Name',
        reload: _reload,
        load: repo.search,
        empty: 'No reminders yet',
        itemBuilder: (context, r) => ListTile(
          title: Text(r.name),
          subtitle: Text([day(r.date), periodicText(r.periodic), if (r.description.isNotEmpty) r.description].join(' · '),
              maxLines: 2, overflow: TextOverflow.ellipsis),
          onTap: () => _open(r.id),
        ),
      ),
      floatingActionButton: FloatingActionButton.extended(onPressed: () => _open(0), icon: const Icon(Icons.add), label: const Text('New reminder')),
    );
  }
}

/// A reminder; id 0 is a new one. Pops true when it was saved or deleted.
class ReminderFormScreen extends ConsumerStatefulWidget {
  const ReminderFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<ReminderFormScreen> createState() => _ReminderFormScreenState();
}

class _ReminderFormScreenState extends ConsumerState<ReminderFormScreen> {
  late final Future<ReminderInput?> _loading = widget.id == 0 ? Future.value(ReminderInput()) : ref.read(reminderRepositoryProvider).load(widget.id);
  ReminderInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _run(Future<RpcResult> Function() action) async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await action();
      if (!mounted) return;
      if (r.ok) {
        ref.invalidate(dueRemindersProvider);
        Navigator.of(context).pop(true);
        return;
      }
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _delete() async {
    final yes = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Delete reminder?'),
        content: Text(_input!.name),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
          FilledButton(onPressed: () => Navigator.pop(context, true), child: const Text('Delete')),
        ],
      ),
    );
    if (yes == true) await _run(() => ref.read(reminderRepositoryProvider).delete(_input!.id));
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<ReminderInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Reminder not found.')));
        }
        final r = _input ??= snap.data!;
        String? err(String f) => _result?.error(f);
        void save() => _run(() => ref.read(reminderRepositoryProvider).save(r));
        return Scaffold(
          appBar: AppBar(title: Text(r.id == 0 ? 'New reminder' : 'Edit reminder'), actions: [
            if (r.id != 0) IconButton(tooltip: 'Delete', icon: const Icon(Icons.delete_outline), onPressed: _busy ? null : _delete),
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(fieldKey: const Key('reminderName'), label: 'Name', initial: r.name, error: err('name'), maxLength: 70,
                  capitalization: TextCapitalization.sentences, onChanged: (v) => r.name = v),
              const SizedBox(height: 4),
              InkWell(
                onTap: () async {
                  final picked = await showDatePicker(context: context, initialDate: r.date, firstDate: DateTime(2000), lastDate: DateTime(2100));
                  if (picked != null) setState(() => r.date = picked);
                },
                child: InputDecorator(
                  decoration: InputDecoration(labelText: 'Reminder Date', errorText: err('date'), border: const OutlineInputBorder()),
                  child: Text(day(r.date)),
                ),
              ),
              const SizedBox(height: 12),
              DropdownButtonFormField<int>(
                key: const Key('reminderPeriodic'),
                initialValue: r.periodic == 0 ? null : r.periodic,
                decoration: InputDecoration(labelText: 'Periodic', errorText: err('periodic'), border: const OutlineInputBorder()),
                items: [for (var i = 1; i < reminderPeriodic.length; i++) DropdownMenuItem(value: i, child: Text(reminderPeriodic[i]))],
                onChanged: (v) => setState(() => r.periodic = v ?? 0),
              ),
              const SizedBox(height: 12),
              FormText(fieldKey: const Key('reminderBefore'), label: 'Remind before (days)', initial: r.remindBefore, error: err('remindBefore'),
                  keyboard: TextInputType.number, maxLength: 4, onChanged: (v) => r.remindBefore = v),
              const SizedBox(height: 4),
              FormText(label: 'Description', initial: r.description, error: err('description'), maxLines: 4, maxLength: 1000,
                  capitalization: TextCapitalization.sentences, onChanged: (v) => r.description = v),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}

/// The reminders due now (the bell): overdue and those within their Remind before days. Done moves one to its next date.
class DueRemindersScreen extends ConsumerWidget {
  const DueRemindersScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final due = ref.watch(dueRemindersProvider);
    final notices = ref.watch(adminNoticesProvider).value ?? const <AdminNotice>[];
    final scheme = Theme.of(context).colorScheme;
    Future<void> markRead(Iterable<int> ids) async {
      try {
        await ref.read(adminRepositoryProvider).markRead(ids);
        ref.invalidate(adminNoticesProvider);
      } catch (e) {
        if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
      }
    }

    // Companies that signed up (the platform administrator's), above the reminders.
    final signups = <Widget>[
      if (notices.isNotEmpty) ...[
        ListTile(
          title: Text('New companies and payments', style: Theme.of(context).textTheme.titleSmall?.copyWith(color: scheme.primary)),
          trailing: TextButton(key: const Key('noticesReadAll'), onPressed: () => markRead(notices.map((n) => n.id)), child: const Text('Mark all read')),
        ),
        for (final n in notices)
          ListTile(
            key: Key('notice-${n.id}'),
            leading: Icon(n.kind == 'payment_request' ? Icons.currency_rupee : Icons.domain_add_outlined, color: scheme.primary),
            title: Text(n.companyName.isEmpty ? '(no name)' : n.companyName),
            subtitle: Text([if (n.ownerEmail.isNotEmpty) n.ownerEmail, '${n.kind == 'payment_request' ? 'Payment to verify' : 'Signed up'} ${day(n.createdAt)}'].join(' · ')),

            trailing: TextButton(onPressed: () => markRead([n.id]), child: const Text('Read')),
          ),
        const Divider(),
      ],
    ];
    Future<void> done(Reminder r) async {
      try {
        final (next, problem) = await ref.read(reminderRepositoryProvider).done(r.id);
        ref.invalidate(dueRemindersProvider);
        if (context.mounted) {
          ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(next != null ? '${r.name}: next on ${day(next)}' : problem!)));
        }
      } catch (e) {
        if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
      }
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Notifications'), actions: [
        IconButton(
          tooltip: 'All reminders',
          icon: const Icon(Icons.list_alt_outlined),
          onPressed: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const RemindersScreen())).then((_) => ref.invalidate(dueRemindersProvider)),
        ),
      ]),
      body: RefreshIndicator(
        onRefresh: () async {
          ref.invalidate(adminNoticesProvider);
          ref.invalidate(dueRemindersProvider);
          await ref.read(dueRemindersProvider.future);
        },
        child: due.when(
          loading: () => const Center(child: CircularProgressIndicator()),
          error: (e, _) => ListView(children: [Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(e)))]),
          data: (list) => list.isEmpty
              ? ListView(children: [...signups, const Padding(padding: EdgeInsets.all(32), child: Center(child: Text('No reminders due')))])
              : ListView.separated(
                  itemCount: list.length + 1,
                  separatorBuilder: (_, i) => i == 0 ? const SizedBox.shrink() : const Divider(height: 1),
                  itemBuilder: (context, k) {
                    if (k == 0) return Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: signups);
                    final r = list[k - 1];
                    return ListTile(
                      key: Key('due-${r.id}'),
                      leading: Icon(r.daysLeft < 0 ? Icons.warning_amber_rounded : Icons.notifications_active_outlined,
                          color: r.daysLeft <= 0 ? scheme.error : scheme.primary),
                      title: Text(r.name),
                      subtitle: Text([
                        '${r.when} · ${day(r.date)}${r.periodic > 0 ? ' · ${periodicText(r.periodic)}' : ''}',
                        if (r.description.isNotEmpty) r.description,
                      ].join('\n')),
                      isThreeLine: r.description.isNotEmpty,
                      trailing: TextButton(key: Key('done-${r.id}'), onPressed: () => done(r), child: const Text('Done')),
                      onTap: () => Navigator.of(context)
                          .push(MaterialPageRoute(builder: (_) => ReminderFormScreen(id: r.id)))
                          .then((_) => ref.invalidate(dueRemindersProvider)),
                    );
                  },
                ),
        ),
      ),
    );
  }
}

/// The header's bell: a badge with the number of reminders due, opening them.
class ReminderBell extends ConsumerWidget {
  const ReminderBell({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reminders = ref.watch(dueRemindersProvider).value?.length ?? 0;
    // The platform administrator is also told of companies signing up.
    final signups = ref.watch(adminNoticesProvider).value?.length ?? 0;
    final count = reminders + signups;
    return IconButton(
      key: const Key('reminderBell'),
      tooltip: count == 0
          ? 'Reminders'
          : [if (reminders > 0) '$reminders reminder${reminders == 1 ? '' : 's'} due', if (signups > 0) '$signups new compan${signups == 1 ? 'y' : 'ies'}']
              .join(', '),
      icon: Badge(
        isLabelVisible: count > 0,
        label: Text('$count'),
        child: Icon(count > 0 ? Icons.notifications_active : Icons.notifications_none),
      ),
      onPressed: () => Navigator.of(context)
          .push(MaterialPageRoute(builder: (_) => const DueRemindersScreen()))
          .then((_) {
        ref.invalidate(dueRemindersProvider);
        ref.invalidate(adminNoticesProvider);
      }),
    );
  }
}
