import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import 'app/app.dart';
import 'app/brand.dart';
import 'app/theme.dart';
import 'core/app_update.dart';
import 'core/config/env.dart';
import 'core/network/network.dart';
import 'core/widgets/app_logo.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  // A screen that fails to build shows a message, not a grey box; other unexpected errors are logged, never a crash.
  ErrorWidget.builder = (details) => const _BrokenPart();
  FlutterError.onError = (details) => FlutterError.presentError(details);
  WidgetsBinding.instance.platformDispatcher.onError = (error, stack) {
    debugPrint('Unhandled: $error\n$stack');
    return true;
  };
  if (!Env.isConfigured) {
    runApp(const _NotConfigured());
    return;
  }
  // Drawn at once (a splash, never a white page) while Supabase starts.
  runApp(const _Start());
  // A newer build on Google Play: Play's update screen on opening the app.
  AppUpdater.start();
}

/// Starts Supabase (it reads the saved sign-in from the phone; the network is used afterwards, with time limits), then
/// the app. Failed loads are not retried behind a spinner: each screen says what went wrong and offers Try again.
class _Start extends StatefulWidget {
  const _Start();

  @override
  State<_Start> createState() => _StartState();
}

class _StartState extends State<_Start> {
  late Future<void> _ready = _init();

  Future<void> _init() => Supabase.initialize(url: Env.supabaseUrl, publishableKey: Env.supabasePublishableKey, httpClient: NetworkClient())
      .timeout(const Duration(seconds: 20));

  @override
  Widget build(BuildContext context) => FutureBuilder<void>(
        future: _ready,
        builder: (context, snap) {
          if (snap.connectionState == ConnectionState.done && !snap.hasError) {
            return ProviderScope(retry: (_, _) => null, child: const ManisheeApp());
          }
          return MaterialApp(
            title: appName,
            debugShowCheckedModeBanner: false,
            theme: AppTheme.light(),
            darkTheme: AppTheme.dark(),
            home: _Splash(error: snap.hasError ? snap.error : null, onRetry: () => setState(() => _ready = _init())),
          );
        },
      );
}

class _Splash extends StatelessWidget {
  const _Splash({this.error, required this.onRetry});

  final Object? error;
  final VoidCallback onRetry;

  @override
  Widget build(BuildContext context) => AnnotatedRegion<SystemUiOverlayStyle>(
      value: AppTheme.statusBarOnGradient,
      child: Scaffold(
        body: DecoratedBox(
          decoration: const BoxDecoration(gradient: AppTheme.gradient),
          child: SafeArea(
            child: Center(
              child: Padding(
                padding: const EdgeInsets.all(32),
                child: Column(mainAxisSize: MainAxisSize.min, children: [
                  const AppLogo(size: 136),
                  const SizedBox(height: 16),
                  Text(appName, style: Theme.of(context).textTheme.headlineMedium?.copyWith(color: Colors.white, fontWeight: FontWeight.w800)),
                  const SizedBox(height: 24),
                  if (error == null)
                    const CircularProgressIndicator(color: Colors.white)
                  else ...[
                    Text(
                      error is TimeoutException ? slowInternetText : 'The app could not start. Check the internet and try again.',
                      textAlign: TextAlign.center,
                      style: const TextStyle(color: Colors.white),
                    ),
                    const SizedBox(height: 16),
                    FilledButton.tonal(onPressed: onRetry, child: const Text('Try again')),
                  ],
                ]),
              ),
            ),
          ),
        ),
      ));
}

/// In place of a part of a screen that failed to build.
class _BrokenPart extends StatelessWidget {
  const _BrokenPart();

  @override
  Widget build(BuildContext context) => const Material(
        child: Center(
          child: Padding(
            padding: EdgeInsets.all(16),
            child: Text('This part could not be shown. Go back and open it again.', textAlign: TextAlign.center),
          ),
        ),
      );
}

class _NotConfigured extends StatelessWidget {
  const _NotConfigured();

  @override
  Widget build(BuildContext context) => const MaterialApp(
        home: Scaffold(
          body: Center(
            child: Padding(
              padding: EdgeInsets.all(32),
              child: Text(
                'Supabase is not configured.\n\nCopy env.example.json to env.json, fill in the project URL and key, and run\n'
                'flutter run --dart-define-from-file=env.json',
                textAlign: TextAlign.center,
              ),
            ),
          ),
        ),
      );
}
