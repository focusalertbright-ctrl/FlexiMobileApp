import 'dart:math' as math;

import 'package:flutter/material.dart';

import 'report_graph.dart';
import 'report_output.dart';

/// Several graphs at once, the graph-type menu with "Multiple…", and the full-screen zoom view: shared by the reports'
/// graph and the home dashboard's graph cards.

/// The graph types picked for a graph, in the menu's order; never empty (bars when nothing is picked).
List<ReportGraphType> orderedGraphTypes(Set<ReportGraphType> types) {
  final list = [for (final t in ReportGraphType.values) if (types.contains(t)) t];
  return list.isEmpty ? const [ReportGraphType.bar] : list;
}

/// [chart] drawn once for each of [types]: one graph as it is, several one under another, each under its type's name.
/// With [viewport] (the zoom view) each is drawn to fill it: one graph its full height, several most of it each.
class ReportGraphs extends StatelessWidget {
  const ReportGraphs(this.chart, {super.key, required this.types, this.showTitle = true, this.viewport});

  final ReportChart chart;
  final Set<ReportGraphType> types;
  final bool showTitle;
  final Size? viewport;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final list = orderedGraphTypes(types);
    final v = viewport;
    // The zoom view: the title above, the plots filling the rest (several: about two thirds of the screen each).
    final plotHeight = v == null ? null : math.max(200.0, list.length == 1 ? v.height - 60 : v.height * .66);
    Widget graph(ReportGraphType t) => ReportGraph(chart, type: t, showTitle: false, height: plotHeight, width: v?.width);
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, mainAxisSize: MainAxisSize.min, children: [
      if (showTitle) ...[Text(chart.title, style: theme.textTheme.titleSmall), const SizedBox(height: 8)],
      if (list.length == 1)
        graph(list.single)
      else
        for (final (i, t) in list.indexed) ...[
          Padding(
            padding: EdgeInsets.only(top: i == 0 ? 0 : 16, bottom: 6),
            child: Row(children: [
              Icon(t.icon, size: 16, color: theme.colorScheme.primary),
              const SizedBox(width: 6),
              Text(t.label, style: theme.textTheme.labelLarge?.copyWith(fontWeight: FontWeight.w600)),
            ]),
          ),
          KeyedSubtree(key: Key('graphOf-${t.name}'), child: graph(t)),
        ],
    ]);
  }
}

/// The graph-type menu: one type, or "Multiple…" to tick several and see them together.
class GraphTypeButton extends StatelessWidget {
  const GraphTypeButton({super.key, required this.types, required this.onChanged});

  final Set<ReportGraphType> types;
  final ValueChanged<Set<ReportGraphType>> onChanged;

  @override
  Widget build(BuildContext context) {
    final list = orderedGraphTypes(types);
    final single = list.length == 1 ? list.single : null;
    return PopupMenuButton<Object>(
      tooltip: 'Graph type',
      icon: Icon(single?.icon ?? Icons.dashboard_outlined, size: 20),
      onSelected: (v) async {
        if (v is ReportGraphType) {
          onChanged({v});
        } else {
          final picked = await showGraphTypesSheet(context, types);
          if (picked != null) onChanged(picked);
        }
      },
      itemBuilder: (context) => [
        for (final t in ReportGraphType.values)
          PopupMenuItem(
            value: t,
            key: Key('graph-${t.name}'),
            child: ListTile(leading: Icon(t.icon), title: Text(t.label), trailing: single == t ? const Icon(Icons.check, size: 18) : null),
          ),
        const PopupMenuDivider(),
        PopupMenuItem(
          value: 'multiple',
          key: const Key('graph-multiple'),
          child: ListTile(
            leading: const Icon(Icons.dashboard_outlined),
            title: const Text('Multiple…'),
            trailing: single == null ? const Icon(Icons.check, size: 18) : null,
          ),
        ),
      ],
    );
  }
}

/// Ticks the graph types to show together; null when closed without Show.
Future<Set<ReportGraphType>?> showGraphTypesSheet(BuildContext context, Set<ReportGraphType> current) {
  // Opening Multiple from one type: suggest a second one to go with it.
  final start = current.length > 1
      ? {...current}
      : {...current, current.contains(ReportGraphType.pie) ? ReportGraphType.column : ReportGraphType.pie};
  return showModalBottomSheet<Set<ReportGraphType>>(
    context: context,
    showDragHandle: true,
    isScrollControlled: true,
    builder: (context) {
      var picked = start;
      return StatefulBuilder(
        builder: (context, setState) => SafeArea(
          child: SingleChildScrollView(
            child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
              Padding(
                padding: const EdgeInsets.fromLTRB(20, 0, 20, 4),
                child: Text('Show these graphs together', style: Theme.of(context).textTheme.titleMedium),
              ),
              for (final t in ReportGraphType.values)
                CheckboxListTile(
                  key: Key('graphPick-${t.name}'),
                  value: picked.contains(t),
                  secondary: Icon(t.icon),
                  title: Text(t.label),
                  onChanged: (v) => setState(() => picked = v == true ? {...picked, t} : ({...picked}..remove(t))),
                ),
              Padding(
                padding: const EdgeInsets.fromLTRB(16, 8, 16, 12),
                child: FilledButton(
                  key: const Key('graphPickShow'),
                  onPressed: picked.isEmpty ? null : () => Navigator.pop(context, picked),
                  child: Text(picked.length > 1 ? 'Show ${picked.length} graphs' : 'Show'),
                ),
              ),
            ]),
          ),
        ),
      );
    },
  );
}

/// Draws a graph for the space it gets: the screen less margins in the zoom view.
typedef GraphBuilder = Widget Function(BuildContext context, Size viewport);

/// The zoom button: opens [builder]'s graph full screen, to pinch, drag and turn sideways.
class GraphZoomButton extends StatelessWidget {
  const GraphZoomButton({super.key, required this.title, required this.builder});

  final String title;
  final GraphBuilder builder;

  @override
  Widget build(BuildContext context) => IconButton(
        tooltip: 'Zoom',
        icon: const Icon(Icons.zoom_out_map, size: 20),
        onPressed: () => showGraphZoom(context, title: title, builder: builder),
      );
}

/// A graph full screen: pinch to zoom (up to 8×), drag to move, and zoom in / out / reset buttons; turning the phone
/// sideways redraws it to the wider screen.
Future<void> showGraphZoom(BuildContext context, {required String title, required GraphBuilder builder}) => Navigator.of(context)
    .push(MaterialPageRoute<void>(fullscreenDialog: true, builder: (_) => GraphZoomScreen(title: title, builder: builder)));

class GraphZoomScreen extends StatefulWidget {
  const GraphZoomScreen({super.key, required this.title, required this.builder});

  final String title;
  final GraphBuilder builder;

  @override
  State<GraphZoomScreen> createState() => _GraphZoomScreenState();
}

class _GraphZoomScreenState extends State<GraphZoomScreen> {
  static const _minScale = 1.0, _maxScale = 8.0, _pad = 12.0;
  final _transform = TransformationController();
  Size _viewport = Size.zero;

  @override
  void dispose() {
    _transform.dispose();
    super.dispose();
  }

  /// Zooms by [factor] about the middle of the screen, within 1× to 8×.
  void _zoom(double factor) {
    final scale = _transform.value.getMaxScaleOnAxis();
    final f = (scale * factor).clamp(_minScale, _maxScale) / scale;
    final focal = _transform.toScene(_viewport.center(Offset.zero));
    _transform.value = _transform.value.clone()
      ..multiply(Matrix4.translationValues(focal.dx, focal.dy, 0))
      ..multiply(Matrix4.diagonal3Values(f, f, 1))
      ..multiply(Matrix4.translationValues(-focal.dx, -focal.dy, 0));
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: Text(widget.title, maxLines: 1, overflow: TextOverflow.ellipsis), actions: [
        IconButton(key: const Key('zoomOut'), tooltip: 'Zoom out', icon: const Icon(Icons.zoom_out), onPressed: () => _zoom(1 / 1.5)),
        IconButton(key: const Key('zoomIn'), tooltip: 'Zoom in', icon: const Icon(Icons.zoom_in), onPressed: () => _zoom(1.5)),
        IconButton(
            key: const Key('zoomReset'), tooltip: 'Reset', icon: const Icon(Icons.fit_screen_outlined), onPressed: () => _transform.value = Matrix4.identity()),
      ]),
      body: SafeArea(
        child: Column(children: [
          Expanded(
            child: LayoutBuilder(builder: (context, c) {
              _viewport = c.biggest;
              final inner = Size(c.maxWidth - _pad * 2, c.maxHeight - _pad * 2);
              return InteractiveViewer(
                key: const Key('graphZoom'),
                transformationController: _transform,
                // The graph keeps its own size (several graphs run below the screen, dragged into view).
                constrained: false,
                minScale: _minScale,
                maxScale: _maxScale,
                child: ConstrainedBox(
                  constraints: BoxConstraints(minWidth: c.maxWidth, minHeight: c.maxHeight),
                  child: ColoredBox(
                    color: theme.colorScheme.surface,
                    child: Padding(
                      padding: const EdgeInsets.all(_pad),
                      child: Align(
                        alignment: Alignment.topLeft,
                        widthFactor: 1,
                        heightFactor: 1,
                        child: SizedBox(width: inner.width, child: widget.builder(context, inner)),
                      ),
                    ),
                  ),
                ),
              );
            }),
          ),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 4, 16, 8),
            child: Text('Pinch to zoom · drag to move · turn the phone for a wider view',
                textAlign: TextAlign.center, style: theme.textTheme.labelSmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
          ),
        ]),
      ),
    );
  }
}
