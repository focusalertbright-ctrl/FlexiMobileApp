// The web's voucher report (Manishee.Domain/Reports/VoucherReport.cs: VoucherReportModes, VoucherReportBuilder): a voucher
// type's lines grouped into a view, with the columns of the company's report settings (fl_reportvchcolumn).

import 'package:intl/intl.dart';

import '../../transactions/domain/voucher_types.dart';

enum VoucherReportMode { voucher, detail, month, week, year, party, account, product, costCenter, warehouse }

abstract final class VoucherReportModes {
  /// fl_reportvchcolumn.fcol2.
  static String key(VoucherReportMode m) => switch (m) {
        VoucherReportMode.voucher => 'voucherwise',
        VoucherReportMode.detail => 'detail',
        VoucherReportMode.month => 'monthwise',
        VoucherReportMode.week => 'weekwise',
        VoucherReportMode.year => 'annualwise',
        VoucherReportMode.party => 'account1',
        VoucherReportMode.account => 'account2',
        VoucherReportMode.product => 'product',
        VoucherReportMode.costCenter => 'costcenter',
        VoucherReportMode.warehouse => 'warehouse',
      };

  /// Views offered for a voucher type: cash and journal vouchers have no product or warehouse.
  /// Estimation and Delivery Note have no Sales A/c view.
  static List<VoucherReportMode> forType(VoucherType type) => [
        for (final m in VoucherReportMode.values)
          if ((type.kind == VoucherKind.inventory || (m != VoucherReportMode.product && m != VoucherReportMode.warehouse)) &&
              !(type.accountHiddenInReports && m == VoucherReportMode.account))
            m,
      ];

  /// fl_data.fdebitacc as the party (invoices, bills) or the cash / bank account (receipts, payments), or the line's
  /// account (journals, opening balances).
  static String debitLabel(VoucherType type) => type.kind == VoucherKind.journal ? 'Account' : type.partyIsDebit ? type.partyLabel : type.accountLabel;

  static String creditLabel(VoucherType type) =>
      type.kind == VoucherKind.journal ? 'Against Account' : type.partyIsDebit ? type.accountLabel : type.partyLabel;

  static String title(VoucherReportMode m, VoucherType type) => switch (m) {
        VoucherReportMode.voucher => 'Voucher-wise',
        VoucherReportMode.detail => 'Detail',
        VoucherReportMode.month => 'Month-wise',
        VoucherReportMode.week => 'Week-wise',
        VoucherReportMode.year => 'Year-wise',
        VoucherReportMode.party => 'By ${debitLabel(type)}',
        VoucherReportMode.account => 'By ${creditLabel(type)}',
        VoucherReportMode.product => 'By Product',
        VoucherReportMode.costCenter => 'By Cost Center',
        VoucherReportMode.warehouse => 'By Warehouse',
      };
}

/// One column of a view (fl_reportvchcolumn): source column, caption, order, totalled, shown, data type, decimals.
class VoucherReportColumn {
  const VoucherReportColumn(this.id, this.name, this.label, this.index, this.total, this.visible, this.dataType, this.decimals);

  final int id;
  final String name, label;
  final int index;
  final bool total, visible;
  final String dataType;
  final int? decimals;

  /// Text columns are shown as text and never added up; an empty data type is numeric (older settings rows).
  bool get isText => const {'string', 'datetime', 'boolean', 'guid', 'char'}.contains(dataType.trim().toLowerCase());

  bool get isNumeric => dataType.toLowerCase() == 'double';

  VoucherReportColumn withLabel(String l) => VoucherReportColumn(id, name, l, index, total, visible, dataType, decimals);
}

/// The masters a report is narrowed to; 0 = all, a group takes in everything below it.
class VoucherReportFilter {
  const VoucherReportFilter({this.debit = 0, this.credit = 0, this.product = 0, this.costCenter = 0, this.warehouse = 0, this.suspendedOnly = false});

  final int debit, credit, product, costCenter, warehouse;
  final bool suspendedOnly;

  int of(String field) => switch (field) {
        'debit' => debit,
        'credit' => credit,
        'product' => product,
        'costCenter' => costCenter,
        _ => warehouse,
      };

  VoucherReportFilter withField(String field, int id) => VoucherReportFilter(
        debit: field == 'debit' ? id : debit,
        credit: field == 'credit' ? id : credit,
        product: field == 'product' ? id : product,
        costCenter: field == 'costCenter' ? id : costCenter,
        warehouse: field == 'warehouse' ? id : warehouse,
        suspendedOnly: suspendedOnly,
      );

  VoucherReportFilter withSuspended(bool v) =>
      VoucherReportFilter(debit: debit, credit: credit, product: product, costCenter: costCenter, warehouse: warehouse, suspendedOnly: v);

  @override
  bool operator ==(Object other) =>
      other is VoucherReportFilter && other.debit == debit && other.credit == credit && other.product == product && other.costCenter == costCenter &&
      other.warehouse == warehouse && other.suspendedOnly == suspendedOnly;

  @override
  int get hashCode => Object.hash(debit, credit, product, costCenter, warehouse, suspendedOnly);
}

/// A filter's choice (report_voucher_filter_options): groups are listed too.
class ReportFilterOption {
  const ReportFilterOption(this.id, this.name, this.isGroup);

  final int id;
  final String name;
  final bool isGroup;
}

typedef MasterRef = (int, String);

/// One voucher line as the report reads it (report_voucher_lines).
class VoucherReportLine {
  VoucherReportLine({
    required this.headerId,
    required this.lineId,
    required this.sequence,
    required this.number,
    required this.date,
    required this.status,
    required this.isFirst,
    required this.debit,
    required this.credit,
    required this.product,
    required this.costCenter,
    required this.warehouse,
    required this.values,
    this.orderNo = '',
    this.texts = const {},
  });

  factory VoucherReportLine.fromJson(Map<String, dynamic> j) {
    MasterRef ref(Object? v) => v is List && v.length == 2 ? ((v[0] as num?)?.toInt() ?? 0, '${v[1] ?? ''}') : (0, '');
    final values = <String, double>{
      for (final e in ((j['values'] as Map?) ?? const {}).entries) '${e.key}'.toLowerCase(): (e.value as num).toDouble(),
    };
    final texts = <String, String>{for (final e in ((j['texts'] as Map?) ?? const {}).entries) '${e.key}'.toLowerCase(): _text(e.value)};
    return VoucherReportLine(
      headerId: (j['hid'] as num).toInt(),
      lineId: (j['bid'] as num).toInt(),
      sequence: (j['seq'] as num?)?.toInt() ?? 0,
      number: '${j['no'] ?? ''}'.trim(),
      date: DateTime.parse('${j['date']}'),
      status: (j['status'] as num?)?.toInt() ?? 0,
      isFirst: j['first'] == true,
      orderNo: '${j['orderNo'] ?? ''}',
      debit: ref(j['debit']),
      credit: ref(j['credit']),
      product: ref(j['product']),
      costCenter: ref(j['costCenter']),
      warehouse: ref(j['warehouse']),
      values: values,
      texts: texts,
    );
  }

  /// A date as the web shows it (dd/MM/yyyy); other values as they are.
  static String _text(Object? v) {
    final s = '${v ?? ''}'.trim();
    final m = RegExp(r'^(\d{4})-(\d{2})-(\d{2})(?:[T ].*)?$').firstMatch(s);
    return m == null ? s : '${m[3]}/${m[2]}/${m[1]}';
  }

  final int headerId, lineId, sequence;
  final String number;
  final DateTime date;

  /// fl_data.fsuspendflg: 0 approved, 1 suspended, 3 transaction import.
  final int status;

  /// The voucher's first line (footer amounts show on it in the detail view).
  final bool isFirst;
  final String orderNo;
  final MasterRef debit, credit, product, costCenter, warehouse;

  /// Numbers by column name, lower case; a missing one is 0.
  final Map<String, double> values;
  final Map<String, String> texts;

  double operator [](String column) => values[column.toLowerCase()] ?? 0;
  bool has(String column) => values.containsKey(column.toLowerCase());
  String text(String column) => texts[column.toLowerCase()] ?? '';
}

class VoucherReportCell {
  const VoucherReportCell(this.text, [this.number]);

  final String text;
  final double? number;
}

/// A summary row's group: the master of a by-party / product / ... row, or the days a month, week or year row covers.
class VoucherReportGroupKey {
  const VoucherReportGroupKey({this.masterId = 0, this.from, this.to});

  final int masterId;
  final DateTime? from, to;
}

class VoucherReportRow {
  const VoucherReportRow(this.cells, {this.voucherId, this.group});

  final List<VoucherReportCell> cells;

  /// Voucher-wise and detail rows: the voucher (fl_header.hid).
  final int? voucherId;
  final VoucherReportGroupKey? group;
}

class VoucherReportChartPoint {
  const VoucherReportChartPoint(this.label, this.value, this.quantity);

  final String label;
  final double value, quantity;
}

/// A summary view's graph: by value, or by quantity on inventory vouchers.
class VoucherReportChart {
  const VoucherReportChart(this.points, {required this.byPeriod, required this.hasQuantity});

  /// Bars by master past this many are added up as one "Others (n)" bar.
  static const top = 15;

  final List<VoucherReportChartPoint> points;
  final bool byPeriod, hasQuantity;

  /// The bars as drawn: periods in date order; masters largest first, the rest past [top] as "Others (n)".
  List<(String, double)> bars({bool quantity = false}) {
    var all = [for (final p in points) (p.label, quantity ? p.quantity : p.value)];
    if (byPeriod) return all;
    all = [...all]..sort((a, b) => b.$2.compareTo(a.$2));
    if (all.length <= top + 1) return all;
    final rest = all.skip(top).toList();
    final sum = rest.fold(0.0, (s, p) => s + p.$2);
    return [...all.take(top), ('Others (${rest.length})', double.parse(sum.toStringAsFixed(3)))];
  }
}

class VoucherReportResult {
  const VoucherReportResult(this.columns, this.rows, this.totals, {this.chart});

  final List<VoucherReportColumn> columns;
  final List<VoucherReportRow> rows;
  final List<VoucherReportCell?> totals;
  final VoucherReportChart? chart;
}

class _Group {
  _Group(this.label, this.key, this.lines, {this.from, this.to});

  final String? label;
  final MasterRef? key;
  final List<VoucherReportLine> lines;
  final DateTime? from, to;
}

/// Groups report lines into the rows of a view, as the web does: amounts and quantities are summed; the voucher-level
/// amounts (net, round-off, footer) count once per voucher; rates and percentages, and text such as the date or party,
/// show only when the whole group shares one value.
abstract final class VoucherReportBuilder {
  static const _netColumns = {'fscreenvalue16', 'fscreenper16'};
  static const _quantityColumns = {'fqty', 'fqty2', 'fpostqty', 'ffreeqty'};
  static const _builtIn = {
    'date', 'invoiceno', 'suspendflg', 'fcustomerorderno', 'fdebitacc1', 'fdebitacc', 'fcreditacc1', 'fcreditacc', 'fprodid1', 'fprodid',
    'fcostcenter1', 'fcostcenter', 'fwarehouse1', 'fwarehouse',
  };

  /// The columns taken from the line itself (date, number, status, masters), whatever their source.
  static bool isBuiltIn(String name) => _builtIn.contains(name.toLowerCase());

  static VoucherReportResult build(VoucherReportMode mode, List<VoucherReportColumn> columns, List<VoucherReportLine> lines,
      double Function(VoucherReportLine) lineNet) {
    final visible = columns.where((c) => c.visible).toList()
      ..sort((a, b) => a.index != b.index ? a.index.compareTo(b.index) : a.id.compareTo(b.id));
    final groups = _group(mode, lines);
    final perVoucher = mode == VoucherReportMode.voucher || mode == VoucherReportMode.detail;
    final rows = [
      for (final g in groups)
        VoucherReportRow(
          [for (final c in visible) _cell(mode, c, g, lineNet)],
          voucherId: perVoucher ? g.lines.first.headerId : null,
          group: g.key != null
              ? VoucherReportGroupKey(masterId: g.key!.$1)
              : g.from != null
                  ? VoucherReportGroupKey(from: g.from, to: g.to)
                  : null,
        ),
    ];
    final totals = <VoucherReportCell?>[
      for (var i = 0; i < visible.length; i++)
        if (!visible[i].total || visible[i].isText || !_isSummed(visible[i].name) || rows.isEmpty)
          null
        else
          () {
            final sum = rows.fold(0.0, (s, r) => s + (r.cells[i].number ?? 0));
            return VoucherReportCell(format(visible[i], sum), sum);
          }(),
    ];
    return VoucherReportResult(visible, rows, totals, chart: _chart(mode, groups, lineNet));
  }

  /// The graph of a summary view: the net as the registers show it (the voucher's footer net once per voucher, or its
  /// lines' net without a footer; product rows their own lines' net) and the quantity.
  static VoucherReportChart? _chart(VoucherReportMode mode, List<_Group> groups, double Function(VoucherReportLine) lineNet) {
    if (mode == VoucherReportMode.voucher || mode == VoucherReportMode.detail) return null;
    double value(_Group g) {
      if (mode == VoucherReportMode.product) return g.lines.fold(0.0, (s, l) => s + lineNet(l));
      var sum = 0.0;
      for (final v in _byVoucher(g.lines).values) {
        sum += v.first.has('fscreenvalue16') ? v.first['fscreenvalue16'] : v.fold(0.0, (s, l) => s + lineNet(l));
      }
      return sum;
    }

    double round(double v, int places) => double.parse(v.toStringAsFixed(places));
    final points = [
      for (final g in groups)
        VoucherReportChartPoint(g.label ?? (g.key != null && g.key!.$2.isNotEmpty ? g.key!.$2 : '(none)'), round(value(g), 2),
            round(g.lines.fold(0.0, (s, l) => s + l['fqty']), 3)),
    ];
    return VoucherReportChart(points, byPeriod: groups.any((g) => g.from != null), hasQuantity: points.any((p) => p.quantity != 0));
  }

  static Map<int, List<VoucherReportLine>> _byVoucher(List<VoucherReportLine> lines) {
    final m = <int, List<VoucherReportLine>>{};
    for (final l in lines) {
      m.putIfAbsent(l.headerId, () => []).add(l);
    }
    return m;
  }

  static List<_Group> _group(VoucherReportMode mode, List<VoucherReportLine> lines) {
    int byNumber(VoucherReportLine a, VoucherReportLine b) {
      final k = numberKey(a.number).compareTo(numberKey(b.number));
      if (k != 0) return k;
      return a.headerId != b.headerId ? a.headerId.compareTo(b.headerId) : a.sequence.compareTo(b.sequence);
    }

    switch (mode) {
      case VoucherReportMode.detail:
        return [for (final l in [...lines]..sort(byNumber)) _Group(null, null, [l])];
      case VoucherReportMode.voucher:
        return [for (final v in _byVoucher([...lines]..sort(byNumber)).values) _Group(null, null, v)];
      case VoucherReportMode.month:
        final m = <(int, int), List<VoucherReportLine>>{};
        for (final l in lines) {
          m.putIfAbsent((l.date.year, l.date.month), () => []).add(l);
        }
        final keys = m.keys.toList()..sort((a, b) => a.$1 != b.$1 ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
        return [
          for (final k in keys)
            _Group(monthLabel(k.$1, k.$2), null, m[k]!, from: DateTime(k.$1, k.$2, 1), to: DateTime(k.$1, k.$2 + 1, 0)),
        ];
      case VoucherReportMode.week:
        final m = <(int, int, int), List<VoucherReportLine>>{};
        for (final l in lines) {
          m.putIfAbsent((l.date.year, l.date.month, sqlWeek(l.date)), () => []).add(l);
        }
        final keys = m.keys.toList()
          ..sort((a, b) => a.$1 != b.$1 ? a.$1.compareTo(b.$1) : a.$2 != b.$2 ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3));
        return [
          for (final k in keys)
            () {
              // The week's days (Sunday to Saturday) that fall in that month, as the row groups them.
              final (from, to) = sqlWeekDays(k.$1, k.$3);
              final monthStart = DateTime(k.$1, k.$2, 1), monthEnd = DateTime(k.$1, k.$2 + 1, 0);
              return _Group(weekLabel(k.$1, k.$2, k.$3), null, m[k]!,
                  from: from.isAfter(monthStart) ? from : monthStart, to: to.isBefore(monthEnd) ? to : monthEnd);
            }(),
        ];
      case VoucherReportMode.year:
        final m = <int, List<VoucherReportLine>>{};
        for (final l in lines) {
          m.putIfAbsent(financialYearStart(l.date), () => []).add(l);
        }
        final keys = m.keys.toList()..sort();
        return [for (final y in keys) _Group('$y-${y + 1}', null, m[y]!, from: DateTime(y, 4, 1), to: DateTime(y + 1, 3, 31))];
      default:
        final key = switch (mode) {
          VoucherReportMode.party => (VoucherReportLine l) => l.debit,
          VoucherReportMode.account => (VoucherReportLine l) => l.credit,
          VoucherReportMode.product => (VoucherReportLine l) => l.product,
          VoucherReportMode.costCenter => (VoucherReportLine l) => l.costCenter,
          _ => (VoucherReportLine l) => l.warehouse,
        };
        final m = <int, List<VoucherReportLine>>{};
        for (final l in lines) {
          m.putIfAbsent(key(l).$1, () => []).add(l);
        }
        final groups = [for (final g in m.values) _Group(null, key(g.first), g)]
          ..sort((a, b) {
            final n = a.key!.$2.toLowerCase().compareTo(b.key!.$2.toLowerCase());
            return n != 0 ? n : a.key!.$1.compareTo(b.key!.$1);
          });
        return groups;
    }
  }

  static VoucherReportCell _cell(VoucherReportMode mode, VoucherReportColumn column, _Group group, double Function(VoucherReportLine) lineNet) {
    final lines = group.lines;
    final name = column.name;
    String? single(String Function(VoucherReportLine) value) {
      final first = value(lines.first);
      return lines.every((l) => value(l) == first) ? first : null;
    }

    VoucherReportCell text(String? t) => VoucherReportCell(t ?? '');
    VoucherReportCell number(double v) => VoucherReportCell(format(column, v), v);
    // Once per voucher: the voucher-level amount from its first line in the group.
    double perVoucher(double Function(VoucherReportLine) value) => _byVoucher(lines).values.fold(0.0, (s, v) => s + value(v.first));

    switch (name.toLowerCase()) {
      case 'date':
        return group.label != null ? text(group.label) : text(single((l) => DateFormat('dd/MM/yyyy').format(l.date)));
      case 'invoiceno':
        return text(single((l) => l.number));
      case 'suspendflg':
        return text(single((l) => statusText(l.status)));
      case 'fcustomerorderno':
        return text(single((l) => l.orderNo));
      case 'fdebitacc1' || 'fdebitacc':
        return text(single((l) => l.debit.$2));
      case 'fcreditacc1' || 'fcreditacc':
        return text(single((l) => l.credit.$2));
      case 'fprodid1' || 'fprodid':
        return text(single((l) => l.product.$2));
      case 'fcostcenter1' || 'fcostcenter':
        return text(single((l) => l.costCenter.$2));
      case 'fwarehouse1' || 'fwarehouse':
        return text(single((l) => l.warehouse.$2));
    }
    // Any other text column (address, HSN code, custom fields): shown when the whole group shares one value.
    if (column.isText) return text(single((l) => l.text(name)));

    if (_netColumns.contains(name.toLowerCase())) {
      // Detail and product rows hold part of a voucher: their net is the lines' own (the add-to-net columns).
      if (mode == VoucherReportMode.detail || mode == VoucherReportMode.product) return number(lines.fold(0.0, (s, l) => s + lineNet(l)));
      return number(perVoucher((l) => l[name]));
    }
    if (name.toLowerCase().startsWith('fscreen')) {
      // Round-off and footer amounts belong to the voucher: on its first line in the detail view, not split by product.
      if (mode == VoucherReportMode.product) return text('');
      if (mode == VoucherReportMode.detail) return lines.first.isFirst ? number(lines.first[name]) : text('');
      return number(perVoucher((l) => l[name]));
    }
    if (_isRate(name)) {
      final first = lines.first[name];
      return lines.every((l) => l[name] == first) ? number(first) : text('');
    }
    return number(lines.fold(0.0, (s, l) => s + l[name]));
  }

  /// Columns added up in the totals row: amounts and quantities, not rates or percentages.
  static bool _isSummed(String name) {
    final n = name.toLowerCase();
    return !_isRate(n) && !const {'date', 'invoiceno', 'suspendflg', 'fcustomerorderno', 'fprodid1', 'fprodid', 'fcostcenter1', 'fcostcenter', 'fwarehouse1', 'fwarehouse'}
            .contains(n) &&
        !n.endsWith('acc1') &&
        !n.endsWith('acc');
  }

  static bool _isRate(String name) {
    final n = name.toLowerCase();
    return n == 'frate' || (n.endsWith('per') && !n.startsWith('fscreen'));
  }

  /// Quantities with up to three places; amounts with the column's decimals (2 when not set).
  static String format(VoucherReportColumn column, double value) {
    if (_quantityColumns.contains(column.name.toLowerCase())) return NumberFormat('#,##,##0.###', 'en_IN').format(value);
    final places = (column.decimals ?? 2).clamp(0, 6);
    return NumberFormat(places == 0 ? '#,##,##0' : '#,##,##0.${'0' * places}', 'en_IN').format(value);
  }

  static String statusText(int status) => switch (status) { 0 => 'Approved', 1 => 'Suspended', 3 => 'transaction import', _ => 'unknown' };

  static const _months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];

  /// The desktop's month label, e.g. "April-2026".
  static String monthLabel(int year, int month) => '${_months[month - 1]}-$year';

  /// The desktop's week label, e.g. "2026-April(14week)".
  static String weekLabel(int year, int month, int week) => '$year-${_months[month - 1]}(${week}week)';

  /// SQL Server DATEPART(WEEK, d) with DATEFIRST 7: weeks start on Sunday, 1 January is in week 1.
  static int sqlWeek(DateTime d) {
    final jan1 = DateTime(d.year, 1, 1);
    final dayOfYear = DateTime(d.year, d.month, d.day).difference(jan1).inDays + 1;
    return (dayOfYear - 1 + jan1.weekday % 7) ~/ 7 + 1;
  }

  /// The days of week [week] of a year, kept within that year.
  static (DateTime, DateTime) sqlWeekDays(int year, int week) {
    final jan1 = DateTime(year, 1, 1);
    final from = DateTime(year, 1, 1 + (week - 1) * 7 - jan1.weekday % 7);
    final to = DateTime(from.year, from.month, from.day + 6);
    final dec31 = DateTime(year, 12, 31);
    return (from.isBefore(jan1) ? jan1 : from, to.isAfter(dec31) ? dec31 : to);
  }

  /// Financial years from April (2026 for April 2026 to March 2027).
  static int financialYearStart(DateTime d) => d.month >= 4 ? d.year : d.year - 1;

  /// Natural order of voucher numbers as the desktop sorts them: the letters before the first digit, then the rest padded.
  static String numberKey(String number) {
    final i = number.indexOf(RegExp('[0-9]'));
    final prefix = i < 0 ? number : number.substring(0, i);
    final rest = i < 0 ? '' : number.substring(i);
    return '$prefix\u0001${rest.padLeft(50, '0')}';
  }
}
