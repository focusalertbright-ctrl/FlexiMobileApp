import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/menu_catalog.dart';
import 'package:manishee/core/l10n/app_language.dart';
import 'package:manishee/core/settings/company_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:shared_preferences/shared_preferences.dart';

ProviderContainer _company(String? id, Map<String, dynamic> server) => ProviderContainer(overrides: [
      settingsCompanyIdProvider.overrideWithValue(id),
      companySettingsProvider.overrideWith((ref) async => server),
    ]);

Future<void> _settle() => Future<void>.delayed(const Duration(milliseconds: 20));

void main() {
  test('the company\'s saved Quick entry and language are used, not the phone\'s', () async {
    SharedPreferences.setMockInitialValues({'home.quickEntries': ['${VoucherTypes.payment.index}'], 'app.language': 'hi'});
    final c = _company('A', {'quickEntries': [VoucherTypes.receipt.index], 'language': 'ta'});
    addTearDown(c.dispose);
    c.read(quickEntriesProvider);
    c.read(languageProvider);
    await _settle();
    expect(c.read(quickEntriesProvider), [VoucherTypes.receipt]);
    expect(c.read(languageProvider), 'ta');
  });

  test('the old phone value goes to the first company opened only; another company starts from the defaults', () async {
    SharedPreferences.setMockInitialValues({'home.quickEntries': ['${VoucherTypes.payment.index}']});
    final a = _company('A', {});
    addTearDown(a.dispose);
    a.read(quickEntriesProvider);
    await _settle();
    expect(a.read(quickEntriesProvider), [VoucherTypes.payment]);

    final b = _company('B', {});
    addTearDown(b.dispose);
    b.read(quickEntriesProvider);
    await _settle();
    expect(b.read(quickEntriesProvider), QuickEntriesController.usual);
  });

  test('a change is kept for that company on this phone (offline) and does not touch another company', () async {
    SharedPreferences.setMockInitialValues({});
    final a = _company('A', {});
    a.read(quickEntriesProvider);
    await _settle();
    await a.read(quickEntriesProvider.notifier).save([VoucherTypes.journal]);
    a.dispose();

    final again = _company('A', {}); // signed in again, the server not reached
    addTearDown(again.dispose);
    again.read(quickEntriesProvider);
    await _settle();
    expect(again.read(quickEntriesProvider), [VoucherTypes.journal]);

    final b = _company('B', {});
    addTearDown(b.dispose);
    b.read(quickEntriesProvider);
    await _settle();
    expect(b.read(quickEntriesProvider), QuickEntriesController.usual);
  });

  test('signed out: the last language chosen on this phone', () async {
    SharedPreferences.setMockInitialValues({});
    final a = _company('A', {});
    a.read(languageProvider);
    await _settle();
    await a.read(languageProvider.notifier).choose('ta');
    a.dispose();

    final out = _company(null, {});
    addTearDown(out.dispose);
    out.read(languageProvider);
    await _settle();
    expect(out.read(languageProvider), 'ta');
  });

  test('POS Sales stays on Quick entry when read back', () async {
    SharedPreferences.setMockInitialValues({});
    final c = _company('A', {'quickEntries': [VoucherTypes.salesInvoice.index, VoucherTypes.pos.index]});
    addTearDown(c.dispose);
    c.read(quickEntriesProvider);
    await _settle();
    expect(c.read(quickEntriesProvider), [VoucherTypes.salesInvoice, VoucherTypes.pos]);
  });
}
