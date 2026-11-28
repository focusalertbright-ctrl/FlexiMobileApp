import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../app/theme.dart';
import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../auth/application/auth_providers.dart';
import 'rights.dart';
import 'users.dart';

void _snack(BuildContext context, String text) => ScaffoldMessenger.of(context)
  ..hideCurrentSnackBar()
  ..showSnackBar(SnackBar(content: Text(text)));

/// Administrator › Users: who signs in to the company and with which role. Owners and admins have every right; the
/// others get their role's.
class UsersScreen extends ConsumerWidget {
  const UsersScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final users = ref.watch(companyUsersProvider);
    final roles = ref.watch(rolesProvider).value ?? const <Role>[];
    return Scaffold(
      appBar: AppBar(title: const Text('Users'), actions: [
        TextButton.icon(
          key: const Key('openRoles'),
          onPressed: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const RolesScreen())).then((_) => ref.invalidate(rolesProvider)),
          icon: const Icon(Icons.badge_outlined),
          label: const Text('Roles'),
        ),
      ]),
      floatingActionButton: FloatingActionButton.extended(
        key: const Key('newUser'),
        onPressed: () => _newUser(context, ref, roles),
        icon: const Icon(Icons.person_add_alt_1),
        label: const Text('New user'),
      ),
      body: switch (users) {
        AsyncData(:final value) => RefreshIndicator(
            onRefresh: () async {
              ref.invalidate(rolesProvider);
              ref.invalidate(companyUsersProvider);
              await ref.read(companyUsersProvider.future);
            },
            child: _list(context, ref, value, roles),
          ),
        AsyncError(:final error) => Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(error)))),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }

  Widget _list(BuildContext context, WidgetRef ref, List<CompanyUser> users, List<Role> roles) {
    final theme = Theme.of(context);
    final full = users.where((u) => !u.pending && u.fullAccess).toList();
    final others = users.where((u) => !u.pending && !u.fullAccess).toList();
    final invited = users.where((u) => u.pending).toList();
    Widget heading(String text) => Padding(
          padding: const EdgeInsets.fromLTRB(20, 20, 20, 8),
          child: Text(text, style: theme.textTheme.titleSmall?.copyWith(color: theme.colorScheme.primary, fontWeight: FontWeight.w700)),
        );
    Widget tile(CompanyUser u) {
      final scheme = theme.colorScheme;
      final what = u.pending
          ? 'Invited · waiting for them to sign up'
          : u.fullAccess
              ? (u.access == 'owner' ? 'Owner · every right' : 'Admin · every right')
              : u.roleName == null
                  ? 'No role yet: no rights'
                  : 'Role: ${u.roleName}';
      return Card(
        margin: const EdgeInsets.fromLTRB(16, 0, 16, 8),
        child: ListTile(
          key: Key('user-${u.signIn}'),
          leading: CircleAvatar(
            backgroundColor: u.blocked ? scheme.errorContainer : scheme.primaryContainer,
            child: Icon(u.staff ? Icons.person_outline : u.fullAccess ? Icons.admin_panel_settings_outlined : Icons.alternate_email,
                color: u.blocked ? scheme.onErrorContainer : scheme.onPrimaryContainer),
          ),
          title: Text('${u.name}${u.you ? ' (you)' : ''}', style: const TextStyle(fontWeight: FontWeight.w600)),
          subtitle: Text('${u.staff ? 'User name: ${u.userName}' : u.email ?? ''}\n$what${u.blocked ? ' · Blocked' : ''}'),
          isThreeLine: true,
          trailing: u.fullAccess || u.you ? null : const Icon(Icons.chevron_right),
          onTap: u.fullAccess || u.you
              ? null
              : () async {
                  final changed = await showModalBottomSheet<bool>(
                      context: context, isScrollControlled: true, builder: (_) => _UserSheet(user: u, roles: roles));
                  if (changed == true) ref.invalidate(companyUsersProvider);
                },
        ),
      );
    }

    return ListView(
      padding: const EdgeInsets.only(bottom: 96),
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(20, 8, 20, 0),
          child: Text('Users sign in with your e-mail, their user name and their own password. Give each one a role to set what they can do.',
              style: theme.textTheme.bodySmall),
        ),
        if (others.isNotEmpty) ...[heading('Users'), for (final u in others) tile(u)],
        if (full.isNotEmpty) ...[heading('Full access'), for (final u in full) tile(u)],
        if (invited.isNotEmpty) ...[heading('Invited by e-mail'), for (final u in invited) tile(u)],
      ],
    );
  }

  Future<void> _newUser(BuildContext context, WidgetRef ref, List<Role> roles) async {
    if (roles.isEmpty) {
      final go = await showDialog<bool>(
        context: context,
        builder: (c) => AlertDialog(
          title: const Text('Make a role first'),
          content: const Text('A role says what its users can do: which masters, entries and reports. Make one, then add users to it.'),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('New role')),
          ],
        ),
      );
      if (go == true && context.mounted) {
        await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const RoleEditorScreen()));
        ref.invalidate(rolesProvider);
      }
      return;
    }
    final how = await showModalBottomSheet<String>(
      context: context,
      builder: (c) => SafeArea(
        child: Column(mainAxisSize: MainAxisSize.min, children: [
          ListTile(
            key: const Key('newStaff'),
            leading: const IconBadge(Icons.person_outline, size: 40),
            title: const Text('User name and password'),
            subtitle: const Text('They sign in with your e-mail, the user name and the password you set.'),
            onTap: () => Navigator.pop(c, 'staff'),
          ),
          ListTile(
            leading: const IconBadge(Icons.alternate_email, size: 40),
            title: const Text('By their own e-mail'),
            subtitle: const Text('For someone who signs in with their own e-mail account.'),
            onTap: () => Navigator.pop(c, 'email'),
          ),
          const SizedBox(height: 8),
        ]),
      ),
    );
    if (how == null || !context.mounted) return;
    final made = how == 'staff'
        ? await showModalBottomSheet<bool>(context: context, isScrollControlled: true, builder: (_) => _NewStaffSheet(roles: roles))
        : await _addByEmail(context, ref);
    if (made == true) ref.invalidate(companyUsersProvider);
  }

  Future<bool> _addByEmail(BuildContext context, WidgetRef ref) async {
    final email = TextEditingController();
    var admin = false;
    final ok = await showDialog<bool>(
      context: context,
      builder: (c) => StatefulBuilder(
        builder: (c, set) => AlertDialog(
          title: const Text('Add by e-mail'),
          content: Column(mainAxisSize: MainAxisSize.min, children: [
            TextField(controller: email, keyboardType: TextInputType.emailAddress, decoration: const InputDecoration(labelText: 'E-mail')),
            SwitchListTile(
              contentPadding: EdgeInsets.zero,
              value: admin,
              onChanged: (v) => set(() => admin = v),
              title: const Text('Admin'),
              subtitle: const Text('Every right, and manages users'),
            ),
          ]),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Add')),
          ],
        ),
      ),
    );
    if (ok != true || !context.mounted) return false;
    try {
      final now = await ref.read(usersRepositoryProvider).addMember(email.text, admin: admin);
      if (context.mounted) {
        _snack(context, now ? (admin ? 'Added as admin.' : 'Added. Tap them to give a role.') : 'Invited: they get the company when they sign up with ${email.text.trim()}.');
      }
      return true;
    } catch (e) {
      if (context.mounted) _snack(context, errorMessage(e));
      return false;
    }
  }
}

DropdownButtonFormField<int> _roleField(List<Role> roles, int? value, String? error, ValueChanged<int?> onChanged) => DropdownButtonFormField<int>(
      key: const Key('role'),
      initialValue: roles.any((r) => r.id == value) ? value : null,
      decoration: InputDecoration(labelText: 'Role', prefixIcon: const Icon(Icons.badge_outlined), errorText: error),
      items: [for (final r in roles) DropdownMenuItem(value: r.id, child: Text(r.name))],
      onChanged: onChanged,
    );

class _NewStaffSheet extends ConsumerStatefulWidget {
  const _NewStaffSheet({required this.roles});

  final List<Role> roles;

  @override
  ConsumerState<_NewStaffSheet> createState() => _NewStaffSheetState();
}

class _NewStaffSheetState extends ConsumerState<_NewStaffSheet> {
  final _name = TextEditingController();
  final _userName = TextEditingController();
  final _password = TextEditingController();
  late int? _role = widget.roles.length == 1 ? widget.roles.first.id : null;
  bool _hide = true, _busy = false;
  RpcResult? _result;

  @override
  void dispose() {
    _name.dispose();
    _userName.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref
          .read(usersRepositoryProvider)
          .createStaff(userName: _userName.text, name: _name.text, password: _password.text, roleId: _role ?? 0);
      if (!mounted) return;
      setState(() => _result = r);
      if (!r.ok) {
        if (r.message != null) _snack(context, r.message!);
        return;
      }
      final admin = ref.read(authRepositoryProvider).currentUser?.email ?? '';
      await showDialog<void>(
        context: context,
        builder: (c) => AlertDialog(
          icon: const Icon(Icons.check_circle_outline, size: 32),
          title: Text('${_name.text.trim()} can sign in'),
          content: SelectableText('On the sign-in screen, choose User and enter:\n\n'
              'Administrator\'s e-mail: $admin\n'
              'User name: ${_userName.text.trim().toLowerCase()}\n'
              'Password: the one you set'),
          actions: [FilledButton(onPressed: () => Navigator.pop(c), child: const Text('OK'))],
        ),
      );
      if (mounted) Navigator.pop(context, true);
    } catch (e) {
      if (mounted) _snack(context, errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) => Padding(
        padding: EdgeInsets.fromLTRB(20, 0, 20, MediaQuery.of(context).viewInsets.bottom + 20),
        child: SingleChildScrollView(
          child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
            Text('New user', style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 16),
            TextField(
                key: const Key('staffName'),
                controller: _name,
                textCapitalization: TextCapitalization.words,
                decoration: InputDecoration(labelText: 'Name', prefixIcon: const Icon(Icons.badge), errorText: _result?.error('name'))),
            const SizedBox(height: 12),
            TextField(
                key: const Key('staffUserName'),
                controller: _userName,
                autocorrect: false,
                decoration: InputDecoration(
                    labelText: 'User name', helperText: 'They sign in with it, e.g. ravi', prefixIcon: const Icon(Icons.person_outline), errorText: _result?.error('userName'))),
            const SizedBox(height: 12),
            TextField(
              key: const Key('staffPassword'),
              controller: _password,
              obscureText: _hide,
              decoration: InputDecoration(
                labelText: 'Password',
                helperText: 'At least 6 characters; tell it to them',
                prefixIcon: const Icon(Icons.lock_outline),
                errorText: _result?.error('password'),
                suffixIcon: IconButton(icon: Icon(_hide ? Icons.visibility : Icons.visibility_off), onPressed: () => setState(() => _hide = !_hide)),
              ),
            ),
            const SizedBox(height: 12),
            _roleField(widget.roles, _role, _result?.error('roleId'), (v) => setState(() => _role = v)),
            const SizedBox(height: 20),
            FilledButton(key: const Key('saveStaff'), onPressed: _busy ? null : _save, child: Text(_busy ? 'Saving...' : 'Make user')),
          ]),
        ),
      );
}

/// A user's name, role and blocked flag; a staff user's password; taking them off the company.
class _UserSheet extends ConsumerStatefulWidget {
  const _UserSheet({required this.user, required this.roles});

  final CompanyUser user;
  final List<Role> roles;

  @override
  ConsumerState<_UserSheet> createState() => _UserSheetState();
}

class _UserSheetState extends ConsumerState<_UserSheet> {
  late final _name = TextEditingController(text: widget.user.name);
  late int? _role = widget.user.roleId;
  late bool _blocked = widget.user.blocked;
  bool _busy = false;
  RpcResult? _result;

  @override
  void dispose() {
    _name.dispose();
    super.dispose();
  }

  Future<void> _run(Future<RpcResult> Function() action, String done) async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await action();
      if (!mounted) return;
      setState(() => _result = r);
      if (r.ok) {
        _snack(context, done);
        Navigator.pop(context, true);
      } else if (r.message != null) {
        _snack(context, r.message!);
      }
    } catch (e) {
      if (mounted) _snack(context, errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _password() async {
    final controller = TextEditingController();
    final password = await showDialog<String>(
      context: context,
      builder: (c) => AlertDialog(
        title: Text('New password for ${widget.user.userName}'),
        content: TextField(controller: controller, decoration: const InputDecoration(labelText: 'Password', helperText: 'At least 6 characters')),
        actions: [
          TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
          FilledButton(onPressed: () => Navigator.pop(c, controller.text), child: const Text('Set')),
        ],
      ),
    );
    if (password == null || !mounted) return;
    try {
      final r = await ref.read(usersRepositoryProvider).setStaffPassword(widget.user.authUserId!, password);
      if (mounted) _snack(context, r.ok ? 'Password changed. Tell ${widget.user.name} the new one.' : r.summary);
    } catch (e) {
      if (mounted) _snack(context, errorMessage(e));
    }
  }

  Future<void> _remove() async {
    final u = widget.user;
    final sure = await showDialog<bool>(
      context: context,
      builder: (c) => AlertDialog(
        title: Text(u.staff ? 'Delete ${u.name}?' : 'Remove ${u.name}?'),
        content: Text(u.staff
            ? 'The user name ${u.userName} stops signing in. The vouchers they made keep their name.'
            : '${u.email} stops seeing this company.'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
          FilledButton(
              style: FilledButton.styleFrom(backgroundColor: Theme.of(c).colorScheme.error), onPressed: () => Navigator.pop(c, true), child: const Text('Remove')),
        ],
      ),
    );
    if (sure != true) return;
    final users = ref.read(usersRepositoryProvider);
    if (u.staff) {
      await _run(() => users.deleteStaff(u.authUserId!), 'Deleted.');
    } else {
      await _run(() async {
        await users.removeMember(u.email!);
        return const RpcResult(ok: true);
      }, 'Removed.');
    }
  }

  @override
  Widget build(BuildContext context) {
    final u = widget.user;
    final theme = Theme.of(context);
    if (u.pending) {
      return SafeArea(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(20, 0, 20, 20),
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            Text(u.email ?? '', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 8),
            const Text('Invited: they get the company when they sign up with this e-mail. Give them a role then.'),
            const SizedBox(height: 16),
            OutlinedButton(onPressed: _busy ? null : _remove, child: const Text('Cancel the invitation')),
          ]),
        ),
      );
    }
    return Padding(
      padding: EdgeInsets.fromLTRB(20, 0, 20, MediaQuery.of(context).viewInsets.bottom + 20),
      child: SingleChildScrollView(
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
          Text(u.name, style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
          Text(u.staff ? 'User name: ${u.userName}' : u.email ?? '', style: theme.textTheme.bodySmall),
          const SizedBox(height: 16),
          TextField(controller: _name, decoration: InputDecoration(labelText: 'Name', errorText: _result?.error('name'))),
          const SizedBox(height: 12),
          _roleField(widget.roles, _role, _result?.error('roleId'), (v) => setState(() => _role = v)),
          SwitchListTile(
            key: const Key('blocked'),
            contentPadding: EdgeInsets.zero,
            value: _blocked,
            onChanged: (v) => setState(() => _blocked = v),
            title: const Text('Blocked'),
            subtitle: const Text('Cannot sign in or work in the company'),
          ),
          const SizedBox(height: 8),
          FilledButton(
            key: const Key('saveUser'),
            onPressed: _busy
                ? null
                : () => _run(() => ref.read(usersRepositoryProvider).saveUser(u.authUserId!, name: _name.text, roleId: _role ?? 0, blocked: _blocked), 'Saved.'),
            child: const Text('Save'),
          ),
          if (u.staff) ...[
            const SizedBox(height: 8),
            OutlinedButton.icon(onPressed: _busy ? null : _password, icon: const Icon(Icons.password), label: const Text('Set a new password')),
          ],
          const SizedBox(height: 8),
          TextButton(
            onPressed: _busy ? null : _remove,
            style: TextButton.styleFrom(foregroundColor: theme.colorScheme.error),
            child: Text(u.staff ? 'Delete user' : 'Remove from company'),
          ),
        ]),
      ),
    );
  }
}

/// Administrator › Roles: each role and what its users can do.
class RolesScreen extends ConsumerWidget {
  const RolesScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    Future<void> open([Role? role]) async {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => RoleEditorScreen(role: role)));
      ref.invalidate(rolesProvider);
    }

    return Scaffold(
      appBar: AppBar(title: const Text('Roles')),
      floatingActionButton: FloatingActionButton.extended(key: const Key('newRole'), onPressed: open, icon: const Icon(Icons.add), label: const Text('New role')),
      body: switch (ref.watch(rolesProvider)) {
        AsyncData(:final value) when value.isEmpty => const Center(
            child: Padding(
              padding: EdgeInsets.all(32),
              child: Text('No roles yet. A role says which masters, entries and reports its users can see and change: e.g. Billing, Accounts, Store.',
                  textAlign: TextAlign.center),
            ),
          ),
        AsyncData(:final value) => ListView(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 96),
            children: [
              for (final r in value)
                Card(
                  margin: const EdgeInsets.only(bottom: 8),
                  child: ListTile(
                    key: Key('role-${r.name}'),
                    leading: const IconBadge(Icons.badge_outlined, size: 40),
                    title: Text(r.name, style: const TextStyle(fontWeight: FontWeight.w600)),
                    subtitle: Text('${r.rights.length} right${r.rights.length == 1 ? '' : 's'} · ${r.users} user${r.users == 1 ? '' : 's'}'),
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => open(r),
                  ),
                ),
            ],
          ),
        AsyncError(:final error) => Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(error)))),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }
}

/// A role's name and rights: every master, entry and report by section, each with its actions.
class RoleEditorScreen extends ConsumerStatefulWidget {
  const RoleEditorScreen({super.key, this.role});

  final Role? role;

  @override
  ConsumerState<RoleEditorScreen> createState() => _RoleEditorScreenState();
}

class _RoleEditorScreenState extends ConsumerState<RoleEditorScreen> {
  late final _name = TextEditingController(text: widget.role?.name ?? '');

  /// Kept whole: rights the phone does not show (the desktop's) stay as they were.
  late final Set<String> _rights = {...?widget.role?.rights};
  bool _busy = false;
  RpcResult? _result;

  @override
  void dispose() {
    _name.dispose();
    super.dispose();
  }

  Iterable<String> _entries(RightSection s) => [for (final i in s.items) for (final o in i.options) entry(i.name, o.token)];

  void _set(Iterable<String> entries, bool on) => setState(() => on ? _rights.addAll(entries) : _rights.removeAll(entries));

  /// Turning on an action turns on View too; turning off View turns the item off.
  void _toggle(RightItem item, RightOption option, bool on) => setState(() {
        final e = entry(item.name, option.token);
        if (on) {
          _rights.add(e);
          _rights.add(entry(item.name, 'view'));
        } else if (option.token == 'view') {
          _rights.removeAll([for (final o in item.options) entry(item.name, o.token)]);
        } else {
          _rights.remove(e);
        }
      });

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(usersRepositoryProvider).saveRole(widget.role?.id ?? 0, _name.text, _rights);
      if (!mounted) return;
      setState(() => _result = r);
      if (r.ok) {
        _snack(context, 'Role saved.');
        Navigator.pop(context);
      } else if (r.message != null) {
        _snack(context, r.message!);
      }
    } catch (e) {
      if (mounted) _snack(context, errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _delete() async {
    try {
      final r = await ref.read(usersRepositoryProvider).deleteRole(widget.role!.id);
      if (!mounted) return;
      _snack(context, r.ok ? 'Role deleted.' : r.summary);
      if (r.ok) Navigator.pop(context);
    } catch (e) {
      if (mounted) _snack(context, errorMessage(e));
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(
        title: Text(widget.role == null ? 'New role' : 'Role'),
        actions: [
          if (widget.role != null)
            IconButton(
              tooltip: widget.role!.users > 0 ? 'Users have this role' : 'Delete role',
              icon: const Icon(Icons.delete_outline),
              onPressed: _busy || widget.role!.users > 0 ? null : _delete,
            ),
          PopupMenuButton<bool>(
            tooltip: 'Select',
            onSelected: (all) => _set([for (final s in rightSections) ..._entries(s)], all),
            itemBuilder: (_) => const [PopupMenuItem(value: true, child: Text('Select everything')), PopupMenuItem(value: false, child: Text('Clear everything'))],
          ),
        ],
      ),
      bottomNavigationBar: SafeArea(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(16, 8, 16, 12),
          child: FilledButton(key: const Key('saveRole'), onPressed: _busy ? null : _save, child: Text(_busy ? 'Saving...' : 'Save role')),
        ),
      ),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 4, 16, 24),
        children: [
          TextField(
            key: const Key('roleName'),
            controller: _name,
            textCapitalization: TextCapitalization.words,
            decoration: InputDecoration(labelText: 'Role name', hintText: 'e.g. Billing', errorText: _result?.error('name')),
          ),
          const SizedBox(height: 8),
          Text('Tick what users with this role may do. View shows the screen; Add, Edit, Delete, Print and the rest allow those actions.',
              style: theme.textTheme.bodySmall),
          const SizedBox(height: 12),
          for (final s in rightSections) _section(context, s),
        ],
      ),
    );
  }

  Widget _section(BuildContext context, RightSection s) {
    final theme = Theme.of(context);
    final all = _entries(s).toList();
    final on = all.where(_rights.contains).length;
    return Card(
      key: Key('section-${s.name}'),
      margin: const EdgeInsets.only(bottom: 10),
      child: ExpansionTile(
        shape: const Border(),
        collapsedShape: const Border(),
        title: Text(s.name, style: const TextStyle(fontWeight: FontWeight.w700)),
        subtitle: Text(on == 0 ? 'Nothing' : on == all.length ? 'Everything' : '$on of ${all.length}'),
        leading: Checkbox(
          tristate: true,
          value: on == 0 ? false : on == all.length ? true : null,
          onChanged: (_) => _set(all, on != all.length),
        ),
        childrenPadding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
        children: [
          for (final item in s.items)
            Padding(
              padding: const EdgeInsets.only(top: 10),
              child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Text(item.name, style: theme.textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w700)),
                const SizedBox(height: 4),
                Wrap(spacing: 6, runSpacing: 6, children: [
                  for (final o in item.options)
                    FilterChip(
                      key: Key('right-${item.name}-${o.token}'),
                      label: Text(o.label),
                      selected: _rights.contains(entry(item.name, o.token)),
                      onSelected: (v) => _toggle(item, o, v),
                      visualDensity: VisualDensity.compact,
                    ),
                ]),
              ]),
            ),
        ],
      ),
    );
  }
}
