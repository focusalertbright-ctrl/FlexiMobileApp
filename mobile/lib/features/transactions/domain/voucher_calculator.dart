import 'voucher_settings.dart';

/// The desktop's line and total arithmetic (VoucherCalculator.cs; on the server app.calc_line / app.footer_value). The
/// server recalculates on save; this shows the same numbers while the user types.

/// The desktop's rounding: the value to 15 significant digits (.NET Framework ToString), then half away from zero.
double fxRound(double value, [int decimals = 2]) {
  if (value.isNaN || value.isInfinite) return 0;
  // Exact decimal digits of the 15-digit value: "1.00500000000000" or "1.23456789012345e+21".
  final text = value.abs().toStringAsPrecision(15);
  final parts = text.split('e');
  var mantissa = parts[0];
  var exponent = parts.length > 1 ? int.parse(parts[1]) : 0;
  final dot = mantissa.indexOf('.');
  if (dot >= 0) {
    exponent -= mantissa.length - dot - 1;
    mantissa = mantissa.replaceFirst('.', '');
  }
  // value = mantissa x 10^exponent; keep `decimals` digits after the point.
  var digits = BigInt.parse(mantissa);
  final shift = exponent + decimals;
  if (shift >= 0) {
    digits *= BigInt.from(10).pow(shift);
  } else {
    final divisor = BigInt.from(10).pow(-shift);
    final q = digits ~/ divisor;
    final r = digits % divisor;
    digits = r * BigInt.two >= divisor ? q + BigInt.one : q;   // half away from zero
  }
  final s = digits.toString().padLeft(decimals + 1, '0');
  final whole = s.substring(0, s.length - decimals);
  final result = double.parse(decimals == 0 ? whole : '$whole.${s.substring(s.length - decimals)}');
  return value < 0 ? -result : result;
}

/// .NET Math.Round(double): to the nearest integer, a half to the even one.
double roundHalfEven(double value) {
  final floor = value.floorToDouble();
  final diff = value - floor;
  if (diff > 0.5) return floor + 1;
  if (diff < 0.5) return floor;
  return floor % 2 == 0 ? floor : floor + 1;
}

/// GetDgvColumnValuesFormulaSum: "a+b+c" over the line's values; a leading '-' negates the sum.
double formulaSum(String formula, Map<String, double> values) {
  final negate = formula.startsWith('-');
  var sum = 0.0;
  for (final name in formula.replaceFirst(RegExp(r'^-+'), '').split('+')) {
    final n = name.trim().toLowerCase();
    if (n.isNotEmpty) sum += values[n] ?? 0;
  }
  return negate ? -sum : sum;
}

/// The evaluation order of frm_salinv.formula: (entry column, amount column).
final List<(String, String)> calcPairs = [
  ('fdisper', 'fdisval'), ('fdisvalueper', 'fdisvalueval'), ('fpackingper', 'fpackingval'), ('ffreightper', 'ffrieightval'),
  for (var i = 0; i <= 20; i++) ('fbeforetaxper$i', 'fbeforetaxval$i'),
  ('ftaxableper', 'ftaxableval'),
  ('fcgstper', 'fcgstval'), ('fsgstper', 'fsgstval'), ('figstper', 'figstval'), ('fcessper', 'fcessval'),
  for (var i = 1; i <= 10; i++) ('ftaxper$i', 'ftaxval$i'),
  for (var i = 1; i <= 15; i++) ('faftertaxper$i', 'faftertaxval$i'),
];

class LineAmounts {
  const LineAmounts(this.values, this.net);

  final Map<String, double> values;
  final double net;

  double operator [](String column) => values[column] ?? 0;
}

/// One line's amounts: gross = rate x qty, then each entry column's amount by its formula, the taxable value, the
/// taxes; net = the add-to-net columns.
LineAmounts calculateLine(VoucherSettings settings, {required double quantity, required double rate, Map<String, double> entries = const {},
    int decimals = 2}) {
  final columns = {for (final c in settings.columns) c.db: c};
  final r = fxRound(rate.abs(), decimals);
  final v = <String, double>{'fqty': quantity, 'frate': r, 'fgross': fxRound(r * quantity, decimals)};
  for (final (entry, amount) in calcPairs) {
    if (entry == 'ftaxableper') {
      final taxable = columns['ftaxableval'];
      if (taxable != null && taxable.formula.length > 1) v['ftaxableval'] = fxRound(formulaSum(taxable.formula, v), decimals);
      continue;
    }
    final per = fxRound((entries[entry] ?? 0).abs(), decimals);
    v[entry] = per;
    if (per == 0) {
      v[amount] = 0;
      continue;
    }
    final col = columns[entry];
    final formula = col?.formula ?? '';
    final isValue = (col?.formulaType ?? '').toLowerCase() == 'value';
    v[amount] = formula.isEmpty
        ? (isValue ? per : 0)
        : formula == '-'
            ? (isValue ? -per : 0)
            : isValue
                ? fxRound(formulaSum(formula, v) + per, decimals)
                : fxRound(formulaSum(formula, v) * per / 100, decimals);
  }
  var net = 0.0;
  for (final c in settings.netColumns) {
    net += v[c.db] ?? 0;
  }
  return LineAmounts(v, net);
}

/// A footer input's amount (FooterCalculation).
double footerValue(VoucherFooterInput footer, double input, List<LineAmounts> lines, {int decimals = 2}) {
  final n = fxRound(input, decimals);
  if (n == 0) return 0;
  final isValue = footer.formulaType.toLowerCase() == 'value';
  if (footer.special && isValue) return 0;
  final formula = footer.formula;
  if (formula.isEmpty) return isValue ? n : 0;
  if (formula.length == 1) return isValue && formula == '-' ? -n : 0;
  var sum = 0.0;
  for (final l in lines) {
    sum += formulaSum(formula, l.values);
  }
  return isValue ? fxRound(sum + n, decimals) : fxRound(sum * n / 100, decimals);
}

class VoucherTotals {
  const VoucherTotals({required this.total, required this.roundOff, required this.net, required this.footerToNet, required this.taxable});

  /// Body (add-to-net columns of every line) + add-to-net footer amounts, before round-off.
  final double total;
  final double roundOff;
  final double net;
  final double footerToNet;
  final double taxable;

  double get body => total - footerToNet;
}

/// GetBodyTotal + footers, then Roundoff: automatic = to the rupee (half to even), otherwise the round-off typed.
VoucherTotals voucherTotals(VoucherSettings settings, List<LineAmounts> lines, {double footerToNet = 0, double manualRoundOff = 0, int decimals = 2,
    bool? autoRoundOff}) {
  var total = 0.0;
  for (final c in settings.netColumns) {
    for (final l in lines) {
      total += l[c.db];
    }
  }
  total += footerToNet;
  final taxable = lines.fold(0.0, (s, l) => s + l['ftaxableval']);
  if (!(autoRoundOff ?? settings.autoRoundOff)) {
    final roundOff = fxRound(manualRoundOff, decimals);
    return VoucherTotals(total: total, roundOff: roundOff, net: fxRound(total + roundOff, decimals), footerToNet: footerToNet, taxable: taxable);
  }
  final net = roundHalfEven(total);
  return VoucherTotals(total: total, roundOff: fxRound(net - total, decimals), net: net, footerToNet: footerToNet, taxable: taxable);
}
