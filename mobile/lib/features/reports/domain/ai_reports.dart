import 'dart:math' as math;

import 'package:intl/intl.dart';

import '../../../core/format.dart';
import 'report_models.dart';

// The AI Reports (Reports › AI Reports): what the app works out from the company's own figures — a sales forecast
// (trend and seasonality), a business health score, expense analysis, abnormal transaction detection, customer
// insights (churn and payment risk) and smart stock reorder. Everything here is plain arithmetic on the rows the
// server returns (report_ai_* and the stock / sales reports), worked out on the phone: nothing leaves the company.

double _d(Object? v) => (v as num?)?.toDouble() ?? 0;
int _i(Object? v) => (v as num?)?.toInt() ?? 0;
String _s(Object? v) => '${v ?? ''}'.trim();
DateTime? _date(Object? v) => v == null ? null : DateTime.tryParse('$v');

DateTime _dayOf(DateTime d) => DateTime(d.year, d.month, d.day);
DateTime _monthOf(DateTime d) => DateTime(d.year, d.month);
int _daysBetween(DateTime a, DateTime b) => _dayOf(b).difference(_dayOf(a)).inHours ~/ 24;
int _daysInMonth(DateTime m) => DateTime(m.year, m.month + 1, 0).day;

final _monthLabel = DateFormat('MMM yy');
String monthLabel(DateTime m) => _monthLabel.format(m);

const _weekdays = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

double _mean(Iterable<double> xs) => xs.isEmpty ? 0 : xs.fold(0.0, (s, x) => s + x) / xs.length;

double _median(List<double> xs) {
  if (xs.isEmpty) return 0;
  final s = [...xs]..sort();
  final m = s.length ~/ 2;
  return s.length.isOdd ? s[m] : (s[m - 1] + s[m]) / 2;
}

double _stdDev(List<double> xs) {
  if (xs.length < 2) return 0;
  final m = _mean(xs);
  return math.sqrt(xs.fold(0.0, (s, x) => s + (x - m) * (x - m)) / (xs.length - 1));
}

/// [part] as a percentage of [whole]; null when there is nothing to compare with.
double? pctChange(double now, double before) => before.abs() < 0.005 ? null : (now - before) / before.abs() * 100;
double share(double part, double whole) => whole.abs() < 0.005 ? 0 : part / whole * 100;

String pct(double? v, {bool sign = true}) => v == null ? '-' : '${sign && v > 0 ? '+' : ''}${v.toStringAsFixed(1)}%';

/// How much an insight matters, which decides its colour and icon.
enum AiLevel { good, info, warning, alert }

/// One finding in plain words.
class AiInsight {
  const AiInsight(this.level, this.title, this.detail);

  final AiLevel level;
  final String title, detail;
}

/// The least-squares line through ys at x = 0, 1, 2...: (intercept, slope).
(double, double) linearFit(List<double> ys) {
  final n = ys.length;
  if (n == 0) return (0, 0);
  if (n == 1) return (ys.first, 0);
  final mx = (n - 1) / 2;
  final my = _mean(ys);
  var sxy = 0.0, sxx = 0.0;
  for (var i = 0; i < n; i++) {
    sxy += (i - mx) * (ys[i] - my);
    sxx += (i - mx) * (i - mx);
  }
  final slope = sxx == 0 ? 0.0 : sxy / sxx;
  return (my - slope * mx, slope);
}

// ======================================================================= Rows from the server

/// A day's figures (report_ai_daily).
class AiDay {
  AiDay(this.date, {this.sales = 0, this.purchases = 0, this.expenses = 0, this.income = 0, this.receipts = 0, this.payments = 0, this.bills = 0});

  AiDay.fromJson(Map<String, dynamic> j)
      : date = DateTime.parse('${j['fdate']}'),
        sales = _d(j['sales']),
        purchases = _d(j['purchases']),
        expenses = _d(j['expenses']),
        income = _d(j['income']),
        receipts = _d(j['receipts']),
        payments = _d(j['payments']),
        bills = _i(j['bills']);

  final DateTime date;
  final double sales, purchases, expenses, income, receipts, payments;
  final int bills;
}

/// The balances on a date (report_ai_balances).
class AiBalances {
  const AiBalances({this.receivables = 0, this.payables = 0, this.cash = 0, this.bank = 0, this.debtors = 0, this.creditors = 0});

  AiBalances.fromJson(Map<String, dynamic> j)
      : receivables = _d(j['receivables']),
        payables = _d(j['payables']),
        cash = _d(j['cash']),
        bank = _d(j['bank']),
        debtors = _i(j['debtors']),
        creditors = _i(j['creditors']);

  final double receivables, payables, cash, bank;
  final int debtors, creditors;

  double get inHand => cash + bank;
}

/// An expense account's month (report_ai_expenses).
class AiExpenseMonth {
  AiExpenseMonth(this.accountId, this.account, this.month, this.amount, {this.group = '', this.entries = 1});

  AiExpenseMonth.fromJson(Map<String, dynamic> j)
      : accountId = _i(j['faccid']),
        account = _s(j['accountname']),
        group = _s(j['groupname']),
        month = DateTime.parse('${j['month']}'),
        amount = _d(j['amount']),
        entries = _i(j['entries']);

  final int accountId;
  final String account, group;
  final DateTime month;
  final double amount;
  final int entries;
}

/// A voucher as abnormal transaction detection sees it (report_ai_vouchers).
class AiVoucher {
  AiVoucher({
    required this.id,
    required this.type,
    required this.date,
    required this.amount,
    this.typeName = '',
    this.number = '',
    this.partyId = 0,
    this.party = '',
    this.cash = 0,
    this.belowCostLines = 0,
    this.belowCost = 0,
    this.created,
    this.edited,
    this.createdBy = '',
    this.deleted = false,
  });

  AiVoucher.fromJson(Map<String, dynamic> j)
      : id = _i(j['fhid']),
        type = _i(j['fvchindex']),
        typeName = _s(j['vouchername']),
        number = _s(j['fvoucherno']),
        date = DateTime.parse('${j['fdate']}'),
        partyId = _i(j['party_id']),
        party = _s(j['party']),
        amount = _d(j['amount']),
        cash = _d(j['cash']),
        belowCostLines = _i(j['below_cost_lines']),
        belowCost = _d(j['below_cost']),
        created = _date(j['created']),
        edited = _date(j['edited']),
        createdBy = _s(j['created_by']),
        deleted = j['deleted'] == true;

  final int id, type, partyId, belowCostLines;
  final String typeName, number, party, createdBy;
  final DateTime date;
  final double amount, cash, belowCost;

  /// When it was saved; for a deleted voucher, [edited] is when it was deleted.
  final DateTime? created, edited;
  final bool deleted;

  String get name => typeName.isNotEmpty ? typeName : 'Voucher $type';
}

/// A customer's buying and paying (report_ai_customers).
class AiCustomer {
  AiCustomer({
    required this.id,
    required this.name,
    this.mobile = '',
    this.bills = 0,
    this.sales = 0,
    this.returns = 0,
    this.firstBill,
    this.lastBill,
    this.lastBillEver,
    this.lastPaid,
    this.balance = 0,
  });

  AiCustomer.fromJson(Map<String, dynamic> j)
      : id = _i(j['faccid']),
        name = _s(j['customer']),
        mobile = _s(j['mobile']),
        bills = _i(j['bills']),
        sales = _d(j['sales']),
        returns = _d(j['returns']),
        firstBill = _date(j['first_bill']),
        lastBill = _date(j['last_bill']),
        lastBillEver = _date(j['last_bill_ever']),
        lastPaid = _date(j['last_paid']),
        balance = _d(j['balance']);

  final int id, bills;
  final String name, mobile;
  final double sales, returns, balance;
  final DateTime? firstBill, lastBill, lastBillEver, lastPaid;

  double get net => sales - returns;
}

// ======================================================================= Sales forecasting

/// A month of the forecast: actual sales (null for a month to come), the forecast with its likely range (80%).
class ForecastMonth {
  ForecastMonth(this.month, {this.actual, this.forecast, this.low, this.high, this.bills = 0, this.partial = false});

  final DateTime month;
  final double? actual, forecast, low, high;
  final int bills;

  /// The month in progress: [actual] is so far, [forecast] the month's projected total.
  final bool partial;

  double? get averageBill => actual == null || bills == 0 ? null : actual! / bills;
}

class SalesForecast {
  SalesForecast({
    required this.months,
    required this.weekdayAverage,
    required this.monthlyTrend,
    required this.seasonal,
    required this.insights,
    required this.next30Days,
  });

  /// The months with sales, oldest first, then the month in progress and the three to come.
  final List<ForecastMonth> months;

  /// Average sales of each weekday (Monday first) over the last 12 weeks.
  final List<double> weekdayAverage;

  /// The trend: how much a month's sales grow (or fall) each month, as a share of the average month.
  final double monthlyTrend;

  /// Whether a year's history let the forecast follow the season.
  final bool seasonal;
  final List<AiInsight> insights;

  /// The next 30 days' expected sales.
  final double next30Days;

  Iterable<ForecastMonth> get history => months.where((m) => m.actual != null && !m.partial);
  Iterable<ForecastMonth> get future => months.where((m) => m.actual == null);
  ForecastMonth? get current => months.where((m) => m.partial).firstOrNull;
}

/// The sales forecast as on [asOn] from [days] (up to two years of history): the completed months' trend, the season
/// (each calendar month against the average, once there is more than a year), the month in progress projected from
/// the last four weeks by weekday, and three months ahead with a likely range.
SalesForecast salesForecast(List<AiDay> days, DateTime asOn) {
  asOn = _dayOf(asOn);
  final byMonth = <DateTime, (double, int)>{};
  for (final d in days) {
    if (d.date.isAfter(asOn)) continue;
    final m = _monthOf(d.date);
    final (s, b) = byMonth[m] ?? (0.0, 0);
    byMonth[m] = (s + d.sales, b + d.bills);
  }
  final thisMonth = _monthOf(asOn);
  final monthComplete = asOn.day == _daysInMonth(asOn);
  final firstMonth = byMonth.keys.where((m) => (byMonth[m]!.$1).abs() > 0.005).fold<DateTime?>(null, (a, m) => a == null || m.isBefore(a) ? m : a);

  // Completed months from the first with sales, empty months as zero.
  final completed = <DateTime>[];
  if (firstMonth != null) {
    for (var m = firstMonth; m.isBefore(thisMonth) || (monthComplete && m == thisMonth); m = DateTime(m.year, m.month + 1)) {
      completed.add(m);
    }
  }
  final ys = [for (final m in completed) byMonth[m]?.$1 ?? 0.0];

  // Season: each calendar month's average against the overall average, softened, with more than a year of months.
  final seasonal = completed.length >= 13;
  final index = List<double>.filled(13, 1);
  if (seasonal) {
    final overall = _mean(ys);
    for (var cm = 1; cm <= 12; cm++) {
      final of = [for (var i = 0; i < completed.length; i++) if (completed[i].month == cm) ys[i]];
      if (of.isNotEmpty && overall > 0) index[cm] = (1 + (_mean(of) / overall - 1) * .7).clamp(.5, 2.0);
    }
  }

  // The trend over the last 12 completed months, the season taken out.
  final window = math.min(12, ys.length);
  final recent = [for (var i = ys.length - window; i < ys.length; i++) ys[i] / index[completed[i].month]];
  var (a, b) = window >= 3 ? linearFit(recent) : (_mean(recent), 0.0);
  final level = _mean(recent);
  // A trend steeper than 15% of the average month a month is not to be believed far ahead.
  if (level > 0) b = b.clamp(-.15 * level, .15 * level);
  final residuals = [for (var i = 0; i < recent.length; i++) recent[i] - (a + b * i)];
  final sigma = window >= 3 ? math.sqrt(residuals.fold(0.0, (s, r) => s + r * r) / math.max(1, window - 2)) : level * .25;

  double forecastAt(int ahead, DateTime m) => math.max(0, (a + b * (window - 1 + ahead)) * index[m.month]);

  // Weekdays over the last 12 weeks (days without sales count as zero).
  final daily = {for (final d in days) _dayOf(d.date): d.sales};
  final sums = List<double>.filled(7, 0), counts = List<int>.filled(7, 0);
  for (var i = 0; i < 84; i++) {
    final d = asOn.subtract(Duration(days: i));
    if (firstMonth == null || d.isBefore(firstMonth)) break;
    sums[d.weekday - 1] += daily[d] ?? 0;
    counts[d.weekday - 1]++;
  }
  final weekdayAverage = [for (var w = 0; w < 7; w++) counts[w] == 0 ? 0.0 : sums[w] / counts[w]];
  final avgDay = _mean(weekdayAverage);
  // The last four weeks' daily rate, shaped by the weekday.
  var last28 = 0.0;
  for (var i = 0; i < 28; i++) {
    last28 += daily[asOn.subtract(Duration(days: i))] ?? 0;
  }
  final rate = last28 / 28;
  double expectedOn(DateTime d) => avgDay <= 0 ? rate : rate * weekdayAverage[d.weekday - 1] / avgDay;

  final months = <ForecastMonth>[
    for (var i = 0; i < completed.length; i++)
      ForecastMonth(completed[i], actual: ys[i], bills: byMonth[completed[i]]?.$2 ?? 0),
  ];
  var ahead = 1;
  if (!monthComplete && firstMonth != null) {
    final soFar = byMonth[thisMonth]?.$1 ?? 0;
    var rest = 0.0;
    for (var d = asOn.add(const Duration(days: 1)); d.month == asOn.month; d = d.add(const Duration(days: 1))) {
      rest += expectedOn(d);
    }
    // Blend what the days so far point to with the trend's month, by how much of the month has gone.
    final gone = asOn.day / _daysInMonth(asOn);
    final trendMonth = completed.isEmpty ? soFar + rest : forecastAt(1, thisMonth);
    final projected = math.max(soFar, gone * (soFar + rest) + (1 - gone) * trendMonth);
    months.add(ForecastMonth(thisMonth,
        actual: soFar, forecast: projected, low: math.max(soFar, projected - sigma), high: projected + sigma, bills: byMonth[thisMonth]?.$2 ?? 0, partial: true));
    ahead = 2;
  }
  if (completed.isNotEmpty) {
    for (var k = 0; k < 3; k++) {
      final m = DateTime(thisMonth.year, thisMonth.month + k + 1);
      final f = forecastAt(ahead + k, m);
      final spread = sigma * 1.28 * math.sqrt(1 + (k + 1) / 3);
      months.add(ForecastMonth(m, forecast: f, low: math.max(0, f - spread), high: f + spread));
    }
  }

  var next30 = 0.0;
  for (var i = 1; i <= 30; i++) {
    next30 += expectedOn(asOn.add(Duration(days: i)));
  }
  // Steer the next 30 days by the trend too, as the month forecasts are.
  if (completed.isNotEmpty) next30 = (next30 + forecastAt(1, DateTime(asOn.year, asOn.month + 1))) / 2;

  final trend = level <= 0 ? 0.0 : b / level * 100;
  final insights = <AiInsight>[];
  if (completed.isEmpty && byMonth.isEmpty) {
    insights.add(const AiInsight(AiLevel.info, 'Not enough sales yet', 'The forecast needs sales in at least one month before the date chosen.'));
  } else {
    final next = months.where((m) => m.actual == null).firstOrNull;
    if (next != null) {
      insights.add(AiInsight(AiLevel.info, 'Expected sales in ${DateFormat('MMMM').format(next.month)}: ${money(next.forecast!)}',
          'Likely between ${money(next.low!)} and ${money(next.high!)}, from the last ${window == 1 ? 'month' : '$window months'}'
          '${seasonal ? ' and the same months last year' : ''}.'));
    }
    final cur = months.where((m) => m.partial).firstOrNull;
    if (cur != null) {
      final last = completed.isEmpty ? null : ys.last;
      final change = last == null ? null : pctChange(cur.forecast!, last);
      insights.add(AiInsight(
          change != null && change < -10 ? AiLevel.warning : AiLevel.info,
          'This month is heading for ${money(cur.forecast!)}',
          '${money(cur.actual!)} sold so far${change == null ? '' : ', ${pct(change)} against last month'}.'));
    }
    if (window >= 3) {
      insights.add(trend > 2
          ? AiInsight(AiLevel.good, 'Sales are growing', 'About ${trend.toStringAsFixed(1)}% a month over the last $window months.')
          : trend < -2
              ? AiInsight(AiLevel.warning, 'Sales are falling', 'About ${(-trend).toStringAsFixed(1)}% a month over the last $window months. '
                  'Look at Customer Insights for customers who stopped buying.')
              : AiInsight(AiLevel.info, 'Sales are steady', 'Little change month to month over the last $window months.'));
    }
    if (seasonal) {
      var best = 1, worst = 1;
      for (var cm = 2; cm <= 12; cm++) {
        if (index[cm] > index[best]) best = cm;
        if (index[cm] < index[worst]) worst = cm;
      }
      if (index[best] - index[worst] > .15) {
        insights.add(AiInsight(AiLevel.info, 'Busiest month: ${DateFormat('MMMM').format(DateTime(2000, best))}',
            'Quietest: ${DateFormat('MMMM').format(DateTime(2000, worst))}. Stock up and plan offers before the busy months.'));
      }
    }
    if (avgDay > 0) {
      var best = 0, worst = 0;
      for (var w = 1; w < 7; w++) {
        if (weekdayAverage[w] > weekdayAverage[best]) best = w;
        if (weekdayAverage[w] < weekdayAverage[worst]) worst = w;
      }
      insights.add(AiInsight(AiLevel.info, 'Best day: ${_weekdays[best]}',
          'Sells ${money(weekdayAverage[best])} on an average ${_weekdays[best]}, ${_weekdays[worst]} ${money(weekdayAverage[worst])} (last 12 weeks).'));
    }
    if (next30 > 0) {
      insights.add(AiInsight(AiLevel.info, 'Next 30 days: about ${money(next30)}', 'Keep stock and cash ready for this much sales.'));
    }
  }
  return SalesForecast(months: months, weekdayAverage: weekdayAverage, monthlyTrend: trend, seasonal: seasonal, insights: insights, next30Days: next30);
}

// ======================================================================= Business health

/// One measure of the business with its score out of 100.
class HealthIndicator {
  const HealthIndicator(this.name, this.value, this.score, this.weight, this.meaning, this.advice);

  final String name, value, meaning, advice;
  final double score, weight;

  String get status => healthStatus(score);
}

String healthStatus(double score) => score >= 80
    ? 'Excellent'
    : score >= 65
        ? 'Good'
        : score >= 50
            ? 'Fair'
            : score >= 35
                ? 'Weak'
                : 'Critical';

class BusinessHealth {
  const BusinessHealth(this.score, this.indicators, this.insights, {required this.sales12, required this.profit12, required this.balances});

  /// Out of 100: the indicators' weighted average.
  final double score;
  final List<HealthIndicator> indicators;
  final List<AiInsight> insights;
  final double sales12;
  final double? profit12;
  final AiBalances balances;

  String get status => healthStatus(score);
}

double _ramp(double x, List<(double, double)> points) {
  if (x <= points.first.$1) return points.first.$2;
  for (var i = 1; i < points.length; i++) {
    final (x0, y0) = points[i - 1];
    final (x1, y1) = points[i];
    if (x <= x1) return y0 + (y1 - y0) * (x - x0) / (x1 - x0);
  }
  return points.last.$2;
}

/// The business's health as on [asOn]: sales growth, profit margin, expenses against sales, how fast customers pay,
/// whether money in hand and due covers what is owed, and how many months of payments the cash and bank cover.
/// [days] covers at least the last year; [monthlyProfit] the last 12 months (null without Profit & Loss rights).
BusinessHealth businessHealth(List<AiDay> days, List<(DateTime, double)>? monthlyProfit, AiBalances balances, DateTime asOn) {
  asOn = _dayOf(asOn);
  double sum(int fromDaysAgo, int toDaysAgo, double Function(AiDay) f) {
    final from = asOn.subtract(Duration(days: fromDaysAgo)), to = asOn.subtract(Duration(days: toDaysAgo));
    return days.where((d) => !d.date.isBefore(from) && !d.date.isAfter(to)).fold(0.0, (s, d) => s + f(d));
  }

  final sales12 = sum(364, 0, (d) => d.sales);
  final expenses12 = sum(364, 0, (d) => d.expenses);
  final last90 = sum(89, 0, (d) => d.sales), prev90 = sum(179, 90, (d) => d.sales);
  final lastYear90 = sum(454, 365, (d) => d.sales);
  final payments90 = sum(89, 0, (d) => d.payments);
  final profit12 = monthlyProfit?.fold(0.0, (s, m) => s + m.$2);
  final firstDay = days.isEmpty ? asOn : days.map((d) => d.date).reduce((a, b) => a.isBefore(b) ? a : b);
  final daysOfHistory = math.max(1, math.min(365, _daysBetween(firstDay, asOn) + 1));

  final indicators = <HealthIndicator>[];
  if (prev90 > 0 || last90 > 0) {
    final g = pctChange(last90, prev90) ?? 100;
    indicators.add(HealthIndicator(
        'Sales growth', pct(g), _ramp(g, [(-30, 0), (-10, 30), (0, 60), (10, 85), (25, 100)]), 20,
        'Last 90 days against the 90 days before${lastYear90 > 0 ? ' (${pct(pctChange(last90, lastYear90))} against the same days last year)' : ''}.',
        g < 0 ? 'Win back customers who stopped buying and push your best sellers.' : 'Keep it going: stock the fast sellers.'));
  }
  if (profit12 != null && sales12 > 0) {
    final m = profit12 / sales12 * 100;
    indicators.add(HealthIndicator('Net profit margin', pct(m, sign: false), _ramp(m, [(-10, 0), (0, 40), (5, 65), (10, 85), (15, 100)]), 25,
        'Net profit ${money(profit12)} on sales of ${money(sales12)}, last 12 months.',
        m < 5 ? 'Check your selling rates against cost (Sales Analysis › Profit by product) and cut the expenses that grew.' : 'Healthy margin.'));
  }
  if (sales12 > 0) {
    final e = expenses12 / sales12 * 100;
    indicators.add(HealthIndicator('Expenses to sales', pct(e, sign: false), _ramp(e, [(5, 100), (15, 80), (25, 55), (40, 25), (60, 0)]), 15,
        'Expenses ${money(expenses12)} against sales, last 12 months.',
        e > 25 ? 'See Expense Analysis for the expenses that rose most.' : 'Expenses are under control.'));
  }
  if (sales12 > 0) {
    final perDay = sales12 / daysOfHistory;
    final dso = balances.receivables / perDay;
    indicators.add(HealthIndicator('Days to collect', '${dso.round()} days', _ramp(dso, [(15, 100), (30, 90), (60, 60), (90, 35), (150, 0)]), 15,
        '${money(balances.receivables)} due from ${balances.debtors} customers is ${dso.round()} days of sales.',
        dso > 45 ? 'Follow up the slow payers in Customer Insights; ask for part payments.' : 'Customers pay on time.'));
  }
  {
    final cover = balances.payables <= 0.5 ? null : (balances.inHand + balances.receivables) / balances.payables;
    indicators.add(HealthIndicator(
        'Ability to pay', cover == null ? 'Nothing owed' : '${cover.toStringAsFixed(2)} ×',
        cover == null ? 100 : _ramp(cover, [(.5, 0), (1, 45), (1.5, 70), (2, 90), (3, 100)]), 15,
        'Cash, bank and receivables ${money(balances.inHand + balances.receivables)} against ${money(balances.payables)} owed to suppliers.',
        cover != null && cover < 1.2 ? 'Collect dues before buying more on credit; spread supplier payments.' : 'You can meet what you owe.'));
  }
  if (payments90 > 0) {
    final months = balances.inHand / (payments90 / 3);
    indicators.add(HealthIndicator('Cash runway', '${months.toStringAsFixed(1)} months', _ramp(months, [(0, 0), (.5, 25), (1, 50), (2, 75), (3, 100)]), 10,
        'Cash and bank ${money(balances.inHand)} against ${money(payments90 / 3)} paid out in an average month.',
        months < 1 ? 'Keep a cash reserve of at least a month of payments.' : 'Enough cash in hand.'));
  }

  final weights = indicators.fold(0.0, (s, i) => s + i.weight);
  final score = weights == 0 ? 0.0 : indicators.fold(0.0, (s, i) => s + i.score * i.weight) / weights;
  final insights = <AiInsight>[];
  if (indicators.isEmpty) {
    insights.add(const AiInsight(AiLevel.info, 'Not enough data yet', 'The health score needs sales and payments in the last year.'));
  } else {
    final ranked = [...indicators]..sort((a, b) => b.score.compareTo(a.score));
    insights.add(AiInsight(score >= 65 ? AiLevel.good : score >= 45 ? AiLevel.warning : AiLevel.alert,
        'Health score ${score.round()} / 100: ${healthStatus(score)}', 'Worked out from ${indicators.length} measures of the last 12 months.'));
    if (ranked.first.score >= 65) insights.add(AiInsight(AiLevel.good, 'Strongest: ${ranked.first.name} (${ranked.first.value})', ranked.first.meaning));
    for (final i in ranked.reversed.where((i) => i.score < 50).take(3)) {
      insights.add(AiInsight(i.score < 35 ? AiLevel.alert : AiLevel.warning, 'Needs attention: ${i.name} (${i.value})', '${i.meaning} ${i.advice}'));
    }
  }
  return BusinessHealth(score, indicators, insights, sales12: sales12, profit12: profit12, balances: balances);
}

// ======================================================================= Expense analysis

class ExpenseAccount {
  ExpenseAccount(this.accountId, this.account, this.group);

  final int accountId;
  final String account, group;
  final Map<DateTime, double> months = {};
  int entries = 0;
  double previous = 0;

  double get total => months.values.fold(0.0, (s, v) => s + v);
  double? get change => pctChange(total, previous);

  /// The highest month and its amount.
  (DateTime, double)? get peak {
    if (months.isEmpty) return null;
    final e = months.entries.reduce((a, b) => b.value > a.value ? b : a);
    return (e.key, e.value);
  }

  /// A month far above the account's usual (more than 1.5 times its average and two standard deviations above it).
  (DateTime, double)? spike;

  /// The month-on-month direction: rising, falling or steady.
  String trend = 'Steady';
}

class ExpenseAnalysis {
  const ExpenseAnalysis(this.accounts, this.monthTotals, this.insights, {required this.total, required this.previous, required this.sales});

  /// By amount, highest first.
  final List<ExpenseAccount> accounts;
  final List<(DateTime, double)> monthTotals;
  final List<AiInsight> insights;
  final double total, previous, sales;
}

/// Expenses of a period ([rows]) against the same length of time before it ([previousRows]) and the period's [sales].
ExpenseAnalysis expenseAnalysis(List<AiExpenseMonth> rows, List<AiExpenseMonth> previousRows, double sales, Period p) {
  final accounts = <int, ExpenseAccount>{};
  for (final r in rows) {
    final a = accounts.putIfAbsent(r.accountId, () => ExpenseAccount(r.accountId, r.account, r.group));
    a.months[r.month] = (a.months[r.month] ?? 0) + r.amount;
    a.entries += r.entries;
  }
  for (final r in previousRows) {
    accounts.putIfAbsent(r.accountId, () => ExpenseAccount(r.accountId, r.account, r.group)).previous += r.amount;
  }
  final allMonths = <DateTime>[for (var m = _monthOf(p.from); !m.isAfter(_monthOf(p.to)); m = DateTime(m.year, m.month + 1)) m];
  for (final a in accounts.values) {
    final series = [for (final m in allMonths) a.months[m] ?? 0.0];
    if (series.length >= 3) {
      final mean = _mean(series), sd = _stdDev(series);
      final peak = a.peak;
      if (peak != null && mean > 0 && peak.$2 > mean * 1.5 && peak.$2 > mean + 2 * sd * .8) a.spike = peak;
      final (_, slope) = linearFit(series);
      if (mean > 0 && slope / mean > .08) a.trend = 'Rising';
      if (mean > 0 && slope / mean < -.08) a.trend = 'Falling';
    }
  }
  final list = accounts.values.where((a) => a.total.abs() > 0.005 || a.previous.abs() > 0.005).toList()..sort((a, b) => b.total.compareTo(a.total));
  final total = list.fold(0.0, (s, a) => s + a.total), previous = list.fold(0.0, (s, a) => s + a.previous);
  final monthTotals = [for (final m in allMonths) (m, list.fold(0.0, (s, a) => s + (a.months[m] ?? 0)))];

  final insights = <AiInsight>[];
  if (list.isEmpty) {
    insights.add(const AiInsight(AiLevel.info, 'No expenses in this period', 'Nothing was posted to Expense or Trading Expenses accounts.'));
  } else {
    final change = pctChange(total, previous);
    insights.add(AiInsight(change != null && change > 15 ? AiLevel.warning : change != null && change < 0 ? AiLevel.good : AiLevel.info,
        'Total expenses ${money(total)}',
        change == null ? 'Nothing to compare with in the period before.' : '${pct(change)} against ${money(previous)} in the same length of time before.'));
    if (sales > 0) {
      final ratio = total / sales * 100;
      insights.add(AiInsight(ratio > 30 ? AiLevel.alert : ratio > 20 ? AiLevel.warning : AiLevel.good, 'Expenses are ${pct(ratio, sign: false)} of sales',
          'Every ₹100 of sales spends ₹${ratio.toStringAsFixed(0)} on expenses.'));
    }
    final top3 = list.take(3).toList();
    insights.add(AiInsight(AiLevel.info, 'Biggest: ${top3.map((a) => a.account).join(', ')}',
        'These ${top3.length} make ${pct(share(top3.fold(0.0, (s, a) => s + a.total), total), sign: false)} of all expenses.'));
    final rising = [for (final a in list) if (a.previous > 0 && (a.change ?? 0) > 20 && a.total - a.previous > total * .02) a]
      ..sort((a, b) => (b.total - b.previous).compareTo(a.total - a.previous));
    for (final a in rising.take(3)) {
      insights.add(AiInsight(AiLevel.warning, '${a.account} rose ${pct(a.change)}',
          '${money(a.previous)} → ${money(a.total)}. Bringing it back to the earlier level saves ${money(a.total - a.previous)}.'));
    }
    final fresh = [for (final a in list) if (a.previous.abs() < 0.005 && a.total > total * .02) a];
    if (fresh.isNotEmpty) {
      insights.add(AiInsight(AiLevel.info, 'New expenses: ${fresh.take(3).map((a) => a.account).join(', ')}',
          '${money(fresh.fold(0.0, (s, a) => s + a.total))} spent on heads with nothing in the period before.'));
    }
    for (final a in list.where((a) => a.spike != null).take(3)) {
      insights.add(AiInsight(AiLevel.warning, 'Unusual month for ${a.account}',
          '${money(a.spike!.$2)} in ${DateFormat('MMMM yyyy').format(a.spike!.$1)}, far above its usual ${money(a.total / math.max(1, allMonths.length))} a month.'));
    }
  }
  return ExpenseAnalysis(list, monthTotals, insights, total: total, previous: previous, sales: sales);
}

// ======================================================================= Abnormal transaction detection

enum AnomalyKind {
  largeAmount('Unusually large amount'),
  partyUnusual('Unusual for this party'),
  duplicate('Possible duplicate'),
  cashLimit('Cash limit (Income Tax)'),
  belowCost('Sold below cost'),
  backDated('Saved long after its date'),
  editedLater('Changed long after saving'),
  lateNight('Saved late at night'),
  deleted('Deleted voucher'),
  roundFigure('Large round figure');

  const AnomalyKind(this.label);

  final String label;
}

class AnomalyFlag {
  const AnomalyFlag(this.kind, this.severity, this.reason);

  final AnomalyKind kind;

  /// 1 low, 2 medium, 3 high.
  final int severity;
  final String reason;
}

class FlaggedVoucher {
  FlaggedVoucher(this.voucher);

  final AiVoucher voucher;
  final List<AnomalyFlag> flags = [];

  int get risk => flags.fold(0, (s, f) => s + f.severity);
  int get worst => flags.fold(0, (s, f) => math.max(s, f.severity));
  String get riskLabel => worst >= 3 || risk >= 5
      ? 'High'
      : worst == 2 || risk >= 3
          ? 'Medium'
          : 'Low';
  String get reasons => flags.map((f) => f.reason).join('; ');
}

class AnomalyReport {
  const AnomalyReport(this.flagged, this.checked, this.insights);

  /// Riskiest first.
  final List<FlaggedVoucher> flagged;
  final int checked;
  final List<AiInsight> insights;
}

/// Money in: Receipt, Sales Invoice, POS. Money out: Payment, Petty Cash, Purchase Bill.
const _moneyIn = {701, 3000, 4101};
const _moneyOut = {3701, 3801, 1};

/// Abnormal transactions among [vouchers]: amounts far from the usual for the voucher type (median and MAD, so a few
/// big ones do not hide each other) or for the party, possible duplicates (same type, party and amount within three
/// days), cash over the Income Tax limits (₹2 lakh received from one person in a day, Section 269ST; over ₹10,000 paid
/// to one person in a day, Section 40A(3)), sales lines below stock cost, vouchers saved or changed long after their
/// date, saved late at night, deleted, and large round figures paid out.
AnomalyReport detectAnomalies(List<AiVoucher> vouchers) {
  final live = vouchers.where((v) => !v.deleted).toList();
  final flagged = <AiVoucher, FlaggedVoucher>{};
  void flag(AiVoucher v, AnomalyKind k, int severity, String reason) =>
      flagged.putIfAbsent(v, () => FlaggedVoucher(v)).flags.add(AnomalyFlag(k, severity, reason));

  // Amounts against the type's usual.
  final byType = <int, List<AiVoucher>>{};
  for (final v in live) {
    byType.putIfAbsent(v.type, () => []).add(v);
  }
  for (final group in byType.values) {
    if (group.length < 8) continue;
    final amounts = [for (final v in group) v.amount];
    final med = _median(amounts);
    final mad = _median([for (final a in amounts) (a - med).abs()]);
    for (final v in group) {
      if (med <= 0 || v.amount < med * 3) continue;
      final z = mad > 0 ? .6745 * (v.amount - med) / mad : (v.amount >= med * 5 ? 10.0 : 0.0);
      if (z > 3.5) {
        flag(v, AnomalyKind.largeAmount, z > 8 ? 3 : 2, '${(v.amount / med).toStringAsFixed(1)}× the usual ${v.name} (${money(med)})');
      }
    }
  }

  // Amounts against what the party usually does.
  final byParty = <(int, int), List<AiVoucher>>{};
  for (final v in live) {
    if (v.partyId > 0) byParty.putIfAbsent((v.type, v.partyId), () => []).add(v);
  }
  for (final group in byParty.values) {
    if (group.length < 5) continue;
    final med = _median([for (final v in group) v.amount]);
    for (final v in group) {
      if (med > 0 && v.amount > med * 4 && v.amount - med > 5000 && !(flagged[v]?.flags.any((f) => f.kind == AnomalyKind.largeAmount) ?? false)) {
        flag(v, AnomalyKind.partyUnusual, 2, '${(v.amount / med).toStringAsFixed(1)}× what ${v.party} usually has (${money(med)})');
      }
    }
  }

  // Possible duplicates.
  final sorted = [...live]..sort((a, b) => a.date.compareTo(b.date));
  for (var i = 0; i < sorted.length; i++) {
    final a = sorted[i];
    if (a.partyId <= 0 || a.amount < 1) continue;
    for (var j = i + 1; j < sorted.length && _daysBetween(a.date, sorted[j].date) <= 3; j++) {
      final b = sorted[j];
      if (b.type == a.type && b.partyId == a.partyId && (b.amount - a.amount).abs() < 0.5) {
        final same = _daysBetween(a.date, b.date) == 0;
        flag(b, AnomalyKind.duplicate, same ? 3 : 2, 'Same party and amount as ${a.name} ${a.number} of ${day(a.date)}');
      }
    }
  }

  // Cash limits: per party and day.
  final cashIn = <(int, DateTime), List<AiVoucher>>{}, cashOut = <(int, DateTime), List<AiVoucher>>{};
  for (final v in live) {
    if (v.cash <= 0) continue;
    final key = (v.partyId > 0 ? v.partyId : -v.id, _dayOf(v.date));
    if (_moneyIn.contains(v.type)) cashIn.putIfAbsent(key, () => []).add(v);
    if (_moneyOut.contains(v.type)) cashOut.putIfAbsent(key, () => []).add(v);
  }
  for (final group in cashIn.values) {
    final total = group.fold(0.0, (s, v) => s + v.cash);
    if (total >= 200000) {
      for (final v in group) {
        flag(v, AnomalyKind.cashLimit, 3, 'Cash ${money(total)} from one party in a day: ₹2 lakh or more is not allowed (Sec. 269ST)');
      }
    }
  }
  for (final group in cashOut.values) {
    final total = group.fold(0.0, (s, v) => s + v.cash);
    if (total > 10000) {
      for (final v in group) {
        flag(v, AnomalyKind.cashLimit, 2, 'Cash ${money(total)} paid to one party in a day: over ₹10,000 is not allowed as an expense (Sec. 40A(3))');
      }
    }
  }

  for (final v in live) {
    if (v.belowCostLines > 0 && v.belowCost >= 1) {
      flag(v, AnomalyKind.belowCost, v.belowCost > math.max(500, v.amount * .1) ? 3 : 2,
          '${v.belowCostLines} line${v.belowCostLines == 1 ? '' : 's'} sold ${money(v.belowCost)} below stock cost');
    }
    final created = v.created;
    if (created != null) {
      final late = _daysBetween(v.date, created);
      if (late > 7) flag(v, AnomalyKind.backDated, late > 30 ? 2 : 1, 'Saved $late days after its date');
      final h = created.hour;
      if (h >= 23 || h < 5) flag(v, AnomalyKind.lateNight, 1, 'Saved at ${DateFormat('h:mm a').format(created)}');
      final edited = v.edited;
      if (edited != null) {
        final after = _daysBetween(created, edited);
        if (after > 2) flag(v, AnomalyKind.editedLater, after > 30 ? 2 : 1, 'Changed $after days after it was saved (${day(edited)})');
      }
    }
    if (_moneyOut.contains(v.type) || v.type == 3901) {
      if (v.amount >= 25000 && v.amount % 5000 == 0) flag(v, AnomalyKind.roundFigure, 1, 'Round figure ${money(v.amount)} paid out');
    }
  }
  for (final v in vouchers.where((v) => v.deleted)) {
    flag(v, AnomalyKind.deleted, v.amount >= 10000 ? 2 : 1,
        'Deleted${v.edited == null ? '' : ' on ${day(v.edited!)}'}${v.createdBy.isEmpty ? '' : ' by ${v.createdBy}'}');
  }

  // A check that most vouchers trip is how this business works (old records typed in later, entries after closing
  // time, payments in round sums), not something abnormal: left out, and said so.
  final skipped = <AnomalyKind>[];
  if (live.length >= 20) {
    for (final k in const [AnomalyKind.backDated, AnomalyKind.lateNight, AnomalyKind.editedLater, AnomalyKind.roundFigure]) {
      final n = flagged.values.where((f) => !f.voucher.deleted && f.flags.any((x) => x.kind == k)).length;
      if (n > live.length * .25) {
        skipped.add(k);
        for (final f in flagged.values) {
          f.flags.removeWhere((x) => x.kind == k);
        }
      }
    }
    flagged.removeWhere((_, f) => f.flags.isEmpty);
  }

  final list = flagged.values.toList()
    ..sort((a, b) => b.worst != a.worst ? b.worst.compareTo(a.worst) : b.risk != a.risk ? b.risk.compareTo(a.risk) : b.voucher.amount.compareTo(a.voucher.amount));
  final insights = <AiInsight>[];
  final high = list.where((f) => f.riskLabel == 'High').length;

  if (list.isEmpty) {
    insights.add(AiInsight(AiLevel.good, 'Nothing unusual found', '${live.length} vouchers checked.'));
  } else {
    insights.add(AiInsight(high > 0 ? AiLevel.alert : AiLevel.warning, '${list.length} vouchers to look at, $high high risk',
        '${live.length} vouchers checked. Tap one in the list to open it.'));
    final counts = <AnomalyKind, int>{};
    final amounts = <AnomalyKind, double>{};
    for (final f in list) {
      for (final k in {for (final x in f.flags) x.kind}) {
        counts[k] = (counts[k] ?? 0) + 1;
        amounts[k] = (amounts[k] ?? 0) + f.voucher.amount;
      }
    }
    String advice(AnomalyKind k) => switch (k) {
          AnomalyKind.duplicate => 'Check whether the same bill was entered twice.',
          AnomalyKind.cashLimit => 'Take such amounts by bank, UPI or cheque instead.',
          AnomalyKind.belowCost => 'Check the selling rates and discounts given.',
          AnomalyKind.deleted => 'Make sure each deletion was approved.',
          AnomalyKind.largeAmount || AnomalyKind.partyUnusual => 'Confirm the amount is right and was approved.',
          AnomalyKind.backDated || AnomalyKind.editedLater => 'Back-dated or changed entries can hide mistakes; check who did them.',
          AnomalyKind.lateNight => 'Entries outside working hours are worth a look.',
          AnomalyKind.roundFigure => 'Round payments without a bill can be advances or estimates; make sure they are settled.',
        };
    final byCount = counts.entries.toList()..sort((a, b) => b.value.compareTo(a.value));
    for (final e in byCount.take(5)) {
      insights.add(AiInsight(e.key == AnomalyKind.cashLimit || e.key == AnomalyKind.duplicate ? AiLevel.alert : AiLevel.warning,
          '${e.key.label}: ${e.value}', '${money(amounts[e.key]!)} in all. ${advice(e.key)}'));
    }
    final people = <String, int>{};
    for (final f in list) {
      if (f.voucher.createdBy.isNotEmpty) people[f.voucher.createdBy] = (people[f.voucher.createdBy] ?? 0) + 1;
    }
    if (people.length > 1) {
      final top = people.entries.reduce((a, b) => b.value > a.value ? b : a);
      if (top.value >= list.length * .6 && top.value >= 3) {
        insights.add(AiInsight(AiLevel.info, 'Most were entered by ${top.key}', '${top.value} of the ${list.length} vouchers flagged.'));
      }
    }
  }
  if (skipped.isNotEmpty) {
    insights.insert(1, AiInsight(AiLevel.info, 'Not checked: ${skipped.map((k) => k.label.toLowerCase()).join(', ')}',
        'Most of your vouchers are like this, so it is your normal way of working rather than something unusual.'));
  }
  return AnomalyReport(list, live.length, insights);
}

// ======================================================================= Customer insights

class CustomerInsight {
  CustomerInsight(this.customer, this.segment, this.action, {this.gap, this.daysSince, this.nextExpected, this.daysSincePaid});

  final AiCustomer customer;
  final String segment, action;

  /// Average days between bills; days since the last bill; when the next bill is due by habit; days since the last
  /// payment (balance due only).
  final double? gap;
  final int? daysSince;
  final DateTime? nextExpected;
  final int? daysSincePaid;

  bool get slowPayer => (daysSincePaid ?? 0) > 60 && customer.balance > 0.5;
}

class CustomerInsights {
  const CustomerInsights(this.customers, this.insights);

  final List<CustomerInsight> customers;
  final List<AiInsight> insights;
}

const customerSegments = ['Champion', 'Loyal', 'Regular', 'New', 'At risk', 'Lost', 'One-time', 'Not buying'];

/// Each customer's habit as on [asOn]: Champions (the top fifth by sales, still buying), Loyal (four or more bills,
/// still buying), At risk (a regular who has gone twice their usual gap without a bill), Lost (nothing in six months),
/// New and One-time buyers; slow payers (money due and nothing paid in 60 days); when each is due to buy again.
CustomerInsights customerInsights(List<AiCustomer> rows, DateTime asOn) {
  asOn = _dayOf(asOn);
  final buyers = [...rows.where((c) => c.bills > 0)]..sort((a, b) => b.net.compareTo(a.net));
  final topCut = buyers.isEmpty ? double.infinity : buyers[math.max(0, (buyers.length / 5).ceil() - 1)].net;
  final out = <CustomerInsight>[];
  for (final c in rows) {
    final since = c.lastBillEver == null ? null : _daysBetween(c.lastBillEver!, asOn);
    final gap = c.bills >= 2 && c.firstBill != null && c.lastBill != null ? _daysBetween(c.firstBill!, c.lastBill!) / (c.bills - 1) : null;
    final next = gap == null || c.lastBill == null ? null : c.lastBill!.add(Duration(days: math.max(1, gap.round())));
    final paidSince = c.balance > 0.5 ? (c.lastPaid == null ? (since ?? 9999) : _daysBetween(c.lastPaid!, asOn)) : null;
    final usual = gap == null ? 30.0 : math.max(gap, 7.0);
    final String segment;
    if (since == null) {
      segment = 'Not buying';
    } else if (since > 180) {
      segment = 'Lost';
    } else if (c.bills >= 2 && since > math.max(30, usual * 2)) {
      segment = 'At risk';
    } else if (c.bills == 0) {
      segment = since > 90 ? 'Lost' : 'At risk';
    } else if (c.net >= topCut && c.net > 0 && since <= math.max(30, usual * 1.5)) {
      segment = 'Champion';
    } else if (c.bills >= 4) {
      segment = 'Loyal';
    } else if (c.bills == 1) {
      segment = since <= 30 ? 'New' : 'One-time';
    } else {
      segment = 'Regular';
    }
    final slow = (paidSince ?? 0) > 60;
    final action = switch (segment) {
      'At risk' => 'Call: has not bought for $since days (usually every ${usual.round()})',
      'Lost' => 'Win back with an offer',
      'Champion' => 'Thank and reward: a top customer',
      'New' => 'Follow up to make a regular',
      'One-time' => 'Invite back',
      'Not buying' => 'Collect the balance',
      _ => next != null && !next.isBefore(asOn) && _daysBetween(asOn, next) <= 7 ? 'Due to buy by ${day(next)}' : 'Keep in touch',
    };
    out.add(CustomerInsight(c, segment, slow ? 'Collect ${money(c.balance)}: nothing paid in $paidSince days. $action' : action,
        gap: gap, daysSince: since, nextExpected: next, daysSincePaid: paidSince));
  }
  int rank(String s) => customerSegments.indexOf(s);
  out.sort((a, b) => rank(a.segment) != rank(b.segment) ? rank(a.segment).compareTo(rank(b.segment)) : b.customer.net.compareTo(a.customer.net));

  final insights = <AiInsight>[];
  final total = buyers.fold(0.0, (s, c) => s + c.net);
  if (rows.isEmpty) {
    insights.add(const AiInsight(AiLevel.info, 'No customer sales in this period', 'Sales to cash or walk-in customers are not counted per customer.'));
  } else {
    final atRisk = out.where((c) => c.segment == 'At risk').toList();
    if (atRisk.isNotEmpty) {
      final value = atRisk.fold(0.0, (s, c) => s + c.customer.net);
      insights.add(AiInsight(AiLevel.alert, '${atRisk.length} regular customers stopped buying',
          'They bought ${money(value)} in this period. Top: ${atRisk.take(3).map((c) => c.customer.name).join(', ')}.'));
    }
    final lost = out.where((c) => c.segment == 'Lost').length;
    if (lost > 0) insights.add(AiInsight(AiLevel.warning, '$lost customers lost', 'No bill in over six months.'));
    final due = [
      for (final c in out)
        if (c.nextExpected != null && !c.nextExpected!.isBefore(asOn) && _daysBetween(asOn, c.nextExpected!) <= 7 && c.segment != 'At risk') c
    ];
    if (due.isNotEmpty) {
      insights.add(AiInsight(AiLevel.info, '${due.length} customers due to buy this week', due.take(5).map((c) => c.customer.name).join(', ')));
    }
    final slow = out.where((c) => c.slowPayer).toList()..sort((a, b) => b.customer.balance.compareTo(a.customer.balance));
    if (slow.isNotEmpty) {
      insights.add(AiInsight(AiLevel.warning, '${slow.length} slow payers owe ${money(slow.fold(0.0, (s, c) => s + c.customer.balance))}',
          'Nothing paid in 60 days. Biggest: ${slow.take(3).map((c) => '${c.customer.name} ${money(c.customer.balance)}').join(', ')}.'));
    }
    if (buyers.length >= 5 && total > 0) {
      final top5 = share(buyers.take(5).fold(0.0, (s, c) => s + c.net), total);
      insights.add(top5 > 50
          ? AiInsight(AiLevel.warning, 'Top 5 customers make ${pct(top5, sign: false)} of sales',
              'Losing one of them would hurt; widen the customer base.')
          : AiInsight(AiLevel.good, 'Sales are well spread', 'The top 5 customers make ${pct(top5, sign: false)} of sales.'));
    }
    final champions = out.where((c) => c.segment == 'Champion').length;
    if (champions > 0) insights.add(AiInsight(AiLevel.good, '$champions champion customers', 'The top fifth by sales, still buying regularly.'));
  }
  return CustomerInsights(out, insights);
}

// ======================================================================= Smart stock reorder

class ReorderItem {
  ReorderItem(this.productId, this.product, this.unit, this.group,
      {required this.stock, required this.stockValue, required this.perDay, this.lastSale, required this.suggested, required this.status});

  final int productId;
  final String product, unit, group;
  final double stock, stockValue, perDay, suggested;
  final DateTime? lastSale;
  final String status;

  /// Days the stock lasts at the present rate (null: not selling).
  double? get daysOfCover => perDay <= 0 ? null : math.max(0, stock) / perDay;
}

const reorderStatuses = ['Out of stock', 'Reorder now', 'Reorder soon', 'OK', 'Overstock', 'Dead stock', 'No sales'];

class StockReorder {
  const StockReorder(this.items, this.insights);

  final List<ReorderItem> items;
  final List<AiInsight> insights;
}

/// Stock against the rate it sells: [stock] on the period's last day, [sold] in the period (product id → net quantity
/// and last sale). Out of stock / Reorder now (under a week) / Reorder soon (under half of [targetDays]) / OK /
/// Overstock (over six months) / Dead stock (in stock, no sale for 90 days); the suggested order brings the stock to
/// [targetDays] of sales.
StockReorder stockReorder(List<StockRow> stock, Map<int, (double, DateTime?)> sold, Period p, {int targetDays = 30, Set<int> stockFree = const {}}) {
  final days = math.max(1, _daysBetween(p.from, p.to) + 1);
  final byProduct = <int, StockRow>{};
  final qty = <int, double>{}, value = <int, double>{};
  for (final r in stock) {
    if (r.productId <= 0) continue;
    byProduct.putIfAbsent(r.productId, () => r);
    qty[r.productId] = (qty[r.productId] ?? 0) + r.balanceQty;
    value[r.productId] = (value[r.productId] ?? 0) + r.balanceValue;
  }
  final items = <ReorderItem>[];
  for (final id in {...byProduct.keys, ...sold.keys}) {
    if (stockFree.contains(id)) continue;
    final r = byProduct[id];
    if (r == null) continue;
    final (soldQty, last) = sold[id] ?? (0.0, null);
    final perDay = math.max(0.0, soldQty) / days;
    final have = qty[id] ?? 0;
    final cover = perDay <= 0 ? null : math.max(0, have) / perDay;
    final idle = last == null ? days : _daysBetween(last, p.to);
    final status = perDay > 0 && have <= 0
        ? 'Out of stock'
        : cover != null && cover < 7
            ? 'Reorder now'
            : cover != null && cover < targetDays / 2
                ? 'Reorder soon'
                : have > 0 && idle >= 90
                    ? 'Dead stock'
                    : cover != null && cover > 180
                        ? 'Overstock'
                        : perDay > 0
                            ? 'OK'
                            : have > 0
                                ? 'Dead stock'
                                : 'No sales';
    if (status == 'No sales') continue;
    // Whole packs, bottles, pieces: rounded up.
    final suggested = perDay <= 0 ? 0.0 : math.max(0.0, perDay * targetDays - math.max(0, have)).ceilToDouble();
    items.add(ReorderItem(id, r.product, r.unit, r.group,
        stock: have, stockValue: value[id] ?? 0, perDay: perDay, lastSale: last, suggested: status == 'OK' || status == 'Overstock' ? 0 : suggested, status: status));
  }
  int rank(String s) => reorderStatuses.indexOf(s);
  items.sort((a, b) => rank(a.status) != rank(b.status)
      ? rank(a.status).compareTo(rank(b.status))
      : (a.daysOfCover ?? double.infinity).compareTo(b.daysOfCover ?? double.infinity) != 0
          ? (a.daysOfCover ?? double.infinity).compareTo(b.daysOfCover ?? double.infinity)
          : b.stockValue.compareTo(a.stockValue));

  final insights = <AiInsight>[];
  List<ReorderItem> of(String s) => items.where((i) => i.status == s).toList();
  final out = of('Out of stock'), now = of('Reorder now'), soon = of('Reorder soon'), dead = of('Dead stock'), over = of('Overstock');
  if (items.isEmpty) {
    insights.add(const AiInsight(AiLevel.info, 'No stock or sales to work from', 'Products with stock or sales in the period show here.'));
  } else {
    if (out.isNotEmpty) {
      insights.add(AiInsight(AiLevel.alert, '${out.length} selling products are out of stock',
          '${out.take(4).map((i) => i.product).join(', ')}. Each day out of stock loses sales.'));
    }
    if (now.isNotEmpty) {
      insights.add(AiInsight(AiLevel.warning, '${now.length} run out within a week', now.take(4).map((i) => '${i.product} (${i.daysOfCover!.toStringAsFixed(0)} days)').join(', ')));
    }
    if (soon.isNotEmpty) insights.add(AiInsight(AiLevel.info, '${soon.length} to reorder soon', soon.take(4).map((i) => i.product).join(', ')));
    if (dead.isNotEmpty) {
      final v = dead.fold(0.0, (s, i) => s + i.stockValue);
      insights.add(AiInsight(AiLevel.warning, '${money(v)} stuck in dead stock',
          '${dead.length} products with no sale in 90 days. Clear them with an offer or return them to the supplier.'));
    }
    if (over.isNotEmpty) {
      final v = over.fold(0.0, (s, i) => s + i.stockValue);
      insights.add(AiInsight(AiLevel.info, '${money(v)} in overstock', '${over.length} products with more than six months of stock. Buy less of these.'));
    }
    if (out.isEmpty && now.isEmpty) insights.add(const AiInsight(AiLevel.good, 'No product is about to run out', 'Every selling product has more than a week of stock.'));
  }
  return StockReorder(items, insights);
}
