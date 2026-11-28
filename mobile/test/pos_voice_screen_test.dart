import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/pos/pos_screen.dart';
import 'package:manishee/features/pos/voice/pos_voice.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/domain/printed_voucher.dart';

import 'package:manishee/features/transactions/domain/voucher_settings.dart';

import 'pos_screen_test.dart' show DiscountPos, PosRepo, Products, Vouchers, discountSettings;
import 'pos_test.dart' show settings, taxes;

/// A microphone that hears what the test says, one sentence per listen, and a speaker that writes down what is said.
class FakeVoice implements VoiceEngine {
  final said = <String>[];
  final spoken = <String>[];

  @override
  Future<bool> ready() async => true;

  @override
  Future<void> listen(
      {required String locale,
      required void Function(String words, bool done, List<String> alternates) onWords,
      required void Function(String? error) onEnd}) async {
    if (said.isEmpty) return; // keeps listening: nothing more is said
    // "first guess | second guess": the recogniser's guesses, best first.
    final guesses = said.removeAt(0).split(' | ');
    Future.microtask(() {
      onWords(guesses.first, true, guesses.skip(1).toList());
      onEnd(null);
    });
  }

  @override
  Future<void> speak(String text, {required String language}) async {
    spoken.add(text);
    languages.add(language);
  }

  @override
  Future<void> stop() async {}

  @override
  Future<void> silence() async {}

  /// The language each reply was spoken in.
  final languages = <String>[];

  @override
  Future<bool> hasVoice(String language) async => true;
}

class VoiceOn extends VoiceSettingsController {
  VoiceOn(this.settings);

  final VoiceSettings settings;

  @override
  VoiceSettings build() => settings;
}

/// Printing asked for: the bill ids (the bill is not found, so nothing is drawn).
class PrintingVouchers extends Vouchers {
  final printed = <int>[];

  @override
  Future<PrintedVoucher?> printData(VoucherType type, int id) async {
    printed.add(id);
    return null;
  }
}

late List<int> printed;

void main() {
  Future<(FakeVoice, PosRepo)> open(WidgetTester tester,
      {VoiceSettings voice = const VoiceSettings(enabled: true), PosRepo? repo, VoucherSettings? grid}) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    final engine = FakeVoice(), pos = repo ?? PosRepo();
    final vouchers = PrintingVouchers();
    printed = vouchers.printed;
    await tester.pumpWidget(ProviderScope(
      overrides: [
        posRepositoryProvider.overrideWithValue(pos),
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(Products()),
        voucherSettingsProvider(VoucherTypes.pos).overrideWith((ref) async => grid ?? settings),
        taxesProvider.overrideWith((ref) async => taxes),
        companyStateProvider.overrideWith((ref) async => 9),
        accessProvider.overrideWith((ref) async => Access.everything),
        voiceEngineProvider.overrideWithValue(engine),
        voiceSettingsProvider.overrideWith(() => VoiceOn(voice)),
      ],
      child: const MaterialApp(home: PosScreen()),
    ));
    await tester.pumpAndSettle();
    return (engine, pos);
  }

  testWidgets('by voice: the customer, a line discount, an overall discount and the points, then cash', (tester) async {
    // The Sales Invoice grid with Disc %, the POS footer's Discount (slot 0) and Points Redeemed (slot 1).
    final grid = VoucherSettings(values: const {}, customFields: const [], columns: discountSettings.columns, footerInputs: [
      ...discountSettings.footerInputs,
      const VoucherFooterInput(slot: 1, label: 'Points Redeemed', addToNet: true, formula: '-', formulaType: 'Value'),
    ]);
    final repo = DiscountPos(on: true);
    final (voice, _) = await open(tester, repo: repo, grid: grid);
    voice.said.addAll([
      'prod', 'customer 9876543210', 'discount 10 percent on prod', 'discount 52 rupees', 'use points', 'cash 1088', 'save', 'next',
    ]);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();

    expect(voice.spoken[1], 'Customer Ravi Kumar, 12 points.');
    expect(voice.spoken[2], contains('Prod: discount 10%, 128 rupees off.'));
    expect(voice.spoken[2], contains('total 1152 rupees'));
    expect(voice.spoken[3], contains('Discount 52 rupees, 52 rupees off.'));
    expect(voice.spoken[3], contains('total 1100 rupees'));
    expect(voice.spoken[4], contains('Using 12 points, 12 rupees off.'));
    expect(voice.spoken[4], contains('total 1088 rupees'));
    expect(voice.spoken, contains('Bill 1088 rupees. Cash 1088 rupees. Save, or save and print?'));
    expect(repo.saved.single.$2, 12, reason: '12 points redeemed');
    expect(repo.saved.single.$1.single.amount, 1088);
    expect(tester.takeException(), isNull);
  });

  testWidgets('by voice: points need a customer; discounts switched off in POS Settings are refused', (tester) async {
    final (voice, _) = await open(tester);
    voice.said.addAll(['prod', 'use points', 'discount 10 percent', 'discount 5 percent on prod']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(voice.spoken[1], 'Choose the customer first: say customer and the mobile number.');
    expect(voice.spoken[2], 'Overall discount is off in POS Settings.');
    expect(voice.spoken[3], 'Line discount is off in POS Settings.');
  });

  testWidgets('voice off in Voice settings: no microphone', (tester) async {
    await open(tester, voice: const VoiceSettings());
    expect(find.byKey(const Key('posMic')), findsNothing);
  });

  testWidgets('a whole sale by voice: the product, cash with change, "save", the sale done, "next"', (tester) async {
    final (voice, pos) = await open(tester);
    voice.said.addAll(['2 prod', 'prod quantity 1', 'cash 1500', 'save', 'next']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();

    expect(voice.spoken.first, 'Added 2 Nos Prod. 2 items, total 2560 rupees.');
    expect(voice.spoken[1], 'Prod: 1. 1 item, total 1280 rupees.');
    // The confirmation read out, answered "yes"; then the sale done with the change, and "next" for a new sale.
    expect(voice.spoken, contains('Bill 1280 rupees. Cash 1500 rupees. Give back 220 rupees. Save, or save and print?'));
    expect(voice.spoken, contains('Saved, bill PS-26-27-0001. Give back 220 rupees. 12 points earned.'));
    expect(find.byKey(const Key('saleDone')), findsNothing, reason: '"next" closed it');
    expect(find.text('Pay ₹0.00'), findsOneWidget, reason: 'a new, empty bill');
    expect(printed, isEmpty, reason: 'Save, not Save & Print');
    expect(tester.takeException(), isNull);
  });

  testWidgets('in Tamil: "ரெண்டு prod", "கேஷ்ல 1500", "சேவ் பண்ணி பிரிண்ட்" saves and prints', (tester) async {
    final (voice, pos) = await open(tester, voice: const VoiceSettings(enabled: true, locale: 'ta_IN'));
    voice.said.addAll(['ரெண்டு prod', 'ஒரு prod நீக்கு', 'prod', 'கேஷ்ல 1500', 'சேவ் பண்ணி பிரிண்ட்', 'அடுத்து']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(voice.spoken.first, 'Added 2 Nos Prod. 2 items, total 2560 rupees.');
    expect(voice.spoken[1], 'Removed Prod. The bill is empty.');
    expect(voice.spoken, contains('Bill 1280 rupees. Cash 1500 rupees. Give back 220 rupees. Save, or save and print?'));
    expect(pos.saved.single.$1.single.amount, 1500);
    expect(printed, [37], reason: 'Save & Print');
    expect(find.text('Pay ₹0.00'), findsOneWidget);
  });

  testWidgets('Tamil replies: said in Tamil with the Tamil voice, rupees as ரூபாய்', (tester) async {
    final (voice, _) = await open(tester, voice: const VoiceSettings(enabled: true, locale: 'ta_IN', tamilReplies: true));
    voice.said.addAll(['ரெண்டு prod', 'பால் நீக்கு', 'கேஷ்ல 3000', 'சேவ்']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    // The sale complete in Tamil (nothing more said: it waits).
    expect(find.text('விற்பனை முடிந்தது · PS-26-27-0001'), findsOneWidget);
    expect(find.text('திருப்பித் தர ₹1,720.00'), findsOneWidget);
    expect(find.text('+12 புள்ளிகள் · இருப்பு 12'), findsOneWidget);
    expect(find.text('புதிய விற்பனை'), findsOneWidget);
    await tester.tap(find.byKey(const Key('newSale')));
    await tester.pumpAndSettle();
    expect(voice.spoken.first, 'Prod 2 Nos சேர்க்கப்பட்டது. 2 பொருட்கள், மொத்தம் 2560 ரூபாய்.');
    expect(voice.spoken[1], 'paal பில்லில் இல்லை.');
    expect(voice.spoken, contains('பில் 2560 ரூபாய். கேஷ் 3000 ரூபாய். திருப்பித் தர வேண்டியது 440 ரூபாய். சேவ் பண்ணவா, அல்லது சேவ் பண்ணி பிரிண்ட் பண்ணவா?'));
    expect(voice.spoken.any((s) => s.startsWith('சேமிக்கப்பட்டது, பில் PS-26-27-0001.')), isTrue);
    expect(voice.languages.toSet(), {'ta-IN'});
    expect(printed, isEmpty);
    expect(find.text('Pay ₹0.00'), findsOneWidget);
  });

  testWidgets("the recogniser's guess that finds a product wins over its first guess", (tester) async {
    final (voice, _) = await open(tester);
    voice.said.addAll(['to prawn | 2 prod | two prawn']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(voice.spoken.first, 'Added 2 Nos Prod. 2 items, total 2560 rupees.');
  });

  testWidgets('"save" heard as a second guess still answers the confirmation', (tester) async {
    final (voice, pos) = await open(tester);
    voice.said.addAll(['prod', 'cash', 'shave | save', 'next']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(pos.saved, hasLength(1));
  });

  testWidgets('tapping Save & Print on the voice confirmation', (tester) async {
    final (voice, _) = await open(tester);
    voice.said.addAll(['prod', 'upi']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('voiceConfirm')), findsOneWidget, reason: 'nothing more said: waits for a tap');
    await tester.tap(find.byKey(const Key('voicePrint')));
    await tester.pumpAndSettle();
    expect(printed, [37]);
  });

  testWidgets('"no" to Save keeps the bill; credit for the walk-in customer is refused', (tester) async {
    final (voice, _) = await open(tester);
    voice.said.addAll(['prod', 'credit', 'pay cash', 'no']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(voice.spoken, contains('Credit needs a customer: say customer and the mobile number first.'));
    expect(voice.spoken.last, 'Not saved. The bill is still open.');
    expect(find.text('Pay ₹1,280.00'), findsOneWidget);
  });

  testWidgets('UPI more than the bill: change only from cash', (tester) async {
    final (voice, _) = await open(tester, voice: const VoiceSettings(enabled: true));
    voice.said.addAll(['prod', 'upi 1500']);
    await tester.tap(find.byKey(const Key('posMic')));
    await tester.pumpAndSettle();
    expect(voice.spoken.last, 'Change can only be given back from cash. Lower the other payments.');
  });
}
