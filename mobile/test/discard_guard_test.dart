import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/widgets/discard_guard.dart';

void main() {
  Future<void> open(WidgetTester tester, bool Function() dirty) async {
    await tester.pumpWidget(MaterialApp(
      home: Builder(
        builder: (context) => Scaffold(
          body: TextButton(
            onPressed: () => Navigator.of(context).push(MaterialPageRoute<void>(
              builder: (_) => DiscardGuard(
                isDirty: dirty,
                title: 'Discard this sales invoice?',
                child: Scaffold(appBar: AppBar(title: const Text('Sales Invoice')), body: const Text('form')),
              ),
            )),
            child: const Text('open'),
          ),
        ),
      ),
    ));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    expect(find.text('form'), findsOneWidget);
  }

  testWidgets('nothing changed: Back leaves at once', (tester) async {
    await open(tester, () => false);
    await tester.tap(find.byType(BackButton));
    await tester.pumpAndSettle();
    expect(find.text('form'), findsNothing);
    expect(find.text('Discard this sales invoice?'), findsNothing);
  });

  testWidgets('changed: the arrow asks; Keep editing stays, Discard leaves', (tester) async {
    await open(tester, () => true);
    await tester.tap(find.byType(BackButton));
    await tester.pumpAndSettle();
    expect(find.text('Discard this sales invoice?'), findsOneWidget);
    await tester.tap(find.byKey(const Key('discardKeep')));
    await tester.pumpAndSettle();
    expect(find.text('form'), findsOneWidget, reason: 'Keep editing stays on the form');

    await tester.tap(find.byType(BackButton));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('discardConfirm')));
    await tester.pumpAndSettle();
    expect(find.text('form'), findsNothing);
  });

  testWidgets("changed: the phone's Back asks too", (tester) async {
    await open(tester, () => true);
    await tester.binding.handlePopRoute(); // the system Back button / gesture
    await tester.pumpAndSettle();
    expect(find.text('Discard this sales invoice?'), findsOneWidget);
    await tester.tap(find.byKey(const Key('discardConfirm')));
    await tester.pumpAndSettle();
    expect(find.text('form'), findsNothing);
  });

  testWidgets('dirty is read when Back is pressed, not when the screen was built', (tester) async {
    var dirty = false;
    await open(tester, () => dirty);
    dirty = true; // typed into a field that does not rebuild the screen
    await tester.tap(find.byType(BackButton));
    await tester.pumpAndSettle();
    expect(find.text('Discard this sales invoice?'), findsOneWidget);
  });
}
