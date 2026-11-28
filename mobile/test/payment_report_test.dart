import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/application/report_providers.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/subscription/payment_report_screen.dart';

Map<String, dynamic> row(String company, String status, double amount, {String utr = '412345678901'}) => {
      'id': company,
      'payment_no': 7,
      'sent_at': '2026-10-23T10:00:00Z',
      'company_name': company,
      'payer_name': 'Selva',
      'payer_email': 'owner@$company.in',
      'product': 'Flexi-Billing Lite',
      'app_version': '0.1.0',
      'payee_name': 'Flexi-Billing Lite',
      'payee_upi': '8939067115@ybl',
      'company_gstin': '33ABCDE1234F1Z5',
      'company_mobile': '+919876543210',
      'company_email': 'office@$company.in',
      'owner_email': 'owner@$company.in',
      'plan': 'Standard',
      'amount': amount,
      'utr': utr,
      'status': status,
      'reviewed_at': status == 'pending' ? null : '2026-10-23T11:00:00Z',
      'reviewed_by': status == 'pending' ? '' : 'bhav2selva@gmail.com',
      'note': status == 'rejected' ? 'Not received' : '',
      'period_start': status == 'approved' ? '2026-11-22T00:00:00Z' : null,
      'period_end': status == 'approved' ? '2026-12-22T00:00:00Z' : null,
    };

class FakeReport implements PaymentReportRepository {
  final asked = <String>[];

  @override
  Future<List<PaymentReportRow>> load(Period p, String status) async {
    asked.add(status);
    final all = [row('Alpha', 'approved', 250), row('Beta', 'pending', 850, utr: '512345678901'), row('Gamma', 'rejected', 1400, utr: '612345678901')];
    return [for (final r in all) if (status == 'all' || r['status'] == status) PaymentReportRow.fromJson(r)];
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  test('every detail is in the table; the total is of the amounts', () {
    final rows = [PaymentReportRow.fromJson(row('Alpha', 'approved', 250))];
    final t = paymentReportTable(rows);
    expect(t.columns.map((c) => c.label).take(12),
        ['Payment No', 'Paid on', 'Company', 'Paid by', 'Product', 'Plan', 'App version', 'Amount', 'Paid to', 'Paid to UPI ID', 'UTR', 'Status']);
    expect(t.rows.single, containsAll(['7', 'Alpha', 'Selva', 'Flexi-Billing Lite', 'Standard', '0.1.0', 250.0, '8939067115@ybl', '412345678901', 'Approved',
      '33ABCDE1234F1Z5', 'owner@Alpha.in', 'bhav2selva@gmail.com']));
    expect(t.totals, hasLength(t.columns.length));
    expect(t.totals![t.columns.indexWhere((c) => c.label == 'Amount')], 250.0);
    expect(PaymentReportRow.fromJson(row('B', 'pending', 1)).statusLabel, 'Waiting');
  });

  testWidgets('the report: totals, the status filter and a payment\'s details', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final repo = FakeReport();
    await tester.pumpWidget(ProviderScope(
      overrides: [
        paymentReportRepositoryProvider.overrideWithValue(repo),
        financialYearProvider.overrideWith((ref) async => FinancialYear(id: 2, name: '2026-27', start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))),
      ],
      child: const MaterialApp(home: PaymentReportScreen()),
    ));
    await tester.pumpAndSettle();
    expect(repo.asked, ['all']);
    expect(find.text('250.00'), findsWidgets, reason: 'received');
    expect(find.text('850.00'), findsWidgets, reason: 'waiting');

    await tester.tap(find.descendant(of: find.byKey(const Key('paymentStatus')), matching: find.text('Approved')));
    await tester.pumpAndSettle();
    expect(repo.asked.last, 'approved');
    expect(find.text('Beta'), findsNothing);

    await tester.tap(find.text('Alpha').first);
    await tester.pumpAndSettle();
    expect(find.text('owner@Alpha.in'), findsWidgets);
    expect(find.text('412345678901'), findsWidgets);
  });
}
