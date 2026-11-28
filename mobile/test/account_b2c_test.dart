import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/account_screens.dart';

void main() {
  Future<List<MasterOption>> taxpayers(String q) async => [
        for (final (id, name) in const [(1, 'Normal Tax Payer'), (13, 'unregistered '), (14, 'Unregistered Dealer')])
          if (name.toLowerCase().contains(q.toLowerCase())) MasterOption(id: id, name: name),
      ];

  test('B2C and Unregistered are found by name, whatever their id and case', () async {
    expect((await optionNamed(taxpayers, unregisteredTaxpayer))?.id, 13);
    expect(isNamed(const MasterOption(id: 2, name: 'b2c'), b2cBusinessType), isTrue);
    expect(isNamed(const MasterOption(id: 1, name: 'B2B'), b2cBusinessType), isFalse);
    expect(isNamed(null, b2cBusinessType), isFalse);
  });

  test('a company without the option: nothing is chosen', () async {
    expect(await optionNamed((q) async => const [MasterOption(id: 1, name: 'B2B')], b2cBusinessType), isNull);
  });
}
