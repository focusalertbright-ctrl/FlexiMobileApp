import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../application/master_providers.dart';
import '../domain/master_models.dart';

/// Units Master of the locked company.
class UnitsScreen extends ConsumerStatefulWidget {
  const UnitsScreen({super.key});

  @override
  ConsumerState<UnitsScreen> createState() => _UnitsScreenState();
}

class _UnitsScreenState extends ConsumerState<UnitsScreen> {
  int _reload = 0;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => UnitFormScreen(id: id)));
    if (saved != null) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(unitRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Units')),
      body: SearchList<MasterOption>(
        hint: 'Name or code',
        reload: _reload,
        load: repo.search,
        itemBuilder: (context, u) => ListTile(title: Text(u.name), subtitle: Text(u.detail), onTap: () => _open(u.id)),
      ),
      floatingActionButton: FloatingActionButton.extended(onPressed: () => _open(0), icon: const Icon(Icons.add), label: const Text('New unit')),
    );
  }
}

/// A unit with its decimal places; id 0 is a new one. Pops the saved unit (id and name), so a picker can use it.
class UnitFormScreen extends ConsumerStatefulWidget {
  const UnitFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<UnitFormScreen> createState() => _UnitFormScreenState();
}

class _UnitFormScreenState extends ConsumerState<UnitFormScreen> {
  late final Future<UnitInput?> _loading = widget.id == 0 ? Future.value(UnitInput()) : ref.read(unitRepositoryProvider).load(widget.id);
  UnitInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(unitRepositoryProvider).save(_input!);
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
    return FutureBuilder<UnitInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Unit not found.')));
        }
        final u = _input ??= snap.data!;
        String? err(String f) => _result?.error(f);
        return Scaffold(
          appBar: AppBar(title: Text(u.id == 0 ? 'New unit' : 'Edit unit'), actions: [
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(label: 'Name', initial: u.name, error: err('name'), onChanged: (v) => u.name = v),
              const SizedBox(height: 12),
              FormText(label: 'Code', initial: u.code, error: err('code'), onChanged: (v) => u.code = v),
              const SizedBox(height: 12),
              FormText(label: 'Decimal places (0 - 6)', initial: u.decimalPoints, error: err('decimalPoints'), keyboard: TextInputType.number,
                  maxLength: 1, onChanged: (v) => u.decimalPoints = v),
              SwitchListTile(title: const Text('Active'), value: u.isActive, onChanged: (v) => setState(() => u.isActive = v), contentPadding: EdgeInsets.zero),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}
