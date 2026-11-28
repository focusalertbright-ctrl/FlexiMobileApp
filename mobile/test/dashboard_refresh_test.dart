import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/dashboard_graphs.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/data/report_repository.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/security/rights.dart';

class _Reports implements ReportRepository {
  double balance = 2312;
  int calls = 0;

  @override
  Future<List<OutstandingRow>> outstanding({required bool receivables, required int partyOrGroup, required Period p}) async {
    calls++;
    return [OutstandingRow.fromJson({'accountid': 41, 'accountname': 'Xyz Solutions', 'balanceamount': balance, 'ageingdays': 0})];
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('pull to refresh reads Receivables by customer again', (tester) async {
    final reports = _Reports();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        accessProvider.overrideWith((ref) async => Access.everything),
        reportRepositoryProvider.overrideWithValue(reports),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: MaterialApp(
        home: Scaffold(
          body: Consumer(
            builder: (context, ref, _) => Column(children: [
              TextButton(key: const Key('refresh'), onPressed: () => refreshDashboardGraphs(ref), child: const Text('refresh')),
              const Expanded(child: SingleChildScrollView(child: DashboardChartCard(DashboardGraph.receivables))),
            ]),
          ),
        ),
      ),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Total 2,312.00'), findsOneWidget);
    reports.balance = 4635;
    await tester.tap(find.byKey(const Key('refresh')));
    await tester.pumpAndSettle();
    expect(reports.calls, 2);
    expect(find.text('Total 4,635.00'), findsOneWidget);
  });
}
