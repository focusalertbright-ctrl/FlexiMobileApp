import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/reports/presentation/master_reports_screen.dart';

void main() {
  test('the Account List shows every detail of each account, its group first', () {
    final t = accountListTable([
      const MasterReportRow({
        'id': 40, 'name': 'Ravi Kumar', 'code': 'C1', 'group': 'SUNDRY DEBTORS', 'type': 'Customer', 'mobile': '+91 9876543210',
        'email': 'ravi@example.com', 'address': '4 Market Street\nNear Bus Stand', 'city': 'Chennai', 'state': 'TAMILNADU',
        'country': 'INDIA', 'pin': '600001', 'gstin': '33ABCDE1234F1Z5', 'pan': 'ABCDE1234F', 'taxpayer': 'Regular',
        'businessType': 'B2B', 'creditLimit': 50000, 'creditDays': 30, 'paymentTerms': 'Net 30', 'active': false,
      }),
    ]);
    expect(t.columns.first.label, 'Group');
    expect(t.columns.map((c) => c.label), containsAll(['Address', 'Mobile', 'GSTIN', 'City', 'Credit limit']));
    final row = t.rows.single;
    expect(row[0], 'SUNDRY DEBTORS');
    expect(row[1], 'Ravi Kumar');
    expect(row[6], '4 Market Street, Near Bus Stand');
    expect(row.last, 'Inactive');
  });

  test('the Product List shows HSN, tax, unit and rates', () {
    final t = productListTable([
      const MasterReportRow({'id': 7, 'name': 'Sugar 1kg', 'group': 'Grocery', 'hsn': '1701', 'tax': 'GST 5%', 'unit': 'Nos', 'sellingRate': 48.5, 'buyingRate': 42}),
    ]);
    final row = t.rows.single;
    expect(row.take(2), ['Grocery', 'Sugar 1kg']);
    expect(row, containsAll(['1701', 'GST 5%', 'Nos', 48.5, 42.0, 'Active']));
  });
}
