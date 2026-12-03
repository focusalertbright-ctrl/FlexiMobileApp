import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/l10n/app_language.dart';
import '../../../core/format.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/discard_guard.dart';
import '../../../core/widgets/search_list.dart';
import '../../company/application/company_providers.dart';
import '../../masters/application/master_providers.dart';
import '../../masters/data/master_repositories.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/account_screens.dart';
import '../../masters/presentation/master_search.dart';
import '../../sales_orders/sales_order_screens.dart';
import '../../sales_orders/sales_orders.dart';
import '../../security/rights.dart';
import '../application/voucher_providers.dart';
import '../data/voucher_repository.dart';
import '../domain/voucher_calculator.dart';
import '../domain/voucher_draft.dart';
import '../domain/voucher_settings.dart';
import '../domain/voucher_types.dart';
import 'line_editor.dart';
import 'numbering_sheet.dart';
import '../../mail/voucher_mail.dart';
import 'voucher_actions.dart';

/// Enter or edit a voucher. The totals follow the typing (the app's calculator); the server checks, recalculates and
/// writes on save, and its messages appear on the fields they concern.
class VoucherFormScreen extends ConsumerStatefulWidget {
  const VoucherFormScreen({super.key, required this.type, this.id = 0, this.fromOrder = 0});

  final VoucherType type;
  final int id;

  /// A new Sales Invoice made from this Sales Order: its customer and every line it still has pending.
  final int fromOrder;

  @override
  ConsumerState<VoucherFormScreen> createState() => _VoucherFormScreenState();
}

class _Loaded {
  _Loaded(this.draft, this.settings, this.taxes, this.companyState, this.nextNumber, this.status, this.currencies, this.paymentTerms)
      : initial = jsonEncode(draft.toJson());

  final VoucherDraft draft;

  /// The draft as it was loaded (new: as it opened): Back asks before leaving when it has changed since.
  final String initial;

  bool get changed => jsonEncode(draft.toJson()) != initial;
  final VoucherSettings settings;
  final Map<int, TaxRates> taxes;
  final int companyState;

  /// Changes when the numbering is set from the form.
  String? nextNumber;

  /// A new Sales Invoice while none is saved yet in the year: the hint that its number may be set as wanted.
  bool numberingHint = false;
  final int status;
  final List<VoucherCurrency> currencies;
  final List<PaymentTermOption> paymentTerms;
}

class _VoucherFormScreenState extends ConsumerState<VoucherFormScreen> {
  late final Future<_Loaded> _loading = _load();
  RpcResult? _result;
  bool _busy = false;

  /// Bumped when the Customer Order No is filled in from a Sales Order, so its box shows it.
  int _orderFill = 0;

  /// Saved: the form only waits for the print question, nothing left to discard.
  bool _saved = false;

  /// Payment term id -> credit days.
  Map<int, int> _termDays = const {};

  VoucherType get type => widget.type;

  /// No voucher of the type saved yet in the year (false when that cannot be told).
  Future<bool> _noEntriesYet(VoucherRepository repo) async {
    try {
      return await repo.noEntriesYet(type);
    } catch (_) {
      return false;
    }
  }

  Future<_Loaded> _load() async {
    final repo = ref.read(voucherRepositoryProvider);
    // Independent of one another, so asked for together rather than one round trip after another.
    final terms = type.hasDueDate ? repo.paymentTerms() : Future.value(const <PaymentTermOption>[]);
    final stored = widget.id == 0 ? Future<StoredVoucher?>.value() : repo.load(type, widget.id);
    final (settings, taxes, companyState, currencies) = await (
      ref.read(voucherSettingsProvider(type).future),
      ref.read(taxesProvider.future),
      ref.read(companyStateProvider.future),
      repo.currencies(),
    ).wait;
    final draft = VoucherDraft(type: type)..currencyId = currencies.isEmpty ? await repo.defaultCurrency() : currencies.first.id;
    var status = 0;
    String? next;
    var hint = false;
    if (widget.id == 0) {
      // Update Stock starts as the Transaction Settings say (fupdatestockdef; an Estimation's is off); stock-only
      // vouchers always move stock.
      draft.updateStock = type.stockOnly || type.kind != VoucherKind.inventory || settings.value('fupdatestockdef') != '0';
      // Sales Invoice: none saved yet in the year, the form says the number may be set as wanted (a failed check
      // leaves the hint out).
      (next, hint) = await (
        repo.nextNumber(type),
        type == VoucherTypes.salesInvoice ? _noEntriesYet(repo) : Future.value(false),
      ).wait;
      // A single choice is picked straight away (a one-account sales A/c, the only cash account, ...).
      if (!type.stockOnly) {
        final accounts = await repo.choices(type, 'account', '');
        if (accounts.length == 1) draft.account = accounts.single;
        // A Sales Invoice starts on GST Sales.
        if (type == VoucherTypes.salesInvoice || type.hidesAccount) draft.account ??= accounts.where((a) => a.name.trim().toLowerCase() == 'gst sales').firstOrNull;
        // Else the only account that is not SEZ / Exempted (the purchase account beside Exempted Purchase).
        final regular = accounts.where((a) => !isExemptAccount(a)).toList();
        if (regular.length == 1) draft.account ??= regular.single;
        // Estimation / Delivery Note hide the box (and Transaction Settings may hide it, or move it to each line): the
        // first regular sales account when none of the above.
        if (type.hidesAccount || settings.accountMode != AccountMode.header) draft.account ??= regular.firstOrNull ?? accounts.firstOrNull;
      }
      if (type.kind == VoucherKind.journal) draft.journalLines.addAll([DraftJournalLine(), if (!type.singleAccount) DraftJournalLine()]);
      if (widget.fromOrder > 0) await _fillFromOrder(draft, widget.fromOrder);
    } else {
      final voucher = await stored;
      if (voucher == null) throw StateError('${type.title} not found. It may have been deleted.');
      status = voucher.status;
      await _fill(draft, voucher.input);
      final adjusted = {
        for (final a in (voucher.input['adjustments'] as List? ?? const []).cast<Map>()) (a['billNo'] as num).toInt(): (a['amount'] as num).toDouble(),
      };
      if (_billWise(settings)) await _loadBills(draft, adjusted: adjusted);
    }
    final paymentTerms = await terms;
    _termDays = {for (final t in paymentTerms) t.id: t.creditDays};
    return _Loaded(draft, settings, taxes, companyState, next, status, currencies, paymentTerms)..numberingHint = hint;
  }

  /// The stored voucher into the draft, with the names of its party, account and products.
  Future<void> _fill(VoucherDraft d, Map<String, dynamic> i) async {
    final customers = ref.read(customerRepositoryProvider);
    final products = ref.read(productRepositoryProvider);
    Future<MasterOption?> account(Object? id) async {
      final n = (id as num?)?.toInt() ?? 0;
      if (n == 0) return null;
      return await customers.option(n) ?? MasterOption(id: n, name: '#$n');
    }

    d
      ..id = (i['id'] as num).toInt()
      ..number = '${i['number'] ?? ''}'
      ..date = DateTime.parse('${i['date']}')
      ..dueDate = DateTime.parse('${i['dueDate'] ?? i['date']}')
      ..placeOfSupplyId = (i['placeOfSupplyId'] as num?)?.toInt() ?? 0
      ..paymentTermsId = (i['paymentTermsId'] as num?)?.toInt() ?? 0
      ..currencyId = (i['currencyId'] as num?)?.toInt() ?? d.currencyId
      ..updateStock = i['updateStock'] != false
      ..roundOff = (i['roundOff'] as num?)?.toDouble() ?? 0
      ..orderNo = '${i['customerOrderNo'] ?? ''}'
      ..orderDate = '${i['customerOrderNo'] ?? ''}'.trim().isEmpty ? null : DateTime.tryParse('${i['customerOrderDate'] ?? ''}')
      ..amount = (i['amount'] as num?)?.toDouble() ?? 0
      ..remainderOnAccount = i['remainderOnAccount'] != false;
    final lines = (i['lines'] as List? ?? const []).cast<Map>();
    final journal = type.kind == VoucherKind.journal;
    // Each product line's own account (Transaction Settings may choose it on each line), each name asked once.
    final lineAccountIds = journal ? const <int>{} : {for (final l in lines) (l['accountId'] as num?)?.toInt() ?? 0}..remove(0);
    final (party, acc, journalAccounts, lineProducts, lineAccounts) = await (
      account(i['partyId']),
      account(i['accountId']),
      journal ? Future.wait([for (final l in lines) account(l['partyId'])]) : Future.value(const <MasterOption?>[]),
      journal ? Future.value(const <int, ProductForLine>{}) : products.forLines([for (final l in lines) (l['productId'] as num).toInt()]),
      Future.wait([for (final id in lineAccountIds) account(id)]),
    ).wait;
    final lineAccountOf = {for (final a in lineAccounts.nonNulls) a.id: a};
    // The desktop kept the day of entry as a purchase bill's supplier bill date: one after the bill's date is unknown.
    if (type.supplierBillDate && d.orderDate != null && d.orderDate!.isAfter(d.date)) d.orderDate = null;
    d.party = party;
    d.partyState = d.party?.tag ?? 0;
    d.account = acc;
    (i['custom'] as Map? ?? const {}).forEach((k, v) => d.custom[int.parse('$k')] = '$v');
    (i['footer'] as Map? ?? const {}).forEach((k, v) => d.footer[int.parse('$k')] = '$v');
    for (final (n, l) in lines.indexed) {
      if (journal) {
        d.journalLines.add(DraftJournalLine(account: journalAccounts[n], debit: (l['debit'] as num?)?.toDouble() ?? 0,
            credit: (l['credit'] as num?)?.toDouble() ?? 0, billNo: '${(l['extras'] as Map?)?['fextra1'] ?? ''}'.trim()));
        continue;
      }
      final product = lineProducts[(l['productId'] as num).toInt()];
      if (product == null) continue;
      final unitId = (l['unitId'] as num?)?.toInt() ?? 0;
      d.lines.add(DraftLine(
        product: MasterOption(id: product.id, name: product.name),
        unit: product.units.where((u) => u.id == unitId).firstOrNull ?? product.units.firstOrNull,
        quantity: (l['quantity'] as num?)?.toDouble() ?? 0,
        rate: (l['rate'] as num?)?.toDouble() ?? 0,
        taxId: (l['taxId'] as num?)?.toInt() ?? 0,
        description: '${l['description'] ?? ''}',
        account: lineAccountOf[(l['accountId'] as num?)?.toInt() ?? 0],
        entries: {for (final e in (l['entries'] as Map? ?? const {}).entries) '${e.key}': (e.value as num).toDouble()},
      )
        ..link = (l['link'] as num?)?.toInt() ?? 0
        ..linkOrder = '${l['linkOrder'] ?? ''}'.trim());
    }
  }

  /// A new invoice from a Sales Order: its customer and the lines it still has pending.
  Future<void> _fillFromOrder(VoucherDraft d, int orderId) async {
    final pending = await ref.read(salesOrderRepositoryProvider).pending(orderId: orderId);
    if (pending.isEmpty) return;
    final (party, lines) = await (
      ref.read(customerRepositoryProvider).option(pending.first.partyId),
      linesFromOrders(ref.read(productRepositoryProvider), pending),
    ).wait;
    d.party = party;
    d.partyState = party?.tag ?? 0;
    d.lines.addAll(lines);
    _takeCustomerOrder(d, pending);
  }

  /// The order's Customer Order No and Date into the invoice's own boxes (unless already typed in).
  void _takeCustomerOrder(VoucherDraft d, Iterable<PendingOrderLine> from) {
    final (no, date) = customerOrderOf(from);
    if (no.isEmpty || d.orderNo.trim().isNotEmpty) return;
    d
      ..orderNo = no
      ..orderDate = date;
    _orderFill++;
  }

  /// Sales Invoice: lines from the Sales Orders still pending (the customer's, with Customer Only), each with how much
  /// to take.
  Future<void> _fromOrders(_Loaded x, VoucherDraft d) async {
    final sc = await ref.read(supplyChainProvider.future);
    if (!mounted) return;
    if (sc.customerOnly && d.party == null) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Select the ${type.partyLabel.toLowerCase()} first: their Sales Orders are listed.')));
      return;
    }
    final taken = {for (final l in d.lines) if (l.link > 0) l.link};
    final picked = await showPendingOrderPicker(context,
        partyId: sc.customerOnly ? d.party!.id : 0, excludeId: d.id, skip: taken, title: sc.customerOnly ? d.party!.name : 'All customers');
    if (picked == null || picked.isEmpty || !mounted) return;
    final lines = await linesFromOrders(ref.read(productRepositoryProvider), picked.keys.toList(), quantities: {for (final e in picked.entries) e.key.link: e.value});
    if (!mounted) return;
    if (d.party == null && picked.isNotEmpty) {
      await _pickParty(d, await ref.read(customerRepositoryProvider).option(picked.keys.first.partyId));
    }
    setState(() {
      // A form opened empty has one blank line to start with: the order's lines take its place.
      d.lines.removeWhere((l) => l.product == null);
      d.lines.addAll(lines);
      _takeCustomerOrder(d, picked.keys);
    });
  }

  /// Does this voucher adjust bills (save_voucher's bill_wise)? Receipts and payments always; journals on their first
  /// line's customer / supplier; invoices and returns when they post to accounts (fupdatefinance "1"). The server
  /// also needs a customer / supplier party; it ignores the adjustments otherwise.
  bool _billWise(VoucherSettings s) => switch (type.kind) {
        VoucherKind.cashBank => true,
        // An opening balance adjusts nothing: its customer / supplier balance is a new reference.
        VoucherKind.journal => !type.singleAccount,
        _ => !type.stockOnly && !type.financeOff && s.value('fupdatefinance') == '1',
      };

  /// The open bills of the party, or of a journal's first line on its side, with [adjusted] amounts (a stored voucher's).
  Future<void> _loadBills(VoucherDraft d, {Map<int, double> adjusted = const {}}) async {
    final journal = type.kind == VoucherKind.journal;
    final first = d.journalLines.firstOrNull;
    final partyId = journal ? first?.account?.id ?? 0 : d.party?.id ?? 0;
    final side = journal && first != null ? (first.credit - first.debit).sign.toInt() : 0;
    d
      ..billPartyId = partyId
      ..billSide = side
      ..adjustments.clear();
    if (partyId == 0 || (journal && side == 0)) return;
    final bills = await ref.read(voucherRepositoryProvider).openBills(type, partyId, voucherId: d.id, side: journal ? side : null);
    // Another party or side was chosen meanwhile.
    if (d.billPartyId != partyId || d.billSide != side) return;
    for (final b in bills) {
      b.amount = adjusted[b.billNo] ?? 0;
    }
    d.adjustments.addAll(bills);
  }

  /// A journal's first line changed: its bills follow its account and side.
  Future<void> _journalBills(VoucherDraft d) async {
    if (type.singleAccount) return;
    final first = d.journalLines.firstOrNull;
    final side = first == null ? 0 : (first.credit - first.debit).sign.toInt();
    if ((first?.account?.id ?? 0) == d.billPartyId && side == d.billSide) return;
    await _loadBills(d);
    if (mounted) setState(() {});
  }

  Future<void> _pickParty(VoucherDraft d, MasterOption? p) async {
    setState(() {
      d.party = p;
      d.partyState = p?.tag ?? 0;
      d.adjustments.clear();
    });
    final settings = ref.read(voucherSettingsProvider(type)).value;
    if (settings != null && _billWise(settings)) {
      await _loadBills(d);
      if (mounted) setState(() {});
    }
    // The account's own payment terms (frm_salinv: Loadpaymentterms), which then set the due date.
    if (p != null && type.hasDueDate) {
      final terms = await ref.read(voucherRepositoryProvider).partyPaymentTerms(p.id);
      if (mounted && terms != 0 && _termDays.containsKey(terms)) setState(() => _setTerms(d, terms));
    }
  }

  /// The party box's "New account": the Account Master form, as a supplier for a Purchase Bill or Debit Note, an expense
  /// under Indirect Expenses for Petty Cash, else a customer; the saved account is picked as the box lists it (its
  /// state decides CGST + SGST or IGST), or not at all when this voucher's party box does not list its account type.
  Future<MasterOption?> _newAccount(BuildContext context) async {
    final saved = await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => AccountFormScreen(id: 0, supplier: type.partyIsSupplier, expense: type == VoucherTypes.pettyCash)));
    if (saved == null) return null;
    final listed = (await ref.read(voucherRepositoryProvider).choices(type, 'party', saved.name)).where((o) => o.id == saved.id).firstOrNull;
    if (listed == null && context.mounted) {
      ScaffoldMessenger.of(context)
          .showSnackBar(SnackBar(content: Text('${saved.name} is saved, but its account type is not listed for ${type.title}.')));
    }
    return listed;
  }

  /// The account; moving onto a SEZ / Exempted account gives every line the Exempted tax, moving off it gives each
  /// line its product's tax again.
  Future<void> _pickAccount(_Loaded x, VoucherDraft d, MasterOption? a) async {
    final was = isExemptAccount(d.account), now = isExemptAccount(a);
    setState(() => d.account = a);
    if (was == now || d.lines.isEmpty) return;
    final exempt = exemptTaxId(x.taxes);
    if (now) {
      if (exempt != null) {
        setState(() {
          for (final l in d.lines) {
            l.taxId = exempt;
          }
        });
      }
      return;
    }
    final products = await ref.read(productRepositoryProvider).forLines([for (final l in d.lines) ?l.product?.id]);
    if (!mounted) return;
    setState(() {
      for (final l in d.lines) {
        l.taxId = products[l.product?.id]?.taxId ?? l.taxId;
      }
    });
  }

  void _setTerms(VoucherDraft d, int terms) {
    d.paymentTermsId = terms;
    d.applyCreditDays(_termDays[terms] ?? 0);
  }

  Future<void> _save(VoucherDraft d, {bool suspend = false}) async {
    if (_busy) return; // a second tap while it runs
    FocusScope.of(context).unfocus();
    if (type.supplierBillDate && d.orderDate != null && d.orderDate!.isAfter(d.date)) {
      const r = RpcResult(ok: false, errors: {'customerOrderDate': 'The supplier bill date cannot be after the bill date'});
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('The supplier bill date cannot be after the bill date')));
      return;
    }
    if (type.orderNoRequired && d.orderNo.trim().isEmpty) {
      const r = RpcResult(ok: false, errors: {'customerOrderNo': 'Enter Bill No'});
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Enter the ${type.orderNoLabel}')));
      return;
    }
    setState(() => _busy = true);
    try {
      var r = await ref.read(voucherRepositoryProvider).save(d, suspend: suspend);
      if (r.confirm != null && mounted) {
        // A stock shortage: the desktop's "Do you want to continue?".
        final go = await showDialog<bool>(
          context: context,
          builder: (c) => AlertDialog(
            title: const Text('Not enough stock'),
            content: Text(r.confirm!),
            actions: [TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('No')), FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Yes'))],
          ),
        );
        if (go != true) return;
        d.confirmNegativeStock = true;
        r = await ref.read(voucherRepositoryProvider).save(d, suspend: suspend);
        d.confirmNegativeStock = false;
      }
      if (!mounted) return;
      if (r.ok) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('${type.title} ${r.number ?? ''} saved')));
        // A new entry (POS bills have their own Save & Print): print it now?
        if (d.id == 0 && !suspend && type != VoucherTypes.pos && (r.id ?? 0) > 0) {
          setState(() {
            _saved = true;
            _busy = false;
          });
          final print = await showDialog<bool>(
            context: context,
            barrierDismissible: false,
            builder: (c) => AlertDialog(
              key: const Key('printAfterSave'),
              icon: const Icon(Icons.print_outlined),
              title: Text('${type.title} ${r.number ?? ''} saved'),
              content: const Text('Do you want to print it?'),
              actions: [
                TextButton(key: const Key('printAfterSaveNo'), onPressed: () => Navigator.pop(c, false), child: const Text('No')),
                FilledButton(key: const Key('printAfterSaveYes'), onPressed: () => Navigator.pop(c, true), child: const Text('Yes')),
              ],
            ),
          );
          if (print == true && mounted) await printVoucher(context, ref, type, r.id!);
          if (!mounted) return;
          // E-mail to the party, as the type's E-mail settings say (asked, or sent at once); not sent is kept.
          await offerVoucherMail(context, ref, type, r.id!, r.number ?? '');
          if (!mounted) return;
        }
        Navigator.of(context).pop(true);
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

  Future<void> _delete(VoucherDraft d) async {
    if (await deleteVoucher(context, ref, type, d.id, d.number) && mounted) Navigator.of(context).pop(true);
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<_Loaded>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError) return Scaffold(appBar: AppBar(title: Text(type.title)), body: Center(child: Text(errorMessage(snap.error!))));
        return _form(context, snap.data!);
      },
    );
  }

  /// Opening Balance: the day before the working financial year starts, as save_voucher dates it.
  String _openingDate() {
    final start = ref.watch(workingYearProvider).value?.current?.start;
    return start == null ? 'Before the financial year' : day(start.subtract(const Duration(days: 1)));
  }

  /// The type's numbering (Financial Year Setting); a new voucher takes the next number at once.
  Future<void> _numbering(_Loaded x) async {
    final saved = await showNumberingSheet(context, type);
    if (saved == null || !mounted) return;
    setState(() => x.nextNumber = saved.next);
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('${type.title} numbering saved')));
  }

  Widget _form(BuildContext context, _Loaded x) {
    final d = x.draft;
    final s = x.settings;
    final repo = ref.read(voucherRepositoryProvider);
    String? err(String field) => _result?.error(field);
    final totals = d.totals(s, taxes: x.taxes, companyState: x.companyState);
    final lineErrors = _result?.errors.entries.where((e) => e.key.startsWith('lines')).map((e) => e.value).toList() ?? const [];
    Widget gap() => const SizedBox(height: 12);
    // Back with unsaved changes asks first (it used to drop a half-made invoice without a word).
    return DiscardGuard(
      isDirty: () => !_busy && !_saved && x.changed,
      title: d.id == 0 ? 'Discard this ${type.title.toLowerCase()}?' : 'Discard your changes?',
      message: d.id == 0 ? 'It is not saved yet.' : 'The ${type.title.toLowerCase()} stays as it was saved.',
      child: Scaffold(
      appBar: AppBar(
        title: Text(d.id == 0 ? context.tr(type.title) : '${context.tr(type.title)} ${d.number}'),
        actions: [
          if (d.id != 0) ...[
            if (mailVoucherTypes.contains(type))
              IconButton(key: const Key('voucherMail'), tooltip: 'Send e-mail', icon: const Icon(Icons.forward_to_inbox_outlined),
                  onPressed: _busy ? null : () => mailVoucher(context, ref, type, d.id, d.number)),
            IconButton(key: const Key('voucherShare'), tooltip: 'Share PDF', icon: const Icon(Icons.share_outlined), onPressed: _busy ? null : () => shareVoucher(context, ref, type, d.id)),
            IconButton(tooltip: 'Print', icon: const Icon(Icons.print_outlined), onPressed: _busy ? null : () => printVoucher(context, ref, type, d.id)),
            IconButton(tooltip: 'Delete', icon: const Icon(Icons.delete_outline), onPressed: _busy ? null : () => _delete(d)),
          ],
          IconButton(tooltip: 'Numbering', icon: const Icon(Icons.settings_outlined), onPressed: _busy ? null : () => _numbering(x)),
        ],
        bottom: d.id == 0 && x.numberingHint
            ? NumberingHint(onTap: () {
                if (!_busy) _numbering(x);
              })
            : null,
      ),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 16, 16, 96),
        children: [
          Row(children: [
            Expanded(
              child: InkWell(
                // A new voucher's number comes from the numbering: tapping it opens that.
                onTap: d.id != 0 || _busy ? null : () => _numbering(x),
                child: InputDecorator(
                  decoration: InputDecoration(labelText: type.numberLabel, errorText: err('number'), border: const OutlineInputBorder()),
                  child: Text(d.id != 0 ? d.number : x.nextNumber ?? 'Tap to set numbering',
                      style: d.id == 0 && x.nextNumber == null ? TextStyle(color: Theme.of(context).colorScheme.primary) : null),
                ),
              ),
            ),
            const SizedBox(width: 8),
            Expanded(
              child: InkWell(
                // Opening Balance / Opening Stock: the server dates it the day before the financial year starts.
                onTap: type.fixedOpeningDate ? null : () async {
                  final picked = await showDatePicker(context: context, initialDate: d.date, firstDate: DateTime(2000), lastDate: DateTime.now());
                  if (picked != null) {
                    setState(() {
                      d.date = picked;
                      if (type.hasDueDate) {
                        d.applyCreditDays(_termDays[d.paymentTermsId] ?? 0);
                      } else {
                        d.dueDate = picked;
                      }
                    });
                  }
                },
                child: InputDecorator(
                  decoration: InputDecoration(labelText: type.dateLabel, errorText: err('date'), border: const OutlineInputBorder()),
                  child: Text(type.fixedOpeningDate && d.id == 0 ? _openingDate() : day(d.date)),
                ),
              ),
            ),
          ]),
          gap(),
          // Stock-only vouchers carry no currency, party or account (save_voucher sets them).
          if (!type.stockOnly) ...[
            DropdownButtonFormField<int>(
              key: const Key('currency'),
              initialValue: x.currencies.any((c) => c.id == d.currencyId) ? d.currencyId : null,
              decoration: InputDecoration(labelText: 'Currency', errorText: err('currencyId'), border: const OutlineInputBorder()),
              items: [for (final c in x.currencies) DropdownMenuItem(value: c.id, child: Text(c.name))],
              onChanged: (v) => setState(() => d.currencyId = v ?? d.currencyId),
            ),
            gap(),
          ],
          if (type.kind != VoucherKind.journal && !type.stockOnly) ...[
            MasterField(key: const Key('party'), label: type.partyLabel, value: d.party, errorText: err('partyId'), search: (q) => repo.choices(type, 'party', q),
                onChanged: (p) => _pickParty(d, p), create: _newAccount),
            gap(),
            if (!type.hidesAccount && x.settings.accountMode == AccountMode.header) ...[
              MasterField(key: const Key('account'), label: type.accountLabel, value: d.account, errorText: err('accountId'), search: (q) => repo.choices(type, 'account', q),
                  onChanged: (a) => _pickAccount(x, d, a)),
              gap(),
            ] else if (err('accountId') != null) ...[
              // The hidden Sales A/c could not be chosen: say so here (each line shows its own).
              Text(err('accountId')!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
              gap(),
            ],
          ],
          if (type.hasDueDate) ...[
            Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Expanded(
                child: DropdownButtonFormField<int>(
                  key: const Key('paymentTerms'),
                  initialValue: d.paymentTermsId,
                  isExpanded: true,
                  decoration: InputDecoration(labelText: 'Payment Terms', errorText: err('paymentTermsId'), border: const OutlineInputBorder()),
                  items: [
                    const DropdownMenuItem(value: 0, child: Text('None')),
                    for (final t in x.paymentTerms) DropdownMenuItem(value: t.id, child: Text(t.name)),
                    if (d.paymentTermsId != 0 && !x.paymentTerms.any((t) => t.id == d.paymentTermsId))
                      DropdownMenuItem(value: d.paymentTermsId, child: Text('#${d.paymentTermsId}')),
                  ],
                  onChanged: (v) => setState(() => _setTerms(d, v ?? 0)),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: InkWell(
                  key: const Key('dueDate'),
                  onTap: () async {
                    final picked = await showDatePicker(
                        context: context, initialDate: d.dueDate.isBefore(d.date) ? d.date : d.dueDate, firstDate: d.date, lastDate: DateTime(2100));
                    if (picked != null) setState(() => d.dueDate = picked);
                  },
                  child: InputDecorator(
                    decoration: InputDecoration(labelText: 'Due Date', errorText: err('dueDate'), border: const OutlineInputBorder()),
                    child: Text(day(d.dueDate.isBefore(d.date) ? d.date : d.dueDate)),
                  ),
                ),
              ),
            ]),
            gap(),
          ],
          if (type.kind == VoucherKind.inventory) ...[
            // Sales Invoice: the customer's order no and date; Purchase Bill / Debit Note: the supplier's bill no and date
            // (the voucher's date when none is picked, never after it).
            if (type == VoucherTypes.salesInvoice || type == VoucherTypes.salesOrder || type.supplierBillDate)
              Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Expanded(child: FormText(key: ValueKey('orderNo-$_orderFill'), fieldKey: const Key('orderNo'), label: type.orderNoLabel + (type.orderNoRequired ? ' *' : ''), initial: d.orderNo,
                    error: err('customerOrderNo'), onChanged: (v) => d.orderNo = v)),
                const SizedBox(width: 8),
                Expanded(
                  child: InkWell(
                    key: const Key('orderDate'),
                    onTap: () async {
                      final last = type.supplierBillDate ? d.date : DateTime(2100);
                      final start = d.orderDate ?? d.date;
                      final picked = await showDatePicker(
                          context: context, initialDate: start.isAfter(last) ? last : start, firstDate: DateTime(2000), lastDate: last);
                      if (picked != null) setState(() => d.orderDate = picked);
                    },
                    child: InputDecorator(
                      decoration: InputDecoration(
                        labelText: type.supplierBillDate ? 'Supplier Bill Date' : 'Customer Order Date',
                        errorText: err('customerOrderDate'),
                        border: const OutlineInputBorder(),
                        suffixIcon: d.orderDate == null
                            ? const Icon(Icons.event_outlined)
                            : IconButton(tooltip: 'Clear', icon: const Icon(Icons.close), onPressed: () => setState(() => d.orderDate = null)),
                      ),
                      child: Text(d.orderDate != null ? day(d.orderDate!) : type.supplierBillDate ? day(d.date) : ''),
                    ),
                  ),
                ),
              ])
            else
              FormText(fieldKey: const Key('orderNo'), label: type.orderNoLabel + (type.orderNoRequired ? ' *' : ''), initial: d.orderNo,
                  error: err('customerOrderNo'), onChanged: (v) => d.orderNo = v),
            // Update Stock, where Transaction Settings show it (fupdatestockview 0), as the web's checkbox.
            if (!type.stockOnly && s.value('fupdatestockview') == '0')
              SwitchListTile(
                key: const Key('updateStock'),
                contentPadding: EdgeInsets.zero,
                title: const Text('Update stock'),
                value: d.updateStock,
                onChanged: (v) => setState(() => d.updateStock = v),
              ),
            const SizedBox(height: 16),
            Text('Lines', style: Theme.of(context).textTheme.titleMedium),
            for (final message in lineErrors) Text(message, style: TextStyle(color: Theme.of(context).colorScheme.error)),
            for (var i = 0; i < d.lines.length; i++) _lineTile(context, x, d, i),
            Wrap(spacing: 8, children: [
              TextButton.icon(onPressed: () => _editLine(x, d, null), icon: const Icon(Icons.add), label: Text(context.tr('Add line'))),
              // Supply Chain Settings: Sales Order into Sales Invoice.
              if (type == VoucherTypes.salesInvoice && (ref.watch(supplyChainProvider).value?.salesOrders ?? false))
                TextButton.icon(
                  key: const Key('fromSalesOrder'),
                  onPressed: () => _fromOrders(x, d),
                  icon: const Icon(Icons.playlist_add_check),
                  label: const Text('From Sales Order'),
                ),
            ]),
          ],
          if (type.kind == VoucherKind.cashBank) ...[
            FormText(label: 'Amount', initial: amountText(d.amount), error: err('amount'), keyboard: const TextInputType.numberWithOptions(decimal: true),
                fieldKey: const Key('amount'), onChanged: (v) => setState(() => d.amount = parseAmount(v))),
            gap(),
            // Petty Cash's Remarks: fcustomerorderno, at most 100 characters.
            FormText(fieldKey: const Key('orderNo'), label: type.orderNoLabel, initial: d.orderNo, onChanged: (v) => d.orderNo = v,
                maxLines: type.amountOnly ? 3 : 1, maxLength: type.amountOnly ? 100 : null),
          ],
          if (_billWise(s) && !type.stockOnly) ..._bills(context, d, d.billAmount(totals.net), err('adjustments')),
          if (type.kind == VoucherKind.journal) ...[
            for (final message in lineErrors) Text(message, style: TextStyle(color: Theme.of(context).colorScheme.error)),
            for (var i = 0; i < d.journalLines.length; i++) _journalLine(context, d, i),
            if (!type.singleAccount)
              TextButton.icon(onPressed: () => setState(() => d.journalLines.add(DraftJournalLine())), icon: const Icon(Icons.add), label: const Text('Add account')),
          ],
          for (final f in s.customFields.where((f) => f.visible)) ...[
            gap(),
            FormText(label: f.label + (f.isDate ? ' (yyyy-mm-dd)' : ''), initial: d.custom[f.slot] ?? '', error: err('custom.${f.slot}'),
                keyboard: f.isNumber ? const TextInputType.numberWithOptions(decimal: true) : f.isDate ? TextInputType.datetime : null,
                onChanged: (v) => d.custom[f.slot] = v),
          ],
          if (type.kind != VoucherKind.journal && !type.amountOnly)
            for (final f in s.footerInputs.where((f) => f.visible && !f.readOnly)) ...[
              gap(),
              FormText(label: f.label, initial: d.footer[f.slot] ?? '', error: err('footer.${f.slot}'), keyboard: const TextInputType.numberWithOptions(decimal: true),
                  onChanged: (v) => setState(() => d.footer[f.slot] = v)),
            ],
          if (type.kind == VoucherKind.inventory && !type.stockOnly && !s.autoRoundOff) ...[
            gap(),
            FormText(label: 'Round off', initial: amountText(d.roundOff), error: err('roundOff'), keyboard: const TextInputType.numberWithOptions(decimal: true, signed: true),
                onChanged: (v) => setState(() => d.roundOff = parseAmount(v))),
          ],
          if (!type.amountOnly) ...[
            const SizedBox(height: 16),
            _totals(context, d, totals),
          ],
        ],
      ),
      // Save, and on a saved voucher Suspend beside it (the role's Suspend right): a suspended voucher is kept but left
      // out of the accounts until it is saved again without suspending (approved). A new voucher is only saved.
      bottomNavigationBar: SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(12),
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            if (x.status == 1)
              Padding(
                padding: const EdgeInsets.only(bottom: 8),
                child: Text('This ${type.title.toLowerCase()} is suspended: Approve to put it in the accounts.',
                    key: const Key('voucherSuspendedNote'),
                    textAlign: TextAlign.center,
                    style: Theme.of(context).textTheme.bodySmall?.copyWith(color: Theme.of(context).colorScheme.tertiary, fontWeight: FontWeight.w600)),
              ),
            Row(children: [
              if (d.id != 0 && (accessOf(ref).can(voucherRight(type), 'suspend') || x.status == 1)) ...[
                Expanded(
                  flex: 2,
                  child: OutlinedButton.icon(
                    key: const Key('suspendVoucher'),
                    style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(48)),
                    onPressed: _busy ? null : () => _save(d, suspend: true),
                    icon: const Icon(Icons.pause_circle_outline, size: 20),
                    label: Text(x.status == 1 ? 'Keep suspended' : 'Suspend', maxLines: 1, overflow: TextOverflow.ellipsis),
                  ),
                ),
                const SizedBox(width: 10),
              ],
              Expanded(
                flex: 3,
                child: FilledButton(
                  key: const Key('saveVoucher'),
                  style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(48)),
                  onPressed: _busy ? null : () => _save(d),
                  child: _busy
                      ? const SizedBox.square(dimension: 20, child: CircularProgressIndicator(strokeWidth: 2))
                      : Text('${x.status == 1 ? 'Approve' : context.tr('Save')} · ${money(totals.net)}', maxLines: 1, overflow: TextOverflow.ellipsis),
                ),
              ),
            ]),
          ]),
        ),
      ),
      ),
    );
  }

  Widget _lineTile(BuildContext context, _Loaded x, VoucherDraft d, int i) {
    final l = d.lines[i];
    final a = d.lineAmounts(x.settings, l, taxes: x.taxes, companyState: x.companyState);
    // Transaction Settings choose the Sales A/c on each line: the line shows its own.
    final perLine = x.settings.accountMode == AccountMode.body && !type.hidesAccount;
    return ListTile(
      contentPadding: EdgeInsets.zero,
      title: Text.rich(TextSpan(children: [
        TextSpan(text: l.product?.name ?? ''),
        // Made from a Sales Order line.
        if (l.link > 0)
          TextSpan(
              text: '  · SO ${l.linkOrder.isEmpty ? '' : l.linkOrder}',
              style: TextStyle(color: Theme.of(context).colorScheme.primary, fontWeight: FontWeight.w600, fontSize: 12)),
      ])),
      subtitle: Text('${amountText(l.quantity)} ${l.unit?.name ?? ''} × ${money(l.rate)}${x.taxes[l.taxId] != null && !type.stockOnly ? ' · ${x.taxes[l.taxId]!.name}' : ''}'
          '${perLine ? '\n${_result?.error('lines.$i.accountId') ?? l.account?.name ?? 'Select ${type.accountLabel}'}' : ''}'),
      isThreeLine: perLine,
      trailing: Text(money(a.net)),
      onTap: () => _editLine(x, d, i),
    );
  }

  Future<void> _editLine(_Loaded x, VoucherDraft d, int? index) async {
    final edited = await showModalBottomSheet<LineEdit>(
      context: context,
      isScrollControlled: true,
      builder: (_) => LineEditor(type: type, settings: x.settings, taxes: x.taxes, line: index == null ? null : d.lines[index], date: d.date,
          forcedTaxId: isExemptAccount(d.account) ? exemptTaxId(x.taxes) : null,
          // Each line its own account: a new line starts with the last line's (else the default one).
          lineAccounts: x.settings.accountMode == AccountMode.body && !type.hidesAccount
              ? (search: (q) => ref.read(voucherRepositoryProvider).choices(type, 'account', q), label: type.accountLabel,
                  initial: d.lines.lastOrNull?.account ?? d.account,
                  error: index == null ? null : _result?.error('lines.$index.accountId'))
              : null),
    );
    if (edited == null) return;
    setState(() {
      if (edited.remove) {
        if (index != null) d.lines.removeAt(index);
      } else if (index == null) {
        d.lines.add(edited.line!);
      } else {
        d.lines[index] = edited.line!;
      }
    });
  }

  /// Adjust against bills (frm_billadjust / Frm_billadjustment): each open bill, oldest first, with what this voucher
  /// adjusts (ticked takes what is left, up to its pending amount; the amount can be typed); Adjust oldest first fills
  /// them in date order. What is not adjusted is a new reference (invoices, returns, journals) or, for receipts and
  /// payments, on account or a new reference as chosen.
  List<Widget> _bills(BuildContext context, VoucherDraft d, double total, String? error) {
    final theme = Theme.of(context);
    // Only receipts and payments may keep what is not adjusted on account; elsewhere it is a new reference.
    final choice = type.kind == VoucherKind.cashBank;
    final left = fxRound(total - d.adjusted);
    // No pending bills: nothing to adjust, and what is not adjusted takes its default (on account for receipts and
    // payments, a new reference elsewhere).
    if (d.adjustments.isEmpty) return const [];
    return [
      const SizedBox(height: 16),
      Row(children: [
        Expanded(child: Text('Adjust against bills', style: theme.textTheme.titleMedium)),
        if (d.adjustments.isNotEmpty)
          TextButton(key: const Key('adjustFifo'), onPressed: () => setState(() => d.adjustFifo(total)), child: const Text('Adjust oldest first')),
      ]),
      if (error != null) Text(error, style: TextStyle(color: theme.colorScheme.error)),
      for (final b in d.adjustments)
        Row(children: [
          Expanded(
            child: CheckboxListTile(
              key: Key('bill-${b.billNo}'),
              contentPadding: EdgeInsets.zero,
              controlAffinity: ListTileControlAffinity.leading,
              value: b.amount != 0,
              title: Text(b.date == null ? b.voucher : '${b.voucher} · ${day(b.date!)}'),
              subtitle: Text('Pending ${money(b.balance.abs())}'),
              onChanged: (on) => setState(() {
                final rest = total - d.adjustments.where((o) => o != b).fold(0.0, (s, o) => s + o.amount);
                b.amount = on == true ? fxRound(rest.clamp(0, b.balance.abs()).toDouble()) : 0;
              }),
            ),
          ),
          if (b.amount != 0)
            SizedBox(
              width: 110,
              child: FormText(
                key: ValueKey('adj-${b.billNo}-${b.amount}'),
                fieldKey: Key('adjAmount-${b.billNo}'),
                label: 'Adjust',
                initial: amountText(b.amount),
                keyboard: const TextInputType.numberWithOptions(decimal: true),
                onChanged: (v) => b.amount = fxRound(parseAmount(v)),
              ),
            ),
        ]),
      if (d.adjustments.isNotEmpty)
        Text(
          left < -0.005 ? 'Adjusted ${money(d.adjusted)} is more than ${money(total)}' : 'Adjusted ${money(d.adjusted)} · not adjusted ${money(left)}',
          style: TextStyle(color: left < -0.005 ? theme.colorScheme.error : theme.colorScheme.onSurfaceVariant),
        ),
      if (choice)
        SwitchListTile(
          key: const Key('remainderOnAccount'),
          contentPadding: EdgeInsets.zero,
          title: const Text('Not adjusted: on account'),
          subtitle: Text(d.remainderOnAccount ? 'Kept on account' : 'A new reference, a bill to adjust later'),
          value: d.remainderOnAccount,
          onChanged: (v) => setState(() => d.remainderOnAccount = v),
        ),
    ];
  }

  Widget _journalLine(BuildContext context, VoucherDraft d, int i) {
    final l = d.journalLines[i];
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: Column(children: [
        MasterField(key: Key('journalAccount-$i'), label: type.singleAccount ? 'Account' : 'Account ${i + 1}', value: l.account, errorText: _result?.error('lines.$i.partyId'),
            // As the Account Master lists them (name, group): Opening Balance every account it lists (Opening / Closing
            // Stock left out, the Opening Balance Control A/c not among them), the Journal those of its types. The server
            // takes the same (app.journal_accounts).
            search: (q) => ref.read(customerRepositoryProvider).search(q,
                accountTypes: type.singleAccount ? CustomerRepository.groupTypes.toSet() : CustomerRepository.journalTypes,
                except: CustomerRepository.stockAccounts),
            onChanged: (a) {
              setState(() => l.account = a);
              if (i == 0) _journalBills(d);
            },
            create: _newAccount, createLabel: 'New account'),
        if (type.singleAccount) ...[
          const SizedBox(height: 8),
          FormText(fieldKey: Key('billNo-$i'), label: 'Bill No', initial: l.billNo, onChanged: (v) => l.billNo = v),
        ],
        const SizedBox(height: 8),
        Row(children: [
          // Opening Balance: the debit or the credit, the other box closed while one has an amount.
          Expanded(child: FormText(label: 'Debit', initial: amountText(l.debit), error: _result?.error('lines.$i.debit'), fieldKey: Key('debit-$i'),
              enabled: !(type.singleAccount && l.credit != 0),
              keyboard: const TextInputType.numberWithOptions(decimal: true), onChanged: (v) {
                setState(() => l.debit = parseAmount(v));
                if (i == 0) _journalBills(d);
              })),
          const SizedBox(width: 8),
          Expanded(child: FormText(label: 'Credit', initial: amountText(l.credit), keyboard: const TextInputType.numberWithOptions(decimal: true),
              fieldKey: Key('credit-$i'), enabled: !(type.singleAccount && l.debit != 0),
              onChanged: (v) {
                setState(() => l.credit = parseAmount(v));
                if (i == 0) _journalBills(d);
              })),
        ]),
      ]),
    );
  }

  Widget _totals(BuildContext context, VoucherDraft d, VoucherTotals t) {
    final rows = type.kind == VoucherKind.journal
        ? [
            ('Debit', d.journalDebits),
            ('Credit', d.journalCredits),
            // Opening Balance lines post against the control account: no difference to clear.
            if (!type.fixedOpeningDate) ('Difference', fxRound(d.journalDebits - d.journalCredits)),
          ]
        : [
            if (type.kind == VoucherKind.inventory && !type.stockOnly) ('Taxable', t.taxable),
            if (type.kind == VoucherKind.inventory && !type.stockOnly) ('Tax and charges', fxRound(t.body - t.taxable)),
            if (t.footerToNet != 0) ('Footer', t.footerToNet),
            if (t.roundOff != 0) ('Round off', t.roundOff),
            ('Net', t.net),
          ];
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(children: [
          for (final (label, value) in rows)
            Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [Text(label), Text(money(value), key: Key('total-$label'))]),
        ]),
      ),
    );
  }
}
