import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../company/application/company_providers.dart';
import '../sales_orders/sales_orders.dart';
import '../transactions/domain/voucher_types.dart';

// Rights as the desktop and the web keep them (Manishee.Domain/Security/RightsCatalog.cs): a role holds
// "Item,action" entries; app.has_right() checks them in every save. The phone adds the items it has that the
// catalogue lacks (Opening Balance, Day Book, Profit & Loss); the desktop ignores entries it does not know.

class RightOption {
  const RightOption(this.token, this.label);

  final String token, label;
}

class RightItem {
  const RightItem(this.name, this.options);

  final String name;
  final List<RightOption> options;
}

class RightSection {
  const RightSection(this.name, this.items);

  final String name;
  final List<RightItem> items;
}

const rightView = RightOption('view', 'View');
const rightAdd = RightOption('add', 'Add');
const rightEdit = RightOption('edit', 'Edit');
const rightDelete = RightOption('delete', 'Delete');
const rightAddGroup = RightOption('addgrp', 'Add Group');
const rightDeleteGroup = RightOption('delgrp', 'Delete Group');
const rightMove = RightOption('move', 'Move');
const rightDetailedSearch = RightOption('dsearch', 'Detailed Search');
const rightCustomize = RightOption('customize', 'Add Fields');
const rightNegativeStock = RightOption('alownegativestock', 'Allow Negative Stock');
const rightPrint = RightOption('print', 'Print');
const rightSuspend = RightOption('suspend', 'Suspend');
const rightUserControl = RightOption('allowusercontrol', 'Own Numbers');

const _treeMaster = [rightView, rightAdd, rightEdit, rightDelete, rightAddGroup, rightDeleteGroup, rightMove, rightDetailedSearch, rightCustomize];
const _master = [rightView, rightAdd, rightEdit, rightDelete];
const _viewOnly = [rightView];
const _voucher = [rightView, rightAdd, rightEdit, rightDelete, rightNegativeStock, rightPrint, rightSuspend, rightUserControl];

List<RightItem> _items(List<String> names, List<RightOption> options) => [for (final n in names) RightItem(n, options)];

const _treeMasters = {'Account Master', 'Shipto Master', 'Product Master', 'Costcenter Master', 'Warehouse Master'};

final rightSections = <RightSection>[
  RightSection('Master', [
    for (final n in const [
      'Account Master', 'Product Master', 'City Master', 'Unit Master', 'Payment Terms', 'Reminder', 'Shipto Master', 'Costcenter Master',
      'Warehouse Master', 'Tax Master', 'Product Price Book', 'Price Book Rate', 'Sales Price Book', 'Currency Master', 'Area Master',
      'Sales Man Master', 'Bank Master', 'Barcode Settings',
    ])
      RightItem(n, _treeMasters.contains(n) ? _treeMaster : _master),
  ]),
  RightSection('Sales', _items(const ['Sales Invoice', 'Sales Return', 'Credit Note', 'Estimation', 'Delivery Note', 'Sales Order', 'Sales Quotation', 'Pos'], _voucher)),
  RightSection('Purchase', _items(const ['Purchase Bill', 'Purchase Return', 'Debit Note', 'Purchase Order', 'Good Received Note'], _voucher)),
  RightSection('Cash And Bank', _items(const ['Receipt', 'Payment', 'Petty Cash', 'Journal', 'Opening Balance', 'Contra'], _voucher)),
  RightSection('Stock', _items(const ['Opening Stock', 'Stock Excess', 'Stock Shortage'], _voucher)),
  RightSection('Report', _items(const [
    'Sales Report', 'POS Report', 'Sales Return Report', 'Credit Note Report', 'Estimation Report', 'Delivery Note Report', 'Purchase Bill Report',
    'Purchase Return Report', 'Debit Note Report', 'Receipt Report', 'Payment Report', 'Petty Cash Report', 'Journal Report',
    'Opening Balance Report', 'Day Book', 'Ledger Report', 'Receivables', 'Payables', 'Profit & Loss', 'Opening Stock Report',
    'Stock Excess Report', 'Stock Shortage Report', 'Stock Summary Report', 'Stock Ledger Report', 'Stock Reconcilation Report',
    'Sales Order Report', 'Sales Quotation Report', 'Purchase Order Report', 'Good Received Note Report', 'Contra Report',
  ], _viewOnly)),
  RightSection('Company', _items(const ['Edit Company', 'Financial Master', 'New Company', 'Delete Company', 'Backup', 'Restore'], _viewOnly)),
  RightSection('Admin', [
    for (final n in const [
      'InventorySettings', 'FinancialYear Setting', 'Transaction Settings', 'Master Settings', 'Print Settings', 'Users', 'Role', 'Resave Voucher',
      'GST Configuration', 'GST Offline', 'Transaction Import', 'Account Master Import', 'Product Master Import', 'Email Settings', 'WhatsApp',
    ])
      RightItem(n, n == 'Role' ? _master : _viewOnly),
  ]),
];

String entry(String item, String action) => '$item,$action';

/// The rights item of a voucher type (app.voucher_definitions.rights_item).
String voucherRight(VoucherType t) => switch (t.index) {
      3000 => 'Sales Invoice',
      1 => 'Purchase Bill',
      101 => 'Sales Return',
      3101 => 'Purchase Return',
      3201 => 'Estimation',
      3401 => 'Delivery Note',
      701 => 'Receipt',
      3701 => 'Payment',
      3801 => 'Petty Cash',
      3901 => 'Journal',
      4201 => 'Opening Balance',
      201 => 'Opening Stock',
      301 => 'Stock Excess',
      1001 => 'Stock Shortage',
      901 => 'Credit Note',
      4001 => 'Debit Note',
      4101 => 'Pos',
      _ => t.title,
    };

/// The report right of a voucher type's register (the catalogue's Report section).
String registerRight(VoucherType t) => switch (t.index) {
      3000 => 'Sales Report',
      1 => 'Purchase Bill Report',
      4101 => 'POS Report',
      _ => '${voucherRight(t)} Report',
    };

/// What the signed-in user may do in the company (public.my_access).
class Access {
  const Access({this.all = false, this.blocked = false, this.rights = const {}, this.name, this.role, this.userName, this.off = const {}});

  /// The owner, an admin or user 1: everything.
  static const everything = Access(all: true);

  factory Access.fromJson(Map<String, dynamic> j) => Access(
        all: j['all'] == true,
        blocked: j['blocked'] == true,
        rights: {for (final r in (j['rights'] as List? ?? const [])) '$r'},
        name: j['name'] as String?,
        role: j['role'] as String?,
        userName: j['userName'] as String?,
      );

  final bool all, blocked;
  final Set<String> rights;
  final String? name, role, userName;

  /// Rights items the company's settings turn off for everyone (Sales Order while Supply Chain Settings have it off).
  final Set<String> off;

  Access withOff(Set<String> items) => Access(all: all, blocked: blocked, rights: rights, name: name, role: role, userName: userName, off: items);

  bool can(String item, [String action = 'view']) => !off.contains(item) && (all || rights.contains(entry(item, action)));

  /// Opening a list or report needs View; a list with Add also opens (to make one).
  bool canOpen(String item) => can(item) || can(item, 'add');
}

/// The signed-in user's rights in the locked company. Without an answer (an older server), everything shows and
/// the server still checks each save.
final accessProvider = FutureProvider<Access>((ref) async {
  // Sales Orders show only while Supply Chain Settings turn them on.
  final orders = ref.watch(supplyChainProvider.future).then((s) => s.salesOrders, onError: (_) => false);
  Access access;
  try {
    final r = await ref.watch(companyDbProvider).rpc<dynamic>('my_access');
    access = Access.fromJson(Map<String, dynamic>.from(r as Map));
  } catch (_) {
    access = Access.everything;
  }
  return await orders ? access : access.withOff(const {'Sales Order', 'Sales Order Report'});
});

/// The rights now known (everything while loading: the server checks saves).
Access accessOf(WidgetRef ref) => ref.watch(accessProvider).value ?? Access.everything;
