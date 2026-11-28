import 'report_models.dart';

/// How a Cash Book / Bank Book carries its balance forward: an opening and a closing balance for each day, for each
/// month, or once for the whole period (one running balance straight through).
enum CarryForward { daily, monthly, none }

extension CarryForwardLabel on CarryForward {
  String get label => switch (this) { CarryForward.daily => 'Daily', CarryForward.monthly => 'Monthly', CarryForward.none => 'None' };

  /// A saved value back (daily when unknown).
  static CarryForward of(Object? name) => CarryForward.values.where((m) => m.name == '$name').firstOrNull ?? CarryForward.daily;
}

/// The company's carry-forward choice for each book (company setting 'cashBankCarryForward').
class CarryForwardChoice {
  const CarryForwardChoice({this.cash = CarryForward.daily, this.bank = CarryForward.daily});

  factory CarryForwardChoice.fromJson(Object? json) {
    final m = json is Map ? json : const {};
    return CarryForwardChoice(cash: CarryForwardLabel.of(m['cash']), bank: CarryForwardLabel.of(m['bank']));
  }

  final CarryForward cash, bank;

  CarryForward of({required bool bank}) => bank ? this.bank : cash;

  CarryForwardChoice withMode(CarryForward mode, {required bool bank}) =>
      bank ? CarryForwardChoice(cash: cash, bank: mode) : CarryForwardChoice(cash: mode, bank: this.bank);

  Map<String, String> toJson() => {'cash': cash.name, 'bank': bank.name};
}

enum BookLineKind { opening, entry, closing }

/// One line of the book: a day's / month's / the period's opening or closing balance, or a voucher's entry.
class BookLine {
  const BookLine(this.kind, this.date, this.debit, this.credit, this.balance, {this.row});

  final BookLineKind kind;
  final DateTime date;

  /// An entry's receipt (debit) and payment (credit); on a closing line, the day's / month's / period's totals; none on
  /// an opening line.
  final double debit, credit;

  /// The balance after the line (debit − credit, positive = Dr).
  final double balance;

  /// The ledger line an entry shows.
  final LedgerRow? row;

  bool get isEntry => kind == BookLineKind.entry;
}

/// The book's lines from the ledger rows (report_cash_bank_book: an opening line, then the entries with the running
/// balance), carried forward by [mode]. [from] dates the opening when nothing moved.
List<BookLine> cashBankBookLines(List<LedgerRow> rows, CarryForward mode, DateTime from) {
  final openingRow = rows.where((r) => r.isOpening).firstOrNull;
  final entries = rows.where((r) => !r.isOpening).toList();
  var balance = openingRow?.balance ?? 0.0;
  final start = openingRow?.date ?? from;

  DateTime key(DateTime d) => switch (mode) {
        CarryForward.daily => DateTime(d.year, d.month, d.day),
        CarryForward.monthly => DateTime(d.year, d.month),
        CarryForward.none => start,
      };

  final lines = <BookLine>[];
  if (entries.isEmpty) {
    return [BookLine(BookLineKind.opening, start, 0, 0, balance), BookLine(BookLineKind.closing, start, 0, 0, balance)];
  }
  var i = 0;
  while (i < entries.length) {
    final k = key(entries[i].date);
    // A month opens on its first day, or the period's first day when the period starts inside it.
    final openedOn = mode == CarryForward.daily ? k : (k.isBefore(start) ? start : k);
    lines.add(BookLine(BookLineKind.opening, openedOn, 0, 0, balance));
    var debit = 0.0, credit = 0.0;
    var last = entries[i].date;
    while (i < entries.length && key(entries[i].date) == k) {
      final r = entries[i++];
      debit += r.debit;
      credit += r.credit;
      balance = r.balance;
      last = r.date;
      lines.add(BookLine(BookLineKind.entry, r.date, r.debit, r.credit, r.balance, row: r));
    }
    lines.add(BookLine(BookLineKind.closing, last, debit, credit, balance));
  }
  return lines;
}
