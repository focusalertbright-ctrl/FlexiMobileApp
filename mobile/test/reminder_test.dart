import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/reminders/application/reminder_providers.dart';
import 'package:manishee/features/reminders/data/reminder_repository.dart';
import 'package:manishee/features/reminders/presentation/reminder_screens.dart';

/// GST Filing is overdue (monthly); Rent is due in 2 days. Done moves a reminder off the due list.
class FakeReminders implements ReminderRepository {
  final list = [
    Reminder(id: 1, name: 'GST Filing', description: 'GSTR-3B', date: DateTime(2026, 9, 11), periodic: 2, daysLeft: -41),
    Reminder(id: 2, name: 'Rent', description: '', date: DateTime(2026, 10, 24), periodic: 2, daysLeft: 2),
  ];
  final doneIds = <int>[];

  @override
  Future<List<Reminder>> due() async => [...list];

  @override
  Future<(DateTime?, String?)> done(int id) async {
    doneIds.add(id);
    list.removeWhere((r) => r.id == id);
    return (DateTime(2026, 11, 11), null);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  testWidgets('the bell counts the reminders due; Done moves one to its next date', (tester) async {
    final repo = FakeReminders();
    await tester.pumpWidget(ProviderScope(
      overrides: [reminderRepositoryProvider.overrideWithValue(repo)],
      child: MaterialApp(home: Scaffold(appBar: AppBar(actions: const [ReminderBell()]))),
    ));
    await tester.pumpAndSettle();
    expect(find.text('2'), findsOneWidget, reason: 'two reminders due');

    await tester.tap(find.byKey(const Key('reminderBell')));
    await tester.pumpAndSettle();
    expect(find.text('GST Filing'), findsOneWidget);
    expect(find.textContaining('Overdue by 41 days'), findsOneWidget);
    expect(find.textContaining('Due in 2 days'), findsOneWidget);

    await tester.tap(find.byKey(const Key('done-1')));
    await tester.pumpAndSettle();
    expect(repo.doneIds, [1]);
    expect(find.text('GST Filing'), findsNothing);
    expect(find.text('GST Filing: next on 11/11/2026'), findsOneWidget);

    await tester.pageBack();
    await tester.pumpAndSettle();
    expect(find.text('1'), findsOneWidget, reason: 'one reminder left');
  });

  test('periodic names and the reminder input', () {
    expect(periodicText(1), 'Weekly');
    expect(periodicText(5), 'Biannually');
    expect(periodicText(0), '');
    expect(ReminderInput(name: ' Rent ', date: DateTime(2026, 10, 24), periodic: 2, remindBefore: '3').toJson(),
        {'id': 0, 'name': 'Rent', 'description': '', 'date': '2026-10-24', 'periodic': 2, 'remindBefore': '3'});
  });
}
