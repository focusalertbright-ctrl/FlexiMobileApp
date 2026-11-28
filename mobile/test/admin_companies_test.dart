import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/admin/companies_screen.dart';

class FakeCompanies implements AdminCompaniesRepository {
  final changed = <(String, DateTime)>[];
  final now = DateTime.now();

  @override
  Future<List<AdminCompany>> load() async => [
        AdminCompany(id: 'a', name: 'Alpha Traders', ownerEmail: 'alpha@x.in', createdAt: now, trialEndsAt: now.add(const Duration(days: 10)), users: 2),
        AdminCompany(
            id: 'b', name: 'Beta Stores', ownerEmail: 'beta@x.in', createdAt: now, trialEndsAt: now.subtract(const Duration(days: 3)), canWrite: false, status: 'trial_expired'),
        AdminCompany(
            id: 'c', name: 'Gamma', ownerEmail: 'g@x.in', createdAt: now, plan: 'standard', planTitle: 'Standard',
            trialEndsAt: now.subtract(const Duration(days: 40)), periodEnd: now.add(const Duration(days: 20))),
      ];

  @override
  Future<TrialChange> setTrialEnd(String companyId, DateTime date) async {
    changed.add((companyId, date));
    return TrialChange(const RpcResult(ok: true), moved: 1, paidFrom: date);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('every company, filters and search; the trial end date changes', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakeCompanies();
    await tester.pumpWidget(ProviderScope(
      overrides: [adminCompaniesRepositoryProvider.overrideWithValue(repo)],
      child: const MaterialApp(home: CompaniesScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('3 companies'), findsOneWidget);
    expect(find.textContaining('alpha@x.in'), findsOneWidget);
    expect(find.textContaining('Trial ended'), findsOneWidget);
    expect(find.textContaining('Standard, paid till'), findsOneWidget);

    await tester.tap(find.byKey(const Key('companyFilter-readOnly')));
    await tester.pumpAndSettle();
    expect(find.text('1 company'), findsOneWidget);
    expect(find.text('Beta Stores'), findsOneWidget);

    await tester.tap(find.byKey(const Key('companyFilter-all')));
    await tester.enterText(find.byKey(const Key('companySearch')), 'gamma');
    await tester.pumpAndSettle();
    expect(find.text('1 company'), findsOneWidget);
    await tester.enterText(find.byKey(const Key('companySearch')), '');
    await tester.pumpAndSettle();

    await tester.tap(find.text('Alpha Traders'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('changeTrial')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Next'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('trialConfirm')));
    await tester.pumpAndSettle();
    expect(repo.changed.single.$1, 'a');
    expect(find.textContaining('trial now ends'), findsOneWidget);
    expect(find.textContaining('Paid plan now starts'), findsOneWidget);
  });

  test('days left count calendar days; a paid company on an extended trial is on trial', () {
    final now = DateTime.now();
    final tonight = DateTime(now.year, now.month, now.day, 23, 59, 59);
    final today = AdminCompany(id: 'x', name: 'X', createdAt: now, trialEndsAt: tonight);
    expect(today.trialDaysLeft, 0);
    expect(today.planLine, contains('last day'));
    final later = AdminCompany(id: 'y', name: 'Y', createdAt: now, trialEndsAt: tonight.add(const Duration(days: 20)));
    expect(later.trialDaysLeft, 20);
    final paid = AdminCompany(id: 'z', name: 'Z', createdAt: now, plan: 'standard', planTitle: 'Standard', trialEndsAt: tonight.add(const Duration(days: 5)),
        periodEnd: now.subtract(const Duration(days: 1)));
    expect(paid.group, 'trial');
    expect(paid.planLine, startsWith('Trial ends'));
    final renewed = AdminCompany(id: 'r', name: 'R', createdAt: now, plan: 'standard', planTitle: 'Standard', trialEndsAt: now.subtract(const Duration(days: 40)),
        periodEnd: DateTime(2026, 12, 22), paidUntil: DateTime(2027, 1, 22));
    expect(renewed.planLine, 'Standard, paid till 22/01/2027');
  });
}
