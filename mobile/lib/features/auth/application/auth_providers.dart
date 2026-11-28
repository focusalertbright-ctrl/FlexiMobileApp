import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../../core/supabase/supabase_providers.dart';
import '../data/auth_repository.dart';
import '../data/biometric_sign_in.dart';

final authRepositoryProvider = Provider<AuthRepository>((ref) {
  final client = ref.watch(supabaseClientProvider);
  return AuthRepository(
    client.auth,
    staffEmail: (adminEmail, userName) async =>
        '${await client.rpc<dynamic>('staff_sign_in_email', params: {'p_admin_email': adminEmail, 'p_user_name': userName})}',
  );
});

/// Sign-in, sign-out and token refresh events.
final authStateProvider = StreamProvider<AuthState>((ref) => ref.watch(authRepositoryProvider).changes);

/// The signed-in user's id, or null. Everything company-scoped rebuilds when it changes.
final currentUserIdProvider = Provider<String?>((ref) {
  final event = ref.watch(authStateProvider).value;
  return event == null ? ref.watch(authRepositoryProvider).currentUser?.id : event.session?.user.id;
});

/// Fingerprint / face sign-in for the platform administrator (BiometricSignIn.allowedEmail).
final biometricSignInProvider = Provider<BiometricSignIn>((ref) => BiometricSignIn());
