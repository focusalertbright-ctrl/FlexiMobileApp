import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../application/voucher_providers.dart';
import '../domain/voucher_settings.dart';
import '../domain/voucher_types.dart';

/// The vouchers whose Sales A/c (Purchase A/c) box can move: on the header, on each product line, or hidden.
const accountModeTypes = [VoucherTypes.salesInvoice, VoucherTypes.pos, VoucherTypes.salesReturn, VoucherTypes.purchaseBill, VoucherTypes.purchaseReturn];

/// More › Company › Sales A/c settings: for each voucher, where its Sales A/c (Purchase A/c) is chosen (Transaction
/// Settings fcreditaccview, which the desktop reads too).
class AccountModeScreen extends ConsumerWidget {
  const AccountModeScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    return Scaffold(
      appBar: AppBar(title: const Text('Sales A/c settings')),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 8, 16, 24),
        children: [
          Text('Where each voucher asks for its Sales A/c (Purchase A/c): once for the whole voucher, on every product line, '
              'or not at all (the default account is used).',
              style: Theme.of(context).textTheme.bodySmall),
          const SizedBox(height: 12),
          for (final t in accountModeTypes) _TypeCard(type: t),
        ],
      ),
    );
  }
}

class _TypeCard extends ConsumerStatefulWidget {
  const _TypeCard({required this.type});

  final VoucherType type;

  @override
  ConsumerState<_TypeCard> createState() => _TypeCardState();
}

class _TypeCardState extends ConsumerState<_TypeCard> {
  bool _saving = false;

  Future<void> _save(AccountMode mode) async {
    if (_saving) return;
    setState(() => _saving = true);
    final messenger = ScaffoldMessenger.of(context);
    try {
      final r = await ref.read(voucherRepositoryProvider).saveAccountMode(widget.type, mode);
      if (r.ok) {
        ref.invalidate(voucherSettingsProvider(widget.type));
        messenger.showSnackBar(SnackBar(content: Text('${widget.type.title}: ${widget.type.accountLabel} ${switch (mode) {
          AccountMode.header => 'on the header',
          AccountMode.body => 'on each line',
          AccountMode.hidden => 'hidden',
        }}')));
      } else {
        messenger.showSnackBar(SnackBar(content: Text(r.message ?? 'Not saved.')));
      }
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final t = widget.type;
    final settings = ref.watch(voucherSettingsProvider(t));
    final theme = Theme.of(context);
    return Card(
      margin: const EdgeInsets.only(bottom: 12),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Text('${t.title} · ${t.accountLabel}', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w600)),
          const SizedBox(height: 12),
          switch (settings) {
            AsyncData(:final value) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                SegmentedButton<AccountMode>(
                  key: Key('accountMode-${t.index}'),
                  segments: [for (final m in [AccountMode.header, AccountMode.body, AccountMode.hidden]) ButtonSegment(value: m, label: Text(m.label))],
                  selected: {value.accountMode},
                  onSelectionChanged: _saving ? null : (v) => _save(v.first),
                ),
                const SizedBox(height: 8),
                Text(value.accountMode.hint, style: theme.textTheme.bodySmall),
              ]),
            AsyncError(:final error) => Text(errorMessage(error), style: TextStyle(color: theme.colorScheme.error)),
            _ => const LinearProgressIndicator(),
          },
        ]),
      ),
    );
  }
}
