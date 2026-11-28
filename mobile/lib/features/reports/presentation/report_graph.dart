import 'dart:math' as math;

import 'package:flutter/material.dart';

import '../../../core/format.dart';
import 'report_output.dart';

/// The ways a report's graph can be drawn.
enum ReportGraphType { bar, column, line, pie, doughnut }

extension ReportGraphTypeLook on ReportGraphType {
  String get label => switch (this) {
        ReportGraphType.bar => 'Bar',
        ReportGraphType.column => 'Column',
        ReportGraphType.line => 'Line',
        ReportGraphType.pie => 'Pie',
        ReportGraphType.doughnut => 'Doughnut',
      };

  IconData get icon => switch (this) {
        ReportGraphType.bar => Icons.align_horizontal_left,
        ReportGraphType.column => Icons.bar_chart,
        ReportGraphType.line => Icons.show_chart,
        ReportGraphType.pie => Icons.pie_chart_outline,
        ReportGraphType.doughnut => Icons.donut_large,
      };
}

/// Series colours, distinct in light and dark themes (pie slices and legend).
const reportGraphPalette = [
  Color(0xFF4F46E5), Color(0xFF0EA5E9), Color(0xFF10B981), Color(0xFFF59E0B), Color(0xFFEF4444), Color(0xFF8B5CF6), Color(0xFF14B8A6),
  Color(0xFFF97316), Color(0xFFEC4899), Color(0xFF84CC16), Color(0xFF06B6D4), Color(0xFFA855F7), Color(0xFF22C55E), Color(0xFFEAB308),
  Color(0xFF64748B), Color(0xFF94A3B8),
];

/// A report's graph drawn as [type]: bars (the web's), columns, a line, or a pie / doughnut with a legend.
///
/// [height] sets the plot's height (columns, line, pie). With [width] (the zoom view) columns and lines are drawn that
/// wide instead of in their own sideways scroll, so pinch and drag move the whole graph.
class ReportGraph extends StatelessWidget {
  const ReportGraph(this.chart, {super.key, this.type = ReportGraphType.bar, this.showTitle = true, this.height, this.width});

  final ReportChart chart;
  final ReportGraphType type;
  final bool showTitle;
  final double? height, width;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    if (chart.points.isEmpty) return const Padding(padding: EdgeInsets.all(16), child: Text('Nothing to show.'));
    String value(double v) => chart.isQuantity ? quantity(v) : money(v);
    final plotHeight = height ?? 220;
    final plotWidth = math.max(width ?? 320, chart.points.length * 56.0);
    Widget scrolled(Widget child) =>
        width != null ? child : SingleChildScrollView(scrollDirection: Axis.horizontal, child: child);
    final body = switch (type) {
      ReportGraphType.bar => ReportBars(chart, showTitle: false),
      ReportGraphType.column || ReportGraphType.line => SizedBox(
          height: plotHeight,
          child: scrolled(
            SizedBox(
              width: plotWidth,
              height: plotHeight,
              child: CustomPaint(
                painter: _AxisPainter(
                  chart.points,
                  line: type == ReportGraphType.line,
                  color: theme.colorScheme.primary,
                  negative: theme.colorScheme.error,
                  grid: theme.colorScheme.outlineVariant,
                  text: theme.textTheme.labelSmall!.copyWith(color: theme.colorScheme.onSurfaceVariant),
                  format: value,
                ),
              ),
            ),
          ),
        ),
      ReportGraphType.pie || ReportGraphType.doughnut => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SizedBox(
            height: height ?? 200,
            child: CustomPaint(painter: _PiePainter(chart.points, hole: type == ReportGraphType.doughnut, background: theme.colorScheme.surface)),
          ),
          const SizedBox(height: 8),
          for (var i = 0; i < chart.points.length; i++)
            Padding(
              padding: const EdgeInsets.symmetric(vertical: 2),
              child: Row(children: [
                Container(width: 10, height: 10, decoration: BoxDecoration(color: reportGraphPalette[i % reportGraphPalette.length], shape: BoxShape.circle)),
                const SizedBox(width: 8),
                Expanded(child: Text(chart.points[i].$1, maxLines: 1, overflow: TextOverflow.ellipsis, style: theme.textTheme.bodySmall)),
                Text(_share(chart.points, i), style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                const SizedBox(width: 8),
                SizedBox(width: 92, child: Text(value(chart.points[i].$2), textAlign: TextAlign.right, style: theme.textTheme.bodySmall)),
              ]),
            ),
          if (chart.points.any((p) => p.$2 < 0))
            Padding(
              padding: const EdgeInsets.only(top: 4),
              child: Text('Slices show sizes; negative amounts count by their size.', style: theme.textTheme.labelSmall),
            ),
        ]),
    };
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
      if (showTitle) ...[Text(chart.title, style: theme.textTheme.titleSmall), const SizedBox(height: 8)],
      body,
    ]);
  }

  static String _share(List<(String, double)> points, int i) {
    final total = points.fold(0.0, (s, p) => s + p.$2.abs());
    return total == 0 ? '' : '${(points[i].$2.abs() * 100 / total).toStringAsFixed(1)}%';
  }
}

class _AxisPainter extends CustomPainter {
  _AxisPainter(this.points, {required this.line, required this.color, required this.negative, required this.grid, required this.text, required this.format});

  final List<(String, double)> points;
  final bool line;
  final Color color, negative, grid;
  final TextStyle text;
  final String Function(double) format;

  @override
  void paint(Canvas canvas, Size size) {
    const left = 8.0, bottom = 34.0, top = 18.0;
    final chartHeight = size.height - bottom - top;
    final maxV = points.fold(0.0, (m, p) => math.max(m, p.$2));
    final minV = points.fold(0.0, (m, p) => math.min(m, p.$2));
    final span = (maxV - minV) == 0 ? 1.0 : maxV - minV;
    double y(double v) => top + chartHeight * (maxV - v) / span;
    final step = (size.width - left) / points.length;
    final gridPaint = Paint()
      ..color = grid
      ..strokeWidth = 1;
    // The zero line, and quarter lines.
    for (var k = 0; k <= 4; k++) {
      final yy = top + chartHeight * k / 4;
      canvas.drawLine(Offset(left, yy), Offset(size.width, yy), gridPaint..strokeWidth = .5);
    }
    canvas.drawLine(Offset(left, y(0)), Offset(size.width, y(0)), gridPaint..strokeWidth = 1.2);

    void label(String s, Offset at, {double maxWidth = 52, bool center = true}) {
      final tp = TextPainter(text: TextSpan(text: s, style: text), textDirection: TextDirection.ltr, maxLines: 2, ellipsis: '…')
        ..layout(maxWidth: maxWidth);
      tp.paint(canvas, Offset(center ? at.dx - tp.width / 2 : at.dx, at.dy));
    }

    final path = Path();
    for (var i = 0; i < points.length; i++) {
      final (name, v) = points[i];
      final cx = left + step * i + step / 2;
      if (line) {
        final p = Offset(cx, y(v));
        i == 0 ? path.moveTo(p.dx, p.dy) : path.lineTo(p.dx, p.dy);
      } else {
        final w = math.min(36.0, step * .6);
        final rect = Rect.fromLTRB(cx - w / 2, math.min(y(v), y(0)), cx + w / 2, math.max(y(v), y(0)));
        canvas.drawRRect(RRect.fromRectAndCorners(rect, topLeft: const Radius.circular(3), topRight: const Radius.circular(3)),
            Paint()..color = v < 0 ? negative : color);
      }
      label(name, Offset(cx, size.height - bottom + 4));
    }
    if (line) {
      canvas.drawPath(path, Paint()
        ..color = color
        ..style = PaintingStyle.stroke
        ..strokeWidth = 2.2);
      for (var i = 0; i < points.length; i++) {
        canvas.drawCircle(Offset(left + step * i + step / 2, y(points[i].$2)), 3.2, Paint()..color = points[i].$2 < 0 ? negative : color);
      }
    }
    label('Max ${format(maxV)}', const Offset(left, 0), maxWidth: 220, center: false);
  }

  @override
  bool shouldRepaint(_AxisPainter old) => old.points != points || old.line != line || old.color != color;
}

class _PiePainter extends CustomPainter {
  _PiePainter(this.points, {required this.hole, required this.background});

  final List<(String, double)> points;
  final bool hole;
  final Color background;

  @override
  void paint(Canvas canvas, Size size) {
    final total = points.fold(0.0, (s, p) => s + p.$2.abs());
    if (total == 0) return;
    final r = math.min(size.width, size.height) / 2 - 4;
    final center = Offset(size.width / 2, size.height / 2);
    final rect = Rect.fromCircle(center: center, radius: r);
    var start = -math.pi / 2;
    for (var i = 0; i < points.length; i++) {
      final sweep = 2 * math.pi * points[i].$2.abs() / total;
      canvas.drawArc(rect, start, sweep, true, Paint()..color = reportGraphPalette[i % reportGraphPalette.length]);
      canvas.drawArc(rect, start, sweep, true, Paint()
        ..color = background
        ..style = PaintingStyle.stroke
        ..strokeWidth = 1.5);
      start += sweep;
    }
    if (hole) canvas.drawCircle(center, r * .55, Paint()..color = background);
  }

  @override
  bool shouldRepaint(_PiePainter old) => old.points != points || old.hole != hole;
}
