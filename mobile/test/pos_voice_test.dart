import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/pos/voice/tamil_words.dart';
import 'package:manishee/features/pos/voice/voice_command.dart';
import 'package:manishee/features/pos/voice/voice_settings_screen.dart';
import 'package:manishee/features/pos/voice/voice_talk.dart';

String items(String said) => switch (parseVoice(said)) {
      AddItems(:final items) => items.map((i) => '${i.quantity}${i.unit.isEmpty ? '' : i.unit}:${i.name}').join(' | '),
      final c => 'not items: $c',
    };

String pay(String said) => switch (parseVoice(said)) {
      Pay(:final payments) => payments.map((p) => '${p.mode.key}${p.amount == null ? '' : ' ${p.amount}'}').join(' + '),
      final c => 'not pay: ${describeCommand(c)}',
    };

void main() {
  group('numbers', () {
    double? n(String s) => number(words(s), 0)?.$1;
    test('digits and words', () {
      expect(n('2'), 2);
      expect(n('2.5'), 2.5);
      expect(n('two'), 2);
      expect(n('twenty five'), 25);
      expect(n('two hundred'), 200);
      expect(n('one hundred and twenty'), 120);
      expect(n('one thousand five hundred'), 1500);
      expect(n('half'), .5);
      expect(n('one and half'), 1.5);
      expect(n('1 and half'), 1.5);
      expect(n('dozen'), 12);
      expect(n('2 dozen'), 24);
      expect(n('₹1,250'), 1250);
      expect(n('milk'), isNull);
    });
  });

  group('adding products', () {
    test('quantity first or after the name', () {
      expect(items('2 milk'), '2.0:milk');
      expect(items('milk 2'), '2.0:milk');
      expect(items('milk'), '1.0:milk');
      expect(items('add three bread'), '3.0:bread');
      expect(items('Two Amul Butter.'), '2.0:amul butter');
    });

    test('several in one sentence', () {
      expect(items('2 milk and 3 bread'), '2.0:milk | 3.0:bread');
      expect(items('2 milk 3 bread'), '2.0:milk | 3.0:bread');
      expect(items('milk 2 bread 3'), '2.0:milk | 3.0:bread');
      expect(items('milk 2 and bread'), '2.0:milk | 1.0:bread');
      expect(items('2 bread and butter'), '2.0:bread and butter');
    });

    test('units and sizes in names', () {
      expect(items('sugar 1 kg'), '1.0kg:sugar');
      expect(items('2 kg sugar'), '2.0kg:sugar');
      expect(items('2kg sugar'), '2.0kg:sugar');
      expect(items('half kg dal'), '0.5kg:dal');
      expect(items('500 grams tea'), '500.0g:tea');
      expect(items('2 amul milk 500 ml'), '2.0:amul milk 500 ml');
      expect(items('amul milk 500 ml 2'), '2.0:amul milk 500 ml');
    });

    test('numbers heard as words at the start', () {
      expect(items('to milk'), '2.0:milk');
      expect(items('for bread'), '4.0:bread');
      expect(items('a soap'), '1.0:soap');
      expect(items('tree bread'), '3.0:bread');
      expect(items('to milk and to bread'), '2.0:milk | 2.0:bread');
      expect(items('ready to eat'), '1.0:ready to eat');
      expect(items('2 x milk'), '2.0:milk');
      expect(items('2 into milk'), '2.0:milk');
    });
  });

  group('payments', () {
    test('a mode, with or without the amount', () {
      expect(pay('pay cash'), 'cash');
      expect(pay('Cash'), 'cash');
      expect(pay('cash 500'), 'cash 500.0');
      expect(pay('₹500 cash'), 'cash 500.0');
      expect(pay('paid by gpay'), 'upi');
      expect(pay('google pay'), 'upi');
      expect(pay('U P I'), 'upi');
      expect(pay('pay by credit card'), 'card');
      expect(pay('credit'), 'credit');
      expect(pay('full cash'), 'cash');
      expect(pay('cash five hundred rupees'), 'cash 500.0');
    });

    test('split', () {
      expect(pay('UPI 200 and cash rest'), 'upi 200.0 + cash');
      expect(pay('cash 100 card 220'), 'cash 100.0 + card 220.0');
    });

    test('a product with a mode word in its name is a product', () {
      expect(items('2 cashew'), '2.0:cashew');
      expect(items('card holder 2'), '2.0:card holder');
    });
  });

  test('other commands', () {
    expect(parseVoice('remove milk'), isA<RemoveItem>().having((c) => c.name, 'name', 'milk'));
    expect(parseVoice('delete 2 bread'), isA<RemoveItem>().having((c) => c.name, 'name', 'bread'));
    expect(parseVoice('milk quantity 5'), isA<SetQuantity>().having((c) => c.name, 'name', 'milk').having((c) => c.quantity, 'q', 5));
    expect(parseVoice('change bread to 3'), isA<SetQuantity>().having((c) => c.name, 'name', 'bread').having((c) => c.quantity, 'q', 3));
    expect(parseVoice('set sugar 2'), isA<SetQuantity>().having((c) => c.name, 'name', 'sugar'));
    expect(parseVoice('customer 98765 43210'), isA<ChooseCustomer>().having((c) => c.query, 'q', '9876543210'));
    expect(parseVoice('mobile number 9876543210'), isA<ChooseCustomer>().having((c) => c.query, 'q', '9876543210'));
    expect(parseVoice('customer Ravi Kumar'), isA<ChooseCustomer>().having((c) => c.query, 'q', 'ravi kumar'));
    expect(parseVoice('undo'), isA<Undo>());
    expect(parseVoice('clear bill'), isA<ClearBill>());
    expect(parseVoice('total'), isA<Total>());
    expect(parseVoice('print'), isA<PrintBill>());
    expect(parseVoice('help'), isA<Help>());
    expect(parseVoice('Yes.'), isA<Yes>());
    expect(parseVoice('ok'), isA<Yes>());
    expect(parseVoice('next'), isA<Yes>());
    expect(parseVoice('no'), isA<No>());
    expect(parseVoice('cancel'), isA<No>());
    expect(parseVoice('stop'), isA<StopListening>());
    expect(parseVoice(''), isA<NotUnderstood>());
  });

  test('points and discounts', () {
    expect(parseVoice('use points'), isA<UsePoints>().having((c) => c.on, 'on', true));
    expect(parseVoice('redeem points'), isA<UsePoints>().having((c) => c.on, 'on', true));
    expect(parseVoice('no points'), isA<UsePoints>().having((c) => c.on, 'on', false));
    expect(parseVoice("don't use points"), isA<UsePoints>().having((c) => c.on, 'on', false));
    expect(parseVoice('point pen 2'), isA<AddItems>(), reason: 'a product with "point" in its name');
    GiveDiscount d(String s) => parseVoice(s) as GiveDiscount;
    expect(d('discount 10 percent').value, 10);
    expect(d('discount 10 percent').rupees, isFalse);
    expect(d('discount 10 percent').product, '');
    expect(d('10% discount').value, 10);
    expect(d('discount 50 rupees').rupees, isTrue);
    expect(d('discount ₹50').rupees, isTrue);
    expect(d('discount 150').rupees, isTrue, reason: 'over 100: rupees');
    expect(d('discount 10').rupees, isFalse, reason: 'no unit, up to 100: percent');
    expect(d('discount 5 percent on milk').product, 'milk');
    expect(d('milk discount 10 rupees').product, 'milk');
    expect(d('give 5 percent off on bread').product, 'bread');
    expect(d('overall discount 20 rupees').product, '');
    expect(d('remove discount').value, 0);
    expect(d('no discount on milk').product, 'milk');
    expect(parseVoice('cash 500'), isA<Pay>(), reason: 'payments unchanged');
    // Tamil.
    expect(parseVoice('புள்ளி பயன்படுத்து'), isA<UsePoints>().having((c) => c.on, 'on', true));
    expect(parseVoice('புள்ளி வேண்டாம்'), isA<UsePoints>().having((c) => c.on, 'on', false));
    expect(d('10 சதவீதம் தள்ளுபடி').value, 10);
    expect(d('50 ரூபாய் தள்ளுபடி').rupees, isTrue);
  });

  test('picking one of the products offered', () {
    expect(parseVoice('second', choosing: true), isA<Pick>().having((c) => c.index, 'i', 2));
    expect(parseVoice('number 3', choosing: true), isA<Pick>().having((c) => c.index, 'i', 3));
    expect(parseVoice('2', choosing: true), isA<Pick>().having((c) => c.index, 'i', 2));
    expect(parseVoice('first one', choosing: true), isA<Pick>().having((c) => c.index, 'i', 1));
    expect(parseVoice('2', choosing: false), isA<NotUnderstood>().having((c) => c.text, 't', '2'));
  });

  group('matching products', () {
    final products = ['Milk 500ml', 'Milk 1 Litre', 'Milkybar', 'Sugar', 'Brown Bread', 'Bread', 'Tata Salt 1kg'];
    String? best(String said) => bestMatch(said, products, name: (p) => p).best;
    List<String> candidates(String said) => bestMatch(said, products, name: (p) => p).candidates;

    test('the exact name, one that starts with it, all its words', () {
      expect(best('sugar'), 'Sugar');
      expect(best('bread'), 'Bread');
      expect(best('brown bread'), 'Brown Bread');
      expect(best('salt'), 'Tata Salt 1kg');
      expect(best('milk 1 litre'), 'Milk 1 Litre');
      expect(best('milk 500 ml'), 'Milk 500ml');
    });

    test('a word in the name beats a name that only starts the same', () {
      expect(candidates('milk'), isNot(contains('Milkybar')));
      // Both have the word: asked which, not the one that happens to start with it.
      final m = bestMatch('milk', ['Milk Bikis', 'Aavin Milk 500ml', 'Sugar'], name: (p) => p);
      expect(m.best, isNull);
      expect(m.candidates, unorderedEquals(['Milk Bikis', 'Aavin Milk 500ml']));
      expect(bestMatch('aavin milk', ['Milk Bikis', 'Aavin Milk 500ml'], name: (p) => p).best, 'Aavin Milk 500ml');
      expect(bestMatch('milk', ['Milk Bikis', 'Aavin Milk 500ml', 'Milk'], name: (p) => p).best, 'Milk');
    });

    test('one letter wrong', () {
      expect(best('suger'), 'Sugar');
    });

    test('several as good: asked which', () {
      expect(best('milk'), isNull);
      expect(candidates('milk'), ['Milk 500ml', 'Milk 1 Litre']);
    });

    test('nothing near', () {
      expect(best('paneer'), isNull);
      expect(candidates('paneer'), isEmpty);
    });

    test('by code', () {
      expect(bestMatch('105', ['A', 'B'], name: (p) => p, code: (p) => p == 'B' ? '105' : '').best, 'B');
    });
  });

  test('money as it is said', () {
    expect(spokenMoney(180), '180 rupees');
    expect(spokenMoney(96.5), '96 rupees 50 paise');
  });

  test('a payment mode has its key', () {
    expect(PayMode.upi.key, 'upi');
  });

  group('Tamil', () {
    test('numbers and products', () {
      expect(items('ரெண்டு பால்'), '2.0:paal');
      expect(items('பால் ரெண்டு'), '2.0:paal');
      expect(items('அரை கிலோ சர்க்கரை'), '0.5kg:sarkkarai');
      expect(items('ஐநூறு கிராம் டீ'), '500.0g:tee');
      expect(items('rendu milk moonu bread'), '2.0:milk | 3.0:bread');
      expect(items('அண்ணா ரெண்டு பால் குடுங்க'), '2.0:paal');
      expect(items('2 மில்க் அப்புறம் 3 பிரெட்'), '2.0:milk | 3.0:piret');
    });

    test('payments', () {
      expect(pay('கேஷ்'), 'cash');
      expect(pay('கேஷ்ல 500'), 'cash 500.0');
      expect(pay('ஐநூறு ரூபாய் காசு'), 'cash 500.0');
      expect(pay('ஜிபே'), 'upi');
      expect(pay('கார்டுல'), 'card');
      expect(pay('கடனுக்கு'), 'credit');
      expect(pay('200 யுபிஐ மீதி கேஷ்'), 'upi 200.0 + cash');
      expect(pay('kaasu'), 'cash');
    });

    test('commands, the verb last as said in Tamil', () {
      expect(parseVoice('பால் நீக்கு'), isA<RemoveItem>().having((c) => c.name, 'name', 'paal'));
      expect(parseVoice('பால் 5 மாத்து'), isA<SetQuantity>().having((c) => c.quantity, 'q', 5));
      expect(parseVoice('பால் அளவு 3'), isA<SetQuantity>().having((c) => c.quantity, 'q', 3));
      expect(parseVoice('மொத்தம் எவ்வளவு'), isA<Total>());
      expect(parseVoice('மொத்தம்'), isA<Total>());
      expect(parseVoice('பில் கிளியர்'), isA<ClearBill>());
      expect(parseVoice('கஸ்டமர் 98765 43210'), isA<ChooseCustomer>().having((c) => c.query, 'q', '9876543210'));
      expect(parseVoice('ஆமா'), isA<Yes>());
      expect(parseVoice('சரி'), isA<Yes>());
      expect(parseVoice('வேண்டாம்'), isA<No>());
      expect(parseVoice('சேவ்'), isA<Yes>());
      expect(parseVoice('சேவ் பண்ணி பிரிண்ட்'), isA<SaveAndPrint>());
      expect(parseVoice('save and print'), isA<SaveAndPrint>());
      expect(parseVoice('save & print'), isA<SaveAndPrint>());
      expect(parseVoice('பிரிண்ட்'), isA<PrintBill>());
      expect(parseVoice('அடுத்து'), isA<Yes>());
      expect(parseVoice('ரெண்டாவது', choosing: true), isA<Pick>().having((c) => c.index, 'i', 2));
      expect(parseVoice('phone pe'), isA<Pay>());
    });

    test('script to Latin letters and names by sound', () {
      expect(tamilToLatin('மில்க்'), 'milk');
      expect(tamilToLatin('பிரெட்'), 'piret');
      expect(soundKey('Bread'), soundKey('piret'));
      expect(soundKey('Sugar'), soundKey(tamilToLatin('சுகர்')));
      expect(soundKey('Biscuit'), soundKey(tamilToLatin('பிஸ்கட்')));
      final products = ['Milk 500ml', 'Brown Bread', 'Bread', 'Sugar', 'Good Day Biscuit'];
      String? best(String said) => bestMatch(items0(said), products, name: (p) => p).best;
      expect(best('பிரெட்'), 'Bread');
      expect(best('சுகர்'), 'Sugar');
      expect(best('குட் டே பிஸ்கட்'), 'Good Day Biscuit');
      expect(best('பிரவுன் பிரெட்'), 'Brown Bread');
    });
  });

  test('replies in English or Tamil', () {
    const en = VoiceTalk(false), ta = VoiceTalk(true);
    expect(en.speakable(en.giveBack(180)), 'Give back 180 rupees.');
    expect(ta.speakable(ta.giveBack(96.5)), 'திருப்பித் தர வேண்டியது 96 ரூபாய் 50 பைசா.');
    expect(ta.mode(PayMode.upi), 'யுபிஐ');
    expect(ta.problem('₹200.00 is still to pay: a walk-in sale must be paid in full.'), startsWith('₹200.00 இன்னும் செலுத்த வேண்டும்'));
    expect(ta.problem('Change can only be given back from cash. Lower the other payments.'), startsWith('மீதிப் பணத்தை'));
    expect(ta.item(2, 'Nos', 'Milk'), 'Milk 2 Nos');
    expect(en.item(2, '', 'Milk'), '2 Milk');
  });
}

/// The product name in what was said, as the parser has it.
String items0(String said) => (parseVoice(said) as AddItems).items.single.name;
