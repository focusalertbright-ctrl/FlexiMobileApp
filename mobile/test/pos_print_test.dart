import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/pos/pos_receipt_pdf.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/transactions/domain/printed_voucher.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/estimation_paper.dart';
import 'package:manishee/features/transactions/presentation/voucher_pdf.dart';
import 'package:pdf/pdf.dart';
import 'package:shared_preferences/shared_preferences.dart';

final bill = PrintedVoucher.fromJson({
  'title': 'POS Sales', 'kind': 'inventory', 'number': 'PS-26-27-0001', 'date': '2026-10-24',
  'company': {'name': 'CFG Solutions', 'address': '4 Market Street', 'city': 'Chennai', 'state': 'TAMILNADU', 'gstin': '33ABCDE1234F1Z5', 'mobile': '9876543210'},
  'party': {'name': 'Ravi Kumar', 'mobile': '9876543210'},
  'lines': [
    {'product': 'Prod', 'description': 'Kashmir red, 1 kg pack', 'hsn': '0808', 'quantity': 1, 'unit': 'Nos', 'rate': 1000, 'taxable': 1000,
     'cgstRate': 14, 'cgst': 140, 'sgstRate': 14, 'sgst': 140, 'total': 1280, 'extras': [{'label': 'Remarks', 'value': 'Gift wrap'}]},
  ],
  'footer': [
    {'label': 'Discount', 'value': -10}, {'label': 'Cash', 'value': 1000}, {'label': 'UPI', 'value': 300}, {'label': 'Paid', 'value': 1300},
    {'label': 'Change', 'value': 30}, {'label': 'Points Earned', 'value': 12},
  ],
  'totals': {'taxable': 1000, 'cgst': 140, 'sgst': 140, 'roundOff': 0, 'net': 1270},
  'points': {'balance': 52},
});

void main() {
  test('POS Settings print on 4 inch unless changed', () {
    expect(PosPaper.of(null), PosPaper.in4);
    expect(PosPaper.of('a4').thermal, isFalse);
    expect([for (final p in PosPaper.values) p.label], ['3"', '4"', '5"', 'A4']);
  });

  test("a printed line carries its remarks; a POS bill its customer's points balance", () {
    expect(bill.lines.single.extras, [('Remarks', 'Gift wrap')]);
    expect(bill.points, 52);
    final walkIn = PrintedVoucher.fromJson({'title': 'POS Sales', 'kind': 'inventory', 'number': '1', 'date': '2026-10-24', 'company': {}, 'lines': [{}]});
    expect(walkIn.points, isNull);
    expect(walkIn.lines.single.extras, isEmpty);
  });

  test('remarks print after the product in brackets on its line, without a caption; other fields keep theirs', () {
    expect(productWithRemarks('Tomato', const [('Remarks', 'salt high')]), 'Tomato (salt high)');
    expect(productWithRemarks('Tomato', const [('Remarks', 'No onion'), ('Remarks', 'extra\nspicy'), ('Remarks', '')]), 'Tomato (No onion, extra spicy)');
    expect(productWithRemarks('Tomato', const []), 'Tomato');
    expect(extraLines(bill.lines.single.extras), isEmpty);
    expect(extraLines(const [('Remarks', 'x'), ('Batch', 'B12')]), ['Batch: B12']);
  });

  test('points earned and the balance print on one line', () {
    expect(pointsLine(12, 52), 'Points earned: 12  |  Balance: 52');
    expect(pointsLine(0, 52), 'Points balance: 52');
    expect(pointsLine(12, null), 'Points earned: 12');
  });

  test('a thermal roll is as wide as its paper', () {
    expect(posRollFormat(PosPaper.in3).width, 3 * PdfPageFormat.inch);
    expect(posRollFormat(PosPaper.in4).width, 4 * PdfPageFormat.inch);
    expect(posRollFormat(PosPaper.in5).width, 5 * PdfPageFormat.inch);
  });

  test('the bill prints on each roll and on A4', () async {
    for (final paper in [PosPaper.in3, PosPaper.in4, PosPaper.in5]) {
      final pdf = await posReceiptPdf(bill, paper);
      expect(String.fromCharCodes(pdf.take(5)), '%PDF-', reason: paper.label);
    }
    final a4 = await voucherPdf(VoucherTypes.pos, bill);
    expect(String.fromCharCodes(a4.take(5)), '%PDF-');
  });

  test('an Estimation prints on each roll as an estimate, and on A4', () async {
    for (final paper in [PosPaper.in3, PosPaper.in4, PosPaper.in5]) {
      final pdf = await posReceiptPdf(bill, paper, heading: 'ESTIMATE', numberLabel: 'Estimate No', closing: '');
      expect(String.fromCharCodes(pdf.take(5)), '%PDF-', reason: paper.label);
    }
    final a4 = await voucherPdf(VoucherTypes.estimation, bill);
    expect(String.fromCharCodes(a4.take(5)), '%PDF-');
  });

  test('the Estimation paper is A4 until chosen, then kept on the phone', () async {
    SharedPreferences.setMockInitialValues({});
    final first = ProviderContainer();
    addTearDown(first.dispose);
    expect(await first.read(estimationPaperProvider.notifier).load(), PosPaper.a4);
    await first.read(estimationPaperProvider.notifier).save(PosPaper.in3);

    final next = ProviderContainer();
    addTearDown(next.dispose);
    expect(await next.read(estimationPaperProvider.notifier).load(), PosPaper.in3);
    expect(paperText(PosPaper.in3), '3" thermal roll');
  });

  test('payment lines are told apart from what changes the total', () {
    expect(posPaymentLabels, containsAll(['Cash', 'UPI', 'Card', 'Others', 'Coupon', 'Credit', 'Paid', 'Change', 'Points Earned']));
    expect(posPaymentLabels.contains('Discount'), isFalse);
    expect(posPayment, posPaymentLabels);
  });
  test('discounts print clearly: Disc % on the line, Less: rows, and what the customer saved', () async {
    final v = PrintedVoucher.fromJson({
      'title': 'POS Sales', 'kind': 'inventory', 'number': 'PS-1', 'date': '2026-12-03',
      'company': {'name': 'Shop'},
      'lines': [
        {'product': 'Rice', 'quantity': 2, 'rate': 50, 'gross': 100, 'discount': -10, 'discountRate': 10, 'taxable': 90, 'total': 90},
        {'product': 'Dal', 'quantity': 1, 'rate': 80, 'gross': 80, 'discount': -6.15, 'discountRate': 7.6923, 'taxable': 73.85, 'total': 73.85},
      ],
      'footer': [{'label': 'Discount', 'value': -8, 'rate': 5}, {'label': 'Cash', 'value': 200, 'rate': 0}],
      'totals': {'taxable': 163.85, 'net': 156},
    });
    expect(v.lines.first.discountLabel, 'Disc 10%');
    expect(v.lines.last.discountLabel, 'Disc', reason: 'a rupee discount turned into an odd % prints no %');
    expect(v.lineDiscount, closeTo(16.15, 1e-9));
    expect(v.billDiscount, 8);
    expect(v.footerLabel('Discount'), 'Discount 5%');
    expect(savingsLine(v), 'You saved Rs. 24.15 on this bill');
    expect(isDiscountLabel('Overall Dis'), isTrue);
    expect(isDiscountLabel('Cash'), isFalse);
    expect(savingsLine(bill), 'You saved Rs. 10.00 on this bill');
    for (final paper in [PosPaper.in3, PosPaper.in4, PosPaper.in5]) {
      expect(String.fromCharCodes((await posReceiptPdf(v, paper)).take(5)), '%PDF-');
    }
    expect(String.fromCharCodes((await voucherPdf(VoucherTypes.pos, v)).take(5)), '%PDF-');
  });
}
