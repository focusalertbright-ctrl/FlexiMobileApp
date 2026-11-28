import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

import '../reports/domain/report_models.dart';
import '../reports/presentation/report_frame.dart';
import '../reports/presentation/report_grid.dart';
import '../reports/presentation/report_output.dart';
import 'audit_repository.dart';

final _time = DateFormat('dd/MM/yyyy hh:mm a');

/// The Audit Report as a table (screen, Excel, PDF): when, who, area, action, what, which record, details.
ReportTable auditTable(List<AuditRow> rows) => ReportTable(
      columns: const [
        ReportColumn('When', flex: 3),
        ReportColumn('User', flex: 3),
        ReportColumn('Area', flex: 2),
        ReportColumn('Action', flex: 2),
        ReportColumn('What', flex: 3),
        ReportColumn('Record', flex: 3),
        ReportColumn('Details', flex: 4),
      ],
      rows: [
        for (final r in rows) [_time.format(r.at), r.user, r.area, r.action, r.item, r.record, r.fullDetail],
      ],
    );

/// Company › Audit Report (owners and admins): what happened in masters, transactions, reports and settings, when and
/// by whom; today unless another period is picked, newest first.
class AuditReportScreen extends ConsumerStatefulWidget {
  const AuditReportScreen({super.key});

  @override
  ConsumerState<AuditReportScreen> createState() => _AuditReportScreenState();
}

class _AuditReportScreenState extends ConsumerState<AuditReportScreen> {
  AuditArea _area = AuditArea.all;

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(auditRepositoryProvider);
    final now = DateTime.now();
    final today = DateTime(now.year, now.month, now.day);
    return ReportFrame<List<AuditRow>>(
      title: 'Audit Report',
      filterKey: _area,
      initialPeriod: Period(today, today),
      initialPreset: 'Today',
      load: (p) => repo.rows(p, area: _area),
      filterText: _area == AuditArea.all ? '' : _area.label,
      table: auditTable,
      filters: SingleChildScrollView(
        scrollDirection: Axis.horizontal,
        padding: const EdgeInsets.symmetric(horizontal: 12),
        child: Row(children: [
          for (final a in AuditArea.values)
            Padding(
              padding: const EdgeInsets.only(right: 6),
              child: ChoiceChip(
                key: Key('auditArea-${a.name}'),
                label: Text(a.label),
                selected: _area == a,
                onSelected: (_) => setState(() => _area = a),
              ),
            ),
        ]),
      ),
      builder: (context, rows) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        SummaryTiles([
          ('Entries', '${rows.length}'),
          ('Added', '${rows.where((r) => r.action == 'Added').length}'),
          ('Changed', '${rows.where((r) => r.action == 'Changed').length}'),
          ('Deleted', '${rows.where((r) => r.action == 'Deleted').length}'),
          ('Viewed', '${rows.where((r) => r.action == 'Viewed').length}'),
        ]),
        Expanded(child: ReportGrid(table: auditTable(rows), hint: 'Newest first')),
      ]),
    );
  }
}
