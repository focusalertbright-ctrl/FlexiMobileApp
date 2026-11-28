import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../masters/domain/master_models.dart';
import '../masters/presentation/master_search.dart';
import '../transactions/application/voucher_providers.dart';
import '../transactions/domain/voucher_types.dart';
import 'pos_printer_section.dart';
import 'pos_repository.dart';
import 'voice/pos_voice.dart';
import 'voice/voice_settings_screen.dart';

/// Sales › POS Settings: where each payment mode's money goes, loyalty points, rates with the tax in, discounts, paper.
class PosSettingsScreen extends ConsumerStatefulWidget {
  const PosSettingsScreen({super.key});

  @override
  ConsumerState<PosSettingsScreen> createState() => _PosSettingsScreenState();
}

class _PosSettingsScreenState extends ConsumerState<PosSettingsScreen> {
  late final Future<PosSettings> _loading = ref.read(posRepositoryProvider).settings();
  PosSettings? _s;
  late Map<PayMode, MasterOption?> _accounts;
  final _pointsPer = TextEditingController(), _pointValue = TextEditingController();
  bool _redeem = true, _inclusive = true, _lineDiscount = false, _billDiscount = false, _backDate = false, _allowEdit = false, _busy = false;
  PosPaper _paper = PosPaper.in4;
  RpcResult? _result;

  @override
  void dispose() {
    _pointsPer.dispose();
    _pointValue.dispose();
    super.dispose();
  }

  void _fill(PosSettings s) {
    if (_s != null) return;
    _s = s;
    _accounts = Map.of(s.accounts);
    _pointsPer.text = _plain(s.pointsPer);
    _pointValue.text = _plain(s.pointValue);
    _redeem = s.redeem;
    _inclusive = s.inclusive;
    _lineDiscount = s.lineDiscount;
    _billDiscount = s.billDiscount;
    _backDate = s.backDate;
    _allowEdit = s.allowEdit;
    _paper = s.paper;
  }

  String _plain(double v) => v == v.roundToDouble() ? v.toStringAsFixed(0) : v.toString();

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    final s = _s!;
    setState(() => _busy = true);
    try {
      final r = await ref.read(posRepositoryProvider).saveSettings(PosSettings(
            walkIn: s.walkIn,
            accounts: _accounts,
            pointsPer: double.tryParse(_pointsPer.text) ?? 0,
            pointValue: double.tryParse(_pointValue.text) ?? 0,
            redeem: _redeem,
            inclusive: _inclusive,
            paper: _paper,
            lineDiscount: _lineDiscount,
            billDiscount: _billDiscount,
            backDate: _backDate,
            allowEdit: _allowEdit,
          ));
      if (!mounted) return;
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.ok ? 'POS Settings saved.' : r.summary)));
      if (r.ok) Navigator.pop(context);
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final vouchers = ref.watch(voucherRepositoryProvider);
    // The cash and bank accounts, as a Receipt offers them.
    Future<List<MasterOption>> cashBank(String q) => vouchers.choices(VoucherTypes.receipt, 'account', q);
    return Scaffold(
      appBar: AppBar(title: const Text('POS Settings')),
      body: FutureBuilder<PosSettings>(
        future: _loading,
        builder: (context, snap) {
          if (snap.hasError) return Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(snap.error!))));
          if (!snap.hasData) return const Center(child: CircularProgressIndicator());
          _fill(snap.data!);
          final s = _s!;
          final enabled = s.canEdit && !_busy;
          return ListView(padding: const EdgeInsets.fromLTRB(16, 4, 16, 32), children: [
            if (!s.canEdit)
              Card(
                color: theme.colorScheme.errorContainer,
                child: const Padding(padding: EdgeInsets.all(14), child: Text('Only an owner, admin or a role with POS Edit can change these.')),
              ),
            Card(
              child: Column(children: [
                ListTile(
                  key: const Key('posVoiceSettings'),
                  leading: const Icon(Icons.mic_none),
                  title: const Text('Voice sales'),
                  subtitle: Text(ref.watch(voiceSettingsProvider).enabled ? 'On, on this phone: say the products and the payment' : 'Off: sell by speaking to the phone'),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const VoiceSettingsScreen())),
                ),
                const Padding(padding: EdgeInsets.fromLTRB(16, 0, 8, 4), child: TamilRepliesSwitch()),
              ]),
            ),
            const SizedBox(height: 12),
            Text('Payments', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 4),
            Text('Each payment becomes a Receipt into its account, adjusted against the bill. A mode without an account is not offered. '
                "Credit needs no account: it stays on the customer's account as their due.",
                style: theme.textTheme.bodySmall),
            const SizedBox(height: 12),
            for (final m in PayMode.withAccount) ...[
              MasterField(
                key: Key('posAccount-${m.key}'),
                label: '${m.label} account${switch (m) { PayMode.cash => '', PayMode.coupon => ' (coupons / gift vouchers)', _ => ' (bank, wallet...)' }}',
                value: _accounts[m],
                errorText: _result?.error(m.key),
                enabled: enabled,
                clearable: m != PayMode.cash,
                search: cashBank,
                onChanged: (v) => setState(() => _accounts[m] = v),
              ),
              const SizedBox(height: 12),
            ],
            const SizedBox(height: 8),
            Text('Loyalty points', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 8),
            Row(children: [
              Expanded(
                child: TextField(
                  key: const Key('posPointsPer'),
                  controller: _pointsPer,
                  enabled: enabled,
                  keyboardType: const TextInputType.numberWithOptions(decimal: true),
                  inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9.]'))],
                  decoration: InputDecoration(labelText: '1 point for every ₹', helperText: '0: no points', errorText: _result?.error('pointsPer')),
                ),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: TextField(
                  key: const Key('posPointValue'),
                  controller: _pointValue,
                  enabled: enabled,
                  keyboardType: const TextInputType.numberWithOptions(decimal: true),
                  inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9.]'))],
                  decoration: InputDecoration(labelText: '1 point is worth ₹', errorText: _result?.error('pointValue')),
                ),
              ),
            ]),
            SwitchListTile(
              contentPadding: EdgeInsets.zero,
              value: _redeem,
              onChanged: enabled ? (v) => setState(() => _redeem = v) : null,
              title: const Text('Customers may redeem points on a bill'),
            ),
            Text('The walk-in customer (${s.walkIn.name}) earns no points.', style: theme.textTheme.bodySmall),
            const SizedBox(height: 16),
            Text('Rates', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            SwitchListTile(
              key: const Key('posInclusive'),
              contentPadding: EdgeInsets.zero,
              value: _inclusive,
              onChanged: enabled ? (v) => setState(() => _inclusive = v) : null,
              title: const Text('Rates include tax'),
              subtitle: const Text('The selling rate is the price the customer pays; the bill works out the taxable value and GST from it.'),
            ),
            const SizedBox(height: 16),
            Text('Discounts', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 4),
            Text('A discount is given in POS only when switched on here.', style: theme.textTheme.bodySmall),
            SwitchListTile(
              key: const Key('posLineDiscount'),
              contentPadding: EdgeInsets.zero,
              value: _lineDiscount,
              onChanged: enabled ? (v) => setState(() => _lineDiscount = v) : null,
              title: const Text('Line-wise discount'),
              subtitle: const Text('A discount on each item, in % or ₹.'),
            ),
            SwitchListTile(
              key: const Key('posBillDiscount'),
              contentPadding: EdgeInsets.zero,
              value: _billDiscount,
              onChanged: enabled ? (v) => setState(() => _billDiscount = v) : null,
              title: const Text('Overall discount'),
              subtitle: const Text('A discount on the whole bill, in % or ₹.'),
            ),
            const SizedBox(height: 16),
            Text('Entries', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            SwitchListTile(
              key: const Key('posBackDate'),
              contentPadding: EdgeInsets.zero,
              value: _backDate,
              onChanged: enabled ? (v) => setState(() => _backDate = v) : null,
              title: const Text('Allow previous dates'),
              subtitle: const Text('Enter a bill of an earlier day (never a later one). Off: every bill is dated today.'),
            ),
            SwitchListTile(
              key: const Key('posAllowEdit'),
              contentPadding: EdgeInsets.zero,
              value: _allowEdit,
              onChanged: enabled ? (v) => setState(() => _allowEdit = v) : null,
              title: const Text('Allow editing saved bills'),
              subtitle: const Text('POS Bills › Edit opens a bill in POS again; its receipts and points are made again. '
                  'Needs the POS Edit right.'),
            ),
            const SizedBox(height: 16),
            Text('Print', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
            const SizedBox(height: 4),
            Text('The paper POS bills print on: a thermal roll, or A4 with the invoice layout.', style: theme.textTheme.bodySmall),
            const SizedBox(height: 8),
            SegmentedButton<PosPaper>(
              key: const Key('posPaper'),
              showSelectedIcon: false,
              segments: [
                for (final p in PosPaper.values)
                  ButtonSegment(value: p, icon: Icon(p.thermal ? Icons.receipt_long_outlined : Icons.description_outlined), label: Text(p.label)),
              ],
              selected: {_paper},
              onSelectionChanged: enabled ? (v) => setState(() => _paper = v.first) : null,
            ),
            const SizedBox(height: 12),
            const PrinterSection(),
            const SizedBox(height: 16),
            FilledButton(key: const Key('savePosSettings'), onPressed: enabled ? _save : null, child: Text(_busy ? 'Saving...' : 'Save')),
          ]);
        },
      ),
    );
  }
}
