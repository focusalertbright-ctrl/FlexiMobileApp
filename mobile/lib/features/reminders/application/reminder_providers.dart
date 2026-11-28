import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../company/application/company_providers.dart';
import '../data/reminder_repository.dart';

final reminderRepositoryProvider = Provider<ReminderRepository>((ref) => ReminderRepository(ref.watch(companyDbProvider)));

/// The reminders due now, behind the home screen's bell; invalidate it after a reminder changes.
final dueRemindersProvider = FutureProvider<List<Reminder>>((ref) => ref.watch(reminderRepositoryProvider).due());
