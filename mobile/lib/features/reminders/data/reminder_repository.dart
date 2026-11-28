import 'package:intl/intl.dart';

import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';

/// cmb_periodic's items: the stored fperiodicdays is the index (0, blank, is "not chosen").
const reminderPeriodic = ['', 'Weekly', 'Monthly', 'Quarterly', 'Annually', 'Biannually'];

String periodicText(int index) => index > 0 && index < reminderPeriodic.length ? reminderPeriodic[index] : '';

final _iso = DateFormat('yyyy-MM-dd');

/// A reminder of the list, or one due (Form1's reminder grid).
class Reminder {
  const Reminder({required this.id, required this.name, required this.description, required this.date, required this.periodic, this.daysLeft = 0});

  final int id;
  final String name;
  final String description;
  final DateTime date;
  final int periodic;

  /// Days from the company's today to the reminder date: negative when overdue.
  final int daysLeft;

  String get when => daysLeft < 0
      ? 'Overdue by ${-daysLeft} day${daysLeft == -1 ? '' : 's'}'
      : daysLeft == 0
          ? 'Due today'
          : 'Due in $daysLeft day${daysLeft == 1 ? '' : 's'}';
}

/// The Reminder form (frm_remainders): Name, Description, Reminder Date, Periodic, Reminder Before (days); id 0 is new.
class ReminderInput {
  ReminderInput({this.id = 0, this.name = '', this.description = '', DateTime? date, this.periodic = 0, this.remindBefore = ''})
      : date = date ?? DateTime.now();

  int id;
  String name, description;
  DateTime date;
  int periodic;

  /// As typed (blank = 0): the server says when it is not whole days.
  String remindBefore;

  Map<String, dynamic> toJson() => {'id': id, 'name': name.trim(), 'description': description, 'date': _iso.format(date), 'periodic': periodic,
      'remindBefore': remindBefore.trim()};
}

/// Master › Reminder (fl_remainder): read here, saved through save_reminder / delete_reminder / reminder_done
/// (supabase/migrations/20261204000100_reminders.sql).
class ReminderRepository {
  ReminderRepository(this._db);

  final CompanyScopedDb _db;

  /// Live reminders by name, the nearest date first.
  Future<List<Reminder>> search(String query, {int limit = 100}) async {
    var q = _db.select('fl_remainder', 'fmasterid, fname, fdescription, fremainderdate, fperiodicdays').neq('fmasterid', 0).eq('fflags', 1);
    if (query.trim().isNotEmpty) q = q.ilike('fname', '%${query.trim().replaceAll(RegExp(r'[%_\\]'), ' ')}%');
    final rows = await q.order('fremainderdate').order('fname').limit(limit);
    return [
      for (final r in rows)
        Reminder(id: (r['fmasterid'] as num).toInt(), name: '${r['fname'] ?? ''}', description: '${r['fdescription'] ?? ''}',
            date: DateTime.parse('${r['fremainderdate']}'), periodic: (r['fperiodicdays'] as num?)?.toInt() ?? 0),
    ];
  }

  Future<ReminderInput?> load(int id) async {
    final r = await _db
        .select('fl_remainder', 'fname, fdescription, fremainderdate, fperiodicdays, fperiodicbefore')
        .eq('fmasterid', id)
        .neq('fmasterid', 0)
        .maybeSingle();
    if (r == null) return null;
    final before = (r['fperiodicbefore'] as num?)?.toInt() ?? 0;
    return ReminderInput(id: id, name: '${r['fname'] ?? ''}'.trim(), description: '${r['fdescription'] ?? ''}',
        date: DateTime.parse('${r['fremainderdate']}'), periodic: (r['fperiodicdays'] as num?)?.toInt() ?? 0, remindBefore: before == 0 ? '' : '$before');
  }

  Future<RpcResult> save(ReminderInput input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_reminder', params: {'p_input': input.toJson()}));

  Future<RpcResult> delete(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('delete_reminder', params: {'p_id': id}));

  /// Reminders whose date is at most Reminder Before days away, overdue ones too, oldest first.
  Future<List<Reminder>> due() async {
    final rows = await _db.rpc<dynamic>('due_reminders') as List;
    return [
      for (final r in rows.cast<Map<String, dynamic>>())
        Reminder(id: (r['id'] as num).toInt(), name: '${r['name'] ?? ''}', description: '${r['description'] ?? ''}',
            date: DateTime.parse('${r['reminder_date']}'), periodic: (r['periodic'] as num?)?.toInt() ?? 0,
            daysLeft: (r['days_left'] as num?)?.toInt() ?? 0),
    ];
  }

  /// Done: the reminder moves to its next date (after today); returns that date, or null with the server's message.
  Future<(DateTime?, String?)> done(int id) async {
    final r = await _db.rpc<dynamic>('reminder_done', params: {'p_id': id});
    final map = r is Map ? r : const {};
    return map['ok'] == true ? (DateTime.parse('${map['date']}'), null) : (null, '${map['message'] ?? 'Not saved.'}');
  }
}
