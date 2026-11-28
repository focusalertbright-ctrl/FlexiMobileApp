import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/format.dart';
import '../../core/supabase/supabase_providers.dart';
import '../reports/domain/report_models.dart';
import '../reports/presentation/report_frame.dart';
import '../reports/presentation/report_grid.dart';
import '../reports/presentation/report_output.dart';
import '../transactions/domain/voucher_draft.dart';

// The platform administrator's Payment Report (public.admin_payment_report): every plan payment companies sent, with
// all its details. The server refuses anyone else.

/// One payment a company sent for a plan.
class PaymentReportRow {
  PaymentReportRow.fromJson(Map<String, dynamic> j)
      : number = (j['payment_no'] as num?)?.toInt() ?? 0,
        sentAt = DateTime.parse('${j['sent_at']}').toLocal(),
        company = '${j['company_name'] ?? ''}',
        payer = '${j['payer_name'] ?? ''}',
        payerEmail = '${j['payer_email'] ?? j['sent_by'] ?? ''}',
        product = '${j['product'] ?? ''}',
        appVersion = '${j['app_version'] ?? ''}',
        payeeName = '${j['payee_name'] ?? ''}',
        payeeUpi = '${j['payee_upi'] ?? ''}',
        gstin = '${j['company_gstin'] ?? ''}',
        mobile = '${j['company_mobile'] ?? ''}',
        email = '${j['company_email'] ?? ''}',
        owner = '${j['owner_email'] ?? ''}',
        plan = '${j['plan'] ?? ''}',
        amount = (j['amount'] as num).toDouble(),
        utr = '${j['utr'] ?? ''}',
        status = '${j['status'] ?? ''}',
        reviewedAt = j['reviewed_at'] == null ? null : DateTime.parse('${j['reviewed_at']}').toLocal(),
        reviewedBy = '${j['reviewed_by'] ?? ''}',
        note = '${j['note'] ?? ''}',
        periodStart = j['period_start'] == null ? null : DateTime.parse('${j['period_start']}').toLocal(),
        periodEnd = j['period_end'] == null ? null : DateTime.parse('${j['period_end']}').toLocal();

  /// The payment's running number.
  final int number;
  final DateTime sentAt;

  /// The company that paid, the person who sent it (name, e-mail), the company's details and owner.
  final String company, payer, payerEmail, gstin, mobile, email, owner;

  /// What was paid for: the product, the plan (its edition) and the app version it was paid from.
  final String product, plan, appVersion;

  /// Whom it was paid to: the payee name and UPI ID in force when it was sent.
  final String payeeName, payeeUpi;
  final String utr, status, reviewedBy, note;
  final double amount;
  final DateTime? reviewedAt, periodStart, periodEnd;

  /// pending → Waiting; approved / rejected as they are.
  String get statusLabel => status == 'pending' ? 'Waiting' : '${status[0].toUpperCase()}${status.substring(1)}';
}

class PaymentReportRepository {
  PaymentReportRepository(this._client);

  final SupabaseClient _client;

  /// [status]: all, pending, approved or rejected.
  Future<List<PaymentReportRow>> load(Period p, String status) async => [
        for (final r in await _client.rpc<dynamic>('admin_payment_report', params: {'p_from': isoDate(p.from), 'p_to': isoDate(p.to), 'p_status': status})
            as List)
          PaymentReportRow.fromJson(Map<String, dynamic>.from(r as Map)),
      ];
}

final paymentReportRepositoryProvider = Provider<PaymentReportRepository>((ref) => PaymentReportRepository(ref.watch(supabaseClientProvider)));

final _when = DateFormat('dd/MM/yyyy hh:mm a');

/// Every detail, for the grid, export and print; the total is of the amounts shown.
ReportTable paymentReportTable(List<PaymentReportRow> rows) => ReportTable(
      columns: const [
        ReportColumn('Payment No'),
        ReportColumn('Paid on', flex: 2),
        ReportColumn('Company', flex: 3),
        ReportColumn('Paid by', flex: 2),
        ReportColumn('Product', flex: 2),
        ReportColumn('Plan', flex: 2),
        ReportColumn('App version'),
        ReportColumn('Amount', numeric: true, flex: 2),
        ReportColumn('Paid to', flex: 2),
        ReportColumn('Paid to UPI ID', flex: 2),
        ReportColumn('UTR', flex: 2),
        ReportColumn('Status'),
        ReportColumn('Plan from', flex: 2),
        ReportColumn('Plan to', flex: 2),
        ReportColumn('Payer e-mail', flex: 3),
        ReportColumn('GSTIN', flex: 2),
        ReportColumn('Mobile', flex: 2),
        ReportColumn('Company e-mail', flex: 3),
        ReportColumn('Owner', flex: 3),
        ReportColumn('Reviewed on', flex: 2),
        ReportColumn('Reviewed by', flex: 3),
        ReportColumn('Note', flex: 3),
      ],
      rows: [
        for (final r in rows)
          [
            r.number == 0 ? '' : '${r.number}',
            _when.format(r.sentAt),
            r.company,
            r.payer,
            r.product,
            r.plan,
            r.appVersion,
            r.amount,
            r.payeeName,
            r.payeeUpi,
            r.utr,
            r.statusLabel,
            r.periodStart,
            // The last day the month covers.
            r.periodEnd?.subtract(const Duration(days: 1)),
            r.payerEmail,
            r.gstin,
            r.mobile,
            r.email,
            r.owner,
            r.reviewedAt == null ? null : _when.format(r.reviewedAt!),
            r.reviewedBy,
            r.note,
          ],
      ],
      totals: [
        'Total',
        '${rows.length} payment${rows.length == 1 ? '' : 's'}',
        ...List.filled(5, ''),
        rows.fold<double>(0.0, (s, r) => s + r.amount),
        ...List.filled(14, ''),
      ],
    );

/// Administrator › Payment Report.
class PaymentReportScreen extends ConsumerStatefulWidget {
  const PaymentReportScreen({super.key});

  @override
  ConsumerState<PaymentReportScreen> createState() => _PaymentReportScreenState();
}

class _PaymentReportScreenState extends ConsumerState<PaymentReportScreen> {
  String _status = 'all';

  static const _statuses = [('all', 'All'), ('pending', 'Waiting'), ('approved', 'Approved'), ('rejected', 'Rejected')];

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(paymentReportRepositoryProvider);
    return ReportFrame<List<PaymentReportRow>>(
      title: 'Payment Report',
      filterKey: _status,
      load: (p) => repo.load(p, _status),
      filterText: _status == 'all' ? '' : 'Status: ${_statuses.firstWhere((s) => s.$1 == _status).$2}',
      table: paymentReportTable,
      chart: (rows) => ReportChart.top('Received by plan', [for (final r in rows.where((r) => r.status == 'approved')) (r.plan, r.amount)]),
      filters: SingleChildScrollView(
        scrollDirection: Axis.horizontal,
        child: SegmentedButton<String>(
          key: const Key('paymentStatus'),
          showSelectedIcon: false,
          segments: [for (final (k, label) in _statuses) ButtonSegment(value: k, label: Text(label))],
          selected: {_status},
          onSelectionChanged: (v) => setState(() => _status = v.first),
        ),
      ),
      builder: (context, rows) {
        double sum(String status) => rows.where((r) => r.status == status).fold<double>(0.0, (s, r) => s + r.amount);
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            ('Payments', '${rows.length}'),
            ('Received', money(sum('approved'))),
            ('Waiting', money(sum('pending'))),
            ('Rejected', '${rows.where((r) => r.status == 'rejected').length}'),
          ]),
          Expanded(
            child: ReportGrid(
              table: paymentReportTable(rows),
              hint: 'Tap a payment for all its details',
              onTap: (i) => _details(context, rows[i]),
            ),
          ),
        ]);
      },
    );
  }

  void _details(BuildContext context, PaymentReportRow r) => showModalBottomSheet<void>(
        context: context,
        isScrollControlled: true,
        builder: (context) {
          final theme = Theme.of(context);
          Widget line(String label, String value, {bool copy = false}) => value.isEmpty
              ? const SizedBox.shrink()
              : ListTile(
                  dense: true,
                  title: Text(label, style: theme.textTheme.labelMedium),
                  subtitle: SelectableText(value, style: theme.textTheme.bodyLarge),
                  trailing: copy
                      ? IconButton(
                          tooltip: 'Copy',
                          icon: const Icon(Icons.copy, size: 18),
                          onPressed: () => Clipboard.setData(ClipboardData(text: value)),
                        )
                      : null,
                );
          return DraggableScrollableSheet(
            expand: false,
            initialChildSize: .75,
            maxChildSize: .95,
            builder: (context, scroll) => ListView(controller: scroll, padding: const EdgeInsets.only(bottom: 24), children: [
              Padding(
                padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
                child: Row(children: [
                  Expanded(child: Text(r.company, style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w700))),
                  Text('₹${money(r.amount)}', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w800)),
                ]),
              ),
              line('Payment No', r.number == 0 ? '' : '${r.number}'),
              line('Status', r.statusLabel),
              line('Paid on', _when.format(r.sentAt)),
              line('Paid by', r.payer),
              line('Payer e-mail', r.payerEmail, copy: true),
              line('Product', r.product),
              line('Plan', r.plan),
              line('App version', r.appVersion),
              line('Paid to', r.payeeName),
              line('Paid to UPI ID', r.payeeUpi, copy: true),
              line('UTR', r.utr, copy: true),
              if (r.periodStart != null) line('Plan period', '${day(r.periodStart!)} to ${day(r.periodEnd!.subtract(const Duration(days: 1)))}'),
              line('Reviewed on', r.reviewedAt == null ? '' : _when.format(r.reviewedAt!)),
              line('Reviewed by', r.reviewedBy),
              line('Note', r.note),
              const Divider(),
              line('Owner', r.owner, copy: true),
              line('Company mobile', r.mobile, copy: true),
              line('Company e-mail', r.email, copy: true),
              line('GSTIN', r.gstin, copy: true),
            ]),
          );
        },
      );
}
