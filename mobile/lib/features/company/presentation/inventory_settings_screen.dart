import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../application/company_providers.dart';

/// Admin › Inventory Settings (fl_inventorysettings; frm_inventorysettings / the web's): Decimal and the switches.
class InventorySettings {
  InventorySettings({
    this.decimal = '0',
    this.stockCheck = false,
    this.warehouseStock = false,
    this.serialNo = false,
    this.batch = false,
    this.disableExpiryDate = false,
    this.expiryMmDd = false,
    this.showAlterUnit = false,
  });

  /// As typed: the server says when it is not a whole number from 0 to 6.
  String decimal;

  /// "Enable Stock Check" (fdisablestockcheck 1): a sale that takes stock below 0 is refused, or asked to confirm with
  /// the Allow Negative Stock right.
  bool stockCheck;
  bool warehouseStock, serialNo, batch, disableExpiryDate, expiryMmDd, showAlterUnit;

  Map<String, dynamic> toJson() => {
        'decimal': decimal.trim(),
        'stockCheck': stockCheck,
        'warehouseStock': warehouseStock,
        'serialNo': serialNo,
        'batch': batch,
        'disableExpiryDate': disableExpiryDate,
        'expiryMmDd': expiryMmDd,
        'showAlterUnit': showAlterUnit,
      };
}

class InventorySettingsRepository {
  InventorySettingsRepository(this._db);

  final CompanyScopedDb _db;

  Future<InventorySettings> load() async {
    final r = await _db
        .select('fl_inventorysettings',
            'fdecimal, fdisablestockcheck, fenablewarehousestock, fenableserialno, fenablebatch, fdisablexpirydate, fexipirymmdd, fshowalterunit')
        .limit(1)
        .maybeSingle();
    if (r == null) return InventorySettings();
    bool on(String k) => r[k] == 1;
    return InventorySettings(
      decimal: '${(r['fdecimal'] as num?)?.toInt() ?? 0}',
      stockCheck: on('fdisablestockcheck'),
      warehouseStock: on('fenablewarehousestock'),
      serialNo: on('fenableserialno'),
      batch: on('fenablebatch'),
      disableExpiryDate: on('fdisablexpirydate'),
      expiryMmDd: on('fexipirymmdd'),
      showAlterUnit: on('fshowalterunit'),
    );
  }

  Future<RpcResult> save(InventorySettings s) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_inventory_settings', params: {'p_input': s.toJson()}));
}

final inventorySettingsRepositoryProvider = Provider<InventorySettingsRepository>((ref) => InventorySettingsRepository(ref.watch(companyDbProvider)));

class InventorySettingsScreen extends ConsumerStatefulWidget {
  const InventorySettingsScreen({super.key});

  @override
  ConsumerState<InventorySettingsScreen> createState() => _InventorySettingsScreenState();
}

class _InventorySettingsScreenState extends ConsumerState<InventorySettingsScreen> {
  late final Future<InventorySettings> _loading = ref.read(inventorySettingsRepositoryProvider).load();
  InventorySettings? _s;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(inventorySettingsRepositoryProvider).save(_s!);
      if (!mounted) return;
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.ok ? 'Updated' : r.summary)));
      if (r.ok) Navigator.of(context).pop();
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<InventorySettings>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError) return Scaffold(appBar: AppBar(), body: Center(child: Text(errorMessage(snap.error!))));
        final s = _s ??= snap.data!;
        Widget toggle(String key, String title, String? subtitle, bool value, void Function(bool) set) => SwitchListTile(
              key: Key('inv-$key'),
              contentPadding: EdgeInsets.zero,
              title: Text(title),
              subtitle: subtitle == null ? null : Text(subtitle),
              value: value,
              onChanged: (v) => setState(() => set(v)),
            );
        return Scaffold(
          appBar: AppBar(title: const Text('Inventory Settings'), actions: [
            IconButton(tooltip: 'Update', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(
                fieldKey: const Key('inv-decimal'),
                label: 'Decimal (quantity places, 0-6)',
                initial: s.decimal,
                error: _result?.error('decimal'),
                keyboard: TextInputType.number,
                maxLength: 2,
                onChanged: (v) => s.decimal = v,
              ),
              toggle('stockCheck', 'Enable Stock Check', 'Check for negative stock: a sale that takes stock below 0 is refused '
                  '(or asked to confirm with the Allow Negative Stock right)', s.stockCheck, (v) => s.stockCheck = v),
              // Warehouse stock, serial no, batch, expiry and alter unit are not offered here; saving keeps them as they are.
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Update')),
            ],
          ),
        );
      },
    );
  }
}
