import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../application/master_providers.dart';
import '../domain/master_models.dart';

/// Payment Terms of the locked company.
class PaymentTermsScreen extends ConsumerStatefulWidget {
  const PaymentTermsScreen({super.key});

  @override
  ConsumerState<PaymentTermsScreen> createState() => _PaymentTermsScreenState();
}

class _PaymentTermsScreenState extends ConsumerState<PaymentTermsScreen> {
  int _reload = 0;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => PaymentTermFormScreen(id: id)));
    if (saved != null) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(paymentTermRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Payment Terms')),
      body: SearchList<MasterOption>(
        hint: 'Name or code',
        reload: _reload,
        load: repo.search,
        itemBuilder: (context, t) => ListTile(title: Text(t.name), subtitle: Text(t.detail), onTap: () => _open(t.id)),
      ),
      floatingActionButton: FloatingActionButton.extended(onPressed: () => _open(0), icon: const Icon(Icons.add), label: const Text('New payment term')),
    );
  }
}

/// A payment term with its credit days; id 0 is a new one. Pops the saved term (id and name), so a picker can use it.
class PaymentTermFormScreen extends ConsumerStatefulWidget {
  const PaymentTermFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<PaymentTermFormScreen> createState() => _PaymentTermFormScreenState();
}

class _PaymentTermFormScreenState extends ConsumerState<PaymentTermFormScreen> {
  late final Future<PaymentTermInput?> _loading =
      widget.id == 0 ? Future.value(PaymentTermInput()) : ref.read(paymentTermRepositoryProvider).load(widget.id);
  PaymentTermInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(paymentTermRepositoryProvider).save(_input!);
      if (!mounted) return;
      if (r.ok) {
        Navigator.of(context).pop(MasterOption(id: r.id ?? _input!.id, name: _input!.name.trim()));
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
    return FutureBuilder<PaymentTermInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Payment term not found.')));
        }
        final t = _input ??= snap.data!;
        String? err(String f) => _result?.error(f);
        return Scaffold(
          appBar: AppBar(title: Text(t.id == 0 ? 'New payment term' : 'Edit payment term'), actions: [
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(label: 'Name', initial: t.name, error: err('name'), capitalization: TextCapitalization.words, onChanged: (v) => t.name = v),
              const SizedBox(height: 12),
              FormText(label: 'Code', initial: t.code, error: err('code'), onChanged: (v) => t.code = v),
              const SizedBox(height: 12),
              FormText(label: 'Credit days', initial: t.creditDays, error: err('creditDays'), keyboard: TextInputType.number, maxLength: 4,
                  onChanged: (v) => t.creditDays = v),
              SwitchListTile(title: const Text('Active'), value: t.isActive, onChanged: (v) => setState(() => t.isActive = v), contentPadding: EdgeInsets.zero),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}
