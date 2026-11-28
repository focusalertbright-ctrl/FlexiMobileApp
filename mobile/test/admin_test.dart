import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/admin/admin_repository.dart';
import 'package:manishee/features/admin/company_data_screen.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/reminders/application/reminder_providers.dart';
import 'package:manishee/features/reminders/data/reminder_repository.dart';
import 'package:manishee/features/reminders/presentation/reminder_screens.dart';

class FakeAdmin implements AdminRepository {
  final calls = <(String, String, String)>[];
  final read = <int>[];

  @override
  Future<RpcResult> delete(String kind, String companyId, String confirm) async {
    calls.add((kind, companyId, confirm));
    return const RpcResult(ok: false, message: 'stopped in the test');
  }

  @override
  Future<void> markRead(Iterable<int> ids) async => read.addAll(ids);

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('the bell tells the platform administrator of companies signing up', (tester) async {
    final admin = FakeAdmin();
    final notices = [AdminNotice(id: 5, companyName: 'New Traders', ownerEmail: 'owner@new.in', createdAt: DateTime(2026, 10, 23))];
    await tester.pumpWidget(ProviderScope(
      overrides: [
        dueRemindersProvider.overrideWith((ref) async => const <Reminder>[]),
        adminNoticesProvider.overrideWith((ref) async => notices),
        adminRepositoryProvider.overrideWithValue(admin),
      ],
      child: MaterialApp(home: Scaffold(appBar: AppBar(actions: const [ReminderBell()]))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('1'), findsOneWidget, reason: 'one new company');
    await tester.tap(find.byKey(const Key('reminderBell')));
    await tester.pumpAndSettle();
    expect(find.text('New companies and payments'), findsOneWidget);
    expect(find.text('New Traders'), findsOneWidget);
    expect(find.textContaining('owner@new.in'), findsOneWidget);
    await tester.tap(find.byKey(const Key('noticesReadAll')));
    await tester.pumpAndSettle();
    expect(admin.read, [5]);
  });

  testWidgets('company data: each delete waits for the company name typed exactly', (tester) async {
    final admin = FakeAdmin();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-1', name: 'CFG Solutions', role: 'owner')),
        adminRepositoryProvider.overrideWithValue(admin),
      ],
      child: const MaterialApp(home: CompanyDataScreen()),
    ));
    for (final kind in ['transactions', 'all', 'company']) {
      await tester.tap(find.byKey(Key('admin-$kind')));
      await tester.pumpAndSettle();
      expect(tester.widget<FilledButton>(find.byKey(const Key('adminConfirm'))).onPressed, isNull, reason: 'nothing typed');
      await tester.enterText(find.byKey(const Key('adminConfirmName')), 'CFG');
      await tester.pump();
      expect(tester.widget<FilledButton>(find.byKey(const Key('adminConfirm'))).onPressed, isNull, reason: 'not the whole name');
      await tester.enterText(find.byKey(const Key('adminConfirmName')), 'CFG Solutions');
      await tester.pump();
      await tester.tap(find.byKey(const Key('adminConfirm')));
      await tester.pumpAndSettle();
      expect(admin.calls.last, (kind, 'c-1', 'CFG Solutions'));
      expect(find.text('stopped in the test'), findsOneWidget, reason: 'the server\'s answer is shown');
      ScaffoldMessenger.of(tester.element(find.byType(CompanyDataScreen))).clearSnackBars();
      await tester.pumpAndSettle();
    }
  });
}
