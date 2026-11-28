/// One grid column of Transaction Settings (fdgvsettings), as public.voucher_settings returns it.
class VoucherColumn {
  const VoucherColumn({
    required this.order,
    required this.db,
    this.caption = '',
    this.view = '',
    this.formula = '',
    this.formulaType = '',
    this.addToNet = false,
    this.fieldType = '',
  });

  factory VoucherColumn.fromJson(Map<String, dynamic> j) => VoucherColumn(
        order: (j['order'] as num?)?.toInt() ?? 0,
        db: '${j['db'] ?? ''}',
        caption: '${j['caption'] ?? ''}',
        view: '${j['view'] ?? ''}',
        formula: '${j['formula'] ?? ''}',
        formulaType: '${j['formulatype'] ?? ''}',
        addToNet: j['addtonet'] == true,
        fieldType: '${j['fieldtype'] ?? ''}',
      );

  final int order;
  final String db;
  final String caption;
  final String view;
  final String formula;
  final String formulaType;
  final bool addToNet;
  final String fieldType;

  bool get visible => view.trim().toLowerCase() != 'hidden';
  bool get mandatory => view.trim().toLowerCase() == 'mandatory';
  String get label => caption.isNotEmpty ? caption : db;
}

/// A footer input slot 0-14 (fl_salesinvoicefootersettings).
class VoucherFooterInput {
  const VoucherFooterInput({
    required this.slot,
    required this.label,
    this.db = '',
    this.view = '',
    this.addToNet = false,
    this.formula = '',
    this.formulaType = '',
    this.account = 0,
  });

  factory VoucherFooterInput.fromJson(Map<String, dynamic> j) => VoucherFooterInput(
        slot: (j['slot'] as num).toInt(),
        label: '${j['label'] ?? ''}',
        db: '${j['db'] ?? ''}',
        view: '${j['view'] ?? ''}',
        addToNet: j['addtonet'] == true,
        formula: '${j['formula'] ?? ''}',
        formulaType: '${j['formulatype'] ?? ''}',
        account: (j['account'] as num?)?.toInt() ?? 0,
      );

  final int slot;
  final String label;
  final String db;
  final String view;
  final bool addToNet;
  final String formula;
  final String formulaType;
  final int account;

  bool get visible => label.isNotEmpty && view.toLowerCase() != 'hidden';

  /// input12-14: TCS, overall discount, overall freight (worked out by the Percentage branch only).
  bool get special => const {'input12', 'input13', 'input14'}.contains(db);
  bool get readOnly => !special && (view == 'ReadOnly' || view == 'ReadOnly and Mandatory');
  bool get mandatory => view == 'Mandatory' || view == 'ReadOnly and Mandatory';
}

/// A header custom field fcustomN.
class VoucherCustomField {
  const VoucherCustomField({required this.slot, required this.label, this.dataType = '', this.view = ''});

  factory VoucherCustomField.fromJson(Map<String, dynamic> j) =>
      VoucherCustomField(slot: (j['slot'] as num).toInt(), label: '${j['label'] ?? ''}', dataType: '${j['dtype'] ?? ''}', view: '${j['view'] ?? ''}');

  final int slot;
  final String label;
  final String dataType;
  final String view;

  bool get visible => view.toLowerCase() != 'hidden' && dataType.toLowerCase() != 'image';
  bool get mandatory => view.toLowerCase().contains('mandatory');
  bool get isDate => const {'date', 'masked date'}.contains(dataType.toLowerCase());
  bool get isNumber => const {'number', 'decimal'}.contains(dataType.toLowerCase());
}

/// Where a voucher's Sales A/c (Purchase A/c) is chosen (Transaction Settings fcreditaccview): once on the header,
/// on each product line ("Body", the desktop's accountflag), or not at all (hidden: the default account).
enum AccountMode {
  header(0, 'Header', 'One account for the whole voucher'),
  hidden(1, 'Hidden', 'No box: the default account is used'),
  body(2, 'Each line', 'Every product line picks its own account');

  const AccountMode(this.code, this.label, this.hint);
  final int code;
  final String label, hint;

  static AccountMode of(String v) => switch (v.trim()) { '1' => hidden, '2' => body, _ => header };
}

/// A voucher type's Transaction Settings (public.voucher_settings).
class VoucherSettings {
  VoucherSettings({required this.values, required this.columns, required this.footerInputs, required this.customFields});

  factory VoucherSettings.fromJson(Map<String, dynamic> j) => VoucherSettings(
        values: (j['values'] as Map?)?.map((k, v) => MapEntry('$k', '$v')) ?? const {},
        columns: [for (final c in (j['columns'] as List? ?? const [])) VoucherColumn.fromJson(Map<String, dynamic>.from(c as Map))],
        footerInputs: [for (final f in (j['footerInputs'] as List? ?? const [])) VoucherFooterInput.fromJson(Map<String, dynamic>.from(f as Map))],
        customFields: [for (final f in (j['customFields'] as List? ?? const [])) VoucherCustomField.fromJson(Map<String, dynamic>.from(f as Map))],
      );

  final Map<String, String> values;
  final List<VoucherColumn> columns;
  final List<VoucherFooterInput> footerInputs;
  final List<VoucherCustomField> customFields;

  String value(String key) => values[key.toLowerCase()]?.trim() ?? '';

  /// Where the Sales A/c (Purchase A/c) box goes.
  AccountMode get accountMode => AccountMode.of(value('fcreditaccview'));

  Iterable<VoucherColumn> get netColumns => columns.where((c) => c.addToNet);

  VoucherColumn? column(String db) {
    for (final c in columns) {
      if (c.db == db) return c;
    }
    return null;
  }

  /// froundoffauto "1": the net is rounded to the rupee (banker's rounding, as .NET's Math.Round).
  bool get autoRoundOff => value('froundoffauto') == '1';

  /// The entry columns a user types on a line (discount, packing, freight, before / after tax ...): visible, with an
  /// amount column, not the GST rates (those come from the line's tax).
  List<VoucherColumn> get userEntries => [
        for (final c in columns)
          if (c.visible && RegExp(r'^f(dis|disvalue|packing|freight)per$|^f(beforetax|tax|aftertax)per\d+$').hasMatch(c.db)) c,
      ];
}
