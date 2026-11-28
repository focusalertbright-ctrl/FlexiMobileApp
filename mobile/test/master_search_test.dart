import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/master_search.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';

const parties = [
  MasterOption(id: 1, name: 'Arun Traders', code: 'A01'),
  MasterOption(id: 2, name: 'Bala Stores', code: 'B01'),
  MasterOption(id: 3, name: 'Balaji Agencies', code: 'B02'),
];

Future<List<MasterOption>> search(String q) async =>
    parties.where((p) => q.isEmpty || p.name.toLowerCase().contains(q.toLowerCase()) || p.code.toLowerCase().contains(q.toLowerCase())).toList();

Widget host(void Function(MasterOption?) picked) => MaterialApp(
      home: Builder(
        builder: (context) => Scaffold(
          body: Center(
            child: FilledButton(onPressed: () async => picked(await showMasterSearch(context, title: 'Customer', search: search)), child: const Text('open')),
          ),
        ),
      ),
    );

void main() {
  testWidgets('type, arrow down, Enter: the highlighted record is picked', (tester) async {
    MasterOption? result;
    await tester.pumpWidget(host((p) => result = p));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    expect(find.text('Arun Traders'), findsOneWidget, reason: 'the first page shows before typing');

    await tester.enterText(find.byKey(const Key('masterSearchQuery')), 'bal');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    expect(find.text('Arun Traders'), findsNothing);
    expect(find.text('Bala Stores'), findsOneWidget);

    await tester.sendKeyEvent(LogicalKeyboardKey.arrowDown);
    await tester.pump();
    await tester.testTextInput.receiveAction(TextInputAction.search);
    await tester.pumpAndSettle();
    expect(result?.id, 3);
  });

  testWidgets('Enter with one result picks it; Esc closes with nothing', (tester) async {
    MasterOption? result = const MasterOption(id: -1, name: '');
    await tester.pumpWidget(host((p) => result = p));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('masterSearchQuery')), 'A01');
    await tester.pump(const Duration(milliseconds: 300));
    await tester.pumpAndSettle();
    await tester.testTextInput.receiveAction(TextInputAction.search);
    await tester.pumpAndSettle();
    expect(result?.id, 1);

    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    await tester.sendKeyEvent(LogicalKeyboardKey.escape);
    await tester.pumpAndSettle();
    expect(result, isNull);
  });

  testWidgets('New ... opens the master form and picks what it saves; backing out keeps the search open', (tester) async {
    MasterOption? result;
    var saves = [const MasterOption(id: 0, name: ''), const MasterOption(id: 190, name: 'Bhavani')];
    await tester.pumpWidget(MaterialApp(
      home: Builder(
        builder: (context) => Scaffold(
          body: FilledButton(
            onPressed: () async => result = await showMasterSearch(context, title: 'City', search: search, create: (context) async {
              final next = saves.first;
              saves = saves.skip(1).toList();
              return next.id == 0 ? null : next; // the first time the user backs out of the form
            }),
            child: const Text('open'),
          ),
        ),
      ),
    ));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();
    expect(find.text('New city'), findsOneWidget);

    await tester.tap(find.byKey(const Key('masterSearchCreate')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('masterSearchQuery')), findsOneWidget, reason: 'nothing saved: still searching');

    await tester.tap(find.byKey(const Key('masterSearchCreate')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('masterSearchQuery')), findsNothing);
    expect(result?.id, 190);
  });

  test('search text cannot break the PostgREST filter', () {
    expect(searchPattern('a,b(c)*%'), '*a b c*');
  });

  test('RpcResult reads the RPC answers', () {
    expect(RpcResult.fromJson({'ok': true, 'id': 5, 'number': 'TE-1'}).ok, isTrue);
    final r = RpcResult.fromJson({'ok': false, 'errors': {'partyId': 'Please Select Values: Customer'}});
    expect(r.error('partyId'), 'Please Select Values: Customer');
    expect(r.summary, 'Please Select Values: Customer');
    expect(RpcResult.fromJson({'ok': false, 'confirm': 'Do you want to continue?'}).confirm, isNotNull);
  });
}
