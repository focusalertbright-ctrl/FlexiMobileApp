import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reports/domain/cash_bank_book.dart';
import 'package:manishee/features/reports/domain/report_models.dart';
import 'package:manishee/features/reports/presentation/cash_bank_book_screen.dart';

LedgerRow row(String date, int hid, double dr, double cr, double balance) => LedgerRow.fromJson({
      'fdate': date, 'fvchindex': hid == 0 ? null : 4001, 'vouchername': hid == 0 ? null : 'Receipt', 'fvoucherno': '$hid',
      'fhid': hid == 0 ? null : hid, 'particulars': hid == 0 ? 'Opening Balance' : 'Party', 'accountname': 'Cash',
      'debit': dr, 'credit': cr, 'balance': balance,
    });

void main() {
  final from = DateTime(2026, 4, 1);
  // Opening 100 Dr; 2 Apr +50, 2 Apr -30, 3 Apr +10, 5 May -20.
  final rows = [
    row('2026-04-01', 0, 100, 0, 100),
    row('2026-04-02', 1, 50, 0, 150),
    row('2026-04-02', 2, 0, 30, 120),
    row('2026-04-03', 3, 10, 0, 130),
    row('2026-05-05', 4, 0, 20, 110),
  ];

  List<String> shape(List<BookLine> lines) => [for (final l in lines) '${l.kind.name[0]}${l.balance.toStringAsFixed(0)}'];

  test('daily: an opening and a closing for each day that moved', () {
    final lines = cashBankBookLines(rows, CarryForward.daily, from);
    expect(shape(lines), ['o100', 'e150', 'e120', 'c120', 'o120', 'e130', 'c130', 'o130', 'e110', 'c110']);
    final firstClose = lines[3];
    expect((firstClose.debit, firstClose.credit), (50.0, 30.0));
    expect(lines[4].date, DateTime(2026, 4, 3));
  });

  test('monthly: an opening and a closing for each month', () {
    final lines = cashBankBookLines(rows, CarryForward.monthly, from);
    expect(shape(lines), ['o100', 'e150', 'e120', 'e130', 'c130', 'o130', 'e110', 'c110']);
    expect((lines[4].debit, lines[4].credit), (60.0, 30.0));
    expect(lines[5].date, DateTime(2026, 5));
  });

  test('none: one opening, the entries straight through, one closing', () {
    final lines = cashBankBookLines(rows, CarryForward.none, from);
    expect(shape(lines), ['o100', 'e150', 'e120', 'e130', 'e110', 'c110']);
    expect((lines.last.debit, lines.last.credit), (60.0, 50.0));
  });

  test('nothing moved: the opening carried to the closing', () {
    expect(shape(cashBankBookLines([rows.first], CarryForward.daily, from)), ['o100', 'c100']);
    expect(shape(cashBankBookLines(const [], CarryForward.monthly, from)), ['o0', 'c0']);
  });

  test('table: account column only for every account; totals the entries only', () {
    final lines = cashBankBookLines(rows, CarryForward.daily, from);
    final all = cashBankBookTable(lines, CarryForward.daily, showAccount: true);
    final one = cashBankBookTable(lines, CarryForward.daily, showAccount: false);
    expect(all.columns.length, one.columns.length + 1);
    expect(all.rows.length, lines.length);
    expect(one.totals, ['Total', '', '', '', 60.0, 50.0, '110.00 Dr']);
  });

  test('the company setting: each book its own choice, unknown values daily', () {
    final c = const CarryForwardChoice().withMode(CarryForward.monthly, bank: true);
    expect(c.toJson(), {'cash': 'daily', 'bank': 'monthly'});
    final back = CarryForwardChoice.fromJson({'cash': 'none', 'bank': 'monthly'});
    expect((back.of(bank: false), back.of(bank: true)), (CarryForward.none, CarryForward.monthly));
    expect(CarryForwardChoice.fromJson({'cash': 'weekly'}).cash, CarryForward.daily);
    expect(CarryForwardChoice.fromJson(null).bank, CarryForward.daily);
  });
}
