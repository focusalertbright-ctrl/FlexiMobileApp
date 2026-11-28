import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/list_row.dart';
import '../../../core/widgets/paged_list.dart';
import '../../../core/widgets/search_list.dart';
import '../application/master_providers.dart';
import '../data/master_repositories.dart';
import '../domain/master_models.dart';
import 'city_screens.dart';
import 'master_search.dart';
import 'payment_term_screens.dart';

/// Account Master: customers, suppliers and ledgers of the locked company.
class AccountsScreen extends ConsumerStatefulWidget {
  const AccountsScreen({super.key});

  @override
  ConsumerState<AccountsScreen> createState() => _AccountsScreenState();
}

class _AccountsScreenState extends ConsumerState<AccountsScreen> {
  int _reload = 0;

  /// The list shown: the accounts, or the account groups (a group opens what is in it).
  bool _groups = false;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<Object>(MaterialPageRoute(builder: (_) => AccountFormScreen(id: id)));
    if (saved != null) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(customerRepositoryProvider);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Accounts'),
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(56),
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
            child: SegmentedButton<bool>(
              key: const Key('accountsOrGroups'),
              segments: const [
                ButtonSegment(value: false, label: Text('Accounts'), icon: Icon(Icons.people_alt_outlined)),
                ButtonSegment(value: true, label: Text('Groups'), icon: Icon(Icons.folder_outlined)),
              ],
              selected: {_groups},
              onSelectionChanged: (v) => setState(() => _groups = v.first),
            ),
          ),
        ),
      ),
      body: _groups
          ? SearchList<MasterOption>(
              key: const Key('accountGroups'),
              hint: 'Group name or code',
              reload: _reload,
              empty: 'No groups yet',
              load: repo.groupList,
              itemBuilder: (context, g) => ListRow(key: Key('accountGroup-${g.id}'), title: g.name, subtitle: g.detail,
                  trailing: IconButton(key: Key('editAccountGroup-${g.id}'), tooltip: 'Edit group', icon: const Icon(Icons.edit_outlined),
                      onPressed: () => _editGroup(g.id)),
                  onTap: () => _openGroup(g)),
            )
          // A page at a time, so every account can be scrolled to.
          : PagedSearchList<MasterOption>(
              hint: 'Name or code',
              bottomPadding: 88, // clear of the New button
              reload: _reload,
              // Only accounts of the types the app offers (bank, cash, parties, income, expense, purchase, sales, trading),
              // without Opening Stock and Closing Stock.
              load: (q, after) => repo.page(q, after: after, types: CustomerRepository.groupTypes, except: CustomerRepository.stockAccounts),
              itemBuilder: (context, a) => ListRow(key: Key('account-${a.id}'), title: a.name, subtitle: a.detail, onTap: () => _open(a.id)),
            ),
      floatingActionButton: FloatingActionButton.extended(onPressed: _new, icon: const Icon(Icons.add), label: const Text('New')),
    );
  }

  Future<void> _editGroup(int id) async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => AccountGroupFormScreen(id: id)));
    if (saved == true && mounted) setState(() => _reload++);
  }

  Future<void> _openGroup(MasterOption g) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => AccountGroupScreen(group: g)));
    if (mounted) setState(() => _reload++);
  }

  /// New: the user picks an account or a group, and that form opens.
  Future<void> _new() async {
    final group = await showModalBottomSheet<bool>(
      context: context,
      builder: (context) => SafeArea(
        child: Column(mainAxisSize: MainAxisSize.min, children: [
          ListTile(leading: const Icon(Icons.person_add_alt_outlined), title: const Text('New account'), onTap: () => Navigator.pop(context, false)),
          ListTile(leading: const Icon(Icons.create_new_folder_outlined), title: const Text('New group'), onTap: () => Navigator.pop(context, true)),
        ]),
      ),
    );
    if (group == null || !mounted) return;
    if (group) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const AccountGroupFormScreen()));
      if (mounted) setState(() => _reload++);
    } else {
      await _open(0);
    }
  }
}

/// An account group's contents: its own groups first, then its accounts; a group opens the same way, an account its
/// form.
class AccountGroupScreen extends ConsumerStatefulWidget {
  const AccountGroupScreen({super.key, required this.group});

  final MasterOption group;

  @override
  ConsumerState<AccountGroupScreen> createState() => _AccountGroupScreenState();
}

class _AccountGroupScreenState extends ConsumerState<AccountGroupScreen> {
  int _reload = 0;

  /// The name as last saved here.
  String? _name;

  Future<void> _edit() async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => AccountGroupFormScreen(id: widget.group.id)));
    if (saved != true || !mounted) return;
    final g = await ref.read(customerRepositoryProvider).loadGroup(widget.group.id);
    if (mounted) setState(() => _name = g?.name);
  }

  Future<void> _open(MasterOption o) async {
    if (o.tag == 1) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => AccountGroupScreen(group: o)));
      return;
    }
    final saved = await Navigator.of(context).push<Object>(MaterialPageRoute(builder: (_) => AccountFormScreen(id: o.id)));
    if (saved != null && mounted) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(customerRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: Text(_name ?? widget.group.name), actions: [
        IconButton(key: const Key('editAccountGroup'), tooltip: 'Edit group', icon: const Icon(Icons.edit_outlined), onPressed: _edit),
      ]),
      body: SearchList<MasterOption>(
        hint: 'Name or code',
        reload: _reload,
        empty: 'Nothing in this group yet',
        load: (q) => repo.inGroup(widget.group.id, q),
        itemBuilder: (context, o) => ListRow(
          key: Key('inAccountGroup-${o.id}'),
          title: o.name,
          trailing: o.tag == 1 ? const Icon(Icons.folder_outlined) : null,
          subtitle: o.detail,
          onTap: () => _open(o),
        ),
      ),
    );
  }
}

/// The account type a group gives what is put under it (the group search carries it), else what was chosen.
MasterOption? _typeOf(MasterOption? group, MasterOption? current) =>
    group != null && group.tag != 0 ? MasterOption(id: group.tag, name: group.detail) : current;

/// Business type B2C and taxpayer Unregistered go together: choosing one chooses the other.
const b2cBusinessType = 'B2C', unregisteredTaxpayer = 'Unregistered';

bool isNamed(MasterOption? o, String name) => o != null && o.name.trim().toLowerCase() == name.toLowerCase();

/// The option called [name] (by name: its id differs from company to company), or null when the company has none.
Future<MasterOption?> optionNamed(Future<List<MasterOption>> Function(String) search, String name) async =>
    (await search(name)).where((o) => isNamed(o, name)).firstOrNull;

/// An account group: name, code, the group it sits under, its account type and whether it is active; id 0 is a new
/// one. A group with accounts or groups in it keeps its place (it moves in the web app); the company's built-in groups
/// (Sundry Debtors, Cash A/c, ...) are shown but not changed.
class AccountGroupFormScreen extends ConsumerStatefulWidget {
  const AccountGroupFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<AccountGroupFormScreen> createState() => _AccountGroupFormScreenState();
}

class _AccountGroupFormScreenState extends ConsumerState<AccountGroupFormScreen> {
  late final Future<AccountGroupInput> _loading = widget.id == 0 ? Future.value(AccountGroupInput()) : _stored();

  Future<AccountGroupInput> _stored() async {
    final g = await ref.read(customerRepositoryProvider).loadGroup(widget.id);
    if (g == null) throw StateError('This group is no longer in the Account Master.');
    return g;
  }

  AccountGroupInput? _g;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(customerRepositoryProvider).saveGroup(_g!);
      if (!mounted) return;
      if (r.ok) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Group ${_g!.name.trim()} saved')));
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

  @override
  Widget build(BuildContext context) {
    final lookups = ref.watch(lookupRepositoryProvider);
    final customers = ref.watch(customerRepositoryProvider);
    return FutureBuilder<AccountGroupInput>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError) return Scaffold(appBar: AppBar(), body: Center(child: Text(errorMessage(snap.error!))));
        final g = _g ??= snap.data!;
        final locked = g.builtIn;
        String? err(String f) => _result?.error(f);
        return Scaffold(
          appBar: AppBar(title: Text(g.id == 0 ? 'New group' : locked ? 'Group' : 'Edit group'), actions: [
            if (!locked) IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              if (locked)
                const Card(
                  key: Key('builtInGroup'),
                  margin: EdgeInsets.only(bottom: 12),
                  child: ListTile(
                    leading: Icon(Icons.lock_outline),
                    title: Text('Built-in group'),
                    subtitle: Text("The company's own groups stay as they are. Make a new group under it to group your accounts."),
                  ),
                ),
              FormText(label: 'Name', initial: g.name, error: err('name'), capitalization: TextCapitalization.words, enabled: !locked,
                  onChanged: (v) => g.name = v),
              if (g.id != 0) ...[
                const SizedBox(height: 12),
                FormText(label: 'Code', initial: g.code, error: err('code'), enabled: !locked, onChanged: (v) => g.code = v),
              ],
              const SizedBox(height: 12),
              if (locked || g.hasItems)
                InputDecorator(
                  decoration: InputDecoration(labelText: 'Under group', errorText: err('parentId'), enabled: !locked,
                      helperText: locked ? null : 'It has accounts or groups in it: move it in the web app.', border: const OutlineInputBorder()),
                  child: Text(g.parent?.name ?? (locked ? 'Top level' : '')),
                )
              else
                MasterField(label: 'Under group', value: g.parent, errorText: err('parentId'), search: customers.groups,
                    onChanged: (v) => setState(() => g
                      ..parent = v
                      ..accountType = _typeOf(v, g.accountType))),
              const SizedBox(height: 12),
              MasterField(label: 'Account type', value: g.accountType, errorText: err('accountTypeId'), search: lookups.accountTypes, enabled: !locked,
                  onChanged: (v) => setState(() => g.accountType = v)),
              if (g.id != 0)
                SwitchListTile(
                  contentPadding: EdgeInsets.zero,
                  title: const Text('Active'),
                  value: g.isActive,
                  onChanged: locked ? null : (v) => setState(() => g.isActive = v),
                ),
              if (!locked) ...[
                const SizedBox(height: 16),
                FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
              ],
            ],
          ),
        );
      },
    );
  }
}

class AccountFormScreen extends ConsumerStatefulWidget {
  const AccountFormScreen({super.key, required this.id, this.supplier, this.expense = false});

  final int id;

  /// A new account from Petty Cash's Paid To: an expense under Indirect Expenses.
  final bool expense;

  /// A new account from a voucher's party box starts as a supplier under Sundry Creditors (true) or a customer under
  /// Sundry Debtors (false); from the Account Master (null) with no group or type, for the user to pick.
  final bool? supplier;

  @override
  ConsumerState<AccountFormScreen> createState() => _AccountFormScreenState();
}

class _AccountFormScreenState extends ConsumerState<AccountFormScreen> {
  late final Future<AccountInput?> _loading =
      widget.id != 0
          ? ref.read(customerRepositoryProvider).load(widget.id)
          : widget.expense
              ? ref.read(customerRepositoryProvider).newExpense()
              : ref.read(customerRepositoryProvider).newCustomer(supplier: widget.supplier);
  AccountInput? _a;
  RpcResult? _result;
  bool _busy = false;

  /// A city chosen: its State and Country from the City Master fill in (when it has them).
  Future<void> _pickCity(AccountInput a, MasterOption? city) async {
    setState(() => a.city = city);
    if (city == null || city.id == 0) return;
    try {
      final c = await ref.read(cityRepositoryProvider).load(city.id);
      if (c == null || !mounted || a.city?.id != city.id) return;
      setState(() {
        if (c.state != null) a.state = c.state;
        if (c.country != null) a.country = c.country;
      });
    } catch (_) {
      // Offline: the user picks them.
    }
  }

  /// Picks the option called [name] with [search] and hands it to [set], unless [current] already is it.
  Future<void> _pair(MasterOption? current, Future<List<MasterOption>> Function(String) search, String name, void Function(MasterOption) set) async {
    if (isNamed(current, name)) return;
    final o = await optionNamed(search, name);
    if (o != null && mounted) setState(() => set(o));
  }

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(customerRepositoryProvider).save(_a!);
      if (!mounted) return;
      if (r.ok) {
        // The saved account, for a voucher's "New account" (MasterField.create) to pick.
        Navigator.of(context).pop(MasterOption(id: r.id ?? _a!.id, name: _a!.name.trim()));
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
      builder: (c) => AlertDialog(
        title: const Text('Delete account?'),
        content: Text(_a!.name),
        actions: [TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('No')), FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Delete'))],
      ),
    );
    if (yes != true || !mounted) return;
    final r = await ref.read(customerRepositoryProvider).delete(_a!.id);
    if (!mounted) return;
    if (r.ok) {
      Navigator.of(context).pop(true);
    } else {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
    }
  }

  @override
  Widget build(BuildContext context) {
    final lookups = ref.watch(lookupRepositoryProvider);
    final customers = ref.watch(customerRepositoryProvider);
    return FutureBuilder<AccountInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Account not found.')));
        }
        final a = _a ??= snap.data!;
        String? err(String f) => _result?.error(f);
        Widget gap() => const SizedBox(height: 12);
        return Scaffold(
          appBar: AppBar(
            title: Text(a.id == 0 ? 'New account' : 'Edit account'),
            actions: [
              if (a.id != 0) IconButton(tooltip: 'Delete', icon: const Icon(Icons.delete_outline), onPressed: _busy ? null : _delete),
              IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
            ],
          ),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(label: 'Name', initial: a.name, error: err('name'), capitalization: TextCapitalization.words, onChanged: (v) => a.name = v),
              gap(),
              // Code is not shown: a stored account keeps its own, a new one has none.
              MasterField(label: 'Group', value: a.parent, errorText: err('parentId'), search: customers.groups,
                  onChanged: (v) => setState(() => a
                    ..parent = v
                    ..accountType = _typeOf(v, a.accountType))),
              gap(),
              MasterField(label: 'Account type', value: a.accountType, errorText: err('accountTypeId'), search: lookups.accountTypes,
                  onChanged: (v) => setState(() => a.accountType = v)),
              gap(),
              // Taxpayer down to Payment terms: only for a customer, a supplier or both (account types 7, 8, 9).
              if (a.isParty) ...[
                MasterField(key: const Key('accountTaxpayer'), label: 'Taxpayer', value: a.taxpayer, errorText: err('taxpayerId'), search: lookups.taxpayers,
                    onChanged: (v) {
                      setState(() => a.taxpayer = v);
                      if (isNamed(v, unregisteredTaxpayer)) _pair(a.businessType, lookups.businessTypes, b2cBusinessType, (o) => a.businessType = o);
                    }),
                gap(),
                MasterField(key: const Key('accountBusinessType'), label: 'Business type', value: a.businessType, errorText: err('businessTypeId'),
                    search: lookups.businessTypes,
                    onChanged: (v) {
                      setState(() => a.businessType = v);
                      if (isNamed(v, b2cBusinessType)) _pair(a.taxpayer, lookups.taxpayers, unregisteredTaxpayer, (o) => a.taxpayer = o);
                    }),
                gap(),
                // Not required for B2B / B2C; when entered, 15 / 10 characters (the server checks it too).
                FormText(label: 'GSTIN', initial: a.gstin, error: err('gstin'), capitalization: TextCapitalization.characters, maxLength: 15,
                    onChanged: (v) => a.gstin = v),
                gap(),
                FormText(label: 'PAN', initial: a.pan, error: err('pan'), capitalization: TextCapitalization.characters, maxLength: 10,
                    onChanged: (v) => a.pan = v),
                gap(),
                Row(children: [
                  SizedBox(width: 96, child: FormText(label: 'CC', initial: a.countryCode, keyboard: TextInputType.phone, onChanged: (v) => a.countryCode = v)),
                  const SizedBox(width: 8),
                  Expanded(child: FormText(label: 'Mobile', initial: a.mobile, error: err('mobile'), keyboard: TextInputType.phone, onChanged: (v) => a.mobile = v)),
                ]),
                gap(),
                FormText(label: 'E-mail', initial: a.email, error: err('email'), keyboard: TextInputType.emailAddress, onChanged: (v) => a.email = v),
                gap(),
                FormText(label: 'Address', initial: a.address, error: err('address'), maxLines: 3, onChanged: (v) => a.address = v),
                gap(),
                MasterField(label: 'City', value: a.city, errorText: err('cityId'), search: lookups.cities, onChanged: (v) => _pickCity(a, v),
                    create: (context) => Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => const CityFormScreen()))),
                gap(),
                MasterField(label: 'State', value: a.state, errorText: err('stateId'), search: lookups.states, onChanged: (v) => setState(() => a.state = v)),
                gap(),
                MasterField(label: 'Country', value: a.country, errorText: err('countryId'), search: lookups.countries, onChanged: (v) => setState(() => a.country = v)),
                gap(),
                FormText(label: 'PIN', initial: a.pin, error: err('pin'), keyboard: TextInputType.number, onChanged: (v) => a.pin = v),
                gap(),
                Row(children: [
                  Expanded(child: FormText(label: 'Credit limit', initial: amountText(a.creditLimit), keyboard: const TextInputType.numberWithOptions(decimal: true),
                      onChanged: (v) => a.creditLimit = parseAmount(v))),
                  const SizedBox(width: 8),
                  Expanded(child: FormText(label: 'Credit days', initial: amountText(a.creditDays), keyboard: TextInputType.number,
                      onChanged: (v) => a.creditDays = parseAmount(v))),
                ]),
                gap(),
                MasterField(label: 'Payment terms', value: a.paymentTerms, errorText: err('paymentTermsId'), search: lookups.paymentTerms, clearable: true,
                    onChanged: (v) => setState(() => a.paymentTerms = v),
                    create: (context) => Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => const PaymentTermFormScreen()))),
              ],
              SwitchListTile(title: const Text('Active'), value: a.isActive, onChanged: (v) => setState(() => a.isActive = v), contentPadding: EdgeInsets.zero),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}
