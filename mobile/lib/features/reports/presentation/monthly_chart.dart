import 'dart:math' as math;

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/format.dart';
import '../../../core/l10n/app_language.dart';
import '../../transactions/domain/voucher_types.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import 'graph_view.dart';

/// Sales and purchases of the working financial year, month by month (April to March): the registers' net, sales (POS
/// bills too) less credit notes and purchases less debit notes (a return in the month it is made). Expenses and profit
/// ([monthlyExpensesProvider], [monthlyProfitProvider]) are read apart, only for those who may see Profit & Loss.
class MonthlyTrade {
  const MonthlyTrade({required this.months, required this.sales, required this.purchases});

  /// The first day of each month of the year.
  final List<DateTime> months;
  final List<double> sales, purchases;

  double get totalSales => sales.fold(0.0, (s, v) => s + v);
  double get totalPurchases => purchases.fold(0.0, (s, v) => s + v);

  /// The registers' rows summed into the year's months: [posBills] added to the sales, [creditNotes] taken off them and
  /// [debitNotes] off the purchases.
  factory MonthlyTrade.of(DateTime yearStart, List<RegisterRow> sales, List<RegisterRow> purchases,
      {List<RegisterRow> posBills = const [], List<RegisterRow> creditNotes = const [], List<RegisterRow> debitNotes = const []}) {
    final months = [for (var i = 0; i < 12; i++) DateTime(yearStart.year, yearStart.month + i, 1)];
    return MonthlyTrade(
      months: months,
      sales: sumIntoMonths(yearStart, [
        for (final r in sales) (r.date, r.net),
        for (final r in posBills) (r.date, r.net),
        for (final r in creditNotes) (r.date, -r.net),
      ]),
      purchases: sumIntoMonths(yearStart, [for (final r in purchases) (r.date, r.net), for (final r in debitNotes) (r.date, -r.net)]),
    );
  }

  /// Dated amounts summed into the 12 months of the year starting [yearStart]; others left out.
  static List<double> sumIntoMonths(DateTime yearStart, Iterable<(DateTime, double)> amounts) {
    final out = List<double>.filled(12, 0);
    for (final (date, amount) in amounts) {
      final i = (date.year - yearStart.year) * 12 + date.month - yearStart.month;
      if (i >= 0 && i < 12) out[i] += amount;
    }
    return out;
  }
}

/// The working financial year's register of one voucher type (by its index): read once and shared by the home
/// screen's graphs while any of them shows it.
final yearRegisterProvider = FutureProvider.autoDispose.family<List<RegisterRow>, int>((ref, voucherType) async {
  final fy = await ref.watch(financialYearProvider.future);
  if (fy == null) return const [];
  return ref.watch(reportRepositoryProvider).register(voucherType, Period(fy.start, fy.end));
});

final monthlyTradeProvider = FutureProvider.autoDispose<MonthlyTrade?>((ref) async {
  final fy = await ref.watch(financialYearProvider.future);
  if (fy == null) return null;
  Future<List<RegisterRow>> year(VoucherType t) => ref.watch(yearRegisterProvider(t.index).future);
  final (sales, posBills, purchases, creditNotes, debitNotes) = await (
    year(VoucherTypes.salesInvoice),
    year(VoucherTypes.pos),
    year(VoucherTypes.purchaseBill),
    year(VoucherTypes.salesReturn),
    year(VoucherTypes.purchaseReturn),
  ).wait;
  return MonthlyTrade.of(fy.start, sales, purchases, posBills: posBills, creditNotes: creditNotes, debitNotes: debitNotes);
});

/// The working year's expenses by month (report_monthly_expenses: Expense, Income/Expense and Trading Expenses
/// accounts, debit less credit), in the months of [MonthlyTrade].
final monthlyExpensesProvider = FutureProvider.autoDispose<List<double>?>((ref) async {
  final fy = await ref.watch(financialYearProvider.future);
  if (fy == null) return null;
  return MonthlyTrade.sumIntoMonths(fy.start, await ref.watch(reportRepositoryProvider).monthlyExpenses(Period(fy.start, fy.end)));
});

/// The working year's profit by month (report_monthly_profit: each month's Profit & Loss; a loss below zero), in the
/// months of [MonthlyTrade].
final monthlyProfitProvider = FutureProvider.autoDispose<List<double>?>((ref) async {
  final fy = await ref.watch(financialYearProvider.future);
  if (fy == null) return null;
  return MonthlyTrade.sumIntoMonths(fy.start, await ref.watch(reportRepositoryProvider).monthlyProfit(Period(fy.start, fy.end)));
});

/// 1.2K, 3.4L, 1.1Cr: an amount short enough for an axis.
String compactAmount(double v) {
  final a = v.abs();
  final sign = v < 0 ? '-' : '';
  if (a >= 1e7) return '$sign${(a / 1e7).toStringAsFixed(a >= 1e8 ? 0 : 1)}Cr';
  if (a >= 1e5) return '$sign${(a / 1e5).toStringAsFixed(a >= 1e6 ? 0 : 1)}L';
  if (a >= 1e3) return '$sign${(a / 1e3).toStringAsFixed(a >= 1e4 ? 0 : 1)}K';
  return '$sign${a.toStringAsFixed(0)}';
}

/// The home screen's card: this year's sales and purchases by month, and with [expenses] the expenses and the profit
/// too, as columns
/// or lines, with the year's totals; each series can be switched off by its chip. Together on one chart, or Separate:
/// a chart of its own for each, on its own scale (a small series is not flattened by a big one).
class MonthlyTradeCard extends ConsumerStatefulWidget {
  const MonthlyTradeCard({super.key, this.expenses = false});

  /// The viewer may see Profit & Loss: the expenses and the profit are shown too.
  final bool expenses;

  @override
  ConsumerState<MonthlyTradeCard> createState() => _MonthlyTradeCardState();
}

class _MonthlyTradeCardState extends ConsumerState<MonthlyTradeCard> {
  bool _line = false;
  bool _separate = false;
  bool _sales = true, _purchases = true, _expenses = true, _profit = true;

  static const salesColor = Color(0xFF16A34A);
  static const purchaseColor = Color(0xFFEA580C);
  static const expenseColor = Color(0xFF7C3AED);
  static const profitColor = Color(0xFF2563EB);

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final data = ref.watch(monthlyTradeProvider);
    return Card(
      margin: EdgeInsets.zero,
      child: Padding(
        padding: const EdgeInsets.fromLTRB(12, 8, 8, 12),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            Expanded(
              child: Text(context.tr(widget.expenses ? 'Sales, purchases, expenses & profit' : 'Sales & purchases by month'),
                  style: theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700)),
            ),
            SegmentedButton<bool>(
              key: const Key('monthlyType'),
              showSelectedIcon: false,
              style: const ButtonStyle(visualDensity: VisualDensity.compact),
              segments: const [
                ButtonSegment(value: false, icon: Icon(Icons.bar_chart, size: 18), tooltip: 'Columns'),
                ButtonSegment(value: true, icon: Icon(Icons.show_chart, size: 18), tooltip: 'Lines'),
              ],
              selected: {_line},
              onSelectionChanged: (v) => setState(() => _line = v.first),
            ),
            IconButton(
              key: const Key('monthlySeparate'),
              tooltip: _separate ? 'Together' : 'Separate',
              isSelected: _separate,
              icon: const Icon(Icons.view_agenda_outlined),
              selectedIcon: const Icon(Icons.view_agenda),
              onPressed: () => setState(() => _separate = !_separate),
            ),
            if (data.value case final value?)
              GraphZoomButton(
                key: const Key('monthlyZoom'),
                title: context.tr(widget.expenses ? 'Sales, purchases, expenses & profit' : 'Sales & purchases by month'),
                builder: (context, viewport) => _zoomed(context, value, viewport),
              ),
          ]),
          const SizedBox(height: 4),
          switch (data) {
            AsyncData(:final value) when value != null => _chart(context, value),
            AsyncData() => const Padding(padding: EdgeInsets.all(16), child: Text('No financial year is set for this company.')),
            AsyncError(:final error) => Padding(padding: const EdgeInsets.all(16), child: Text(errorMessage(error))),
            _ => const SizedBox(height: 120, child: Center(child: CircularProgressIndicator())),
          },
        ]),
      ),
    );
  }

  Widget _chart(BuildContext context, MonthlyTrade value) {
    // Expenses come on their own; until they do (or if they cannot be read) the chart shows sales and purchases.
    final expenses = widget.expenses ? ref.watch(monthlyExpensesProvider).value : null;
    final profit = widget.expenses ? ref.watch(monthlyProfitProvider).value : null;
    final shown = _shown(context, value, expenses, profit);
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
      Wrap(spacing: 8, children: [
        FilterChip(
          key: const Key('monthlySales'),
          avatar: const CircleAvatar(backgroundColor: salesColor, radius: 6),
          label: Text('${context.tr('Sales')} ${money(value.totalSales)}'),
          selected: _sales,
          showCheckmark: false,
          onSelected: (v) => setState(() => _sales = v),
        ),
        FilterChip(
          key: const Key('monthlyPurchases'),
          avatar: const CircleAvatar(backgroundColor: purchaseColor, radius: 6),
          label: Text('${context.tr('Purchases')} ${money(value.totalPurchases)}'),
          selected: _purchases,
          showCheckmark: false,
          onSelected: (v) => setState(() => _purchases = v),
        ),
        if (expenses != null)
          FilterChip(
            key: const Key('monthlyExpenses'),
            avatar: const CircleAvatar(backgroundColor: expenseColor, radius: 6),
            label: Text('${context.tr('Expenses')} ${money(expenses.fold(0.0, (s, v) => s + v))}'),
            selected: _expenses,
            showCheckmark: false,
            onSelected: (v) => setState(() => _expenses = v),
          ),
        if (profit != null)
          FilterChip(
            key: const Key('monthlyProfit'),
            avatar: const CircleAvatar(backgroundColor: profitColor, radius: 6),
            label: Text('${context.tr('Profit')} ${money(profit.fold(0.0, (s, v) => s + v))}'),
            selected: _profit,
            showCheckmark: false,
            onSelected: (v) => setState(() => _profit = v),
          ),
      ]),
      const SizedBox(height: 8),
      MonthlySeriesChart(value.months, shown, line: _line, separate: _separate),
    ]);
  }

  /// The series switched on, with their names and colours.
  List<(String, List<double>, Color)> _shown(BuildContext context, MonthlyTrade value, List<double>? expenses, List<double>? profit) => [
        if (_sales) (context.tr('Sales'), value.sales, salesColor),
        if (_purchases) (context.tr('Purchases'), value.purchases, purchaseColor),
        if (_expenses && expenses != null) (context.tr('Expenses'), expenses, expenseColor),
        if (_profit && profit != null) (context.tr('Profit'), profit, profitColor),
      ];

  /// The zoom view: the series as switched on in the card, each with its year's total, filling the screen.
  Widget _zoomed(BuildContext context, MonthlyTrade value, Size viewport) {
    final expenses = widget.expenses ? ref.read(monthlyExpensesProvider).value : null;
    final profit = widget.expenses ? ref.read(monthlyProfitProvider).value : null;
    return MonthlySeriesChart(value.months, _shown(context, value, expenses, profit), line: _line, separate: _separate, viewport: viewport);
  }
}

/// Series by month (12 values each) as columns or lines: together on one chart with a legend of totals, or [separate]
/// charts each on its own scale. With [viewport] (the zoom view) the charts fill it.
class MonthlySeriesChart extends StatelessWidget {
  const MonthlySeriesChart(this.months, this.series, {super.key, this.line = false, this.separate = false, this.viewport, this.legend = false, this.keyPrefix = 'monthlyChart'});

  final List<DateTime> months;
  final List<(String, List<double>, Color)> series;
  final bool line, separate;
  final Size? viewport;

  /// The series' totals above a together chart (the zoom view and cards without chips show it).
  final bool legend;
  final String keyPrefix;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final text = theme.textTheme.labelSmall!.copyWith(color: theme.colorScheme.onSurfaceVariant, fontSize: viewport == null ? 10 : 12);
    final v = viewport;
    Widget chart(List<(String, List<double>, Color)> shown, double height, Key key) => SizedBox(
          height: height,
          child: CustomPaint(
            key: key,
            size: Size.infinite,
            painter: _MonthlyPainter(months, [for (final (_, values, c) in shown) (values, c)], line: line, grid: theme.colorScheme.outlineVariant, text: text),
          ),
        );
    Widget heading((String, List<double>, Color) s) {
      final (name, values, color) = s;
      return Padding(
        padding: const EdgeInsets.only(top: 8, bottom: 2),
        child: Row(children: [
          CircleAvatar(backgroundColor: color, radius: 5),
          const SizedBox(width: 6),
          Expanded(child: Text(name, style: theme.textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w600))),
          Text(money(values.fold(0.0, (s, x) => s + x)), style: theme.textTheme.labelLarge),
        ]),
      );
    }

    if (!separate) {
      final showLegend = legend || v != null;
      return Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
        if (showLegend)
          Wrap(spacing: 16, runSpacing: 4, children: [
            for (final (name, values, color) in series)
              Row(mainAxisSize: MainAxisSize.min, children: [
                CircleAvatar(backgroundColor: color, radius: 5),
                const SizedBox(width: 6),
                Text('$name ${money(values.fold(0.0, (s, x) => s + x))}', style: theme.textTheme.labelMedium),
              ]),
          ]),
        if (showLegend) const SizedBox(height: 8),
        chart(series, v == null ? 180 : math.max(220.0, v.height - 48 - 20.0 * (series.length / 2).ceil()), Key(keyPrefix)),
      ]);
    }
    final each = v == null ? 130.0 : math.max(180.0, v.height * .45);
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
      for (final s in series) ...[heading(s), chart([s], each, Key('$keyPrefix-${s.$1}'))],
    ]);
  }
}

class _MonthlyPainter extends CustomPainter {
  _MonthlyPainter(this.months, this.series, {required this.line, required this.grid, required this.text});

  final List<DateTime> months;

  /// Each shown series: its 12 months and its colour.
  final List<(List<double>, Color)> series;
  final bool line;
  final Color grid;
  final TextStyle text;

  static const _months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

  @override
  void paint(Canvas canvas, Size size) {
    const left = 34.0, bottom = 18.0, top = 6.0;
    // From the lowest value (0, or a month's loss below it) to the highest.
    final all = [for (final (v, _) in series) ...v];
    final minV = all.fold(0.0, (m, x) => math.min(m, x));
    final maxV = math.max(minV < 0 ? 0.0 : 1.0, all.fold(0.0, (m, x) => math.max(m, x)));
    final range = maxV - minV;
    final h = size.height - bottom - top;
    final step = (size.width - left) / 12;
    double y(double v) => top + h * (maxV - v.clamp(minV, maxV)) / range;
    final zero = y(0);
    final gridPaint = Paint()
      ..color = grid
      ..strokeWidth = .5;
    for (var k = 0; k <= 4; k++) {
      final yy = top + h * k / 4;
      canvas.drawLine(Offset(left, yy), Offset(size.width, yy), gridPaint);
      final tp = TextPainter(text: TextSpan(text: compactAmount(maxV - range * k / 4), style: text), textDirection: TextDirection.ltr)..layout();
      tp.paint(canvas, Offset(left - tp.width - 4, yy - tp.height / 2));
    }
    if (minV < 0) {
      canvas.drawLine(Offset(left, zero), Offset(size.width, zero), Paint()
        ..color = text.color ?? grid
        ..strokeWidth = 1);
    }
    for (var i = 0; i < 12; i++) {
      final tp = TextPainter(text: TextSpan(text: _months[months[i].month - 1], style: text), textDirection: TextDirection.ltr)..layout();
      tp.paint(canvas, Offset(left + step * i + step / 2 - tp.width / 2, size.height - bottom + 3));
    }
    for (var s = 0; s < series.length; s++) {
      final (values, color) = series[s];
      final paint = Paint()..color = color;
      if (line) {
        final path = Path();
        for (var i = 0; i < 12; i++) {
          final p = Offset(left + step * i + step / 2, y(values[i]));
          i == 0 ? path.moveTo(p.dx, p.dy) : path.lineTo(p.dx, p.dy);
          canvas.drawCircle(p, 2.5, paint);
        }
        canvas.drawPath(path, Paint()
          ..color = color
          ..style = PaintingStyle.stroke
          ..strokeWidth = 2);
      } else {
        final w = math.min(10.0, step * .8 / series.length);
        for (var i = 0; i < 12; i++) {
          final x = left + step * i + step / 2 - w * series.length / 2 + w * s;
          final v = values[i];
          if (v == 0) continue;
          // Up from the zero line, or down from it for a loss.
          canvas.drawRRect(
              v > 0
                  ? RRect.fromRectAndCorners(Rect.fromLTRB(x, y(v), x + w - 1, zero), topLeft: const Radius.circular(2), topRight: const Radius.circular(2))
                  : RRect.fromRectAndCorners(Rect.fromLTRB(x, zero, x + w - 1, y(v)),
                      bottomLeft: const Radius.circular(2), bottomRight: const Radius.circular(2)),
              paint);
        }
      }
    }
  }

  @override
  bool shouldRepaint(_MonthlyPainter old) {
    if (old.months != months || old.line != line || old.series.length != series.length) return true;
    for (var i = 0; i < series.length; i++) {
      if (old.series[i].$1 != series[i].$1 || old.series[i].$2 != series[i].$2) return true;
    }
    return false;
  }
}
