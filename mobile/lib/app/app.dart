import 'package:flutter/material.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart' show AuthChangeEvent;

import '../core/errors/error_message.dart';
import '../core/l10n/app_language.dart';
import '../core/network/network_banner.dart';
import '../features/auth/application/auth_providers.dart';
import '../features/auth/presentation/login_screen.dart';
import '../features/auth/presentation/new_password_dialog.dart';
import '../features/company/application/company_providers.dart';
import '../features/company/domain/company.dart';
import '../features/company/presentation/company_details_screen.dart';
import '../features/company/presentation/company_picker_screen.dart';
import '../features/company/presentation/register_company_screen.dart';
import '../features/terms/terms_screen.dart';
import 'brand.dart';
import 'home_screen.dart';
import 'theme.dart';

class ManisheeApp extends ConsumerWidget {
  const ManisheeApp({super.key});

  static final _navigator = GlobalKey<NavigatorState>();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    // A password-reset link opened the app signed in: ask for the new password over whatever screen is showing.
    ref.listen(authStateProvider, (_, next) {
      if (next.value?.event == AuthChangeEvent.passwordRecovery) {
        final context = _navigator.currentContext;
        if (context != null) showNewPasswordDialog(context);
      }
    });
    // Settings › Language: the app's words in it; Flutter's own widgets too where Flutter has them, else in English.
    final code = ref.watch(languageProvider);
    final language = languageOf(code);
    return MaterialApp(
      navigatorKey: _navigator,
      title: appName,
      debugShowCheckedModeBanner: false,
      theme: AppTheme.light(),
      darkTheme: AppTheme.dark(),
      locale: Locale(language.materialLocale ? language.code : 'en'),
      supportedLocales: [for (final l in appLanguages) if (l.materialLocale) Locale(l.code)],
      localizationsDelegates: const [GlobalMaterialLocalizations.delegate, GlobalWidgetsLocalizations.delegate, GlobalCupertinoLocalizations.delegate],
      // No internet or a slow one: a banner above every screen; when the server answers again, what failed reloads.
      builder: (context, child) => AppStrings(
        code: code,
        child: NetworkBanner(
          onBack: () {
            if (ref.read(companyControllerProvider).hasError) ref.invalidate(companyControllerProvider);
          },
          child: child ?? const SizedBox.shrink(),
        ),
      ),
      // A new phone accepts the terms of use before anything else, the login included.
      home: const TermsGate(child: CompanyGate()),
    );
  }
}

/// Signed out → login; signed in without a company → register it (a platform administrator chooses or creates one);
/// a company locked → its details first when they are incomplete (signed up with the name only), then the app.
class CompanyGate extends ConsumerWidget {
  const CompanyGate({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state = ref.watch(companyControllerProvider);
    return switch (state) {
      AsyncData(value: SignedOut()) => const LoginScreen(),
      AsyncData(value: NoCompany()) => ref.watch(canCreateCompanyProvider).value == true
          ? const CompanyPickerScreen(memberships: [])
          : const RegisterCompanyScreen(),
      AsyncData(value: ChooseCompany(:final memberships)) => CompanyPickerScreen(memberships: memberships),
      AsyncData(value: CompanyBlocked(:final names)) => _CompanyBlockedScreen(names: names),
      // Keyed on the company: switching discards every screen and its state from the previous company.
      AsyncData(value: CompanyActive(:final session)) => KeyedSubtree(key: ValueKey(session.companyId), child: const _CompanyDetailsGate()),
      AsyncError(:final error) => _LoadError(error: error),
      _ => const Scaffold(body: Center(child: CircularProgressIndicator())),
    };
  }
}

/// The owner or admin of a company registered with its name only completes its details before working in it. The
/// platform administrator, opening customers' companies, and members go straight in; so does everyone when the
/// details cannot be read (the form stays on the Company menu).
class _CompanyDetailsGate extends ConsumerWidget {
  const _CompanyDetailsGate();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    if (!ref.watch(activeCompanyProvider).isAdmin) return const HomeScreen();
    final platformAdmin = ref.watch(canCreateCompanyProvider);
    final details = ref.watch(companyDetailsProvider);
    if ((platformAdmin.isLoading && !platformAdmin.hasValue) || (details.isLoading && !details.hasValue)) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }
    if (platformAdmin.value != true && details.value?.isComplete == false) return const CompanyDetailsScreen(firstTime: true);
    return const HomeScreen();
  }
}

/// Every company of the user is blocked: no way in until the platform administrator unblocks it.
class _CompanyBlockedScreen extends ConsumerWidget {
  const _CompanyBlockedScreen({required this.names});

  final List<String> names;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final shown = names.where((n) => n.trim().isNotEmpty).join(', ');
    return Scaffold(
      body: SafeArea(
        child: Center(
          child: Padding(
            padding: const EdgeInsets.all(32),
            child: Column(mainAxisSize: MainAxisSize.min, children: [
              Icon(Icons.block, size: 56, color: theme.colorScheme.error),
              const SizedBox(height: 16),
              Text('Company blocked', key: const Key('companyBlocked'), style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w700)),
              const SizedBox(height: 8),
              Text(
                '${shown.isEmpty ? 'Your company' : shown} has been blocked. Please contact the administrator to unblock it.',
                textAlign: TextAlign.center,
              ),
              const SizedBox(height: 24),
              FilledButton.tonal(onPressed: () => ref.invalidate(companyControllerProvider), child: const Text('Try again')),
              TextButton(onPressed: () => ref.read(authRepositoryProvider).signOut(), child: const Text('Sign out')),
            ]),
          ),
        ),
      ),
    );
  }
}

class _LoadError extends ConsumerWidget {
  const _LoadError({required this.error});

  final Object error;

  @override
  Widget build(BuildContext context, WidgetRef ref) => Scaffold(
        body: Center(
          child: Padding(
            padding: const EdgeInsets.all(32),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(errorMessage(error), textAlign: TextAlign.center),
                const SizedBox(height: 16),
                FilledButton(onPressed: () => ref.invalidate(companyControllerProvider), child: const Text('Try again')),
              ],
            ),
          ),
        ),
      );
}
