import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../features/audit/audit_report_screen.dart';
import '../features/auth/application/auth_providers.dart';
import '../features/admin/ai_settings_screen.dart';
import '../features/admin/companies_screen.dart';
import '../features/admin/company_data_screen.dart';
import '../features/admin/mail_settings_screen.dart';
import '../features/admin/storage_backup_screen.dart';
import '../features/admin/terms_acceptances_screen.dart';
import '../features/mail/mail_screens.dart';
import '../features/company/presentation/company_details_screen.dart';
import '../features/company/presentation/inventory_settings_screen.dart';
import '../features/company/presentation/language_screen.dart';
import '../features/masters/presentation/account_screens.dart';
import '../features/masters/presentation/bank_screens.dart';
import '../features/masters/presentation/city_screens.dart';
import '../features/masters/presentation/payment_term_screens.dart';
import '../features/masters/presentation/product_screens.dart';
import '../features/masters/presentation/unit_screens.dart';
import '../features/pos/pos_reports.dart';
import '../features/pos/pos_screen.dart';
import '../features/pos/pos_settings_screen.dart';
import '../features/reminders/application/reminder_providers.dart';
import '../features/reminders/presentation/reminder_screens.dart';
import '../features/reports/presentation/ai_reports_screens.dart';
import '../features/reports/presentation/cash_bank_book_screen.dart';
import '../features/reports/presentation/day_book_screen.dart';
import '../features/reports/presentation/financial_screens.dart';
import '../features/reports/presentation/master_reports_screen.dart';
import '../features/reports/presentation/sales_analysis_screen.dart';
import '../features/reports/presentation/stock_summary_screen.dart';
import '../features/reports/presentation/voucher_report_screen.dart';
import '../features/security/rights.dart';
import '../features/security/users_screens.dart';
import '../features/subscription/payment_report_screen.dart';
import '../features/subscription/subscription_screens.dart';
import '../features/support/support_screens.dart';
import '../features/sales_orders/sales_order_screens.dart';
import '../features/transactions/domain/voucher_types.dart';
import '../features/transactions/presentation/voucher_form_screen.dart';
import '../core/settings/company_settings.dart';
import '../features/transactions/presentation/account_mode_screen.dart';

/// Every place the home shell leads to, in one list: the Entries, Reports and More tabs, the quick entries and the
/// menu search all read it.

/// A voucher type's icon and colour, wherever it shows.
(IconData, Color) voucherLook(VoucherType t) => switch (t.index) {
      3000 => (Icons.receipt_long_outlined, const Color(0xFF16A34A)),
      4101 => (Icons.point_of_sale, const Color(0xFF059669)),
      1 => (Icons.shopping_cart_outlined, const Color(0xFFEA580C)),
      101 => (Icons.assignment_return_outlined, const Color(0xFF0D9488)),
      3101 => (Icons.undo_outlined, const Color(0xFFD97706)),
      3201 => (Icons.request_quote_outlined, const Color(0xFF0284C7)),
      3301 => (Icons.assignment_outlined, const Color(0xFF4F46E5)),
      3401 => (Icons.local_shipping_outlined, const Color(0xFF9333EA)),
      701 => (Icons.south_west, const Color(0xFF2563EB)),
      3701 => (Icons.north_east, const Color(0xFFDC2626)),
      3801 => (Icons.payments_outlined, const Color(0xFFB45309)),
      3901 => (Icons.swap_vert, const Color(0xFF7C3AED)),
      4201 => (Icons.flag_outlined, const Color(0xFF475569)),
      201 => (Icons.inventory_outlined, const Color(0xFF0891B2)),
      301 => (Icons.add_box_outlined, const Color(0xFF65A30D)),
      1001 => (Icons.indeterminate_check_box_outlined, const Color(0xFFBE123C)),
      901 => (Icons.note_alt_outlined, const Color(0xFF0D9488)),
      4001 => (Icons.note_alt_outlined, const Color(0xFFD97706)),
      _ => (Icons.description_outlined, const Color(0xFF4F46E5)),
    };

void push(BuildContext context, Widget screen) => Navigator.of(context).push(MaterialPageRoute(builder: (_) => screen));

/// A new voucher of [t], straight into its form (POS: the POS screen).
Future<void> newVoucher(BuildContext context, VoucherType t) =>
    Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => t == VoucherTypes.pos ? const PosScreen() : VoucherFormScreen(type: t)));

/// One way into a screen: a register, a report, a master, a setting.
class MenuItem {
  const MenuItem(this.title, this.icon, this.open, {this.subtitle, this.color, this.key, this.rights = const [], this.managersOnly = false});

  final String title;
  final IconData icon;
  final String? subtitle;
  final Color? color;
  final Key? key;
  final void Function(BuildContext context) open;

  /// The rights items any one of which shows it (View); none: everyone.
  final List<String> rights;

  /// Only owners and admins (users and roles).
  final bool managersOnly;

  bool allowedFor(Access a) => managersOnly ? a.all : rights.isEmpty || rights.any(a.can);
}

/// A heading and what is under it.
class MenuSection<T> {
  const MenuSection(this.title, this.icon, this.color, this.items, {this.key});

  final String title;
  final IconData icon;
  final Color color;
  final List<T> items;
  final Key? key;
}

/// The entries the app makes, by the web's menus.
const entrySections = [
  MenuSection('Sales', Icons.point_of_sale_outlined, Color(0xFF16A34A),
      [VoucherTypes.salesInvoice, VoucherTypes.pos, VoucherTypes.salesReturn, VoucherTypes.estimation, VoucherTypes.salesOrder, VoucherTypes.deliveryNote]),
  MenuSection('Purchase', Icons.shopping_cart_outlined, Color(0xFFEA580C), [VoucherTypes.purchaseBill, VoucherTypes.purchaseReturn]),
  MenuSection('Cash & Bank', Icons.account_balance_outlined, Color(0xFF2563EB),
      [VoucherTypes.receipt, VoucherTypes.payment, VoucherTypes.pettyCash, VoucherTypes.journal, VoucherTypes.openingBalance]),
  MenuSection('Inventory', Icons.inventory_2_outlined, Color(0xFF0891B2), [VoucherTypes.openingStock, VoucherTypes.stockExcess, VoucherTypes.stockShortage]),
];

MenuItem register(VoucherType t) =>
    MenuItem(VoucherTypes.registerTitle(t), voucherLook(t).$1, (c) => push(c, VoucherReportScreen(type: t)), color: voucherLook(t).$2, rights: [registerRight(t)]);

/// A voucher type the user may open (View, or Add to make one).
bool canEnter(Access a, VoucherType t) => a.canOpen(voucherRight(t));

final dayBook = MenuItem('Day Book', Icons.menu_book_outlined, (c) => push(c, const DayBookScreen()), subtitle: 'Every voucher, day by day', rights: const ['Day Book']);
final cashBook = MenuItem('Cash Book', Icons.payments_outlined, (c) => push(c, const CashBankBookScreen(bank: false)),
    subtitle: 'Cash accounts: receipts, payments, balance daily / monthly', key: const Key('menu-cash-book'), rights: const ['Ledger Report', 'Day Book']);
final bankBook = MenuItem('Bank Book', Icons.account_balance_outlined, (c) => push(c, const CashBankBookScreen(bank: true)),
    subtitle: 'Bank accounts: deposits, withdrawals, balance daily / monthly', key: const Key('menu-bank-book'), rights: const ['Ledger Report', 'Day Book']);
final ledger = MenuItem('Ledger', Icons.account_balance_wallet_outlined, (c) => push(c, const LedgerScreen()),
    subtitle: 'An account\'s entries and balance', rights: const ['Ledger Report']);
final outstanding = MenuItem('Bill Outstanding', Icons.pending_actions_outlined, (c) => push(c, const OutstandingScreen()),
    subtitle: 'Receivables and payables, bill-wise or summary', rights: const ['Receivables', 'Payables']);
final stockSummary = MenuItem('Stock Summary', Icons.warehouse_outlined, (c) => push(c, const StockSummaryScreen()),
    subtitle: 'Opening, received, issued and balance with values', rights: const ['Stock Summary Report']);
final stockLedger = MenuItem('Stock Ledger', Icons.timeline_outlined, (c) => push(c, const StockLedgerScreen()),
    subtitle: 'Movements of each product, running balance and value', rights: const ['Stock Ledger Report']);
final posBills = MenuItem('POS Bills', Icons.point_of_sale, (c) => push(c, const PosBillsScreen()),
    subtitle: 'Every POS bill, with taxes or inclusive, and how it was paid', color: const Color(0xFF059669), rights: const ['POS Report', 'Pos']);
final suspendedPosBills = MenuItem('Suspended POS Bills', Icons.pause_circle_outline, (c) => push(c, const PosBillsScreen(suspended: true)),
    subtitle: 'Bills kept out of the accounts: approve, print or delete', color: const Color(0xFFD97706), rights: const ['POS Report', 'Pos'],
    key: const Key('menu-suspended-pos'));
final posCollection = MenuItem('POS Collection', Icons.account_balance_wallet_outlined, (c) => push(c, const PosCollectionScreen()),
    subtitle: "Today's collection: Cash, UPI, Card, Others", color: const Color(0xFF059669), rights: const ['POS Report', 'Pos']);
final posPoints = MenuItem('POS Points Register', Icons.loyalty_outlined, (c) => push(c, const PosPointsScreen()),
    subtitle: 'Top customers by loyalty points: earned, used and balance', color: const Color(0xFF059669), rights: const ['POS Report', 'Pos'],
    key: const Key('menu-pos-points'));
final posSettings = MenuItem('POS Settings', Icons.point_of_sale_outlined, (c) => push(c, const PosSettingsScreen()),
    subtitle: 'Payment accounts, loyalty points, rates with tax', rights: const ['Pos']);

final pendingSalesOrders = MenuItem('Pending Sales Orders', Icons.pending_actions_outlined, (c) => push(c, const PendingSalesOrdersScreen()),
    subtitle: 'What open orders still have to invoice: line, order, customer or product-wise', color: const Color(0xFF4F46E5),
    key: const Key('menu-pending-orders'), rights: const ['Sales Order']);

final pendingDelivery = MenuItem('Pending Delivery', Icons.local_shipping_outlined, (c) => push(c, const PendingDeliveryScreen()),
    subtitle: 'Sales Orders not yet delivered: order or customer-wise, with value and days waiting', color: const Color(0xFFD97706),
    key: const Key('menu-pending-delivery'), rights: const ['Sales Order']);

final salesAnalysis = MenuItem('Sales Analysis', Icons.insights_outlined, (c) => push(c, const SalesAnalysisScreen()),
    subtitle: 'Top products by value and quantity, profit, groups, least selling, with graphs', color: const Color(0xFF16A34A),
    key: const Key('menu-sales-analysis'), rights: const ['Sales Report', 'POS Report', 'Pos']);

final profitAndLoss =
    MenuItem('Profit & Loss', Icons.trending_up, (c) => push(c, const ProfitAndLossScreen()), subtitle: 'Income, expenses and the net', rights: const ['Profit & Loss']);

/// Reports › Masters: a group's accounts / products with every detail.
final accountList = MenuItem('Account List', Icons.people_alt_outlined, (c) => push(c, const MasterReportScreen(kind: MasterReportKind.account)),
    subtitle: 'Group-wise: every account with address, mobile, GSTIN, credit', color: const Color(0xFF7C3AED),
    key: const Key('menu-account-list'), rights: const ['Account Master']);
final productList = MenuItem('Product List', Icons.inventory_2_outlined, (c) => push(c, const MasterReportScreen(kind: MasterReportKind.product)),
    subtitle: 'Group-wise: every product with HSN, tax, unit, rates', color: const Color(0xFF0891B2),
    key: const Key('menu-product-list'), rights: const ['Product Master']);

/// AI Reports: findings in plain words from the company's own figures (features/reports/domain/ai_reports.dart).
final aiReports = [
  MenuItem('Sales Forecasting', Icons.trending_up, (c) => push(c, const SalesForecastScreen()),
      subtitle: 'Sales of the coming months from the trend and season, best weekdays', color: aiColor, key: const Key('menu-ai-forecast'),
      rights: const ['Sales Report', 'POS Report', 'Pos']),
  MenuItem('Business Health', Icons.monitor_heart_outlined, (c) => push(c, const BusinessHealthScreen()),
      subtitle: 'A score out of 100: growth, profit, expenses, collections, cash', color: aiColor, key: const Key('menu-ai-health'),
      rights: const ['Profit & Loss']),
  MenuItem('Expense Analysis', Icons.pie_chart_outline, (c) => push(c, const ExpenseAnalysisScreen()),
      subtitle: 'Where the money goes, what rose, unusual months, savings', color: aiColor, key: const Key('menu-ai-expenses'),
      rights: const ['Profit & Loss', 'Ledger Report']),
  MenuItem('Abnormal Transactions', Icons.gpp_maybe_outlined, (c) => push(c, const AbnormalTransactionsScreen()),
      subtitle: 'Unusual amounts, duplicates, cash limits, below cost, back-dated, deleted', color: aiColor,
      key: const Key('menu-ai-anomaly'), rights: const ['Day Book']),
  MenuItem('Customer Insights', Icons.groups_2_outlined, (c) => push(c, const CustomerInsightsScreen()),
      subtitle: 'Champions, customers at risk of leaving, slow payers, who buys next', color: aiColor,
      key: const Key('menu-ai-customers'), rights: const ['Sales Report', 'Receivables']),
  MenuItem('Smart Stock Reorder', Icons.inventory_outlined, (c) => push(c, const StockReorderScreen()),
      subtitle: 'What runs out when, what to order, dead and excess stock', color: aiColor,
      key: const Key('menu-ai-reorder'), rights: const ['Stock Summary Report']),
];

/// The reports, by the web's menus. Trial Balance and Balance Sheet are hidden for now (financial_screens.dart keeps them).
final reportSections = [
  MenuSection('Sales', Icons.point_of_sale_outlined, const Color(0xFF16A34A), [
    salesAnalysis,
    posCollection,
    posBills,
    suspendedPosBills,
    posPoints,
    pendingSalesOrders,
    pendingDelivery,
    for (final t in const [VoucherTypes.salesInvoice, VoucherTypes.salesReturn, VoucherTypes.creditNoteFinance, VoucherTypes.estimation, VoucherTypes.deliveryNote])
      register(t),
  ]),
  MenuSection('Purchase', Icons.shopping_cart_outlined, const Color(0xFFEA580C), [
    for (final t in const [VoucherTypes.purchaseBill, VoucherTypes.purchaseReturn, VoucherTypes.debitNoteFinance]) register(t),
  ]),
  MenuSection('Cash & Bank', Icons.account_balance_outlined, const Color(0xFF2563EB), [
    dayBook,
    cashBook,
    bankBook,
    ledger,
    outstanding,
    for (final t in const [VoucherTypes.receipt, VoucherTypes.payment, VoucherTypes.pettyCash, VoucherTypes.journal, VoucherTypes.openingBalance]) register(t),
  ]),
  MenuSection('Inventory', Icons.inventory_2_outlined, const Color(0xFF0891B2), [
    stockSummary,
    stockLedger,
    for (final t in const [VoucherTypes.openingStock, VoucherTypes.stockExcess, VoucherTypes.stockShortage]) register(t),
  ]),
  MenuSection('Accounts', Icons.analytics_outlined, const Color(0xFF475569), [profitAndLoss]),
  MenuSection('Masters', Icons.folder_copy_outlined, const Color(0xFF7C3AED), [accountList, productList], key: const Key('section-master-reports')),
  MenuSection('AI Reports', Icons.auto_awesome, aiColor, aiReports, key: const Key('section-ai-reports')),
];

/// The home screen's report shortcuts.
final favouriteReports = [posCollection, salesAnalysis, dayBook, register(VoucherTypes.salesInvoice), outstanding, ledger, stockSummary, profitAndLoss];

final masters = [
  MenuItem('Accounts', Icons.people_alt_outlined, (c) => push(c, const AccountsScreen()), subtitle: 'Customers, suppliers, ledgers', color: const Color(0xFF7C3AED), rights: const ['Account Master']),
  MenuItem('Products', Icons.inventory_2_outlined, (c) => push(c, const ProductsScreen()), subtitle: 'Items, rates, stock', color: const Color(0xFF0891B2), rights: const ['Product Master']),
  MenuItem('Cities', Icons.location_city_outlined, (c) => push(c, const CitiesScreen()), subtitle: 'City, state, country', color: const Color(0xFF0D9488), rights: const ['City Master']),
  MenuItem('Payment Terms', Icons.event_available_outlined, (c) => push(c, const PaymentTermsScreen()), subtitle: 'Credit days', color: const Color(0xFFD97706), rights: const ['Payment Terms']),
  MenuItem('Units', Icons.straighten_outlined, (c) => push(c, const UnitsScreen()), subtitle: 'Nos, Kgs, boxes', color: const Color(0xFF475569), rights: const ['Unit Master']),
  MenuItem('Banks', Icons.account_balance_outlined, (c) => push(c, const BanksScreen()), subtitle: 'Bank accounts, printed on invoices', color: const Color(0xFF15803D), rights: const ['Bank Master']),
  MenuItem('Reminders', Icons.alarm_outlined, (c) {
    final container = ProviderScope.containerOf(c);
    Navigator.of(c).push(MaterialPageRoute(builder: (_) => const RemindersScreen())).then((_) => container.invalidate(dueRemindersProvider));
  }, subtitle: 'Dates to remember', color: const Color(0xFFDC2626), rights: const ['Reminder']),
];

final companyItems = [
  MenuItem('Users', Icons.group_outlined, (c) => push(c, const UsersScreen()),
      subtitle: 'Who signs in: user names, e-mails, roles', managersOnly: true, key: const Key('menu-users')),
  MenuItem('Roles & rights', Icons.badge_outlined, (c) => push(c, const RolesScreen()),
      subtitle: 'What each role may see and do', managersOnly: true, key: const Key('menu-roles')),
  MenuItem('Company details', Icons.storefront_outlined, (c) => push(c, const CompanyDetailsScreen()), subtitle: 'Logo, name, address, state, GSTIN', managersOnly: true),
  posSettings,
  MenuItem('Inventory Settings', Icons.tune, (c) => push(c, const InventorySettingsScreen()),
      subtitle: 'Negative stock check, decimals, warehouse stock', rights: const ['InventorySettings']),
  MenuItem('Supply Chain Settings', Icons.alt_route, (c) => push(c, const SupplyChainSettingsScreen()),
      subtitle: 'Sales Orders: invoice what is pending, deliver, close', rights: const ['Transaction Settings'], key: const Key('menu-supply-chain')),
  MenuItem('Sales A/c settings', Icons.account_tree_outlined, (c) => push(c, const AccountModeScreen()),
      subtitle: 'Sales / Purchase A/c on the header, on each line, or hidden', rights: const ['Transaction Settings'], key: const Key('menu-account-mode')),
  MenuItem('E-mail settings', Icons.alternate_email, (c) => push(c, const MailSettingsListScreen()),
      subtitle: 'Voucher-wise: mail to the customer, Gmail, ask before sending', managersOnly: true, key: const Key('menu-voucher-mail')),
  MenuItem('Mails not sent', Icons.schedule_send_outlined, (c) => push(c, const OpenMailsScreen()),
      subtitle: 'Vouchers whose mail is still to go', key: const Key('menu-open-mails')),
  MenuItem('Audit Report', Icons.manage_search, (c) => push(c, const AuditReportScreen()),
      subtitle: 'Who added, changed, deleted or viewed what, and when', managersOnly: true, key: const Key('menu-audit')),
];

final languageItem = MenuItem('Language', Icons.translate, (c) => push(c, const LanguageScreen()));

final supportItem = MenuItem('Help & support', Icons.support_agent, (c) => push(c, const SupportScreen()),
    subtitle: 'Ask the AI assistant, or e-mail us', color: const Color(0xFF0284C7), key: const Key('menu-support'));

final adminItems = [
  MenuItem('Companies', Icons.apartment_outlined, (c) => push(c, const CompaniesScreen()),
      subtitle: 'Every company: owner, plan, trial; change the trial end date', key: const Key('menu-companies')),
  MenuItem('Payments', Icons.currency_rupee, (c) => push(c, const PaymentsAdminScreen()), subtitle: 'Approve plan payments; where payments go'),
  MenuItem('Payment Report', Icons.receipt_long_outlined, (c) => push(c, const PaymentReportScreen()),
      subtitle: 'Every plan payment companies sent, with all its details', key: const Key('menu-payment-report')),
  MenuItem('E-mail alerts', Icons.mark_email_unread_outlined, (c) => push(c, const MailSettingsScreen()),
      subtitle: 'A mail when a company signs up or pays', key: const Key('menu-mail')),
  MenuItem('AI assistant', Icons.auto_awesome, (c) => push(c, const AiSettingsScreen()),
      subtitle: "OpenRouter key and model for the customers' assistant; support e-mail", key: const Key('menu-ai')),
  MenuItem('Accepted terms', Icons.verified_user_outlined, (c) => push(c, const TermsAcceptancesScreen()),
      subtitle: 'Who accepted the terms of use, when and on what phone', key: const Key('menu-terms')),
];

/// Company data's deletes belong to this sign-in alone (app.require_admin_target), not every platform administrator.
const dataOwnerEmail = 'bhav2selva@gmail.com';

final companyDataItem = MenuItem('Company data', Icons.delete_sweep_outlined, (c) => push(c, const CompanyDataScreen()),
    subtitle: 'Delete or block / unblock companies', key: const Key('menu-company-data'));

final storageBackupItem = MenuItem('Storage & backup', Icons.storage_outlined, (c) => push(c, const StorageBackupScreen()),
    subtitle: 'Supabase space left; back up every company or one', key: const Key('menu-storage'));

/// The Administrator section for the signed-in user: Company data and Storage & backup only for [dataOwnerEmail].
List<MenuItem> adminItemsFor(WidgetRef ref) => [
      ...adminItems,
      if ((ref.read(authRepositoryProvider).currentUser?.email ?? '').trim().toLowerCase() == dataOwnerEmail) ...[storageBackupItem, companyDataItem],
    ];

/// The voucher types on the home screen's Quick entry, the company's (saved on the server): one tap to a new voucher.
class QuickEntriesController extends CompanySettingController<List<VoucherType>> {
  static const max = 8;
  static const usual = [VoucherTypes.salesInvoice, VoucherTypes.receipt, VoucherTypes.purchaseBill, VoucherTypes.payment];

  @override
  String get key => 'quickEntries';
  @override
  String get legacyKey => 'home.quickEntries';
  @override
  List<VoucherType> get defaults => usual;

  /// Every type Quick entry can hold: the Entries tab's (POS Sales too, which VoucherTypes.all leaves out).
  static final _pickable = {for (final s in entrySections) for (final t in s.items) t.index: t, for (final t in VoucherTypes.all) t.index: t};

  static List<VoucherType> _of(Iterable<int> indexes) => [for (final i in indexes) ?_pickable[i]];

  @override
  List<VoucherType> decode(Object? json) => _of((json as List).map((e) => e is int ? e : int.tryParse('$e')).whereType<int>());
  @override
  Object? encode(List<VoucherType> value) => [for (final t in value) t.index];

  @override
  List<VoucherType>? readLegacy(SharedPreferences prefs) {
    final saved = prefs.getStringList(legacyKey);
    return saved == null ? null : _of(saved.map(int.tryParse).whereType<int>());
  }

  @override
  Future<void> writeLegacy(SharedPreferences prefs, List<VoucherType> value) =>
      prefs.setStringList(legacyKey, [for (final t in value) '${t.index}']);

  bool contains(VoucherType t) => state.any((s) => s.index == t.index);

  /// Adds [t] at the end, or takes it off; false when Quick entry is full.
  Future<bool> toggle(VoucherType t) async {
    if (contains(t)) return save(state.where((s) => s.index != t.index).toList()).then((_) => true);
    if (state.length >= max) return false;
    await save([...state, t]);
    return true;
  }

  @override
  Future<void> save(List<VoucherType> value) => super.save(value.take(max).toList());
}

final quickEntriesProvider = NotifierProvider<QuickEntriesController, List<VoucherType>>(QuickEntriesController.new);
