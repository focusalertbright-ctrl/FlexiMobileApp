import '../pos_repository.dart';
import 'tamil_words.dart';

// Voice POS: what the cashier says, as commands the POS screen carries out. Plain English with digits or number words,
// as the phone's speech recognition (English, India) writes it:
//   "2 milk and 3 bread"  "milk 2"  "add sugar 1 kg"  "half kg dal"   → add to the bill
//   "remove milk"  "undo"  "milk quantity 5"  "change bread to 3"    → change the bill
//   "customer 98765 43210"  "customer Ravi"                          → choose the customer
//   "pay cash"  "cash 500"  "UPI 200 cash rest"  "credit"            → take the payment and save
//   "use points"  "no points"                                      → the customer's loyalty points on this bill
//   "discount 10 percent"  "discount 50 rupees"  "no discount"     → the overall discount
//   "discount 5 percent on milk"  "milk discount 10 rupees"        → a line's discount
//   "total"  "print"  "clear bill"  "help"  "yes" / "no"  "save" / "save and print"
// Tamil too, in Tamil script or as the English recogniser writes it: "ரெண்டு பால்", "பால் நீக்கு", "கேஷ்ல 500",
// "மீதி யுபிஐ", "சேவ் பண்ணி பிரிண்ட்" (tamil_words.dart); product names said in Tamil script are matched by sound.

sealed class VoiceCommand {
  const VoiceCommand();
}

/// One product said with its quantity; [unit] when one was said ("kg", "g", "ml", "litre"...).
class SpokenItem {
  const SpokenItem(this.name, [this.quantity = 1, this.unit = '']);

  final String name;
  final double quantity;
  final String unit;

  /// Said in grams or millilitres ("500 grams").
  bool get small => unit == 'g' || unit == 'ml';

  @override
  String toString() => '$quantity${unit.isEmpty ? '' : ' $unit'} × $name';
}

class AddItems extends VoiceCommand {
  const AddItems(this.items);
  final List<SpokenItem> items;
}

class RemoveItem extends VoiceCommand {
  const RemoveItem(this.name);
  final String name;
}

class SetQuantity extends VoiceCommand {
  const SetQuantity(this.name, this.quantity);
  final String name;
  final double quantity;
}

/// One payment said: its mode and amount; null amount: what the other payments leave of the bill ("rest", or the only one).
class SpokenPayment {
  const SpokenPayment(this.mode, [this.amount]);
  final PayMode mode;
  final double? amount;
}

class Pay extends VoiceCommand {
  const Pay(this.payments);
  final List<SpokenPayment> payments;
}

class ChooseCustomer extends VoiceCommand {
  const ChooseCustomer(this.query);

  /// The mobile number (digits only) or the name.
  final String query;
}

/// "first", "second", "number 2": one of the products offered when a name matched several.
class Pick extends VoiceCommand {
  const Pick(this.index);
  final int index;
}

/// "use points" ([on]) / "no points": the customer's points on this bill (POS Settings › redeem).
class UsePoints extends VoiceCommand {
  const UsePoints(this.on);
  final bool on;
}

/// A discount: on the bill ([product] empty) or on one line; in % or ([rupees]) ₹; [value] 0 takes it off.
class GiveDiscount extends VoiceCommand {
  const GiveDiscount(this.value, {this.rupees = false, this.product = ''});
  final double value;
  final bool rupees;
  final String product;
}

class Undo extends VoiceCommand {
  const Undo();
}

class ClearBill extends VoiceCommand {
  const ClearBill();
}

class Total extends VoiceCommand {
  const Total();
}

class PrintBill extends VoiceCommand {
  const PrintBill();
}

class Help extends VoiceCommand {
  const Help();
}

class Yes extends VoiceCommand {
  const Yes();
}

/// "Save and print": the answer to "Save, or save and print?".
class SaveAndPrint extends VoiceCommand {
  const SaveAndPrint();
}

class No extends VoiceCommand {
  const No();
}

class StopListening extends VoiceCommand {
  const StopListening();
}

class NotUnderstood extends VoiceCommand {
  const NotUnderstood(this.text);
  final String text;
}

const _yes = {'yes', 'yeah', 'yep', 'ok', 'okay', 'confirm', 'confirmed', 'sure', 'correct', 'right', 'save', 'save it', 'done', 'go ahead', 'haan', 'ha', 'han', 'sari', 'seri', 'aamam', 'next', 'new sale', 'next sale', 'next bill', 'new bill'};
const _no = {'no', 'nope', 'cancel', 'back', 'wait', 'nahi', 'nahin', 'illa', 'illai', 'vendam', 'venda', 'dont', "don't"};
const _stop = {'stop', 'stop listening', 'mic off', 'quiet', 'shut up', 'bye'};
const _savePrint = {'save and print', 'save print', 'print and save', 'print save', 'save with print', 'save and print it', 'print it and save'};
const _clear = {'bill clear', 'all clear', 'all remove', 'clear all bill', 'clear', 'clear bill', 'clear all', 'cancel bill', 'cancel sale', 'reset', 'start again', 'empty bill', 'delete bill', 'delete all', 'remove all'};
const _total = {'total', 'bill total', 'how much', 'amount', 'bill amount', 'what is the total', 'whats the total', "what's the total", 'total amount', 'total how much', 'bill how much', 'how much total'};
const _print = {'print', 'print bill', 'print it', 'print the bill', 'print last bill', 'print receipt', 'reprint'};
const _undo = {'undo', 'remove last', 'delete last', 'remove the last', 'delete the last', 'last one remove', 'cancel last'};
const _help = {'help', 'what can i say', 'commands', 'how to use'};

const _ones = {
  'zero': 0, 'one': 1, 'two': 2, 'three': 3, 'four': 4, 'five': 5, 'six': 6, 'seven': 7, 'eight': 8, 'nine': 9, 'ten': 10,
  'eleven': 11, 'twelve': 12, 'thirteen': 13, 'fourteen': 14, 'fifteen': 15, 'sixteen': 16, 'seventeen': 17, 'eighteen': 18,
  'nineteen': 19,
};
const _tens = {'twenty': 20, 'thirty': 30, 'forty': 40, 'fifty': 50, 'sixty': 60, 'seventy': 70, 'eighty': 80, 'ninety': 90};

/// Unit words after a quantity, to the unit they mean.
const _units = {
  'kg': 'kg', 'kgs': 'kg', 'kilo': 'kg', 'kilos': 'kg', 'kilogram': 'kg', 'kilograms': 'kg', 'kilogramme': 'kg',
  'g': 'g', 'gm': 'g', 'gms': 'g', 'gram': 'g', 'grams': 'g', 'gramme': 'g', 'grammes': 'g',
  'l': 'l', 'ltr': 'l', 'litre': 'l', 'litres': 'l', 'liter': 'l', 'liters': 'l',
  'ml': 'ml', 'millilitre': 'ml', 'millilitres': 'ml', 'milliliter': 'ml', 'milliliters': 'ml',
  'pc': 'pc', 'pcs': 'pc', 'piece': 'pc', 'pieces': 'pc', 'nos': 'pc', 'no': 'pc', 'number': 'pc', 'numbers': 'pc',
  'packet': 'pkt', 'packets': 'pkt', 'pack': 'pkt', 'packs': 'pkt', 'pkt': 'pkt', 'box': 'box', 'boxes': 'box',
  'bottle': 'btl', 'bottles': 'btl', 'dozens': 'dz',
};

/// Words that name a payment mode ("credit card" is a card, not Credit; "google pay" is UPI).
PayMode? _mode(List<String> t, int i, void Function(int used) took) {
  final w = t[i], next = i + 1 < t.length ? t[i + 1] : '';
  if ((w == 'credit' || w == 'debit') && next == 'card') {
    took(2);
    return PayMode.card;
  }
  if ((w == 'google' || w == 'phone') && (next == 'pay' || next == 'pe')) {
    took(2);
    return PayMode.upi;
  }
  if (w == 'on' && next == 'credit') {
    took(2);
    return PayMode.credit;
  }
  final m = switch (w) {
    'cash' || 'kash' || 'cache' || 'catch' => PayMode.cash,
    'upi' || 'gpay' || 'phonepe' || 'paytm' || 'bhim' || 'qr' || 'scan' || 'online' => PayMode.upi,
    'card' || 'swipe' || 'debit' => PayMode.card,
    'credit' || 'udhaar' || 'udhar' || 'kadan' || 'account' || 'later' => PayMode.credit,
    'other' || 'others' || 'wallet' => PayMode.other,
    'coupon' || 'voucher' || 'gift' => PayMode.coupon,
    _ => null,
  };
  if (m != null) took(1);
  return m;
}

/// The words as recognition writes them: lower case, ₹ / Rs / rupees taken off, "1,000" as 1000, punctuation gone.
List<String> words(String text) {
  var s = text.toLowerCase().replaceAll('%', ' percent ').replaceAll(RegExp(r'\bper cent\b'), 'percent').replaceAll('₹', ' ').replaceAll(RegExp('[\u200B-\u200D]'), '').replaceAllMapped(RegExp(r'(\d),(\d)'), (m) => '${m[1]}${m[2]}');
  // Tamil: command and number words as English, the rest (product names) in Latin letters.
  s = s
      .replaceAll(RegExp(r'[^\u0B80-\u0BFFa-z0-9.\s]'), ' ')
      .split(RegExp(r'\s+'))
      .map((w) => fromTamil(w)?.join(' ') ?? (hasTamil(w) ? tamilToLatin(w) : w))
      .join(' ');
  // "2kg", "500ml": the number apart from its unit; "u p i" spelt out: UPI.
  s = s.replaceAllMapped(RegExp(r'(\d)([a-z])'), (m) => '${m[1]} ${m[2]}').replaceAll(RegExp(r'\bu\.? ?p\.? ?i\b'), 'upi');
  s = s.replaceAll(RegExp(r'[^a-z0-9.\s]'), ' ').replaceAll(RegExp(r'(?<!\d)\.|\.(?!\d)'), ' ');
  return [
    for (final w in s.split(RegExp(r'\s+')))
      if (w.isNotEmpty && !const {'rs', 'rupees', 'rupee', 'please', 'the', 'of', 'only'}.contains(w)) w,
  ];
}

/// A number at [i] (digits, "two", "twenty five", "two hundred", "one thousand five hundred", "half", "dozen"):
/// its value and the words it took, or null.
(double, int)? number(List<String> t, int i) {
  if (i >= t.length) return null;
  final digits = double.tryParse(t[i]);
  if (digits != null) {
    // "1 and half", "2 dozen".
    if (i + 2 < t.length && t[i + 1] == 'and' && t[i + 2] == 'half') return (digits + .5, 3);
    if (i + 1 < t.length && (t[i + 1] == 'dozen' || t[i + 1] == 'dozens')) return (digits * 12, 2);
    return (digits, 1);
  }
  var j = i;
  double total = 0, part = 0;
  var any = false;
  while (j < t.length) {
    final w = t[j];
    if (_ones.containsKey(w)) {
      part += _ones[w]!;
    } else if (_tens.containsKey(w)) {
      part += _tens[w]!;
    } else if (w == 'hundred' && any) {
      part = (part == 0 ? 1 : part) * 100;
    } else if (w == 'thousand' && any) {
      total += (part == 0 ? 1 : part) * 1000;
      part = 0;
    } else if (w == 'and' && any && j + 1 < t.length && (_ones.containsKey(t[j + 1]) || _tens.containsKey(t[j + 1]) || t[j + 1] == 'half')) {
      // "one hundred and twenty", "one and half".
    } else if (w == 'half' && (any || j == i)) {
      part += .5;
      any = true;
      j++;
      break;
    } else if (w == 'quarter' && j == i) {
      part = .25;
      any = true;
      j++;
      break;
    } else if (w == 'dozen' && (any || j == i)) {
      part = (part == 0 ? 1 : part) * 12;
      any = true;
      j++;
      break;
    } else {
      break;
    }
    any = true;
    j++;
  }
  if (!any) return null;
  // A trailing "and" belongs to the next item.
  while (j > i && t[j - 1] == 'and') {
    j--;
  }
  return (total + part, j - i);
}

bool _isNumber(List<String> t, int i) => number(t, i) != null;

/// What the cashier said, as a command. [choosing]: products were offered ("which one?"), so "first" / "2" pick one.
VoiceCommand parseVoice(String text, {bool choosing = false}) {
  final t = words(text);
  if (t.isEmpty) return NotUnderstood(text);
  final all = t.join(' ');
  if (choosing) {
    final pick = _pick(t);
    if (pick != null) return Pick(pick);
  }
  if (_savePrint.contains(all)) return const SaveAndPrint();
  if (_yes.contains(all)) return const Yes();
  if (_stop.contains(all)) return const StopListening();
  if (_no.contains(all)) return const No();
  if (_clear.contains(all)) return const ClearBill();
  if (_total.contains(all)) return const Total();
  if (_print.contains(all)) return const PrintBill();
  if (_undo.contains(all)) return const Undo();
  if (_help.contains(all)) return const Help();

  // The customer: "customer 98765 43210", "mobile number 9876543210", "customer Ravi Kumar".
  if (const {'customer', 'mobile', 'phone', 'party', 'name'}.contains(t.first) && !(t.length > 1 && (t[1] == 'pe' || t[1] == 'pay'))) {
    var rest = t.skip(1).where((w) => !const {'number', 'no', 'is', 'name'}.contains(w)).toList();
    final joined = rest.join();
    if (RegExp(r'^\d{4,}$').hasMatch(joined)) return ChooseCustomer(joined);
    rest = rest.where((w) => !RegExp(r'^\d+$').hasMatch(w)).toList();
    return rest.isEmpty ? NotUnderstood(text) : ChooseCustomer(rest.join(' '));
  }

  final points = _points(t);
  if (points != null) return points;
  final discount = _discount(t, rupeesSaid: _rupeesSaid.hasMatch(text.toLowerCase()));
  if (discount != null) return discount;

  final pay = _pay(t);
  if (pay != null) return pay;

  // "remove milk", "delete 2 bread" (all of it); in Tamil the verb comes last ("பால் நீக்கு").
  const removes = {'remove', 'delete', 'cancel', 'minus', 'drop'};
  if (t.length > 1 && (removes.contains(t.first) || removes.contains(t.last))) {
    var rest = removes.contains(t.first) ? t.skip(1).toList() : t.take(t.length - 1).toList();
    final n = number(rest, 0);
    if (n != null && rest.length > n.$2) rest = rest.skip(n.$2).toList();
    return RemoveItem(rest.join(' '));
  }

  // "milk quantity 5", "change bread to 3", "set sugar 2", "make it ... ".
  final setQty = _setQuantity(t);
  if (setQty != null) return setQty;

  final items = _items(t.first == 'add' || t.first == 'and' || t.first == 'plus' ? t.skip(1).toList() : t);
  return items.isEmpty ? NotUnderstood(text) : AddItems(items);
}

/// Rupees said with the amount ("50 rupees", "₹50", "Rs 50", "ரூபாய்"): words() drops them, so they are looked for here.
final _rupeesSaid = RegExp(r'₹|\brs\b|\brupees?\b|\brooba\b|\bruba\b|ரூபா|ரூ\s');

/// "use points", "redeem points", "points" / "no points", "don't use points", "remove points".
UsePoints? _points(List<String> t) {
  if (!t.any((w) => w == 'points' || w == 'point')) return null;
  const on = {'use', 'redeem', 'apply', 'points', 'point', 'my', 'his', 'her', 'customer', 'all', 'add', 'ok', 'yes'};
  const off = {'no', 'not', 'remove', 'cancel', 'dont', 'don', 't', 'without', 'off', 'delete', 'clear'};
  if (t.every((w) => on.contains(w) || off.contains(w))) return UsePoints(!t.any(off.contains));
  return null;
}

/// "discount 10 percent", "10 percent discount", "discount 50 rupees", "give 5 percent off on milk",
/// "milk discount 10", "remove discount", "no discount on milk". No unit: percent up to 100, rupees above.
GiveDiscount? _discount(List<String> t, {required bool rupeesSaid}) {
  final hasDiscount = t.contains('discount') || t.contains('discounts');
  final percent = t.contains('percent') || t.contains('percentage');
  if (!hasDiscount && !(t.contains('off') && (percent || rupeesSaid))) return null;
  const words = {
    'discount', 'discounts', 'off', 'on', 'for', 'to', 'percent', 'percentage', 'give', 'apply', 'add', 'set', 'a', 'an', 'is', 'as',
    'make', 'it', 'please', 'with', 'in', 'at', 'from',
  };
  const whole = {'bill', 'overall', 'total', 'whole', 'entire', 'all', 'full'};
  const removes = {'remove', 'no', 'cancel', 'delete', 'clear', 'without', 'dont', 'don', 't', 'zero'};
  double? value;
  final name = <String>[];
  var i = 0;
  while (i < t.length) {
    final n = value == null ? number(t, i) : null;
    if (n != null) {
      value = n.$1;
      i += n.$2;
      continue;
    }
    if (!words.contains(t[i]) && !whole.contains(t[i]) && !removes.contains(t[i])) name.add(t[i]);
    i++;
  }
  final product = name.join(' ');
  if (value == null) {
    // "remove discount", "no discount on milk".
    return t.any(removes.contains) ? GiveDiscount(0, product: product) : null;
  }
  return GiveDiscount(value, rupees: !percent && (rupeesSaid || value > 100), product: product);
}

int? _pick(List<String> t) {
  const ordinals = {'first': 1, 'second': 2, 'third': 3, 'fourth': 4, 'fifth': 5, 'sixth': 6, 'last': -1};
  final rest = t.where((w) => !const {'number', 'no', 'option', 'one', 'item'}.contains(w) || t.length == 1).toList();
  if (rest.length == 1) {
    if (ordinals.containsKey(rest.single)) return ordinals[rest.single];
    final n = number(rest, 0);
    if (n != null && n.$1 >= 1 && n.$1 <= 20 && n.$1 == n.$1.roundToDouble()) return n.$1.toInt();
  }
  if (t.length == 2 && ordinals.containsKey(t.first) && t.last == 'one') return ordinals[t.first];
  return null;
}

/// "pay cash", "cash 500", "paid by gpay", "UPI 200 and cash rest", "500 cash", "credit", "full cash".
Pay? _pay(List<String> t) {
  const filler = {'pay', 'paid', 'payment', 'by', 'in', 'through', 'thru', 'with', 'via', 'and', 'full', 'fully', 'completely', 'mode', 'is', 'given', 'customer', 'gave', 'take', 'received'};
  const rest = {'rest', 'balance', 'remaining', 'baaki', 'baki', 'remainder'};
  final out = <SpokenPayment>[];
  double? pendingAmount; // "500 cash": the amount before its mode
  var sawMode = false;
  var i = 0;
  while (i < t.length) {
    final w = t[i];
    var used = 0;
    final mode = _mode(t, i, (n) => used = n);
    if (mode != null) {
      i += used;
      sawMode = true;
      double? amount = pendingAmount;
      pendingAmount = null;
      if (amount == null && i < t.length) {
        final n = number(t, i);
        if (n != null) {
          amount = n.$1;
          i += n.$2;
        } else if (rest.contains(t[i])) {
          i++;
        }
      }
      out.add(SpokenPayment(mode, amount));
      continue;
    }
    if (filler.contains(w) || rest.contains(w)) {
      i++;
      continue;
    }
    final n = number(t, i);
    if (n != null && pendingAmount == null) {
      pendingAmount = n.$1;
      i += n.$2;
      continue;
    }
    return null; // another word: not a payment ("cash" in a product name is said with the product)
  }
  if (!sawMode || pendingAmount != null) return null;
  // A sentence of only "and"s and modes needs a "pay" or a lone mode: "cash" alone is a payment.
  return Pay(out);
}

SetQuantity? _setQuantity(List<String> t) {
  // "பால் 5 மாத்து": the verb last.
  const verbs = {'set', 'change', 'make', 'update'};
  if (t.length > 2 && verbs.contains(t.last) && !verbs.contains(t.first)) t = [t.last, ...t.take(t.length - 1)];
  final lead = verbs.contains(t.first);
  final words = lead ? t.skip(1).toList() : t;
  final at = words.indexWhere((w) => w == 'quantity' || w == 'qty' || w == 'to' || w == 'as');
  if (lead && at < 0 && words.length > 1) {
    // "set milk 2"
    final n = number(words, words.length - 1);
    return n == null ? null : SetQuantity(words.take(words.length - 1).join(' '), n.$1);
  }
  if (at <= 0 || (!lead && words[at] != 'quantity' && words[at] != 'qty')) return null;
  var after = at + 1;
  if (after < words.length && (words[after] == 'to' || words[after] == 'as')) after++;
  final n = number(words, after);
  if (n == null || after + n.$2 < words.length - 1) return null;
  final name = words.take(at).where((w) => w != 'quantity' && w != 'qty').join(' ');
  return name.isEmpty ? null : SetQuantity(name, n.$1);
}

/// The products in "2 milk and 3 bread", "milk 2 bread 3", "half kg sugar", "amul milk 500 ml 2".
List<SpokenItem> _items(List<String> t) {
  if (t.isEmpty) return const [];
  // Said quantity-first ("2 milk") or name-first ("milk 2"). "to"/"for"/"won" heard for 2/4/1 at the start.
  // ... and after "and" ("2 milk and to bread").
  const heard = {'to': '2', 'too': '2', 'tu': '2', 'for': '4', 'fore': '4', 'won': '1', 'a': '1', 'an': '1', 'tree': '3', 'free': '3', 'ate': '8'};
  t = [
    for (final (j, w) in t.indexed)
      heard.containsKey(w) && (j == 0 || const {'and', 'plus', 'then', 'also'}.contains(t[j - 1])) && j + 1 < t.length && !_isNumber(t, j + 1)
          ? heard[w]!
          : w,
  ];
  final leading = _isNumber(t, 0);
  final out = <SpokenItem>[];
  var name = <String>[];
  double? qty;
  var unit = '';

  void flush() {
    // "and" inside a name stays ("bread and butter"); at either end it joined two items.
    const joins = {'and', 'plus', 'also', 'then'};
    while (name.isNotEmpty && joins.contains(name.first)) {
      name.removeAt(0);
    }
    while (name.isNotEmpty && joins.contains(name.last)) {
      name.removeLast();
    }
    final n = name.join(' ');
    if (n.isNotEmpty) out.add(SpokenItem(n, qty ?? 1, unit));
    name = [];
    qty = null;
    unit = '';
  }

  var i = 0;
  while (i < t.length) {
    final w = t[i];
    if (const {'and', 'plus', 'also', 'then'}.contains(w) && name.isNotEmpty && (leading ? _isNumber(t, i + 1) : qty != null)) {
      flush();
      i++;
      continue;
    }
    final n = number(t, i);
    if (n == null) {
      if (!leading && qty != null) flush(); // "milk 2 bread": the 2 closed milk
      name.add(w);
      i++;
      continue;
    }
    final next = i + n.$2;
    final u = next < t.length ? _units[t[next]] : null;
    if (leading) {
      if (name.isEmpty && qty == null) {
        // The item's quantity, with its unit ("2 x milk", "2 into milk": the times sign said).
        qty = n.$1;
        unit = u ?? '';
        i = next + (u == null ? 0 : 1);
        while (i < t.length - 1 && const {'x', 'into', 'times', 'star'}.contains(t[i])) {
          i++;
        }
        continue;
      }
      if (u != null || next >= t.length) {
        // "2 amul milk 500 ml": part of the name ("2 milk 3": 3 more of it is not said that way).
        name.addAll(t.sublist(i, next + (u == null ? 0 : 1)));
        i = next + (u == null ? 0 : 1);
        continue;
      }
      flush(); // "2 milk 3 bread": a new item
      continue;
    }
    // Name first: the number closes the item, unless more number follows ("amul milk 500 ml 2").
    final after = next + (u == null ? 0 : 1);
    if (name.isEmpty) {
      name.addAll(t.sublist(i, after)); // a name that starts with a number after all ("7 up")
      i = after;
      continue;
    }
    if (qty != null) flush();
    if (u != null && after < t.length && _isNumber(t, after)) {
      name.addAll(t.sublist(i, after));
      i = after;
      continue;
    }
    qty = n.$1;
    unit = u ?? '';
    i = after;
  }
  flush();
  return out;
}

/// The best of [options] for a spoken product name: an exact name or code, a name that starts with it, one with all
/// its words; null with [candidates] when several match about as well (asked "which one?").
class ProductMatch<T> {
  const ProductMatch(this.best, this.candidates);

  final T? best;
  final List<T> candidates;
}

String _plain(String s) => s.toLowerCase().replaceAll(RegExp(r'[^a-z0-9]+'), ' ').trim();

/// How well [name] / [code] fit what was said: 100 the exact name or code; 70-84 when every word said is in the name
/// (more for more of the name, its sizes "500ml" / "1 litre" aside; a little more when it starts with them; less for a
/// word only begun or a letter off: "milk" fits Milkybar less than Milk 500ml); by sound for Tamil script; else some.
/// "milk" fits "Milk Bikis" and "Aavin Milk 500ml" about as well, so the cashier is asked which.
double matchScore(String spoken, String name, [String code = '']) {
  final s = _plain(spoken), n = _plain(name);
  if (s.isEmpty || n.isEmpty) return 0;
  final compact = s.replaceAll(' ', '');
  if (code.isNotEmpty && _plain(code).replaceAll(' ', '') == compact) return 100;
  if (n == s || n.replaceAll(' ', '') == compact) return 100;
  final said = s.split(' '), own = n.split(' ');
  final words = own.where((o) => !RegExp(r'\d').hasMatch(o) && !_units.containsKey(o)).length;
  var whole = 0, part = 0;
  for (final w in said) {
    if (own.contains(w)) {
      whole++;
    } else if (own.any((o) => o.startsWith(w) || (w.length > 3 && _near(o, w)))) {
      part++;
    }
  }
  if (whole + part == said.length) {
    return 70 + 10 * (said.length / (words == 0 ? 1 : words)).clamp(0, 1).toDouble() + (n.startsWith(s) ? 4 : 0) - 10 * part;
  }
  final sound = _soundScore(said, own);
  return sound > 0 ? sound : 50 * (whole + part) / said.length;
}

/// By sound, for a name said in Tamil script ("பிரெட்" → "piret" for Bread): 75 the whole name, 58-73 every word.
double _soundScore(List<String> said, List<String> own) {
  if (soundKey(said.join()) == soundKey(own.join()) && soundKey(own.join()).length >= 2) return 75;
  final ownKeys = [for (final o in own) soundKey(o)];
  bool has(String w) {
    final k = soundKey(w);
    if (k.isEmpty) return RegExp(r'^\d+$').hasMatch(w) && own.contains(w);
    return ownKeys.any((o) => o == k || (k.length >= 3 && o.length >= 3 && (o.startsWith(k) || k.startsWith(o))));
  }

  return said.every(has) ? 58 + 15 * (said.length / own.length).clamp(0, 1) : 0;
}

/// One letter different (recognition writes "suger" for sugar, "bred" for bread).
bool _near(String a, String b) {
  if ((a.length - b.length).abs() > 1) return false;
  if (a.startsWith(b) || b.startsWith(a)) return true;
  var i = 0, j = 0, diff = 0;
  while (i < a.length && j < b.length) {
    if (a[i] == b[j]) {
      i++;
      j++;
      continue;
    }
    if (++diff > 1) return false;
    if (a.length > b.length) {
      i++;
    } else if (b.length > a.length) {
      j++;
    } else {
      i++;
      j++;
    }
  }
  return diff + (a.length - i) + (b.length - j) <= 1;
}

ProductMatch<T> bestMatch<T>(String spoken, List<T> options, {required String Function(T) name, String Function(T)? code}) {
  final scored = [for (final (i, o) in options.indexed) (o, matchScore(spoken, name(o), code?.call(o) ?? ''), i)]
    ..sort((a, b) => b.$2 != a.$2 ? b.$2.compareTo(a.$2) : a.$3.compareTo(b.$3)); // ties in the list's order
  final good = scored.where((s) => s.$2 >= 55).toList();
  if (good.isEmpty) return ProductMatch(null, const []);
  final top = good.first.$2;
  final close = [for (final s in good) if (s.$2 >= top - 5) s.$1];
  if (close.length == 1 || top == 100 && good.where((s) => s.$2 == 100).length == 1) return ProductMatch(good.first.$1, close);
  return ProductMatch(null, close.take(6).toList());
}

/// A spoken amount: "₹1,250.50" as "1250 rupees 50 paise" reads easily; whole rupees without paise.
String spokenMoney(double v) {
  final rupees = v.truncate(), paise = ((v - rupees) * 100).round();
  return paise == 0 ? '$rupees rupees' : '$rupees rupees $paise paise';
}
