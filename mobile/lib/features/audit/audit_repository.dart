import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/supabase/company_scoped_db.dart';
import '../company/application/company_providers.dart';
import '../reports/domain/report_models.dart';
import '../transactions/domain/voucher_draft.dart';

/// What the Audit Report shows (supabase/migrations/20270113000100_audit_log_pos_suspend.sql).
enum AuditArea {
  all('', 'All'),
  masters('Masters', 'Masters'),
  transactions('Transactions', 'Transactions'),
  reports('Reports', 'Reports'),
  settings('Settings', 'Settings');

  const AuditArea(this.key, this.label);

  final String key, label;
}

/// One thing that happened: when (the company's time), who, where, what, to which record.
class AuditRow {
  AuditRow.fromJson(Map<String, dynamic> j)
      : at = DateTime.parse('${j['at']}'),
        user = '${j['user_label'] ?? ''}',
        area = '${j['area'] ?? ''}',
        action = '${j['action'] ?? ''}',
        item = '${j['item'] ?? ''}',
        record = '${j['record'] ?? ''}',
        detail = '${j['detail'] ?? ''}',
        more = (j['more'] as num?)?.toInt() ?? 0;

  final DateTime at;
  final String user, area, action, item, record, detail;

  /// Rows of the same save left out (a company made from the template adds hundreds).
  final int more;

  /// The detail, with the rows left out.
  String get fullDetail => [if (detail.isNotEmpty) detail, if (more > 0) '+$more more'].join(' · ');
}

class AuditRepository {
  AuditRepository(this._db);

  final CompanyScopedDb _db;

  /// A period's audit, newest first (at most 5,000 rows); owners and admins.
  Future<List<AuditRow>> rows(Period p, {AuditArea area = AuditArea.all}) async {
    final raw = await _db.rpc<dynamic>('report_audit', params: {'p_from': isoDate(p.from), 'p_to': isoDate(p.to), 'p_area': area.key}) as List? ?? const [];
    return [for (final r in raw) AuditRow.fromJson(Map<String, dynamic>.from(r as Map))];
  }

  /// Records that [report] was opened for [detail] (its period). Never fails the report.
  Future<void> reportViewed(String report, String detail) async {
    try {
      await _db.rpc<dynamic>('log_report_view', params: {'p_report': report, 'p_detail': detail});
    } catch (_) {
      // An older server, or no network: the report still shows.
    }
  }
}

final auditRepositoryProvider = Provider<AuditRepository>((ref) => AuditRepository(ref.watch(companyDbProvider)));
