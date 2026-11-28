// Tamil for voice POS: Tamil commands and numbers as the English words the parser knows, Tamil script written in
// Latin letters (so "மில்க்" can find Milk), and a sound key that matches names across both scripts.

/// Tamil words (in Tamil script, and as the English (India) recogniser writes Tamil) to the English words they mean.
/// A word with a case ending ("கேஷ்ல" in cash, "கேஷா" as cash) is found by its start: see [fromTamil].
const tamilWords = <String, String>{
  // Numbers.
  'ஒன்று': 'one', 'ஒன்னு': 'one', 'ஒண்ணு': 'one', 'ஒரு': 'one', 'இரண்டு': 'two', 'ரெண்டு': 'two', 'இரண்டை': 'two',
  'மூன்று': 'three', 'மூணு': 'three', 'நான்கு': 'four', 'நாலு': 'four', 'ஐந்து': 'five', 'அஞ்சு': 'five', 'அஞ்சி': 'five',
  'ஆறு': 'six', 'ஏழு': 'seven', 'எட்டு': 'eight', 'ஒன்பது': 'nine', 'ஒம்பது': 'nine', 'பத்து': 'ten',
  'பதினொன்று': 'eleven', 'பதினொன்னு': 'eleven', 'பன்னிரண்டு': 'twelve', 'பன்னெண்டு': 'twelve', 'பதினைந்து': 'fifteen',
  'பதினஞ்சு': 'fifteen', 'இருபது': 'twenty', 'இருபத்தி': 'twenty', 'இருபத்து': 'twenty', 'முப்பது': 'thirty',
  'முப்பத்தி': 'thirty', 'நாற்பது': 'forty', 'நாப்பது': 'forty', 'ஐம்பது': 'fifty', 'அம்பது': 'fifty',
  'அறுபது': 'sixty', 'எழுபது': 'seventy', 'எண்பது': 'eighty', 'தொண்ணூறு': 'ninety', 'நூறு': 'one hundred',
  'நூற்றி': 'one hundred', 'நூத்தி': 'one hundred', 'இருநூறு': 'two hundred', 'எரநூறு': 'two hundred',
  'முந்நூறு': 'three hundred', 'முன்னூறு': 'three hundred', 'நானூறு': 'four hundred', 'ஐநூறு': 'five hundred',
  'அஞ்சுநூறு': 'five hundred', 'அறுநூறு': 'six hundred', 'எழுநூறு': 'seven hundred', 'எண்ணூறு': 'eight hundred',
  'தொள்ளாயிரம்': 'nine hundred', 'ஆயிரம்': 'one thousand', 'ஆயிரத்து': 'one thousand', 'அரை': 'half', 'முக்கால்': 'three quarter',
  'டஜன்': 'dozen',
  'onnu': 'one', 'oru': 'one', 'rendu': 'two', 'randu': 'two', 'irandu': 'two', 'moonu': 'three', 'munu': 'three',
  'moondru': 'three', 'naalu': 'four', 'nalu': 'four', 'naangu': 'four', 'anju': 'five', 'anji': 'five', 'ainthu': 'five',
  'aindhu': 'five', 'aaru': 'six', 'ezhu': 'seven', 'elu': 'seven', 'ettu': 'eight', 'onbathu': 'nine',
  'ombodhu': 'nine', 'ombathu': 'nine', 'pathu': 'ten', 'padhu': 'ten', 'nooru': 'one hundred', 'aayiram': 'one thousand',
  'ayiram': 'one thousand', 'arai': 'half',
  // Units.
  'கிலோ': 'kg', 'கேஜி': 'kg', 'கிராம்': 'grams', 'லிட்டர்': 'litre', 'லிட்டர': 'litre', 'மில்லி': 'ml', 'எம்எல்': 'ml',
  'பாக்கெட்': 'packet', 'பாக்கட்': 'packet', 'பீஸ்': 'pieces', 'பாட்டில்': 'bottle', 'பெட்டி': 'box', 'எண்ணம்': 'pieces',
  // Payment modes.
  'கேஷ்': 'cash', 'கேஷு': 'cash', 'காசு': 'cash', 'காசா': 'cash', 'பணம்': 'cash', 'பணமா': 'cash', 'ரொக்கம்': 'cash',
  'ரொக்கமா': 'cash', 'யுபிஐ': 'upi', 'யூபிஐ': 'upi', 'ஜிபே': 'gpay', 'ஜீபே': 'gpay', 'போன்பே': 'phonepe',
  'பேடிஎம்': 'paytm', 'ஆன்லைன்': 'online', 'ஸ்கேன்': 'scan', 'கூகுள்': 'google', 'கார்டு': 'card', 'கார்ட்': 'card',
  'கார்டா': 'card', 'கடன்': 'credit', 'கடனா': 'credit', 'கடனுக்கு': 'credit', 'கிரெடிட்': 'credit', 'உதாரி': 'credit',
  'கூப்பன்': 'coupon', 'மீதி': 'rest', 'மீதியை': 'rest', 'பாக்கி': 'rest', 'பேலன்ஸ்': 'balance',
  'kaasu': 'cash', 'kasu': 'cash', 'panam': 'cash', 'rokkam': 'cash', 'kadan': 'credit', 'kadana': 'credit', 'meedhi': 'rest',
  'meethi': 'rest', 'baaki': 'rest',
  // Commands.
  'நீக்கு': 'remove', 'நீக்கவும்': 'remove', 'நீக்கிடு': 'remove', 'எடுத்துடு': 'remove', 'டெலீட்': 'remove', 'ரிமூவ்': 'remove',
  'கேன்சல்': 'cancel', 'சேர்': 'add', 'சேர்க்கவும்': 'add', 'போடு': 'add', 'போடுங்க': 'add', 'ஆட்': 'add',
  'அளவு': 'quantity', 'குவான்டிட்டி': 'quantity', 'மாற்று': 'change', 'மாத்து': 'change', 'மொத்தம்': 'total',
  'டோட்டல்': 'total', 'எவ்வளவு': 'how much', 'பிரிண்ட்': 'print', 'பிரின்ட்': 'print', 'அச்சிடு': 'print',
  'அச்சிடவும்': 'print', 'சேவ்': 'save', 'சேமி': 'save', 'சேமிக்கவும்': 'save', 'சேமித்து': 'save', 'சேவ்பண்ணு': 'save',
  'அண்ட்': 'and', 'மற்றும்': 'and', 'அப்புறம்': 'and', 'அப்பறம்': 'and', 'இன்னும்': 'add',
  'கஸ்டமர்': 'customer', 'வாடிக்கையாளர்': 'customer', 'மொபைல்': 'mobile', 'நம்பர்': 'number', 'எண்': 'number',
  'கிளியர்': 'clear', 'எல்லாம்': 'all', 'எல்லாத்தையும்': 'all', 'அழி': 'clear', 'பில்': 'bill', 'புது': 'new', 'புதிய': 'new', 'அடுத்து': 'next', 'அடுத்த': 'next',
  'நெக்ஸ்ட்': 'next', 'உதவி': 'help', 'ஹெல்ப்': 'help', 'அன்டூ': 'undo', 'திரும்ப': 'undo', 'நிறுத்து': 'stop',
  'ஸ்டாப்': 'stop', 'பே': 'pay', 'செலுத்து': 'pay', 'கட்டு': 'pay', 'பேமெண்ட்': 'payment',
  'neekku': 'remove', 'eduthudu': 'remove', 'podu': 'add', 'mothham': 'total', 'motham': 'total', 'evvalavu': 'how much',
  'achidu': 'print', 'nirutthu': 'stop', 'niruthu': 'stop', 'adutthu': 'next', 'aduthu': 'next',
  // Discount and points.
  'தள்ளுபடி': 'discount', 'டிஸ்கவுண்ட்': 'discount', 'டிஸ்கவுன்ட்': 'discount', 'சதவீதம்': 'percent', 'சதவிகிதம்': 'percent',
  'பர்சென்ட்': 'percent', 'பெர்சென்ட்': 'percent', 'புள்ளி': 'points', 'புள்ளிகள்': 'points', 'புள்ளிகளை': 'points',
  'பாயிண்ட்': 'points', 'பாயிண்ட்ஸ்': 'points', 'பாய்ண்ட்': 'points', 'பயன்படுத்து': 'use', 'பயன்படுத்தவும்': 'use',
  'யூஸ்': 'use', 'ரிடீம்': 'redeem', 'மேல': 'on', 'மேல்': 'on', 'க்கு': 'on',
  'thallupadi': 'discount', 'thallubadi': 'discount', 'pulli': 'points', 'pulligal': 'points',
  // Yes / no.
  'ஆமா': 'yes', 'ஆமாம்': 'yes', 'ஆம்': 'yes', 'சரி': 'ok', 'ஓகே': 'ok', 'ஓக்கே': 'ok', 'எஸ்': 'yes', 'சரிங்க': 'ok',
  'இல்லை': 'no', 'இல்ல': 'no', 'வேண்டாம்': 'no', 'வேணாம்': 'no', 'வேணா': 'no', 'நோ': 'no',
  'aama': 'yes', 'aamam': 'yes', 'sari': 'ok', 'seri': 'ok', 'venam': 'no', 'venaam': 'no', 'vendaam': 'no', 'illa': 'no',
  'illai': 'no',
  // Picking one: first, second...
  'முதல்': 'first', 'முதலாவது': 'first', 'முதல்ல': 'first', 'ரெண்டாவது': 'second', 'இரண்டாவது': 'second',
  'மூணாவது': 'third', 'மூன்றாவது': 'third', 'நாலாவது': 'fourth', 'கடைசி': 'last',
};

/// Polite and filler words said around the commands ("அண்ணா ரெண்டு பால் குடுங்க").
const tamilFillers = {
  'குடு', 'குடுங்க', 'கொடு', 'கொடுங்க', 'கொடுக்கவும்', 'வேணும்', 'வேண்டும்', 'அண்ணா', 'அக்கா', 'சார்', 'மேடம்', 'ரூபாய்',
  'ரூபா', 'ரூ', 'பண்ணு', 'பண்ணுங்க', 'பண்ணவும்', 'செய்', 'செய்யவும்', 'தான்', 'ல', 'ஆ', 'மா', 'ப்ளீஸ்', 'அது', 'இது', 'ஆக', 'பண்ணி', 'செஞ்சு', 'பண்ணிடு', 'வை', 'வச்சு',
  'kudu', 'kudunga', 'kodunga', 'venum', 'anna', 'akka', 'rooba', 'ruba', 'pannu', 'pannunga', 'thaan',
};

/// Case endings a command word may carry: "கேஷ்ல" (in cash), "கார்டுல", "கடனுக்கு", "கேஷா".
const _endings = ['ுக்கு', 'க்கு', 'ில்', 'ல்', 'ல', 'ா', 'ஆ', 'ை', 'ு', 'ே'];

bool hasTamil(String s) => RegExp(r'[஀-௿]').hasMatch(s);

/// One spoken word as English words ("ரெண்டு" → ["two"], "ஐநூறு" → ["five", "hundred"]), [] for a filler, or null
/// when it is not a Tamil command or number word.
List<String>? fromTamil(String word) {
  if (tamilFillers.contains(word)) return const [];
  var english = tamilWords[word];
  if (english == null && hasTamil(word)) {
    for (final end in _endings) {
      if (word.length > end.length + 1 && word.endsWith(end)) {
        final stem = word.substring(0, word.length - end.length);
        english = tamilWords[stem] ?? tamilWords['$stem்'];
        if (english != null) break;
      }
    }
  }
  return english?.split(' ');
}

const _consonants = {
  'க': 'k', 'ங': 'ng', 'ச': 's', 'ஞ': 'nj', 'ட': 't', 'ண': 'n', 'த': 'th', 'ந': 'n', 'ப': 'p', 'ம': 'm', 'ய': 'y',
  'ர': 'r', 'ல': 'l', 'வ': 'v', 'ழ': 'zh', 'ள': 'l', 'ற': 'r', 'ன': 'n', 'ஜ': 'j', 'ஷ': 'sh', 'ஸ': 's', 'ஹ': 'h',
};
const _vowels = {'அ': 'a', 'ஆ': 'aa', 'இ': 'i', 'ஈ': 'ee', 'உ': 'u', 'ஊ': 'oo', 'எ': 'e', 'ஏ': 'e', 'ஐ': 'ai', 'ஒ': 'o', 'ஓ': 'o', 'ஔ': 'au'};
const _signs = {'ா': 'aa', 'ி': 'i', 'ீ': 'ee', 'ு': 'u', 'ூ': 'oo', 'ெ': 'e', 'ே': 'e', 'ை': 'ai', 'ொ': 'o', 'ோ': 'o', 'ௌ': 'au'};
const _virama = '்';

/// Tamil script in Latin letters: "மில்க்" → "milk", "பிரெட்" → "piret", "௫" → "5". Other text is kept.
String tamilToLatin(String s) {
  final out = StringBuffer();
  final chars = s.split('');
  for (var i = 0; i < chars.length; i++) {
    final c = chars[i];
    final digit = '௦௧௨௩௪௫௬௭௮௯'.indexOf(c);
    if (digit >= 0) {
      out.write(digit);
    } else if (_consonants.containsKey(c)) {
      out.write(_consonants[c]);
      final next = i + 1 < chars.length ? chars[i + 1] : '';
      if (next == _virama) {
        i++;
      } else if (_signs.containsKey(next)) {
        out.write(_signs[next]);
        i++;
      } else {
        out.write('a');
      }
    } else if (_vowels.containsKey(c)) {
      out.write(_vowels[c]);
    } else if (c == 'ஃ') {
      out.write('f');
    } else if (!_signs.containsKey(c) && c != _virama) {
      out.write(c);
    }
  }
  return out.toString();
}

/// A name's sound with Tamil's letter sounds merged (b/p, d/t, g/k, j/ch/s, f/p, w/v, z/s) and its vowels and doubled
/// letters dropped: Bread and பிரெட் ("piret") both "prt", Milk and மில்க் "mlk", Sugar and சுகர் "skr".
String soundKey(String latin) {
  var s = latin.toLowerCase().replaceAll(RegExp('[^a-z]'), '');
  s = s
      .replaceAll('zh', 'l')
      .replaceAll(RegExp('ph|f'), 'p')
      .replaceAll(RegExp('th|dh'), 't')
      .replaceAll(RegExp('sh|ch|x'), 's')
      .replaceAll(RegExp('c(?=[eiy])'), 's')
      .replaceAll(RegExp('ck|c|q|g'), 'k')
      .replaceAll('b', 'p')
      .replaceAll('d', 't')
      .replaceAll(RegExp('[jz]'), 's')
      .replaceAll('w', 'v')
      .replaceAll('h', '')
      .replaceAll(RegExp('[aeiouy]'), '');
  return s.replaceAllMapped(RegExp(r'(.)\1+'), (m) => m[1]!);
}
