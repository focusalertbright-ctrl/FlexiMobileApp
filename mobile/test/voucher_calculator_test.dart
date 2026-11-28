import 'dart:convert';
import 'dart:io';

import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/transactions/domain/voucher_calculator.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:flutter_test/flutter_test.dart';

// The Demo Company's Sales Invoice grid (tests/Manishee.Tests/Vouchers/VoucherCalculatorTests.cs).
VoucherColumn col(int n, String db, {String formula = '', String type = 'Percentage', bool net = false}) =>
    VoucherColumn(order: n, db: db, formula: formula, formulaType: type, addToNet: net, view: 'Normal');

final settings = VoucherSettings(values: const {}, footerInputs: const [], customFields: const [], columns: [
  col(1, 'fgross', net: true),
  col(2, 'fdisper', formula: '-fgross'),
  col(3, 'fdisval', net: true),
  col(4, 'fpackingper', formula: 'fgross+fdisval'),
  col(5, 'fpackingval', net: true),
  col(6, 'ffreightper', type: 'Value'),
  col(7, 'ffrieightval'),
  col(8, 'ftaxableval', formula: 'fgross+fdisval+fpackingval+ffrieightval', type: 'Value'),
  col(9, 'fcgstper', formula: 'ftaxableval'),
  col(10, 'fcgstval', net: true),
  col(11, 'fsgstper', formula: 'ftaxableval'),
  col(12, 'fsgstval', net: true),
  col(13, 'figstper', formula: 'ftaxableval'),
  col(14, 'figstval', net: true),
]);

LineAmounts amounts(double gross, double taxable) => LineAmounts({'fgross': gross, 'ftaxableval': taxable}, gross);

void main() {
  group('fxRound (the desktop: 15 significant digits, half away from zero)', () {
    for (final (value, expected) in [(1.005, 1.01), (0.125, 0.13), (-2.155, -2.16), (35.329, 35.33), (1.3968, 1.4), (0.0, 0.0), (1e21 + 0.5, 1e21)]) {
      test('$value -> $expected', () => expect(fxRound(value), expected));
    }
    test('not a number is 0', () => expect(fxRound(double.nan), 0));
  });

  test('a line with discount, packing and GST matches reference invoice TE-26-27-0002', () {
    final l = calculateLine(settings, quantity: 2, rate: 36, entries: {'fdisper': 3, 'fpackingper': 2, 'fcgstper': 9, 'fsgstper': 9});
    expect(l['fgross'], 72);
    expect(l['fdisval'], -2.16);
    expect(l['fpackingval'], 1.4);
    expect(l['ftaxableval'], 71.24);
    expect(l['fcgstval'], 6.41);
    expect(l['fsgstval'], 6.41);
    expect(l['figstval'], 0);
    expect(l.net, closeTo(72 - 2.16 + 1.4 + 6.41 + 6.41, 1e-9));
  });

  group('automatic round-off uses banker\'s rounding (.NET Math.Round)', () {
    for (final (total, net, roundOff) in [(430.7, 431.0, 0.3), (450.26, 450.0, -0.26), (100.5, 100.0, -0.5), (101.5, 102.0, 0.5)]) {
      test('$total -> $net', () {
        final t = voucherTotals(settings, [LineAmounts({'fgross': total}, total)], autoRoundOff: true);
        expect(t.net, net);
        expect(t.roundOff, roundOff);
      });
    }
  });

  group('footer values (FooterCalculation)', () {
    final lines = [amounts(100, 90), amounts(50.55, 45)];
    for (final (type, formula, input, expected) in [
      ('Percentage', '', 10.0, 0.0), ('Percentage', 'fgross', 10.0, 15.06), ('Percentage', '-fgross', 10.0, -15.06),
      ('Percentage', 'fgross+ftaxableval', 1.0, 2.86), ('Value', '', 25.555, 25.56), ('Value', '-', 25.0, -25.0),
      ('Value', 'fgross', 5.0, 155.55), ('Value', 'x', 5.0, 0.0), ('Percentage', 'fgross', 0.0, 0.0),
    ]) {
      test('$type "$formula" $input -> $expected', () {
        final f = VoucherFooterInput(slot: 0, label: 'F1', db: 'input0', view: 'Normal', formula: formula, formulaType: type);
        expect(footerValue(f, input, lines), expected);
      });
    }
    for (final (db, type, formula, input, expected) in [
      ('input12', 'Percentage', 'fgross', 1.0, 1.51), ('input13', 'Percentage', '-fgross', 10.0, -15.06), ('input14', 'Percentage', '', 10.0, 0.0),
      ('input13', 'Value', '-', 25.0, 0.0), ('input14', 'Value', '', 25.0, 0.0),
    ]) {
      test('TCS / overall box $db $type -> $expected', () {
        final f = VoucherFooterInput(slot: 12, label: 'Box', db: db, view: 'Normal', addToNet: true, formula: formula, formulaType: type);
        expect(footerValue(f, input, lines), expected);
      });
    }
  });

  test('an add-to-net footer joins the total before round-off, not the body', () {
    final t = voucherTotals(settings, [LineAmounts({'fgross': 100.2}, 100.2)], footerToNet: 5.5, autoRoundOff: true);
    expect(t.total, closeTo(105.7, 1e-9));
    expect(t.body, closeTo(100.2, 1e-9));
    expect(t.net, 106);
    expect(t.roundOff, 0.3);
  });

  // The same lines worked out by the server (app.calc_line) with Manishee00002's real settings: the app shows exactly
  // what save_voucher will store.
  group('matches the server calculator on real Transaction Settings', () {
    final fixture = jsonDecode(File('test/fixtures/calculator_server.json').readAsStringSync()) as List;
    for (final type in fixture.cast<Map<String, dynamic>>()) {
      test('voucher type ${type['type']}: ${(type['lines'] as List).length} lines', () {
        final s = VoucherSettings.fromJson(Map<String, dynamic>.from(type['settings'] as Map));
        for (final l in (type['lines'] as List).cast<Map<String, dynamic>>()) {
          final entries = (l['entries'] as Map).map((k, v) => MapEntry('$k', (v as num).toDouble()));
          final mine = calculateLine(s, quantity: (l['quantity'] as num).toDouble(), rate: (l['rate'] as num).toDouble(), entries: entries);
          final theirs = (l['values'] as Map).map((k, v) => MapEntry('$k', (v as num).toDouble()));
          for (final key in {...theirs.keys, ...mine.values.keys.where((k) => mine[k] != 0)}) {
            expect(mine[key], theirs[key] ?? 0, reason: '$key of qty ${l['quantity']} x ${l['rate']} with $entries');
          }
          expect(mine.net, closeTo((l['net'] as num).toDouble(), 1e-9));
        }
      });
    }
  });

  group('VoucherDraft', () {
    const taxes = {4: TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)};
    VoucherDraft invoice({int pos = 0, int partyState = 33}) => VoucherDraft(type: VoucherTypes.salesInvoice, date: DateTime(2026, 10, 1))
      ..party = const MasterOption(id: 31, name: 'Customer1')
      ..partyState = partyState
      ..placeOfSupplyId = pos
      ..lines.add(DraftLine(product: const MasterOption(id: 4, name: 'Apple'), unit: const ProductUnit(id: 1, name: 'Nos', conversion: 1),
          quantity: 3, rate: 100, taxId: 4, entries: {'fdisper': 10}));

    test('CGST + SGST inside the company state, IGST outside', () {
      final inside = invoice().totals(settings, taxes: taxes, companyState: 33);
      final outside = invoice(pos: 29).totals(settings, taxes: taxes, companyState: 33);
      expect(inside.taxable, 270);
      expect(inside.net, 318.6);
      expect(outside.net, 318.6);
      final l = invoice(pos: 29).lineAmounts(settings, invoice().lines.single, taxes: taxes, companyState: 33);
      expect(l['figstval'], 48.6);
      expect(l['fcgstval'], 0);
    });

    test('toJson is what save_voucher takes', () {
      final j = invoice().toJson();
      expect(j['date'], '2026-10-01');
      expect(j['partyId'], 31);
      expect(j['lines'], [
        {'productId': 4, 'unitId': 1, 'quantity': 3.0, 'rate': 100.0, 'taxId': 4, 'description': '', 'entries': {'fdisper': 10.0}},
      ]);
      expect(j.containsKey('id'), isFalse);
    });

    test('a receipt sends only the bills it adjusts', () {
      final r = VoucherDraft(type: VoucherTypes.receipt)
        ..amount = 500
        ..adjustments.addAll([DraftAdjustment(billNo: 7, voucher: 'Sal 1', balance: -300, amount: 300), DraftAdjustment(billNo: 8, voucher: 'Sal 2', balance: -900)]);
      expect(r.toJson()['adjustments'], [{'billNo': 7, 'amount': 300.0}]);
      expect(r.toJson()['lines'], isEmpty);
    });
  });
}
