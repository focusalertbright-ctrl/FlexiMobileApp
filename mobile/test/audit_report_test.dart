import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/audit/audit_report_screen.dart';
import 'package:manishee/features/audit/audit_repository.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/domain/report_models.dart';

/// The server's audit: a voucher, a master change, a report view; filtered by area.
class FakeAudit implements AuditRepository {
  final asked = <AuditArea>[];
  final viewed = <(String, String)>[];

  static final all = [
    AuditRow.fromJson({'at': '2026-11-11T18:30:00', 'user_label': 'Selva', 'area': 'Transactions', 'action': 'Added', 'item': 'POS Sales',
      'record': 'PS-26-27-0007', 'detail': 'Suspended', 'more': 0}),
    AuditRow.fromJson({'at': '2026-11-11T17:05:00', 'user_label': 'Ravi', 'area': 'Masters', 'action': 'Changed', 'item': 'Account Master',
      'record': 'Ravi Kumar', 'detail': 'Changed: mobile', 'more': 0}),
    AuditRow.fromJson({'at': '2026-11-11T16:00:00', 'user_label': 'Selva', 'area': 'Reports', 'action': 'Viewed', 'item': 'Trial Balance',
      'record': '', 'detail': '01 Apr 2026 to 11 Nov 2026', 'more': 0}),
    AuditRow.fromJson({'at': '2026-11-11T09:00:00', 'user_label': 'Selva', 'area': 'Masters', 'action': 'Added', 'item': 'City Master',
      'record': 'Chennai', 'detail': '', 'more': 12}),
  ];

  @override
  Future<List<AuditRow>> rows(Period p, {AuditArea area = AuditArea.all}) async {
    asked.add(area);
    return [for (final r in all) if (area == AuditArea.all || r.area == area.key) r];
  }

  @override
  Future<void> reportViewed(String report, String detail) async => viewed.add((report, detail));

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('Audit Report: everything today, newest first; an area narrows it; the report view is logged', (tester) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    final audit = FakeAudit();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        auditRepositoryProvider.overrideWithValue(audit),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 1, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: AuditReportScreen()),
    ));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    expect(find.text('PS-26-27-0007'), findsOneWidget);
    expect(find.text('Changed: mobile'), findsOneWidget);
    expect(find.text('+12 more'), findsOneWidget);
    expect(audit.asked, [AuditArea.all]);
    expect(audit.viewed.single.$1, 'Audit Report');

    await tester.tap(find.byKey(const Key('auditArea-masters')));
    await tester.pumpAndSettle();
    expect(audit.asked.last, AuditArea.masters);
    expect(find.text('PS-26-27-0007'), findsNothing);
    expect(find.text('Ravi Kumar'), findsOneWidget);
  });

  test('the audit table: when, who, area, action, what, record, details', () {
    final t = auditTable(FakeAudit.all);
    expect([for (final c in t.columns) c.label], ['When', 'User', 'Area', 'Action', 'What', 'Record', 'Details']);
    expect(t.rows.first, ['11/11/2026 06:30 PM', 'Selva', 'Transactions', 'Added', 'POS Sales', 'PS-26-27-0007', 'Suspended']);
  });
}
