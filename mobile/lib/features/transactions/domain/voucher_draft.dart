import '../../../core/request_id.dart';
import '../../masters/domain/master_models.dart';
import 'voucher_calculator.dart';
import 'voucher_settings.dart';
import 'voucher_types.dart';

String isoDate(DateTime d) => '${d.year.toString().padLeft(4, '0')}-${d.month.toString().padLeft(2, '0')}-${d.day.toString().padLeft(2, '0')}';

/// SEZ / Exempted Sales and SEZ / Exempted Purchase: a voucher on one of these accounts takes the Exempted tax on every
/// line, whatever tax its product has.
bool isExemptAccount(MasterOption? account) =>
    const {'sez sales', 'exempted sales', 'sez purchase', 'exempted purchase'}.contains(account?.name.trim().toLowerCase());

/// The company's Exempted tax (fl_taxmaster "Exempted Tax"), if it has one.
int? exemptTaxId(Map<int, TaxRates> taxes) => taxes.values.where((t) => t.name.toLowerCase().contains('exempt')).firstOrNull?.id;

/// A product line as the user enters it.
class DraftLine {
  DraftLine({this.product, this.unit, this.quantity = 0, this.rate = 0, this.taxId = 0, this.description = '', this.account, Map<String, double>? entries,
      Map<String, String>? extras})
      : entries = entries ?? {},
        extras = extras ?? {};

  MasterOption? product;

  /// The line's own Sales A/c (Purchase A/c), when Transaction Settings choose it on each line.
  MasterOption? account;
  ProductUnit? unit;
  double quantity;
  double rate;
  int taxId;
  String description;

  /// The entry columns typed (fdisper: 10, fpackingper: 2, ...); the GST rates come from the tax.
  final Map<String, double> entries;

  /// The line's extra fields by column (fextra2: POS Sales' Remarks); the server keeps the visible ones.
  final Map<String, String> extras;

  /// A Sales Invoice line made from a Sales Order line: that line's link id (0: none) and the order's number.
  int link = 0;
  String linkOrder = '';

  Map<String, dynamic> toJson() => {
        'productId': product?.id ?? 0, 'unitId': unit?.id ?? 0, 'quantity': quantity, 'rate': rate, 'taxId': taxId,
        'description': description, 'entries': entries,
        if (extras.values.any((v) => v.trim().isNotEmpty)) 'extras': {for (final e in extras.entries) if (e.value.trim().isNotEmpty) e.key: e.value.trim()},
        if (account != null) 'accountId': account!.id,
        if (link > 0) 'link': link,
      };
}

/// A journal line: an account with a debit or a credit.
class DraftJournalLine {
  DraftJournalLine({this.account, this.debit = 0, this.credit = 0, this.billNo = ''});

  MasterOption? account;
  double debit;
  double credit;

  /// Opening Balance: the bill's own number (the customer's / supplier's), kept in the line's extra body (fextra1) and
  /// shown as the bill's reference where it is adjusted.
  String billNo;

  Map<String, dynamic> toJson() => {
        'partyId': account?.id ?? 0,
        'debit': debit,
        'credit': credit,
        if (billNo.trim().isNotEmpty) 'extras': {'fextra1': billNo.trim()},
      };
}

/// An open bill to adjust (frm_billadjust / Frm_billadjustment): a receipt or payment against invoices, an invoice
/// against advances, a return against invoices, a journal's first account against its bills.
class DraftAdjustment {
  DraftAdjustment({required this.billNo, required this.voucher, required this.balance, this.date, this.amount = 0});

  final int billNo;
  final String voucher;
  final double balance;

  /// The bill's date (its voucher's; none when unknown).
  final DateTime? date;
  double amount;
}

/// A voucher being entered or edited: what save_voucher takes.
class VoucherDraft {
  VoucherDraft({required this.type, DateTime? date}) : date = date ?? DateTime.now(), dueDate = date ?? DateTime.now();

  final VoucherType type;
  int id = 0;

  /// This draft's save, however many times it is sent (a second tap, a retry after a lost answer): the server makes
  /// one voucher for it (save_voucher_once).
  late final String requestId = newRequestId();
  String number = '';
  DateTime date;
  DateTime dueDate;
  MasterOption? party;

  /// The party's state (the place of supply when none is chosen): CGST + SGST within the company's state, else IGST.
  int partyState = 0;
  MasterOption? account;
  int placeOfSupplyId = 0;
  int currencyId = 0;

  /// fl_paymentterms (0: none); its credit days set the due date (Sales Invoice, Purchase Bill).
  int paymentTermsId = 0;
  bool updateStock = true;
  double roundOff = 0;
  String orderNo = '';

  /// The customer order's date (Sales Invoice); the server takes the voucher date when there is none.
  DateTime? orderDate;
  final Map<int, String> custom = {};
  final Map<int, String> footer = {};
  final List<DraftLine> lines = [];
  final List<DraftJournalLine> journalLines = [];
  double amount = 0;

  /// Receipts and payments: what is not adjusted is on account (the default) or a new reference. Journals, opening
  /// balances, invoices and returns always make it a new reference (the server ignores this for them).
  late bool remainderOnAccount = type.kind != VoucherKind.journal;
  final List<DraftAdjustment> adjustments = [];

  /// The account and side whose bills [adjustments] lists: the party (0: the type's own side) or a journal's first
  /// line, whose side is credit - debit (a debit line adjusts credit bills).
  int billPartyId = 0, billSide = 0;

  /// What the bills can take: a receipt / payment's amount, an invoice's net, a journal's first line amount.
  double billAmount(double net) => switch (type.kind) {
        VoucherKind.cashBank => amount,
        VoucherKind.journal => journalLines.isEmpty ? 0 : (journalLines.first.credit - journalLines.first.debit).abs(),
        _ => net,
      };

  double get adjusted => adjustments.fold(0.0, (s, a) => s + a.amount);

  /// Adjust oldest first (btn_adjustfifo): each bill, in date order, takes what is left of [total] up to its pending amount.
  void adjustFifo(double total) {
    var left = total;
    for (final a in adjustments) {
      final take = left <= 0 ? 0.0 : (left < a.balance.abs() ? left : a.balance.abs());
      a.amount = fxRound(take);
      left = fxRound(left - a.amount);
    }
  }
  bool confirmNegativeStock = false;

  Map<String, dynamic> toJson() => {
        if (id > 0) 'id': id,
        if (number.isNotEmpty) 'number': number,
        'date': isoDate(date),
        'dueDate': isoDate(dueDate.isBefore(date) ? date : dueDate),
        'partyId': party?.id ?? 0,
        'accountId': account?.id ?? 0,
        'placeOfSupplyId': placeOfSupplyId,
        'currencyId': currencyId,
        'paymentTermsId': paymentTermsId,
        'updateStock': updateStock,
        'roundOff': roundOff,
        'customerOrderNo': orderNo,
        // A purchase bill / debit note without a supplier bill date takes its own date (the server would take today).
        if (orderDate != null) 'customerOrderDate': isoDate(orderDate!) else if (type.supplierBillDate) 'customerOrderDate': isoDate(date),
        'custom': {for (final e in custom.entries) '${e.key}': e.value},
        'footer': {for (final e in footer.entries) '${e.key}': e.value},
        'lines': switch (type.kind) {
          VoucherKind.inventory => [for (final l in lines) if (l.product != null) l.toJson()],
          VoucherKind.journal => [for (final l in journalLines) if (l.account != null) l.toJson()],
          VoucherKind.cashBank => const [],
        },
        'amount': amount,
        'remainderOnAccount': remainderOnAccount,
        'adjustments': [for (final a in adjustments) if (a.amount != 0) {'billNo': a.billNo, 'amount': a.amount}],
        'confirmNegativeStock': confirmNegativeStock,
      };

  /// The totals as the server will work them out (display only).
  VoucherTotals totals(VoucherSettings settings, {required Map<int, TaxRates> taxes, required int companyState}) {
    if (type.kind == VoucherKind.journal) {
      return const VoucherTotals(total: 0, roundOff: 0, net: 0, footerToNet: 0, taxable: 0);
    }
    final amounts = type.kind == VoucherKind.cashBank
        ? [LineAmounts({'fgross': fxRound(amount)}, fxRound(amount))]
        : [for (final l in lines) if (l.product != null) lineAmounts(settings, l, taxes: taxes, companyState: companyState)];
    var footerToNet = 0.0;
    for (final f in settings.footerInputs.where((f) => f.label.isNotEmpty && f.addToNet)) {
      footerToNet += footerValue(f, double.tryParse(footer[f.slot] ?? '') ?? 0, amounts);
    }
    return voucherTotals(settings, amounts,
        footerToNet: footerToNet, manualRoundOff: type.kind == VoucherKind.inventory ? roundOff : 0, autoRoundOff: settings.autoRoundOff);
  }

  /// A line's amounts with its tax: CGST read into both CGST and SGST within the state, IGST across states.
  LineAmounts lineAmounts(VoucherSettings settings, DraftLine l, {required Map<int, TaxRates> taxes, required int companyState}) {
    final pos = placeOfSupplyId != 0 ? placeOfSupplyId : partyState;
    final interState = pos != 0 && companyState != 0 && pos != companyState;
    final entries = {for (final c in settings.userEntries) if (l.entries[c.db] != null) c.db: l.entries[c.db]!.abs()};
    final tax = taxes[l.taxId];
    if (tax != null) {
      if (interState) {
        entries['figstper'] = tax.igst;
      } else {
        entries['fcgstper'] = tax.cgst;
        entries['fsgstper'] = tax.cgst;
      }
      if (tax.cess != 0) entries['fcessper'] = tax.cess;
    }
    return calculateLine(settings, quantity: l.quantity, rate: l.rate, entries: entries);
  }

  /// The due date for [creditDays] after the voucher date (frm_salinv: 0 days leaves it as it is).
  void applyCreditDays(int creditDays) {
    if (creditDays > 0) {
      dueDate = DateTime(date.year, date.month, date.day + creditDays);
    } else if (dueDate.isBefore(date)) {
      dueDate = date;
    }
  }

  double get journalDebits => journalLines.fold(0.0, (s, l) => s + l.debit);
  double get journalCredits => journalLines.fold(0.0, (s, l) => s + l.credit);
}
