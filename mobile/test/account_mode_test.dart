import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';

void main() {
  test('Transaction Settings fcreditaccview: 0 header, 1 hidden, 2 each line', () {
    expect(AccountMode.of('0'), AccountMode.header);
    expect(AccountMode.of(''), AccountMode.header);
    expect(AccountMode.of('1'), AccountMode.hidden);
    expect(AccountMode.of('2'), AccountMode.body);
    expect(VoucherSettings(values: const {'fcreditaccview': '2'}, columns: const [], footerInputs: const [], customFields: const []).accountMode,
        AccountMode.body);
  });

  test('a line sends its own account only when it has one', () {
    expect(DraftLine().toJson().containsKey('accountId'), isFalse);
    expect(DraftLine(account: const MasterOption(id: 42, name: 'GST Sales 12%')).toJson()['accountId'], 42);
  });
}
