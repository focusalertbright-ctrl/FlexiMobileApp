import 'dart:convert';
import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/widgets/print_preview.dart';

// A 1 x 1 PNG, standing in for each rendered page.
final page = base64Decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=');

void main() {
  testWidgets('the print preview: every page, zoom in and out, back to fit, then print or share', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(MaterialApp(
      home: Builder(
        builder: (context) => Scaffold(
          body: TextButton(
            onPressed: () => showPrintPreview(context,
                title: 'Sales Invoice SI-0001', build: (_) async => Uint8List.fromList([1, 2, 3]), rasterize: (_) => Stream.fromIterable([page, page])),
            child: const Text('print'),
          ),
        ),
      ),
    ));
    await tester.tap(find.text('print'));
    await tester.pumpAndSettle();

    expect(find.text('Sales Invoice SI-0001'), findsOneWidget);
    expect(find.byKey(const Key('previewPage-0')), findsOneWidget);
    expect(find.byKey(const Key('previewPage-1')), findsOneWidget);
    expect(find.text('2 pages'), findsOneWidget);
    expect(find.text('100%'), findsOneWidget);

    await tester.tap(find.byKey(const Key('zoomIn')));
    await tester.pump();
    expect(find.text('150%'), findsOneWidget);
    await tester.tap(find.byKey(const Key('zoomIn')));
    await tester.pump();
    expect(find.text('225%'), findsOneWidget);
    await tester.tap(find.byKey(const Key('zoomFit')));
    await tester.pump();
    expect(find.text('100%'), findsOneWidget);

    expect(tester.widget<IconButton>(find.byKey(const Key('previewPrint'))).onPressed, isNotNull);
    expect(tester.widget<IconButton>(find.byKey(const Key('previewShare'))).onPressed, isNotNull);
  });
}
