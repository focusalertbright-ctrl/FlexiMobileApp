import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/theme.dart';
import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../../../core/widgets/single_flight.dart';
import '../../security/rights.dart';
import '../data/bank_repository.dart';

/// Masters › Banks: the company's bank accounts; the one marked prints on the A4 Sales Invoice.
class BanksScreen extends ConsumerStatefulWidget {
  const BanksScreen({super.key});

  @override
  ConsumerState<BanksScreen> createState() => _BanksScreenState();
}

class _BanksScreenState extends ConsumerState<BanksScreen> {
  int _reload = 0;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => BankFormScreen(id: id)));
    if (saved == true) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(bankRepositoryProvider);
    final access = accessOf(ref);
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Banks')),
      body: SearchList<Bank>(
        hint: 'Name, bank, account or IFSC',
        reload: _reload,
        empty: 'No bank yet. Add the account your customers pay into: it prints on your Sales Invoices.',
        load: repo.list,
        itemBuilder: (context, b) => ListTile(
          key: Key('bank-${b.id}'),
          leading: const IconBadge(Icons.account_balance, size: 40),
          title: Text(b.name, style: const TextStyle(fontWeight: FontWeight.w600)),
          subtitle: Text('${b.bankName} · ${b.branch}\nA/c ${b.accountNo} · IFSC ${b.ifsc}'),
          isThreeLine: true,
          trailing: b.printOnInvoice
              ? Chip(label: Text('On invoices', style: theme.textTheme.labelSmall), visualDensity: VisualDensity.compact)
              : null,
          onTap: () => _open(b.id),
        ),
      ),
      floatingActionButton: access.can('Bank Master', 'add')
          ? FloatingActionButton.extended(key: const Key('newBank'), onPressed: () => _open(0), icon: const Icon(Icons.add), label: const Text('New bank'))
          : null,
    );
  }
}

/// A bank account: Name, Account Number, IFSC Code, Bank Name, Branch, Address, and "Print on Sales Invoice".
class BankFormScreen extends ConsumerStatefulWidget {
  const BankFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<BankFormScreen> createState() => _BankFormScreenState();
}

class _BankFormScreenState extends ConsumerState<BankFormScreen> with SingleFlight {
  late final Future<Bank?> _loading = widget.id == 0 ? Future.value(Bank(printOnInvoice: true)) : ref.read(bankRepositoryProvider).load(widget.id);
  Bank? _b;
  RpcResult? _result;
  bool _busy = false;

  void _snack(String text) => ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(text)));

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(bankRepositoryProvider).save(_b!);
      if (!mounted) return;
      if (r.ok) {
        Navigator.of(context).pop(true);
        return;
      }
      setState(() => _result = r);
      _snack(r.summary);
    } catch (e) {
      if (mounted) _snack(errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _delete() => singleFlight('_delete', () async {
      final sure = await showDialog<bool>(
        context: context,
        builder: (c) => AlertDialog(
          title: Text('Delete ${_b!.name}?'),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Delete')),
          ],
        ),
      );
      if (sure != true || !mounted) return;
      try {
        final r = await ref.read(bankRepositoryProvider).delete(_b!.id);
        if (!mounted) return;
        if (r.ok) {
          Navigator.of(context).pop(true);
        } else {
          _snack(r.summary);
        }
      } catch (e) {
        if (mounted) _snack(errorMessage(e));
      }
  });

  @override
  Widget build(BuildContext context) {
    final access = accessOf(ref);
    return FutureBuilder<Bank?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Bank not found.')));
        }
        final b = _b ??= snap.data!;
        String? err(String f) => _result?.error(f);
        final canSave = access.can('Bank Master', b.id == 0 ? 'add' : 'edit');
        return Scaffold(
          appBar: AppBar(title: Text(b.id == 0 ? 'New bank' : 'Edit bank'), actions: [
            if (b.id != 0 && access.can('Bank Master', 'delete'))
              IconButton(tooltip: 'Delete', icon: const Icon(Icons.delete_outline), onPressed: _busy ? null : _delete),
            if (canSave) IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(
                  fieldKey: const Key('bankName'),
                  label: 'Name (e.g. HDFC Current A/c)',
                  initial: b.name,
                  error: err('name'),
                  capitalization: TextCapitalization.words,
                  onChanged: (v) => b.name = v),
              const SizedBox(height: 12),
              FormText(
                  fieldKey: const Key('bankAccountNo'),
                  label: 'Account Number',
                  initial: b.accountNo,
                  error: err('accountNo'),
                  keyboard: TextInputType.number,
                  onChanged: (v) => b.accountNo = v),
              const SizedBox(height: 12),
              FormText(
                  fieldKey: const Key('bankIfsc'),
                  label: 'IFSC Code',
                  initial: b.ifsc,
                  error: err('ifsc'),
                  capitalization: TextCapitalization.characters,
                  maxLength: 11,
                  onChanged: (v) => b.ifsc = v),
              const SizedBox(height: 12),
              FormText(
                  fieldKey: const Key('bankBank'),
                  label: 'Bank Name',
                  initial: b.bankName,
                  error: err('bankName'),
                  capitalization: TextCapitalization.words,
                  onChanged: (v) => b.bankName = v),
              const SizedBox(height: 12),
              FormText(
                  fieldKey: const Key('bankBranch'),
                  label: 'Branch',
                  initial: b.branch,
                  error: err('branch'),
                  capitalization: TextCapitalization.words,
                  onChanged: (v) => b.branch = v),
              const SizedBox(height: 12),
              FormText(label: 'Branch address', initial: b.address, capitalization: TextCapitalization.words, onChanged: (v) => b.address = v),
              const SizedBox(height: 8),
              SwitchListTile(
                key: const Key('bankPrint'),
                contentPadding: EdgeInsets.zero,
                value: b.printOnInvoice,
                onChanged: (v) => setState(() => b.printOnInvoice = v),
                title: const Text('Print on Sales Invoice'),
                subtitle: const Text('Its details print on the A4 Sales Invoice (one bank at a time; not on POS bills).'),
              ),
              const SizedBox(height: 16),
              if (canSave) FilledButton(key: const Key('saveBank'), onPressed: _busy ? null : _save, child: Text(_busy ? 'Saving...' : 'Save')),
            ],
          ),
        );
      },
    );
  }
}
