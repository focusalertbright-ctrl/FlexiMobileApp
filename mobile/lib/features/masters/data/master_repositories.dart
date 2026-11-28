import '../../../core/network/network.dart';
import '../../../core/paging.dart';
import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';
import '../domain/master_models.dart';

/// A search text safe inside a PostgREST or() filter: its separators and wildcards removed, wrapped in *...*.
String searchPattern(String query) => '*${query.replaceAll(RegExp(r'[,()*%\\:"]'), ' ').trim()}*';

String _text(Object? v) => '${v ?? ''}'.trim();

/// A page of the Products or Accounts list (public.master_page, migration 20261223000100_master_pages.sql): [size]
/// rows after [after] (null: the first page), in name order; one row more is asked only to know whether another page
/// follows. A page that has not come within [pageTimeout] fails as a slow network, so the list can offer to try again.
Future<ItemPage<MasterOption>> masterPage(CompanyScopedDb db, String kind, String query,
    {PageCursor? after, int size = pageSize, List<int>? types, List<int> except = const []}) async {
  final rows = await db
      .rpc<dynamic>('master_page', params: {
        'p_kind': kind,
        'p_query': query.trim(),
        'p_after_key': after?.key,
        'p_after_id': after?.id,
        'p_limit': size + 1,
        'p_types': types,
        'p_except': except,
      })
      .timeout(pageTimeout, onTimeout: () => throw const SlowNetworkException());
  final read = [
    for (final r in rows as List? ?? const [])
      (
        MasterOption(
          id: (r['id'] as num).toInt(),
          name: _text(r['name']),
          code: _text(r['code']),
          detail: [_text(r['grp']), if (r['inactive'] == true) 'Inactive'].where((s) => s.isNotEmpty).join(' · '),
        ),
        PageCursor('${r['sort_key'] ?? ''}', (r['id'] as num).toInt()),
      ),
  ];
  final page = pageOf(read, size, (last) => last.$2);
  return ItemPage([for (final (option, _) in page.items) option], page.next);
}

/// A master's groups (inactive ones too) by name or code from its list [view]; detail is the group it sits under
/// ([groupColumn]; not for a top group) and Inactive. [tag] is 1 for a group.
/// [types]: only groups of these account types (the Account Master's).
Future<List<MasterOption>> _groupList(CompanyScopedDb db, String view, String groupColumn, String query, int limit, {List<int>? types}) async {
  var q = db.select(view, 'mid, name, code, grpid, $groupColumn, status').eq('grpchk', 1).neq('mid', 0);
  if (types != null) q = q.inFilter('acctype', types);
  if (query.isNotEmpty) {
    final p = searchPattern(query);
    q = q.or('name.ilike.$p,code.ilike.$p');
  }
  final rows = await q.order('name').limit(limit);
  return [
    for (final r in rows)
      MasterOption(id: (r['mid'] as num).toInt(), name: _text(r['name']), code: _text(r['code']), tag: 1,
          detail: [
            if (_text(r[groupColumn]).isNotEmpty && ((r['grpid'] as num?)?.toInt() ?? 0) > 0 && r['grpid'] != r['mid']) 'Under ${_text(r[groupColumn])}',
            if (r['status'] == 'Inactive') 'Inactive',
          ].join(' · ')),
  ];
}

/// What sits directly in group [groupId] of a master's list [view]: its groups first, then its records, by name or
/// code. [tag] is 1 for a group.
/// [types] / [except]: only records and groups of these account types, leaving those ids out (the Account Master's).
Future<List<MasterOption>> _inGroup(CompanyScopedDb db, String view, int groupId, String query, int limit,
    {List<int>? types, List<int> except = const []}) async {
  var q = db.select(view, 'mid, name, code, grpchk, status').eq('grpid', groupId).neq('mid', 0).neq('mid', groupId);
  if (types != null) q = q.inFilter('acctype', types);
  for (final id in except) {
    q = q.neq('mid', id);
  }
  if (query.isNotEmpty) {
    final p = searchPattern(query);
    q = q.or('name.ilike.$p,code.ilike.$p');
  }
  final rows = await q.order('grpchk', ascending: false).order('name').limit(limit);
  return [
    for (final r in rows)
      MasterOption(id: (r['mid'] as num).toInt(), name: _text(r['name']), code: _text(r['code']), tag: (r['grpchk'] as num?)?.toInt() ?? 0,
          detail: [if (r['grpchk'] == 1) 'Group' else _text(r['code']), if (r['status'] == 'Inactive') 'Inactive'].where((s) => s.isNotEmpty).join(' · ')),
  ];
}

/// Reports › Masters (public.master_group_report): every account or product ([kind]) under a group and the groups
/// below it (0: all), in group then name order.
/// [types] / [except]: accounts of these account types only, leaving those ids out.
Future<List<MasterReportRow>> masterGroupReport(CompanyScopedDb db, String kind, int groupId, {List<int>? types, List<int>? except}) async {
  final rows = await db.rpc<dynamic>('master_group_report', params: {
    'p_kind': kind,
    'p_group': groupId,
    'p_types': ?types,
    'p_except': ?except,
  });
  return [for (final r in rows as List? ?? const []) MasterReportRow(Map<String, dynamic>.from(r as Map))];
}

/// Customers, suppliers and every other ledger: the Account Master (fl_customermaster).
class CustomerRepository {
  CustomerRepository(this._db);

  final CompanyScopedDb _db;

  /// The default trading accounts Opening Stock (21) and Closing Stock (22), which the account list does not show.
  static const stockAccounts = [21, 22];

  /// The Accounts list a page at a time: accounts (not groups) by name or code, of [types], leaving [except] out.
  Future<ItemPage<MasterOption>> page(String query, {PageCursor? after, int size = pageSize, List<int>? types, List<int> except = const []}) =>
      masterPage(_db, 'account', query, after: after, size: size, types: types, except: except);

  /// Accounts (not groups) by name or code, optionally of some account types (7 customer, 8 supplier, 9 both) and
  /// leaving some out.
  Future<List<MasterOption>> search(String query, {Set<int>? accountTypes, List<int> except = const [], int limit = 50}) async {
    var q = _db.select('flview_accountmaster', 'mid, name, code, accountgroup, acctype, status').eq('grpchk', 0).neq('mid', 0);
    if (accountTypes != null) q = q.inFilter('acctype', accountTypes.toList());
    for (final id in except) {
      q = q.neq('mid', id);
    }
    if (query.isNotEmpty) q = q.or('name.ilike.${searchPattern(query)},code.ilike.${searchPattern(query)}');
    final rows = await q.order('name').limit(limit);
    return [
      for (final r in rows)
        MasterOption(id: (r['mid'] as num).toInt(), name: _text(r['name']), code: _text(r['code']),
            detail: [_text(r['accountgroup']), if (r['status'] == 'Inactive') 'Inactive'].where((s) => s.isNotEmpty).join(' · ')),
    ];
  }

  /// Account types whose groups the app offers: bank, cash, customer, supplier, customer / supplier, income, expense,
  /// income / expense, purchase, sales and trading.
  static const groupTypes = [4, 5, 7, 8, 9, 13, 14, 15, 16, 17, 18];

  /// The account types a Journal takes (save_voucher, app.journal_accounts): customer, supplier, customer / supplier,
  /// income, expense, income / expense, purchase and sales.
  static const journalTypes = {7, 8, 9, 13, 14, 15, 16, 17};

  /// The active account groups a record can be put under, of [groupTypes]; each carries its account type (tag) and
  /// that type's name (detail).
  Future<List<MasterOption>> groups(String query) async {
    var q = _db.select('flview_accountmaster', 'mid, name, code, type, acctype').eq('grpchk', 1).eq('status', 'Active').inFilter('acctype', groupTypes);
    if (query.isNotEmpty) q = q.ilike('name', searchPattern(query).replaceAll('*', '%'));
    final rows = await q.order('name').limit(50);
    return [
      for (final r in rows)
        MasterOption(id: (r['mid'] as num).toInt(), name: _text(r['name']), code: _text(r['code']), detail: _text(r['type']),
            tag: (r['acctype'] as num?)?.toInt() ?? 0),
    ];
  }

  /// An account's name and state (the place of supply it brings to a voucher).
  Future<MasterOption?> option(int id) async {
    final r = await _db.select('fl_customermaster', 'fmasterid, fname, fcode, fstate').eq('fmasterid', id).maybeSingle();
    return r == null ? null : MasterOption(id: id, name: _text(r['fname']), code: _text(r['fcode']), tag: (r['fstate'] as num?)?.toInt() ?? 0);
  }

  /// A new customer: under Sundry Debtors (18) as type Customer (7), the web's defaults, taxpayer Normal Tax Payer (1)
  /// and business type B2B (1), with their names here, in one round trip. [supplier] true: under Sundry Creditors (9) as
  /// type Supplier (8), for a Purchase Bill, Debit Note or Payment; null: no group or type, the user picks them (the
  /// Account Master's own New account).
  Future<AccountInput> newCustomer({bool? supplier = false}) async {
    final (groupId, typeId) = switch (supplier) { true => (9, 8), false => (18, 7), null => (0, 0) };
    Future<MasterOption?> opt(String table, int id) async {
      final r = await _db.select(table, 'fname').eq('fmasterid', id).neq('fmasterid', 0).maybeSingle();
      return r == null ? null : MasterOption(id: id, name: _text(r['fname']));
    }

    final (group, type, taxpayer, businessType) = await (
      groupId == 0 ? Future<Map<String, dynamic>?>.value() : _db.select('fl_customermaster', 'fname').eq('fmasterid', groupId).eq('fisgrp', 1).maybeSingle(),
      opt('fl_accountype', typeId),
      opt('fl_taxpayer', 1),
      opt('fl_businesstype', 1),
    ).wait;
    return AccountInput(
      // The group search carries its account type (tag), so picking another group still fills in its type.
      parent: group == null ? null : MasterOption(id: groupId, name: _text(group['fname']), detail: type?.name ?? '', tag: type == null ? 0 : typeId),
      accountType: type,
      taxpayer: taxpayer,
      businessType: businessType,
    );
  }

  /// A new expense (Petty Cash's Paid To): under Indirect Expenses with that group's account type (Expense), found by
  /// name since a company loaded from the desktop numbers its groups its own way; taxpayer and business type as for a
  /// customer (not asked for an expense).
  Future<AccountInput> newExpense() async {
    final (base, group) = await (
      newCustomer(supplier: null),
      _db.select('fl_customermaster', 'fmasterid, fname, faccountype').eq('fisgrp', 1).ilike('fname', 'indirect expenses').limit(1).maybeSingle(),
    ).wait;
    if (group == null) return base;
    final typeId = (group['faccountype'] as num?)?.toInt() ?? 0;
    final type = typeId == 0 ? null : await _db.select('fl_accountype', 'fname').eq('fmasterid', typeId).maybeSingle();
    final typeName = type == null ? '' : _text(type['fname']);
    return base
      ..parent = MasterOption(id: (group['fmasterid'] as num).toInt(), name: _text(group['fname']), detail: typeName, tag: type == null ? 0 : typeId)
      ..accountType = type == null ? null : MasterOption(id: typeId, name: typeName);
  }

  Future<AccountInput?> load(int id) async {
    final row = await _db.select('fl_customermaster').eq('fmasterid', id).maybeSingle();
    if (row == null) return null;
    final header = await _db.select('fl_customerheader', 'fstatus').eq('fheaderid', id).maybeSingle();
    Future<String?> name(String table, String idColumn, Object? value, [String nameColumn = 'fname']) async {
      final v = (value as num?)?.toInt() ?? 0;
      if (v == 0) return null;
      final r = await _db.select(table, nameColumn).eq(idColumn, v).maybeSingle();
      return r == null ? null : _text(r[nameColumn]);
    }

    final names = <String, String>{};
    Future<void> put(String key, String table, String column) async {
      final n = await name(table, 'fmasterid', row[column]);
      if (n != null) names['$key:${row[column]}'] = n;
    }

    await Future.wait([
      put('group', 'fl_customermaster', 'fgrpid'), put('accountType', 'fl_accountype', 'faccountype'),
      put('taxpayer', 'fl_taxpayer', 'ftypeoftexpayer'), put('businessType', 'fl_businesstype', 'fbusinesstype'),
      put('city', 'fl_city', 'fcity'), put('state', 'fl_state', 'fstate'), put('country', 'fl_country', 'fcountry'),
      put('paymentTerms', 'fl_paymentterms', 'fpayterms'),
    ]);
    return AccountInput.fromRow({...row, '_active': header == null || header['fstatus'] == 1}, names: names);
  }

  Future<RpcResult> save(AccountInput input) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_account', params: {'p_input': input.toJson()}));

  Future<RpcResult> saveGroup(AccountGroupInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_account_group', params: {'p_input': input.toJson()}));

  /// The Accounts list's Groups: the account groups (inactive ones too) of the types the Accounts list shows
  /// ([groupTypes]), by name or code; detail is the group it sits under (and Inactive). [tag] is 1 for a group.
  Future<List<MasterOption>> groupList(String query, {int limit = 200}) =>
      _groupList(_db, 'flview_accountmaster', 'accountgroup', query, limit, types: groupTypes);

  /// What sits directly in group [groupId]: its groups first, then its accounts, of the types the Accounts list shows
  /// (without Opening / Closing Stock). [tag] is 1 for a group.
  Future<List<MasterOption>> inGroup(int groupId, String query, {int limit = 500}) =>
      _inGroup(_db, 'flview_accountmaster', groupId, query, limit, types: groupTypes, except: stockAccounts);

  /// A stored group as its form shows it; null when it is gone.
  Future<AccountGroupInput?> loadGroup(int id) async {
    final r = await _db.rpc<dynamic>('account_group', params: {'p_id': id});
    if (r is! Map) return null;
    MasterOption? opt(Object? v, Object? name, [int tag = 0]) {
      final n = (v as num?)?.toInt() ?? 0;
      return n <= 0 ? null : MasterOption(id: n, name: _text(name), tag: tag);
    }

    return AccountGroupInput(
      id: id,
      name: _text(r['name']),
      code: _text(r['code']),
      parent: opt(r['parentId'], r['parentName']),
      accountType: opt(r['accountTypeId'], r['accountTypeName']),
      isActive: r['isActive'] != false,
      hasItems: r['hasItems'] == true,
      builtIn: r['builtIn'] == true,
    );
  }

  /// Every account under [groupId] and the groups below it (0: all), with its details; only the types the Accounts
  /// list shows, without Opening / Closing Stock.
  Future<List<MasterReportRow>> groupReport(int groupId) => masterGroupReport(_db, 'account', groupId, types: groupTypes, except: stockAccounts);

  Future<RpcResult> delete(int id) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('delete_master', params: {'p_master': 'account', 'p_id': id}));
}

/// The Product Master (fl_productmaster) with units and taxes for voucher lines.
class ProductRepository {
  ProductRepository(this._db);

  final CompanyScopedDb _db;

  /// The Products list a page at a time: products (not groups) by name, code or barcode.
  Future<ItemPage<MasterOption>> page(String query, {PageCursor? after, int size = pageSize}) => masterPage(_db, 'product', query, after: after, size: size);

  /// Products (not groups) by name or code.
  Future<List<MasterOption>> search(String query, {int limit = 50}) async {
    var q = _db.select('flview_productmaster', 'mid, name, code, productgroup, status').eq('grpchk', 0).neq('mid', 0);
    if (query.isNotEmpty) {
      final p = searchPattern(query);
      q = q.or('name.ilike.$p,code.ilike.$p');
    }
    final rows = await q.order('name').limit(limit);
    return [
      for (final r in rows)
        MasterOption(id: (r['mid'] as num).toInt(), name: _text(r['name']), code: _text(r['code']),
            detail: [_text(r['productgroup']), if (r['status'] == 'Inactive') 'Inactive'].where((s) => s.isNotEmpty).join(' · ')),
    ];
  }

  /// The Products list's Groups: every product group (inactive ones too) by name or code; detail is the group it sits
  /// under (and Inactive). [tag] is 1 for a group.
  Future<List<MasterOption>> groupList(String query, {int limit = 200}) => _groupList(_db, 'flview_productmaster', 'productgroup', query, limit);

  /// What sits directly in group [groupId]: its groups first, then its products, by name or code. [tag] is 1 for a group.
  Future<List<MasterOption>> inGroup(int groupId, String query, {int limit = 500}) => _inGroup(_db, 'flview_productmaster', groupId, query, limit);

  /// Every product under [groupId] and the groups below it (0: all), with its details.
  Future<List<MasterReportRow>> groupReport(int groupId) => masterGroupReport(_db, 'product', groupId);

  Future<List<MasterOption>> groups(String query) async {
    var q = _db.select('flview_productgroupsearch', 'id, name, code').neq('id', 0);
    if (query.isNotEmpty) q = q.ilike('name', searchPattern(query).replaceAll('*', '%'));
    final rows = await q.order('name').limit(50);
    return [for (final r in rows) MasterOption(id: (r['id'] as num).toInt(), name: _text(r['name']), code: _text(r['code']))];
  }

  /// A new product: the Master Settings' default group (fset1, else 1), product type Finished Good and category,
  /// valuation method and price book 1 (ProductDefaults; the first price book when 1 is gone, as the web), with their
  /// names here. One round trip, a second only when the settings name another group.
  Future<ProductInput> newProduct() async {
    final (parent, productType, category, valuation, book) = await (
      _defaultGroup(),
      _finishedGood(),
      _option('fl_productcategory', 1),
      _option('fl_productvaluationmethod', 1),
      _db.select('fl_productpricebook', 'fmasterid, fname').neq('fmasterid', 0).order('fmasterid').limit(1).maybeSingle(),
    ).wait;
    return ProductInput(
      parent: parent,
      productType: productType,
      category: category,
      valuationMethod: valuation,
      priceBook: book == null ? null : MasterOption(id: (book['fmasterid'] as num).toInt(), name: _text(book['fname'])),
    );
  }

  /// A new product group: under the default group, product type Finished Good.
  /// A stored group with its names, as its form shows it; null when it is gone.
  Future<ProductGroupInput?> loadGroup(int id) async {
    final r = await _db.rpc<dynamic>('product_group', params: {'p_id': id});
    if (r is! Map) return null;
    MasterOption? opt(Object? v, Object? name) {
      final n = (v as num?)?.toInt() ?? 0;
      return n == 0 ? null : MasterOption(id: n, name: _text(name));
    }

    return ProductGroupInput(
      id: id,
      name: _text(r['name']),
      code: _text(r['code']),
      printName: _text(r['printName']),
      parent: id == 1 ? null : opt(r['parentId'], r['parentName']),
      productType: opt(r['productTypeId'], r['productTypeName']),
      isActive: r['isActive'] != false,
      hasItems: r['hasItems'] == true,
    );
  }

  Future<ProductGroupInput> newGroup() async {
    final (parent, productType) = await (_defaultGroup(), _finishedGood()).wait;
    return ProductGroupInput(parent: parent, productType: productType);
  }

  Future<MasterOption?> _option(String table, int id) async {
    final r = await _db.select(table, 'fname').eq('fmasterid', id).maybeSingle();
    return r == null ? null : MasterOption(id: id, name: _text(r['fname']));
  }

  /// The Master Settings' default group (fset1), else 1.
  Future<MasterOption?> _defaultGroup() async {
    final (settings, group1) = await (
      _db.select('fl_productmastersettings', 'fset1').eq('fmasterid', 0).maybeSingle(),
      _option('fl_productmaster', 1),
    ).wait;
    final groupId = int.tryParse('${settings?['fset1'] ?? ''}') ?? 0;
    return groupId > 1 ? await _option('fl_productmaster', groupId) : group1;
  }

  /// The active product type named Finished Good, if the company has one.
  Future<MasterOption?> _finishedGood() async {
    final r = await _db.select('fl_productype', 'fmasterid, fname').ilike('fname', 'finished good%').neq('fstatus', 0).order('fmasterid').limit(1).maybeSingle();
    return r == null ? null : MasterOption(id: (r['fmasterid'] as num).toInt(), name: _text(r['fname']));
  }

  /// A stored product for editing, with the names of what it refers to and the rates of price book 1 in force today.
  /// What the form does not show (warehouse, other units and rates, custom fields, ...) is carried so saving keeps it.
  /// One round trip: the group and type names come with the view, category, valuation method and unit from their small
  /// tables whole.
  Future<ProductInput?> load(int id) async {
    final today = DateTime.now();
    final day = '${today.year.toString().padLeft(4, '0')}-${today.month.toString().padLeft(2, '0')}-${today.day.toString().padLeft(2, '0')}';
    Future<Map<String, dynamic>?> rates(int kind) => _db
        .select('fl_ratemaster', 'frate, frate1, frate2')
        .eq('fprodid', id)
        .eq('faccounttype', kind)
        .eq('fpricebookid', 1)
        .eq('faccountid', 0)
        .eq('fcostcenterid', 0)
        .lte('fdate', day)
        .order('fdate', ascending: false)
        .order('fmasterid', ascending: false)
        .limit(1)
        .maybeSingle();
    Future<Map<int, String>> names(String table) async =>
        {for (final r in await _db.select(table, 'fmasterid, fname')) (r['fmasterid'] as num).toInt(): _text(r['fname'])};
    final (row, header, view, units, custom, selling, buying, (categories, valuations, unitNames, taxNames)) = await (
      _db.select('fl_productmaster').eq('fmasterid', id).eq('fisgrp', 0).maybeSingle(),
      _db.select('fl_productheader', 'fstatus').eq('fheaderid', id).maybeSingle(),
      _db.select('flview_productmaster', 'productgroup, type').eq('mid', id).maybeSingle(),
      _db.select('fl_unitconversion').eq('fproductid', id).maybeSingle(),
      _db.select('fl_productmastercustom').eq('fcustomid', id).maybeSingle(),
      rates(1),
      rates(2),
      (names('fl_productcategory'), names('fl_productvaluationmethod'), names('fl_unitsmaster'), names('fl_taxmaster')).wait,
    ).wait;
    if (row == null) return null;
    int n(Map<String, dynamic>? m, String k) => (m?[k] as num?)?.toInt() ?? 0;
    double d(Map<String, dynamic>? m, String k) => (m?[k] as num?)?.toDouble() ?? 0;
    MasterOption? opt(int optionId, String? name) => optionId == 0 || name == null ? null : MasterOption(id: optionId, name: name);

    final parent = opt(n(row, 'fgrpid'), view?['productgroup'] == null ? null : _text(view!['productgroup']));
    final productType = opt(n(row, 'faccountype'), view?['type'] == null ? null : _text(view!['type']));
    final category = opt(n(row, 'fproductcategory'), categories[n(row, 'fproductcategory')]);
    final valuation = opt(n(row, 'fvaluationmethod'), valuations[n(row, 'fvaluationmethod')]);
    final baseUnit = opt(n(units, 'funit1'), unitNames[n(units, 'funit1')]);
    // Hidden on the form: carried by id only.
    final conversionUnit = opt(n(units, 'funit4'), unitNames[n(units, 'funit4')]);
    final priceBook = MasterOption(id: 1, name: '');
    return ProductInput(
      id: id,
      name: _text(row['fname']),
      code: _text(row['fcode']),
      parent: parent,
      printName: _text(row['fprintname']),
      isActive: header == null || n(header, 'fstatus') == 1,
      productType: productType,
      category: category,
      valuationMethod: valuation,
      hsnCode: _text(row['fhsncode']),
      tax: opt(n(row, 'ftax'), taxNames[n(row, 'ftax')]),
      barcode: _text(row['fbarcode']),
      priceBook: priceBook,
      baseUnit: baseUnit,
      conversionUnit: conversionUnit,
      conversionValue: conversionUnit == null ? null : d(units, 'funit4rate'),
      sellingRate: d(selling, 'frate'),
      buyingRate: d(buying, 'frate'),
    )
      ..barcode2 = _text(row['fbarcode2'])
      ..warehouseId = n(row, 'fwarehouse')
      ..costCenterId = n(row, 'fcostcenter')
      ..reorderLevel = d(row, 'froorder')
      ..rateType = n(row, 'fratetype')
      ..purchaseUnitId = n(units, 'funit2')
      ..saleUnitId = n(units, 'funit3')
      ..moreConversionUnitIds = [n(units, 'funit5'), n(units, 'funit6')]
      ..moreConversionValues = [d(units, 'funit5rate'), d(units, 'funit6rate')]
      ..moreSellingRates = [d(selling, 'frate1'), d(selling, 'frate2')]
      ..moreBuyingRates = [d(buying, 'frate1'), d(buying, 'frate2')]
      ..custom = {for (var i = 1; i <= 10; i++) '$i': _text(custom?['fcustom$i'])};
  }

  /// The product's overall Rate Master rate on a date (selling 1 / buying 2), as a voucher line's starting rate.
  Future<double?> rate(int productId, {required int kind, required DateTime date, int priceBookId = 1}) async {
    final r = await _db
        .select('fl_ratemaster', 'frate')
        .eq('fprodid', productId)
        .eq('faccounttype', kind)
        .eq('fpricebookid', priceBookId)
        .eq('faccountid', 0)
        .eq('fcostcenterid', 0)
        .lte('fdate', '${date.year.toString().padLeft(4, '0')}-${date.month.toString().padLeft(2, '0')}-${date.day.toString().padLeft(2, '0')}')
        .order('fdate', ascending: false)
        .order('fmasterid', ascending: false)
        .limit(1)
        .maybeSingle();
    final v = (r?['frate'] as num?)?.toDouble();
    return v == null || v == 0 ? null : v;
  }

  /// What a voucher line needs: the units it can be entered in (base, purchase, sale 1:1; three conversion units by
  /// their rate) and the default tax.
  Future<ProductForLine?> forLine(int id) async => (await forLines([id]))[id];

  /// [forLine] for several products in three queries, whatever their number (a stored voucher's lines).
  Future<Map<int, ProductForLine>> forLines(Iterable<int> productIds) async {
    final wanted = productIds.toSet().toList();
    if (wanted.isEmpty) return const {};
    final (products, conversions) = await (
      _db.select('fl_productmaster', 'fmasterid, fname, fprintname, ftax').inFilter('fmasterid', wanted),
      _db.select('fl_unitconversion').inFilter('fproductid', wanted),
    ).wait;
    final ids = <int, List<int>>{};
    final conv = <int, Map<int, double>>{};
    for (final u in conversions) {
      final product = (u['fproductid'] as num).toInt();
      if (ids.containsKey(product)) continue;
      final list = ids[product] = <int>[];
      final rates = conv[product] = <int, double>{};
      for (var n = 1; n <= 6; n++) {
        final unit = (u['funit$n'] as num?)?.toInt() ?? 0;
        if (unit == 0 || list.contains(unit)) continue;
        list.add(unit);
        final rate = n >= 4 ? (u['funit${n}rate'] as num?)?.toDouble() ?? 0 : 0.0;
        rates[unit] = rate == 0 ? 1 : rate;
      }
    }
    final unitIds = {for (final l in ids.values) ...l}.toList();
    final names = unitIds.isEmpty ? const <Map<String, dynamic>>[] : await _db.select('fl_unitsmaster', 'fmasterid, fname').inFilter('fmasterid', unitIds);
    final byId = {for (final n in names) (n['fmasterid'] as num).toInt(): _text(n['fname'])};
    final result = <int, ProductForLine>{};
    for (final p in products) {
      final id = (p['fmasterid'] as num).toInt();
      result[id] = ProductForLine(
        id: id,
        name: _text(p['fname']),
        printName: _text(p['fprintname']),
        taxId: (p['ftax'] as num?)?.toInt() ?? 0,
        units: [for (final i in ids[id] ?? const <int>[]) if (byId.containsKey(i)) ProductUnit(id: i, name: byId[i]!, conversion: conv[id]![i]!)],
      );
    }
    return result;
  }

  Future<RpcResult> save(ProductInput input) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_product', params: {'p_input': input.toJson()}));

  Future<RpcResult> saveGroup(ProductGroupInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_product_group', params: {'p_input': input.toJson()}));

  Future<RpcResult> delete(int id) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('delete_master', params: {'p_master': 'product', 'p_id': id}));
}

/// The City Master (fl_city), saved through save_simple_master.
class CityRepository {
  CityRepository(this._db);

  final CompanyScopedDb _db;

  /// Cities by name or code, inactive ones too; detail is the state (and Inactive).
  Future<List<MasterOption>> search(String query, {int limit = 50}) async {
    var q = _db.select('fl_city', 'fmasterid, fname, fcode, fstate, fstatus').neq('fmasterid', 0);
    if (query.isNotEmpty) {
      final p = searchPattern(query);
      q = q.or('fname.ilike.$p,fcode.ilike.$p');
    }
    final (rows, states) = await (q.order('fname').limit(limit), _names('fl_state')).wait;
    return [
      for (final r in rows)
        MasterOption(
          id: (r['fmasterid'] as num).toInt(),
          name: _text(r['fname']),
          code: _text(r['fcode']),
          detail: [states[(r['fstate'] as num?)?.toInt() ?? 0] ?? '', if (r['fstatus'] == 0) 'Inactive'].where((s) => s.isNotEmpty).join(' · '),
        ),
    ];
  }

  /// A new city: in the first active country (India in the template).
  Future<CityInput> newCity() async {
    final r = await _db.select('fl_country', 'fmasterid, fname').neq('fmasterid', 0).neq('fstatus', 0).order('fmasterid').limit(1).maybeSingle();
    return CityInput(country: r == null ? null : MasterOption(id: (r['fmasterid'] as num).toInt(), name: _text(r['fname'])));
  }

  /// A stored city with its state and country names, in one round trip.
  Future<CityInput?> load(int id) async {
    final (row, states, countries) = await (
      _db.select('fl_city', 'fmasterid, fname, fcode, fstate, fcountry, fstatus').eq('fmasterid', id).neq('fmasterid', 0).maybeSingle(),
      _names('fl_state'),
      _names('fl_country'),
    ).wait;
    if (row == null) return null;
    MasterOption? opt(int v, Map<int, String> names) => v == 0 || names[v] == null ? null : MasterOption(id: v, name: names[v]!);
    return CityInput(
      id: id,
      name: _text(row['fname']),
      code: _text(row['fcode']),
      state: opt((row['fstate'] as num?)?.toInt() ?? 0, states),
      country: opt((row['fcountry'] as num?)?.toInt() ?? 0, countries),
      isActive: row['fstatus'] != 0,
    );
  }

  Future<RpcResult> save(CityInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_simple_master', params: {'p_master': 'city', 'p_input': input.toJson()}));

  Future<Map<int, String>> _names(String table) async =>
      {for (final r in await _db.select(table, 'fmasterid, fname')) (r['fmasterid'] as num).toInt(): _text(r['fname'])};
}

/// Payment Terms (fl_paymentterms), saved through save_simple_master.
class PaymentTermRepository {
  PaymentTermRepository(this._db);

  final CompanyScopedDb _db;

  /// Payment terms by name or code, inactive ones too; detail is the credit days (and Inactive).
  Future<List<MasterOption>> search(String query, {int limit = 50}) async {
    var q = _db.select('fl_paymentterms', 'fmasterid, fname, fcode, fcreditdays, fstatus').neq('fmasterid', 0);
    if (query.isNotEmpty) {
      final p = searchPattern(query);
      q = q.or('fname.ilike.$p,fcode.ilike.$p');
    }
    final rows = await q.order('fcreditdays').order('fname').limit(limit);
    return [
      for (final r in rows)
        MasterOption(
          id: (r['fmasterid'] as num).toInt(),
          name: _text(r['fname']),
          code: _text(r['fcode']),
          detail: ['${(r['fcreditdays'] as num?)?.toInt() ?? 0} credit days', if (r['fstatus'] == 0) 'Inactive'].join(' · '),
        ),
    ];
  }

  Future<PaymentTermInput?> load(int id) async {
    final r = await _db.select('fl_paymentterms', 'fname, fcode, fcreditdays, fstatus').eq('fmasterid', id).neq('fmasterid', 0).maybeSingle();
    return r == null
        ? null
        : PaymentTermInput(id: id, name: _text(r['fname']), code: _text(r['fcode']), creditDays: '${(r['fcreditdays'] as num?)?.toInt() ?? 0}',
            isActive: r['fstatus'] != 0);
  }

  Future<RpcResult> save(PaymentTermInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_simple_master', params: {'p_master': 'paymentterms', 'p_input': input.toJson()}));
}

/// The Units Master (fl_unitsmaster), saved through save_simple_master.
class UnitRepository {
  UnitRepository(this._db);

  final CompanyScopedDb _db;

  /// Units by name or code, inactive ones too; detail is the decimal places (and Inactive).
  Future<List<MasterOption>> search(String query, {int limit = 50}) async {
    var q = _db.select('fl_unitsmaster', 'fmasterid, fname, fcode, fdecimalpoints, fstatus').neq('fmasterid', 0);
    if (query.isNotEmpty) {
      final p = searchPattern(query);
      q = q.or('fname.ilike.$p,fcode.ilike.$p');
    }
    final rows = await q.order('fname').limit(limit);
    return [
      for (final r in rows)
        MasterOption(
          id: (r['fmasterid'] as num).toInt(),
          name: _text(r['fname']),
          code: _text(r['fcode']),
          detail: ['${(r['fdecimalpoints'] as num?)?.round() ?? 0} decimal places', if (r['fstatus'] == 0) 'Inactive'].join(' · '),
        ),
    ];
  }

  Future<UnitInput?> load(int id) async {
    final r = await _db.select('fl_unitsmaster', 'fname, fcode, fdecimalpoints, fstatus').eq('fmasterid', id).neq('fmasterid', 0).maybeSingle();
    return r == null
        ? null
        : UnitInput(id: id, name: _text(r['fname']), code: _text(r['fcode']), decimalPoints: '${(r['fdecimalpoints'] as num?)?.round() ?? 0}',
            isActive: r['fstatus'] != 0);
  }

  Future<RpcResult> save(UnitInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_simple_master', params: {'p_master': 'unit', 'p_input': input.toJson()}));
}

/// The small masters the forms pick from (the flview_*search views: active records, id 0 left out).
class LookupRepository {
  LookupRepository(this._db);

  final CompanyScopedDb _db;

  Future<List<MasterOption>> search(String view, String query, {String id = 'id', String name = 'name', String? code = 'code', List<int>? only}) async {
    var q = _db.select(view, [id, name, ?code].join(', ')).neq(id, 0);
    if (only != null) q = q.inFilter(id, only);
    if (query.isNotEmpty) q = q.ilike(name, searchPattern(query).replaceAll('*', '%'));
    final rows = await q.order(name).limit(50);
    return [
      for (final r in rows) MasterOption(id: (r[id] as num).toInt(), name: _text(r[name]), code: code == null ? '' : _text(r[code])),
    ];
  }

  /// The account types the app offers ([CustomerRepository.groupTypes]).
  Future<List<MasterOption>> accountTypes(String q) => search('flview_accountypesearch', q, only: CustomerRepository.groupTypes);
  Future<List<MasterOption>> taxpayers(String q) => search('flview_taxpayermastersearch', q);
  Future<List<MasterOption>> businessTypes(String q) => search('flview_businesstypemastersearch', q);
  Future<List<MasterOption>> cities(String q) => search('flview_citymastersearch', q);
  Future<List<MasterOption>> states(String q) => search('flview_statemastersearch', q);
  Future<List<MasterOption>> countries(String q) => search('flview_countrymastersearch', q);
  Future<List<MasterOption>> paymentTerms(String q) => search('flview_paymentterms', q);
  Future<List<MasterOption>> productTypes(String q) => search('flview_productypesearch', q);
  Future<List<MasterOption>> productCategories(String q) => search('flview_productcategorysearch', q);
  Future<List<MasterOption>> valuationMethods(String q) => search('flview_productvaluationmethodsearch', q);
  Future<List<MasterOption>> units(String q) => search('flview_unitsmaster', q);
  Future<List<MasterOption>> taxRates(String q) => search('fl_taxmaster', q, id: 'fmasterid', name: 'fname', code: null);
  Future<List<MasterOption>> priceBooks(String q) => search('flview_productpricebook', q);

  Future<Map<int, TaxRates>> taxes() async {
    final rows = await _db.select('fl_taxmaster', 'fmasterid, fname, fcgst, fsgst, figst, fcess').neq('fmasterid', 0).order('fname');
    double d(Object? v) => (v as num?)?.toDouble() ?? 0;
    return {
      for (final r in rows)
        (r['fmasterid'] as num).toInt(): TaxRates(id: (r['fmasterid'] as num).toInt(), name: _text(r['fname']), cgst: d(r['fcgst']),
            sgst: d(r['fsgst']), igst: d(r['figst']), cess: d(r['fcess'])),
    };
  }
}
