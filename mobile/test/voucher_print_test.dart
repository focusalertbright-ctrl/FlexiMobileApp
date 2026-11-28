import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/masters/data/bank_repository.dart';
import 'package:manishee/features/transactions/domain/printed_voucher.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/voucher_pdf.dart';

/// What public.voucher_print returned for a Manishee sales invoice (2026-10-19).
final invoice = {
  'title': 'Sales Invoice', 'kind': 'inventory', 'number': 'SK-26-27-0006', 'date': '2026-10-19', 'dueDate': '2026-10-19',
  'orderNo': 'hhhj', 'orderDate': '2026-10-15', 'status': 0, 'currency': {'name': 'INR', 'code': '', 'symbol': ''}, 'placeOfSupply': 'TAMILNADU', 'account': null,
  'company': {'name': 'Manishee', 'address': 'No 1, Kurinji Street,\r\nVillupuram', 'city': 'Villupuram', 'state': 'TAMILNADU',
      'pincode': '605602', 'gstin': '33AKUPB4525H1Z8', 'mobile': '9840648623', 'email': 'a@b.in'},
  'party': {'name': 'Customer1', 'address': 'Kambar Street', 'city': 'Chennai', 'state': 'TAMILNADU', 'pincode': '600116',
      'gstin': '655646546465465', 'mobile': '8939067115'},
  'lines': [
    {'product': 'Billing Single User', 'description': 'Billing Single User', 'hsn': '9008981', 'quantity': 12, 'unit': 'Nos',
     'rate': 5000, 'gross': 60000, 'discount': 0, 'taxable': 60000, 'cgstRate': 9, 'cgst': 5400, 'sgstRate': 9, 'sgst': 5400,
     'igstRate': 0, 'igst': 0, 'cess': 0, 'total': 70800},
  ],
  'custom': [
    {'label': 'Delivery Note', 'value': 'hhjjjb'},
    {'label': 'Mode/Terms Of Payment', 'value': '30 days credit'},
    {'label': 'Despatch Document No', 'value': 'DD-17'},
  ],
  'footer': [],
  'totals': {'gross': 70800, 'taxable': 60000, 'cgst': 5400, 'sgst': 5400, 'igst': 0, 'cess': 0, 'roundOff': 0, 'net': 70800},
};

void main() {
  test('amounts in words, Indian grouping', () {
    expect(amountInWords(70800), 'Rupees Seventy Thousand Eight Hundred Only');
    expect(amountInWords(123456.7), 'Rupees One Lakh Twenty Three Thousand Four Hundred Fifty Six and Seventy Paise Only');
    expect(amountInWords(25000000), 'Rupees Two Crore Fifty Lakh Only');
    expect(amountInWords(0), 'Rupees Zero Only');
    expect(amountInWords(1000.5, currency: 'USD'), 'USD One Thousand and Fifty Cents Only');
  });

  test('the server data reads back', () {
    final v = PrintedVoucher.fromJson(invoice);
    expect(v.lines.single.gstRate, 18);
    expect(v.lines.single.gst, 10800);
    expect(v.company.place, 'Villupuram - 605602, TAMILNADU');
    expect(v.company.address, isNot(contains('\r')));
    expect(v.total('net'), 70800);
    expect(v.orderDate, DateTime(2026, 10, 15));
    expect(v.currency, 'INR');
    expect(v.lines.single.packing, 0);
    final packed = PrintedLine.fromJson({...(invoice['lines'] as List).single as Map<String, dynamic>, 'packing': 300, 'freight': 50});
    expect((packed.packing, packed.freight), (300, 50));
  });

  test('a PDF is built for an invoice, a receipt and a journal', () async {
    final pdf = await voucherPdf(VoucherTypes.salesInvoice, PrintedVoucher.fromJson(invoice));
    expect(String.fromCharCodes(pdf.take(5)), '%PDF-');
    final receipt = {...invoice, 'kind': 'cashbank', 'title': 'Receipt', 'lines': [], 'account': 'Cash', 'totals': {'net': 29500}};
    expect((await voucherPdf(VoucherTypes.receipt, PrintedVoucher.fromJson(receipt))).length, greaterThan(1000));
    final journal = {...invoice, 'kind': 'journal', 'title': 'Journal', 'party': null, 'lines': [
      {'account': 'Cash', 'debit': 100, 'credit': 0}, {'account': 'Sales', 'debit': 0, 'credit': 100}], 'totals': {'net': 100}};
    expect((await voucherPdf(VoucherTypes.journal, PrintedVoucher.fromJson(journal))).length, greaterThan(1000));
  });

  test('the bank prints on the A4 Sales Invoice only', () async {
    final bank = Bank.fromRow({'fmasterid': 3, 'fname': 'HDFC Current', 'faccno': '50200012345678', 'fifsccode': 'HDFC0001234', 'fbkname': 'HDFC Bank',
        'fbkbranch': 'Villupuram', 'fbkaddress': 'Main Road', 'fprintoninvoice': 1});
    expect((bank.id, bank.ifsc, bank.printOnInvoice), (3, 'HDFC0001234', true));
    expect(bank.toJson()['accountNo'], '50200012345678');
    final v = PrintedVoucher.fromJson(invoice);
    final plain = await voucherPdf(VoucherTypes.salesInvoice, v);
    expect((await voucherPdf(VoucherTypes.salesInvoice, v, bank: bank)).length, greaterThan(plain.length + 100), reason: 'the BANK DETAILS block');
    final receipt = PrintedVoucher.fromJson({...invoice, 'kind': 'cashbank', 'title': 'Receipt', 'lines': [], 'account': 'Cash', 'totals': {'net': 29500}});
    expect((await voucherPdf(VoucherTypes.receipt, receipt, bank: bank)).length, (await voucherPdf(VoucherTypes.receipt, receipt)).length, reason: 'not on other vouchers');
    final pos = PrintedVoucher.fromJson({...invoice, 'title': 'POS'});
    expect((await voucherPdf(VoucherTypes.pos, pos, bank: bank)).length, (await voucherPdf(VoucherTypes.pos, pos)).length, reason: 'not on POS bills');
  });

  test('a long invoice runs onto more pages', () async {
    final line = (invoice['lines'] as List).single;
    final long = {...invoice, 'lines': List.filled(40, line)};
    final pdf = await voucherPdf(VoucherTypes.salesInvoice, PrintedVoucher.fromJson(long));
    expect(RegExp(r'/Type\s*/Page\b').allMatches(String.fromCharCodes(pdf)).length, greaterThan(1));
  });

  test('the invoice draft sends the customer order date; its account is the Cost A/c', () {
    final d = VoucherDraft(type: VoucherTypes.salesInvoice, date: DateTime(2026, 10, 19))..orderNo = 'PO-9';
    expect(d.toJson().containsKey('customerOrderDate'), isFalse);
    d.orderDate = DateTime(2026, 10, 15);
    expect(d.toJson()['customerOrderDate'], '2026-10-15');
    expect(VoucherTypes.salesInvoice.accountLabel, 'Cost A/c');
  });

  test('credit days set the due date; 0 days leaves it', () {
    final d = VoucherDraft(type: VoucherTypes.purchaseBill, date: DateTime(2026, 10, 19));
    d.applyCreditDays(45);
    expect(d.dueDate, DateTime(2026, 12, 3));
    d.date = DateTime(2026, 10, 20);
    d.applyCreditDays(0);
    expect(d.dueDate, DateTime(2026, 12, 3));
    expect(VoucherTypes.salesInvoice.hasDueDate && VoucherTypes.purchaseBill.hasDueDate, isTrue);
    expect(VoucherTypes.salesReturn.hasDueDate, isFalse);
  });

  test('returns are Credit Note and Debit Note', () {
    expect(VoucherTypes.salesReturn.title, 'Credit Note');
    expect(VoucherTypes.purchaseReturn.title, 'Debit Note');
    expect(VoucherTypes.salesReturn.dateLabel, 'Credit Note Date');
  });
}
