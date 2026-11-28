import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/admin/terms_acceptances_screen.dart';
import 'package:manishee/features/auth/application/auth_providers.dart';
import 'package:manishee/features/terms/terms.dart';
import 'package:manishee/features/terms/terms_screen.dart';

/// This phone's acceptance and the server record, in memory.
class FakeTerms implements TermsRepository {
  FakeTerms([this.accepted]);

  String? accepted;
  final recorded = <String>[];

  @override
  Future<String?> acceptedVersion() async => accepted;

  @override
  Future<void> accept() async => accepted = termsVersion;

  @override
  Future<void> recordOnce(String userId) async => recorded.add(userId);
}

Widget app(FakeTerms terms, {String? user}) => ProviderScope(
      overrides: [termsRepositoryProvider.overrideWithValue(terms), currentUserIdProvider.overrideWithValue(user)],
      child: const MaterialApp(home: TermsGate(child: Text('the app'))),
    );

void main() {
  testWidgets('a new phone sees the terms, not the app, and must tick both boxes to continue', (tester) async {
    final terms = FakeTerms();
    await tester.pumpWidget(app(terms));
    await tester.pumpAndSettle();
    expect(find.byType(TermsScreen), findsOneWidget);
    expect(find.text('the app'), findsNothing);

    FilledButton agree() => tester.widget<FilledButton>(find.byKey(const Key('termsAgree')));
    expect(agree().onPressed, isNull);
    await tester.tap(find.byKey(const Key('termsAccept')));
    await tester.pump();
    expect(agree().onPressed, isNull, reason: 'the cloud charges must be agreed too');
    await tester.tap(find.byKey(const Key('termsCharges')));
    await tester.pump();
    await tester.tap(find.byKey(const Key('termsAgree')));
    await tester.pumpAndSettle();

    expect(find.text('the app'), findsOneWidget);
    expect(terms.accepted, termsVersion);
  });

  testWidgets('terms accepted earlier: straight in, and recorded for the signed-in user', (tester) async {
    final terms = FakeTerms(termsVersion);
    await tester.pumpWidget(app(terms, user: 'user-1'));
    await tester.pumpAndSettle();
    expect(find.text('the app'), findsOneWidget);
    expect(terms.recorded, ['user-1']);
  });

  testWidgets('an older version accepted: asked again', (tester) async {
    await tester.pumpWidget(app(FakeTerms('2000-01-01'), user: 'user-1'));
    await tester.pumpAndSettle();
    expect(find.byType(TermsScreen), findsOneWidget);
  });

  adminScreenTests();
}

/// public.admin_terms_acceptances, in memory.
class FakeAcceptances implements TermsAcceptancesRepository {
  FakeAcceptances(this.rows);

  final List<TermsAcceptance> rows;

  @override
  Future<List<TermsAcceptance>> load() async => rows;
}

void adminScreenTests() {
  Widget screen(List<TermsAcceptance> rows) => ProviderScope(
        overrides: [termsAcceptancesRepositoryProvider.overrideWithValue(FakeAcceptances(rows))],
        child: const MaterialApp(home: TermsAcceptancesScreen()),
      );

  testWidgets('Administrator › Accepted terms lists who accepted, with the company and version', (tester) async {
    await tester.pumpWidget(screen([
      TermsAcceptance.fromJson({
        'email': 'owner@alpha.in', 'company': 'Alpha Traders', 'version': termsVersion, 'platform': 'android',
        'appVersion': '0.1.0', 'acceptedAt': '2026-10-30T12:31:56Z',
      }),
    ]));
    await tester.pumpAndSettle();
    expect(find.text('1 acceptance'), findsOneWidget);
    expect(find.text('owner@alpha.in'), findsOneWidget);
    expect(find.textContaining('Alpha Traders'), findsOneWidget);
    expect(find.textContaining('Terms $termsVersion'), findsOneWidget);
  });

  testWidgets('no acceptances yet says so', (tester) async {
    await tester.pumpWidget(screen(const []));
    await tester.pumpAndSettle();
    expect(find.text('No one has accepted the terms yet.'), findsOneWidget);
  });
}
