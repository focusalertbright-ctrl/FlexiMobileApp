import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart' as company;
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  final years = [
    company.FinancialYear(id: 3, start: DateTime(2027, 4, 1), end: DateTime(2028, 3, 31)),
    company.FinancialYear(id: 2, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31)),
  ];

  test('the reports and the home chart follow the working year when it is switched', () async {
    var current = 3;
    final container = ProviderContainer(overrides: [
      workingYearProvider.overrideWith((ref) async => company.WorkingYear(years: years, currentId: current)),
    ]);
    addTearDown(container.dispose);

    final fy = await container.read(financialYearProvider.future);
    expect((fy!.id, fy.name, fy.start, fy.end), (3, '2027-28', DateTime(2027, 4, 1), DateTime(2028, 3, 31)));

    // The year picker on the home screen switches and invalidates workingYearProvider only.
    current = 2;
    container.invalidate(workingYearProvider);
    final switched = await container.read(financialYearProvider.future);
    expect((switched!.id, switched.name, switched.start, switched.end), (2, '2026-27', DateTime(2026, 4, 1), DateTime(2027, 3, 31)));
  });

  test('no working year: no period', () async {
    final container = ProviderContainer(overrides: [
      workingYearProvider.overrideWith((ref) async => company.WorkingYear(years: years, currentId: 0)),
    ]);
    addTearDown(container.dispose);
    expect(await container.read(financialYearProvider.future), isNull);
  });
}
