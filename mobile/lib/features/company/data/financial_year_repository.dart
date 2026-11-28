import '../../../core/supabase/company_scoped_db.dart';

/// A financial year of the company (fl_finacialyear).
class FinancialYear {
  const FinancialYear({required this.id, required this.start, required this.end});

  final int id;
  final DateTime start;
  final DateTime end;

  /// 01/04/2026 - 31/03/2027: 2026-27.
  String get label => '${start.year}-${(end.year % 100).toString().padLeft(2, '0')}';
}

/// The company's years and the working one, with the years the roll-over just created.
class WorkingYear {
  const WorkingYear({required this.years, required this.currentId, this.started = const []});

  /// Newest first.
  final List<FinancialYear> years;
  final int currentId;

  /// Labels of the years created when this was loaded (a new financial year arrived).
  final List<String> started;

  FinancialYear? get current => years.where((y) => y.id == currentId).firstOrNull;
}

/// The company's financial years (roll_financial_year, set_financial_year).
class FinancialYearRepository {
  FinancialYearRepository(this._db);

  final CompanyScopedDb _db;

  /// Creates the next year(s) when the latest one has ended (and makes the newest the working year), then lists them.
  Future<WorkingYear> load() async {
    final rolled = Map<String, dynamic>.from(await _db.rpc<dynamic>('roll_financial_year') as Map);
    final rows = await _db.select('fl_finacialyear', 'fmasterid, fstdate, fenddt').neq('fmasterid', 0).order('fstdate', ascending: false);
    final years = [
      for (final r in rows)
        FinancialYear(id: (r['fmasterid'] as num).toInt(), start: DateTime.parse('${r['fstdate']}'), end: DateTime.parse('${r['fenddt']}')),
    ];
    final created = {for (final n in (rolled['created'] as List? ?? const [])) '$n'};
    return WorkingYear(
      years: years,
      currentId: (rolled['yearId'] as num?)?.toInt() ?? 0,
      // The server names a year "(01/04/2027) - (31/03/2028)".
      started: [
        for (final y in years)
          if (created.any((n) => n.startsWith('(${_dmy(y.start)})'))) y.label,
      ],
    );
  }

  /// Makes [yearId] the company's working year.
  Future<void> select(int yearId) async {
    final r = Map<String, dynamic>.from(await _db.rpc<dynamic>('set_financial_year', params: {'p_year': yearId}) as Map);
    if (r['ok'] != true) throw StateError('${r['message'] ?? 'The financial year was not changed.'}');
  }

  static String _dmy(DateTime d) => '${d.day.toString().padLeft(2, '0')}/${d.month.toString().padLeft(2, '0')}/${d.year}';
}
