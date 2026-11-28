import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

import '../../../core/format.dart';
import '../../../core/settings/company_settings.dart';
import '../../masters/application/master_providers.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/master_search.dart';
import '../application/report_providers.dart';
import '../domain/cash_bank_book.dart';
import '../domain/report_models.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// Cash Book's and Bank Book's balance carried forward: the company's (saved on the server, any phone, any user).
class CarryForwardController extends CompanySettingController<CarryForwardChoice> {
  @override
  String get key => 'cashBankCarryForward';
  @override
  String get legacyKey => 'report.cashBankCarryForward';
  @override
  CarryForwardChoice get defaults => const CarryForwardChoice();
  @override
  CarryForwardChoice decode(Object? json) => CarryForwardChoice.fromJson(json);
  @override
  Object? encode(CarryForwardChoice value) => value.toJson();
}

final carryForwardProvider = NotifierProvider<CarryForwardController, CarryForwardChoice>(CarryForwardController.new);

/// Cash Book ([bank] false: the Cash accounts, account type 5) or Bank Book (the Bank accounts, account type 4): every
/// account of the kind or one picked, with the balance carried forward daily, monthly or not at all.
class CashBankBookScreen extends ConsumerStatefulWidget {
  const CashBankBookScreen({super.key, required this.bank});

  final bool bank;

  @override
  ConsumerState<CashBankBookScreen> createState() => _CashBankBookScreenState();
}

class _CashBankBookScreenState extends ConsumerState<CashBankBookScreen> {
  MasterOption? _account;

  String get _title => widget.bank ? 'Bank Book' : 'Cash Book';
  String get _all => widget.bank ? 'All bank accounts' : 'All cash accounts';

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    final customers = ref.watch(customerRepositoryProvider);
    final allAccounts = _account == null;
    final mode = ref.watch(carryForwardProvider).of(bank: widget.bank);
    return ReportFrame<({Period period, List<LedgerRow> rows})>(
      title: _title,
      filterKey: _account?.id,
      load: (p) async => (period: p, rows: await reports.cashBankBook(bank: widget.bank, accountId: _account?.id ?? 0, p: p)),
      filterText: '${_account == null ? _all : 'Account: ${_account!.name}'} · Balance carried forward: ${mode.label}',
      table: (run) => cashBankBookTable(cashBankBookLines(run.rows, mode, run.period.from), mode, showAccount: allAccounts),
      chart: (run) => cashBankBookChart(cashBankBookLines(run.rows, mode, run.period.from), mode),
      filters: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        MasterField(
          key: const Key('cashBankAccount'),
          label: 'Account ($_all when empty)',
          value: _account,
          clearable: true,
          search: (q) => customers.search(q, accountTypes: {widget.bank ? 4 : 5}),
          onChanged: (a) => setState(() => _account = a),
        ),
        const SizedBox(height: 8),
        Text('Balance carried forward (for the company)', style: Theme.of(context).textTheme.labelMedium),
        const SizedBox(height: 4),
        SegmentedButton<CarryForward>(
          key: const Key('cashBankCarryForward'),
          showSelectedIcon: false,
          segments: [for (final m in CarryForward.values) ButtonSegment(value: m, label: Text(m.label))],
          selected: {mode},
          onSelectionChanged: (v) {
            final choice = ref.read(carryForwardProvider);
            ref.read(carryForwardProvider.notifier).save(choice.withMode(v.first, bank: widget.bank));
          },
        ),
      ]),
      builder: (context, run) {
        final lines = cashBankBookLines(run.rows, mode, run.period.from);
        final entries = lines.where((l) => l.isEntry);
        final opening = lines.isEmpty ? 0.0 : lines.first.balance;
        final closing = lines.isEmpty ? 0.0 : lines.last.balance;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Opening', '${money(opening.abs())} ${drCr(opening)}'),
            ('Receipts', money(entries.fold<double>(0.0, (s, l) => s + l.debit))),
            ('Payments', money(entries.fold<double>(0.0, (s, l) => s + l.credit))),
            ('Closing', '${money(closing.abs())} ${drCr(closing)}'),
          ]),
          Expanded(
            child: ReportGrid(
              table: cashBankBookTable(lines, mode, showAccount: allAccounts),
              hint: 'Tap a row to open its voucher',
              emphasis: {for (var i = 0; i < lines.length; i++) if (!lines[i].isEntry) i},
              canTap: (i) => lines[i].isEntry,
              onTap: (i) => openVoucher(context, lines[i].row!.voucherType, lines[i].row!.voucherId),
            ),
          ),
        ]);
      },
    );
  }
}

String _balance(double b) => '${money(b.abs())} ${drCr(b)}'.trim();

String _periodName(BookLine l, CarryForward mode) => switch (mode) {
      CarryForward.daily => '',
      CarryForward.monthly => ' · ${DateFormat('MMM yyyy').format(l.date)}',
      CarryForward.none => '',
    };

/// The book as printed and exported: opening and closing lines (bold on screen) around each day's / month's entries.
ReportTable cashBankBookTable(List<BookLine> lines, CarryForward mode, {required bool showAccount}) {
  final entries = lines.where((l) => l.isEntry);
  return ReportTable(
    columns: [
      const ReportColumn('Date'),
      const ReportColumn('Voucher', flex: 2),
      const ReportColumn('No'),
      const ReportColumn('Particulars', flex: 3),
      if (showAccount) const ReportColumn('Account', flex: 2),
      const ReportColumn('Receipts', numeric: true, flex: 2),
      const ReportColumn('Payments', numeric: true, flex: 2),
      const ReportColumn('Balance', flex: 2),
    ],
    rows: [
      for (final l in lines)
        switch (l.kind) {
          BookLineKind.opening => [l.date, 'Opening balance${_periodName(l, mode)}', '', '', if (showAccount) '', null, null, _balance(l.balance)],
          BookLineKind.closing => [l.date, 'Closing balance${_periodName(l, mode)}', '', '', if (showAccount) '', l.debit, l.credit, _balance(l.balance)],
          BookLineKind.entry => [
              l.date,
              l.row!.voucherName,
              l.row!.number,
              l.row!.particulars,
              if (showAccount) l.row!.account,
              l.debit == 0 ? null : l.debit,
              l.credit == 0 ? null : l.credit,
              _balance(l.balance),
            ],
        },
    ],
    totals: [
      'Total', '', '', '', if (showAccount) '',
      entries.fold<double>(0.0, (s, l) => s + l.debit),
      entries.fold<double>(0.0, (s, l) => s + l.credit),
      lines.isEmpty ? '' : _balance(lines.last.balance),
    ],
  );
}

/// The closing balance of each day / month (by month when not carried forward), debit +, credit −.
ReportChart cashBankBookChart(List<BookLine> lines, CarryForward mode) {
  final label = mode == CarryForward.daily ? DateFormat('dd MMM') : DateFormat('MMM yyyy');
  final points = <String, double>{};
  for (final l in lines) {
    if (l.kind != BookLineKind.opening) points[label.format(l.date)] = l.balance;
  }
  return ReportChart('Closing balance (Dr +, Cr -)', [for (final e in points.entries) (e.key, e.value)]);
}
