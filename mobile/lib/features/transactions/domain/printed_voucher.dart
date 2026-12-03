import '../../../core/format.dart';

/// A stored voucher as it is printed (supabase public.voucher_print).
class PrintedVoucher {
  PrintedVoucher.fromJson(Map<String, dynamic> j)
      : title = _s(j['title']),
        kind = _s(j['kind']),
        number = _s(j['number']),
        date = DateTime.parse(_s(j['date'])),
        dueDate = DateTime.tryParse(_s(j['dueDate'])),
        orderNo = _s(j['orderNo']),
        orderDate = DateTime.tryParse(_s(j['orderDate'])),
        currency = _s(_m(j['currency'])['name']).isNotEmpty ? _s(_m(j['currency'])['name']) : _s(_m(j['currency'])['code']),
        suspended = (j['status'] as num?)?.toInt() == 1,
        company = PrintedAddress.fromJson(j['company']),
        party = j['party'] == null ? null : PrintedAddress.fromJson(j['party']),
        placeOfSupply = _s(j['placeOfSupply']),
        account = _s(j['account']),
        lines = [for (final l in (j['lines'] as List? ?? const [])) PrintedLine.fromJson(Map<String, dynamic>.from(l as Map))],
        custom = [for (final c in (j['custom'] as List? ?? const [])) (_s((c as Map)['label']), _s(c['value']))],
        footer = [for (final f in (j['footer'] as List? ?? const [])) (_s((f as Map)['label']), _n(f['value']))],
        footerRates = {for (final f in (j['footer'] as List? ?? const [])) _s((f as Map)['label']): _n(f['rate'])},
        totals = {for (final e in ((j['totals'] as Map?) ?? const {}).entries) '${e.key}': _n(e.value)},
        points = j['points'] is Map ? _n((j['points'] as Map)['balance']) : null;


  final String title, kind, number, orderNo, placeOfSupply, account;

  /// The voucher's currency (INR, USD, ...); empty when the server gave none.
  final String currency;
  final DateTime date;
  final DateTime? dueDate, orderDate;
  final bool suspended;
  final PrintedAddress company;
  final PrintedAddress? party;
  final List<PrintedLine> lines;
  final List<(String, String)> custom;
  final List<(String, double)> footer;

  /// A footer amount's % by its label (a percentage input: "Discount" 5); 0 when given in rupees.
  final Map<String, double> footerRates;
  final Map<String, double> totals;

  /// A POS bill to a customer: their loyalty points balance after this bill; null otherwise.
  final double? points;

  double total(String key) => totals[key] ?? 0;

  /// The lines' discounts, as a positive amount.
  double get lineDiscount => lines.fold(0.0, (t, l) => t + l.discount.abs());

  /// The footer's discounts (Discount, Overall Dis...), as a positive amount.
  double get billDiscount => footer.where((f) => isDiscountLabel(f.$1)).fold(0.0, (t, f) => t + f.$2.abs());

  /// Everything the customer was given off: line and bill discounts.
  double get savings => lineDiscount + billDiscount;

  /// "Bill discount 5%": a footer discount's label with its %.
  String footerLabel(String label) {
    final rate = percentText(footerRates[label] ?? 0);
    return rate.isEmpty ? label : '$label $rate';
  }
}

/// A footer amount that is a discount (Discount, Overall Dis, Bill Disc...).
bool isDiscountLabel(String label) => RegExp(r'\bdis', caseSensitive: false).hasMatch(label);

/// "10%" for a rate worth printing: not 0, and at most 2 decimals (a rupee discount turned into an odd % prints none).
String percentText(double rate) {
  if (rate == 0 || ((rate * 100) - (rate * 100).roundToDouble()).abs() > 1e-6) return '';
  return '${quantity(rate.abs())}%';
}

/// "You saved ₹70.00 on this bill" (empty without a discount).
String savingsLine(PrintedVoucher v) => v.savings <= 0 ? '' : 'You saved Rs. ${money(v.savings)} on this bill';

class PrintedAddress {
  PrintedAddress.fromJson(Object? json)
      : name = _s(_m(json)['name']),
        address = _s(_m(json)['address']).replaceAll('\r', ''),
        city = _s(_m(json)['city']),
        state = _s(_m(json)['state']),
        pincode = _s(_m(json)['pincode']),
        gstin = _s(_m(json)['gstin']),
        mobile = _s(_m(json)['mobile']),
        email = _s(_m(json)['email']);

  final String name, address, city, state, pincode, gstin, mobile, email;

  /// "City - 600001, State" without the empty parts.
  String get place => [
        [city, pincode].where((s) => s.isNotEmpty).join(' - '),
        state,
      ].where((s) => s.isNotEmpty).join(', ');
}

/// A product line (inventory vouchers) or an account line (cash / bank, journal).
class PrintedLine {
  PrintedLine.fromJson(Map<String, dynamic> j)
      : product = _s(j['product']),
        description = _s(j['description']),
        hsn = _s(j['hsn']),
        quantity = _n(j['quantity']),
        unit = _s(j['unit']),
        rate = _n(j['rate']),
        gross = _n(j['gross']),
        discount = _n(j['discount']),
        discountRate = _n(j['discountRate']),
        packing = _n(j['packing']),
        freight = _n(j['freight']),
        taxable = _n(j['taxable']),
        cgstRate = _n(j['cgstRate']),
        cgst = _n(j['cgst']),
        sgstRate = _n(j['sgstRate']),
        sgst = _n(j['sgst']),
        igstRate = _n(j['igstRate']),
        igst = _n(j['igst']),
        cess = _n(j['cess']),
        total = _n(j['total']),
        account = _s(j['account']),
        debit = _n(j['debit']),
        credit = _n(j['credit']),
        extras = [for (final x in (j['extras'] as List? ?? const [])) (_s((x as Map)['label']), _s(x['value']))];

  /// The line's extra fields with a value (POS Sales' Remarks, ...): label and value, printed under the item.
  final List<(String, String)> extras;

  final String product, description, hsn, unit, account;
  /// Disc % as entered (0 when the discount was given in rupees).
  final double discountRate;

  final double quantity, rate, gross, discount, packing, freight, taxable, cgstRate, cgst, sgstRate, sgst, igstRate, igst, cess, total, debit, credit;

  double get gstRate => igstRate != 0 ? igstRate : cgstRate + sgstRate;
  double get gst => cgst + sgst + igst;

  /// "Disc 10%" / "Disc" (rupees).
  String get discountLabel {
    final r = percentText(discountRate);
    return r.isEmpty ? 'Disc' : 'Disc $r';
  }
}

String _s(Object? v) => v == null ? '' : '$v'.trim();
double _n(Object? v) => v is num ? v.toDouble() : double.tryParse('${v ?? ''}') ?? 0;
Map _m(Object? v) => v is Map ? v : const {};

/// A line's product as printed: its remarks after it in brackets on the same line, without a caption
/// ("Tomato (salt high)").
String productWithRemarks(String product, List<(String, String)> extras) {
  final remarks = [for (final (label, value) in extras) if (label.toLowerCase() == 'remarks' && value.isNotEmpty) value];
  return remarks.isEmpty ? product : '$product (${remarks.join(', ').replaceAll(RegExp(r'\s*\n\s*'), ' ')})';
}

/// A line's other extra fields, each with its caption ("Batch: B12").
List<String> extraLines(List<(String, String)> extras) => [
      for (final (label, value) in extras) if (label.toLowerCase() != 'remarks' && value.isNotEmpty) '$label: $value',
    ];

/// The points earned on the bill and the customer's balance, on one line ("Points earned: 12  |  Balance: 340").
String pointsLine(double earned, double? balance) => [
      if (earned > 0) 'Points earned: ${quantity(earned)}',
      if (balance != null) '${earned > 0 ? 'Balance' : 'Points balance'}: ${quantity(balance)}',
    ].join('  |  ');

/// "Rupees One Lakh Twenty Three Thousand Four Hundred Fifty Six and Seventy Paise Only" (Indian grouping); another
/// currency is named by its code ("USD One Thousand and Fifty Cents Only").
String amountInWords(double amount, {String currency = 'INR'}) {
  final inr = currency.isEmpty || currency.toUpperCase() == 'INR';
  final paiseTotal = (amount.abs() * 100).round();
  final rupees = paiseTotal ~/ 100, paise = paiseTotal % 100;
  final words = rupees == 0 ? 'Zero' : _words(rupees);
  return '${inr ? 'Rupees' : currency} $words${paise > 0 ? ' and ${_words(paise)} ${inr ? 'Paise' : 'Cents'}' : ''} Only';
}

const _ones = ['', 'One', 'Two', 'Three', 'Four', 'Five', 'Six', 'Seven', 'Eight', 'Nine', 'Ten', 'Eleven', 'Twelve', 'Thirteen',
  'Fourteen', 'Fifteen', 'Sixteen', 'Seventeen', 'Eighteen', 'Nineteen'];
const _tens = ['', '', 'Twenty', 'Thirty', 'Forty', 'Fifty', 'Sixty', 'Seventy', 'Eighty', 'Ninety'];

String _words(int n) {
  String below100(int n) => n < 20 ? _ones[n] : [_tens[n ~/ 10], _ones[n % 10]].where((s) => s.isNotEmpty).join(' ');
  String below1000(int n) => [if (n >= 100) '${_ones[n ~/ 100]} Hundred', if (n % 100 > 0) below100(n % 100)].join(' ');
  final parts = <String>[];
  for (final (size, name) in [(10000000, 'Crore'), (100000, 'Lakh'), (1000, 'Thousand')]) {
    if (n >= size) {
      parts.add('${size == 10000000 ? _words(n ~/ size) : below100(n ~/ size)} $name');
      n %= size;
    }
  }
  if (n > 0) parts.add(below1000(n));
  return parts.join(' ');
}
