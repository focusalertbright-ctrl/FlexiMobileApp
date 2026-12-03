import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../company/application/company_providers.dart';
import '../masters/data/master_repositories.dart';
import '../masters/domain/master_models.dart';
import '../reports/domain/report_models.dart';
import '../transactions/domain/voucher_draft.dart';

// Sales Order -> Sales Invoice (supabase/migrations/20270205000100_sales_orders.sql): Supply Chain Settings turn it on;
// an invoice takes what an order still has pending; an order is marked delivered (no stock moves) and closed by hand.

/// Supply Chain Settings' Sales Order into Sales Invoice: on or off, and its rules.
class SupplyChainSettings {
  const SupplyChainSettings({
    this.salesOrders = false,
    this.customerOnly = true,
    this.mandatory = false,
    this.cannotExceed = true,
    this.tolerance = 0,
    this.canEdit = false,
  });

  factory SupplyChainSettings.fromJson(Map<String, dynamic> j) => SupplyChainSettings(
        salesOrders: j['salesOrders'] == true,
        customerOnly: j['customerOnly'] != false,
        mandatory: j['mandatory'] == true,
        cannotExceed: j['cannotExceed'] != false,
        tolerance: (j['tolerance'] as num?)?.toDouble() ?? 0,
        canEdit: j['canEdit'] == true,
      );

  /// Sales Orders are made, and invoices are made from them.
  final bool salesOrders;

  /// An invoice takes only its own customer's orders.
  final bool customerOnly;

  /// Every invoice line comes from an order.
  final bool mandatory;

  /// An invoice takes no more than an order line has pending, plus [tolerance].
  final bool cannotExceed;
  final double tolerance;

  /// The signed-in user may change these settings.
  final bool canEdit;

  SupplyChainSettings copyWith({bool? salesOrders, bool? customerOnly, bool? mandatory, bool? cannotExceed, double? tolerance}) => SupplyChainSettings(
        salesOrders: salesOrders ?? this.salesOrders,
        customerOnly: customerOnly ?? this.customerOnly,
        mandatory: mandatory ?? this.mandatory,
        cannotExceed: cannotExceed ?? this.cannotExceed,
        tolerance: tolerance ?? this.tolerance,
        canEdit: canEdit,
      );

  Map<String, dynamic> toJson() =>
      {'salesOrders': salesOrders, 'customerOnly': customerOnly, 'mandatory': mandatory, 'cannotExceed': cannotExceed, 'tolerance': tolerance};
}

DateTime? _date(Object? v) => v == null ? null : DateTime.tryParse('$v');
double _d(Object? v) => (v as num?)?.toDouble() ?? 0;
int _i(Object? v) => (v as num?)?.toInt() ?? 0;

/// An order line with quantity still to invoice.
class PendingOrderLine {
  PendingOrderLine.fromJson(Map<String, dynamic> j)
      : link = _i(j['link']),
        orderId = _i(j['hid']),
        orderNo = '${j['vno'] ?? ''}'.trim(),
        date = _date(j['fdate']) ?? DateTime(1900),
        partyId = _i(j['party']),
        customer = '${j['customer'] ?? ''}'.trim(),
        productId = _i(j['product']),
        productName = '${j['product_name'] ?? ''}'.trim(),
        unitId = _i(j['unit']),
        taxId = _i(j['tax']),
        rate = _d(j['rate']),
        ordered = _d(j['ordered']),
        pending = _d(j['pending']),
        entries = {for (final e in (j['entries'] as Map? ?? const {}).entries) '${e.key}': (e.value as num).toDouble()},
        customerOrderNo = '${j['order_no'] ?? ''}'.trim(),
        customerOrderDate = _date(j['order_date']),
        lineValue = _d(j['line_value']);

  /// The order line's link id: the invoice line made from it holds it.
  final int link;
  final int orderId;
  final String orderNo;
  final DateTime date;
  final int partyId;
  final String customer;
  final int productId;
  final String productName;
  final int unitId, taxId;
  final double rate, ordered, pending;

  /// Discount / packing / freight % as ordered.
  final Map<String, double> entries;

  /// The order's Customer Order No and Date (an invoice made from it takes them).
  final String customerOrderNo;
  final DateTime? customerOrderDate;

  /// The whole line's value as ordered, tax and discount in (an older server: quantity × rate).
  final double lineValue;

  /// What is still pending, valued as ordered: its share of the line's value.
  double get pendingValue => ordered <= 0 ? pending * rate : (lineValue > 0 ? lineValue : ordered * rate) * pending / ordered;

  double get orderedValue => lineValue > 0 ? lineValue : ordered * rate;
}

/// The Customer Order No and Date an invoice made from [lines] takes: their orders' numbers (each once) and the first
/// order's date; ('', null) when none has one.
(String, DateTime?) customerOrderOf(Iterable<PendingOrderLine> lines) {
  final withNo = lines.where((l) => l.customerOrderNo.isNotEmpty).toList();
  if (withNo.isEmpty) return ('', null);
  final nos = {for (final l in withNo) l.customerOrderNo}.join(', ');
  return (nos.length > 100 ? nos.substring(0, 100) : nos, withNo.first.customerOrderDate);
}

/// A Sales Order with how far it is invoiced.
class SalesOrderRow {
  SalesOrderRow.fromJson(Map<String, dynamic> j)
      : id = _i(j['hid']),
        number = '${j['vno'] ?? ''}'.trim(),
        date = _date(j['fdate']) ?? DateTime(1900),
        partyId = _i(j['party']),
        customer = '${j['customer'] ?? ''}'.trim(),
        net = _d(j['net']),
        ordered = _d(j['ordered']),
        invoiced = _d(j['invoiced']),
        pending = _d(j['pending']),
        status = SalesOrderStatus.of('${j['status'] ?? ''}'),
        delivered = j['delivered'] == true,
        deliveredOn = _date(j['delivered_on']),
        closedOn = _date(j['closed_on']),
        invoices = '${j['invoices'] ?? ''}'.trim();

  final int id;
  final String number;
  final DateTime date;
  final int partyId;
  final String customer;
  final double net, ordered, invoiced, pending;
  final SalesOrderStatus status;
  final bool delivered;
  final DateTime? deliveredOn, closedOn;

  /// The invoices made from it ("12, 15").
  final String invoices;

  /// Something is left to invoice and the order is not closed.
  bool get canInvoice => status == SalesOrderStatus.open || status == SalesOrderStatus.part;
}

/// Open (nothing invoiced), part invoiced, fully invoiced, or closed by hand.
enum SalesOrderStatus {
  open('open', 'Open'),
  part('part', 'Part invoiced'),
  invoiced('invoiced', 'Invoiced'),
  closed('closed', 'Closed');

  const SalesOrderStatus(this.key, this.label);

  final String key, label;

  static SalesOrderStatus of(String key) => values.where((v) => v.key == key).firstOrNull ?? open;
}

class SalesOrderRepository {
  SalesOrderRepository(this._db);

  final CompanyScopedDb _db;

  /// Off on an older server (without the settings).
  Future<SupplyChainSettings> settings() async =>
      SupplyChainSettings.fromJson(Map<String, dynamic>.from(await _db.rpc<dynamic>('supply_chain_settings') as Map));

  Future<RpcResult> saveSettings(SupplyChainSettings s) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_supply_chain_settings', params: {'p_input': s.toJson()}));

  Future<List<SalesOrderRow>> orders(Period p) async {
    final raw = await _db.rpc<dynamic>('report_sales_orders', params: {'p_from': isoDate(p.from), 'p_to': isoDate(p.to)}) as List? ?? const [];
    return [for (final r in raw) SalesOrderRow.fromJson(Map<String, dynamic>.from(r as Map))];
  }

  /// Lines still to invoice: a customer's ([partyId] 0: everyone's) or one order's, the invoice [excludeId] being
  /// edited counting its own lines as pending again.
  Future<List<PendingOrderLine>> pending({int partyId = 0, int excludeId = 0, int orderId = 0}) async {
    final raw = await _db.rpc<dynamic>('sales_order_pending', params: {'p_party': partyId, 'p_exclude': excludeId, 'p_order': orderId}) as List? ?? const [];
    return [for (final r in raw) PendingOrderLine.fromJson(Map<String, dynamic>.from(r as Map))];
  }

  /// deliver, undeliver, close, reopen.
  Future<RpcResult> setState(int orderId, String action) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('set_sales_order_state', params: {'p_hid': orderId, 'p_action': action}));
}

final salesOrderRepositoryProvider = Provider<SalesOrderRepository>((ref) => SalesOrderRepository(ref.watch(companyDbProvider)));

/// The company's Supply Chain Settings (off when they cannot be read); invalidate after a change.
final supplyChainProvider = FutureProvider<SupplyChainSettings>((ref) async {
  try {
    return await ref.watch(salesOrderRepositoryProvider).settings();
  } catch (_) {
    return const SupplyChainSettings();
  }
});

/// Invoice lines from order lines, [quantities] by link (else the pending quantity): the product and its unit from the
/// Product Master, the rate, tax and discounts as ordered.
Future<List<DraftLine>> linesFromOrders(ProductRepository products, List<PendingOrderLine> picked, {Map<int, double> quantities = const {}}) async {
  if (picked.isEmpty) return const [];
  final found = await products.forLines([for (final p in picked) p.productId]);
  return [
    for (final p in picked)
      if (found[p.productId] case final product?)
        DraftLine(
          product: MasterOption(id: product.id, name: product.name),
          unit: product.units.where((u) => u.id == p.unitId).firstOrNull ?? product.units.firstOrNull,
          quantity: quantities[p.link] ?? p.pending,
          rate: p.rate,
          taxId: p.taxId,
          entries: {...p.entries},
        )
          ..link = p.link
          ..linkOrder = p.orderNo,
  ];
}
