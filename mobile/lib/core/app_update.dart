import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';
import 'package:in_app_update/in_app_update.dart';

/// Keeps customers on the latest Play Store build: each time the app opens (and when it comes back after a few
/// hours in the background) it asks Google Play whether a newer version is published, and if so runs Play's
/// full-screen update, which downloads it and restarts the app. Turned down, it asks again on the next open.
///
/// Only a release build installed from Google Play can update this way; elsewhere (debug runs, tests, an .apk
/// copied to the phone, iOS) the check is skipped or fails quietly.
class AppUpdater {
  AppUpdater._();

  static DateTime? _lastCheck;
  static bool _busy = false;
  static AppLifecycleListener? _listener;

  /// Checks now and again whenever the app returns to the screen at least [every] after the last check.
  static void start({Duration every = const Duration(hours: 4)}) {
    if (!kReleaseMode || kIsWeb || defaultTargetPlatform != TargetPlatform.android) return;
    check();
    _listener ??= AppLifecycleListener(onResume: () {
      final last = _lastCheck;
      if (last == null || DateTime.now().difference(last) >= every) check();
    });
  }

  static Future<void> check() async {
    if (_busy) return;
    _busy = true;
    _lastCheck = DateTime.now();
    try {
      final info = await InAppUpdate.checkForUpdate();
      if (info.updateAvailability == UpdateAvailability.developerTriggeredUpdateInProgress) {
        // An update started earlier was left half way: finish it.
        await InAppUpdate.performImmediateUpdate();
      } else if (info.updateAvailability == UpdateAvailability.updateAvailable) {
        if (info.immediateUpdateAllowed) {
          await InAppUpdate.performImmediateUpdate();
        } else if (info.flexibleUpdateAllowed) {
          // Downloads in the background, then installs and restarts.
          if (await InAppUpdate.startFlexibleUpdate() == AppUpdateResult.success) await InAppUpdate.completeFlexibleUpdate();
        }
      }
    } catch (e) {
      debugPrint('App update check: $e'); // not from Play, offline, or Play busy: try on the next open
    } finally {
      _busy = false;
    }
  }
}
