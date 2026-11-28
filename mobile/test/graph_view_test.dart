import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/dashboard_graphs.dart';
import 'package:manishee/features/reports/presentation/graph_view.dart';
import 'package:manishee/features/reports/presentation/monthly_chart.dart';
import 'package:manishee/features/reports/presentation/report_graph.dart';
import 'package:manishee/features/reports/presentation/report_output.dart';
import 'package:manishee/features/security/rights.dart';

const _chart = ReportChart('Sales by customer', [('Alpha Traders', 70800), ('Beta Stores', 41250.5), ('Cash sale', 2950), ('Delta', -1200)]);

/// A role with View on [items] only.
Access _role(List<String> items) => Access(rights: {for (final i in items) entry(i, 'view')});

void main() {
  testWidgets('Multiple: the picked graph types drawn one under another, in the menu order', (tester) async {
    var types = {ReportGraphType.bar};
    await tester.pumpWidget(MaterialApp(
      home: Scaffold(
        body: StatefulBuilder(
          builder: (context, setState) => SingleChildScrollView(
            child: Column(children: [
              GraphTypeButton(key: const Key('type'), types: types, onChanged: (t) => setState(() => types = t)),
              ReportGraphs(_chart, types: types),
            ]),
          ),
        ),
      ),
    ));
    expect(find.byKey(const Key('graphOf-bar')), findsNothing, reason: 'one type: drawn without a type heading');

    await tester.tap(find.byKey(const Key('type')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('graph-multiple')));
    await tester.pumpAndSettle();
    // Opening Multiple from Bar suggests Pie with it; add Line too.
    expect(tester.widget<CheckboxListTile>(find.byKey(const Key('graphPick-bar'))).value, isTrue);
    expect(tester.widget<CheckboxListTile>(find.byKey(const Key('graphPick-pie'))).value, isTrue);
    await tester.tap(find.byKey(const Key('graphPick-line')));
    await tester.pumpAndSettle();
    expect(find.text('Show 3 graphs'), findsOneWidget);
    await tester.tap(find.byKey(const Key('graphPickShow')));
    await tester.pumpAndSettle();

    expect(types, {ReportGraphType.bar, ReportGraphType.line, ReportGraphType.pie});
    for (final t in ['bar', 'line', 'pie']) {
      expect(find.byKey(Key('graphOf-$t')), findsOneWidget);
    }
    final y = [for (final t in ['bar', 'line', 'pie']) tester.getTopLeft(find.byKey(Key('graphOf-$t'))).dy];
    expect(y, orderedEquals([...y]..sort()), reason: 'Bar, then Line, then Pie');

    // Back to one type from the menu.
    await tester.tap(find.byKey(const Key('type')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('graph-column')));
    await tester.pumpAndSettle();
    expect(types, {ReportGraphType.column});
    expect(tester.takeException(), isNull);
  });

  testWidgets('Multiple: unticking every type leaves Show off', (tester) async {
    await tester.pumpWidget(MaterialApp(
      home: Builder(builder: (context) => TextButton(onPressed: () => showGraphTypesSheet(context, {ReportGraphType.column}), child: const Text('open'))),
    ));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('graphPick-column')));
    await tester.tap(find.byKey(const Key('graphPick-pie')));
    await tester.pumpAndSettle();
    expect(tester.widget<FilledButton>(find.byKey(const Key('graphPickShow'))).onPressed, isNull);
  });

  for (final size in [const Size(400, 800), const Size(900, 420)]) {
    testWidgets('zoom: full screen, the graphs fill it, + / − / reset change the scale (${size.width.toInt()}×${size.height.toInt()})', (tester) async {
      tester.view.physicalSize = size;
      tester.view.devicePixelRatio = 1;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(MaterialApp(
        home: Scaffold(
          body: GraphZoomButton(
            title: 'Sales by customer',
            builder: (context, viewport) => ReportGraphs(_chart, types: const {ReportGraphType.column, ReportGraphType.doughnut}, viewport: viewport),
          ),
        ),
      ));
      await tester.tap(find.byType(GraphZoomButton));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('graphZoom')), findsOneWidget);
      // The columns are drawn the screen's width (no sideways scroll of their own inside the zoom view).
      final plot = tester.getSize(find.descendant(of: find.byKey(const Key('graphOf-column')), matching: find.byType(CustomPaint)).first);
      expect(plot.width, greaterThanOrEqualTo(size.width - 24 - 1));
      expect(plot.height, greaterThan(200));

      final viewer = tester.widget<InteractiveViewer>(find.byKey(const Key('graphZoom')));
      double scale() => viewer.transformationController!.value.getMaxScaleOnAxis();
      expect(scale(), 1);
      await tester.tap(find.byKey(const Key('zoomIn')));
      await tester.pump();
      expect(scale(), closeTo(1.5, 1e-9));
      await tester.tap(find.byKey(const Key('zoomIn')));
      await tester.pump();
      expect(scale(), closeTo(2.25, 1e-9));
      await tester.tap(find.byKey(const Key('zoomOut')));
      await tester.pump();
      expect(scale(), closeTo(1.5, 1e-9));
      for (var i = 0; i < 4; i++) {
        await tester.tap(find.byKey(const Key('zoomOut')));
        await tester.pump();
      }
      expect(scale(), closeTo(1, 1e-9), reason: 'not smaller than the screen');
      for (var i = 0; i < 8; i++) {
        await tester.tap(find.byKey(const Key('zoomIn')));
        await tester.pump();
      }
      expect(scale(), closeTo(8, 1e-9), reason: 'at most 8×');
      await tester.tap(find.byKey(const Key('zoomReset')));
      await tester.pump();
      expect(scale(), 1);
      expect(tester.takeException(), isNull);
    });
  }

  testWidgets('zoom of the home monthly graph: together and separate fill the screen', (tester) async {
    final months = [for (var i = 0; i < 12; i++) DateTime(2026, 4 + i, 1)];
    final series = [('Sales', List<double>.filled(12, 1000), Colors.green), ('Purchases', List<double>.filled(12, 600), Colors.orange)];
    await tester.pumpWidget(MaterialApp(home: Scaffold(body: MonthlySeriesChart(months, series, viewport: const Size(760, 360)))));
    expect(tester.getSize(find.byKey(const Key('monthlyChart'))).height, greaterThan(220));
    expect(find.textContaining('Purchases'), findsOneWidget, reason: 'the zoom view shows the totals legend');
    await tester.pumpWidget(MaterialApp(home: Scaffold(body: SingleChildScrollView(child: MonthlySeriesChart(months, series, separate: true, viewport: const Size(760, 360))))));
    expect(find.byKey(const Key('monthlyChart-Sales')), findsOneWidget);
    expect(find.byKey(const Key('monthlyChart-Purchases')), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  group('dashboard graphs', () {
    Future<ProviderContainer> pump(WidgetTester tester, Access access) async {
      await tester.pumpWidget(ProviderScope(
        overrides: [
          accessProvider.overrideWith((ref) async => access),
          topCustomersProvider.overrideWith((ref) async => _chart),
          topItemsProvider.overrideWith((ref) async => const ReportChart('Top selling items (this year)', [('Rice 25kg', 5400), ('Oil 1L', 900)],
              quantityPoints: [('Rice 25kg', 4), ('Oil 1L', 6)])),
          topPointsProvider.overrideWith((ref) async => const ReportChart('Points balance, this year (points)', [('Ravi Kumar', 40), ('Asha', 9)])),
          outstandingByPartyProvider.overrideWith((ref, receivables) async =>
              ReportChart(receivables ? 'Receivables by customer' : 'Payables by supplier', const [('Alpha Traders', 12000), ('Beta Stores', 3000)])),
          monthlyTradeProvider.overrideWith((ref) async => null),
        ],
        child: MaterialApp(
          home: Scaffold(
            body: SingleChildScrollView(child: DashboardGraphsSection(heading: (action) => Row(children: [const Text('Graphs'), action]))),
          ),
        ),
      ));
      await tester.pumpAndSettle();
      return ProviderScope.containerOf(tester.element(find.byType(DashboardGraphsSection)));
    }

    testWidgets('the defaults for a full role: monthly, top customers, top items, top points, receivables', (tester) async {
      await pump(tester, Access.everything);
      for (final g in ['monthly', 'topCustomers', 'topItems', 'topPoints', 'receivables']) {
        expect(find.byKey(Key('dash-$g')), findsOneWidget, reason: g);
      }
      expect(find.byKey(const Key('dash-payables')), findsNothing);
      // Top points sits right under Top selling items, its total in points (no paise).
      expect(tester.getTopLeft(find.byKey(const Key('dash-topPoints'))).dy, greaterThan(tester.getTopLeft(find.byKey(const Key('dash-topItems'))).dy));
      expect(tester.getTopLeft(find.byKey(const Key('dash-topPoints'))).dy, lessThan(tester.getTopLeft(find.byKey(const Key('dash-receivables'))).dy));
      expect(find.descendant(of: find.byKey(const Key('dash-topPoints')), matching: find.text('Total 49')), findsOneWidget);
      expect(find.textContaining('1,13,800.50'), findsOneWidget, reason: "top customers' total, Delta's -1,200 taken off");
      // Top items has quantities: Value / Quantity.
      await tester.tap(find.descendant(of: find.byKey(const Key('dash-topItems')), matching: find.text('Quantity')));
      await tester.pumpAndSettle();
      expect(find.descendant(of: find.byKey(const Key('dash-topItems')), matching: find.textContaining('10')), findsWidgets);
      expect(tester.takeException(), isNull);
    });

    testWidgets('a role sees only the graphs of the reports it may open, and Edit offers only those', (tester) async {
      await pump(tester, _role(['Receivables', 'Payables']));
      expect(find.byKey(const Key('dash-receivables')), findsOneWidget);
      expect(find.byKey(const Key('dash-monthly')), findsNothing);
      expect(find.byKey(const Key('dash-topCustomers')), findsNothing);

      await tester.tap(find.byKey(const Key('editGraphs')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('pickGraph-receivables')), findsOneWidget);
      expect(find.byKey(const Key('pickGraph-payables')), findsOneWidget);
      expect(find.byKey(const Key('pickGraph-topCustomers')), findsNothing);
      await tester.tap(find.byKey(const Key('pickGraph-payables')));
      await tester.pumpAndSettle();
      await tester.tapAt(const Offset(10, 10)); // close the sheet
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('dash-payables')), findsOneWidget);
    });

    testWidgets('a role with no graph report: no Graphs section at all', (tester) async {
      await pump(tester, _role(['Sales Invoice']));
      expect(find.text('Graphs'), findsNothing);
    });

    testWidgets('Edit keeps the graphs a role cannot see, for another user of the phone', (tester) async {
      final c = await pump(tester, _role(['Receivables']));
      await tester.tap(find.byKey(const Key('editGraphs')));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('pickGraph-receivables')));
      await tester.pumpAndSettle();
      expect(c.read(dashboardGraphsProvider), [DashboardGraph.monthly, DashboardGraph.topCustomers, DashboardGraph.topItems, DashboardGraph.topPoints]);
    });

    testWidgets('a dashboard card: graph type, Multiple and zoom', (tester) async {
      await pump(tester, Access.everything);
      final card = find.byKey(const Key('dash-topCustomers'));
      await tester.tap(find.byKey(const Key('dashType-topCustomers')));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('graph-multiple')));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('graphPickShow')));
      await tester.pumpAndSettle();
      expect(find.descendant(of: card, matching: find.byKey(const Key('graphOf-bar'))), findsOneWidget);
      expect(find.descendant(of: card, matching: find.byKey(const Key('graphOf-pie'))), findsOneWidget);
      await tester.ensureVisible(find.byKey(const Key('dashZoom-topCustomers')));
      await tester.tap(find.byKey(const Key('dashZoom-topCustomers')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('graphZoom')), findsOneWidget);
      expect(find.byKey(const Key('graphOf-pie')), findsOneWidget, reason: 'the zoom view shows the same graphs');
      expect(tester.takeException(), isNull);
    });
  });
}
