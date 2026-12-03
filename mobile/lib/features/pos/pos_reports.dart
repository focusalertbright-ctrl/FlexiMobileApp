import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../company/application/company_providers.dart';
import '../reports/domain/report_models.dart';
import '../reports/presentation/report_frame.dart';
import '../reports/presentation/report_grid.dart';
import '../reports/presentation/report_output.dart';
import '../security/rights.dart';
import '../transactions/domain/voucher_types.dart';
import '../transactions/presentation/voucher_pdf.dart';
import 'package:pdf/pdf.dart';
import 'package:printing/printing.dart';

import '../../core/widgets/print_preview.dart';

import '../transactions/application/voucher_providers.dart';
import 'pos_receipt_pdf.dart';
import 'pos_repository.dart';
import 'pos_screen.dart';

/// Prints a POS bill on the paper of POS Settings: a 3, 4 or 5 inch thermal roll, or A4 (the invoice layout).
/// [preview] false: straight to the phone's print screen (the printer used last is chosen there).
Future<void> printPosBill(BuildContext context, WidgetRef ref, int id, {bool preview = true, bool share = false}) async {
  final messenger = ScaffoldMessenger.of(context);
  try {
    final (v, settings) = await (ref.read(voucherRepositoryProvider).printData(VoucherTypes.pos, id), ref.read(posRepositoryProvider).settings()).wait;
    if (v == null) {
      messenger.showSnackBar(const SnackBar(content: Text('POS bill not found. It may have been deleted.')));
      return;
    }
    final paper = settings.paper;
    final logo = await logoForPrint(ref, pos: true);
    if (!context.mounted) return;
    final format = paper.thermal ? posRollFormat(paper) : PdfPageFormat.a4;
    Future<Uint8List> build(PdfPageFormat _) => paper.thermal ? posReceiptPdf(v, paper, logo: logo) : voucherPdf(VoucherTypes.pos, v, logo: logo);
    if (share) return await sharePdfFile(context, title: 'POS ${v.number}', build: () => build(format));
    if (!preview) {
      await Printing.layoutPdf(name: 'POS ${v.number}', format: format, onLayout: build);
      return;
    }
    // Full screen first, to zoom into; Print or Share from there.
    await showPrintPreview(context, title: 'POS ${v.number}', format: format, build: build);
  } catch (e) {
    messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
  }
}

Period today() {
  final n = DateTime.now();
  final d = DateTime(n.year, n.month, n.day);
  return Period(d, d);
}

/// The POS bills with every value: with taxes (taxable value and each tax) or inclusive (amounts with the tax in).
/// Fitted: a column empty on every bill of the period (no IGST, no card payments...) is left out, on screen, in the
/// PDF and the Excel file alike; the date, bill, customer and net always stay.
ReportTable posBillsTable(List<PosBillRow> rows, {required bool withTaxes}) => withoutEmptyColumns(_posBillsTable(rows, withTaxes: withTaxes), keep: 4, alsoKeep: {
      withTaxes ? 'Net' : 'Amount',
    });

/// [t] without its columns that are empty (or 0) in every row and in the totals; the first [keep] and those labelled
/// [alsoKeep] always stay.
ReportTable withoutEmptyColumns(ReportTable t, {int keep = 0, Set<String> alsoKeep = const {}}) {
  bool empty(Object? v) => v == null || v == '' || (v is num && v == 0);
  final kept = [
    for (var c = 0; c < t.columns.length; c++)
      if (c < keep || alsoKeep.contains(t.columns[c].label) || t.rows.any((r) => c < r.length && !empty(r[c])) ||
          (t.rows.isEmpty && t.totals != null && c < t.totals!.length && !empty(t.totals![c])))
        c,
  ];
  if (kept.length == t.columns.length) return t;
  List<Object?> pick(List<Object?> r) => [for (final c in kept) c < r.length ? r[c] : null];
  return ReportTable(columns: [for (final c in kept) t.columns[c]], rows: [for (final r in t.rows) pick(r)], totals: t.totals == null ? null : pick(t.totals!));
}

ReportTable _posBillsTable(List<PosBillRow> rows, {required bool withTaxes}) => ReportTable(
      columns: [
        const ReportColumn('Date'),
        const ReportColumn('Bill No', flex: 2),
        const ReportColumn('Customer', flex: 3),
        const ReportColumn('Mobile', flex: 2),
        if (withTaxes) ...const [
          ReportColumn('Taxable', numeric: true, flex: 2),
          ReportColumn('CGST', numeric: true, flex: 2),
          ReportColumn('SGST', numeric: true, flex: 2),
          ReportColumn('IGST', numeric: true, flex: 2),
          ReportColumn('Cess', numeric: true, flex: 2),
        ],
        const ReportColumn('Discount', numeric: true, flex: 2),
        ReportColumn(withTaxes ? 'Net' : 'Amount', numeric: true, flex: 2),
        const ReportColumn('Cash', numeric: true, flex: 2),
        const ReportColumn('UPI', numeric: true, flex: 2),
        const ReportColumn('Card', numeric: true, flex: 2),
        const ReportColumn('Others', numeric: true, flex: 2),
        const ReportColumn('Coupon', numeric: true, flex: 2),
        const ReportColumn('Credit', numeric: true, flex: 2),
        const ReportColumn('Points', numeric: true, decimals: 0),
        const ReportColumn('Status'),
      ],
      rows: [
        for (final r in rows)
          [
            r.date,
            r.number,
            r.customer,
            r.mobile,
            if (withTaxes) ...[r.taxable, r.cgst, r.sgst, r.igst, r.cess],
            r.discount == 0 ? null : r.discount,
            r.net,
            r.cash == 0 ? null : r.cash,
            r.upi == 0 ? null : r.upi,
            r.card == 0 ? null : r.card,
            r.other == 0 ? null : r.other,
            r.coupon == 0 ? null : r.coupon,
            r.credit == 0 ? null : r.credit,
            r.earned == 0 ? null : r.earned,
            r.suspended ? 'Suspended' : null,
          ],
      ],
      totals: [
        'Total',
        '${rows.length} bill${rows.length == 1 ? '' : 's'}',
        '',
        '',
        if (withTaxes) ...[
          _sum(rows, (r) => r.taxable),
          _sum(rows, (r) => r.cgst),
          _sum(rows, (r) => r.sgst),
          _sum(rows, (r) => r.igst),
          _sum(rows, (r) => r.cess),
        ],
        _sum(rows, (r) => r.discount),
        _sum(rows, (r) => r.net),
        _sum(rows, (r) => r.cash),
        _sum(rows, (r) => r.upi),
        _sum(rows, (r) => r.card),
        _sum(rows, (r) => r.other),
        _sum(rows, (r) => r.coupon),
        _sum(rows, (r) => r.credit),
        _sum(rows, (r) => r.earned),
        '',
      ],
    );

double _sum<T>(List<T> rows, double Function(T) f) => rows.fold<double>(0, (t, r) => t + f(r));

/// How POS Bills shows the bills: one row each, or summed by day, month, customer or payment mode.
enum PosBillsView {
  bill('Bill-wise'),
  day('Day-wise'),
  month('Month-wise'),
  year('Year-wise'),
  customer('Customer-wise'),
  mode('Payment mode-wise');

  const PosBillsView(this.label);
  final String label;
}

/// What POS Bills keeps of the period's bills: a customer's (exactly, from a summary row), those taking a payment mode,
/// and those whose bill no, customer or mobile has [search].
class PosBillsFilter {
  const PosBillsFilter({this.customer, this.mode, this.search = ''});

  final String? customer;
  final PayMode? mode;
  final String search;

  bool get isEmpty => customer == null && mode == null && search.trim().isEmpty;

  List<PosBillRow> apply(List<PosBillRow> rows) {
    final q = search.trim().toLowerCase();
    if (isEmpty) return rows;
    return [
      for (final r in rows)
        if ((customer == null || r.customer == customer) &&
            (mode == null || posModeAmount(r, mode!) != 0) &&
            (q.isEmpty || r.number.toLowerCase().contains(q) || r.customer.toLowerCase().contains(q) || r.mobile.contains(q)))
          r,
    ];
  }

  String get text => [
        if (customer != null) 'Customer: $customer',
        if (mode != null) 'Paid by: ${mode!.label}',
        if (search.trim().isNotEmpty) 'Search: ${search.trim()}',
      ].join(' · ');
}

/// A bill's amount in one payment mode.
double posModeAmount(PosBillRow r, PayMode m) => switch (m) {
      PayMode.cash => r.cash,
      PayMode.upi => r.upi,
      PayMode.card => r.card,
      PayMode.other => r.other,
      PayMode.coupon => r.coupon,
      PayMode.credit => r.credit,
    };

final _monthFormat = DateFormat('MMM yyyy');

/// The financial year (April to March) a bill falls in, by its first day.
DateTime _yearOf(DateTime d) => DateTime(d.month >= 4 ? d.year : d.year - 1, 4, 1);

/// "2026-27".
String _yearText(DateTime start) => '${start.year}-${'${(start.year + 1) % 100}'.padLeft(2, '0')}';

/// The bills summed by day, month, financial year or customer: one row each, with the bills' count and every value
/// (fitted as the bill-wise table). [keys] gets each row's group (the day, the month's or year's first day or the
/// customer) for drilling down.
ReportTable posBillsSummary(List<PosBillRow> rows, PosBillsView view, {required bool withTaxes, List<Object>? keys}) {
  final groups = <Object, List<PosBillRow>>{};
  for (final r in rows) {
    final Object k = switch (view) {
      PosBillsView.month => DateTime(r.date.year, r.date.month),
      PosBillsView.year => _yearOf(r.date),
      PosBillsView.customer => r.customer,
      _ => DateTime(r.date.year, r.date.month, r.date.day),
    };
    (groups[k] ??= []).add(r);
  }
  final ordered = groups.entries.toList();
  // Customers: the largest buyer first; days, months and years in date order (as the bills come).
  if (view == PosBillsView.customer) ordered.sort((a, b) => _sum(b.value, (r) => r.net).compareTo(_sum(a.value, (r) => r.net)));
  keys?.addAll([for (final e in ordered) e.key]);
  List<Object?> values(List<PosBillRow> g) => [
        g.length,
        if (withTaxes) ...[_sum(g, (r) => r.taxable), _sum(g, (r) => r.cgst), _sum(g, (r) => r.sgst), _sum(g, (r) => r.igst), _sum(g, (r) => r.cess)],
        _sum(g, (r) => r.discount),
        _sum(g, (r) => r.net),
        _sum(g, (r) => r.cash),
        _sum(g, (r) => r.upi),
        _sum(g, (r) => r.card),
        _sum(g, (r) => r.other),
        _sum(g, (r) => r.coupon),
        _sum(g, (r) => r.credit),
        _sum(g, (r) => r.earned),
      ];
  final t = ReportTable(
    columns: [
      ReportColumn(switch (view) { PosBillsView.month => 'Month', PosBillsView.year => 'Year', PosBillsView.customer => 'Customer', _ => 'Date' },
          flex: view == PosBillsView.customer ? 3 : 2),
      const ReportColumn('Bills', numeric: true, decimals: 0),
      if (withTaxes) ...const [
        ReportColumn('Taxable', numeric: true, flex: 2),
        ReportColumn('CGST', numeric: true, flex: 2),
        ReportColumn('SGST', numeric: true, flex: 2),
        ReportColumn('IGST', numeric: true, flex: 2),
        ReportColumn('Cess', numeric: true, flex: 2),
      ],
      const ReportColumn('Discount', numeric: true, flex: 2),
      ReportColumn(withTaxes ? 'Net' : 'Amount', numeric: true, flex: 2),
      const ReportColumn('Cash', numeric: true, flex: 2),
      const ReportColumn('UPI', numeric: true, flex: 2),
      const ReportColumn('Card', numeric: true, flex: 2),
      const ReportColumn('Others', numeric: true, flex: 2),
      const ReportColumn('Coupon', numeric: true, flex: 2),
      const ReportColumn('Credit', numeric: true, flex: 2),
      const ReportColumn('Points', numeric: true, decimals: 0),
    ],
    rows: [
      for (final e in ordered)
        [
          switch (e.key) {
            final DateTime d when view == PosBillsView.month => _monthFormat.format(d),
            final DateTime d when view == PosBillsView.year => _yearText(d),
            final k => k,
          },
          ...values(e.value),
        ],
    ],
    totals: ['Total', ...values(rows)],
  );
  return withoutEmptyColumns(t, keep: 2, alsoKeep: {withTaxes ? 'Net' : 'Amount'});
}

/// The bills' money by payment mode: the bills that took each and how much (Credit: given, not received).
ReportTable posBillsByMode(List<PosBillRow> rows, {List<Object>? keys}) {
  final modes = [for (final m in PayMode.values) if (rows.any((r) => posModeAmount(r, m) != 0)) m];
  keys?.addAll(modes);
  return ReportTable(
    columns: const [ReportColumn('Paid by', flex: 2), ReportColumn('Bills', numeric: true, decimals: 0), ReportColumn('Amount', numeric: true, flex: 2)],
    rows: [
      for (final m in modes) [m.label, rows.where((r) => posModeAmount(r, m) != 0).length, _sum(rows, (r) => posModeAmount(r, m))],
    ],
    totals: ['Received', rows.length, _sum(rows, (r) => r.received)],
  );
}

/// Sales › POS Bills: the approved bills. [suspended]: Sales › Suspended POS Bills, the bills kept out of the accounts
/// until approved (their own report; POS Bills and POS Collection leave them out). View: bill-wise, or summed by day,
/// month, customer or payment mode (a summary row opens its bills); filters: a payment mode, a customer, a search; the
/// taxes apart or inclusive. The filters work on the period's bills as loaded (no reload).
class PosBillsScreen extends ConsumerStatefulWidget {
  const PosBillsScreen({super.key, this.period, this.suspended = false, this.filter = const PosBillsFilter(), this.view = PosBillsView.bill});

  final Period? period;

  /// The view it opens in (a year row opens its year month-wise).
  final PosBillsView view;
  final bool suspended;
  final PosBillsFilter filter;

  @override
  ConsumerState<PosBillsScreen> createState() => _PosBillsScreenState();
}

class _PosBillsScreenState extends ConsumerState<PosBillsScreen> {
  bool _withTaxes = true;
  int _reload = 0;
  late PosBillsView _view = widget.view;
  late PosBillsFilter _filter = widget.filter;
  late final _search = TextEditingController(text: widget.filter.search);

  /// The period last loaded (a day or month row opens its bills within it).
  Period? _period;

  @override
  void dispose() {
    _search.dispose();
    super.dispose();
  }

  ReportTable _table(List<PosBillRow> rows, {List<Object>? keys}) {
    final shown = _filter.apply(rows);
    return switch (_view) {
      PosBillsView.bill => posBillsTable(shown, withTaxes: _withTaxes),
      PosBillsView.mode => posBillsByMode(shown, keys: keys),
      _ => posBillsSummary(shown, _view, withTaxes: _withTaxes, keys: keys),
    };
  }

  ReportChart _chart(List<PosBillRow> rows) {
    final shown = _filter.apply(rows);
    return switch (_view) {
      PosBillsView.month => ReportChart.sum('Net by month', [for (final r in shown) (_monthFormat.format(r.date), r.net)]),
      PosBillsView.year => ReportChart.sum('Net by year', [for (final r in shown) (_yearText(_yearOf(r.date)), r.net)]),
      PosBillsView.customer => ReportChart.top('Net by customer', [for (final r in shown) (r.customer, r.net)]),
      PosBillsView.mode => ReportChart('Amount by payment mode', [
          for (final m in PayMode.values)
            if (shown.any((r) => posModeAmount(r, m) != 0)) (m.label, _sum(shown, (r) => posModeAmount(r, m))),
        ]),
      _ => ReportChart.sum('Net by day', [for (final r in shown) (day(r.date), r.net)]),
    };
  }

  PosBillsFilter _with({Object? customer = _keep, Object? mode = _keep, String? search}) => PosBillsFilter(
        customer: identical(customer, _keep) ? _filter.customer : customer as String?,
        mode: identical(mode, _keep) ? _filter.mode : mode as PayMode?,
        search: search ?? _filter.search,
      );

  /// A summary row: its bills, bill-wise (a day or month in a screen of its own, for its dates).
  void _drill(Object key) {
    switch (key) {
      case final DateTime d:
        final period = _period ?? widget.period ?? today();
        final to = switch (_view) {
          PosBillsView.month => DateTime(d.year, d.month + 1, 0),
          PosBillsView.year => DateTime(d.year + 1, 3, 31),
          _ => d,
        };
        final p = Period(d.isBefore(period.from) ? period.from : d, to.isAfter(period.to) ? period.to : to);
        Navigator.of(context).push(MaterialPageRoute(builder: (_) => PosBillsScreen(period: p, suspended: widget.suspended, filter: _filter,
            view: _view == PosBillsView.year ? PosBillsView.month : PosBillsView.bill)));
      case final String customer:
        setState(() {
          _filter = _with(customer: customer);
          _view = PosBillsView.bill;
        });
      case final PayMode m:
        setState(() {
          _filter = _with(mode: m);
          _view = PosBillsView.bill;
        });
    }
  }

  Future<void> _pickMode() async {
    final picked = await showModalBottomSheet<Object>(
      context: context,
      builder: (sheet) => SafeArea(
        child: Column(mainAxisSize: MainAxisSize.min, children: [
          ListTile(title: Text('Paid by', style: Theme.of(sheet).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700))),
          ListTile(key: const Key('posMode-all'), title: const Text('(all)'), selected: _filter.mode == null, onTap: () => Navigator.pop(sheet, 'all')),
          for (final m in PayMode.values)
            ListTile(key: Key('posMode-${m.key}'), title: Text(m.label), selected: _filter.mode == m, onTap: () => Navigator.pop(sheet, m)),
        ]),
      ),
    );
    if (picked == null || !mounted) return;
    setState(() => _filter = _with(mode: picked is PayMode ? picked : null));
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(posRepositoryProvider);
    return ReportFrame<List<PosBillRow>>(
      title: widget.suspended ? 'Suspended POS Bills' : 'POS Bills',
      filterKey: _reload,
      initialPeriod: widget.period ?? today(),
      initialPreset: widget.period == null ? 'Today' : null,
      load: (p) {
        _period = p;
        return repo.bills(p, suspended: widget.suspended);
      },
      filterText: [_view.label, _withTaxes ? 'With taxes' : 'Inclusive of taxes', if (!_filter.isEmpty) _filter.text].join(' · '),
      table: _table,
      chart: _chart,
      filterBuilder: (context, period) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        Row(children: [
          Expanded(
            child: DropdownButtonFormField<PosBillsView>(
              key: ValueKey('posBillsView-$_view'),
              initialValue: _view,
              isExpanded: true,
              decoration: const InputDecoration(labelText: 'View', border: OutlineInputBorder(), isDense: true),
              items: [for (final v in PosBillsView.values) DropdownMenuItem(value: v, child: Text(v.label, overflow: TextOverflow.ellipsis))],
              onChanged: (v) => setState(() => _view = v ?? PosBillsView.bill),
            ),
          ),
          const SizedBox(width: 8),
          SegmentedButton<bool>(
            key: const Key('posTaxView'),
            showSelectedIcon: false,
            segments: const [ButtonSegment(value: true, label: Text('With taxes')), ButtonSegment(value: false, label: Text('Inclusive'))],
            selected: {_withTaxes},
            onSelectionChanged: (v) => setState(() => _withTaxes = v.first),
          ),
        ]),
        const SizedBox(height: 8),
        TextField(
          key: const Key('posBillsSearch'),
          controller: _search,
          textInputAction: TextInputAction.search,
          decoration: InputDecoration(
            isDense: true,
            border: const OutlineInputBorder(),
            prefixIcon: const Icon(Icons.search),
            hintText: 'Bill no, customer or mobile',
            suffixIcon: _filter.search.isEmpty
                ? null
                : IconButton(
                    tooltip: 'Clear',
                    icon: const Icon(Icons.clear),
                    onPressed: () => setState(() {
                      _search.clear();
                      _filter = _with(search: '');
                    }),
                  ),
          ),
          onChanged: (v) => setState(() => _filter = _with(search: v)),
        ),
        const SizedBox(height: 6),
        Wrap(spacing: 6, runSpacing: 6, children: [
          InputChip(
            key: const Key('posBillsMode'),
            label: Text('Paid by: ${_filter.mode?.label ?? '(all)'}'),
            selected: _filter.mode != null,
            showCheckmark: false,
            onPressed: _pickMode,
            onDeleted: _filter.mode == null ? null : () => setState(() => _filter = _with(mode: null)),
          ),
          if (_filter.customer != null)
            InputChip(
              key: const Key('posBillsCustomer'),
              label: Text('Customer: ${_filter.customer}', overflow: TextOverflow.ellipsis),
              selected: true,
              showCheckmark: false,
              onDeleted: () => setState(() => _filter = _with(customer: null)),
            ),
        ]),
      ]),
      builder: (context, all) {
        final rows = _filter.apply(all);
        final keys = <Object>[];
        final table = _table(all, keys: keys);
        final billWise = _view == PosBillsView.bill;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Bills', '${rows.length}'),
            ('Net', money(_sum(rows, (r) => r.net))),
            ('Tax', money(_sum(rows, (r) => r.tax))),
            ('Received', money(_sum(rows, (r) => r.received))),
            ('Credit', money(_sum(rows, (r) => r.credit))),
          ]),
          Expanded(
            child: ReportGrid(
              table: table,
              hint: !billWise
                  ? 'Tap a row to see its bills'
                  : widget.suspended
                      ? 'Tap a bill to approve, print or delete it'
                      : 'Tap a bill to edit, suspend, print or delete it',
              onTap: (i) async {
                if (!billWise) {
                  if (i < keys.length) _drill(keys[i]);
                  return;
                }
                if (await showPosBill(context, ref, rows[i]) && mounted) setState(() => _reload++);
              },
            ),
          ),
        ]);
      },
    );
  }
}

const _keep = Object();

/// Sales › POS Points Register: the customers by their loyalty points, the most first — earned and used in the
/// period, the balance as on its end, and their bills. Top 10 / 25 / 50 / all; ranked by balance, earned, used or sales;
/// a search by name or mobile.
class PosPointsScreen extends ConsumerStatefulWidget {
  const PosPointsScreen({super.key});

  @override
  ConsumerState<PosPointsScreen> createState() => _PosPointsScreenState();
}

enum PointsRank {
  balance('Balance'),
  earned('Earned'),
  redeemed('Used'),
  sales('Sales');

  const PointsRank(this.label);
  final String label;
}

class _PosPointsScreenState extends ConsumerState<PosPointsScreen> {
  PointsRank _rank = PointsRank.balance;
  int _top = 25;
  String _search = '';

  /// The period last loaded (a customer's bills open for it).
  Period? _period;

  List<PointsRow> _shown(List<PointsRow> all) {
    final q = _search.trim().toLowerCase();
    double by(PointsRow r) => switch (_rank) {
          PointsRank.balance => r.balance,
          PointsRank.earned => r.earned,
          PointsRank.redeemed => r.redeemed,
          PointsRank.sales => r.sales,
        };
    final rows = [
      for (final r in all)
        if (q.isEmpty || r.name.toLowerCase().contains(q) || r.mobile.contains(q)) r,
    ]..sort((a, b) => by(b).compareTo(by(a)));
    return _top > 0 ? rows.take(_top).toList() : rows;
  }

  ReportTable _table(List<PointsRow> all) {
    final rows = _shown(all);
    return ReportTable(
      columns: const [
        ReportColumn('Customer', flex: 3),
        ReportColumn('Mobile', flex: 2),
        ReportColumn('Bills', numeric: true, decimals: 0),
        ReportColumn('Sales', numeric: true, flex: 2),
        ReportColumn('Earned', numeric: true, decimals: 0),
        ReportColumn('Used', numeric: true, decimals: 0),
        ReportColumn('Balance', numeric: true, decimals: 0),
        ReportColumn('Last bill'),
      ],
      rows: [for (final r in rows) [r.name, r.mobile, r.bills, r.sales, r.earned, r.redeemed, r.balance, r.lastBill]],
      totals: [
        'Total',
        '${rows.length} customer${rows.length == 1 ? '' : 's'}',
        rows.fold<int>(0, (t, r) => t + r.bills),
        _sum(rows, (r) => r.sales),
        _sum(rows, (r) => r.earned),
        _sum(rows, (r) => r.redeemed),
        _sum(rows, (r) => r.balance),
        '',
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(posRepositoryProvider);
    return ReportFrame<List<PointsRow>>(
      title: 'POS Points Register',
      load: (p) {
        _period = p;
        return repo.points(p);
      },
      filterText: [
        _top > 0 ? 'Top $_top by ${_rank.label}' : 'All by ${_rank.label}',
        if (_search.trim().isNotEmpty) 'Search: ${_search.trim()}',
      ].join(' · '),
      table: _table,
      chart: (all) => ReportChart('Top customers by ${_rank.label.toLowerCase()}${_rank == PointsRank.sales ? '' : ' (points)'}', [
        for (final r in _shown(all).take(15))
          (r.name, switch (_rank) { PointsRank.balance => r.balance, PointsRank.earned => r.earned, PointsRank.redeemed => r.redeemed, PointsRank.sales => r.sales }),
      ]),
      filterBuilder: (context, period) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        Row(children: [
          Expanded(
            child: DropdownButtonFormField<PointsRank>(
              key: ValueKey('pointsRank-$_rank'),
              initialValue: _rank,
              isExpanded: true,
              decoration: const InputDecoration(labelText: 'Top by', border: OutlineInputBorder(), isDense: true),
              items: [for (final r in PointsRank.values) DropdownMenuItem(value: r, child: Text(r.label))],
              onChanged: (r) => setState(() => _rank = r ?? PointsRank.balance),
            ),
          ),
          const SizedBox(width: 8),
          Expanded(
            child: DropdownButtonFormField<int>(
              key: ValueKey('pointsTop-$_top'),
              initialValue: _top,
              isExpanded: true,
              decoration: const InputDecoration(labelText: 'Show', border: OutlineInputBorder(), isDense: true),
              items: const [
                DropdownMenuItem(value: 10, child: Text('Top 10')),
                DropdownMenuItem(value: 25, child: Text('Top 25')),
                DropdownMenuItem(value: 50, child: Text('Top 50')),
                DropdownMenuItem(value: 0, child: Text('All')),
              ],
              onChanged: (v) => setState(() => _top = v ?? 25),
            ),
          ),
        ]),
        const SizedBox(height: 8),
        TextField(
          key: const Key('pointsSearch'),
          decoration: const InputDecoration(isDense: true, border: OutlineInputBorder(), prefixIcon: Icon(Icons.search), hintText: 'Customer or mobile'),
          onChanged: (v) => setState(() => _search = v),
        ),
      ]),
      builder: (context, all) {
        final rows = _shown(all);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Customers', '${all.length}'),
            ('Earned', quantity(_sum(all, (r) => r.earned))),
            ('Used', quantity(_sum(all, (r) => r.redeemed))),
            ('Balance', quantity(_sum(all, (r) => r.balance))),
          ]),
          Expanded(
            child: ReportGrid(
              table: _table(all),
              hint: 'Tap a customer to see their bills',
              onTap: (i) => Navigator.of(context).push(MaterialPageRoute(
                builder: (_) => PosBillsScreen(period: _period, filter: PosBillsFilter(customer: rows[i].name)),
              )),
            ),
          ),
        ]);
      },
    );
  }
}

/// A POS bill: its values, how it was paid, print, edit (POS Settings › Allow editing saved bills, the POS Edit right:
/// opens it in POS), delete (with its receipts, payments and points). True when it was edited or deleted.
Future<bool> showPosBill(BuildContext context, WidgetRef ref, PosBillRow r) async {
  final access = accessOf(ref);
  final pos = ref.read(posRepositoryProvider);
  // Allow editing saved bills, or a receipt of this bill deleted (Entries › Receipt): open it to pay again.
  final receiptsGone = access.can('Pos', 'edit') && !r.suspended && await pos.receiptsDeleted(r.id);
  final canEdit = access.can('Pos', 'edit') && (receiptsGone || await pos.settings().then((s) => s.allowEdit, onError: (_) => false));
  if (!context.mounted) return false;
  final answer = await showModalBottomSheet<String>(
    context: context,
    isScrollControlled: true,
    builder: (sheet) {
      final theme = Theme.of(sheet);
      Widget line(String label, double v, {bool strong = false}) => v == 0
          ? const SizedBox.shrink()
          : Padding(
              padding: const EdgeInsets.symmetric(vertical: 2),
              child: Row(children: [
                Expanded(child: Text(label, style: strong ? theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w800) : null)),
                Text('₹${money(v)}', style: strong ? theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w800) : null),
              ]),
            );
      return SafeArea(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(20, 0, 20, 16),
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            Row(children: [
              Expanded(child: Text('${r.number} · ${day(r.date)}', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700))),
              if (r.suspended)
                Chip(
                  key: const Key('posBillSuspended'),
                  avatar: const Icon(Icons.pause_circle_outline, size: 18),
                  label: const Text('Suspended'),
                  backgroundColor: theme.colorScheme.tertiaryContainer,
                ),
            ]),
            Text([r.customer, if (r.mobile.isNotEmpty) r.mobile].join(' · '), style: theme.textTheme.bodyMedium),
            const Divider(height: 24),
            line('Taxable', r.taxable),
            line('CGST', r.cgst),
            line('SGST', r.sgst),
            line('IGST', r.igst),
            line('Cess', r.cess),
            line('Discount / points', -r.discount),
            line('Net', r.net, strong: true),
            const Divider(height: 24),
            line('Cash', r.cash),
            line('UPI', r.upi),
            line('Card', r.card),
            line('Others', r.other),
            line('Coupon', r.coupon),
            line('Credit (due)', r.credit),
            line('Change given', r.change),
            if (r.earned > 0 || r.redeemed > 0)
              Text('Points: +${quantity(r.earned)}${r.redeemed > 0 ? ', used ${quantity(r.redeemed)}' : ''}', style: theme.textTheme.bodySmall),
            if (r.suspended)
              Padding(
                padding: const EdgeInsets.only(top: 4),
                child: Text('Out of the accounts and earning no points until it is approved.', style: theme.textTheme.bodySmall),
              ),
            const SizedBox(height: 16),
            // Approve (the POS Edit right): its receipts made again, its points earned.
            if (r.suspended && access.can('Pos', 'edit')) ...[
              FilledButton.icon(
                key: const Key('posApproveBill'),
                onPressed: () async {
                  try {
                    final res = await ref.read(posRepositoryProvider).approveBill(r.id);
                    if (!sheet.mounted) return;
                    if (res.ok) {
                      Navigator.pop(sheet, 'approved');
                    } else {
                      ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(res.summary)));
                    }
                  } catch (e) {
                    if (sheet.mounted) ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(errorMessage(e))));
                  }
                },
                icon: const Icon(Icons.check_circle_outline),
                label: const Text('Approve bill'),
              ),
              const SizedBox(height: 8),
            ],
            if (receiptsGone)
              Padding(
                key: const Key('posReceiptsGone'),
                padding: const EdgeInsets.only(bottom: 8),
                child: Text('A receipt of this bill was deleted. Edit the bill to choose how it was paid again.',
                    style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.error, fontWeight: FontWeight.w600)),
              ),
            if (canEdit) ...[
              FilledButton.icon(
                key: const Key('posEditBill'),
                onPressed: () => Navigator.pop(sheet, 'edit'),
                icon: const Icon(Icons.edit_outlined),
                label: const Text('Edit bill'),
              ),
              const SizedBox(height: 8),
            ],
            // Suspend as it is (the POS Suspend right): out of the accounts, its points taken back, until approved.
            if (!r.suspended && access.can('Pos', 'suspend')) ...[
              OutlinedButton.icon(
                key: const Key('posSuspendBill'),
                style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(48)),
                onPressed: r.redeemed > 0
                    ? null
                    : () async {
                        final sure = await showDialog<bool>(
                          context: sheet,
                          builder: (c) => AlertDialog(
                            title: Text('Suspend ${r.number}?'),
                            content: const Text('It stays out of the accounts and its points are taken back until it is approved.'),
                            actions: [
                              TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
                              FilledButton(key: const Key('posSuspendSure'), onPressed: () => Navigator.pop(c, true), child: const Text('Suspend')),
                            ],
                          ),
                        );
                        if (sure != true || !sheet.mounted) return;
                        try {
                          final res = await ref.read(posRepositoryProvider).suspendBill(r.id);
                          if (!sheet.mounted) return;
                          if (res.ok) {
                            Navigator.pop(sheet, 'suspended');
                          } else {
                            ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(res.summary)));
                          }
                        } catch (e) {
                          if (sheet.mounted) ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(errorMessage(e))));
                        }
                      },
                icon: const Icon(Icons.pause_circle_outline),
                label: Text(r.redeemed > 0 ? 'Used points: cannot be suspended' : 'Suspend bill'),
              ),
              const SizedBox(height: 8),
            ],
            Row(children: [
              if (access.can('Pos', 'print'))
                Expanded(child: _sheetAction(icon: Icons.print_outlined, label: 'Print', onPressed: () => printPosBill(sheet, ref, r.id))),
              if (access.can('Pos', 'print')) const SizedBox(width: 12),
              if (access.can('Pos', 'print'))
                Expanded(
                  child: _sheetAction(
                      key: const Key('posShareBill'), icon: Icons.share_outlined, label: 'Share', onPressed: () => printPosBill(sheet, ref, r.id, share: true)),
                ),
              if (access.can('Pos', 'print') && access.can('Pos', 'delete')) const SizedBox(width: 12),
              if (access.can('Pos', 'delete'))
                Expanded(
                  child: _sheetAction(
                    key: const Key('posDeleteBill'),
                    icon: Icons.delete_outline,
                    label: 'Delete',
                    color: theme.colorScheme.error,
                    onPressed: () async {
                      final sure = await showDialog<bool>(
                        context: sheet,
                        builder: (c) => AlertDialog(
                          title: Text('Delete ${r.number}?'),
                          content: const Text('The bill, its receipts, payments and points are deleted.'),
                          actions: [
                            TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('Cancel')),
                            FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Delete')),
                          ],
                        ),
                      );
                      if (sure != true || !sheet.mounted) return;
                      try {
                        final res = await ref.read(posRepositoryProvider).deleteBill(r.id);
                        if (!sheet.mounted) return;
                        if (res.ok) {
                          Navigator.pop(sheet, 'deleted');
                        } else {
                          ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(res.summary)));
                        }
                      } catch (e) {
                        if (sheet.mounted) ScaffoldMessenger.of(sheet).showSnackBar(SnackBar(content: Text(errorMessage(e))));
                      }
                    },
                  ),
                ),
            ]),
          ]),
        ),
      );
    },
  );
  if (answer == 'edit' && context.mounted) {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => PosScreen(editBillId: r.id)));
    return saved == true;
  }
  if ((answer == 'approved' || answer == 'suspended') && context.mounted) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('${r.number} $answer')));
  }
  return answer == 'deleted' || answer == 'approved' || answer == 'suspended';
}

/// A bill sheet's button: the icon over its label, all of one height, so the labels line up on any phone.
Widget _sheetAction({Key? key, required IconData icon, required String label, required VoidCallback onPressed, Color? color}) => OutlinedButton(
      key: key,
      onPressed: onPressed,
      style: OutlinedButton.styleFrom(
        foregroundColor: color,
        side: color == null ? null : BorderSide(color: color.withValues(alpha: .5)),
        minimumSize: const Size.fromHeight(60),
        padding: const EdgeInsets.symmetric(horizontal: 4, vertical: 8),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
      ),
      child: Column(mainAxisSize: MainAxisSize.min, children: [
        Icon(icon, size: 22),
        const SizedBox(height: 4),
        Text(label, maxLines: 1, overflow: TextOverflow.ellipsis, textAlign: TextAlign.center),
      ]),
    );

/// Sales › POS Collection: what came in by Cash, UPI, Card, Others and Coupon (after the change given back), today
/// unless another period is picked; what was given on Credit apart (not collected). A Receipt made later against a
/// Credit bill counts on the receipt's date, in the mode of the account it was received into.
class PosCollectionScreen extends ConsumerWidget {
  const PosCollectionScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final repo = ref.watch(posRepositoryProvider);
    ReportTable table(List<CollectionRow> rows) => ReportTable(
          columns: const [
            ReportColumn('Date'),
            ReportColumn('Mode', flex: 2),
            ReportColumn('Bills', numeric: true, decimals: 0),
            ReportColumn('Amount', numeric: true, flex: 2),
            ReportColumn('From credit bills', numeric: true, flex: 2),
          ],
          rows: [for (final r in rows) [r.date, r.mode.label, r.bills, r.amount, r.fromCredit == 0 ? null : r.fromCredit]],
          totals: ['Collected', '', null, _sum(rows.where((r) => r.mode.received).toList(), (r) => r.amount), _sum(rows, (r) => r.fromCredit)],
        );
    return ReportFrame<List<CollectionRow>>(
      title: 'POS Collection',
      initialPeriod: today(),
      initialPreset: 'Today',
      load: repo.collection,
      table: table,
      chart: (rows) => ReportChart('Collection by mode', [for (final r in rows) (r.mode.label, r.amount)]),
      builder: (context, rows) {
        final theme = Theme.of(context);
        double of(PayMode m) => _sum(rows.where((r) => r.mode == m).toList(), (r) => r.amount);
        final total = _sum(rows.where((r) => r.mode.received).toList(), (r) => r.amount);
        final fromCredit = _sum(rows, (r) => r.fromCredit);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(12, 12, 12, 4),
            child: Card(
              color: theme.colorScheme.primaryContainer,
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Row(children: [
                  Icon(Icons.account_balance_wallet_outlined, color: theme.colorScheme.onPrimaryContainer),
                  const SizedBox(width: 12),
                  Expanded(child: Text('Collected', style: theme.textTheme.titleMedium?.copyWith(color: theme.colorScheme.onPrimaryContainer))),
                  Text('₹${money(total)}', key: const Key('collectionTotal'),
                      style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w800, color: theme.colorScheme.onPrimaryContainer)),
                ]),
              ),
            ),
          ),
          SummaryTiles([for (final m in PayMode.withAccount) (m.label, money(of(m)))]),
          if (fromCredit > 0)
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 4, 16, 0),
              child: Text('Includes ₹${money(fromCredit)} received against credit bills', key: const Key('collectionFromCredit'),
                  style: theme.textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600)),
            ),
          if (of(PayMode.credit) > 0)
            Padding(
              padding: const EdgeInsets.fromLTRB(16, 4, 16, 0),
              child: Text('On credit (not collected): ₹${money(of(PayMode.credit))}', key: const Key('collectionCredit'),
                  style: theme.textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600)),
            ),
          Expanded(child: ReportGrid(table: table(rows))),
        ]);
      },
    );
  }
}
