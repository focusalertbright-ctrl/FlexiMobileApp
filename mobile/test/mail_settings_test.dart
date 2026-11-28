import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/admin/mail_settings_screen.dart';

class FakeMail implements MailSettingsRepository {
  final saved = <(MailSettings, String)>[];
  var tests = 0;

  @override
  Future<MailSettings> load() async => const MailSettings(to: 'bhav2selva@gmail.com', passwordSet: true);

  @override
  Future<RpcResult> save(MailSettings s, String password) async {
    saved.add((s, password));
    return const RpcResult(ok: true);
  }

  @override
  Future<RpcResult> sendTest() async {
    tests++;
    return const RpcResult(ok: true);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('e-mail alerts: the saved password is never shown; blank keeps it; the test saves first', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final mail = FakeMail();
    await tester.pumpWidget(ProviderScope(overrides: [mailSettingsRepositoryProvider.overrideWithValue(mail)], child: const MaterialApp(home: MailSettingsScreen())));
    await tester.pumpAndSettle();
    expect(find.text('bhav2selva@gmail.com'), findsOneWidget);
    expect(find.text('An app password is saved'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('mailFrom')), 'bhav2selva@gmail.com');
    await tester.tap(find.byKey(const Key('mailOnSignup')));
    await tester.scrollUntilVisible(find.byKey(const Key('testMail')), 200, scrollable: find.byType(Scrollable).first);
    await tester.tap(find.byKey(const Key('testMail')));
    await tester.pumpAndSettle();
    final (s, password) = mail.saved.single;
    expect((s.from, s.onSignup, s.onPayment, password), ('bhav2selva@gmail.com', false, true, ''));
    expect(mail.tests, 1);
  });
}
