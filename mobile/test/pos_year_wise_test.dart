import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/pos/pos_reports.dart';
import 'package:manishee/features/pos/pos_repository.dart';

PosBillRow _bill(int hid, String date, double net) => PosBillRow.fromJson({'hid': hid, 'vno': 'PS-$hid', 'fdate': date, 'customer': 'Walk-in Customer',
      'mobile': '', 'taxable': net, 'cgst': 0, 'sgst': 0, 'igst': 0, 'cess': 0, 'discount': 0, 'net': net, 'cash': net, 'upi': 0, 'card': 0,
      'other': 0, 'coupon': 0, 'credit': 0, 'change': 0, 'due': 0, 'earned': 0, 'redeemed': 0});

void main() {
  test('year-wise: bills summed by financial year (April to March)', () {
    final keys = <Object>[];
    final t = posBillsSummary([_bill(1, '2026-03-31', 100), _bill(2, '2026-04-01', 200), _bill(3, '2027-03-15', 50)], PosBillsView.year,
        withTaxes: false, keys: keys);
    expect(t.columns.first.label, 'Year');
    expect([for (final r in t.rows) r.first], ['2025-26', '2026-27']);
    expect([for (final r in t.rows) r[1]], [1, 2]);
    expect(keys, [DateTime(2025, 4, 1), DateTime(2026, 4, 1)]);
  });
}
