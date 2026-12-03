import 'dart:isolate';
import 'dart:typed_data';

import 'package:pdf/pdf.dart';
import 'package:pdf/widgets.dart' as pw;

import '../../../core/format.dart';
import '../../masters/data/bank_repository.dart';
import '../domain/printed_voucher.dart';
import '../domain/voucher_types.dart';

/// A voucher on A4: the company, the party, the lines with GST, the totals in figures and words.
/// Lines that run past a page carry their amount forward at its foot and bring it forward on the next.
/// A POS bill's footer values that tell how it was paid.
const posPayment = {'Cash', 'UPI', 'Card', 'Others', 'Coupon', 'Credit', 'Paid', 'Change', 'Points Earned'};

/// [bank]: the company's bank, printed on the A4 Sales Invoice only (never on POS bills or other vouchers). [logo]: the
/// company's logo, beside its name (Company details). Laid out on a background isolate: a long invoice takes long
/// enough to stall the screen.
Future<Uint8List> voucherPdf(VoucherType type, PrintedVoucher v, {Bank? bank, Uint8List? logo}) =>
    Isolate.run(() => _voucherPdf(type, v, bank: bank, logo: logo));

/// [bytes] as a PDF image; null when there are none or they are not a picture the PDF can hold.
pw.ImageProvider? pdfLogo(Uint8List? bytes) {
  if (bytes == null || bytes.isEmpty) return null;
  try {
    return pw.MemoryImage(bytes);
  } catch (_) {
    return null;
  }
}

Future<Uint8List> _voucherPdf(VoucherType type, PrintedVoucher v, {Bank? bank, Uint8List? logo}) async {
  final logoImage = pdfLogo(logo);
  const ink = PdfColor.fromInt(0xFF1F2937);
  const muted = PdfColor.fromInt(0xFF6B7280);
  const brand = PdfColor.fromInt(0xFF4F46E5);
  const rule = PdfColor.fromInt(0xFFD1D5DB);
  const band = PdfColor.fromInt(0xFFEEF2FF);
  final small = pw.TextStyle(fontSize: 8.5, color: muted);
  final body = const pw.TextStyle(fontSize: 9, color: ink);
  final bold = pw.TextStyle(fontSize: 9, color: ink, fontWeight: pw.FontWeight.bold);

  pw.Widget address(String heading, PrintedAddress a, {List<String> extra = const []}) => pw.Column(
        crossAxisAlignment: pw.CrossAxisAlignment.start,
        children: [
          pw.Text(heading.toUpperCase(), style: small.copyWith(fontWeight: pw.FontWeight.bold, letterSpacing: .6)),
          pw.SizedBox(height: 3),
          pw.Text(a.name, style: bold.copyWith(fontSize: 10.5)),
          if (a.address.isNotEmpty) pw.Text(a.address, style: body),
          if (a.place.isNotEmpty) pw.Text(a.place, style: body),
          if (a.gstin.isNotEmpty) pw.Text('GSTIN: ${a.gstin}', style: bold),
          if (a.mobile.isNotEmpty) pw.Text('Mobile: ${a.mobile}', style: body),
          for (final e in extra) pw.Text(e, style: body),
        ],
      );

  pw.Widget cell(String text, {bool right = false, pw.TextStyle? style}) => pw.Padding(
        padding: const pw.EdgeInsets.symmetric(horizontal: 4, vertical: 4),
        child: pw.Text(text, style: style ?? body, textAlign: right ? pw.TextAlign.right : pw.TextAlign.left),
      );

  pw.Widget totalRow(String label, double value, {bool strong = false}) => pw.Padding(
        padding: const pw.EdgeInsets.symmetric(vertical: 2),
        child: pw.Row(children: [
          pw.Expanded(child: pw.Text(label, style: strong ? bold.copyWith(fontSize: 11) : body)),
          pw.Text(money(value), style: strong ? bold.copyWith(fontSize: 11) : body),
        ]),
      );

  pw.Widget boxRow(String label, String value, {bool strong = false}) => pw.Padding(
        padding: const pw.EdgeInsets.only(top: 1.5),
        child: pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
          pw.SizedBox(width: 98, child: pw.Text(label, style: small)),
          pw.Expanded(child: pw.Text(value, style: strong ? bold : body)),
        ]),
      );

  final inventory = v.kind == 'inventory';
  final journal = v.kind == 'journal';
  final hasDiscount = v.lines.any((l) => l.discount != 0);
  final hasPacking = v.lines.any((l) => l.packing != 0);
  final hasFreight = v.lines.any((l) => l.freight != 0);
  double sum(double Function(PrintedLine l) f) => v.lines.fold(0.0, (s, l) => s + f(l));
  final interState = v.lines.any((l) => l.igst != 0);
  final net = v.total('net');
  final pointsEarned = v.footer.where((f) => f.$1 == 'Points Earned').fold<double>(0, (t, f) => t + f.$2);

  // Custom fields printed beside the party (by their Transaction Settings caption); the rest go under it.
  bool inBox(String label) => const {'delivery note', 'delivery note no', 'mode/terms of payment', 'despatch document no', 'despatch doc no'}.contains(label.trim().toLowerCase());
  final boxCustom = [for (final c in v.custom) if (inBox(c.$1)) c];
  final otherCustom = [for (final c in v.custom) if (!inBox(c.$1)) c];
  final details = [
    if (v.orderNo.isNotEmpty) (type.orderNoLabel, v.orderNo),
    if (v.orderNo.isNotEmpty && v.orderDate != null && (type == VoucherTypes.salesInvoice || type == VoucherTypes.salesOrder)) ('Customer Order Date', day(v.orderDate!)),
    ...boxCustom,
  ];

  // The page each line printed on, noted while painting; the first layout fills it, the second prints the amounts.
  final pageOf = List.filled(v.lines.length, 0);
  double carried(int page) => [for (final (i, l) in v.lines.indexed) if (pageOf[i] >= 1 && pageOf[i] <= page) l.total].fold(0.0, (s, a) => s + a);

  pw.Widget lines() {
    if (inventory) {
      final headers = ['#', 'Item', 'HSN/SAC', 'Qty', 'Rate', if (hasDiscount) 'Discount', if (hasPacking) 'Packing', if (hasFreight) 'Freight', 'Taxable', interState ? 'IGST' : 'GST', 'Amount'];
      return pw.Table(
        border: const pw.TableBorder(horizontalInside: pw.BorderSide(color: rule, width: .5), bottom: pw.BorderSide(color: rule)),
        columnWidths: {0: const pw.FixedColumnWidth(22), 1: const pw.FlexColumnWidth(3.2), 2: const pw.FlexColumnWidth(1.3)},
        children: [
          // The column headings print again at the top of every page the lines run onto.
          pw.TableRow(
            repeat: true,
            decoration: const pw.BoxDecoration(color: band),
            children: [for (final (i, h) in headers.indexed) cell(h, right: i >= 3, style: bold)],
          ),
          for (final (i, l) in v.lines.indexed)
            pw.TableRow(children: [
              _Painted(cell('${i + 1}'), (page) => pageOf[i] = page),
              pw.Padding(
                padding: const pw.EdgeInsets.symmetric(horizontal: 4, vertical: 4),
                child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
                  pw.Text(productWithRemarks(l.product, l.extras), style: bold),
                  if (l.description.isNotEmpty && l.description != l.product) pw.Text(l.description, style: small),
                  for (final text in extraLines(l.extras)) pw.Text(text, style: small),
                ]),
              ),
              cell(l.hsn),
              cell('${quantity(l.quantity)} ${l.unit}'.trim(), right: true),
              cell(money(l.rate), right: true),
              // The discount off the line, with its % under it.
              if (hasDiscount) cell(l.discount == 0 ? '-' : '-${money(l.discount.abs())}${percentText(l.discountRate).isEmpty ? '' : '\n(${percentText(l.discountRate)})'}', right: true),
              if (hasPacking) cell(money(l.packing), right: true),
              if (hasFreight) cell(money(l.freight), right: true),
              cell(money(l.taxable), right: true),
              cell(l.gst == 0 ? '-' : '${money(l.gst)}\n${quantity(l.gstRate)}%', right: true),
              cell(money(l.total), right: true),
            ]),
        ],
      );
    }
    if (journal) {
      return pw.Table(
        border: const pw.TableBorder(horizontalInside: pw.BorderSide(color: rule, width: .5), bottom: pw.BorderSide(color: rule)),
        columnWidths: {0: const pw.FlexColumnWidth(4)},
        children: [
          pw.TableRow(repeat: true, decoration: const pw.BoxDecoration(color: band), children: [cell('Account', style: bold), cell('Debit', right: true, style: bold), cell('Credit', right: true, style: bold)]),
          for (final l in v.lines)
            pw.TableRow(children: [cell(l.account), cell(l.debit == 0 ? '' : money(l.debit), right: true), cell(l.credit == 0 ? '' : money(l.credit), right: true)]),
          pw.TableRow(children: [
            cell('Total', style: bold),
            cell(money(v.lines.fold(0.0, (s, l) => s + l.debit)), right: true, style: bold),
            cell(money(v.lines.fold(0.0, (s, l) => s + l.credit)), right: true, style: bold),
          ]),
        ],
      );
    }
    // Cash / bank: one amount, received into or paid from the account.
    return pw.Container(
      padding: const pw.EdgeInsets.all(12),
      decoration: pw.BoxDecoration(border: pw.Border.all(color: rule), borderRadius: pw.BorderRadius.circular(6)),
      child: pw.Row(children: [
        pw.Expanded(
          child: pw.Text(
            '${type.sign > 0 ? 'Received' : 'Paid'}${v.account.isEmpty ? '' : type.sign > 0 ? ' into ${v.account}' : ' from ${v.account}'}',
            style: body,
          ),
        ),
        pw.Text(money(net), style: bold.copyWith(fontSize: 13)),
      ]),
    );
  }

  final heading = type == VoucherTypes.salesInvoice ? 'Tax Invoice' : v.title;

  // Pages after the first: who issued it, which document, to whom, so a loose page is still identifiable.
  pw.Widget continuation(int page) => pw.Column(children: [
        pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
          pw.Expanded(
            child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
              pw.Text(v.company.name, style: pw.TextStyle(fontSize: 13, fontWeight: pw.FontWeight.bold, color: brand)),
              if (v.party != null) pw.Text('${type.partyLabel}: ${v.party!.name}', style: body),
            ]),
          ),
          pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.end, children: [
            pw.Text('${heading.toUpperCase()} (CONTINUED)', style: bold.copyWith(color: brand)),
            pw.Text('${type.numberLabel} ${v.number}   ${type.dateLabel} ${day(v.date)}', style: body),
          ]),
        ]),
        pw.Divider(color: rule),
        if (inventory)
          pw.Padding(
            padding: const pw.EdgeInsets.only(bottom: 6),
            child: pw.Row(children: [
              pw.Expanded(child: pw.Text('Brought forward from page ${page - 1}', style: small)),
              pw.Text(money(carried(page - 1)), style: bold),
            ]),
          )
        else
          pw.SizedBox(height: 4),
      ]);

  pw.Document build() {
    final doc = pw.Document(title: '${v.title} ${v.number}', author: v.company.name);
    doc.addPage(pw.MultiPage(
      maxPages: 500,
      pageFormat: PdfPageFormat.a4,
      margin: const pw.EdgeInsets.fromLTRB(32, 28, 32, 28),
      header: (context) => context.pageNumber == 1 ? pw.SizedBox() : continuation(context.pageNumber),
      footer: (context) {
        final more = context.pageNumber < context.pagesCount;
        final continued = pw.Text('Continued on page ${context.pageNumber + 1}...', style: bold.copyWith(fontSize: 8.5));
        return pw.Column(children: [
          // A fixed height whatever it holds, so every layout pass breaks the pages at the same lines.
          if (inventory)
            pw.Container(
              height: 22,
              padding: const pw.EdgeInsets.only(top: 4),
              decoration: more ? const pw.BoxDecoration(border: pw.Border(top: pw.BorderSide(color: rule))) : null,
              alignment: pw.Alignment.topLeft,
              child: more
                  ? pw.Row(children: [
                      pw.Expanded(child: continued),
                      pw.Text('Carried forward', style: small),
                      pw.SizedBox(width: 16),
                      pw.Text(money(carried(context.pageNumber)), style: bold),
                    ])
                  : null,
            ),
          pw.Row(children: [
            pw.Expanded(child: pw.Text('${v.title} ${v.number}', style: small)),
            if (more && !inventory) ...[continued, pw.SizedBox(width: 12)],
            pw.Text('Page ${context.pageNumber} of ${context.pagesCount}', style: small),
          ]),
        ]);
      },
      build: (context) => [
        // Company and document.
        pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
          if (logoImage != null) ...[
            pw.Container(width: 64, height: 64, alignment: pw.Alignment.topLeft, child: pw.Image(logoImage, fit: pw.BoxFit.contain)),
            pw.SizedBox(width: 12),
          ],
          pw.Expanded(
            child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
              pw.Text(v.company.name, style: pw.TextStyle(fontSize: 18, fontWeight: pw.FontWeight.bold, color: brand)),
              if (v.company.address.isNotEmpty) pw.Text(v.company.address, style: body),
              if (v.company.place.isNotEmpty) pw.Text(v.company.place, style: body),
              pw.Text([if (v.company.mobile.isNotEmpty) 'Mobile: ${v.company.mobile}', if (v.company.email.isNotEmpty) v.company.email].join('   '), style: body),
              if (v.company.gstin.isNotEmpty) pw.Text('GSTIN: ${v.company.gstin}', style: bold),
            ]),
          ),
          pw.SizedBox(width: 16),
          pw.Container(
            width: 230,
            padding: const pw.EdgeInsets.all(10),
            decoration: pw.BoxDecoration(color: band, borderRadius: pw.BorderRadius.circular(6)),
            child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
              pw.Text(heading.toUpperCase(),
                  style: pw.TextStyle(fontSize: 12, fontWeight: pw.FontWeight.bold, color: brand)),
              pw.SizedBox(height: 6),
              boxRow(type.numberLabel, v.number, strong: true),
              boxRow(type.dateLabel, day(v.date)),
              if (v.currency.isNotEmpty) boxRow('Currency', v.currency),
              if (inventory && v.dueDate != null && v.dueDate != v.date) boxRow('Due Date', day(v.dueDate!)),
              if (v.suspended) pw.Text('SUSPENDED', style: bold.copyWith(color: PdfColors.red700)),
            ]),
          ),
        ]),
        pw.SizedBox(height: 14),
        pw.Divider(color: rule),
        if (v.party != null) ...[
          pw.SizedBox(height: 6),
          pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
            pw.Expanded(
              child: address(type.partyLabel, v.party!, extra: [if (inventory && v.placeOfSupply.isNotEmpty) 'Place of supply: ${v.placeOfSupply}']),
            ),
            // The order and despatch details, beside the party.
            if (details.isNotEmpty) ...[
              pw.SizedBox(width: 16),
              pw.Container(
                width: 230,
                padding: const pw.EdgeInsets.symmetric(horizontal: 10),
                child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
                  pw.SizedBox(height: 14),
                  for (final (label, value) in details) boxRow(label, value),
                ]),
              ),
            ],
          ]),
          pw.SizedBox(height: 12),
        ],
        if (otherCustom.isNotEmpty) ...[
          pw.Wrap(spacing: 18, runSpacing: 4, children: [
            for (final (label, value) in otherCustom)
              pw.RichText(text: pw.TextSpan(children: [pw.TextSpan(text: '$label: ', style: small), pw.TextSpan(text: value, style: body)])),
          ]),
          pw.SizedBox(height: 12),
        ],
        lines(),
        // Totals, amount in words and the signature never split: they move to the next page together.
        pw.Inseparable(
          child: pw.Column(children: [
            pw.SizedBox(height: 12),
            if (!journal)
              pw.Row(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
                pw.Expanded(
                  child: pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.start, children: [
                    pw.Text('AMOUNT IN WORDS', style: small.copyWith(fontWeight: pw.FontWeight.bold, letterSpacing: .6)),
                    pw.SizedBox(height: 3),
                    pw.Text(amountInWords(net, currency: v.currency), style: bold),
                    if (type == VoucherTypes.pos && v.footer.any((f) => posPayment.contains(f.$1) && f.$1 != 'Points Earned')) ...[
                      pw.SizedBox(height: 10),
                      pw.Text('PAYMENT', style: small.copyWith(fontWeight: pw.FontWeight.bold, letterSpacing: .6)),
                      pw.SizedBox(height: 3),
                      pw.Text(
                        [
                          for (final (label, value) in v.footer)
                            if (posPayment.contains(label) && label != 'Points Earned')
                              '${label == 'Change' ? 'Change given' : label == 'Credit' ? 'Credit (due)' : label}: ${money(value)}',
                        ].join('   ·   '),
                        style: body,
                      ),
                    ],
                    if (type == VoucherTypes.pos && (pointsEarned > 0 || v.points != null)) ...[
                      pw.SizedBox(height: 6),
                      pw.Text(pointsLine(pointsEarned, v.points), style: bold),
                    ],
                    if (type == VoucherTypes.salesInvoice && bank != null) ...[
                      pw.SizedBox(height: 10),
                      pw.Text('BANK DETAILS', style: small.copyWith(fontWeight: pw.FontWeight.bold, letterSpacing: .6)),
                      pw.SizedBox(height: 3),
                      pw.Text('Bank: ${bank.bankName}${bank.branch.isEmpty ? '' : ', ${bank.branch}'}', style: body),
                      pw.Text('A/c No: ${bank.accountNo}', style: bold),
                      pw.Text('IFSC: ${bank.ifsc}', style: body),
                      if (bank.address.isNotEmpty) pw.Text(bank.address, style: body),
                    ],
                  ]),
                ),
                if (inventory) ...[
                  pw.SizedBox(width: 24),
                  pw.SizedBox(
                    width: 200,
                    child: pw.Column(children: [
                      // The line charges, so the box adds up to the taxable value (the header's gross includes the tax).
                      if (hasDiscount || hasPacking || hasFreight) ...[
                        totalRow('Gross value', sum((l) => l.gross)),
                        if (hasDiscount) totalRow('Less: Item discount', -sum((l) => l.discount.abs())),
                        if (hasPacking) totalRow('Packing', sum((l) => l.packing)),
                        if (hasFreight) totalRow('Freight', sum((l) => l.freight)),
                      ],
                      totalRow('Taxable value', v.total('taxable')),
                      if (v.total('cgst') != 0) totalRow('CGST', v.total('cgst')),
                      if (v.total('sgst') != 0) totalRow('SGST', v.total('sgst')),
                      if (v.total('igst') != 0) totalRow('IGST', v.total('igst')),
                      if (v.total('cess') != 0) totalRow('Cess', v.total('cess')),
                      // A POS bill's payment (Cash, UPI, Paid, Change...) is printed apart: only what changes the total here.
                      for (final (label, value) in v.footer)
                        if (type != VoucherTypes.pos || !posPayment.contains(label))
                          isDiscountLabel(label) ? totalRow('Less: ${v.footerLabel(label)}', -value.abs()) : totalRow(label, value),
                      if (v.total('roundOff') != 0) totalRow('Round off', v.total('roundOff')),
                      pw.Divider(color: rule),
                      totalRow('Total', net, strong: true),
                      // What the line and bill discounts saved, highlighted.
                      if (v.savings > 0)
                        pw.Container(
                          margin: const pw.EdgeInsets.only(top: 6),
                          padding: const pw.EdgeInsets.symmetric(horizontal: 6, vertical: 4),
                          decoration: pw.BoxDecoration(color: const PdfColor.fromInt(0xFFDCFCE7), borderRadius: pw.BorderRadius.circular(4)),
                          child: pw.Text(savingsLine(v), style: bold.copyWith(color: const PdfColor.fromInt(0xFF166534)), textAlign: pw.TextAlign.center),
                        ),
                    ]),
                  ),
                ],
              ]),
            pw.SizedBox(height: 40),
            pw.Row(children: [
              pw.Expanded(child: pw.Text(inventory ? 'Thank you for your business.' : '', style: small)),
              pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.end, children: [
                pw.Text('For ${v.company.name}', style: bold),
                pw.SizedBox(height: 28),
                pw.Text('Authorised Signatory', style: small),
              ]),
            ]),
          ]),
        ),
      ],
    ));
    return doc;
  }

  final first = build();
  final bytes = await first.save();
  if (!inventory || first.document.pdfPageList.pages.length == 1) return bytes;
  return build().save();
}

/// Its child, telling [onPaint] the page it was painted on.
class _Painted extends pw.StatelessWidget {
  _Painted(this.child, this.onPaint);

  final pw.Widget child;
  final void Function(int page) onPaint;

  @override
  pw.Widget build(pw.Context context) => child;

  @override
  void paint(pw.Context context) {
    super.paint(context);
    onPaint(context.pageNumber);
  }
}

