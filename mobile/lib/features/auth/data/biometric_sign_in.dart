import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:local_auth/local_auth.dart';

import '../../../app/brand.dart';

/// Fingerprint / face sign-in for the platform administrator only: after one password sign-in with the box ticked, the
/// e-mail and password are kept in the phone's secure storage (Android Keystore, iOS Keychain) and handed to the normal
/// password sign-in once the phone's biometrics (or its screen lock) confirm the owner. Signing out keeps them; a
/// password that no longer works, or "Forget fingerprint", removes them.
class BiometricSignIn {
  BiometricSignIn({LocalAuthentication? localAuth, FlutterSecureStorage? storage})
      : _localAuth = localAuth ?? LocalAuthentication(),
        _storage = storage ?? const FlutterSecureStorage();

  /// The only account offered biometric sign-in.
  static const allowedEmail = 'bhav2selva@gmail.com';

  static const _emailKey = 'biometric_email';
  static const _passwordKey = 'biometric_password';

  final LocalAuthentication _localAuth;
  final FlutterSecureStorage _storage;

  static bool isAllowed(String email) => email.trim().toLowerCase() == allowedEmail;

  /// The phone has a fingerprint or face enrolled.
  Future<bool> get available async {
    try {
      return await _localAuth.isDeviceSupported() && (await _localAuth.getAvailableBiometrics()).isNotEmpty;
    } catch (_) {
      return false;
    }
  }

  /// The e-mail kept for biometric sign-in, or null when none is.
  Future<String?> get savedEmail async {
    try {
      return await _storage.read(key: _emailKey);
    } catch (_) {
      return null; // unreadable after a restore to another phone: treat as not set up
    }
  }

  Future<void> save({required String email, required String password}) async {
    await _storage.write(key: _emailKey, value: email.trim());
    await _storage.write(key: _passwordKey, value: password);
  }

  Future<void> forget() async {
    await _storage.delete(key: _emailKey);
    await _storage.delete(key: _passwordKey);
  }

  /// Asks for the fingerprint / face and returns the kept e-mail and password, or null
  /// when the user cancelled.
  Future<({String email, String password})?> unlock() async {
    // Fingerprint / face only, not the phone's PIN: cancelling falls back to the app's password form.
    final ok = await _localAuth.authenticate(localizedReason: 'Sign in to $appName as $allowedEmail', biometricOnly: true);
    if (!ok) return null;
    final email = await _storage.read(key: _emailKey);
    final password = await _storage.read(key: _passwordKey);
    if (email == null || password == null) return null;
    return (email: email, password: password);
  }
}
