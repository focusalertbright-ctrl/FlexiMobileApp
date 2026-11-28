import 'package:manishee/core/format.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/printed_voucher.dart';
import 'package:manishee/features/transactions/domain/voucher_settings.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/line_editor.dart';
import 'package:manishee/features/transactions/presentation/numbering_sheet.dart';
import 'package:manishee/features/transactions/presentation/voucher_form_screen.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';

VoucherColumn col(int n, String db, {String formula = '', String type = 'Percentage', bool net = false, String view = 'Normal'}) =>
    VoucherColumn(order: n, db: db, formula: formula, formulaType: type, addToNet: net, view: view);

final salesSettings = VoucherSettings(values: const {'froundoffauto': '1'}, footerInputs: const [], customFields: const [], columns: [
  col(1, 'fgross', net: true),
  col(2, 'fdisper', formula: '-fgross'),
  col(3, 'fdisval', net: true, view: 'Hidden'),
  col(4, 'ffreightper', formula: 'fgross'),
  col(5, 'ffreightval', net: true, view: 'Hidden'),
  col(8, 'ftaxableval', formula: 'fgross+fdisval', type: 'Value'),
  col(9, 'fcgstper', formula: 'ftaxableval'),
  col(10, 'fcgstval', net: true),
  col(11, 'fsgstper', formula: 'ftaxableval'),
  col(12, 'fsgstval', net: true),
]);

class FakeVouchers implements VoucherRepository {
  final saved = <Map<String, dynamic>>[];

  @override
  Future<VoucherSettings> settings(VoucherType type) async => type == VoucherTypes.estimation
      // An Estimation does not update stock, and the box is hidden (fupdatestockdef 0, fupdatestockview 1).
      ? VoucherSettings(values: const {'froundoffauto': '1', 'fupdatestockdef': '0', 'fupdatestockview': '1'}, footerInputs: const [],
          customFields: const [], columns: salesSettings.columns)
      : salesSettings;
  @override
  Future<String?> nextNumber(VoucherType type) async => 'TE-26-27-0019';
  @override
  Future<int> defaultCurrency() async => 1;
  @override
  Future<List<VoucherCurrency>> currencies() async => const [VoucherCurrency(id: 1, name: 'INR')];
  @override
  Future<List<PaymentTermOption>> paymentTerms() async =>
      const [PaymentTermOption(id: 1, name: '0 Days', creditDays: 0), PaymentTermOption(id: 3, name: '30 Days', creditDays: 30)];

  /// Customer1's account master has 30 Days.
  @override
  Future<int> partyPaymentTerms(int partyId) async => partyId == 31 ? 3 : 0;
  @override
  Future<int> companyState() async => 33;
  @override
  Future<List<MasterOption>> choices(VoucherType type, String box, String query) async => box == 'account'
      ? const [MasterOption(id: 27, name: 'GST Sales')]
      : const [MasterOption(id: 31, name: 'Customer1', tag: 33), MasterOption(id: 35, name: 'Customer2', tag: 29)];
  @override
  Future<RpcResult> save(VoucherDraft draft, {bool suspend = false}) async {
    saved.add(draft.toJson());
    return const RpcResult(ok: true, id: 50, number: 'TE-26-27-0019');
  }

  /// The vouchers asked for printing (none found here: the print stops with a message).
  final printed = <int>[];
  @override
  Future<PrintedVoucher?> printData(VoucherType type, int id) async {
    printed.add(id);
    return null;
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

/// Footer inputs as a Payment / Petty Cash may have them.
class FooterVouchers extends FakeVouchers {
  @override
  Future<VoucherSettings> settings(VoucherType type) async => VoucherSettings(values: const {'froundoffauto': '1'}, customFields: const [],
      columns: salesSettings.columns, footerInputs: const [
        VoucherFooterInput(slot: 1, label: 'TCS %', addToNet: true),
        VoucherFooterInput(slot: 2, label: 'Overall Discount', addToNet: true),
        VoucherFooterInput(slot: 3, label: 'Overall Freight', addToNet: true),
      ]);
}

/// Several sales accounts: GST Sales, SEZ Sales.
class SezVouchers extends FakeVouchers {
  @override
  Future<List<MasterOption>> choices(VoucherType type, String box, String query) async => box == 'account'
      ? const [MasterOption(id: 27, name: 'GST Sales'), MasterOption(id: 30, name: 'SEZ Sales')]
      : super.choices(type, box, query);
}

/// Invoices posting to accounts (fupdatefinance "1"); Customer1 has two advances to adjust, oldest first.
class BillVouchers extends FakeVouchers {
  final billRequests = <(int, int?)>[];

  @override
  Future<VoucherSettings> settings(VoucherType type) async => VoucherSettings(
      values: const {'froundoffauto': '1', 'fupdatefinance': '1'}, footerInputs: const [], customFields: const [], columns: salesSettings.columns);
  @override
  Future<List<DraftAdjustment>> openBills(VoucherType type, int partyId, {int voucherId = 0, int? side}) async {
    billRequests.add((partyId, side));
    return [
      DraftAdjustment(billNo: 901, voucher: 'REC No:1', balance: -50, date: DateTime(2026, 5, 4)),
      DraftAdjustment(billNo: 902, voucher: 'REC No:2', balance: -200),
    ];
  }
}

/// The Account Master's search, in memory: Customer1, and the types each search asked for.
class FakeAccounts implements CustomerRepository {
  final searches = <Set<int>?>[];

  @override
  Future<List<MasterOption>> search(String query, {Set<int>? accountTypes, List<int> except = const [], int limit = 50}) async {
    searches.add(accountTypes);
    return const [MasterOption(id: 31, name: 'Customer1', detail: 'SUNDRY DEBTORS')];
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

/// A party with no pending bills.
class NoBillVouchers extends FakeVouchers {
  @override
  Future<List<DraftAdjustment>> openBills(VoucherType type, int partyId, {int voucherId = 0, int? side}) async => const [];
}

/// A type with no numbering yet (Opening Balance before its Financial Year Setting); save_voucher_numbering in memory.
class UnnumberedVouchers extends FakeVouchers {
  final numberings = <({String voucherNo, String prefix})>[];

  @override
  Future<String?> nextNumber(VoucherType type) async => null;
  @override
  Future<({String voucherNo, String prefix, String yearTag, bool locked})> numbering(VoucherType type) async =>
      (voucherNo: '', prefix: '', yearTag: '26-27', locked: false);
  @override
  Future<(RpcResult, String?)> saveNumbering(VoucherType type, {required String voucherNo, required String prefix}) async {
    numberings.add((voucherNo: voucherNo, prefix: prefix));
    if (voucherNo.trim().isEmpty) return (const RpcResult(ok: false, errors: {'voucherNo': 'Enter the starting number'}), null);
    return (const RpcResult(ok: true, id: 24), voucherNo.trim().toUpperCase());
  }
}

class FakeProducts implements ProductRepository {
  @override
  Future<List<MasterOption>> search(String query, {int limit = 50}) async => const [MasterOption(id: 4, name: 'Apple')];
  @override
  Future<ProductForLine?> forLine(int id) async =>
      const ProductForLine(id: 4, name: 'Apple', printName: 'Apple (fresh)', taxId: 4, units: [ProductUnit(id: 1, name: 'Nos', conversion: 1)]);
  @override
  Future<double?> rate(int productId, {required int kind, required DateTime date, int priceBookId = 1}) async => 100;

  @override
  Future<Map<int, ProductForLine>> forLines(Iterable<int> productIds) async => {for (final id in productIds) id: (await forLine(id))!};

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

/// Answers No to "Do you want to print it?" after a new voucher is saved (when it was asked).
Future<void> _noPrint(WidgetTester tester) async {
  if (find.byKey(const Key('printAfterSave')).evaluate().isEmpty) return;
  await tester.tap(find.byKey(const Key('printAfterSaveNo')));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets('a sales invoice: party, a line from the editor, live totals, save', (tester) async {
    final vouchers = FakeVouchers();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.salesInvoice)))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('TE-26-27-0019'), findsOneWidget, reason: 'the series number is shown');
    expect(find.text('GST Sales'), findsOneWidget, reason: 'the only sales account is picked');

    // The customer, from the search screen.
    await tester.tap(find.byKey(const Key('party')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('masterSearchCreate')), findsOneWidget, reason: 'a new customer can be made from the voucher');
    await tester.tap(find.text('Customer1'));
    await tester.pumpAndSettle();

    // Its payment terms (30 days) set the due date.
    final today = DateTime.now();
    expect(find.text('30 Days'), findsOneWidget);
    expect(find.descendant(of: find.byKey(const Key('dueDate')), matching: find.text(day(DateTime(today.year, today.month, today.day + 30)))), findsOneWidget);

    // A line: the product brings its unit, tax and Rate Master rate; 3 at 100 less 10%.
    await tester.tap(find.text('Add line'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('product')));
    await tester.pumpAndSettle();
    expect(find.text('New product'), findsOneWidget, reason: 'a new product can be made from the line');
    await tester.tap(find.text('Apple'));
    await tester.pumpAndSettle();
    expect(find.text('100'), findsOneWidget, reason: 'the selling rate is filled in');
    expect(find.byKey(const Key('entry-ffreightper')), findsNothing, reason: 'a sales line has no freight');
    expect(find.byKey(const Key('lineDescription')), findsOneWidget, reason: 'a sales line has its description, printed under the item');
    expect(tester.widget<TextField>(find.byKey(const Key('lineDescription'))).controller!.text, '', reason: 'empty until typed');
    await tester.enterText(find.byKey(const Key('lineQty')), '3');
    await tester.enterText(find.byKey(const Key('entry-fdisper')), '10');
    await tester.enterText(find.byKey(const Key('lineDescription')), 'Kashmir red, 1 kg pack');
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('lineDone')));
    await tester.pumpAndSettle();

    // 270 taxable + 9% + 9% = 318.60, rounded to 319.
    expect(find.text('Apple'), findsOneWidget);
    expect(find.byKey(const Key('total-Taxable')).evaluate().single.widget, isA<Text>().having((t) => t.data, 'taxable', '270.00'));
    expect(find.byKey(const Key('total-Round off')).evaluate().single.widget, isA<Text>().having((t) => t.data, 'round off', '0.40'));
    expect(find.text('Save · 319.00'), findsOneWidget);

    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();

    expect(find.text('Do you want to print it?'), findsOneWidget, reason: 'a new entry asks to print after the save');
    expect(find.byType(VoucherFormScreen), findsOneWidget, reason: 'the form waits for the answer');
    await tester.tap(find.byKey(const Key('printAfterSaveYes')));
    await tester.pumpAndSettle();
    expect(vouchers.printed, [50], reason: 'Yes prints the saved voucher');
    final sent = vouchers.saved.single;
    expect(sent['partyId'], 31);
    expect(sent['accountId'], 27);
    expect(sent['currencyId'], 1);
    expect(sent['paymentTermsId'], 3);
    expect(sent['dueDate'], isoDate(DateTime(DateTime.now().year, DateTime.now().month, DateTime.now().day + 30)));
    expect(sent['lines'], [
      {'productId': 4, 'unitId': 1, 'quantity': 3.0, 'rate': 100.0, 'taxId': 4, 'description': 'Kashmir red, 1 kg pack', 'entries': {'fdisper': 10.0}},
    ]);
    expect(find.byType(VoucherFormScreen), findsNothing, reason: 'the form closes after the save');
  });

  testWidgets('a purchase bill needs the supplier bill no; its line has no freight or description', (tester) async {
    final vouchers = FakeVouchers();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.purchaseBill)))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Supplier Bill No *'), findsOneWidget);
    expect(find.text('Supplier Bill Date'), findsOneWidget);

    await tester.tap(find.text('Add line'));
    await tester.pumpAndSettle();
    expect(find.text('Description'), findsNothing);
    expect(find.byKey(const Key('entry-ffreightper')), findsNothing);
    await tester.tap(find.text('Cancel'));
    await tester.pumpAndSettle();

    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();

    await _noPrint(tester);
    expect(vouchers.saved, isEmpty, reason: 'not sent without the bill no');
    expect(find.text('Enter Bill No'), findsOneWidget);
  });

  testWidgets('a sales invoice starts on GST Sales; on SEZ Sales every line takes the Exempted tax', (tester) async {
    final vouchers = SezVouchers();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => {
              4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0),
              5: const TaxRates(id: 5, name: 'Exempted Tax', cgst: 0, sgst: 0, igst: 0, cess: 0),
            }),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.salesInvoice)))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('GST Sales'), findsOneWidget, reason: 'GST Sales is the default Cost A/c');

    await tester.tap(find.byKey(const Key('party')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Customer1'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Add line'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('product')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Apple'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('lineQty')), '1');
    await tester.tap(find.byKey(const Key('lineDone')));
    await tester.pumpAndSettle();

    await tester.tap(find.byKey(const Key('account')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('SEZ Sales'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();
    await _noPrint(tester);
    expect(vouchers.saved.single['accountId'], 30);
    expect((vouchers.saved.single['lines'] as List).single['taxId'], 5, reason: 'the product has GST 18%, SEZ Sales takes Exempted');
  });

  test('SEZ and Exempted accounts are exempt; the Exempted tax is found by name', () {
    for (final n in ['SEZ Sales', 'Exempted Sales', 'SEZ Purchase', ' exempted purchase ']) {
      expect(isExemptAccount(MasterOption(id: 1, name: n)), isTrue, reason: n);
    }
    expect(isExemptAccount(const MasterOption(id: 27, name: 'GST Sales')), isFalse);
    expect(exemptTaxId({1: const TaxRates(id: 1, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0),
        5: const TaxRates(id: 5, name: 'Exempted Tax', cgst: 0, sgst: 0, igst: 0, cess: 0)}), 5);
  });

  testWidgets('a sales invoice adjusts the customer\'s advances, oldest first, up to its net', (tester) async {
    final vouchers = BillVouchers();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.salesInvoice)))),
    ));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('party')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Customer1'));
    await tester.pumpAndSettle();
    expect(vouchers.billRequests, [(31, null)]);
    expect(find.text('REC No:1 · ${day(DateTime(2026, 5, 4))}'), findsOneWidget, reason: 'the bill date beside the bill no');
    expect(find.byKey(const Key('remainderOnAccount')), findsNothing, reason: 'an invoice\'s remainder is always a new reference');

    // One Apple at 100 + 18% = 118.
    await tester.tap(find.text('Add line'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('product')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Apple'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('lineQty')), '1');
    await tester.tap(find.byKey(const Key('lineDone')));
    await tester.pumpAndSettle();

    await tester.ensureVisible(find.byKey(const Key('adjustFifo')));
    await tester.tap(find.byKey(const Key('adjustFifo')));
    await tester.pumpAndSettle();
    expect(find.text('Adjusted 118.00 · not adjusted 0.00'), findsOneWidget);

    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();

    await _noPrint(tester);
    expect(vouchers.saved.single['adjustments'], [
      {'billNo': 901, 'amount': 50.0},
      {'billNo': 902, 'amount': 68.0},
    ]);
  });

  test('bill amounts and the remainder: FIFO, journal side and defaults', () {
    final receipt = VoucherDraft(type: VoucherTypes.receipt)..amount = 120;
    receipt.adjustments.addAll([
      DraftAdjustment(billNo: 1, voucher: 'SI 1', balance: 100),
      DraftAdjustment(billNo: 2, voucher: 'SI 2', balance: 100),
      DraftAdjustment(billNo: 3, voucher: 'SI 3', balance: 100),
    ]);
    receipt.adjustFifo(receipt.billAmount(0));
    expect([for (final a in receipt.adjustments) a.amount], [100, 20, 0]);
    expect(receipt.remainderOnAccount, isTrue, reason: 'a receipt keeps what is not adjusted on account');

    final journal = VoucherDraft(type: VoucherTypes.journal)..journalLines.add(DraftJournalLine(debit: 500));
    expect(journal.billAmount(0), 500);
    expect(journal.remainderOnAccount, isFalse, reason: 'a journal line not adjusted is a new reference');
    expect(VoucherDraft(type: VoucherTypes.salesInvoice).billAmount(118), 118);
    final purchase = VoucherDraft(type: VoucherTypes.purchaseBill, date: DateTime(2026, 9, 1));
    expect(purchase.toJson()['customerOrderDate'], '2026-09-01', reason: 'no supplier bill date picked: the bill date');
    purchase.orderDate = DateTime(2026, 8, 28);
    expect(purchase.toJson()['customerOrderDate'], '2026-08-28');
  });

  testWidgets('an opening balance: one account, debit or credit, no bills to adjust', (tester) async {
    final vouchers = BillVouchers();
    final accounts = FakeAccounts();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => const <int, TaxRates>{}),
        workingYearProvider.overrideWith((ref) async =>
            WorkingYear(years: [FinancialYear(id: 1, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))], currentId: 1)),
        customerRepositoryProvider.overrideWithValue(accounts),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.openingBalance)))),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('journalAccount-0')), findsOneWidget);
    expect(find.byKey(const Key('journalAccount-1')), findsNothing, reason: 'only one account');
    expect(find.text('Add account'), findsNothing);

    await tester.tap(find.byKey(const Key('journalAccount-0')));
    await tester.pumpAndSettle();
    expect(accounts.searches.last, CustomerRepository.groupTypes.toSet(), reason: 'the Account Master list');
    await tester.tap(find.text('Customer1'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('billNo-0')), 'INV/77');
    await tester.enterText(find.byKey(const Key('debit-0')), '2500');
    await tester.pumpAndSettle();
    expect(tester.widget<TextField>(find.descendant(of: find.byKey(const Key('credit-0')), matching: find.byType(TextField))).enabled, isFalse,
        reason: 'the debit or the credit');
    expect(vouchers.billRequests, isEmpty, reason: 'an opening balance adjusts no bills');
    expect(find.byKey(const Key('remainderOnAccount')), findsNothing);

    await tester.tap(find.byKey(const Key('saveVoucher')));
    await tester.pumpAndSettle();

    await _noPrint(tester);
    expect(vouchers.saved.single['lines'], [
      {'partyId': 31, 'debit': 2500.0, 'credit': 0.0, 'extras': {'fextra1': 'INV/77'}},
    ]);
    expect(vouchers.saved.single['remainderOnAccount'], isFalse);
  });

  testWidgets('a receipt for a party without pending bills shows no bill adjustment', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(NoBillVouchers()),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => const <int, TaxRates>{}),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.receipt)))),
    ));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('party')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Customer1'));
    await tester.pumpAndSettle();
    expect(find.text('Adjust against bills'), findsNothing);
    expect(find.byKey(const Key('remainderOnAccount')), findsNothing);
  });

  testWidgets('petty cash: the amount and remarks alone, no TCS % / overall discount / overall freight or Net', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(FooterVouchers()),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => const <int, TaxRates>{}),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.pettyCash)))),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('amount')), findsOneWidget);
    for (final label in ['TCS %', 'Overall Discount', 'Overall Freight']) {
      expect(find.text(label), findsNothing, reason: label);
    }
    expect(find.byKey(const Key('total-Net')), findsNothing);
    expect(find.text('Remarks'), findsOneWidget, reason: 'the Reference No box is Remarks');
    expect(find.text('Reference No'), findsNothing);
  });

  testWidgets('estimation and delivery note: no Sales A/c box (GST Sales kept), lines without discount or description', (tester) async {
    for (final type in [VoucherTypes.estimation, VoucherTypes.deliveryNote]) {
      await tester.pumpWidget(const SizedBox());
      final vouchers = FakeVouchers();
      tester.view.physicalSize = const Size(1080, 2400);
      tester.view.devicePixelRatio = 2.5;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(ProviderScope(
        overrides: [
          voucherRepositoryProvider.overrideWithValue(vouchers),
          productRepositoryProvider.overrideWithValue(FakeProducts()),
          taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
        ],
        child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => VoucherFormScreen(type: type)))),
      ));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('account')), findsNothing, reason: '${type.title}: no Sales A/c');
      await tester.tap(find.byKey(const Key('party')));
      await tester.pumpAndSettle();
      await tester.tap(find.text('Customer1'));
      await tester.pumpAndSettle();
      await tester.tap(find.text('Add line'));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('product')));
      await tester.pumpAndSettle();
      await tester.tap(find.text('Apple'));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('entry-fdisper')), findsNothing, reason: '${type.title}: no discount');
      expect(find.text('Description'), findsNothing, reason: '${type.title}: no description');
      await tester.enterText(find.byKey(const Key('lineQty')), '1');
      await tester.tap(find.byKey(const Key('lineDone')));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('saveVoucher')));
      await tester.pumpAndSettle();
      await _noPrint(tester);
      expect(vouchers.saved.single['accountId'], 27, reason: '${type.title}: saved on GST Sales');
      expect(vouchers.saved.single['updateStock'], type != VoucherTypes.estimation, reason: '${type.title}: stock as its settings say');
      expect(find.byKey(const Key('updateStock')), findsNothing);
    }
  });

  testWidgets('opening stock and stock adjustment lines have no tax box', (tester) async {
    for (final (type, shown) in [(VoucherTypes.salesInvoice, true), (VoucherTypes.openingStock, false), (VoucherTypes.stockExcess, false),
        (VoucherTypes.stockShortage, false)]) {
      await tester.pumpWidget(ProviderScope(
        overrides: [productRepositoryProvider.overrideWithValue(FakeProducts())],
        child: MaterialApp(home: Scaffold(body: LineEditor(type: type, settings: salesSettings, taxes: const {}, date: DateTime(2026, 10, 22)))),
      ));
      await tester.pumpAndSettle();
      expect(find.text('Tax'), shown ? findsOneWidget : findsNothing, reason: type.title);
    }
  });

  testWidgets('the description box: on Sales Invoice lines only, empty until typed', (tester) async {
    for (final (type, shown) in [(VoucherTypes.salesInvoice, true), (VoucherTypes.purchaseBill, false), (VoucherTypes.salesReturn, false),
        (VoucherTypes.purchaseReturn, false), (VoucherTypes.estimation, false)]) {
      await tester.pumpWidget(ProviderScope(
        overrides: [productRepositoryProvider.overrideWithValue(FakeProducts())],
        child: MaterialApp(home: Scaffold(body: LineEditor(type: type, settings: salesSettings, taxes: const {}, date: DateTime(2026, 10, 22)))),
      ));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('lineDescription')), shown ? findsOneWidget : findsNothing, reason: type.title);
    }
    expect(find.text('Printed under the item name'), findsNothing, reason: 'the last one was an Estimation');
  });

  test('a new party is a supplier for a Purchase Bill, Debit Note and Payment, else a customer', () {
    expect(VoucherTypes.purchaseBill.partyIsSupplier, isTrue);
    expect(VoucherTypes.purchaseReturn.partyIsSupplier, isTrue);
    expect(VoucherTypes.salesInvoice.partyIsSupplier, isFalse);
    expect(VoucherTypes.salesReturn.partyIsSupplier, isFalse);
    expect(VoucherTypes.payment.partyIsSupplier, isTrue);
    expect(VoucherTypes.receipt.partyIsSupplier, isFalse);
    expect(VoucherTypes.pettyCash.partyIsSupplier, isNull); // no group or type: Paid To takes Expense and Income/Expense only
    expect(VoucherTypes.all, contains(VoucherTypes.pettyCash), reason: 'Petty Cash on the home menu');
    expect(VoucherTypes.purchaseReturn.supplierBillDate, isTrue, reason: 'Debit Note: the supplier bill date');
    expect(VoucherDraft(type: VoucherTypes.purchaseReturn, date: DateTime(2026, 9, 2)).toJson()['customerOrderDate'], '2026-09-02');
    for (final t in [VoucherTypes.salesInvoice, VoucherTypes.purchaseBill, VoucherTypes.salesReturn, VoucherTypes.purchaseReturn]) {
      expect(t.simpleLine, isTrue, reason: '${t.title} lines: no freight (description: Sales Invoice only)');
    }
    expect(VoucherTypes.openingStock.simpleLine, isTrue);
    expect(VoucherTypes.stockExcess.simpleLine, isFalse);
  });

  testWidgets('a type without numbering: tapping the number sets it, and the form takes the next number', (tester) async {
    final vouchers = UnnumberedVouchers();
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [
        voucherRepositoryProvider.overrideWithValue(vouchers),
        productRepositoryProvider.overrideWithValue(FakeProducts()),
        taxesProvider.overrideWith((ref) async => const <int, TaxRates>{}),
        workingYearProvider.overrideWith((ref) async =>
            WorkingYear(years: [FinancialYear(id: 1, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))], currentId: 1)),
      ],
      child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => const VoucherFormScreen(type: VoucherTypes.openingBalance)))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('Tap to set numbering'), findsOneWidget);
    expect(find.text('31/03/2026'), findsOneWidget, reason: 'the day before the working year, as the server dates an opening balance');

    await tester.tap(find.text('Tap to set numbering'));
    await tester.pumpAndSettle();
    expect(find.text('Opening Balance numbering'), findsOneWidget);
    await tester.tap(find.text('Save numbering'));
    await tester.pumpAndSettle();
    expect(find.text('Enter the starting number'), findsOneWidget, reason: 'the server error on its field; the sheet stays open');

    expect(find.textContaining('Financial year 26-27'), findsOneWidget);
    await tester.enterText(find.widgetWithText(TextFormField, 'Prefix (e.g. OB-26-27-)'), 'OB');
    await tester.tap(find.byKey(const Key('addYear')));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('addYear')), findsNothing, reason: 'the prefix has the year now');
    await tester.tap(find.text('Save numbering'));
    await tester.pumpAndSettle();
    expect(vouchers.numberings.last, (voucherNo: 'OB-26-27-0001', prefix: 'OB-26-27-'));
    expect(find.text('Opening Balance numbering'), findsNothing);
    expect(find.text('OB-26-27-0001'), findsOneWidget, reason: 'the next number replaces the prompt');
    expect(find.text('Tap to set numbering'), findsNothing);
  });

  test('Add year puts the financial year in the prefix and the starting number', () {
    expect(withYear('OB-', '', '26-27'), (prefix: 'OB-26-27-', voucherNo: 'OB-26-27-0001'));
    expect(withYear('rc', '1', '26-27'), (prefix: 'RC-26-27-', voucherNo: 'RC-26-27-0001'));
    expect(withYear('INV/', 'INV/00050', '26-27'), (prefix: 'INV/26-27-', voucherNo: 'INV/26-27-00001'), reason: 'the counter keeps its width');
    expect(withYear('', '', '26-27'), (prefix: '26-27-', voucherNo: '26-27-0001'));
    expect(withYear('TE-26-27-', 'TE-26-27-0001', '26-27'), (prefix: 'TE-26-27-', voucherNo: 'TE-26-27-0001'), reason: 'already has the year');
  });

  for (final (who, id, access, shown) in [
    ('a saved voucher, a role with Suspend', 50, Access.everything, true),
    ('a saved voucher, a role without it', 50, const Access(rights: {'Sales Invoice,view', 'Sales Invoice,edit'}), false),
    ('a new voucher', 0, Access.everything, false),
  ]) {
    testWidgets('Suspend beside Save: $who', (tester) async {
      final vouchers = SuspendVouchers();
      tester.view.physicalSize = const Size(1080, 2400);
      tester.view.devicePixelRatio = 2.5;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(ProviderScope(
        overrides: [
          voucherRepositoryProvider.overrideWithValue(vouchers),
          productRepositoryProvider.overrideWithValue(FakeProducts()),
          customerRepositoryProvider.overrideWithValue(NoCustomerLookups()),
          taxesProvider.overrideWith((ref) async => {4: const TaxRates(id: 4, name: 'GST 18%', cgst: 9, sgst: 9, igst: 18, cess: 0)}),
          accessProvider.overrideWith((ref) async => access),
        ],
        child: MaterialApp(home: Navigator(onGenerateRoute: (_) => MaterialPageRoute(builder: (_) => VoucherFormScreen(type: VoucherTypes.salesInvoice, id: id)))),
      ));
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
      expect(find.byKey(const Key('suspendVoucher')), shown ? findsOneWidget : findsNothing);
      if (!shown) return;
      await tester.tap(find.byKey(const Key('suspendVoucher')));
      await tester.pumpAndSettle();
      expect(vouchers.suspended, [true]);
    });
  }
}

/// Records whether each save was sent suspended; voucher 50 is saved (no lines).
class SuspendVouchers extends FakeVouchers {
  final suspended = <bool>[];

  @override
  Future<List<DraftAdjustment>> openBills(VoucherType type, int partyId, {int voucherId = 0, int? side}) async => const [];

  @override
  Future<StoredVoucher?> load(VoucherType type, int id) async => StoredVoucher(status: 0, input: {
        'id': id, 'number': 'TE-26-27-0019', 'date': '2026-11-12', 'dueDate': '2026-11-12', 'partyId': 0, 'accountId': 0, 'currencyId': 1,
        'updateStock': true, 'lines': const <Object>[], 'footer': const <String, Object>{}, 'custom': const <String, Object>{},
        'adjustments': const <Object>[],
      });

  @override
  Future<RpcResult> save(VoucherDraft draft, {bool suspend = false}) async {
    suspended.add(suspend);
    return super.save(draft, suspend: suspend);
  }
}

/// A saved voucher with no party: nothing to look up.
class NoCustomerLookups implements CustomerRepository {
  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}
