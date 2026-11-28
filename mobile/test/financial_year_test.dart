import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/home_screen.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/company/domain/company.dart';

final y2627 = FinancialYear(id: 1, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31));
final y2728 = FinancialYear(id: 3, start: DateTime(2027, 4, 1), end: DateTime(2028, 3, 31));

/// roll_financial_year / set_financial_year in memory: 2027-28 has just been created and made the working year.
class FakeYears implements FinancialYearRepository {
  int current = 3;
  bool rolled = false;
  final selected = <int>[];

  @override
  Future<WorkingYear> load() async {
    final started = rolled ? const <String>[] : ['2027-28'];
    rolled = true;
    return WorkingYear(years: [y2728, y2627], currentId: current, started: started);
  }

  @override
  Future<void> select(int yearId) async {
    selected.add(yearId);
    current = yearId;
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  test('a year is labelled by its dates', () {
    expect(y2627.label, '2026-27');
    expect(FinancialYear(id: 9, start: DateTime(2099, 4, 1), end: DateTime(2100, 3, 31)).label, '2099-00');
    expect(WorkingYear(years: [y2728, y2627], currentId: 1).current, y2627);
    expect(WorkingYear(years: [y2728], currentId: 7).current, isNull);
  });

  testWidgets('a new year is announced, shown on the company card, and the picker switches back to the old one', (tester) async {
    final years = FakeYears();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-mkm', name: 'MKM Industries', role: 'owner')),
        canCreateCompanyProvider.overrideWith((ref) async => false),
        financialYearRepositoryProvider.overrideWithValue(years),
      ],
      child: const MaterialApp(home: HomeScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.text('FY 2027-28'), findsOneWidget);
    expect(find.textContaining('Financial year 2027-28 started'), findsOneWidget);

    await tester.tap(find.byKey(const Key('financialYear')));
    await tester.pumpAndSettle();
    expect(find.text('2026-27'), findsOneWidget);
    await tester.tap(find.text('2026-27'));
    await tester.pumpAndSettle();
    expect(years.selected, [1]);
    expect(find.text('FY 2026-27'), findsOneWidget, reason: 'the card follows the switch');
    expect(find.textContaining('Working in financial year 2026-27'), findsOneWidget);
  });
}
