import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/background.dart';
import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../company/application/company_providers.dart';
import '../masters/domain/master_models.dart';
import '../reports/domain/report_models.dart';
import '../transactions/domain/voucher_draft.dart';
import '../transactions/domain/voucher_settings.dart';

// Point of Sale (supabase/migrations/20261216000100_pos.sql): POS Settings, customers by mobile with their points, the
// bill with its payments, and the POS reports.

/// The payment modes POS takes, as the server names them. Each but Credit is received into its account (POS
/// Settings); Credit stays on the customer's account (their due).
enum PayMode {
  cash('cash', 'Cash'),
  upi('upi', 'UPI'),
  card('card', 'Card'),
  other('other', 'Others'),
  coupon('coupon', 'Coupon'),
  credit('credit', 'Credit');

  const PayMode(this.key, this.label);

  final String key, label;

  /// Received into an account (all but Credit).
  bool get received => this != credit;

  /// The modes with an account in POS Settings.
  static const withAccount = [cash, upi, card, other, coupon];
}

/// The paper a POS bill prints on: a thermal roll of 3, 4 or 5 inch, or A4 (the invoice layout).
enum PosPaper {
  in3('3in', '3"', 3),
  in4('4in', '4"', 4),
  in5('5in', '5"', 5),
  a4('a4', 'A4', 0);

  const PosPaper(this.key, this.label, this.inches);

  final String key, label;

  /// The roll's width; 0 for A4.
  final double inches;

  bool get thermal => inches > 0;

  static PosPaper of(Object? key) => values.firstWhere((p) => p.key == key, orElse: () => in4);
}

class PosSettings {
  const PosSettings({
    required this.walkIn,
    required this.accounts,
    this.pointsPer = 100,
    this.pointValue = 1,
    this.redeem = true,
    this.inclusive = true,
    this.canEdit = false,
    this.paper = PosPaper.in4,
    this.lineDiscount = false,
    this.billDiscount = false,
    this.backDate = false,
    this.allowEdit = false,
  });

  factory PosSettings.fromJson(Map<String, dynamic> j) {
    MasterOption? acc(Object? v) {
      final m = v is Map ? Map<String, dynamic>.from(v) : const <String, dynamic>{};
      final id = (m['id'] as num?)?.toInt() ?? 0;
      return id == 0 ? null : MasterOption(id: id, name: '${m['name'] ?? ''}'.trim());
    }

    return PosSettings(
      walkIn: MasterOption(id: (j['walkInId'] as num?)?.toInt() ?? 0, name: '${j['walkInName'] ?? 'Walk-in Customer'}'.trim()),
      accounts: {for (final m in PayMode.withAccount) m: acc(j[m.key])},
      pointsPer: (j['pointsPer'] as num?)?.toDouble() ?? 0,
      pointValue: (j['pointValue'] as num?)?.toDouble() ?? 0,
      redeem: j['redeem'] != false,
      inclusive: j['inclusive'] != false,
      canEdit: j['canEdit'] == true,
      paper: PosPaper.of(j['paper']),
      lineDiscount: j['lineDiscount'] == true,
      billDiscount: j['billDiscount'] == true,
      backDate: j['backDate'] == true,
      allowEdit: j['allowEdit'] == true,
    );
  }

  /// The walk-in customer: a sale with no customer chosen goes to it (no points).
  final MasterOption walkIn;

  /// Where each mode's money is received; null: the mode is not taken.
  final Map<PayMode, MasterOption?> accounts;

  /// Rupees of net for one point (0: no points); rupees a point is worth when redeemed.
  final double pointsPer, pointValue;
  final bool redeem;

  /// Rates are entered (and loaded) with the tax in.
  final bool inclusive;
  final bool canEdit;

  /// What POS bills print on (4 inch unless changed).
  final PosPaper paper;

  /// A discount on each line; an overall discount on the bill (both off unless switched on).
  final bool lineDiscount, billDiscount;

  /// A bill may be dated before today (never after); off, it is dated today.
  final bool backDate;

  /// A saved bill may be opened again in POS and saved over (with the POS Edit right).
  final bool allowEdit;

  /// Credit needs no account; the others theirs.
  bool takes(PayMode m) => m == PayMode.credit || accounts[m] != null;

  double pointsFor(double net) => pointsPer <= 0 ? 0 : (net / pointsPer).floorToDouble();
}

class PosCustomer {
  const PosCustomer({required this.id, required this.name, this.mobile = '', this.points = 0});

  factory PosCustomer.fromJson(Map<String, dynamic> j) => PosCustomer(
        id: (j['id'] as num).toInt(),
        name: '${j['name'] ?? ''}'.trim(),
        mobile: '${j['mobile'] ?? ''}'.trim(),
        points: (j['points'] as num?)?.toDouble() ?? 0,
      );

  final int id;
  final String name, mobile;
  final double points;

  MasterOption get option => MasterOption(id: id, name: name);
}

/// One payment line: a mode and its amount, with a reference (UPI / card transaction, coupon number). A bill may have
/// several lines of one mode (split payment).
class Payment {
  Payment(this.mode, {this.amount = 0, this.ref = ''});

  final PayMode mode;
  double amount;
  String ref;

  Map<String, dynamic> toJson() => {'mode': mode.key, 'amount': amount, if (ref.trim().isNotEmpty) 'ref': ref.trim()};
}

/// The saved bill as the server answers.
class PosResult {
  PosResult.fromJson(Map<String, dynamic> j)
      : id = (j['id'] as num).toInt(),
        number = '${j['number'] ?? ''}',
        net = (j['net'] as num?)?.toDouble() ?? 0,
        paid = (j['paid'] as num?)?.toDouble() ?? 0,
        change = (j['change'] as num?)?.toDouble() ?? 0,
        credit = (j['credit'] as num?)?.toDouble() ?? 0,
        due = (j['due'] as num?)?.toDouble() ?? 0,
        earned = (j['earned'] as num?)?.toDouble() ?? 0,
        points = (j['points'] as num?)?.toDouble(),
        edited = j['edited'] == true,
        suspended = j['suspended'] == true;

  final int id;
  final String number;
  final double net, paid, change, credit, due, earned;

  /// The customer's points now; null for the walk-in customer.
  final double? points;

  /// A saved bill was saved over (POS Settings › Edit saved bills).
  final bool edited;

  /// Saved suspended: out of the accounts, no points, until approved.
  final bool suspended;
}

/// A saved POS bill opened again to edit (pos_bill_for_edit): the bill as save_voucher takes it, its customer (null:
/// the walk-in one) with their points as if this bill were not there, the points it used and how it was paid.
class PosBillForEdit {
  PosBillForEdit.fromJson(Map<String, dynamic> j)
      : input = Map<String, dynamic>.from(j['input'] as Map),
        customer = j['customer'] is Map ? PosCustomer.fromJson(Map<String, dynamic>.from(j['customer'] as Map)) : null,
        redeemed = (j['redeemed'] as num?)?.toDouble() ?? 0,
        status = (j['status'] as num?)?.toInt() ?? 0,
        payments = [
          for (final p in (j['payments'] as List? ?? const []).cast<Map>())
            Payment(PayMode.values.firstWhere((m) => m.key == p['mode'], orElse: () => PayMode.cash),
                amount: (p['amount'] as num?)?.toDouble() ?? 0, ref: '${p['ref'] ?? ''}'),
        ];

  final Map<String, dynamic> input;
  final PosCustomer? customer;
  final double redeemed;
  final List<Payment> payments;

  /// 1: suspended.
  final int status;

  bool get suspended => status == 1;

  int get id => (input['id'] as num).toInt();
  String get number => '${input['number'] ?? ''}';
  DateTime get date => DateTime.parse('${input['date']}');
  int get partyId => (input['partyId'] as num?)?.toInt() ?? 0;
  int get currencyId => (input['currencyId'] as num?)?.toInt() ?? 0;
  int get placeOfSupplyId => (input['placeOfSupplyId'] as num?)?.toInt() ?? 0;
  int get accountId => (input['accountId'] as num?)?.toInt() ?? 0;
  bool get updateStock => input['updateStock'] != false;

  List<Map<String, dynamic>> get lines => [for (final l in (input['lines'] as List? ?? const [])) Map<String, dynamic>.from(l as Map)];

  /// A footer slot's value (0: the overall discount in rupees, 1: the points' worth).
  double footer(int slot) => ((input['footer'] as Map?)?['$slot'] as num?)?.toDouble() ?? 0;
}

/// One bill of the POS bills report.
class PosBillRow {
  PosBillRow.fromJson(Map<String, dynamic> j)
      : id = (j['hid'] as num).toInt(),
        number = '${j['vno'] ?? ''}',
        date = DateTime.parse('${j['fdate']}'),
        customer = '${j['customer'] ?? ''}',
        mobile = '${j['mobile'] ?? ''}',
        taxable = _d(j['taxable']),
        cgst = _d(j['cgst']),
        sgst = _d(j['sgst']),
        igst = _d(j['igst']),
        cess = _d(j['cess']),
        discount = _d(j['discount']),
        net = _d(j['net']),
        cash = _d(j['cash']),
        upi = _d(j['upi']),
        card = _d(j['card']),
        other = _d(j['other']),
        coupon = _d(j['coupon']),
        credit = _d(j['credit']),
        change = _d(j['change']),
        due = _d(j['due']),
        earned = _d(j['earned']),
        redeemed = _d(j['redeemed']),
        status = (j['status'] as num?)?.toInt() ?? 0;

  final int id;
  final String number, customer, mobile;
  final DateTime date;
  final double taxable, cgst, sgst, igst, cess, discount, net, cash, upi, card, other, coupon, credit, change, due, earned, redeemed;

  /// 1: suspended (out of the accounts, no points until approved).
  final int status;

  bool get suspended => status == 1;

  /// Money received for the bill (not the credit).
  double get received => cash + upi + card + other + coupon;

  double get tax => cgst + sgst + igst + cess;
}

/// Money of one mode on one day.
class CollectionRow {
  CollectionRow.fromJson(Map<String, dynamic> j)
      : date = DateTime.parse('${j['fdate']}'),
        mode = PayMode.values.firstWhere((m) => m.key == j['mode'], orElse: () => PayMode.other),
        bills = (j['bills'] as num?)?.toInt() ?? 0,
        amount = _d(j['amount']),
        fromCredit = _d(j['from_credit']);

  final DateTime date;
  final PayMode mode;
  final int bills;
  final double amount;

  /// The part of [amount] received later, by Receipts against POS bills given on Credit (on the receipt's date).
  final double fromCredit;
}

/// A customer's loyalty points (POS Points Register): earned and used in the period, the balance as on its end, and the
/// period's bills.
class PointsRow {
  PointsRow.fromJson(Map<String, dynamic> j)
      : customer = (j['customer'] as num?)?.toInt() ?? 0,
        name = '${j['name'] ?? ''}',
        mobile = '${j['mobile'] ?? ''}',
        bills = (j['bills'] as num?)?.toInt() ?? 0,
        sales = _d(j['sales']),
        earned = _d(j['earned']),
        redeemed = _d(j['redeemed']),
        balance = _d(j['balance']),
        lastBill = j['last_bill'] == null ? null : DateTime.parse('${j['last_bill']}');

  final int customer, bills;
  final String name, mobile;
  final double sales, earned, redeemed, balance;
  final DateTime? lastBill;
}

double _d(Object? v) => (v as num?)?.toDouble() ?? 0;

/// The rate without tax for a rate with the tax in: what the line's own tax (by place of supply, cess included) adds to
/// ₹100 is found with the same calculation the bill uses, and taken off.
double exclusiveRate(double inclusive, VoucherDraft draft, VoucherSettings settings, DraftLine line,
    {required Map<int, TaxRates> taxes, required int companyState}) {
  if (inclusive == 0 || line.taxId == 0) return inclusive;
  final probe = DraftLine(product: line.product, unit: line.unit, quantity: 1, rate: 100, taxId: line.taxId);
  final factor = draft.lineAmounts(settings, probe, taxes: taxes, companyState: companyState).net / 100;
  if (factor <= 0) return inclusive;
  return (inclusive / factor * 100).roundToDouble() / 100;
}

/// The rate with the tax in for a rate without it ([exclusiveRate] the other way): a saved bill opened to edit shows its
/// rates as the cashier entered them.
double inclusiveRate(double exclusive, VoucherDraft draft, VoucherSettings settings, DraftLine line,
    {required Map<int, TaxRates> taxes, required int companyState}) {
  if (exclusive == 0 || line.taxId == 0) return exclusive;
  final probe = DraftLine(product: line.product, unit: line.unit, quantity: 1, rate: 100, taxId: line.taxId);
  final factor = draft.lineAmounts(settings, probe, taxes: taxes, companyState: companyState).net / 100;
  if (factor <= 0) return exclusive;
  return (exclusive * factor * 100).roundToDouble() / 100;
}

class PosRepository {
  PosRepository(this._db);

  final CompanyScopedDb _db;

  Future<PosSettings> settings() async => PosSettings.fromJson(Map<String, dynamic>.from(await _db.rpc<dynamic>('pos_settings') as Map));

  Future<RpcResult> saveSettings(PosSettings s) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_pos_settings', params: {
        'p_input': {
          for (final m in PayMode.withAccount) m.key: s.accounts[m]?.id ?? 0,
          'pointsPer': s.pointsPer,
          'pointValue': s.pointValue,
          'redeem': s.redeem,
          'inclusive': s.inclusive,
          'paper': s.paper.key,
          'lineDiscount': s.lineDiscount,
          'billDiscount': s.billDiscount,
          'backDate': s.backDate,
          'allowEdit': s.allowEdit,
        },
      }));

  /// Customers by mobile, name or code, with their points.
  Future<List<PosCustomer>> customers(String query) async => [
        for (final r in await _db.rpc<dynamic>('pos_customers', params: {'p_query': query.trim()}) as List)
          PosCustomer.fromJson(Map<String, dynamic>.from(r as Map)),
      ];

  /// A new customer under Sundry Debtors; refused when the mobile has a customer already.
  Future<RpcResult> createCustomer(String name, String mobile, {String email = ''}) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('pos_create_customer', params: {'p_name': name, 'p_mobile': mobile, 'p_email': email}));

  /// Saves the bill, a Receipt per payment and the points; [RpcResult] with the errors, or the saved bill.
  /// Once per bill: sent again (a second tap, a retry after a lost answer) it answers with the bill already saved.
  /// [suspend]: saved suspended (out of the accounts, no points; it cannot use points either).
  Future<(RpcResult, PosResult?)> saveBill(VoucherDraft bill, List<Payment> payments, {double redeemPoints = 0, bool suspend = false}) async {
    final r = Map<String, dynamic>.from(await _db.rpc<dynamic>('save_pos_bill_once', params: {
      'p_input': {
        'bill': bill.toJson(),
        'payments': [for (final p in payments) if (p.amount > 0) p.toJson()],
        'redeemPoints': redeemPoints,
        if (suspend) 'suspend': true,
      },
      'p_request_id': bill.requestId,
    }) as Map);
    final result = RpcResult.fromJson(r);
    return (result, result.ok ? PosResult.fromJson(r) : null);
  }

  /// The customer's outstanding (due on their bills) and credit limit (0: none).
  Future<({double outstanding, double limit})> customerCredit(int customerId) async {
    final r = Map<String, dynamic>.from(await _db.rpc<dynamic>('pos_customer_credit', params: {'p_customer': customerId}) as Map);
    return (outstanding: (r['outstanding'] as num?)?.toDouble() ?? 0, limit: (r['limit'] as num?)?.toDouble() ?? 0);
  }

  /// A saved bill to edit in POS; the refusal (editing off, no rights, deleted) as [RpcResult].
  Future<(RpcResult, PosBillForEdit?)> billForEdit(int id) async {
    final r = Map<String, dynamic>.from(await _db.rpc<dynamic>('pos_bill_for_edit', params: {'p_id': id}) as Map);
    final result = RpcResult.fromJson(r);
    return (result, result.ok ? PosBillForEdit.fromJson(r) : null);
  }

  /// Suspends a saved bill as it is: out of the accounts, its points taken back (not a bill that used points).
  Future<RpcResult> suspendBill(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('suspend_pos_bill', params: {'p_id': id}));

  /// Puts a suspended bill in the accounts: its receipts made again, its points earned.
  Future<RpcResult> approveBill(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('approve_pos_bill', params: {'p_id': id}));

  /// A receipt the bill made was deleted (Entries › Receipt): the bill may be edited and paid again even with POS
  /// Settings › Allow editing saved bills off. False on an older server.
  Future<bool> receiptsDeleted(int id) async {
    try {
      return await _db.rpc<dynamic>('pos_receipts_deleted', params: {'p_bill': id}) == true;
    } catch (_) {
      return false;
    }
  }

  /// Deletes a POS bill with its receipts, payments and points.
  Future<RpcResult> deleteBill(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('delete_pos_bill', params: {'p_id': id}));

  /// A period's POS bills (a busy shop's month is thousands), read into rows on a background isolate when many: the
  /// approved ones, or ([suspended]) only the suspended ones.
  Future<List<PosBillRow>> bills(Period p, {bool suspended = false}) async {
    final raw = await _db.rpc<dynamic>('report_pos_bills', params: {
          'p_from': isoDate(p.from),
          'p_to': isoDate(p.to),
          if (suspended) 'p_suspended': true,
        }) as List? ??
        const [];
    return inBackground(() => [for (final r in raw) PosBillRow.fromJson(Map<String, dynamic>.from(r as Map))], size: raw.length);
  }

  /// The customers' loyalty points for a period (report_pos_points), the largest balance first.
  Future<List<PointsRow>> points(Period p) async {
    final raw = await _db.rpc<dynamic>('report_pos_points', params: {'p_from': isoDate(p.from), 'p_to': isoDate(p.to)}) as List? ?? const [];
    return inBackground(() => [for (final r in raw) PointsRow.fromJson(Map<String, dynamic>.from(r as Map))], size: raw.length);
  }

  Future<List<CollectionRow>> collection(Period p) async {
    final raw = await _db.rpc<dynamic>('report_pos_collection', params: {'p_from': isoDate(p.from), 'p_to': isoDate(p.to)}) as List? ?? const [];
    return inBackground(() => [for (final r in raw) CollectionRow.fromJson(Map<String, dynamic>.from(r as Map))], size: raw.length);
  }
}

final posRepositoryProvider = Provider<PosRepository>((ref) => PosRepository(ref.watch(companyDbProvider)));

final posSettingsProvider = FutureProvider.autoDispose<PosSettings>((ref) => ref.watch(posRepositoryProvider).settings());
