import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/search_list.dart';
import '../application/voucher_providers.dart';
import '../domain/voucher_types.dart';

/// What the numbering sheet saved: the number the next voucher takes (null when the server gives none).
class NumberingSaved {
  const NumberingSaved(this.next);

  final String? next;
}

/// The prefix and starting number with the financial year in them: "OB-" -> "OB-26-27-" and "OB-26-27-0001" (the
/// starting number keeps its counter's digits, else 0001). Unchanged when the prefix already has the year.
({String prefix, String voucherNo}) withYear(String prefix, String voucherNo, String yearTag) {
  final p = prefix.trim().toUpperCase();
  if (yearTag.isEmpty || p.contains(yearTag)) return (prefix: p, voucherNo: voucherNo.trim().toUpperCase());
  final base = p.isEmpty ? '' : (p.endsWith('-') || p.endsWith('/') ? p : '$p-');
  final newPrefix = '$base$yearTag-';
  final digits = RegExp(r'[0-9]+$').firstMatch(voucherNo.trim())?.group(0);
  return (prefix: newPrefix, voucherNo: '$newPrefix${digits == null || digits.length < 2 ? '0001' : '1'.padLeft(digits.length, '0')}');
}

/// The voucher type's numbering in the active financial year (Financial Year Setting): prefix and starting number,
/// saved through save_voucher_numbering. Returns [NumberingSaved], or null when closed without saving.
Future<NumberingSaved?> showNumberingSheet(BuildContext context, VoucherType type) => showModalBottomSheet<NumberingSaved>(
  context: context,
  isScrollControlled: true,
  builder: (_) => Padding(
    padding: EdgeInsets.only(bottom: MediaQuery.viewInsetsOf(context).bottom),
    child: NumberingSheet(type: type),
  ),
);

/// The strip under the app bar, beside its ⚙ Numbering button, while a type has no voucher yet in the year: the bill
/// number may still be set to whatever is wanted (once one is saved, it stays in series). Tapping it opens the numbering.
class NumberingHint extends StatelessWidget implements PreferredSizeWidget {
  const NumberingHint({super.key, required this.onTap, this.numberLabel = 'bill number'});

  final VoidCallback onTap;

  /// What the number is called ("bill number", "invoice number").
  final String numberLabel;

  @override
  Size get preferredSize => const Size.fromHeight(44);

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    final style = Theme.of(context).textTheme.bodySmall?.copyWith(color: scheme.onSecondaryContainer);
    return Material(
      color: scheme.secondaryContainer,
      child: InkWell(
        key: const Key('numberingHint'),
        onTap: onTap,
        child: SizedBox(
          height: preferredSize.height,
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16),
            child: Row(children: [
              Icon(Icons.info_outline, size: 18, color: scheme.onSecondaryContainer),
              const SizedBox(width: 8),
              Expanded(
                child: Text('No entry yet: you can set the $numberLabel to whatever you need.',
                    maxLines: 2, overflow: TextOverflow.ellipsis, style: style),
              ),
              const SizedBox(width: 8),
              Icon(Icons.settings_outlined, size: 18, color: scheme.onSecondaryContainer),
              const SizedBox(width: 4),
              Text('Set', style: style?.copyWith(fontWeight: FontWeight.w700)),
            ]),
          ),
        ),
      ),
    );
  }
}

class NumberingSheet extends ConsumerStatefulWidget {
  const NumberingSheet({super.key, required this.type});

  final VoucherType type;

  @override
  ConsumerState<NumberingSheet> createState() => _NumberingSheetState();
}

class _NumberingSheetState extends ConsumerState<NumberingSheet> {
  late final Future<({String voucherNo, String prefix, String yearTag, bool locked})> _loading = ref.read(voucherRepositoryProvider).numbering(widget.type);
  String? _voucherNo, _prefix;
  RpcResult? _result;
  bool _busy = false;

  /// Bumped when Add year rewrites the boxes, so they show the new text.
  int _rev = 0;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final (r, next) = await ref.read(voucherRepositoryProvider).saveNumbering(widget.type, voucherNo: _voucherNo ?? '', prefix: _prefix ?? '');
      if (!mounted) return;
      if (r.ok) {
        Navigator.of(context).pop(NumberingSaved(next));
        return;
      }
      setState(() => _result = r);
      if (r.message != null) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: FutureBuilder<({String voucherNo, String prefix, String yearTag, bool locked})>(
        future: _loading,
        builder: (context, snap) {
          if (snap.connectionState != ConnectionState.done) {
            return const SizedBox(height: 160, child: Center(child: CircularProgressIndicator()));
          }
          if (snap.hasError) return SizedBox(height: 160, child: Center(child: Text(errorMessage(snap.error!))));
          _voucherNo ??= snap.data!.voucherNo;
          _prefix ??= snap.data!.prefix;
          final tag = snap.data!.yearTag;
          // Vouchers are saved with this numbering: read-only (save_voucher_numbering refuses it too).
          final locked = snap.data!.locked;
          String? err(String f) => _result?.error(f);
          return ListView(
            shrinkWrap: true,
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 16),
            children: [
              Text('${widget.type.title} numbering', style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
              const SizedBox(height: 4),
              Text(
                '${tag.isEmpty ? 'For this financial year' : 'Financial year $tag'}. The next number follows the highest one used with this prefix; '
                'a new financial year carries it on with its own year.',
                style: Theme.of(context).textTheme.bodySmall,
              ),
              const SizedBox(height: 16),
              if (locked) ...[
                InputDecorator(
                  decoration: const InputDecoration(labelText: 'Prefix', border: OutlineInputBorder()),
                  child: Text(_prefix!),
                ),
                const SizedBox(height: 12),
                InputDecorator(
                  decoration: const InputDecoration(labelText: 'Starting number', border: OutlineInputBorder()),
                  child: Text(_voucherNo!),
                ),
                const SizedBox(height: 12),
                Row(
                  children: [
                    Icon(Icons.lock_outline, size: 18, color: Theme.of(context).colorScheme.onSurfaceVariant),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Text('Vouchers are already saved with this numbering, so it cannot be changed.', style: Theme.of(context).textTheme.bodySmall),
                    ),
                  ],
                ),
              ] else ...[
                FormText(
                  fieldKey: ValueKey('prefix-$_rev'),
                  label: 'Prefix (e.g. OB-26-27-)',
                  initial: _prefix!,
                  error: err('prefix'),
                  capitalization: TextCapitalization.characters,
                  maxLength: 10,
                  onChanged: (v) => _prefix = v,
                ),
                const SizedBox(height: 4),
                FormText(
                  fieldKey: ValueKey('start-$_rev'),
                  label: 'Starting number (e.g. OB-26-27-0001)',
                  initial: _voucherNo!,
                  error: err('voucherNo'),
                  capitalization: TextCapitalization.characters,
                  onChanged: (v) => _voucherNo = v,
                ),
                if (tag.isNotEmpty && !_prefix!.toUpperCase().contains(tag))
                  Align(
                    alignment: Alignment.centerLeft,
                    child: ActionChip(
                      key: const Key('addYear'),
                      avatar: const Icon(Icons.event_outlined, size: 18),
                      label: Text('Add year $tag'),
                      onPressed: () => setState(() {
                        final w = withYear(_prefix!, _voucherNo!, tag);
                        _prefix = w.prefix;
                        _voucherNo = w.voucherNo;
                        _rev++;
                      }),
                    ),
                  ),
                const SizedBox(height: 16),
                FilledButton(onPressed: _busy ? null : _save, child: const Text('Save numbering')),
              ],
            ],
          );
        },
      ),
    );
  }
}
