import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/account/account_deletion.dart';

class FakeDeletion implements AccountDeletionRepository {
  FakeDeletion(this.plan, {this.result = const RpcResult(ok: true)});

  final AccountDeletionInfo plan;
  final RpcResult result;
  int deleted = 0, cleared = 0;

  @override
  Future<AccountDeletionInfo> info() async => plan;

  @override
  Future<RpcResult> delete() async {
    deleted++;
    return result;
  }

  @override
  Future<void> clearLocal() async => cleared++;

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Future<void> pump(WidgetTester tester, FakeDeletion repo) async {
  tester.view.physicalSize = const Size(1080, 2400);
  tester.view.devicePixelRatio = 2.5;
  addTearDown(tester.view.reset);
  await tester.pumpWidget(ProviderScope(
    overrides: [accountDeletionRepositoryProvider.overrideWithValue(repo)],
    child: MaterialApp(
      home: Builder(
        builder: (context) => Scaffold(
          body: Center(
            child: TextButton(
              onPressed: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const DeleteAccountScreen())),
              child: const Text('open'),
            ),
          ),
        ),
      ),
    ),
  ));
  await tester.tap(find.text('open'));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets('an owner: the company is named, DELETE typed, a last confirmation, then deleted and cleared', (tester) async {
    final repo = FakeDeletion(const AccountDeletionInfo(canDelete: true, email: 'owner@x.in', company: 'Alpha Traders', role: 'owner', deletesCompany: true, otherUsers: 2));
    await pump(tester, repo);
    expect(find.textContaining('The company Alpha Traders and everything in it'), findsOneWidget);
    expect(find.textContaining('2 other users'), findsOneWidget);

    final button = find.byKey(const Key('deleteAccount'));
    expect(tester.widget<ButtonStyleButton>(button).onPressed, isNull, reason: 'nothing typed');
    await tester.enterText(find.byKey(const Key('deleteAccountTyped')), 'delete');
    await tester.pump();
    expect(tester.widget<ButtonStyleButton>(button).onPressed, isNull, reason: 'must be DELETE');
    await tester.enterText(find.byKey(const Key('deleteAccountTyped')), 'DELETE');
    await tester.pump();

    await tester.tap(button);
    await tester.pumpAndSettle();
    await tester.tap(find.text('Cancel'));
    await tester.pumpAndSettle();
    expect(repo.deleted, 0);

    await tester.tap(button);
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('deleteAccountConfirm')));
    await tester.pumpAndSettle();
    expect(repo.deleted, 1);
    expect(repo.cleared, 1);
    expect(find.text('open'), findsOneWidget, reason: 'back to the first screen');
    expect(find.text('Your account was deleted.'), findsOneWidget);
  });

  testWidgets('a refusal from the server: nothing cleared, the message shown', (tester) async {
    final repo = FakeDeletion(const AccountDeletionInfo(canDelete: true, email: 'm@x.in', company: 'Beta', role: 'member'),
        result: const RpcResult(ok: false, message: 'Try again.'));
    await pump(tester, repo);
    expect(find.textContaining('Its records stay with the company'), findsOneWidget);
    await tester.enterText(find.byKey(const Key('deleteAccountTyped')), 'DELETE');
    await tester.pump();
    await tester.tap(find.byKey(const Key('deleteAccount')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('deleteAccountConfirm')));
    await tester.pumpAndSettle();
    expect(repo.cleared, 0);
    expect(find.text('Try again.'), findsOneWidget);
  });

  testWidgets('staff and the platform administrator are told why not', (tester) async {
    await pump(tester, FakeDeletion(const AccountDeletionInfo(canDelete: false, reason: 'Ask its owner.')));
    expect(find.byKey(const Key('deleteAccountRefused')), findsOneWidget);
    expect(find.byKey(const Key('deleteAccount')), findsNothing);
  });
}
