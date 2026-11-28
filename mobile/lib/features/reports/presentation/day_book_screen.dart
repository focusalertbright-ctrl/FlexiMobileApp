import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

import '../../../core/format.dart';
import '../../masters/application/master_providers.dart';
import '../../masters/data/master_repositories.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/master_search.dart';
import '../application/report_providers.dart';
import '../domain/report_models.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// Day Book: every approved voucher that posts to accounts, date by date, with its debits and credits.
class DayBookScreen extends ConsumerWidget {
  const DayBookScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final reports = ref.watch(reportRepositoryProvider);
    return ReportFrame<List<DayBookRow>>(
      title: 'Day Book',
      load: reports.dayBook,
      table: dayBookTable,
      chart: (rows) => ReportChart.top('Debit by voucher type', [for (final r in rows) (r.voucherName, r.debit)]),
      builder: (context, rows) {
        final vouchers = {for (final r in rows) (r.voucherType, r.voucherId)};
        final debit = rows.fold<double>(0.0, (s, r) => s + r.debit);
        final credit = rows.fold<double>(0.0, (s, r) => s + r.credit);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([('Vouchers', '${vouchers.length}'), ('Debit', money(debit)), ('Credit', money(credit))]),
          Expanded(
            child: ReportGrid(
              table: dayBookTable(rows),
              hint: 'Tap a row to open its voucher',
              canTap: (i) => rows[i].voucherId != 0,
              onTap: (i) => openVoucher(context, rows[i].voucherType, rows[i].voucherId),
            ),
          ),
        ]);
      },
    );
  }
}

/// An account's Ledger (a group: every account under it): opening balance, movements with the other side, running
/// balance, closing balance.
class LedgerScreen extends ConsumerStatefulWidget {
  const LedgerScreen({super.key, this.account});

  final MasterOption? account;

  @override
  ConsumerState<LedgerScreen> createState() => _LedgerScreenState();
}

class _LedgerScreenState extends ConsumerState<LedgerScreen> {
  late MasterOption? _account = widget.account;

  @override
  Widget build(BuildContext context) {
    final reports = ref.watch(reportRepositoryProvider);
    final customers = ref.watch(customerRepositoryProvider);
    return ReportFrame<List<LedgerRow>>(
      title: _account?.name ?? 'Ledger',
      filterKey: _account?.id,
      ready: _account != null,
      notReady: 'Choose the account.',
      load: (p) => reports.ledger(_account!.id, p),
      filterText: _account == null ? '' : 'Account: ${_account!.name}',
      table: ledgerTable,
      chart: ledgerChart,
      // As the Account Master lists them: its account types, without Opening / Closing Stock.
      filters: MasterField(key: const Key('ledgerAccount'), label: 'Account', value: _account,
          search: (q) => customers.search(q, accountTypes: CustomerRepository.groupTypes.toSet(), except: CustomerRepository.stockAccounts),
          onChanged: (a) => setState(() => _account = a)),
      builder: (context, rows) {
        final debit = rows.where((r) => !r.isOpening).fold<double>(0.0, (s, r) => s + r.debit);
        final credit = rows.where((r) => !r.isOpening).fold<double>(0.0, (s, r) => s + r.credit);
        final opening = rows.isEmpty ? 0.0 : rows.first.balance;
        final closing = rows.isEmpty ? 0.0 : rows.last.balance;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Opening', '${money(opening.abs())} ${drCr(opening)}'),
            ('Debit', money(debit)),
            ('Credit', money(credit)),
            ('Closing', '${money(closing.abs())} ${drCr(closing)}'),
          ]),
          Expanded(
            child: ReportGrid(
              table: ledgerTable(rows),
              hint: 'Tap a row to open its voucher',
              emphasis: {for (var i = 0; i < rows.length; i++) if (rows[i].isOpening) i},
              canTap: (i) => !rows[i].isOpening,
              onTap: (i) => openVoucher(context, rows[i].voucherType, rows[i].voucherId),
            ),
          ),
        ]);
      },
    );
  }
}

ReportTable dayBookTable(List<DayBookRow> rows) => ReportTable(
      columns: const [
        ReportColumn('Date'),
        ReportColumn('Voucher', flex: 2),
        ReportColumn('No', flex: 2),
        ReportColumn('Account', flex: 3),
        ReportColumn('Debit', numeric: true, flex: 2),
        ReportColumn('Credit', numeric: true, flex: 2),
      ],
      rows: [for (final r in rows) [r.date, r.voucherName, r.number, r.account, r.debit == 0 ? null : r.debit, r.credit == 0 ? null : r.credit]],
      totals: ['Total', '', '', '', rows.fold<double>(0.0, (s, r) => s + r.debit), rows.fold<double>(0.0, (s, r) => s + r.credit)],
    );

/// The ledger with its opening line and the running balance (Dr / Cr).
ReportTable ledgerTable(List<LedgerRow> rows) {
  String balance(double b) => '${money(b.abs())} ${drCr(b)}'.trim();
  final moves = rows.where((r) => !r.isOpening);
  return ReportTable(
    columns: const [
      ReportColumn('Date'),
      ReportColumn('Voucher', flex: 2),
      ReportColumn('No'),
      ReportColumn('Particulars', flex: 3),
      ReportColumn('Debit', numeric: true, flex: 2),
      ReportColumn('Credit', numeric: true, flex: 2),
      ReportColumn('Balance', flex: 2),
    ],
    rows: [
      for (final r in rows)
        r.isOpening
            ? [r.date, 'Opening balance', '', '', null, null, balance(r.balance)]
            : [r.date, r.voucherName, r.number, r.particulars, r.debit == 0 ? null : r.debit, r.credit == 0 ? null : r.credit, balance(r.balance)],
    ],
    totals: ['Total', '', '', '', moves.fold<double>(0.0, (s, r) => s + r.debit), moves.fold<double>(0.0, (s, r) => s + r.credit),
        rows.isEmpty ? '' : balance(rows.last.balance)],
  );
}

/// The balance at each month's end (debit +, credit -).
ReportChart ledgerChart(List<LedgerRow> rows) {
  final label = DateFormat('MMM yyyy');
  final months = <String, double>{};
  for (final r in rows) {
    months[label.format(r.date)] = r.balance;
  }
  return ReportChart('Balance at month end (Dr +, Cr -)', [for (final e in months.entries) (e.key, e.value)]);
}
