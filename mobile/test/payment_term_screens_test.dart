import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/payment_term_screens.dart';

/// save_simple_master('paymentterms') in memory: credit days must be a whole number, as the server checks.
class FakeTerms implements PaymentTermRepository {
  final saved = <Map<String, dynamic>>[];

  @override
  Future<PaymentTermInput?> load(int id) async => PaymentTermInput(id: id, name: '30 Days', code: 'P30', creditDays: '30');

  @override
  Future<RpcResult> save(PaymentTermInput input) async {
    final json = input.toJson();
    saved.add(json);
    if (int.tryParse(json['creditDays'] as String) == null) return const RpcResult(ok: false, errors: {'creditDays': 'Enter Credit Days'});
    return RpcResult(ok: true, id: input.id == 0 ? 8 : input.id);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Widget host(FakeTerms repo, ValueChanged<MasterOption?> popped, {int id = 0}) => ProviderScope(
      overrides: [paymentTermRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(
        home: Builder(
          builder: (context) => Scaffold(
            body: Center(
              child: TextButton(
                onPressed: () async =>
                    popped(await Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => PaymentTermFormScreen(id: id)))),
                child: const Text('open'),
              ),
            ),
          ),
        ),
      ),
    );

void main() {
  testWidgets('a new payment term needs its credit days, then returns what was saved', (tester) async {
    final repo = FakeTerms();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('New payment term'), findsOneWidget);
    await tester.enterText(find.widgetWithText(TextFormField, 'Name'), '21 Days ');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(find.text('Enter Credit Days'), findsWidgets);
    expect(result, isNull);

    await tester.enterText(find.widgetWithText(TextFormField, 'Credit days'), '21');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(repo.saved.last, {'id': 0, 'name': '21 Days', 'code': '', 'creditDays': '21', 'isActive': true});
    expect(result?.id, 8);
    expect(result?.name, '21 Days');
  });

  testWidgets('editing a payment term sends its id and every field back', (tester) async {
    final repo = FakeTerms();
    MasterOption? result;
    await tester.pumpWidget(host(repo, (v) => result = v, id: 3));
    await tester.tap(find.text('open'));
    await tester.pumpAndSettle();

    expect(find.text('Edit payment term'), findsOneWidget);
    await tester.enterText(find.widgetWithText(TextFormField, 'Credit days'), '45');
    await tester.tap(find.widgetWithText(FilledButton, 'Save'));
    await tester.pumpAndSettle();
    expect(repo.saved.single, {'id': 3, 'name': '30 Days', 'code': 'P30', 'creditDays': '45', 'isActive': true});
    expect(result?.id, 3);
  });
}
