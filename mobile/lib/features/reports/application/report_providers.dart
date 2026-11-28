import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../company/application/company_providers.dart';
import '../data/report_repository.dart';
import '../domain/report_models.dart';

final reportRepositoryProvider = Provider<ReportRepository>((ref) => ReportRepository(ref.watch(companyDbProvider)));

/// The working financial year of the locked company (the reports' and the home chart's period). It follows
/// workingYearProvider, so switching the year, or the roll-over to a new one, re-runs the chart and the reports.
final financialYearProvider = FutureProvider<FinancialYear?>((ref) async {
  final year = (await ref.watch(workingYearProvider.future)).current;
  return year == null ? null : FinancialYear(id: year.id, name: year.label, start: year.start, end: year.end);
});
