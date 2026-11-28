import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../application/master_providers.dart';
import '../domain/master_models.dart';
import 'master_search.dart';

/// City Master of the locked company.
class CitiesScreen extends ConsumerStatefulWidget {
  const CitiesScreen({super.key});

  @override
  ConsumerState<CitiesScreen> createState() => _CitiesScreenState();
}

class _CitiesScreenState extends ConsumerState<CitiesScreen> {
  int _reload = 0;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => CityFormScreen(id: id)));
    if (saved != null) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(cityRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Cities')),
      body: SearchList<MasterOption>(
        hint: 'Name or code',
        reload: _reload,
        load: repo.search,
        itemBuilder: (context, c) => ListTile(title: Text(c.name), subtitle: c.detail.isEmpty ? null : Text(c.detail), onTap: () => _open(c.id)),
      ),
      floatingActionButton: FloatingActionButton.extended(onPressed: () => _open(0), icon: const Icon(Icons.add), label: const Text('New city')),
    );
  }
}

/// A city with its state and country; id 0 is a new one. Pops the saved city (id and name), so a picker can use it.
class CityFormScreen extends ConsumerStatefulWidget {
  const CityFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<CityFormScreen> createState() => _CityFormScreenState();
}

class _CityFormScreenState extends ConsumerState<CityFormScreen> {
  late final Future<CityInput?> _loading = widget.id == 0 ? ref.read(cityRepositoryProvider).newCity() : ref.read(cityRepositoryProvider).load(widget.id);
  CityInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(cityRepositoryProvider).save(_input!);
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
    final lookups = ref.watch(lookupRepositoryProvider);
    return FutureBuilder<CityInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'City not found.')));
        }
        final c = _input ??= snap.data!;
        String? err(String f) => _result?.error(f);
        return Scaffold(
          appBar: AppBar(title: Text(c.id == 0 ? 'New city' : 'Edit city'), actions: [
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(label: 'City name', initial: c.name, error: err('name'), capitalization: TextCapitalization.words, onChanged: (v) => c.name = v),
              const SizedBox(height: 12),
              FormText(label: 'Code', initial: c.code, error: err('code'), onChanged: (v) => c.code = v),
              const SizedBox(height: 12),
              MasterField(label: 'State', value: c.state, errorText: err('stateId'), search: lookups.states, onChanged: (v) => setState(() => c.state = v)),
              const SizedBox(height: 12),
              MasterField(label: 'Country', value: c.country, errorText: err('countryId'), search: lookups.countries,
                  onChanged: (v) => setState(() => c.country = v)),
              SwitchListTile(title: const Text('Active'), value: c.isActive, onChanged: (v) => setState(() => c.isActive = v), contentPadding: EdgeInsets.zero),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}
