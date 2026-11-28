import 'package:flutter/widgets.dart';

/// One run of an action at a time: taps on it while it runs are ignored.
///
/// A button greyed by a busy flag still lets a second tap through in the same frame (the callback was taken at the
/// last build), and an action that first asks (a confirm dialog, a check) has not set its flag yet while it waits. The
/// lock here is taken synchronously at the tap, before anything else, and let go when the action ends, however it
/// ends.
mixin SingleFlight<T extends StatefulWidget> on State<T> {
  final _running = <Object>{};

  /// Whether [action] is running now.
  bool isRunning(Object action) => _running.contains(action);

  /// Runs [run] unless [action] is running already (then nothing happens).
  Future<void> singleFlight(Object action, Future<void> Function() run) async {
    if (!_running.add(action)) return;
    try {
      await run();
    } finally {
      _running.remove(action);
    }
  }
}
