import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/admin/ai_settings_screen.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/support/support.dart';
import 'package:manishee/features/support/support_screens.dart';

class FakeSupport implements SupportRepository {
  FakeSupport({this.aiEnabled = true, this.replies = const []});

  final bool aiEnabled;
  final List<AssistantReply> replies;
  final asked = <List<ChatMessage>>[];

  @override
  Future<SupportInfo> info() async => SupportInfo(email: 'bhav2selva@gmail.com', aiEnabled: aiEnabled);

  @override
  Future<AssistantReply> ask(List<ChatMessage> conversation) async {
    asked.add(conversation);
    return replies[asked.length - 1];
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class FakeAiSettings implements AiSettingsRepository {
  final saved = <Map<String, Object>>[];

  @override
  Future<AiSettings> load() async => const AiSettings(model: 'openai/gpt-4o-mini', dailyLimit: 30, supportEmail: 'bhav2selva@gmail.com');

  @override
  Future<RpcResult> save({required bool enabled, required String model, required String dailyLimit, required String supportEmail, required String apiKey}) async {
    saved.add({'enabled': enabled, 'model': model, 'dailyLimit': dailyLimit, 'supportEmail': supportEmail, 'apiKey': apiKey});
    if (enabled && apiKey.isEmpty) return RpcResult.fromJson({'ok': false, 'errors': {'apiKey': 'Enter the OpenRouter API key to turn the assistant on.'}});
    return RpcResult.fromJson({'ok': true});
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

Widget app(Widget home, {SupportRepository? support, AiSettingsRepository? ai}) => ProviderScope(
      overrides: [
        if (support != null) supportRepositoryProvider.overrideWithValue(support),
        if (ai != null) aiSettingsRepositoryProvider.overrideWithValue(ai),
        activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-1', name: 'MK Solutions', role: 'owner')),
        accessProvider.overrideWith((ref) async => Access.everything),
      ],
      child: MaterialApp(home: home),
    );

void main() {
  test('the support e-mail carries the company, the user and the app version', () {
    final uri = supportMail('bhav2selva@gmail.com', company: 'MK Solutions', user: 'owner@mk.in');
    expect(uri.scheme, 'mailto');
    expect(uri.path, 'bhav2selva@gmail.com');
    expect(uri.toString(), contains('subject=Flexi-Billing%20Lite%20support%20-%20MK%20Solutions'));
    expect(Uri.decodeComponent(uri.query), contains('Company: MK Solutions\nUser: owner@mk.in\nApp: Flexi-Billing Lite'));
  });

  testWidgets('Help & support: the AI assistant and the e-mail', (tester) async {
    await tester.pumpWidget(app(const SupportScreen(), support: FakeSupport()));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('supportAi')), findsOneWidget);
    expect(find.byKey(const Key('supportEmail')), findsOneWidget);
    expect(find.text('bhav2selva@gmail.com'), findsOneWidget);
  });

  testWidgets('with the assistant off, only the e-mail', (tester) async {
    await tester.pumpWidget(app(const SupportScreen(), support: FakeSupport(aiEnabled: false)));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('supportAi')), findsNothing);
    expect(find.byKey(const Key('supportEmail')), findsOneWidget);
  });

  testWidgets('ask: the answer shows; a refusal shows and is not sent back to the assistant', (tester) async {
    final repo = FakeSupport(replies: const [
      AssistantReply.answer('Go to Entries > Sales > Sales Invoice and tap +.'),
      AssistantReply.refused('You have asked 30 questions today, the most for a day.'),
      AssistantReply.answer('More > Masters > Products > +.'),
    ]);
    await tester.pumpWidget(app(const AssistantScreen(supportEmail: 'bhav2selva@gmail.com'), support: repo));
    await tester.pumpAndSettle();
    expect(find.text(assistantSuggestions.first), findsOneWidget);

    await tester.tap(find.text(assistantSuggestions.first));
    await tester.pumpAndSettle();
    expect(find.text('Go to Entries > Sales > Sales Invoice and tap +.'), findsOneWidget);
    expect(repo.asked.single.map((m) => m.text), [assistantSuggestions.first]);

    await tester.enterText(find.byKey(const Key('askInput')), 'And a product?');
    await tester.tap(find.byKey(const Key('askSend')));
    await tester.pumpAndSettle();
    expect(find.textContaining('the most for a day'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('askInput')), 'Products?');
    await tester.tap(find.byKey(const Key('askSend')));
    await tester.pumpAndSettle();
    expect(find.text('More > Masters > Products > +.'), findsOneWidget);
    final sent = [for (final m in repo.asked.last) if (!m.failed) m.toJson()];
    expect(sent.map((m) => m['role']), ['user', 'assistant', 'user', 'user'], reason: 'the refusal stays on screen only');
    expect(repo.asked.last.where((m) => m.failed), hasLength(1));
  });

  testWidgets('the administrator\'s AI settings: on needs a key; the key is not shown again', (tester) async {
    final repo = FakeAiSettings();
    await tester.pumpWidget(app(const AiSettingsScreen(), ai: repo));
    await tester.pumpAndSettle();
    expect(find.text('openai/gpt-4o-mini'), findsOneWidget);

    await tester.tap(find.byKey(const Key('aiEnabled')));
    await tester.pump();
    await tester.scrollUntilVisible(find.byKey(const Key('saveAi')), 200, scrollable: find.byType(Scrollable).first);
    await tester.tap(find.byKey(const Key('saveAi')));
    await tester.pumpAndSettle();
    expect(find.text('Enter the OpenRouter API key to turn the assistant on.'), findsWidgets, reason: 'under the key, and in the message');
    await tester.pump(const Duration(seconds: 5)); // the message goes
    await tester.pumpAndSettle();

    await tester.scrollUntilVisible(find.byKey(const Key('aiKey')), -200, scrollable: find.byType(Scrollable).first);
    await tester.enterText(find.byKey(const Key('aiKey')), 'sk-or-v1-0123456789abcdef0123456789abcdef');
    await tester.scrollUntilVisible(find.byKey(const Key('saveAi')), 200, scrollable: find.byType(Scrollable).first);
    await tester.tap(find.byKey(const Key('saveAi')));
    await tester.pumpAndSettle();
    expect(repo.saved.last, {
      'enabled': true,
      'model': 'openai/gpt-4o-mini',
      'dailyLimit': '30',
      'supportEmail': 'bhav2selva@gmail.com',
      'apiKey': 'sk-or-v1-0123456789abcdef0123456789abcdef',
    });
    await tester.scrollUntilVisible(find.byKey(const Key('aiKey')), -200, scrollable: find.byType(Scrollable).first);
    expect(find.text('An API key is saved'), findsOneWidget);
    expect(find.text('sk-or-v1-0123456789abcdef0123456789abcdef'), findsNothing);
  });
}
