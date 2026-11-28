import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/city_screens.dart';

/// save_simple_master('city') in memory: a state is required, as the server checks it.
class FakeCities implements CityRepository {
  final saved = <Map<String, dynamic>>[];

  @override
  Future<CityInput> newCity() async => CityInput(country: const MasterOption(id: 1, name: 'India'));

  @override
  Future<CityInput?> load(int id) async =>
      CityInput(id: id, name: 'Erode', code: 'ED', state: const MasterOption(id: 31, name: 'Tamil Nadu'), country: const MasterOption(id: 1, name: 'India'));

  @override
  Future<RpcResult> save(CityInput input) async {
    final json = input.toJson();
    saved.add(json);
    if (json['stateId'] == 0) return const RpcResult(ok: false, errors: {'stateId': 'Select State'});
    return RpcResult(ok: true, id: input.id == 0 ? 190 : input.id);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

/// The State / Country pickers' searches; not opened here.
class NoLookups implements LookupRepository {
  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Widget host(FakeCities repo, ValueChanged<MasterOption?> popped, {int id = 0}) => ProviderScope(
      overrides: [cityRepositoryProvider.overrideWithValue(repo), lookupRepositoryProvider.overrideWithValue(NoLookups())],
      child: MaterialApp(
        home: Builder(
          builder: (context) => Scaffold(
            body: Center(
              child: TextButton(
                onPressed: () async => popped(await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => CityFormScreen(id: id)))),
                child: const Text('open'),
              ),
            ),
          ),
        ),
      ),
    );

void main() {
  testWidgets('a new city starts in India, shows the server error, and returns the saved city', (tester) async {
    final repo = FakeCities();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('New city'), findsOneWidget);
    expect(find.text('India'), findsOneWidget);
    await tester.enterText(find.widgetWithText(TextFormField, 'City name'), '  Bhavani ');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(find.text('Select State'), findsWidgets, reason: 'the field error and the snack bar');
    expect(repo.saved.single, {'id': 0, 'name': 'Bhavani', 'code': '', 'stateId': 0, 'countryId': 1, 'isActive': true});
    expect(result, isNull);
  });

  testWidgets('editing a city sends its id and every field back', (tester) async {
    final repo = FakeCities();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v, id: 7));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('Edit city'), findsOneWidget);
    expect(find.text('Tamil Nadu'), findsOneWidget);
    await tester.tap(find.byType(Switch));
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(repo.saved.single, {'id': 7, 'name': 'Erode', 'code': 'ED', 'stateId': 31, 'countryId': 1, 'isActive': false});
    expect(result?.id, 7);
    expect(result?.name, 'Erode');
  });
}
