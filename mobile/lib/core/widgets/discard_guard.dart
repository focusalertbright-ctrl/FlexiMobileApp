import 'package:flutter/material.dart';

/// Asks before Back (the app bar's arrow, the phone's Back or gesture) leaves a screen with unsaved work.
/// [isDirty] is read when Back is pressed, so the screen need not rebuild as things are typed. Saving or deleting
/// closes the screen with Navigator.pop, which this does not stop.
class DiscardGuard extends StatelessWidget {
  const DiscardGuard({super.key, required this.isDirty, required this.child, this.title = 'Discard changes?', this.message = 'What you entered is not saved.'});

  final bool Function() isDirty;
  final Widget child;
  final String title, message;

  @override
  Widget build(BuildContext context) => PopScope<Object?>(
        canPop: false,
        onPopInvokedWithResult: (didPop, result) async {
          if (didPop) return;
          final nav = Navigator.of(context);
          if (!isDirty() || await confirmDiscard(context, title: title, message: message)) {
            if (nav.mounted) nav.pop(result);
          }
        },
        child: child,
      );
}

/// "Discard changes?": true when the user chooses Discard.
Future<bool> confirmDiscard(BuildContext context, {String title = 'Discard changes?', String message = 'What you entered is not saved.'}) async =>
    await showDialog<bool>(
      context: context,
      builder: (c) => AlertDialog(
        title: Text(title),
        content: Text(message),
        actions: [
          TextButton(key: const Key('discardKeep'), onPressed: () => Navigator.pop(c, false), child: const Text('Keep editing')),
          FilledButton(key: const Key('discardConfirm'), onPressed: () => Navigator.pop(c, true), child: const Text('Discard')),
        ],
      ),
    ) ==
    true;
