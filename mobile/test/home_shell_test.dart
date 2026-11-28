import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/home_screen.dart';
import 'package:manishee/app/menu_catalog.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/reminders/application/reminder_providers.dart';
import 'package:manishee/features/reports/presentation/monthly_chart.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:shared_preferences/shared_preferences.dart';

void main() {
  setUp(() => SharedPreferences.setMockInitialValues({}));

  Future<ProviderContainer> pump(WidgetTester tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-mkm', name: 'MKM Industries', role: 'owner')),
        canCreateCompanyProvider.overrideWith((ref) async => false),
        workingYearProvider.overrideWith((ref) async =>
            WorkingYear(years: [FinancialYear(id: 2, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))], currentId: 2)),
        monthlyTradeProvider.overrideWith((ref) async => null),
        dueRemindersProvider.overrideWith((ref) async => const []),
        recentVouchersProvider.overrideWith((ref) async => [
              (VoucherTypes.salesInvoice, VoucherListItem(id: 7, number: 'SI-7', date: DateTime(2026, 10, 20), party: 'Ravi Stores', net: 1180, status: 0)),
            ]),
      ],
      child: const MaterialApp(home: HomeScreen()),
    ));
    await tester.pumpAndSettle();
    return ProviderScope.containerOf(tester.element(find.byType(HomeScreen)));
  }

  testWidgets('Home: the usual four quick entries, recent entries and the New entry sheet', (tester) async {
    await pump(tester);
    for (final t in QuickEntriesController.usual) {
      expect(find.byKey(Key('quick-entry-${t.index}')), findsOneWidget);
    }
    expect(find.text('Ravi Stores'), findsOneWidget);
    expect(find.text('FY 2026-27'), findsOneWidget);

    await tester.tap(find.byKey(const Key('newEntry')));
    await tester.pumpAndSettle();
    expect(find.byKey(Key('new-${VoucherTypes.journal.index}')), findsOneWidget, reason: 'every entry type is one tap away');
  });

  testWidgets('Entries: pinning puts an entry on Quick entry; back returns to Home', (tester) async {
    final container = await pump(tester);
    await tester.tap(find.byKey(const Key('nav-entries')));
    await tester.pumpAndSettle();
    final estimation = find.byKey(Key('entry-${VoucherTypes.estimation.index}'));
    await tester.tap(find.descendant(of: estimation, matching: find.byTooltip('Add to Quick entry')));
    await tester.pumpAndSettle();
    expect(container.read(quickEntriesProvider).last, VoucherTypes.estimation);

    await tester.binding.handlePopRoute();
    await tester.pumpAndSettle();
    expect(find.byKey(Key('quick-entry-${VoucherTypes.estimation.index}')), findsOneWidget);
  });

  testWidgets('Masters: its own tab between Home and Entries', (tester) async {
    await pump(tester);
    await tester.tap(find.byKey(const Key('nav-masters')));
    await tester.pumpAndSettle();
    for (final m in ['Accounts', 'Products', 'Cities', 'Payment Terms', 'Units', 'Banks', 'Reminders']) {
      expect(find.byKey(Key('master-$m')), findsOneWidget, reason: m);
    }
    expect(find.byKey(const Key('newEntry')), findsNothing);
  });

  testWidgets('Reports: the search narrows the list', (tester) async {
    await pump(tester);
    await tester.tap(find.byKey(const Key('nav-reports')));
    await tester.pumpAndSettle();
    expect(find.text('Profit & Loss'), findsNothing, reason: 'below the fold until searched');
    await tester.enterText(find.byKey(const Key('reportSearch')), 'profit');
    await tester.pumpAndSettle();
    expect(find.text('Profit & Loss'), findsOneWidget);
    expect(find.text('Day Book'), findsNothing);
  });

  test('Quick entry holds eight at most', () async {
    final container = ProviderContainer();
    addTearDown(container.dispose);
    final quick = container.read(quickEntriesProvider.notifier);
    await quick.save(const []);
    for (final t in VoucherTypes.all.take(QuickEntriesController.max)) {
      expect(await quick.toggle(t), isTrue);
    }
    expect(await quick.toggle(VoucherTypes.all.last), isFalse);
    expect(await quick.toggle(VoucherTypes.all.first), isTrue, reason: 'taking one off always works');
    expect(container.read(quickEntriesProvider), hasLength(QuickEntriesController.max - 1));
  });
}
