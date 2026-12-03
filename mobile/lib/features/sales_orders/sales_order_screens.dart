import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../../core/widgets/search_list.dart';
import '../reports/domain/report_models.dart';
import '../reports/presentation/report_frame.dart';
import '../reports/presentation/report_output.dart';
import '../security/rights.dart';
import '../subscription/subscription_screens.dart';
import '../transactions/domain/voucher_types.dart';
import '../transactions/presentation/voucher_actions.dart';
import '../transactions/presentation/voucher_form_screen.dart';
import 'sales_orders.dart';

Color statusColor(BuildContext context, SalesOrderStatus s) => switch (s) {
      SalesOrderStatus.open => const Color(0xFF0284C7),
      SalesOrderStatus.part => const Color(0xFFD97706),
      SalesOrderStatus.invoiced => const Color(0xFF16A34A),
      SalesOrderStatus.closed => Theme.of(context).colorScheme.outline,
    };

/// A small coloured label (Open, Delivered ...).
class StatusChip extends StatelessWidget {
  const StatusChip(this.text, this.color, {super.key, this.icon});

  final String text;
  final Color color;
  final IconData? icon;

  @override
  Widget build(BuildContext context) => Container(
        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
        decoration: BoxDecoration(color: color.withValues(alpha: .12), borderRadius: BorderRadius.circular(20)),
        child: Row(mainAxisSize: MainAxisSize.min, children: [
          if (icon != null) ...[Icon(icon, size: 13, color: color), const SizedBox(width: 3)],
          Text(text, style: Theme.of(context).textTheme.labelSmall?.copyWith(color: color, fontWeight: FontWeight.w700)),
        ]),
      );
}

/// Sales Orders: each order of the period with how far it is invoiced (Open, Part invoiced, Invoiced, Closed) and
/// whether it is delivered; a tap opens it, makes its invoice, marks it delivered, closes or reopens it.
class SalesOrdersScreen extends ConsumerStatefulWidget {
  const SalesOrdersScreen({super.key});

  @override
  ConsumerState<SalesOrdersScreen> createState() => _SalesOrdersScreenState();
}

class _SalesOrdersScreenState extends ConsumerState<SalesOrdersScreen> {
  /// Changes to load the list again (after a save or an action).
  int _reload = 0;

  /// null: every status.
  SalesOrderStatus? _status;

  void _refresh() => setState(() => _reload++);

  Future<void> _new() async {
    if (!await ensureCanEnter(context) || !mounted) return;
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.salesOrder)));
    _refresh();
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(salesOrderRepositoryProvider);
    final access = accessOf(ref);
    return ReportFrame<List<SalesOrderRow>>(
      title: 'Sales Orders',
      filterKey: _reload,
      load: repo.orders,
      table: salesOrdersTable,
      builder: (context, all) {
        final rows = _status == null ? all : all.where((r) => r.status == _status).toList();
        final pending = all.where((r) => r.canInvoice).length;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Orders', '${all.length}'),
            ('To invoice', '$pending'),
            ('Not delivered', '${all.where((r) => !r.delivered && r.status != SalesOrderStatus.closed).length}'),
          ]),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
            child: Wrap(spacing: 6, runSpacing: 4, children: [
              for (final s in [null, ...SalesOrderStatus.values])
                ChoiceChip(
                  key: Key('orderStatus-${s?.key ?? 'all'}'),
                  label: Text(s?.label ?? 'All'),
                  selected: _status == s,
                  onSelected: (_) => setState(() => _status = s),
                ),
            ]),
          ),
          if (access.can('Sales Order', 'add'))
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
              child: FilledButton.icon(key: const Key('newSalesOrder'), onPressed: _new, icon: const Icon(Icons.add), label: const Text('New Sales Order')),
            ),
          Expanded(
            child: rows.isEmpty
                ? const Center(child: Padding(padding: EdgeInsets.all(24), child: Text('No Sales Orders in this period.')))
                : ListView.separated(
                    padding: const EdgeInsets.fromLTRB(8, 8, 8, 32),
                    itemCount: rows.length,
                    separatorBuilder: (_, _) => const Divider(height: 1),
                    itemBuilder: (context, i) => _OrderTile(rows[i], onTap: () async {
                      if (await showSalesOrder(context, ref, rows[i])) _refresh();
                    }),
                  ),
          ),
        ]);
      },
    );
  }
}

ReportTable salesOrdersTable(List<SalesOrderRow> rows) => ReportTable(
      columns: const [
        ReportColumn('Order No'),
        ReportColumn('Date'),
        ReportColumn('Customer', flex: 3),
        ReportColumn('Net', numeric: true),
        ReportColumn('Ordered', numeric: true, decimals: 3),
        ReportColumn('Invoiced', numeric: true, decimals: 3),
        ReportColumn('Pending', numeric: true, decimals: 3),
        ReportColumn('Status'),
        ReportColumn('Delivered'),
        ReportColumn('Invoices'),
      ],
      rows: [
        for (final r in rows)
          [r.number, r.date, r.customer, r.net, r.ordered, r.invoiced, r.pending, r.status.label, r.delivered ? day(r.deliveredOn ?? r.date) : '', r.invoices],
      ],
      totals: ['Total', null, '', rows.fold<double>(0, (s, r) => s + r.net), null, null, null, '', '', ''],
    );

class _OrderTile extends StatelessWidget {
  const _OrderTile(this.r, {required this.onTap});

  final SalesOrderRow r;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return ListTile(
      key: Key('order-${r.id}'),
      onTap: onTap,
      title: Row(children: [
        Expanded(child: Text('${r.number} · ${r.customer}', maxLines: 1, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.w600))),
        Text('₹${money(r.net)}', style: const TextStyle(fontWeight: FontWeight.w600)),
      ]),
      subtitle: Padding(
        padding: const EdgeInsets.only(top: 4),
        child: Wrap(spacing: 6, runSpacing: 4, crossAxisAlignment: WrapCrossAlignment.center, children: [
          Text(day(r.date), style: theme.textTheme.bodySmall),
          StatusChip(r.status.label, statusColor(context, r.status)),
          if (r.delivered) const StatusChip('Delivered', Color(0xFF16A34A), icon: Icons.local_shipping_outlined),
          if (r.canInvoice && r.invoiced > 0) Text('${quantity(r.pending)} pending', style: theme.textTheme.bodySmall),
        ]),
      ),
    );
  }
}

/// A Sales Order's sheet: its quantities and invoices, and what can be done with it. True when something changed.
Future<bool> showSalesOrder(BuildContext context, WidgetRef ref, SalesOrderRow r) async {
  final access = accessOf(ref);
  final repo = ref.read(salesOrderRepositoryProvider);
  final action = await showModalBottomSheet<String>(
    context: context,
    isScrollControlled: true,
    builder: (sheet) {
      final theme = Theme.of(sheet);
      Widget line(String label, String value) => Padding(
            padding: const EdgeInsets.symmetric(vertical: 2),
            child: Row(children: [Expanded(child: Text(label)), Text(value, style: const TextStyle(fontWeight: FontWeight.w600))]),
          );
      Widget button(String key, IconData icon, String label, {bool filled = false, Color? color}) => Padding(
            padding: const EdgeInsets.only(bottom: 8),
            child: filled
                ? FilledButton.icon(key: Key('order-$key'), onPressed: () => Navigator.pop(sheet, key), icon: Icon(icon), label: Text(label))
                : OutlinedButton.icon(
                    key: Key('order-$key'),
                    style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(46), foregroundColor: color),
                    onPressed: () => Navigator.pop(sheet, key),
                    icon: Icon(icon),
                    label: Text(label)),
          );
      final canEdit = access.can('Sales Order', 'edit');
      return SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.fromLTRB(20, 0, 20, 16),
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            Row(children: [
              Expanded(child: Text('${r.number} · ${day(r.date)}', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700))),
              StatusChip(r.status.label, statusColor(sheet, r.status)),
            ]),
            Text(r.customer, style: theme.textTheme.bodyMedium),
            const Divider(height: 24),
            line('Net', '₹${money(r.net)}'),
            line('Ordered', quantity(r.ordered)),
            line('Invoiced', quantity(r.invoiced)),
            line('Pending', quantity(r.pending)),
            if (r.invoices.isNotEmpty) line('Invoices', r.invoices),
            line('Delivered', r.delivered ? 'Yes, ${day(r.deliveredOn ?? r.date)}' : 'Not yet'),
            if (r.closedOn != null) line('Closed', day(r.closedOn!)),
            const SizedBox(height: 16),
            if (r.canInvoice && access.can('Sales Invoice', 'add')) button('invoice', Icons.receipt_long_outlined, 'Make Sales Invoice', filled: true),
            if (canEdit) ...[
              if (r.delivered)
                button('undeliver', Icons.undo, 'Not delivered')
              else
                button('deliver', Icons.local_shipping_outlined, 'Mark delivered'),
              if (r.status == SalesOrderStatus.closed)
                button('reopen', Icons.lock_open_outlined, 'Reopen order')
              else if (r.status != SalesOrderStatus.invoiced)
                button('close', Icons.lock_outline, r.invoiced > 0 ? 'Close order (${quantity(r.pending)} not supplied)' : 'Close order'),
            ],
            Row(children: [
              Expanded(child: TextButton.icon(key: const Key('order-open'), onPressed: () => Navigator.pop(sheet, 'open'), icon: const Icon(Icons.open_in_new), label: const Text('Open'))),
              if (access.can('Sales Order', 'print'))
                Expanded(child: TextButton.icon(onPressed: () => Navigator.pop(sheet, 'print'), icon: const Icon(Icons.print_outlined), label: const Text('Print'))),
              if (access.can('Sales Order', 'delete') && r.invoiced == 0)
                Expanded(
                  child: TextButton.icon(
                      key: const Key('order-delete'),
                      style: TextButton.styleFrom(foregroundColor: theme.colorScheme.error),
                      onPressed: () => Navigator.pop(sheet, 'delete'),
                      icon: const Icon(Icons.delete_outline),
                      label: const Text('Delete')),
                ),
            ]),
          ]),
        ),
      );
    },
  );
  if (action == null || !context.mounted) return false;
  switch (action) {
    case 'invoice':
      if (!await ensureCanEnter(context) || !context.mounted) return false;
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => VoucherFormScreen(type: VoucherTypes.salesInvoice, fromOrder: r.id)));
      return true;
    case 'open':
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => VoucherFormScreen(type: VoucherTypes.salesOrder, id: r.id)));
      return true;
    case 'print':
      await printVoucher(context, ref, VoucherTypes.salesOrder, r.id);
      return false;
    case 'delete':
      return deleteVoucher(context, ref, VoucherTypes.salesOrder, r.id, r.number);
    case 'close':
      final sure = await showDialog<bool>(
        context: context,
        builder: (c) => AlertDialog(
          title: Text('Close ${r.number}?'),
          content: Text(r.invoiced > 0
              ? 'What is still pending (${quantity(r.pending)}) will not be offered for invoices. You can reopen it later.'
              : 'It will not be offered for invoices. You can reopen it later.'),
          actions: [
            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
            FilledButton(key: const Key('orderCloseSure'), onPressed: () => Navigator.pop(c, true), child: const Text('Close order')),
          ],
        ),
      );
      if (sure != true || !context.mounted) return false;
  }
  try {
    final res = await repo.setState(r.id, action);
    if (!context.mounted) return res.ok;
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(
        content: Text(res.ok
            ? switch (action) {
                'deliver' => '${r.number} marked delivered',
                'undeliver' => '${r.number} marked not delivered',
                'close' => '${r.number} closed',
                _ => '${r.number} reopened',
              }
            : res.summary)));
    return res.ok;
  } catch (e) {
    if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    return false;
  }
}

/// Sales Invoice › From Sales Order: the order lines still pending (a customer's when [partyId] is set), grouped by
/// order, each ticked with how much to take (the pending quantity to start). The ticked lines and their quantities.
Future<Map<PendingOrderLine, double>?> showPendingOrderPicker(BuildContext context,
    {required int partyId, required int excludeId, required Set<int> skip, required String title}) {
  return showModalBottomSheet<Map<PendingOrderLine, double>>(
    context: context,
    isScrollControlled: true,
    builder: (_) => _PendingPicker(partyId: partyId, excludeId: excludeId, skip: skip, title: title),
  );
}

class _PendingPicker extends ConsumerStatefulWidget {
  const _PendingPicker({required this.partyId, required this.excludeId, required this.skip, required this.title});

  final int partyId, excludeId;
  final Set<int> skip;
  final String title;

  @override
  ConsumerState<_PendingPicker> createState() => _PendingPickerState();
}

class _PendingPickerState extends ConsumerState<_PendingPicker> {
  late final Future<List<PendingOrderLine>> _lines = ref
      .read(salesOrderRepositoryProvider)
      .pending(partyId: widget.partyId, excludeId: widget.excludeId)
      .then((all) => [for (final l in all) if (!widget.skip.contains(l.link)) l]);
  final Map<PendingOrderLine, double> _picked = {};

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return DraggableScrollableSheet(
      expand: false,
      initialChildSize: .8,
      maxChildSize: .95,
      builder: (context, scroll) => FutureBuilder<List<PendingOrderLine>>(
        future: _lines,
        builder: (context, snap) {
          if (snap.hasError) return Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(snap.error!))));
          if (!snap.hasData) return const Center(child: CircularProgressIndicator());
          final lines = snap.data!;
          final orders = <int, List<PendingOrderLine>>{};
          for (final l in lines) {
            orders.putIfAbsent(l.orderId, () => []).add(l);
          }
          return Column(children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(20, 0, 20, 4),
              child: Row(children: [
                Expanded(
                  child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                    Text('From Sales Order', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700)),
                    Text(widget.title, style: theme.textTheme.bodySmall),
                  ]),
                ),
                FilledButton(
                  key: const Key('pickOrderLines'),
                  onPressed: _picked.isEmpty ? null : () => Navigator.pop(context, _picked),
                  child: Text(_picked.isEmpty ? 'Add' : 'Add ${_picked.length}'),
                ),
              ]),
            ),
            Expanded(
              child: lines.isEmpty
                  ? const Center(child: Padding(padding: EdgeInsets.all(24), child: Text('No Sales Order has anything pending.', textAlign: TextAlign.center)))
                  : ListView(controller: scroll, padding: const EdgeInsets.fromLTRB(8, 0, 8, 24), children: [
                      for (final o in orders.values) ...[
                        CheckboxListTile(
                          key: Key('pickOrder-${o.first.orderId}'),
                          controlAffinity: ListTileControlAffinity.leading,
                          value: o.every(_picked.containsKey) ? true : (o.any(_picked.containsKey) ? null : false),
                          tristate: true,
                          title: Text('Sales Order ${o.first.orderNo} · ${day(o.first.date)}', style: const TextStyle(fontWeight: FontWeight.w700)),
                          subtitle: widget.partyId == 0 ? Text(o.first.customer) : null,
                          onChanged: (_) => setState(() {
                            if (o.every(_picked.containsKey)) {
                              o.forEach(_picked.remove);
                            } else {
                              for (final l in o) {
                                _picked[l] ??= l.pending;
                              }
                            }
                          }),
                        ),
                        for (final l in o)
                          Padding(
                            padding: const EdgeInsets.only(left: 24),
                            child: Row(children: [
                              Expanded(
                                child: CheckboxListTile(
                                  key: Key('pickLine-${l.link}'),
                                  dense: true,
                                  controlAffinity: ListTileControlAffinity.leading,
                                  value: _picked.containsKey(l),
                                  title: Text(l.productName),
                                  subtitle: Text('Pending ${quantity(l.pending)} of ${quantity(l.ordered)} · ₹${money(l.rate)}'),
                                  onChanged: (on) => setState(() => on == true ? _picked[l] = l.pending : _picked.remove(l)),
                                ),
                              ),
                              if (_picked.containsKey(l))
                                SizedBox(
                                  width: 90,
                                  child: FormText(
                                    fieldKey: Key('pickQty-${l.link}'),
                                    label: 'Qty',
                                    initial: amountText(_picked[l]!),
                                    keyboard: const TextInputType.numberWithOptions(decimal: true),
                                    onChanged: (v) => _picked[l] = parseAmount(v),
                                  ),
                                ),
                              const SizedBox(width: 8),
                            ]),
                          ),
                      ],
                    ]),
            ),
          ]);
        },
      ),
    );
  }
}

/// Supply Chain Settings: Sales Order into Sales Invoice, on or off, with its rules.
class SupplyChainSettingsScreen extends ConsumerStatefulWidget {
  const SupplyChainSettingsScreen({super.key});

  @override
  ConsumerState<SupplyChainSettingsScreen> createState() => _SupplyChainSettingsScreenState();
}

class _SupplyChainSettingsScreenState extends ConsumerState<SupplyChainSettingsScreen> {
  SupplyChainSettings? _s;
  String? _toleranceError;
  bool _busy = false;

  @override
  void initState() {
    super.initState();
    ref.read(salesOrderRepositoryProvider).settings().then((s) {
      if (mounted) setState(() => _s = s);
    }, onError: (Object e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    });
  }

  Future<void> _save() async {
    final s = _s!;
    setState(() {
      _busy = true;
      _toleranceError = null;
    });
    try {
      final res = await ref.read(salesOrderRepositoryProvider).saveSettings(s);
      if (!mounted) return;
      if (res.ok) {
        ref.invalidate(supplyChainProvider);
        ref.invalidate(accessProvider);
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Supply Chain Settings saved')));
        Navigator.of(context).pop();
      } else {
        setState(() => _toleranceError = res.error('tolerance'));
        if (_toleranceError == null) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(res.summary)));
      }
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final s = _s;
    final theme = Theme.of(context);
    final enabled = s != null && s.canEdit && !_busy;
    return Scaffold(
      appBar: AppBar(title: const Text('Supply Chain Settings')),
      body: s == null
          ? const Center(child: CircularProgressIndicator())
          : ListView(padding: const EdgeInsets.fromLTRB(16, 8, 16, 32), children: [
              if (!s.canEdit)
                Padding(
                  padding: const EdgeInsets.only(bottom: 8),
                  child: Text('Only the owner or an admin can change these settings.', style: TextStyle(color: theme.colorScheme.error)),
                ),
              Card(
                child: Column(children: [
                  SwitchListTile(
                    key: const Key('scSalesOrders'),
                    title: const Text('Sales Order into Sales Invoice', style: TextStyle(fontWeight: FontWeight.w700)),
                    subtitle: const Text('Sales Orders are made under Entries › Sales, and a Sales Invoice takes what an order still has pending.'),
                    value: s.salesOrders,
                    onChanged: enabled ? (v) => setState(() => _s = s.copyWith(salesOrders: v)) : null,
                  ),
                  if (s.salesOrders) ...[
                    const Divider(height: 1),
                    SwitchListTile(
                      key: const Key('scCustomerOnly'),
                      title: const Text('Same customer only'),
                      subtitle: const Text("An invoice takes only its own customer's orders."),
                      value: s.customerOnly,
                      onChanged: enabled ? (v) => setState(() => _s = s.copyWith(customerOnly: v)) : null,
                    ),
                    SwitchListTile(
                      key: const Key('scMandatory'),
                      title: const Text('Invoice only from orders'),
                      subtitle: const Text('Every Sales Invoice line must come from a Sales Order.'),
                      value: s.mandatory,
                      onChanged: enabled ? (v) => setState(() => _s = s.copyWith(mandatory: v)) : null,
                    ),
                    SwitchListTile(
                      key: const Key('scCannotExceed'),
                      title: const Text('Not more than ordered'),
                      subtitle: const Text('An invoice line takes no more than is pending on its order line.'),
                      value: s.cannotExceed,
                      onChanged: enabled ? (v) => setState(() => _s = s.copyWith(cannotExceed: v)) : null,
                    ),
                    if (s.cannotExceed)
                      Padding(
                        padding: const EdgeInsets.fromLTRB(16, 0, 16, 12),
                        child: FormText(
                          fieldKey: const Key('scTolerance'),
                          label: 'Tolerance (extra quantity allowed)',
                          initial: amountText(s.tolerance),
                          error: _toleranceError,
                          enabled: enabled,
                          keyboard: const TextInputType.numberWithOptions(decimal: true),
                          onChanged: (v) => _s = _s!.copyWith(tolerance: parseAmount(v)),
                        ),
                      ),
                  ],
                ]),
              ),
              const SizedBox(height: 8),
              Text(
                  'An order stays open until everything is invoiced or it is closed by hand (Sales Orders › an order › Close order). '
                  'Mark delivered records the delivery; it does not move stock.',
                  style: theme.textTheme.bodySmall),
              const SizedBox(height: 16),
              FilledButton(key: const Key('scSave'), onPressed: enabled ? _save : null, child: Text(_busy ? 'Saving…' : 'Save')),
            ]),
    );
  }
}

/// How Pending Sales Orders groups its lines.
enum PendingView {
  line('Line-wise'),
  order('Order-wise'),
  customer('Customer-wise'),
  product('Product-wise');

  const PendingView(this.label);

  final String label;
}

/// One row of a grouped view: its name, the lines in it, and what they add up to.
class PendingGroup {
  PendingGroup(this.key, this.lines);

  final String key;
  final List<PendingOrderLine> lines;

  double get pending => lines.fold(0, (s, l) => s + l.pending);
  double get value => lines.fold(0, (s, l) => s + l.pendingValue);
  double get orderedValue => lines.fold(0, (s, l) => s + l.orderedValue);
  int get orders => {for (final l in lines) l.orderId}.length;
}

/// The lines grouped by [view] (line-wise: one group a line). Order-wise keeps the oldest order first; customer- and
/// product-wise put the largest pending value first.
List<PendingGroup> pendingGroups(List<PendingOrderLine> lines, PendingView view) {
  if (view == PendingView.line) return [for (final l in lines) PendingGroup('${l.orderNo}:${l.link}', [l])];
  final groups = <String, List<PendingOrderLine>>{};
  for (final l in lines) {
    final key = switch (view) {
      PendingView.order => '${l.orderId}',
      PendingView.customer => l.customer,
      _ => l.productName,
    };
    groups.putIfAbsent(key, () => []).add(l);
  }
  final out = [for (final e in groups.entries) PendingGroup(e.key, e.value)];
  if (view != PendingView.order) out.sort((a, b) => b.value.compareTo(a.value));
  return out;
}

/// Days since the order (0 on its day).
int pendingDays(PendingOrderLine l, DateTime today) =>
    DateTime(today.year, today.month, today.day).difference(DateTime(l.date.year, l.date.month, l.date.day)).inDays;

ReportTable pendingOrdersTable(List<PendingOrderLine> lines, PendingView view, DateTime today) {
  final groups = pendingGroups(lines, view);
  final total = groups.fold<double>(0, (s, g) => s + g.value);
  return switch (view) {
    PendingView.line => ReportTable(
        columns: const [
          ReportColumn('Order No'),
          ReportColumn('Date'),
          ReportColumn('Days', numeric: true, decimals: 0),
          ReportColumn('Customer', flex: 2),
          ReportColumn('Product', flex: 2),
          ReportColumn('Ordered', numeric: true, decimals: 3),
          ReportColumn('Pending', numeric: true, decimals: 3),
          ReportColumn('Rate', numeric: true),
          ReportColumn('Ordered value', numeric: true),
          ReportColumn('Pending value', numeric: true),
        ],
        rows: [
          for (final l in lines)
            [l.orderNo, l.date, pendingDays(l, today), l.customer, l.productName, l.ordered, l.pending, l.rate, l.orderedValue, l.pendingValue],
        ],
        totals: ['Total', null, null, '', '', null, null, null, groups.fold<double>(0, (s, g) => s + g.orderedValue), total],
      ),
    PendingView.order => ReportTable(
        columns: const [
          ReportColumn('Order No'),
          ReportColumn('Date'),
          ReportColumn('Days', numeric: true, decimals: 0),
          ReportColumn('Customer', flex: 2),
          ReportColumn('Lines', numeric: true, decimals: 0),
          ReportColumn('Pending', numeric: true, decimals: 3),
          ReportColumn('Ordered value', numeric: true),
          ReportColumn('Pending value', numeric: true),
        ],
        rows: [
          for (final g in groups)
            [g.lines.first.orderNo, g.lines.first.date, pendingDays(g.lines.first, today), g.lines.first.customer, g.lines.length, g.pending, g.orderedValue, g.value],
        ],
        totals: ['Total', null, null, '', null, null, groups.fold<double>(0, (s, g) => s + g.orderedValue), total],
      ),
    _ => ReportTable(
        columns: [
          ReportColumn(view == PendingView.customer ? 'Customer' : 'Product', flex: 3),
          const ReportColumn('Orders', numeric: true, decimals: 0),
          const ReportColumn('Pending', numeric: true, decimals: 3),
          const ReportColumn('Pending value', numeric: true),
        ],
        rows: [for (final g in groups) [g.key, g.orders, g.pending, g.value]],
        totals: ['Total', null, null, total],
      ),
  };
}

/// Reports › Sales › Pending Sales Orders: what open orders still have to invoice (closed orders left out), for orders
/// dated in the period, line-wise, order-wise, customer-wise or product-wise, with how many days each order has
/// waited. A tap on an order makes its Sales Invoice or opens it.
class PendingSalesOrdersScreen extends ConsumerStatefulWidget {
  const PendingSalesOrdersScreen({super.key});

  @override
  ConsumerState<PendingSalesOrdersScreen> createState() => _PendingSalesOrdersScreenState();
}

class _PendingSalesOrdersScreenState extends ConsumerState<PendingSalesOrdersScreen> {
  PendingView _view = PendingView.line;
  int _reload = 0;

  Future<List<PendingOrderLine>> _load(Period p) async {
    final all = await ref.read(salesOrderRepositoryProvider).pending();
    final from = DateTime(p.from.year, p.from.month, p.from.day), to = DateTime(p.to.year, p.to.month, p.to.day);
    return [for (final l in all) if (!l.date.isBefore(from) && !l.date.isAfter(to)) l];
  }

  Future<void> _openOrder(PendingOrderLine l) async {
    final access = accessOf(ref);
    final action = await showModalBottomSheet<String>(
      context: context,
      builder: (sheet) => SafeArea(
        child: Column(mainAxisSize: MainAxisSize.min, children: [
          ListTile(
            title: Text('Sales Order ${l.orderNo} · ${day(l.date)}', style: const TextStyle(fontWeight: FontWeight.w700)),
            subtitle: Text(l.customer),
          ),
          if (access.can('Sales Invoice', 'add'))
            ListTile(
              key: const Key('pendingMakeInvoice'),
              leading: const Icon(Icons.receipt_long_outlined),
              title: const Text('Make Sales Invoice'),
              subtitle: const Text('With everything this order still has pending'),
              onTap: () => Navigator.pop(sheet, 'invoice'),
            ),
          ListTile(leading: const Icon(Icons.open_in_new), title: const Text('Open the order'), onTap: () => Navigator.pop(sheet, 'open')),
        ]),
      ),
    );
    if (action == null || !mounted) return;
    if (action == 'invoice' && !await ensureCanEnter(context)) return;
    if (!mounted) return;
    await Navigator.of(context).push(MaterialPageRoute(
        builder: (_) => action == 'invoice'
            ? VoucherFormScreen(type: VoucherTypes.salesInvoice, fromOrder: l.orderId)
            : VoucherFormScreen(type: VoucherTypes.salesOrder, id: l.orderId)));
    setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final today = DateTime.now();
    return ReportFrame<List<PendingOrderLine>>(
      title: 'Pending Sales Orders',
      filterKey: _reload,
      filterText: _view == PendingView.line ? '' : _view.label,
      load: _load,
      table: (lines) => pendingOrdersTable(lines, _view, today),
      chart: (lines) => ReportChart('Pending value by customer', [
        for (final g in pendingGroups(lines, PendingView.customer).take(10)) (g.key, g.value),
      ]),
      builder: (context, lines) {
        final theme = Theme.of(context);
        final groups = pendingGroups(lines, _view);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Orders', '${{for (final l in lines) l.orderId}.length}'),
            ('Pending qty', quantity(lines.fold(0.0, (s, l) => s + l.pending))),
            ('Pending value', money(lines.fold(0.0, (s, l) => s + l.pendingValue))),
          ]),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
            child: Wrap(spacing: 6, runSpacing: 4, children: [
              for (final v in PendingView.values)
                ChoiceChip(key: Key('pendingView-${v.name}'), label: Text(v.label), selected: _view == v, onSelected: (_) => setState(() => _view = v)),
            ]),
          ),
          Expanded(
            child: lines.isEmpty
                ? const Center(child: Padding(padding: EdgeInsets.all(24), child: Text('Nothing pending on Sales Orders in this period.')))
                : ListView.separated(
                    padding: const EdgeInsets.fromLTRB(8, 8, 8, 32),
                    itemCount: groups.length,
                    separatorBuilder: (_, _) => const Divider(height: 1),
                    itemBuilder: (context, i) {
                      final g = groups[i];
                      final first = g.lines.first;
                      final days = pendingDays(first, today);
                      final byOrder = _view == PendingView.line || _view == PendingView.order;
                      final String title, subtitle;
                      switch (_view) {
                        case PendingView.line:
                          title = first.productName;
                          subtitle = '${first.orderNo} · ${day(first.date)} · ${first.customer}\n'
                              'Pending ${quantity(first.pending)} of ${quantity(first.ordered)} × ₹${money(first.rate)}'
                              ' · Ordered ₹${money(first.orderedValue)}';
                        case PendingView.order:
                          title = '${first.orderNo} · ${first.customer}';
                          subtitle = '${day(first.date)} · ${g.lines.length} line${g.lines.length == 1 ? '' : 's'} · ${quantity(g.pending)} pending'
                              ' · Ordered ₹${money(g.orderedValue)}';
                        case PendingView.customer || PendingView.product:
                          title = g.key;
                          subtitle = '${g.orders} order${g.orders == 1 ? '' : 's'} · ${quantity(g.pending)} pending';
                      }
                      return ListTile(
                        key: Key('pendingRow-$i'),
                        isThreeLine: _view == PendingView.line,
                        title: Text(title, style: const TextStyle(fontWeight: FontWeight.w600)),
                        subtitle: Text(subtitle),
                        trailing: Column(mainAxisAlignment: MainAxisAlignment.center, crossAxisAlignment: CrossAxisAlignment.end, children: [
                          Text('₹${money(g.value)}', style: const TextStyle(fontWeight: FontWeight.w600)),
                          if (byOrder)
                            Text('$days day${days == 1 ? '' : 's'}',
                                style: theme.textTheme.bodySmall?.copyWith(color: days > 30 ? theme.colorScheme.error : null)),
                        ]),
                        onTap: byOrder ? () => _openOrder(first) : null,
                      );
                    },
                  ),
          ),
        ]);
      },
    );
  }
}

/// Orders waiting for delivery: not marked Delivered and not closed.
List<SalesOrderRow> undelivered(List<SalesOrderRow> rows) => [for (final r in rows) if (!r.delivered && r.status != SalesOrderStatus.closed) r];

/// Days since the order (0 on its day).
int orderDays(SalesOrderRow r, DateTime today) =>
    DateTime(today.year, today.month, today.day).difference(DateTime(r.date.year, r.date.month, r.date.day)).inDays;

/// Pending Delivery by customer: each customer's undelivered orders and their value, the largest first.
List<(String, List<SalesOrderRow>)> deliveryByCustomer(List<SalesOrderRow> rows) {
  final groups = <String, List<SalesOrderRow>>{};
  for (final r in rows) {
    groups.putIfAbsent(r.customer, () => []).add(r);
  }
  double value(List<SalesOrderRow> l) => l.fold(0.0, (s, r) => s + r.net);
  return [for (final e in groups.entries) (e.key, e.value)]..sort((a, b) => value(b.$2).compareTo(value(a.$2)));
}

ReportTable pendingDeliveryTable(List<SalesOrderRow> rows, {required bool byCustomer, required DateTime today}) {
  final total = rows.fold<double>(0, (s, r) => s + r.net);
  if (byCustomer) {
    final groups = deliveryByCustomer(rows);
    return ReportTable(
      columns: const [
        ReportColumn('Customer', flex: 3),
        ReportColumn('Orders', numeric: true, decimals: 0),
        ReportColumn('Oldest (days)', numeric: true, decimals: 0),
        ReportColumn('Value', numeric: true),
      ],
      rows: [
        for (final (name, list) in groups)
          [name, list.length, list.map((r) => orderDays(r, today)).fold<int>(0, (m, d) => d > m ? d : m), list.fold<double>(0, (s, r) => s + r.net)],
      ],
      totals: ['Total', rows.length, null, total],
    );
  }
  return ReportTable(
    columns: const [
      ReportColumn('Order No'),
      ReportColumn('Date'),
      ReportColumn('Days', numeric: true, decimals: 0),
      ReportColumn('Customer', flex: 3),
      ReportColumn('Value', numeric: true),
      ReportColumn('Invoice status'),
      ReportColumn('Invoices'),
    ],
    rows: [for (final r in rows) [r.number, r.date, orderDays(r, today), r.customer, r.net, r.status.label, r.invoices]],
    totals: ['Total', null, null, '', total, '', ''],
  );
}

/// Reports › Sales › Pending Delivery: Sales Orders dated in the period that are not marked Delivered (closed orders
/// left out), oldest first, order-wise or customer-wise, with their value, how many days they have waited and how far
/// they are invoiced. A tap on an order opens its sheet (Mark delivered, Make Sales Invoice, Open...).
class PendingDeliveryScreen extends ConsumerStatefulWidget {
  const PendingDeliveryScreen({super.key});

  @override
  ConsumerState<PendingDeliveryScreen> createState() => _PendingDeliveryScreenState();
}

class _PendingDeliveryScreenState extends ConsumerState<PendingDeliveryScreen> {
  bool _byCustomer = false;
  int _reload = 0;

  Future<List<SalesOrderRow>> _load(Period p) async =>
      undelivered(await ref.read(salesOrderRepositoryProvider).orders(p))..sort((a, b) => a.date.compareTo(b.date));

  @override
  Widget build(BuildContext context) {
    final today = DateTime.now();
    return ReportFrame<List<SalesOrderRow>>(
      title: 'Pending Delivery',
      filterKey: _reload,
      filterText: _byCustomer ? 'Customer-wise' : '',
      load: _load,
      table: (rows) => pendingDeliveryTable(rows, byCustomer: _byCustomer, today: today),
      chart: (rows) => ReportChart('Undelivered value by customer', [
        for (final (name, list) in deliveryByCustomer(rows).take(10)) (name, list.fold<double>(0, (s, r) => s + r.net)),
      ]),
      builder: (context, rows) {
        final theme = Theme.of(context);
        final groups = deliveryByCustomer(rows);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Orders', '${rows.length}'),
            ('Value', money(rows.fold(0.0, (s, r) => s + r.net))),
            ('Over 7 days', '${rows.where((r) => orderDays(r, today) > 7).length}'),
          ]),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 0),
            child: Wrap(spacing: 6, children: [
              ChoiceChip(key: const Key('deliveryView-order'), label: const Text('Order-wise'), selected: !_byCustomer, onSelected: (_) => setState(() => _byCustomer = false)),
              ChoiceChip(key: const Key('deliveryView-customer'), label: const Text('Customer-wise'), selected: _byCustomer, onSelected: (_) => setState(() => _byCustomer = true)),
            ]),
          ),
          Expanded(
            child: rows.isEmpty
                ? const Center(child: Padding(padding: EdgeInsets.all(24), child: Text('Every Sales Order in this period is delivered.')))
                : _byCustomer
                    ? ListView.separated(
                        padding: const EdgeInsets.fromLTRB(8, 8, 8, 32),
                        itemCount: groups.length,
                        separatorBuilder: (_, _) => const Divider(height: 1),
                        itemBuilder: (context, i) {
                          final (name, list) = groups[i];
                          return ListTile(
                            key: Key('deliveryCustomer-$i'),
                            title: Text(name, style: const TextStyle(fontWeight: FontWeight.w600)),
                            subtitle: Text('${list.length} order${list.length == 1 ? '' : 's'}: ${list.map((r) => r.number).join(', ')}'),
                            trailing: Text('₹${money(list.fold(0.0, (s, r) => s + r.net))}', style: const TextStyle(fontWeight: FontWeight.w600)),
                          );
                        },
                      )
                    : ListView.separated(
                        padding: const EdgeInsets.fromLTRB(8, 8, 8, 32),
                        itemCount: rows.length,
                        separatorBuilder: (_, _) => const Divider(height: 1),
                        itemBuilder: (context, i) {
                          final r = rows[i];
                          final days = orderDays(r, today);
                          return ListTile(
                            key: Key('deliveryRow-$i'),
                            title: Text('${r.number} · ${r.customer}', maxLines: 1, overflow: TextOverflow.ellipsis, style: const TextStyle(fontWeight: FontWeight.w600)),
                            subtitle: Padding(
                              padding: const EdgeInsets.only(top: 4),
                              child: Wrap(spacing: 6, runSpacing: 4, crossAxisAlignment: WrapCrossAlignment.center, children: [
                                Text(day(r.date), style: theme.textTheme.bodySmall),
                                StatusChip(r.status.label, statusColor(context, r.status)),
                              ]),
                            ),
                            trailing: Column(mainAxisAlignment: MainAxisAlignment.center, crossAxisAlignment: CrossAxisAlignment.end, children: [
                              Text('₹${money(r.net)}', style: const TextStyle(fontWeight: FontWeight.w600)),
                              Text('$days day${days == 1 ? '' : 's'}',
                                  style: theme.textTheme.bodySmall?.copyWith(color: days > 7 ? theme.colorScheme.error : null)),
                            ]),
                            onTap: () async {
                              if (await showSalesOrder(context, ref, r)) setState(() => _reload++);
                            },
                          );
                        },
                      ),
          ),
        ]);
      },
    );
  }
}
