import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/menu_catalog.dart';
import 'package:manishee/core/settings/company_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:shared_preferences/shared_preferences.dart';

class _Id extends Notifier<String?> {
  @override
  String? build() => null;
  void set(String? v) => state = v;
}

final _id = NotifierProvider<_Id, String?>(_Id.new);

void main() {
  test('opened after sign-in: the saved Quick entry comes back', () async {
    SharedPreferences.setMockInitialValues({});
    final c = ProviderContainer(overrides: [
      settingsCompanyIdProvider.overrideWith((ref) => ref.watch(_id)),
      companySettingsProvider.overrideWith((ref) async {
        final id = ref.watch(settingsCompanyIdProvider);
        await Future<void>.delayed(const Duration(milliseconds: 5));
        return id == null ? <String, dynamic>{} : {'quickEntries': [VoucherTypes.salesInvoice.index, VoucherTypes.journal.index]};
      }),
    ]);
    addTearDown(c.dispose);
    final seen = <List<VoucherType>>[];
    c.listen(quickEntriesProvider, (_, n) => seen.add(n), fireImmediately: true);
    await Future<void>.delayed(const Duration(milliseconds: 20));
    c.read(_id.notifier).set('A');
    await Future<void>.delayed(const Duration(milliseconds: 50));
    expect(c.read(quickEntriesProvider), [VoucherTypes.salesInvoice, VoucherTypes.journal], reason: '$seen');
  });
}
