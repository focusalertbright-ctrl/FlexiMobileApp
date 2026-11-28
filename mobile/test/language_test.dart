import 'dart:convert';
import 'dart:io';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/l10n/app_language.dart';
import 'package:manishee/core/l10n/translations.dart';
import 'package:manishee/features/company/presentation/language_screen.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/financial_screens.dart';

void main() {
  test('English and the 22 languages of the Eighth Schedule, English first', () {
    expect(appLanguages.first.code, 'en');
    expect(appLanguages.length, 23);
    expect(appLanguages.map((l) => l.code).toSet().length, 23);
  });

  test('every language lists every word, in the English order', () {
    for (final e in wordsByLanguage.entries) {
      expect(e.value.length, translatedWords.length, reason: e.key);
      expect(e.value.where((w) => w.trim().isEmpty), isEmpty, reason: e.key);
    }
  });

  test('words and register names translate; anything else stays English', () {
    expect(translate('en', 'Sales'), 'Sales');
    expect(translate('ta', 'Sales'), 'விற்பனை');
    expect(translate('hi', 'Sales Return Register'), 'बिक्री वापसी रजिस्टर');
    expect(translate('hi', 'Opening Stock Register'), 'प्रारंभिक स्टॉक रजिस्टर');
    expect(translate('hi', 'Customer Billwise Ageing'), 'Customer Billwise Ageing');
    expect(translate('sat', 'Sales'), 'Sales', reason: 'Santali waits for a speaker\'s wording');
    expect(languageOf('sat').translated, isFalse);
    expect(languageOf('ml').translated, isTrue);
  });

  testWidgets('choosing a language changes the app\'s words', (tester) async {
    await tester.pumpWidget(ProviderScope(
      child: Consumer(
        builder: (context, ref, _) => MaterialApp(
          builder: (context, child) => AppStrings(code: ref.watch(languageProvider), child: child!),
          home: Scaffold(body: Column(children: [
            Builder(builder: (context) => Text(context.tr('Purchase'), key: const Key('word'))),
            const Expanded(child: LanguageScreen()),
          ])),
        ),
      ),
    ));
    await tester.pumpAndSettle();
    expect((tester.widget(find.byKey(const Key('word'))) as Text).data, 'Purchase', reason: 'English by default');
    await tester.scrollUntilVisible(find.byKey(const Key('language-hi')), 200);
    await tester.tap(find.byKey(const Key('language-hi')));
    await tester.pumpAndSettle();
    expect((tester.widget(find.byKey(const Key('word'))) as Text).data, 'खरीद');
  });

  test('profit & loss: Dr / Cr beside every amount, no minus sign', () {
    final fixture = jsonDecode(File('test/fixtures/reports_server.json').readAsStringSync()) as Map<String, dynamic>;
    final rows = [for (final r in fixture['profitandloss'] as List) StatementRow.fromJson(Map<String, dynamic>.from(r as Map))];
    final t = profitAndLossTable(rows).table;
    expect(t.columns.map((c) => c.label), ['Particulars', 'Amount', 'Dr/Cr']);
    for (final r in t.rows) {
      expect(r[1] as num, greaterThanOrEqualTo(0));
      expect(['Dr', 'Cr', ''], contains(r[2]));
    }
    final profit = rows.fold(0.0, (s, r) => s + r.amount);
    expect(t.totals![2], profit >= 0 ? 'Cr' : 'Dr');
    expect([for (final r in t.rows) if (r[0] == 'Total income') r[2]].single, 'Cr');
    expect([for (final r in t.rows) if (r[0] == 'Total expenses') r[2]].single, 'Dr');
  });
}
