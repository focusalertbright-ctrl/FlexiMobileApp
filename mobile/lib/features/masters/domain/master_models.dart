/// A master record as a list or search shows it.
class MasterOption {
  const MasterOption({required this.id, required this.name, this.code = '', this.detail = '', this.tag = 0});

  final int id;
  final String name;
  final String code;

  /// A second line (the group, the GSTIN, ...).
  final String detail;

  /// A number the list carries along (a voucher party's state: the place of supply).
  final int tag;

  @override
  bool operator ==(Object other) => other is MasterOption && other.id == id;

  @override
  int get hashCode => id.hashCode;
}

/// Account Master record (fl_customermaster: customers, suppliers and every other ledger), as save_account takes it.
class AccountInput {
  AccountInput({
    this.id = 0,
    this.name = '',
    this.code = '',
    this.parent,
    this.printName = '',
    this.isActive = true,
    this.accountType,
    this.taxpayer,
    this.businessType,
    this.gstin = '',
    this.pan = '',
    this.countryCode = '',
    this.mobile = '',
    this.extension = '',
    this.phone = '',
    this.email = '',
    this.address = '',
    this.pin = '',
    this.city,
    this.state,
    this.country,
    this.creditLimit = 0,
    this.creditDays = 0,
    this.paymentTerms,
  });

  factory AccountInput.fromRow(Map<String, dynamic> r, {required Map<String, String> names}) {
    MasterOption? opt(String col, String key) {
      final id = (r[col] as num?)?.toInt() ?? 0;
      return id == 0 ? null : MasterOption(id: id, name: names['$key:$id'] ?? '#$id');
    }

    return AccountInput(
      id: (r['fmasterid'] as num).toInt(),
      name: '${r['fname'] ?? ''}'.trim(),
      code: '${r['fcode'] ?? ''}'.trim(),
      parent: opt('fgrpid', 'group'),
      printName: '${r['fprintname'] ?? ''}'.trim(),
      isActive: r['_active'] != false,
      accountType: opt('faccountype', 'accountType'),
      taxpayer: opt('ftypeoftexpayer', 'taxpayer'),
      businessType: opt('fbusinesstype', 'businessType'),
      gstin: '${r['fgstin'] ?? ''}'.trim(),
      pan: '${r['fpan'] ?? ''}'.trim(),
      countryCode: '${r['fcountrycode'] ?? ''}'.trim(),
      mobile: '${r['fmobile'] ?? ''}'.trim(),
      extension: '${r['fextn'] ?? ''}'.trim(),
      phone: '${r['falterphone'] ?? ''}'.trim(),
      email: '${r['femail'] ?? ''}'.trim(),
      address: '${r['faddress'] ?? ''}'.trim(),
      pin: '${r['fpincode'] ?? ''}'.trim(),
      city: opt('fcity', 'city'),
      state: opt('fstate', 'state'),
      country: opt('fcountry', 'country'),
      creditLimit: (r['fcreditlimit'] as num?)?.toDouble() ?? 0,
      creditDays: (r['fcreditdays'] as num?)?.toDouble() ?? 0,
      paymentTerms: opt('fpayterms', 'paymentTerms'),
    );
  }

  int id;
  String name, code, printName, gstin, pan, countryCode, mobile, extension, phone, email, address, pin;
  MasterOption? parent, accountType, taxpayer, businessType, city, state, country, paymentTerms;
  bool isActive;
  double creditLimit, creditDays;

  /// Customer, supplier or both (account types 7, 8, 9): GSTIN, city, state and country are required. Other accounts
  /// do not show taxpayer and business type; one without them is saved as Normal Tax Payer, B2B (ids 1, the server
  /// requires both).
  bool get isParty => const {7, 8, 9}.contains(accountType?.id);

  Map<String, dynamic> toJson() => {
        'id': id, 'name': name.trim(), 'code': code.trim(), 'parentId': parent?.id ?? 0, 'printName': printName.trim(), 'isActive': isActive,
        'accountTypeId': accountType?.id ?? 0, 'taxpayerId': taxpayer?.id ?? (isParty ? 0 : 1), 'businessTypeId': businessType?.id ?? (isParty ? 0 : 1),
        'gstin': gstin.trim(), 'pan': pan.trim(), 'countryCode': countryCode.trim(), 'mobile': mobile.trim(), 'extension': extension.trim(),
        'phone': phone.trim(), 'email': email.trim(), 'address': address.trim(), 'pin': pin.trim(), 'cityId': city?.id ?? 0,
        'stateId': state?.id ?? 0, 'countryId': country?.id ?? 0, 'creditLimit': creditLimit, 'creditDays': creditDays,
        'paymentTermsId': paymentTerms?.id ?? 0,
      };
}

/// Product Master record with its units and the overall rates of a price book, as save_product takes it.
class ProductInput {
  ProductInput({
    this.id = 0,
    this.name = '',
    this.code = '',
    this.parent,
    this.printName = '',
    this.isActive = true,
    this.productType,
    this.category,
    this.valuationMethod,
    this.hsnCode = '',
    this.tax,
    this.barcode = '',
    this.priceBook,
    DateTime? rateDate,
    this.baseUnit,
    this.conversionUnit,
    this.conversionValue,
    this.sellingRate = 0,
    this.buyingRate = 0,
  }) : rateDate = rateDate ?? DateTime.now();

  int id;
  String name, code, printName, hsnCode, barcode;
  MasterOption? parent, productType, category, valuationMethod, priceBook, baseUnit, conversionUnit;

  /// The GST rate (fl_taxmaster) for sales and purchase; unset, the server keeps the product's tax.
  MasterOption? tax;
  bool isActive;
  DateTime rateDate;
  double? conversionValue;
  double sellingRate, buyingRate;

  // Kept from the stored product and sent back as they were: the form does not show them.
  String barcode2 = '';
  int warehouseId = 0, costCenterId = 0, rateType = 0, purchaseUnitId = 0, saleUnitId = 0;
  double reorderLevel = 0;
  List<int> moreConversionUnitIds = [0, 0];
  List<double> moreConversionValues = [0, 0], moreSellingRates = [0, 0], moreBuyingRates = [0, 0];
  Map<String, String> custom = {};

  Map<String, dynamic> toJson() => {
        'id': id, 'name': name.trim(), 'code': code.trim(), 'parentId': parent?.id ?? 0, 'printName': printName.trim(), 'isActive': isActive,
        'productTypeId': productType?.id ?? 0, 'categoryId': category?.id ?? 0, 'valuationMethodId': valuationMethod?.id ?? 0,
        'hsnCode': hsnCode.trim(), if (tax != null) 'taxId': tax!.id, 'barcode': barcode.trim(), 'priceBookId': priceBook?.id ?? 0,
        'rateDate': '${rateDate.year.toString().padLeft(4, '0')}-${rateDate.month.toString().padLeft(2, '0')}-${rateDate.day.toString().padLeft(2, '0')}',
        'baseUnitId': baseUnit?.id ?? 0, 'purchaseUnitId': purchaseUnitId, 'saleUnitId': saleUnitId,
        'conversionUnitIds': [conversionUnit?.id ?? 0, ...moreConversionUnitIds],
        'conversionValues': [
          conversionUnit == null ? null : conversionValue,
          for (final (n, u) in moreConversionUnitIds.indexed) u == 0 ? null : moreConversionValues[n],
        ],
        'sellingRates': [sellingRate, ...moreSellingRates], 'buyingRates': [buyingRate, ...moreBuyingRates],
        'barcode2': barcode2, 'warehouseId': warehouseId, 'costCenterId': costCenterId, 'reorderLevel': reorderLevel, 'rateType': rateType,
        'custom': custom,
      };
}

/// A City Master record (fl_city), as save_simple_master('city') takes it; id 0 is a new one.
class CityInput {
  CityInput({this.id = 0, this.name = '', this.code = '', this.state, this.country, this.isActive = true});

  int id;
  String name, code;
  MasterOption? state, country;
  bool isActive;

  Map<String, dynamic> toJson() => {
        'id': id, 'name': name.trim(), 'code': code.trim(), 'stateId': state?.id ?? 0, 'countryId': country?.id ?? 0, 'isActive': isActive,
      };
}

/// A Payment Terms record (fl_paymentterms), as save_simple_master('paymentterms') takes it; id 0 is a new one.
class PaymentTermInput {
  PaymentTermInput({this.id = 0, this.name = '', this.code = '', this.creditDays = '', this.isActive = true});

  int id;
  String name, code;

  /// As typed: the server says when it is not a whole number from 0 to 9999.
  String creditDays;
  bool isActive;

  Map<String, dynamic> toJson() => {'id': id, 'name': name.trim(), 'code': code.trim(), 'creditDays': creditDays.trim(), 'isActive': isActive};
}

/// A Units Master record (fl_unitsmaster), as save_simple_master('unit') takes it; id 0 is a new one.
class UnitInput {
  UnitInput({this.id = 0, this.name = '', this.code = '', this.decimalPoints = '', this.isActive = true});

  int id;
  String name, code;

  /// As typed (blank = 0): the server says when it is not a whole number from 0 to 6.
  String decimalPoints;
  bool isActive;

  Map<String, dynamic> toJson() => {'id': id, 'name': name.trim(), 'code': code.trim(), 'decimalPoints': decimalPoints.trim(), 'isActive': isActive};
}

/// A new account group, as save_account_group takes it.
class AccountGroupInput {
  AccountGroupInput({this.id = 0, this.name = '', this.code = '', this.parent, this.accountType, this.isActive = true, this.hasItems = false, this.builtIn = false});

  final int id;
  String name, code;
  MasterOption? parent, accountType;
  bool isActive;

  /// It has accounts or groups in it: it cannot move to another group here.
  final bool hasItems;

  /// One of the company's own groups (Sundry Debtors, Cash A/c, ...): shown, not changed.
  final bool builtIn;

  Map<String, dynamic> toJson() => {
        if (id != 0) 'id': id,
        'name': name.trim(), 'code': code.trim(), 'parentId': parent?.id ?? 0, 'accountTypeId': accountType?.id ?? 0, 'isActive': isActive,
      };
}

/// A row of Reports › Masters: an account or a product under the chosen group, with its details by name
/// (master_group_report).
class MasterReportRow {
  const MasterReportRow(this.values);

  final Map<String, dynamic> values;

  String text(String key) => '${values[key] ?? ''}'.trim();
  double number(String key) => (values[key] as num?)?.toDouble() ?? 0;
  bool get active => values['active'] != false;
  String get group => text('group');
}

/// A product group, as save_product_group takes it; id 0 is a new one.
class ProductGroupInput {
  ProductGroupInput({this.id = 0, this.name = '', this.code = '', this.printName = '', this.parent, this.productType, this.isActive = true, this.hasItems = false});

  final int id;
  String name, code, printName;
  MasterOption? parent, productType;
  bool isActive;

  /// It has products or groups in it: it cannot move to another group here.
  final bool hasItems;

  Map<String, dynamic> toJson() => {
        if (id != 0) 'id': id,
        'name': name.trim(), 'code': code.trim(), 'printName': printName.trim(), 'parentId': parent?.id ?? 0,
        'productTypeId': productType?.id ?? 0, 'isActive': isActive,
      };
}

/// A unit a voucher line can be entered in, with its conversion to the base unit (fl_unitconversion).
class ProductUnit {
  const ProductUnit({required this.id, required this.name, required this.conversion});

  final int id;
  final String name;
  final double conversion;
}

/// A product as a voucher line needs it: its units and default tax.
class ProductForLine {
  const ProductForLine({required this.id, required this.name, required this.printName, required this.taxId, required this.units});

  final int id;
  final String name;
  final String printName;
  final int taxId;
  final List<ProductUnit> units;
}

/// A tax of Tax Master with its rates.
class TaxRates {
  const TaxRates({required this.id, required this.name, required this.cgst, required this.sgst, required this.igst, required this.cess});

  final int id;
  final String name;
  final double cgst, sgst, igst, cess;
}
