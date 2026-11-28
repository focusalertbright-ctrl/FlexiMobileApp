import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/unit_screens.dart';

/// save_simple_master('unit') in memory: decimal places 0 - 6 (blank = 0), as the server checks.
class FakeUnits implements UnitRepository {
  final saved = <Map<String, dynamic>>[];

  @override
  Future<UnitInput?> load(int id) async => UnitInput(id: id, name: 'Kgs', code: 'KG', decimalPoints: '3');

  @override
  Future<RpcResult> save(UnitInput input) async {
    final json = input.toJson();
    saved.add(json);
    final places = (json['decimalPoints'] as String).isEmpty ? 0 : int.tryParse(json['decimalPoints'] as String);
    if (places == null || places > 6) return const RpcResult(ok: false, errors: {'decimalPoints': 'Decimal Points must be a whole number from 0 to 6'});
    return RpcResult(ok: true, id: input.id == 0 ? 40 : input.id);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Widget host(FakeUnits repo, ValueChanged<MasterOption?> popped, {int id = 0}) => ProviderScope(
      overrides: [unitRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(
        home: Builder(
          builder: (context) => Scaffold(
            body: Center(
              child: TextButton(
                onPressed: () async => popped(await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => UnitFormScreen(id: id)))),
                child: const Text('open'),
              ),
            ),
          ),
        ),
      ),
    );

void main() {
  testWidgets('a new unit refuses 7 decimal places, then saves with them blank and returns it', (tester) async {
    final repo = FakeUnits();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('New unit'), findsOneWidget);
    await tester.enterText(find.widgetWithText(TextFormField, 'Name'), 'Box');
    await tester.enterText(find.widgetWithText(TextFormField, 'Decimal places (0 - 6)'), '7');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(find.text('Decimal Points must be a whole number from 0 to 6'), findsWidgets);
    expect(result, isNull);

    await tester.enterText(find.widgetWithText(TextFormField, 'Decimal places (0 - 6)'), '');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(repo.saved.last, {'id': 0, 'name': 'Box', 'code': '', 'decimalPoints': '', 'isActive': true});
    expect(result?.id, 40);
    expect(result?.name, 'Box');
  });

  testWidgets('editing a unit sends its id and every field back', (tester) async {
    final repo = FakeUnits();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v, id: 5));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('Edit unit'), findsOneWidget);
    await tester.tap(find.byType(Switch));
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(repo.saved.single, {'id': 5, 'name': 'Kgs', 'code': 'KG', 'decimalPoints': '3', 'isActive': false});
    expect(result?.id, 5);
  });
}
