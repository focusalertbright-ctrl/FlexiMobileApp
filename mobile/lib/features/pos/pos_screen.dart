import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../app/theme.dart';
import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/widgets/discard_guard.dart';
import '../../core/widgets/single_flight.dart';
import '../masters/application/master_providers.dart';
import '../masters/presentation/master_search.dart';
import '../masters/domain/master_models.dart';
import '../security/rights.dart';
import '../subscription/subscription_screens.dart';
import '../transactions/application/voucher_providers.dart';
import '../transactions/domain/voucher_calculator.dart';
import '../transactions/domain/voucher_draft.dart';
import '../transactions/domain/voucher_settings.dart';
import '../transactions/domain/voucher_types.dart';
import '../transactions/presentation/numbering_sheet.dart';
import 'pos_printer.dart';
import 'pos_reports.dart';
import 'pos_repository.dart';
import 'pos_settings_screen.dart';
import 'voice/pos_voice.dart';
import 'voice/voice_command.dart';
import 'voice/voice_settings_screen.dart';
import 'voice/voice_talk.dart';

part 'voice/voice_sale.dart';

const _type = VoucherTypes.pos;

/// A discount given in % or in rupees.
class Discount {
  const Discount([this.value = 0, this.rupees = false]);

  final double value;
  final bool rupees;

  bool get given => value > 0;

  /// What it takes off [amount]: never more than the amount.
  double of(double amount) {
    if (!given || amount <= 0) return 0;
    final off = rupees ? value : fxRound(amount * value / 100);
    return off > amount ? amount : off;
  }

  /// As a percent of [amount] (the line's Disc %), 0 to 100.
  double percentOf(double amount) => amount <= 0 ? 0 : (of(amount) / amount * 100).clamp(0, 100).toDouble();

  String get label => rupees ? '₹${money(value)}' : '${quantity(value)}%';
}

/// A product in the cart: the rate as the cashier sees it (with the tax in when POS Settings say so).
class CartItem {
  CartItem({required this.product, required this.unit, required this.taxId, required this.rate, this.quantity = 1});

  final ProductForLine product;
  final ProductUnit? unit;
  final int taxId;
  double rate;
  double quantity;

  /// The line discount (POS Settings › Line-wise discount).
  Discount discount = const Discount();

  /// The line's own Sales A/c, when Sales A/c settings put POS Sales' on each line.
  MasterOption? account;

  /// The line's Remarks (the body's fextra2 column), printed under the item.
  String remarks = '';

  double get gross => fxRound(rate * quantity);

  double total({bool withDiscount = true}) => withDiscount ? fxRound(gross - discount.of(gross)) : gross;
}

/// What the POS screen needs loaded once.
class _Setup {
  _Setup(this.pos, this.settings, this.taxes, this.companyState, this.currencyId, this.salesAccount, this.updateStock);

  final PosSettings pos;
  final VoucherSettings settings;
  final Map<int, TaxRates> taxes;
  final int companyState, currencyId;
  final MasterOption? salesAccount;
  final bool updateStock;

  /// Sales A/c settings › POS Sales › Each line: every cart line picks its own Sales A/c.
  bool get perLine => settings.accountMode == AccountMode.body;

  /// Sales A/c settings › POS Sales › Header: the bill's Sales A/c is picked on the screen (Hidden: the default one).
  bool get billAccount => settings.accountMode == AccountMode.header;

  /// The Remarks column of each line (Transaction Settings › POS Sales, fextra2); null while it is hidden.
  VoucherColumn? get remarks {
    final c = settings.column(posRemarksColumn);
    return c != null && c.visible ? c : null;
  }
}

/// The body column POS lines keep their remarks in (fl_extrabody4101).
const posRemarksColumn = 'fextra2';

/// Sales › POS: pick the customer (or sell to the walk-in one), add products, take the payment.
///
/// [editBillId]: a saved bill opened again (POS Bills › Edit, POS Settings › Allow editing saved bills): its items,
/// customer, discounts, points and payments are loaded; saving it replaces it under its own number, then the screen
/// closes with true.
class PosScreen extends ConsumerStatefulWidget {
  const PosScreen({super.key, this.editBillId});

  final int? editBillId;

  @override
  ConsumerState<PosScreen> createState() => _PosScreenState();
}

class _PosScreenState extends ConsumerState<PosScreen> with SingleFlight, _VoiceSale {
  late Future<_Setup> _setup = _load();
  @override
  final _cart = <CartItem>[];
  final _search = TextEditingController();
  final _searchFocus = FocusNode();
  Timer? _debounce;
  List<MasterOption> _results = const [];
  bool _searching = false;
  @override
  PosCustomer? _customer;

  /// The bill's Sales A/c picked on the screen (Sales A/c settings › POS Sales › Header); null: the default one.
  MasterOption? _account;
  @override
  Discount _discount = const Discount();
  @override
  bool _usePoints = false;
  String? _nextNumber;

  /// No POS bill saved yet in the year: the strip under the app bar says the bill number may be set as wanted.
  bool _numberingHint = false;
  @override
  _Setup? _loaded;

  /// The saved bill being edited; null for a new sale.
  PosBillForEdit? _editing;

  /// The day picked for the bill (POS Settings › Allow previous dates, or an edited bill's own); null: today. Kept from
  /// one sale to the next, to enter a past day's bills one after the other.
  DateTime? _pickedDate;

  DateTime get _billDate => _pickedDate ?? DateTime.now();

  static DateTime _dayOf(DateTime d) => DateTime(d.year, d.month, d.day);

  bool get _pastDate => _dayOf(_billDate).isBefore(_dayOf(DateTime.now()));

  @override
  void dispose() {
    _stopVoice();
    _search.dispose();
    _searchFocus.dispose();
    _debounce?.cancel();
    super.dispose();
  }

  /// No POS bill is saved yet in the year (false when that cannot be told).
  Future<bool> _noBillYet() async {
    try {
      return await ref.read(voucherRepositoryProvider).noEntriesYet(_type);
    } catch (_) {
      return false;
    }
  }

  Future<void> _openNumbering() async {
    final saved = await showNumberingSheet(context, _type);
    if (saved == null || !mounted) return;
    setState(() => _nextNumber = saved.next);
    ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('POS numbering saved')));
  }

  Future<_Setup> _load() async {
    final vouchers = ref.read(voucherRepositoryProvider);
    final (pos, settings, taxes, state, accounts) = await (
      ref.read(posRepositoryProvider).settings(),
      ref.read(voucherSettingsProvider(_type).future),
      ref.read(taxesProvider.future),
      ref.read(companyStateProvider.future),
      vouchers.choices(_type, 'account', ''),
    ).wait;
    final currencies = await vouchers.currencies();
    final sales = accounts.where((a) => a.name.trim().toLowerCase() == 'gst sales').firstOrNull ?? accounts.where((a) => !isExemptAccount(a)).firstOrNull;
    final setup = _Setup(pos, settings, taxes, state, currencies.isEmpty ? await vouchers.defaultCurrency() : currencies.first.id, sales,
        settings.value('fupdatestockdef') != '0');
    final editId = widget.editBillId;
    if (editId == null) {
      final (next, hint) = await (vouchers.nextNumber(_type), _noBillYet()).wait;
      _nextNumber = next;
      _numberingHint = hint;
      // Previous dates switched off since one was picked: back to today.
      if (!pos.backDate) _pickedDate = null;
    } else if (_editing == null) {
      // Loaded once: coming back from POS Settings keeps what was changed.
      await _loadEdit(editId, setup);
    }
    return _loaded = setup;
  }

  /// The saved bill into the cart, its rates as the cashier sees them (with the tax in when POS Settings say so).
  Future<void> _loadEdit(int id, _Setup s) async {
    final (r, bill) = await ref.read(posRepositoryProvider).billForEdit(id);
    if (bill == null) throw r.summary;
    final lines = bill.lines;
    final products = await ref.read(productRepositoryProvider).forLines([for (final l in lines) (l['productId'] as num).toInt()]);
    final probe = VoucherDraft(type: _type)..placeOfSupplyId = s.companyState;
    final items = <CartItem>[];
    for (final l in lines) {
      final product = products[(l['productId'] as num).toInt()];
      if (product == null) throw 'A product of this bill is no longer in the Product Master: the bill cannot be edited here.';
      final unitId = (l['unitId'] as num?)?.toInt() ?? 0;
      final unit = product.units.where((u) => u.id == unitId).firstOrNull ?? product.units.firstOrNull;
      final taxId = (l['taxId'] as num?)?.toInt() ?? product.taxId;
      final stored = (l['rate'] as num?)?.toDouble() ?? 0;
      final line = DraftLine(product: MasterOption(id: product.id, name: product.name), unit: unit, quantity: 1, taxId: taxId);
      final rate = s.pos.inclusive ? inclusiveRate(stored, probe, s.settings, line, taxes: s.taxes, companyState: s.companyState) : stored;
      final item = CartItem(product: product, unit: unit, taxId: taxId, rate: rate, quantity: (l['quantity'] as num?)?.toDouble() ?? 1);
      final percent = ((l['entries'] as Map?)?['fdisper'] as num?)?.toDouble() ?? 0;
      if (percent > 0) item.discount = Discount(percent);
      final accountId = (l['accountId'] as num?)?.toInt() ?? 0;
      if (s.perLine && accountId != 0) item.account = MasterOption(id: accountId, name: '');
      item.remarks = '${(l['extras'] as Map?)?[posRemarksColumn] ?? ''}'.trim();
      items.add(item);
    }
    // The lines' Sales A/c names, each asked once.
    if (s.perLine) {
      final customers = ref.read(customerRepositoryProvider);
      final ids = {for (final i in items) ?i.account?.id};
      final names = {for (final o in (await Future.wait([for (final id in ids) customers.option(id)])).nonNulls) o.id: o};
      for (final i in items) {
        if (i.account != null) i.account = names[i.account!.id] ?? i.account;
      }
    }
    _editing = bill;
    _cart
      ..clear()
      ..addAll(items);
    _customer = bill.customer;
    // The bill's Sales A/c, with its name (the default one when it cannot be read).
    if (s.billAccount && bill.accountId != 0 && bill.accountId != s.salesAccount?.id) {
      try {
        _account = await ref.read(customerRepositoryProvider).option(bill.accountId);
      } catch (_) {
        _account = null;
      }
      _account ??= MasterOption(id: bill.accountId, name: '#${bill.accountId}');
    }
    final off = bill.footer(0);
    _discount = off > 0 ? Discount(off, true) : const Discount();
    _usePoints = bill.redeemed > 0;
    _pickedDate = bill.date;
    _nextNumber = bill.number;
  }

  /// Picks the bill's day: today or before (never after), as POS Settings › Allow previous dates lets.
  Future<void> _pickDate() async {
    final now = DateTime.now();
    final picked = await showDatePicker(
      context: context,
      initialDate: _billDate.isAfter(now) ? now : _billDate,
      firstDate: DateTime(now.year - 5),
      lastDate: now,
      helpText: 'Bill date',
    );
    if (picked != null && mounted) setState(() => _pickedDate = _dayOf(picked) == _dayOf(now) ? null : picked);
  }

  /// The bill as the server will save it: rates without tax when they are entered with it.
  @override
  VoucherDraft _draft(_Setup s) {
    final e = _editing;
    final d = VoucherDraft(type: _type, date: _billDate)
      ..id = e?.id ?? 0
      ..number = e?.number ?? ''
      ..currencyId = e != null && e.currencyId != 0 ? e.currencyId : s.currencyId
      ..account = s.billAccount && _account != null
          ? _account
          : e != null && e.accountId != 0
              ? MasterOption(id: e.accountId, name: '')
              : s.salesAccount
      ..party = _customer?.option ?? s.pos.walkIn
      ..placeOfSupplyId = s.companyState
      ..updateStock = e?.updateStock ?? s.updateStock;
    for (final item in _cart) {
      final line = DraftLine(
        product: MasterOption(id: item.product.id, name: item.product.name),
        unit: item.unit,
        quantity: item.quantity,
        taxId: item.taxId,
        description: item.product.printName,
        account: s.perLine ? item.account ?? s.salesAccount : null,
      );
      line.rate = s.pos.inclusive ? exclusiveRate(item.rate, d, s.settings, line, taxes: s.taxes, companyState: s.companyState) : item.rate;
      // The line discount as the line's Disc %: in rupees, the percent that takes them off the line as the cashier sees it.
      if (s.pos.lineDiscount && item.discount.given) line.entries['fdisper'] = item.discount.percentOf(item.gross);
      if (s.remarks != null && item.remarks.trim().isNotEmpty) line.extras[posRemarksColumn] = item.remarks.trim();
      d.lines.add(line);
    }
    if (s.pos.billDiscount && _discount.given) {
      final off = _discount.of(d.totals(s.settings, taxes: s.taxes, companyState: s.companyState).net);
      if (off > 0) d.footer[0] = off.toString();
    }
    final redeem = _redeemValue(s, d);
    if (redeem > 0) d.footer[1] = redeem.toString();
    return d;
  }

  /// Points used on this bill, at most the customer's and the bill's worth.
  @override
  double _redeemPoints(_Setup s, VoucherDraft beforePoints) {
    final c = _customer;
    if (!_usePoints || c == null || c.points <= 0 || !s.pos.redeem || s.pos.pointValue <= 0) return 0;
    final worth = beforePoints.totals(s.settings, taxes: s.taxes, companyState: s.companyState).net;
    final most = (worth / s.pos.pointValue).floorToDouble();
    return c.points < most ? c.points : most;
  }

  @override
  double _redeemValue(_Setup s, VoucherDraft d) {
    if (!_usePoints) return 0;
    final before = VoucherDraft(type: _type)
      ..placeOfSupplyId = d.placeOfSupplyId
      ..lines.addAll(d.lines)
      ..footer.addAll(d.footer);
    return fxRound(_redeemPoints(s, before) * s.pos.pointValue);
  }

  void _onSearch(String text) {
    _debounce?.cancel();
    if (text.trim().isEmpty) {
      setState(() {
        _results = const [];
        _searching = false;
      });
      return;
    }
    setState(() => _searching = true);
    _debounce = Timer(const Duration(milliseconds: 250), () async {
      try {
        final found = await ref.read(productRepositoryProvider).search(text.trim(), limit: 30);
        if (mounted && _search.text == text) setState(() => _results = found);
      } catch (e) {
        if (mounted) _snack(errorMessage(e));
      } finally {
        if (mounted) setState(() => _searching = false);
      }
    });
  }

  /// Adds a product ([quantity] more when it is in the cart already), at its selling rate of today. [small]: the
  /// quantity was said in grams or millilitres, so it is a thousandth of a kg / litre unit. The line, or null.
  @override
  Future<CartItem?> _add(MasterOption p, {double quantity = 1, bool small = false}) async {
    _search.clear();
    setState(() => _results = const []);
    double inUnit(ProductUnit? unit) =>
        small && !RegExp(r'^(g|gm|gms|grams?|ml)$', caseSensitive: false).hasMatch(unit?.name.trim() ?? '') ? fxRound(quantity / 1000) : quantity;
    final existing = _cart.where((c) => c.product.id == p.id).firstOrNull;
    if (existing != null) {
      setState(() => existing.quantity = fxRound(existing.quantity + inUnit(existing.unit)));
      return existing;
    }
    try {
      final products = ref.read(productRepositoryProvider);
      final (line, rate) = await (products.forLine(p.id), products.rate(p.id, kind: 1, date: DateTime.now())).wait;
      if (line == null || !mounted) return null;
      final unit = line.units.firstOrNull;
      final item = CartItem(product: line, unit: unit, taxId: line.taxId, rate: rate ?? 0, quantity: inUnit(unit));
      // Each line its own Sales A/c: the last line's, else the default one.
      if (_loaded?.perLine ?? false) item.account = _cart.lastOrNull?.account ?? _loaded!.salesAccount;
      setState(() => _cart.add(item));
      if ((rate ?? 0) == 0) _snack('${line.name} has no selling rate: tap its price to enter one.');
      return item;
    } catch (e) {
      if (mounted) _snack(errorMessage(e));
      return null;
    }
  }

  void _snack(String text) => ScaffoldMessenger.of(context)
    ..hideCurrentSnackBar()
    ..showSnackBar(SnackBar(content: Text(text)));

  Future<void> _pickCustomer(_Setup s) async {
    final picked = await showModalBottomSheet<PosCustomer>(context: context, isScrollControlled: true, builder: (_) => const CustomerSheet());
    if (picked != null) {
      setState(() {
        _customer = picked;
        _usePoints = false;
      });
    }
  }

  Future<void> _editNumber(String title, double value, ValueChanged<double> onSet, {bool decimals = true}) async {
    final controller = TextEditingController(text: value == 0 ? '' : (decimals ? value.toString() : value.toStringAsFixed(0)));
    final v = await showDialog<double>(
      context: context,
      builder: (c) => AlertDialog(
        title: Text(title),
        content: TextField(
          controller: controller,
          autofocus: true,
          keyboardType: const TextInputType.numberWithOptions(decimal: true),
          inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9.]'))],
          onSubmitted: (t) => Navigator.pop(c, double.tryParse(t) ?? 0),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
          FilledButton(onPressed: () => Navigator.pop(c, double.tryParse(controller.text) ?? 0), child: const Text('OK')),
        ],
      ),
    );
    if (v != null) setState(() => onSet(v));
  }

  /// The line's remarks (at most 100 characters, as the server keeps); cleared to take them off.
  Future<void> _editRemarks(String label, CartItem item) async {
    final controller = TextEditingController(text: item.remarks);
    final v = await showDialog<String>(
      context: context,
      builder: (c) => AlertDialog(
        title: Text('$label · ${item.product.name}', maxLines: 2, overflow: TextOverflow.ellipsis),
        content: TextField(
          key: const Key('posRemarksField'),
          controller: controller,
          autofocus: true,
          maxLength: 100,
          textCapitalization: TextCapitalization.sentences,
          decoration: InputDecoration(hintText: label),
          onSubmitted: (t) => Navigator.pop(c, t.trim()),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
          FilledButton(onPressed: () => Navigator.pop(c, controller.text.trim()), child: const Text('OK')),
        ],
      ),
    );
    if (v != null) setState(() => item.remarks = v);
  }

  /// A discount in % or ₹ (0 takes it off).
  Future<void> _editDiscount(String title, Discount value, ValueChanged<Discount> onSet) async {
    final controller = TextEditingController(text: value.given ? value.value.toString() : '');
    var rupees = value.rupees;
    final v = await showDialog<Discount>(
      context: context,
      builder: (c) => StatefulBuilder(
        builder: (c, set) {
          Discount read() => Discount(double.tryParse(controller.text) ?? 0, rupees);
          return AlertDialog(
            title: Text(title),
            content: Column(mainAxisSize: MainAxisSize.min, children: [
              SegmentedButton<bool>(
                key: const Key('discountKind'),
                showSelectedIcon: false,
                segments: const [ButtonSegment(value: false, label: Text('%')), ButtonSegment(value: true, label: Text('₹'))],
                selected: {rupees},
                onSelectionChanged: (s) => set(() => rupees = s.first),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('discountValue'),
                controller: controller,
                autofocus: true,
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9.]'))],
                decoration: InputDecoration(suffixText: rupees ? '₹' : '%'),
                onSubmitted: (_) => Navigator.pop(c, read()),
              ),
            ]),
            actions: [
              if (value.given) TextButton(onPressed: () => Navigator.pop(c, const Discount()), child: const Text('Remove')),
              TextButton(onPressed: () => Navigator.pop(c), child: const Text('Cancel')),
              FilledButton(key: const Key('discountOk'), onPressed: () => Navigator.pop(c, read()), child: const Text('OK')),
            ],
          );
        },
      ),
    );
    if (v == null) return;
    if (!v.rupees && v.value > 100) {
      _snack('A discount is at most 100%.');
      return;
    }
    setState(() => onSet(v));
  }

  Future<void> _pay(_Setup s) => singleFlight('_pay', () async {
      if (_cart.isEmpty) return;
      if (!await ensureCanEnter(context) || !mounted) return;
      final d = _draft(s);
      final totals = d.totals(s.settings, taxes: s.taxes, companyState: s.companyState);
      final redeem = _usePoints ? _redeemPoints(s, d..footer.remove(1)) : 0.0;
      final bill = _draft(s);
      final c = _customer;
      // Use points on the sheet too: switching it there changes the bill as the POS screen's switch does.
      final points = c != null && c.points > 0 && s.pos.redeem && s.pos.pointValue > 0
          ? PayPoints(
              balance: c.points,
              pointValue: s.pos.pointValue,
              apply: (on) {
                setState(() => _usePoints = on);
                final d = _draft(s);
                final net = d.totals(s.settings, taxes: s.taxes, companyState: s.companyState).net;
                final used = on ? _redeemPoints(s, _draft(s)..footer.remove(1)) : 0.0;
                return (bill: d, net: net, redeem: used);
              })
          : null;
      final result = await showModalBottomSheet<(PosResult, bool)>(
        context: context,
        isScrollControlled: true,
        isDismissible: false,
        builder: (_) => PaymentSheet(
            bill: bill,
            net: totals.net,
            settings: s.pos,
            customerId: _customer?.id,
            redeemPoints: redeem,
            points: points,
            initial: _editing?.payments ?? const [],
            wasSuspended: _editing?.suspended ?? false,
            editing: _editing != null),
      );
      if (result == null || !mounted) return;
      final (saved, print) = result;
      _lastBillId = saved.id;
      await showDialog<void>(context: context, barrierDismissible: false, builder: (_) => SaleDone(result: saved, customer: _customer?.name, print: print));
      if (mounted) await _newSale();
  });

  /// Clears the bill for the next customer and shows the next bill number. An edited bill, saved: back to POS Bills.
  @override
  Future<void> _newSale() async {
    if (_editing != null) {
      Navigator.of(context).pop(true);
      return;
    }
    setState(() {
      _cart.clear();
      _added.clear();
      _customer = null;
      _discount = const Discount();
      _usePoints = false;
    });
    final (next, hint) = await (ref.read(voucherRepositoryProvider).nextNumber(_type), _noBillYet()).wait;
    _nextNumber = next;
    _numberingHint = hint;
    if (mounted) setState(() {});
  }

  @override
  Widget build(BuildContext context) {
    final access = accessOf(ref);
    final voice = ref.watch(voiceSettingsProvider).enabled;
    // Back with items in the cart asks first, as the voucher forms do.
    return DiscardGuard(
      isDirty: () => _cart.isNotEmpty,
      title: _editing != null ? 'Discard the changes?' : 'Discard this sale?',
      message: _editing != null ? 'The bill stays as it was saved.' : 'The items in the cart are not billed yet.',
      child: Scaffold(
      appBar: AppBar(
        title: Text(widget.editBillId != null ? 'Edit POS bill' : 'POS'),
        actions: [
          if (_nextNumber != null) Padding(padding: const EdgeInsets.only(right: 4), child: Center(child: Chip(label: Text(_nextNumber!)))),
          // Bill No. prefix and starting number (Financial Year Setting), as on the other vouchers.
          if (widget.editBillId == null)
          IconButton(
            tooltip: 'Numbering',
            icon: const Icon(Icons.settings_outlined),
            onPressed: _openNumbering,
          ),
          IconButton(
            tooltip: 'POS Settings',
            icon: const Icon(Icons.tune),
            onPressed: () async {
              setState(_stopVoice);
              await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const PosSettingsScreen()));
              setState(() => _setup = _load());
            },
          ),
          if (voice) IconButton(tooltip: 'Voice commands', icon: const Icon(Icons.help_outline), onPressed: () => showVoiceHelp(context)),
        ],
        bottom: widget.editBillId == null && _numberingHint ? NumberingHint(onTap: _openNumbering) : null,
      ),
      body: !access.can('Pos', widget.editBillId != null ? 'edit' : 'add')
          ? Center(
              child: Padding(
                padding: const EdgeInsets.all(32),
                child: Text(widget.editBillId != null ? 'Your role does not allow editing POS bills.' : 'Your role does not allow POS sales.',
                    textAlign: TextAlign.center),
              ),
            )
          : FutureBuilder<_Setup>(
              future: _setup,
              builder: (context, snap) {
                if (snap.hasError) {
                  return Center(
                    child: Padding(
                      padding: const EdgeInsets.all(32),
                      child: Column(mainAxisSize: MainAxisSize.min, children: [
                        Text(snap.error is String ? snap.error as String : errorMessage(snap.error!), textAlign: TextAlign.center),
                        const SizedBox(height: 16),
                        FilledButton(onPressed: () => setState(() => _setup = _load()), child: const Text('Try again')),
                      ]),
                    ),
                  );
                }
                if (!snap.hasData) return const Center(child: CircularProgressIndicator());
                return _body(context, snap.data!);
              },
            ),
      ),
    );
  }

  Widget _body(BuildContext context, _Setup s) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    final d = _draft(s);
    final totals = d.totals(s.settings, taxes: s.taxes, companyState: s.companyState);
    final amounts = [for (final l in d.lines) d.lineAmounts(s.settings, l, taxes: s.taxes, companyState: s.companyState)];
    final taxable = amounts.fold<double>(0, (t, a) => t + (a.values['ftaxableval'] ?? a.values['fgross'] ?? 0));
    final tax = amounts.fold<double>(
        0, (t, a) => t + (a.values['fcgstval'] ?? 0) + (a.values['fsgstval'] ?? 0) + (a.values['figstval'] ?? 0) + (a.values['fcessval'] ?? 0));
    final redeemValue = _redeemValue(s, d);
    final billDiscount = double.tryParse(d.footer[0] ?? '') ?? 0;
    final c = _customer;
    final voiceOn = ref.watch(voiceSettingsProvider).enabled;
    return Column(children: [
      // The customer.
      Material(
        color: scheme.surfaceContainerHigh,
        child: InkWell(
          key: const Key('posCustomer'),
          onTap: () => _pickCustomer(s),
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 10, 8, 10),
            child: Row(children: [
              CircleAvatar(
                backgroundColor: c == null ? scheme.surfaceContainerHighest : scheme.primaryContainer,
                child: Icon(c == null ? Icons.person_outline : Icons.person, color: c == null ? scheme.onSurfaceVariant : scheme.onPrimaryContainer),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text(c?.name ?? s.pos.walkIn.name, style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
                  Text(c == null ? 'Tap to find a customer by mobile, or add one' : '${c.mobile}  ·  ${quantity(c.points)} points',
                      style: theme.textTheme.bodySmall),
                ]),
              ),
              if (c != null)
                IconButton(tooltip: 'Walk-in customer', icon: const Icon(Icons.close), onPressed: () => setState(() => _customer = null))
              else
                const Icon(Icons.chevron_right),
            ]),
          ),
        ),
      ),
      // The bill's Sales A/c (Sales A/c settings › POS Sales › Header).
      if (s.billAccount)
        Material(
          color: scheme.surfaceContainer,
          child: InkWell(
            key: const Key('posBillAccount'),
            onTap: _pickBillAccount,
            child: Padding(
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
              child: Row(children: [
                Icon(Icons.account_balance_outlined, size: 20, color: scheme.onSurfaceVariant),
                const SizedBox(width: 10),
                Expanded(
                  child: Text('Sales A/c: ${(_account ?? s.salesAccount)?.name ?? 'Select'}',
                      maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.bodyMedium),
                ),
                const Icon(Icons.chevron_right),
              ]),
            ),
          ),
        ),
      // The bill's date: shown (and picked) with Previous dates on, and on an edited bill.
      if (s.pos.backDate || _editing != null)
        Material(
          color: _pastDate ? scheme.tertiaryContainer : scheme.surfaceContainer,
          child: InkWell(
            key: const Key('posDate'),
            onTap: s.pos.backDate ? _pickDate : null,
            child: Padding(
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
              child: Row(children: [
                Icon(Icons.event_outlined, size: 20, color: _pastDate ? scheme.onTertiaryContainer : scheme.onSurfaceVariant),
                const SizedBox(width: 10),
                Expanded(
                  child: Text(
                    'Bill date: ${day(_billDate)}${_pastDate ? '  ·  previous date' : '  ·  today'}',
                    style: theme.textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600, color: _pastDate ? scheme.onTertiaryContainer : null),
                  ),
                ),
                if (s.pos.backDate) Text('Change', style: theme.textTheme.labelLarge?.copyWith(color: scheme.primary)),
              ]),
            ),
          ),
        ),
      // Product search.
      Padding(
        padding: const EdgeInsets.fromLTRB(12, 10, 12, 6),
        child: TextField(
          key: const Key('posSearch'),
          controller: _search,
          focusNode: _searchFocus,
          onChanged: _onSearch,
          textInputAction: TextInputAction.search,
          onSubmitted: (_) {
            if (_results.length == 1) _add(_results.single);
          },
          decoration: InputDecoration(
            hintText: 'Search product by name or code',
            prefixIcon: const Icon(Icons.search),
            suffixIcon: _searching
                ? const Padding(padding: EdgeInsets.all(14), child: SizedBox.square(dimension: 18, child: CircularProgressIndicator(strokeWidth: 2)))
                : _search.text.isEmpty
                    ? null
                    : IconButton(icon: const Icon(Icons.close), onPressed: () => _onSearch(_search.text = '')),
          ),
        ),
      ),
      Expanded(
        child: _search.text.trim().isNotEmpty
            ? ListView(children: [
                for (final p in _results)
                  ListTile(
                    key: Key('posResult-${p.id}'),
                    leading: const IconBadge(Icons.inventory_2_outlined, size: 38),
                    title: Text(p.name),
                    subtitle: Text([if (p.code.isNotEmpty) p.code, if (p.detail.isNotEmpty) p.detail].join(' · ')),
                    trailing: const Icon(Icons.add_circle_outline),
                    onTap: () => _add(p),
                  ),
                if (_results.isEmpty && !_searching) const Padding(padding: EdgeInsets.all(24), child: Text('No product found.', textAlign: TextAlign.center)),
              ])
            : _cart.isEmpty
                ? Center(
                    child: Column(mainAxisSize: MainAxisSize.min, children: [
                      Icon(Icons.shopping_basket_outlined, size: 56, color: scheme.outline),
                      const SizedBox(height: 8),
                      Text('Search a product to start the sale', style: theme.textTheme.bodyMedium?.copyWith(color: scheme.onSurfaceVariant)),
                    ]),
                  )
                : ListView.separated(
                    padding: const EdgeInsets.fromLTRB(12, 0, 12, 8),
                    itemCount: _cart.length,
                    separatorBuilder: (_, _) => const SizedBox(height: 6),
                    itemBuilder: (context, i) => _cartRow(context, s, _cart[i]),
                  ),
      ),
      // Totals and Pay.
      Material(
        elevation: 8,
        color: scheme.surfaceContainerLow,
        child: SafeArea(
          top: false,
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 10, 16, 12),
            child: Column(mainAxisSize: MainAxisSize.min, children: [
              Row(children: [
                Expanded(child: _figure(context, 'Items', _cart.fold<double>(0, (t, i) => t + i.quantity).toStringAsFixed(_cart.any((i) => i.quantity % 1 != 0) ? 2 : 0))),
                Expanded(child: _figure(context, 'Taxable', money(taxable))),
                Expanded(child: _figure(context, 'Tax', money(tax))),
                if (s.pos.billDiscount)
                  Expanded(
                    child: InkWell(
                      key: const Key('posDiscount'),
                      onTap: () => _editDiscount('Overall discount', _discount, (v) => _discount = v),
                      child: _figure(context, 'Discount', _discount.given ? '−${money(billDiscount)}' : '+ Add',
                          highlight: _discount.given, link: !_discount.given),
                    ),
                  ),
              ]),
              if (c != null && c.points > 0 && s.pos.redeem && s.pos.pointValue > 0)
                SwitchListTile(
                  key: const Key('posUsePoints'),
                  dense: true,
                  contentPadding: EdgeInsets.zero,
                  value: _usePoints,
                  onChanged: _cart.isEmpty ? null : (v) => setState(() => _usePoints = v),
                  title: Text('Use points (${quantity(c.points)} = ₹${money(c.points * s.pos.pointValue)})'),
                  subtitle: _usePoints ? Text('−₹${money(redeemValue)} on this bill') : null,
                ),
              const SizedBox(height: 6),
              if (voiceOn) _voicePanel(context),
              Row(children: [
                if (voiceOn) ...[_micButton(context), const SizedBox(width: 10)],
                Expanded(
                  child: FilledButton(
                    key: const Key('posPay'),
                    onPressed: _cart.isEmpty || totals.net <= 0 ? null : () => _pay(s),
                    style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(56)),
                    child: Row(mainAxisAlignment: MainAxisAlignment.center, children: [
                      const Icon(Icons.payments_outlined),
                      const SizedBox(width: 10),
                      Flexible(
                        child: FittedBox(
                          fit: BoxFit.scaleDown,
                          child: Text('Pay ₹${money(totals.net)}', style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w800)),
                        ),
                      ),
                    ]),
                  ),
                ),
              ]),
            ]),
          ),
        ),
      ),
    ]);
  }

  /// [highlight]: a discount given (red); [link]: tappable to add one (blue, as the line's "+ Discount").
  Widget _figure(BuildContext context, String label, String value, {bool highlight = false, bool link = false}) {
    final theme = Theme.of(context);
    return Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
      Text(label, style: theme.textTheme.labelSmall?.copyWith(color: link ? theme.colorScheme.primary : theme.colorScheme.onSurfaceVariant)),
      Text(value,
          maxLines: 1,
          overflow: TextOverflow.ellipsis,
          style: theme.textTheme.titleSmall?.copyWith(
              fontWeight: FontWeight.w700, color: highlight ? theme.colorScheme.error : (link ? theme.colorScheme.primary : null))),
    ]);
  }

  /// The bill's Sales A/c (Sales A/c settings › POS Sales › Header).
  Future<void> _pickBillAccount() async {
    final picked = await showMasterSearch(context, title: 'Sales A/c', search: (q) => ref.read(voucherRepositoryProvider).choices(_type, 'account', q));
    if (picked != null && mounted) setState(() => _account = picked);
  }

  /// A cart line's own Sales A/c (Sales A/c settings › POS Sales › Each line).
  Future<void> _pickLineAccount(CartItem item) async {
    final picked = await showMasterSearch(context, title: 'Sales A/c', search: (q) => ref.read(voucherRepositoryProvider).choices(_type, 'account', q));
    if (picked != null && mounted) setState(() => item.account = picked);
  }

  Widget _cartRow(BuildContext context, _Setup s, CartItem item) {
    final theme = Theme.of(context);
    final tax = s.taxes[item.taxId];
    return Dismissible(
      key: ObjectKey(item),
      direction: DismissDirection.endToStart,
      background: Container(
        alignment: Alignment.centerRight,
        padding: const EdgeInsets.only(right: 20),
        decoration: BoxDecoration(color: theme.colorScheme.errorContainer, borderRadius: BorderRadius.circular(18)),
        child: Icon(Icons.delete_outline, color: theme.colorScheme.onErrorContainer),
      ),
      onDismissed: (_) => setState(() => _cart.remove(item)),
      child: Card(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(14, 10, 6, 10),
          child: Row(children: [
            Expanded(
              child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Text(item.product.name, maxLines: 2, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.w600)),
                const SizedBox(height: 2),
                InkWell(
                  key: Key('posRate-${item.product.id}'),
                  onTap: () => _editNumber('Rate${s.pos.inclusive ? ' (with tax)' : ''}', item.rate, (v) => item.rate = v),
                  child: Text(
                    '₹${money(item.rate)}${item.unit == null ? '' : ' / ${item.unit!.name}'}${tax == null ? '' : ' · ${tax.name}${s.pos.inclusive ? ' incl.' : ''}'}',
                    style: theme.textTheme.bodySmall?.copyWith(decoration: TextDecoration.underline, decorationStyle: TextDecorationStyle.dotted),
                  ),
                ),
                if (s.perLine)
                  InkWell(
                    key: Key('posLineAccount-${item.product.id}'),
                    onTap: () => _pickLineAccount(item),
                    child: Padding(
                      padding: const EdgeInsets.only(top: 4),
                      child: Text(
                        item.account == null || item.account!.name.isEmpty ? 'Select Sales A/c' : 'A/c: ${item.account!.name}',
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                        style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.primary, fontWeight: FontWeight.w600),
                      ),
                    ),
                  ),
                if (s.remarks case final col?)
                  InkWell(
                    key: Key('posLineRemarks-${item.product.id}'),
                    onTap: () => _editRemarks(col.label, item),
                    child: Padding(
                      padding: const EdgeInsets.only(top: 4),
                      child: Text(
                        item.remarks.isEmpty ? '+ ${col.label}' : '${col.label}: ${item.remarks}',
                        maxLines: 2,
                        overflow: TextOverflow.ellipsis,
                        style: theme.textTheme.bodySmall?.copyWith(
                            color: item.remarks.isEmpty ? theme.colorScheme.primary : theme.colorScheme.onSurfaceVariant,
                            fontWeight: item.remarks.isEmpty ? FontWeight.w600 : null),
                      ),
                    ),
                  ),
                if (s.pos.lineDiscount)
                  InkWell(
                    key: Key('posLineDiscount-${item.product.id}'),
                    onTap: () => _editDiscount('Discount on ${item.product.name}', item.discount, (v) => item.discount = v),
                    child: Padding(
                      padding: const EdgeInsets.only(top: 4),
                      child: Text(
                        item.discount.given ? 'Disc ${item.discount.label} = −₹${money(item.discount.of(item.gross))}' : '+ Discount',
                        style: theme.textTheme.bodySmall?.copyWith(
                            color: item.discount.given ? theme.colorScheme.error : theme.colorScheme.primary, fontWeight: FontWeight.w600),
                      ),
                    ),
                  ),
              ]),
            ),
            IconButton(
              tooltip: 'One less',
              icon: const Icon(Icons.remove_circle_outline),
              onPressed: () => setState(() => item.quantity <= 1 ? _cart.remove(item) : item.quantity -= 1),
            ),
            InkWell(
              onTap: () => _editNumber('Quantity', item.quantity, (v) => v <= 0 ? _cart.remove(item) : item.quantity = v),
              child: SizedBox(
                width: 40,
                child: Text(quantity(item.quantity), key: Key('posQty-${item.product.id}'), textAlign: TextAlign.center, style: theme.textTheme.titleMedium),
              ),
            ),
            IconButton(tooltip: 'One more', icon: const Icon(Icons.add_circle_outline), onPressed: () => setState(() => item.quantity += 1)),
            SizedBox(
              width: 84,
              child: Text('₹${money(item.total(withDiscount: s.pos.lineDiscount))}', textAlign: TextAlign.end, style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
            ),
            const SizedBox(width: 8),
          ]),
        ),
      ),
    );
  }
}

/// Find a customer by mobile (or name), or add one: a mobile number belongs to one customer.
class CustomerSheet extends ConsumerStatefulWidget {
  const CustomerSheet({super.key});

  @override
  ConsumerState<CustomerSheet> createState() => _CustomerSheetState();
}

class _CustomerSheetState extends ConsumerState<CustomerSheet> {
  final _query = TextEditingController();
  final _name = TextEditingController(), _mobile = TextEditingController(), _email = TextEditingController();
  Timer? _debounce;
  List<PosCustomer> _found = const [];
  bool _loading = false, _adding = false, _saving = false;
  RpcResult? _result;
  String? _error;

  @override
  void initState() {
    super.initState();
    _run('');
  }

  @override
  void dispose() {
    for (final c in [_query, _name, _mobile, _email]) {
      c.dispose();
    }
    _debounce?.cancel();
    super.dispose();
  }

  void _run(String q) {
    _debounce?.cancel();
    _debounce = Timer(const Duration(milliseconds: 250), () async {
      setState(() => _loading = true);
      try {
        final found = await ref.read(posRepositoryProvider).customers(q);
        if (mounted) {
          setState(() {
            _found = found;
            _error = null;
          });
        }
      } catch (e) {
        if (mounted) setState(() => _error = errorMessage(e));
      } finally {
        if (mounted) setState(() => _loading = false);
      }
    });
  }

  Future<void> _create() async {
    if (_saving) return; // a second tap while it runs
    setState(() => _saving = true);
    try {
      final r = await ref.read(posRepositoryProvider).createCustomer(_name.text, _mobile.text, email: _email.text);
      if (!mounted) return;
      if (r.ok) {
        Navigator.pop(context, PosCustomer(id: r.id!, name: _name.text.trim(), mobile: _mobile.text.trim()));
      } else {
        setState(() => _result = r);
        if (r.message != null) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.message!)));
      }
    } catch (e) {
      if (mounted) setState(() => _error = errorMessage(e));
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Padding(
      padding: EdgeInsets.only(bottom: MediaQuery.of(context).viewInsets.bottom),
      child: SizedBox(
        height: MediaQuery.of(context).size.height * .75,
        child: Column(children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
            child: Row(children: [
              Expanded(child: Text(_adding ? 'New customer' : 'Customer', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700))),
              if (!_adding)
                TextButton.icon(
                  key: const Key('posNewCustomer'),
                  onPressed: () => setState(() {
                    _adding = true;
                    final digits = _query.text.replaceAll(RegExp(r'\D'), '');
                    if (digits.length >= 10) {
                      _mobile.text = digits;
                    } else if (_query.text.trim().isNotEmpty && digits.isEmpty) {
                      _name.text = _query.text.trim();
                    }
                  }),
                  icon: const Icon(Icons.person_add_alt_1),
                  label: const Text('New'),
                ),
            ]),
          ),
          if (_error != null) Padding(padding: const EdgeInsets.symmetric(horizontal: 16), child: Text(_error!, style: TextStyle(color: theme.colorScheme.error))),
          Expanded(child: _adding ? _form() : _list()),
        ]),
      ),
    );
  }

  Widget _list() => Column(children: [
        Padding(
          padding: const EdgeInsets.symmetric(horizontal: 16),
          child: TextField(
            key: const Key('posCustomerSearch'),
            controller: _query,
            autofocus: true,
            // A plain keyboard: the phone pad has no letters, so names could not be typed.
            keyboardType: TextInputType.text,
            textCapitalization: TextCapitalization.words,
            onChanged: _run,
            decoration: InputDecoration(
              hintText: 'Mobile number or name',
              prefixIcon: const Icon(Icons.search),
              suffixIcon: _loading ? const Padding(padding: EdgeInsets.all(14), child: SizedBox.square(dimension: 18, child: CircularProgressIndicator(strokeWidth: 2))) : null,
            ),
          ),
        ),
        Expanded(
          child: ListView(children: [
            for (final c in _found)
              ListTile(
                key: Key('posCustomer-${c.id}'),
                leading: CircleAvatar(child: Text(initials(c.name))),
                title: Text(c.name),
                subtitle: Text(c.mobile.isEmpty ? 'No mobile' : c.mobile),
                trailing: c.points > 0 ? Chip(avatar: const Icon(Icons.stars, size: 16), label: Text(quantity(c.points))) : null,
                onTap: () => Navigator.pop(context, c),
              ),
            if (_found.isEmpty && !_loading)
              Padding(
                padding: const EdgeInsets.all(24),
                child: Column(children: [
                  const Text('No customer found.', textAlign: TextAlign.center),
                  const SizedBox(height: 8),
                  FilledButton.tonalIcon(onPressed: () => setState(() => _adding = true), icon: const Icon(Icons.person_add_alt_1), label: const Text('Add a new customer')),
                ]),
              ),
          ]),
        ),
      ]);

  Widget _form() => ListView(padding: const EdgeInsets.fromLTRB(16, 4, 16, 16), children: [
        TextField(
          key: const Key('posCustomerMobile'),
          controller: _mobile,
          keyboardType: TextInputType.phone,
          inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9+ ]'))],
          decoration: InputDecoration(labelText: 'Mobile', prefixIcon: const Icon(Icons.phone_android), errorText: _result?.error('mobile')),
        ),
        const SizedBox(height: 12),
        TextField(
          key: const Key('posCustomerName'),
          controller: _name,
          textCapitalization: TextCapitalization.words,
          decoration: InputDecoration(labelText: 'Name', prefixIcon: const Icon(Icons.person_outline), errorText: _result?.error('name')),
        ),
        const SizedBox(height: 12),
        TextField(
          controller: _email,
          keyboardType: TextInputType.emailAddress,
          decoration: const InputDecoration(labelText: 'E-mail (optional)', prefixIcon: Icon(Icons.alternate_email)),
        ),
        const SizedBox(height: 8),
        Text('Saved under Sundry Debtors. A mobile number belongs to one customer.', style: Theme.of(context).textTheme.bodySmall),
        const SizedBox(height: 16),
        FilledButton(key: const Key('posSaveCustomer'), onPressed: _saving ? null : _create, child: Text(_saving ? 'Saving...' : 'Save and choose')),
        TextButton(onPressed: () => setState(() => _adding = false), child: const Text('Back to search')),
      ]);
}

/// Why [payments] do not settle a bill of [net], or null: they must cover it (a walk-in sale in full, no Credit), only
/// cash may be more (the change), and a coupon needs its number.
String? paymentProblem(List<Payment> payments, double net, {required bool walkIn}) {
  double sum(bool Function(Payment) which) => fxRound(payments.where(which).fold<double>(0, (t, p) => t + p.amount));
  final cash = sum((p) => p.mode == PayMode.cash), credit = sum((p) => p.mode == PayMode.credit);
  final covered = fxRound(sum((p) => p.mode.received) + credit);
  final remaining = covered < net ? fxRound(net - covered) : 0.0, change = covered > net ? fxRound(covered - net) : 0.0;
  if (remaining > 0) {
    return walkIn ? '₹${money(remaining)} is still to pay: a walk-in sale must be paid in full.' : '₹${money(remaining)} is still to pay: add another payment, or Credit.';
  }
  if (change > 0 && credit > 0) return 'The payments are more than the bill: lower the Credit.';
  if (change > cash + .005) return 'Change can only be given back from cash. Lower the other payments.';
  if (payments.any((p) => p.mode == PayMode.coupon && p.amount > 0 && p.ref.trim().isEmpty)) return 'Enter the coupon number.';
  return null;
}

/// Saves the bill with its payments. Stock short with Inventory Settings' stock check on: the server asks, as the
/// desktop does ("Do you want to continue?"); yes saves it anyway (owners, admins and the Allow Negative Stock right are
/// asked, others refused). Null when the cashier says no (or the screen is gone).
Future<(RpcResult, PosResult?)?> savePosBill(BuildContext context, PosRepository repo, VoucherDraft bill, List<Payment> payments,
    {double redeemPoints = 0, bool suspend = false}) async {
  var (r, saved) = await repo.saveBill(bill, payments, redeemPoints: redeemPoints, suspend: suspend);
  if (r.confirm != null) {
    if (!context.mounted) return null;
    final go = await showDialog<bool>(
      context: context,
      builder: (c) => AlertDialog(
        key: const Key('posStockConfirm'),
        icon: const Icon(Icons.inventory_2_outlined, size: 32),
        title: const Text('Not enough stock'),
        content: Text(r.confirm!),
        actions: [
          TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('No')),
          FilledButton(key: const Key('posStockGo'), onPressed: () => Navigator.pop(c, true), child: const Text('Yes, sell')),
        ],
      ),
    );
    if (go != true || !context.mounted) return null;
    bill.confirmNegativeStock = true;
    try {
      (r, saved) = await repo.saveBill(bill, payments, redeemPoints: redeemPoints, suspend: suspend);
    } finally {
      bill.confirmNegativeStock = false;
    }
  }
  return context.mounted ? (r, saved) : null;
}

/// The cash notes offered on the payment sheet.
const cashNotes = [10, 20, 50, 100, 200, 500];

/// One line of the payment: a mode, its amount, its reference.
class _PayLine {
  _PayLine(this.mode, {double amount = 0}) : amount = TextEditingController(text: amount > 0 ? amount.toStringAsFixed(2) : '');

  PayMode mode;

  /// The cashier has typed or tapped notes into it (until then it holds the amount the sheet filled in).
  bool tendered = false;
  final TextEditingController amount;
  final TextEditingController ref = TextEditingController();

  double get value => double.tryParse(amount.text) ?? 0;

  void dispose() {
    amount.dispose();
    ref.dispose();
  }
}

IconData payIcon(PayMode m) => switch (m) {
      PayMode.cash => Icons.payments_outlined,
      PayMode.upi => Icons.qr_code_2,
      PayMode.card => Icons.credit_card,
      PayMode.other => Icons.account_balance_wallet_outlined,
      PayMode.coupon => Icons.local_activity_outlined,
      PayMode.credit => Icons.schedule,
    };

/// The bill with its points used ([on]) or not: what the payment sheet's Use points switch takes.
typedef PointsBill = ({VoucherDraft bill, double net, double redeem});

/// The customer's points, offered on the payment sheet: [balance] points worth [pointValue] each; [apply] gives the
/// bill with them used or not (and remembers the choice on the POS screen).
class PayPoints {
  const PayPoints({required this.balance, required this.pointValue, required this.apply});

  final double balance;
  final double pointValue;
  final PointsBill Function(bool on) apply;
}

/// Taking the money (split payment): any number of payment lines, a mode more than once (two UPI payments, two
/// people's cards...), each with its reference; Coupon (its number required) and Credit (left on the customer's
/// account, not for the walk-in customer, a warning over their credit limit). The lines must cover the bill; only cash
/// may be more (the change).
class PaymentSheet extends ConsumerStatefulWidget {
  const PaymentSheet(
      {super.key,
      required this.bill,
      required this.net,
      required this.settings,
      this.customerId,
      this.redeemPoints = 0,
      this.points,
      this.initial = const [],
      this.wasSuspended = false,
      this.editing = false});

  final VoucherDraft bill;
  final double net;
  final PosSettings settings;

  /// The chosen customer; null for the walk-in one (who pays in full: no Credit).
  final int? customerId;
  final double redeemPoints;

  /// The customer's points to use on this bill (a Use points switch on the sheet); null: none to offer.
  final PayPoints? points;

  /// An edited bill's payments, offered again when they still settle it.
  final List<Payment> initial;

  /// The bill being edited is suspended: Save approves it, Keep suspended keeps it so.
  final bool wasSuspended;

  /// A saved bill being edited: only then may it be suspended (a new sale is only saved).
  final bool editing;

  @override
  ConsumerState<PaymentSheet> createState() => _PaymentSheetState();
}

class _PaymentSheetState extends ConsumerState<PaymentSheet> with SingleFlight {
  late VoucherDraft _bill = widget.bill;
  late double _net = widget.net;
  late double _redeem = widget.redeemPoints;

  /// Use points switched on or off here: the bill, its total and the points change; a payment the cashier has not
  /// touched (one line, as the sheet filled it in) follows the new total, otherwise Still to pay / Balance shows it.
  void _usePoints(bool on) {
    final p = widget.points!;
    final before = _net;
    final next = p.apply(on);
    setState(() {
      _bill = next.bill;
      _net = next.net;
      _redeem = next.redeem;
      if (_lines.length == 1 && !_lines.first.tendered && (_lines.first.value - before).abs() < .005) {
        _lines.first.amount.text = _net > 0 ? _net.toStringAsFixed(2) : '';
      }
      _error = null;
    });
  }

  late final List<PayMode> _modes = [
    for (final m in PayMode.values)
      if (widget.settings.takes(m) && (m != PayMode.credit || widget.customerId != null)) m,
  ];
  late final List<_PayLine> _lines = _firstLines();

  /// The whole bill in the first mode; an edited bill's own payments when they still add up to it (else the whole
  /// bill in its first payment's mode).
  List<_PayLine> _firstLines() {
    final given = [for (final p in widget.initial) if (p.amount > 0) p];
    final old = [for (final p in given) if (_modes.contains(p.mode)) p];
    if (old.isNotEmpty) {
      final total = fxRound(old.fold<double>(0, (t, p) => t + p.amount));
      if ((total - _net).abs() < .005 && old.length == given.length) {
        return [for (final p in old) _PayLine(p.mode, amount: p.amount)..ref.text = p.ref];
      }
      return [_PayLine(old.first.mode, amount: _net)];
    }
    return [_PayLine(_modes.first, amount: _net)];
  }
  ({double outstanding, double limit})? _credit;
  bool _saving = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    final id = widget.customerId;
    if (id != null) {
      ref.read(posRepositoryProvider).customerCredit(id).then((c) {
        if (mounted) setState(() => _credit = c);
      }).catchError((_) {});
    }
  }

  @override
  void dispose() {
    for (final l in _lines) {
      l.dispose();
    }
    super.dispose();
  }

  double _sum(bool Function(_PayLine) which) => fxRound(_lines.where(which).fold<double>(0, (t, l) => t + l.value));
  double get _received => _sum((l) => l.mode.received);
  double get _creditTotal => _sum((l) => l.mode == PayMode.credit);
  double get _covered => fxRound(_received + _creditTotal);
  double get _remaining => _covered < _net ? fxRound(_net - _covered) : 0;
  double get _change => _covered > _net ? fxRound(_covered - _net) : 0;

  /// A note the customer hands over, into the (last) cash line.
  void _tender(double note) {
    var cash = _lines.where((l) => l.mode == PayMode.cash).lastOrNull;
    if (cash == null) {
      cash = _PayLine(PayMode.cash);
      _lines.add(cash);
    }
    cash.amount.text = ((cash.tendered ? cash.value : 0) + note).toStringAsFixed(2);
    cash.tendered = true;
  }

  /// What the other lines leave of the bill, into [line].
  void _fillRest(_PayLine line) {
    final others = fxRound(_lines.where((l) => l != line).fold<double>(0, (t, l) => t + l.value));
    final rest = fxRound(_net - others);
    setState(() => line.amount.text = rest > 0 ? rest.toStringAsFixed(2) : '');
  }

  /// A new line of [mode] with what is left to pay.
  void _add(PayMode mode) {
    final line = _PayLine(mode, amount: _remaining);
    setState(() => _lines.add(line));
  }

  /// Split evenly: the bill in [parts] equal lines of [mode]; the last takes the paise left over.
  void _splitEvenly(int parts, PayMode mode) {
    final each = (_net / parts * 100).floorToDouble() / 100;
    setState(() {
      for (final l in _lines) {
        l.dispose();
      }
      _lines
        ..clear()
        ..addAll([for (var i = 0; i < parts; i++) _PayLine(mode, amount: i == parts - 1 ? fxRound(_net - each * (parts - 1)) : each)]);
    });
  }

  Future<void> _askSplit() async {
    var parts = 2;
    var mode = _modes.first;
    final ok = await showDialog<bool>(
      context: context,
      builder: (c) => StatefulBuilder(
        builder: (c, set) => AlertDialog(
          title: const Text('Split evenly'),
          content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            Row(children: [
              IconButton.filledTonal(onPressed: parts > 2 ? () => set(() => parts--) : null, icon: const Icon(Icons.remove)),
              Expanded(
                child: Text('$parts parts of ₹${money(_net / parts)}', key: const Key('splitParts'), textAlign: TextAlign.center,
                    style: Theme.of(c).textTheme.titleMedium),
              ),
              IconButton.filledTonal(onPressed: parts < 10 ? () => set(() => parts++) : null, icon: const Icon(Icons.add)),
            ]),
            const SizedBox(height: 12),
            Wrap(spacing: 6, runSpacing: 6, children: [
              for (final m in _modes.where((m) => m != PayMode.credit))
                ChoiceChip(avatar: Icon(payIcon(m), size: 16), label: Text(m.label), selected: mode == m, onSelected: (_) => set(() => mode = m)),
            ]),
            const SizedBox(height: 8),
            Text('Change the mode of each part afterwards if needed.', style: Theme.of(c).textTheme.bodySmall),
          ]),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(key: const Key('splitDo'), onPressed: () => Navigator.pop(c, true), child: const Text('Split')),
          ],
        ),
      ),
    );
    if (ok == true) _splitEvenly(parts, mode);
  }

  /// Saves the sale; [print]: Save & Print; [suspend]: saved suspended (no points, out of the accounts).
  Future<void> _complete({bool print = false, bool suspend = false}) => singleFlight('_complete', () async {
      setState(() => _error = null);
      final payments = [for (final l in _lines) if (l.value > 0) Payment(l.mode, amount: l.value, ref: l.ref.text)];
      final problem = paymentProblem(payments, _net, walkIn: widget.customerId == null);
      if (problem != null) {
        setState(() => _error = problem);
        return;
      }
      final c = _credit;
      if (_creditTotal > 0 && c != null && c.limit > 0 && c.outstanding + _creditTotal > c.limit + .005) {
        final go = await showDialog<bool>(
          context: context,
          builder: (d) => AlertDialog(
            key: const Key('overLimit'),
            icon: const Icon(Icons.warning_amber_rounded, size: 32),
            title: const Text('Over the credit limit'),
            content: Text('Outstanding ₹${money(c.outstanding)} + this credit ₹${money(_creditTotal)} = ₹${money(c.outstanding + _creditTotal)}, '
                'over the limit of ₹${money(c.limit)} by ₹${money(c.outstanding + _creditTotal - c.limit)}.'),
            actions: [
              TextButton(onPressed: () => Navigator.pop(d, false), child: const Text('Back')),
              FilledButton(key: const Key('overLimitGo'), onPressed: () => Navigator.pop(d, true), child: const Text('Give credit anyway')),
            ],
          ),
        );
        if (go != true || !mounted) return;
      }
      setState(() => _saving = true);
      try {
        final answer = await savePosBill(context, ref.read(posRepositoryProvider), _bill, payments,
            redeemPoints: _redeem, suspend: suspend);
        if (answer == null || !mounted) return;
        final (r, saved) = answer;
        if (saved != null) {
          Navigator.pop(context, (saved, print));
        } else {
          setState(() => _error = r.summary);
        }
      } catch (e) {
        if (mounted) setState(() => _error = errorMessage(e));
      } finally {
        if (mounted) setState(() => _saving = false);
      }
  });

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    final c = _credit;
    return Padding(
      padding: EdgeInsets.only(bottom: MediaQuery.of(context).viewInsets.bottom),
      child: SingleChildScrollView(
        padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            Expanded(child: Text('Payment', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700))),
            Text('₹${money(_net)}', key: const Key('payNet'), style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w800)),
          ]),
          if (widget.points case final p?)
            SwitchListTile(
              key: const Key('payUsePoints'),
              dense: true,
              contentPadding: EdgeInsets.zero,
              secondary: const Icon(Icons.loyalty_outlined),
              value: _redeem > 0,
              onChanged: _saving ? null : _usePoints,
              title: Text('Use points (${quantity(p.balance)} = ₹${money(p.balance * p.pointValue)})'),
              subtitle: _redeem > 0 ? Text('${quantity(_redeem)} points, −₹${money(fxRound(_redeem * p.pointValue))} on this bill') : null,
            ),
          const SizedBox(height: 10),
          for (final (i, l) in _lines.indexed) _lineRow(context, i, l),
          Wrap(spacing: 8, runSpacing: 4, children: [
            PopupMenuButton<PayMode>(
              key: const Key('payAdd'),
              tooltip: 'Add a payment',
              onSelected: _add,
              itemBuilder: (_) => [
                for (final m in _modes) PopupMenuItem(key: Key('payAdd-${m.key}'), value: m, child: ListTile(leading: Icon(payIcon(m)), title: Text(m.label))),
              ],
              child: const Chip(avatar: Icon(Icons.add, size: 18), label: Text('Add payment')),
            ),
            ActionChip(key: const Key('paySplit'), avatar: const Icon(Icons.call_split, size: 18), label: const Text('Split evenly'), onPressed: _askSplit),
          ]),
          // The notes the customer hands over: the first replaces the amount filled in, the next ones add to it
          // (bill 320, ₹500 given: 180 to give back; ₹500 + ₹20: 200). Any other amount is typed in the cash line.
          if (_modes.contains(PayMode.cash))
            Padding(
              padding: const EdgeInsets.only(top: 4),
              child: Wrap(spacing: 6, runSpacing: 4, crossAxisAlignment: WrapCrossAlignment.center, children: [
                Text('Cash given:', style: Theme.of(context).textTheme.labelMedium),
                for (final note in cashNotes)
                  ActionChip(
                    key: Key('note-$note'),
                    label: Text('₹$note'),
                    visualDensity: VisualDensity.compact,
                    onPressed: () => setState(() => _tender(note.toDouble())),
                  ),
              ]),
            ),
          if (_creditTotal > 0 && c != null)
            Padding(
              padding: const EdgeInsets.only(top: 8),
              child: Text(
                'Outstanding ₹${money(c.outstanding)}${c.limit > 0 ? ' · credit limit ₹${money(c.limit)}' : ' · no credit limit'}'
                '${c.limit > 0 && c.outstanding + _creditTotal > c.limit ? ' · over the limit after this' : ''}',
                key: const Key('creditInfo'),
                style: theme.textTheme.bodySmall?.copyWith(color: c.limit > 0 && c.outstanding + _creditTotal > c.limit ? scheme.error : null),
              ),
            ),
          const SizedBox(height: 12),
          Container(
            padding: const EdgeInsets.all(14),
            decoration: BoxDecoration(color: scheme.surfaceContainerHighest, borderRadius: BorderRadius.circular(16)),
            child: Column(children: [
              _total(context, 'Paid', '₹${money(_received)}'),
              if (_creditTotal > 0) _total(context, 'On credit (customer\'s due)', '₹${money(_creditTotal)}'),
              if (_remaining > 0) _total(context, 'Still to pay', '₹${money(_remaining)}', key: const Key('payRemaining'), color: scheme.error, big: true),
              if (_change > 0) _total(context, 'Balance to give back', '₹${money(_change)}', key: const Key('payChange'), color: const Color(0xFF16A34A), big: true),
              if (_redeem > 0) _total(context, 'Points used', quantity(_redeem)),
            ]),
          ),
          if (_error != null) Padding(padding: const EdgeInsets.only(top: 10), child: Text(_error!, key: const Key('payError'), style: TextStyle(color: scheme.error))),
          const SizedBox(height: 14),
          SaleButtons(
            saveAndPrint: _saving ? null : () => _complete(print: true),
            save: _saving ? null : _complete,
            back: _saving ? null : () => Navigator.pop(context),
            saveLabel: _saving ? 'Saving...' : (widget.wasSuspended ? 'Approve' : 'Save'),
            saveAndPrintLabel: widget.wasSuspended ? 'Approve & Print' : 'Save & Print',
            keys: const (print: Key('paySavePrint'), save: Key('payComplete'), back: Key('payBack')),
          ),
          // Suspend, on an edited bill (the POS Suspend right): kept out of the accounts, no points, until approved in
          // POS Bills.
          if (widget.editing && (accessOf(ref).can('Pos', 'suspend') || widget.wasSuspended)) ...[
            const SizedBox(height: 6),
            TextButton.icon(
              key: const Key('paySuspend'),
              onPressed: _saving || _redeem > 0 ? null : () => _complete(suspend: true),
              icon: const Icon(Icons.pause_circle_outline),
              label: Text(widget.wasSuspended ? 'Keep suspended' : 'Suspend bill'),
            ),
            Text(
              _redeem > 0
                  ? 'A bill using points cannot be suspended: turn off Use points to suspend it.'
                  : 'A suspended bill stays out of the accounts and earns no points until it is approved in POS Bills.',
              textAlign: TextAlign.center,
              style: theme.textTheme.bodySmall?.copyWith(color: scheme.onSurfaceVariant),
            ),
          ],
        ]),
      ),
    );
  }

  Widget _lineRow(BuildContext context, int i, _PayLine l) {
    final needsRef = l.mode != PayMode.cash && l.mode != PayMode.credit;
    return Card(
      margin: const EdgeInsets.only(bottom: 8),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(8, 8, 4, 8),
        child: Column(children: [
          Row(children: [
            PopupMenuButton<PayMode>(
              key: Key('pay-mode-$i'),
              tooltip: 'Change the mode',
              onSelected: (m) => setState(() => l.mode = m),
              itemBuilder: (_) => [for (final m in _modes) PopupMenuItem(value: m, child: ListTile(leading: Icon(payIcon(m)), title: Text(m.label)))],
              child: Chip(avatar: Icon(payIcon(l.mode), size: 18), label: SizedBox(width: 56, child: Text(l.mode.label))),
            ),
            const SizedBox(width: 8),
            Expanded(
              child: TextField(
                key: Key('pay-line-$i'),
                controller: l.amount,
                keyboardType: const TextInputType.numberWithOptions(decimal: true),
                inputFormatters: [FilteringTextInputFormatter.allow(RegExp(r'[0-9.]'))],
                onChanged: (_) => setState(() => l.tendered = true),
                decoration: InputDecoration(
                  prefixText: '₹ ',
                  hintText: '0.00',
                  isDense: true,
                  labelText: l.mode == PayMode.cash ? 'Cash given' : null,
                ),
              ),
            ),
            IconButton(tooltip: 'The rest of the bill', icon: const Icon(Icons.keyboard_double_arrow_left), onPressed: () => _fillRest(l)),
            if (_lines.length > 1)
              IconButton(
                tooltip: 'Remove',
                icon: const Icon(Icons.close),
                onPressed: () => setState(() {
                  _lines.remove(l);
                  l.dispose();
                }),
              ),
          ]),
          if (needsRef)
            Padding(
              padding: const EdgeInsets.only(left: 8, right: 8, top: 6),
              child: TextField(
                key: Key('pay-ref-$i'),
                controller: l.ref,
                decoration: InputDecoration(labelText: l.mode == PayMode.coupon ? 'Coupon number' : '${l.mode.label} reference (optional)', isDense: true),
              ),
            ),
        ]),
      ),
    );
  }

  Widget _total(BuildContext context, String label, String value, {Key? key, Color? color, bool big = false}) {
    final theme = Theme.of(context);
    final style = (big ? theme.textTheme.titleMedium : theme.textTheme.bodyMedium)?.copyWith(fontWeight: FontWeight.w700, color: color);
    return Padding(
      key: key,
      padding: const EdgeInsets.symmetric(vertical: 2),
      child: Row(children: [Expanded(child: Text(label, style: style)), Text(value, style: style)]),
    );
  }
}

/// Save & Print (the big one, full width), then Back and Save side by side: on the payment sheet and the voice
/// "Save the sale?".
class SaleButtons extends StatelessWidget {
  const SaleButtons({
    super.key,
    required this.saveAndPrint,
    required this.save,
    required this.back,
    this.saveLabel = 'Save',
    this.saveAndPrintLabel = 'Save & Print',
    this.backLabel = 'Back',
    required this.keys,
  });

  final VoidCallback? saveAndPrint, save, back;
  final String saveLabel, saveAndPrintLabel, backLabel;
  final ({Key print, Key save, Key back}) keys;

  @override
  Widget build(BuildContext context) => Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        FilledButton.icon(
          key: keys.print,
          style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(52)),
          onPressed: saveAndPrint,
          icon: const Icon(Icons.print_outlined),
          label: Text(saveAndPrintLabel, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w700)),
        ),
        const SizedBox(height: 8),
        Row(children: [
          Expanded(
            child: OutlinedButton(key: keys.back, style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(48)), onPressed: back, child: Text(backLabel)),
          ),
          const SizedBox(width: 10),
          Expanded(
            child: FilledButton.tonal(
              key: keys.save,
              style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(48)),
              onPressed: save,
              child: Text(saveLabel),
            ),
          ),
        ]),
      ]);
}

/// The sale is saved: the bill no, the change to give, the points; print it or start the next sale. [print]: Save &
/// Print, so it goes to the printer (as Voice sales › Save & Print says). [voice]: made by voice, so the change is said
/// and "next" / "print" are listened for. In Tamil with POS Settings › Tamil replies (voice sales on), tapped sales too.
class SaleDone extends ConsumerStatefulWidget {
  const SaleDone({super.key, required this.result, this.customer, this.voice = false, this.print = false});

  final PosResult result;
  final String? customer;
  final bool voice, print;

  @override
  ConsumerState<SaleDone> createState() => _SaleDoneState();
}

class _SaleDoneState extends ConsumerState<SaleDone> {
  late final VoiceEngine _engine = ref.read(voiceEngineProvider);

  @override
  void initState() {
    super.initState();
    _engine;
    if (widget.voice) {
      WidgetsBinding.instance.addPostFrameCallback((_) => _byVoice());
    } else if (widget.print) {
      WidgetsBinding.instance.addPostFrameCallback((_) => _print());
    }
  }

  @override
  void dispose() {
    if (widget.voice) {
      _engine.stop();
      _engine.silence();
    }
    super.dispose();
  }

  Future<void> _print() => printPosBillNow(context, ref, widget.result.id);

  Future<void> _byVoice() async {
    final settings = ref.read(voiceSettingsProvider);
    final r = widget.result, t = VoiceTalk(settings.tamilReplies);
    final said = t.saleDone(r);
    // The change is said while the bill goes to the printer.
    await Future.wait([
      if (settings.speak) _engine.speak(t.speakable(said), language: settings.ttsLanguage),
      if (widget.print) _print(),
    ]);
    // "next" (or "print" again), listened for through silence for up to a minute; then the buttons.
    final until = DateTime.now().add(const Duration(minutes: 1));
    var prompt = t.nextOrPrint;
    while (mounted && DateTime.now().isBefore(until)) {
      final said = await askByVoice(ref, prompt);
      if (!mounted) return;
      prompt = '';
      final next = firstOf(said, (c) => c is PrintBill || c is SaveAndPrint || c is Yes || c is No || c is ClearBill || c is StopListening);
      if (next is PrintBill || next is SaveAndPrint) {
        await _print();
      } else if (next != null) {
        Navigator.pop(context);
        return;
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final result = widget.result, customer = widget.customer;
    final theme = Theme.of(context);
    final voice = ref.watch(voiceSettingsProvider), t = VoiceTalk(voice.enabled && voice.tamilReplies);
    return AlertDialog(
      key: const Key('saleDone'),
      icon: const Icon(Icons.check_circle, color: Color(0xFF16A34A), size: 48),
      title: Text(result.suspended ? '${result.number} suspended' : t.saleComplete(result.number)),
      content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        Text('₹${money(result.net)}', textAlign: TextAlign.center, style: theme.textTheme.headlineMedium?.copyWith(fontWeight: FontWeight.w800)),
        if (result.change > 0)
          Padding(
            padding: const EdgeInsets.only(top: 8),
            child: Text(t.giveBackShown(result.change), textAlign: TextAlign.center,
                style: (widget.voice ? theme.textTheme.headlineSmall : theme.textTheme.titleMedium)
                    ?.copyWith(color: const Color(0xFF16A34A), fontWeight: FontWeight.w700)),
          ),
        if (result.credit > 0) Text(t.onCredit(result.credit, customer), textAlign: TextAlign.center),
        if (result.suspended)
          Padding(
            padding: const EdgeInsets.only(top: 8),
            child: Text('Out of the accounts, no points, until it is approved in POS Bills.', textAlign: TextAlign.center, style: theme.textTheme.bodySmall),
          ),
        if (!result.suspended && (result.earned > 0 || result.points != null))
          Padding(
            padding: const EdgeInsets.only(top: 8),
            child: Text(t.points(result.earned, result.points), textAlign: TextAlign.center),
          ),
      ]),
      actions: [
        IconButton(
          key: const Key('posDoneShare'),
          tooltip: t.share,
          onPressed: () => printPosBill(context, ref, widget.result.id, share: true),
          icon: const Icon(Icons.share_outlined),
        ),
        TextButton.icon(
          onPressed: _print,
          icon: const Icon(Icons.print_outlined),
          label: Text(t.print),
        ),
        FilledButton(key: const Key('newSale'), onPressed: () => Navigator.pop(context), child: Text(t.newSale)),
      ],
    );
  }
}
