import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/domain/master_models.dart';

void main() {
  test('only customers and suppliers are parties (taxpayer, business type and the rest shown)', () {
    for (final id in [7, 8, 9]) {
      expect(AccountInput(accountType: MasterOption(id: id, name: '')).isParty, isTrue, reason: '$id');
    }
    expect(AccountInput(accountType: const MasterOption(id: 14, name: 'Expense')).isParty, isFalse);
    expect(AccountInput().isParty, isFalse);
  });

  test('an account other than a party, its taxpayer and business type not asked: Normal Tax Payer, B2B', () {
    final expense = AccountInput(accountType: const MasterOption(id: 14, name: 'Expense')).toJson();
    expect(expense['taxpayerId'], 1);
    expect(expense['businessTypeId'], 1);

    final customer = AccountInput(accountType: const MasterOption(id: 7, name: 'Customer')).toJson();
    expect(customer['taxpayerId'], 0, reason: 'a party chooses its own; the server asks for it');

    final kept = AccountInput(accountType: const MasterOption(id: 14, name: 'Expense'), taxpayer: const MasterOption(id: 3, name: 'Composition')).toJson();
    expect(kept['taxpayerId'], 3, reason: 'one stored is kept');
  });
}
