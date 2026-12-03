import 'dart:isolate';
import 'dart:typed_data';

import 'package:pdf/pdf.dart';
import 'package:pdf/widgets.dart' as pw;

import '../../core/format.dart';
import '../transactions/domain/printed_voucher.dart';
import '../transactions/presentation/voucher_pdf.dart' show pdfLogo;
import 'pos_repository.dart';

/// The POS footer's values that tell how the bill was paid (the rest, Discount and Points Redeemed, change its total).
const posPaymentLabels = {'Cash', 'UPI', 'Card', 'Others', 'Coupon', 'Credit', 'Paid', 'Change', 'Points Earned'};

/// The page of a thermal roll [paper]: its width, as long as the bill (a roll has no page height).
PdfPageFormat posRollFormat(PosPaper paper) {
  final margin = paper == PosPaper.in3 ? 0.12 * PdfPageFormat.inch : 0.16 * PdfPageFormat.inch;
  return PdfPageFormat(paper.inches * PdfPageFormat.inch, double.infinity, marginAll: margin);
}

/// A POS bill on a thermal roll (3, 4 or 5 inch): the shop, the bill and customer, each item ("Tomato (salt high)":
/// its remarks in brackets after it; its description under it) with quantity × rate and amount (a discounted item: its
/// price, "Less: Disc 10%" and the item total), the item and bill discounts as "Less:" rows, the taxes, the net and
/// the net in words (italic, in brackets), a boxed "You saved Rs. ..." when anything was discounted, how it
/// was paid, the change, and the points earned with the customer's points balance on one line.
/// Laid out on a background isolate. Another voucher on a roll (an Estimation) gives its own [heading] and
/// [numberLabel], and no [closing] line. [logo]: the company's logo, above its name.
Future<Uint8List> posReceiptPdf(PrintedVoucher v, PosPaper paper,
        {String? heading, String numberLabel = 'Bill No', String closing = 'Thank you! Visit again.', Uint8List? logo}) =>
    Isolate.run(() => _posReceiptPdf(v, paper, heading: heading, numberLabel: numberLabel, closing: closing, logo: logo));

Future<Uint8List> _posReceiptPdf(PrintedVoucher v, PosPaper paper,
    {String? heading, required String numberLabel, required String closing, Uint8List? logo}) {
  final logoImage = pdfLogo(logo);
  // The text grows with the roll.
  final base = switch (paper) { PosPaper.in3 => 7.5, PosPaper.in5 => 9.5, _ => 8.5 };
  final normal = pw.TextStyle(fontSize: base);
  final small = pw.TextStyle(fontSize: base - 1);
  final bold = pw.TextStyle(fontSize: base, fontWeight: pw.FontWeight.bold);
  final big = pw.TextStyle(fontSize: base + 4, fontWeight: pw.FontWeight.bold);

  pw.Widget dashes() => pw.Padding(
        padding: const pw.EdgeInsets.symmetric(vertical: 3),
        child: pw.Divider(height: 1, thickness: .6, borderStyle: pw.BorderStyle.dashed),
      );
  pw.Widget row(String label, String value, {pw.TextStyle? style}) => pw.Padding(
        padding: const pw.EdgeInsets.symmetric(vertical: .8),
        child: pw.Row(children: [
          pw.Expanded(child: pw.Text(label, style: style ?? normal)),
          pw.Text(value, style: style ?? normal),
        ]),
      );
  pw.Widget centred(String text, pw.TextStyle style) => pw.Text(text, style: style, textAlign: pw.TextAlign.center);

  final net = v.total('net');
  final deductions = [for (final (label, value) in v.footer) if (!posPaymentLabels.contains(label)) (label, value)];
  final payments = [for (final (label, value) in v.footer) if (posPaymentLabels.contains(label) && label != 'Points Earned') (label, value)];
  final earned = v.footer.where((f) => f.$1 == 'Points Earned').fold<double>(0, (t, f) => t + f.$2);
  final c = v.company;
  final party = v.party;

  final doc = pw.Document();
  doc.addPage(pw.Page(
    pageFormat: posRollFormat(paper),
    build: (context) => pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.stretch, children: [
      if (logoImage != null)
        pw.Padding(
          padding: const pw.EdgeInsets.only(bottom: 3),
          child: pw.Center(child: pw.SizedBox(height: paper == PosPaper.in3 ? 40 : 52, child: pw.Image(logoImage, fit: pw.BoxFit.contain))),
        ),
      centred(c.name, big),
      if (c.address.isNotEmpty) centred(c.address, small),
      if (c.place.isNotEmpty) centred(c.place, small),
      if (c.mobile.isNotEmpty) centred('Ph: ${c.mobile}', small),
      if (c.gstin.isNotEmpty) centred('GSTIN: ${c.gstin}', bold),
      pw.SizedBox(height: 4),
      centred(heading ?? (c.gstin.isNotEmpty ? 'TAX INVOICE' : 'BILL'), bold),
      dashes(),
      row('$numberLabel: ${v.number}', day(v.date), style: bold),
      if (party != null && party.name.isNotEmpty) pw.Text('Customer: ${party.name}${party.mobile.isEmpty ? '' : ' · ${party.mobile}'}', style: normal),
      if (party != null && party.gstin.isNotEmpty) pw.Text('GSTIN: ${party.gstin}', style: small),
      dashes(),
      row('Item', 'Amount', style: bold),
      dashes(),
      for (final l in v.lines) ...[
        pw.Text(productWithRemarks(l.product, l.extras), style: bold),
        if (l.description.isNotEmpty && l.description != l.product) pw.Text(l.description, style: small),
        for (final text in extraLines(l.extras)) pw.Text(text, style: small),
        if (l.discount == 0)
          row('  ${quantity(l.quantity)}${l.unit.isEmpty ? '' : ' ${l.unit}'} x ${money(l.rate)}${l.gstRate == 0 ? '' : '  (GST ${quantity(l.gstRate)}%)'}',
              money(l.total))
        else ...[
          // A discounted item: its price, the discount taken off it, and what it comes to.
          row('  ${quantity(l.quantity)}${l.unit.isEmpty ? '' : ' ${l.unit}'} x ${money(l.rate)}', money(l.gross)),
          row('  Less: ${l.discountLabel}', '-${money(l.discount.abs())}', style: bold),
          row('  Item total${l.gstRate == 0 ? '' : ' (GST ${quantity(l.gstRate)}%)'}', money(l.total)),
        ],
      ],
      dashes(),
      row('Items: ${v.lines.length}', 'Qty: ${quantity(v.lines.fold<double>(0, (t, l) => t + l.quantity))}', style: small),
      if (v.lineDiscount > 0) ...[
        row('Total before discount', money(v.lines.fold<double>(0, (t, l) => t + l.gross))),
        row('Less: Item discount', '-${money(v.lineDiscount)}', style: bold),
      ],
      row('Taxable value', money(v.total('taxable'))),
      if (v.total('cgst') != 0) row('CGST', money(v.total('cgst'))),
      if (v.total('sgst') != 0) row('SGST', money(v.total('sgst'))),
      if (v.total('igst') != 0) row('IGST', money(v.total('igst'))),
      if (v.total('cess') != 0) row('Cess', money(v.total('cess'))),
      for (final (label, value) in deductions)
        isDiscountLabel(label) ? row('Less: ${v.footerLabel(label)}', '-${money(value.abs())}', style: bold) : row(label, money(value)),
      if (v.total('roundOff') != 0) row('Round off', money(v.total('roundOff'))),
      dashes(),
      row('NET', money(net), style: big),
      // The net in words, right under it, in brackets.
      pw.Text('(${amountInWords(net, currency: v.currency)})', style: small.copyWith(fontStyle: pw.FontStyle.italic), textAlign: pw.TextAlign.right),
      // What the discounts saved, boxed so it stands out.
      if (v.savings > 0)
        pw.Container(
          margin: const pw.EdgeInsets.only(top: 4),
          padding: const pw.EdgeInsets.symmetric(vertical: 3),
          decoration: pw.BoxDecoration(border: pw.Border.all(width: .8)),
          child: centred('*** ${savingsLine(v)} ***', bold),
        ),
      dashes(),
      if (payments.isNotEmpty) ...[
        for (final (label, value) in payments) row(label == 'Change' ? 'Change given' : label == 'Credit' ? 'Credit (due)' : label, money(value)),
        dashes(),
      ],
      if (earned > 0 || v.points != null) centred(pointsLine(earned, v.points), bold),
      if (closing.isNotEmpty) ...[
        pw.SizedBox(height: 6),
        centred(closing, bold),
      ],
    ]),
  ));
  return doc.save();
}
