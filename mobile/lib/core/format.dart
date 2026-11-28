import 'package:intl/intl.dart';

final _money = NumberFormat('#,##,##0.00', 'en_IN');
final _quantity = NumberFormat('#,##,##0.###', 'en_IN');
final _day = DateFormat('dd/MM/yyyy');

/// 1,23,456.70 (Indian grouping, two decimals).
String money(double v) => _money.format(v);

String quantity(double v) => _quantity.format(v);

/// dd/MM/yyyy, as the desktop shows dates.
String day(DateTime d) => _day.format(d);

/// "Dr" / "Cr" for a balance kept as debit − credit.
String drCr(double balance) => balance.abs() < 0.005 ? '' : balance > 0 ? 'Dr' : 'Cr';
