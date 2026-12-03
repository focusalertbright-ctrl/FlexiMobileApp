import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/l10n/app_language.dart';

import '../../../core/widgets/search_list.dart';
import '../../masters/application/master_providers.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/master_search.dart';
import '../../masters/presentation/product_screens.dart';
import '../domain/voucher_calculator.dart';
import '../domain/voucher_draft.dart';
import '../domain/voucher_settings.dart';
import '../domain/voucher_types.dart';

/// What the line editor returns: the line, or "remove it".
class LineEdit {
  const LineEdit.line(DraftLine this.line) : remove = false;
  const LineEdit.remove() : line = null, remove = true;

  final DraftLine? line;
  final bool remove;
}

/// One product line: product (search), unit, quantity, rate, tax and the entry columns the settings show (discount %,
/// packing %, ...). Picking a product fills its print name, default tax, first unit and Rate Master rate.
class LineEditor extends ConsumerStatefulWidget {
  const LineEditor({super.key, required this.type, required this.settings, required this.taxes, required this.date, this.line, this.forcedTaxId, this.lineAccounts});

  final VoucherType type;
  final VoucherSettings settings;
  final Map<int, TaxRates> taxes;
  final DateTime date;
  final DraftLine? line;

  /// The Exempted tax when the voucher's account is SEZ / Exempted (isExemptAccount): every line takes it.
  final int? forcedTaxId;

  /// Transaction Settings choose the Sales A/c (Purchase A/c) on each line: its list, label, the account a new line
  /// starts with and the server's error for this line. Null: the voucher's header has it.
  final ({Future<List<MasterOption>> Function(String) search, String label, MasterOption? initial, String? error})? lineAccounts;

  @override
  ConsumerState<LineEditor> createState() => _LineEditorState();
}

class _LineEditorState extends ConsumerState<LineEditor> {
  late final DraftLine _l = widget.line == null
      ? DraftLine()
      : (DraftLine(product: widget.line!.product, unit: widget.line!.unit, quantity: widget.line!.quantity, rate: widget.line!.rate,
          taxId: widget.line!.taxId, description: widget.line!.description, account: widget.line!.account, entries: {...widget.line!.entries})
        ..link = widget.line!.link
        ..linkOrder = widget.line!.linkOrder);
  List<ProductUnit> _units = const [];
  final _rate = TextEditingController();
  final _description = TextEditingController();
  String? _problem;

  @override
  void initState() {
    super.initState();
    _rate.text = amountText(_l.rate);
    _description.text = _l.description;
    if (widget.forcedTaxId != null) _l.taxId = widget.forcedTaxId!;
    if (widget.lineAccounts != null) _l.account ??= widget.lineAccounts!.initial;
    if (_l.product != null) _loadUnits(_l.product!.id);
  }

  @override
  void dispose() {
    _rate.dispose();
    _description.dispose();
    super.dispose();
  }

  Future<void> _loadUnits(int id) async {
    final p = await ref.read(productRepositoryProvider).forLine(id);
    if (mounted && p != null) setState(() => _units = p.units);
  }

  Future<void> _pickProduct(MasterOption? picked) async {
    if (picked == null) return;
    final repo = ref.read(productRepositoryProvider);
    final p = await repo.forLine(picked.id);
    if (p == null || !mounted) return;
    // Sales-side vouchers start from the selling rate, purchase-side from the buying rate.
    final rate = await repo.rate(p.id, kind: widget.type.sign < 0 ? 1 : 2, date: widget.date);
    if (!mounted) return;
    setState(() {
      // Another product: no longer the ordered line it came from.
      if (picked.id != _l.product?.id) {
        _l
          ..link = 0
          ..linkOrder = '';
      }
      _l.product = picked;
      _units = p.units;
      _l.unit = p.units.firstOrNull;
      _l.taxId = widget.forcedTaxId ?? p.taxId;
      // Sales Invoice: the description is the cashier's own, printed under the item; empty until typed.
      if (widget.type != VoucherTypes.salesInvoice) {
        _l.description = p.printName;
        _description.text = p.printName;
      }
      if (rate != null) {
        _l.rate = rate;
        _rate.text = amountText(rate);
      }
    });
  }

  void _done() {
    if (_l.product == null) return setState(() => _problem = 'Select a product.');
    if (_l.unit == null) return setState(() => _problem = 'Select the unit.');
    if (_l.quantity <= 0) return setState(() => _problem = 'Enter a quantity.');
    if (widget.lineAccounts != null && _l.account == null) return setState(() => _problem = 'Select the ${widget.lineAccounts!.label}.');
    Navigator.of(context).pop(LineEdit.line(_l));
  }

  @override
  Widget build(BuildContext context) {
    final products = ref.watch(productRepositoryProvider);
    final draft = VoucherDraft(type: widget.type);
    final preview = _l.product == null ? null : draft.lineAmounts(widget.settings, _l, taxes: widget.taxes, companyState: 0);
    return Padding(
      padding: EdgeInsets.fromLTRB(16, 16, 16, MediaQuery.of(context).viewInsets.bottom + 16),
      child: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            MasterField(key: const Key('product'), label: 'Product', value: _l.product, search: products.search, onChanged: _pickProduct,
                create: (context) => Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => const ProductFormScreen()))),
            const SizedBox(height: 12),
            if (widget.lineAccounts case final acc?) ...[
              MasterField(key: const Key('lineAccount'), label: acc.label, value: _l.account, errorText: acc.error, search: acc.search,
                  onChanged: (v) => setState(() => _l.account = v)),
              const SizedBox(height: 12),
            ],
            Row(children: [
              Expanded(
                child: FormText(label: 'Quantity', initial: amountText(_l.quantity), fieldKey: const Key('lineQty'),
                    keyboard: const TextInputType.numberWithOptions(decimal: true), onChanged: (v) => setState(() => _l.quantity = parseAmount(v))),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: DropdownButtonFormField<int>(
                  initialValue: _l.unit?.id,
                  decoration: const InputDecoration(labelText: 'Unit', border: OutlineInputBorder()),
                  items: [for (final u in _units) DropdownMenuItem(value: u.id, child: Text(u.name))],
                  onChanged: (id) => setState(() => _l.unit = _units.firstWhere((u) => u.id == id)),
                ),
              ),
            ]),
            const SizedBox(height: 12),
            Row(children: [
              Expanded(
                child: TextField(
                  key: const Key('lineRate'),
                  controller: _rate,
                  decoration: const InputDecoration(labelText: 'Rate', border: OutlineInputBorder()),
                  keyboardType: const TextInputType.numberWithOptions(decimal: true),
                  onChanged: (v) => setState(() => _l.rate = parseAmount(v)),
                ),
              ),
              // Opening Stock and Stock Adjustment+ / - lines carry no tax box (the product's own tax stays on the line).
              if (!widget.type.stockOnly) ...[
              const SizedBox(width: 8),
              Expanded(
                child: DropdownButtonFormField<int>(
                  key: ValueKey('lineTax-${_l.taxId}'),
                  isExpanded: true,
                  initialValue: widget.taxes.containsKey(_l.taxId) ? _l.taxId : 0,
                  decoration: const InputDecoration(labelText: 'Tax', border: OutlineInputBorder()),
                  items: [const DropdownMenuItem(value: 0, child: Text('None')), for (final t in widget.taxes.values) DropdownMenuItem(value: t.id, child: Text(t.name))],
                  onChanged: widget.forcedTaxId != null ? null : (id) => setState(() => _l.taxId = id ?? 0),
                ),
              ),
              ],
            ]),
            for (final c in widget.settings.userEntries)
              // Simple lines leave out Freight; Estimation / Delivery Note lines the discount.
              if (!(widget.type.simpleLine && c.db == 'ffreightper') && !(widget.type.salesNote && c.db.startsWith('fdis'))) ...[
              const SizedBox(height: 12),
              FormText(fieldKey: Key('entry-${c.db}'), label: c.label, initial: amountText(_l.entries[c.db] ?? 0), keyboard: const TextInputType.numberWithOptions(decimal: true),
                  onChanged: (v) => setState(() => parseAmount(v) == 0 ? _l.entries.remove(c.db) : _l.entries[c.db] = parseAmount(v))),
            ],
            // Simple lines leave out Description, but a Sales Invoice line has it (printed under the item name).
            if ((!widget.type.simpleLine && !widget.type.salesNote) || widget.type == VoucherTypes.salesInvoice) ...[
              const SizedBox(height: 12),
              TextField(
                key: const Key('lineDescription'),
                controller: _description,
                minLines: 1,
                maxLines: 3,
                textCapitalization: TextCapitalization.sentences,
                decoration: InputDecoration(
                  labelText: 'Description',
                  helperText: widget.type == VoucherTypes.salesInvoice ? 'Printed under the item name' : null,
                  border: const OutlineInputBorder(),
                ),
                onChanged: (v) => _l.description = v,
              ),
            ],
            if (preview != null) ...[
              const SizedBox(height: 12),
              Text('Gross ${fxRound(preview['fgross']).toStringAsFixed(2)} · Taxable ${preview['ftaxableval'].toStringAsFixed(2)} · Line ${preview.net.toStringAsFixed(2)}',
                  style: Theme.of(context).textTheme.bodySmall),
            ],
            if (_problem != null) Padding(padding: const EdgeInsets.only(top: 8), child: Text(_problem!, style: TextStyle(color: Theme.of(context).colorScheme.error))),
            const SizedBox(height: 16),
            Row(children: [
              if (widget.line != null) TextButton(onPressed: () => Navigator.of(context).pop(const LineEdit.remove()), child: Text(context.tr('Remove'))),
              const Spacer(),
              TextButton(onPressed: () => Navigator.of(context).pop(), child: Text(context.tr('Cancel'))),
              const SizedBox(width: 8),
              FilledButton(key: const Key('lineDone'), onPressed: _done, child: Text(context.tr('Done'))),
            ]),
          ],
        ),
      ),
    );
  }
}
