import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/pos/pos_repository.dart';

void main() {
  test('collection row: what came in later against credit bills', () {
    final r = CollectionRow.fromJson({'fdate': '2026-11-17', 'mode': 'cash', 'bills': 3, 'amount': 1500, 'from_credit': 400});
    expect((r.mode, r.bills, r.amount, r.fromCredit), (PayMode.cash, 3, 1500.0, 400.0));
    // An older server without the column.
    expect(CollectionRow.fromJson({'fdate': '2026-11-17', 'mode': 'upi', 'bills': 1, 'amount': 10}).fromCredit, 0.0);
  });
}
