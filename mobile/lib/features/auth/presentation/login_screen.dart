import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:local_auth/local_auth.dart';
import 'package:supabase_flutter/supabase_flutter.dart' show AuthException;

import '../../../app/brand.dart';
import '../../../app/theme.dart';
import '../../../core/errors/error_message.dart';
import '../../../core/widgets/app_logo.dart';
import '../../company/domain/company_details.dart';
import '../application/auth_providers.dart';
import '../data/biometric_sign_in.dart';

/// Sign-in as the administrator (e-mail and password) or as a user of the company (the administrator's e-mail, the
/// user's own user name and password), with sign-up for a new administrator and their company's name (one company per
/// e-mail); the company's other details are asked at the first sign-in (CompanyDetailsScreen).
class LoginScreen extends ConsumerStatefulWidget {
  const LoginScreen({super.key});

  @override
  ConsumerState<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends ConsumerState<LoginScreen> {
  final _form = GlobalKey<FormState>();
  final _email = TextEditingController();
  final _password = TextEditingController();
  final _name = TextEditingController();
  final _company = TextEditingController();
  final _userName = TextEditingController();
  bool _signUp = false;

  /// Signing in as a user of a company (not its administrator).
  bool _staff = false;
  bool _busy = false;
  bool _hidePassword = true;
  String? _message;

  /// The phone has a fingerprint / face enrolled (biometric sign-in can be offered).
  bool _biometricsAvailable = false;

  /// The administrator's e-mail kept for biometric sign-in on this phone, or null.
  String? _biometricEmail;

  /// Keep the e-mail and password for biometric sign-in after this sign-in (ticked unless the user unticks it).
  bool _rememberBiometric = true;

  @override
  void initState() {
    super.initState();
    _email.addListener(() {
      if (_biometricsAvailable) setState(() {}); // the tick-box shows for the allowed e-mail only
    });
    _loadBiometric();
  }

  Future<void> _loadBiometric() async {
    final biometric = ref.read(biometricSignInProvider);
    final available = await biometric.available;
    final saved = available ? await biometric.savedEmail : null;
    final email = saved != null && BiometricSignIn.isAllowed(saved) ? saved : null;
    if (!mounted) return;
    setState(() {
      _biometricsAvailable = available;
      _biometricEmail = email;
      if (email != null && _email.text.isEmpty) _email.text = email; // ready for the password if the fingerprint fails
    });
    // Fingerprint first: the prompt opens at once; cancelled or failed, the password form is there as usual.
    if (_offerBiometric) await _biometricSignIn();
  }

  /// The fingerprint button: set up on this phone, and the e-mail typed is the allowed one (another account sees none).
  bool get _offerBiometric =>
      _biometricEmail != null && !_signUp && !_staff && BiometricSignIn.isAllowed(_email.text);

  bool get _offerRemember =>
      _biometricsAvailable && !_signUp && !_staff && _biometricEmail == null && BiometricSignIn.isAllowed(_email.text);

  @override
  void dispose() {
    _email.dispose();
    _password.dispose();
    _name.dispose();
    _company.dispose();
    _userName.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    if (_busy) return; // a second tap while it runs
    if (!_form.currentState!.validate()) return;
    setState(() {
      _busy = true;
      _message = null;
    });
    final auth = ref.read(authRepositoryProvider);
    try {
      if (_signUp) {
        final signedIn = await auth.signUp(email: _email.text, password: _password.text, company: CompanyDetails(name: _company.text), fullName: _name.text);
        if (!signedIn && mounted) {
          setState(() {
            _signUp = false;
            _message = 'We sent you a confirmation link. Open it on this phone to finish signing in.';
          });
        }
      } else if (_staff) {
        await auth.signInStaff(adminEmail: _email.text, userName: _userName.text, password: _password.text);
      } else {
        final biometric = ref.read(biometricSignInProvider);
        final remember = _offerRemember && _rememberBiometric;
        await auth.signIn(email: _email.text, password: _password.text);
        if (remember) await biometric.save(email: _email.text, password: _password.text);
      }
    } catch (e) {
      if (mounted) setState(() => _message = errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _biometricSignIn() async {
    if (_busy) return;
    setState(() {
      _busy = true;
      _message = null;
    });
    final biometric = ref.read(biometricSignInProvider);
    try {
      final saved = await biometric.unlock();
      if (saved == null) return; // cancelled
      try {
        await ref.read(authRepositoryProvider).signIn(email: saved.email, password: saved.password);
      } on AuthException catch (e) {
        if (e.statusCode == '400' || e.message.toLowerCase().contains('invalid')) {
          // The password was changed: sign in with the new one and tick the box again.
          await biometric.forget();
          if (mounted) {
            setState(() {
              _biometricEmail = null;
              _email.text = saved.email;
              _message = 'The saved password no longer works. Sign in with your password to set up the fingerprint again.';
            });
          }
          return;
        }
        rethrow;
      }
    } on LocalAuthException catch (e) {
      final message = switch (e.code) {
        // Cancelled, or "use password": the form is there, no message needed.
        LocalAuthExceptionCode.userCanceled ||
        LocalAuthExceptionCode.systemCanceled ||
        LocalAuthExceptionCode.userRequestedFallback ||
        LocalAuthExceptionCode.authInProgress =>
          null,
        LocalAuthExceptionCode.temporaryLockout ||
        LocalAuthExceptionCode.biometricLockout =>
          'Too many fingerprint attempts. Sign in with your password.',
        _ => 'Fingerprint sign-in is not available (${e.code.name}). Sign in with your password.',
      };
      if (mounted) setState(() => _message = message);
    } catch (e) {
      if (mounted) setState(() => _message = errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _forgetBiometric() async {
    await ref.read(biometricSignInProvider).forget();
    if (mounted) {
      setState(() {
        _biometricEmail = null;
        _message = null;
      });
    }
  }

  Future<void> _resetPassword() async {
    if (validateEmail(_email.text) != null) {
      setState(() => _message = 'Enter your e-mail first.');
      return;
    }
    try {
      await ref.read(authRepositoryProvider).sendPasswordReset(_email.text);
      if (mounted) setState(() => _message = 'A password reset link was sent to ${_email.text.trim()}. Open it on this phone.');
    } catch (e) {
      if (mounted) setState(() => _message = errorMessage(e));
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return AnnotatedRegion<SystemUiOverlayStyle>(
      value: AppTheme.statusBarOnGradient,
      child: Scaffold(
        body: Stack(
          children: [
            Container(
              height: 340,
              decoration: const BoxDecoration(
                gradient: AppTheme.gradient,
                borderRadius: BorderRadius.vertical(bottom: Radius.circular(36)),
              ),
            ),
            // Top-aligned, not centred: the white logo and title must stay on the 340-high gradient. Centring pushed
            // them below it (white on white) on tall screens such as a tablet in portrait.
            SafeArea(
              child: Align(
                alignment: Alignment.topCenter,
                child: SingleChildScrollView(
                  padding: const EdgeInsets.fromLTRB(24, 40, 24, 24),
                  child: ConstrainedBox(
                    constraints: const BoxConstraints(maxWidth: 420),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.stretch,
                      children: [
                        const Center(child: AppLogo(size: 128)),
                        const SizedBox(height: 16),
                        Text(appName,
                            style: theme.textTheme.headlineLarge?.copyWith(color: Colors.white, fontWeight: FontWeight.w800),
                            textAlign: TextAlign.center),
                        const SizedBox(height: 4),
                        Text(_signUp ? 'Create your account' : 'Sign in to your company',
                            style: theme.textTheme.titleMedium?.copyWith(color: Colors.white70), textAlign: TextAlign.center),
                        const SizedBox(height: 28),
                        Card(
                          elevation: 6,
                          shadowColor: Colors.black26,
                          color: theme.colorScheme.surface,
                          child: Padding(
                            padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
                            child: Form(
                              key: _form,
                              child: AutofillGroup(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.stretch,
                                  children: [
                                    if (!_signUp) ...[
                                      // No icons, and a label that shrinks rather than cuts: "Administrator" fits a phone's card.
                                      SegmentedButton<bool>(
                                        key: const Key('signInAs'),
                                        showSelectedIcon: false,
                                        segments: const [
                                          ButtonSegment(value: false, label: FittedBox(fit: BoxFit.scaleDown, child: Text('Administrator', maxLines: 1))),
                                          ButtonSegment(value: true, label: FittedBox(fit: BoxFit.scaleDown, child: Text('User', maxLines: 1))),
                                        ],
                                        selected: {_staff},
                                        onSelectionChanged: _busy
                                            ? null
                                            : (v) => setState(() {
                                                  _staff = v.first;
                                                  _message = null;
                                                }),
                                      ),
                                      const SizedBox(height: 20),
                                    ],
                                    if (_signUp) ...[
                                      TextFormField(
                                        controller: _name,
                                        decoration: const InputDecoration(labelText: 'Full name'),
                                        textInputAction: TextInputAction.next,
                                        autofillHints: const [AutofillHints.name],
                                      ),
                                      const SizedBox(height: 16),
                                    ],
                                    TextFormField(
                                      key: const Key('email'),
                                      controller: _email,
                                      decoration: InputDecoration(
                                        labelText: _staff ? 'Administrator\'s e-mail' : 'E-mail',
                                        helperText: _staff ? 'The e-mail your company\'s administrator signs in with' : null,
                                      ),
                                      keyboardType: TextInputType.emailAddress,
                                      textInputAction: TextInputAction.next,
                                      autofillHints: const [AutofillHints.email],
                                      validator: validateEmail,
                                    ),
                                    if (_staff) ...[
                                      const SizedBox(height: 16),
                                      TextFormField(
                                        key: const Key('userName'),
                                        controller: _userName,
                                        decoration: const InputDecoration(labelText: 'User name', prefixIcon: Icon(Icons.person_outline)),
                                        textInputAction: TextInputAction.next,
                                        autocorrect: false,
                                        autofillHints: const [AutofillHints.username],
                                        validator: (v) => (v ?? '').trim().isEmpty ? 'Enter your user name' : null,
                                      ),
                                    ],
                                    const SizedBox(height: 16),
                                    TextFormField(
                                      key: const Key('password'),
                                      controller: _password,
                                      obscureText: _hidePassword,
                                      decoration: InputDecoration(
                                        labelText: _staff ? 'Your password' : 'Password',
                                        suffixIcon: IconButton(
                                          tooltip: _hidePassword ? 'Show password' : 'Hide password',
                                          icon: Icon(_hidePassword ? Icons.visibility : Icons.visibility_off),
                                          onPressed: () => setState(() => _hidePassword = !_hidePassword),
                                        ),
                                      ),
                                      textInputAction: _signUp ? TextInputAction.next : TextInputAction.done,
                                      autofillHints: [_signUp ? AutofillHints.newPassword : AutofillHints.password],
                                      validator: (v) => validatePassword(v, newPassword: _signUp),
                                      onFieldSubmitted: (_) => _busy || _signUp ? null : _submit(),
                                    ),
                                    if (_signUp) ...[
                                      const SizedBox(height: 28),
                                      Text('Your company', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
                                      const SizedBox(height: 4),
                                      Text('Created when you confirm your e-mail. Its data is kept apart from every other company. '
                                          'You fill in its address and GST details when you first sign in.',
                                          style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                                      const SizedBox(height: 16),
                                      TextFormField(
                                        key: const Key('company-name'),
                                        controller: _company,
                                        enabled: !_busy,
                                        decoration: const InputDecoration(labelText: 'Company name', prefixIcon: Icon(Icons.storefront_outlined)),
                                        textCapitalization: TextCapitalization.words,
                                        textInputAction: TextInputAction.done,
                                        validator: validateCompanyName,
                                        onFieldSubmitted: (_) => _busy ? null : _submit(),
                                      ),
                                    ],
                                    if (_offerRemember)
                                      CheckboxListTile(
                                        key: const Key('rememberBiometric'),
                                        contentPadding: EdgeInsets.zero,
                                        controlAffinity: ListTileControlAffinity.leading,
                                        value: _rememberBiometric,
                                        onChanged: _busy ? null : (v) => setState(() => _rememberBiometric = v ?? false),
                                        title: const Text('Sign in with fingerprint next time'),
                                      ),
                                    if (_message != null) ...[
                                      const SizedBox(height: 16),
                                      Text(_message!, key: const Key('message'), style: TextStyle(color: theme.colorScheme.error)),
                                    ],
                                    const SizedBox(height: 24),
                                    FilledButton(
                                      key: const Key('submit'),
                                      onPressed: _busy ? null : _submit,
                                      child: _busy
                                          ? const SizedBox.square(dimension: 20, child: CircularProgressIndicator(strokeWidth: 2))
                                          : Text(_signUp ? 'Create account' : 'Sign in'),
                                    ),
                                    if (_offerBiometric) ...[
                                      const SizedBox(height: 12),
                                      OutlinedButton.icon(
                                        key: const Key('biometricSignIn'),
                                        onPressed: _busy ? null : _biometricSignIn,
                                        icon: const Icon(Icons.fingerprint),
                                        label: const Text('Sign in with fingerprint'),
                                      ),
                                      TextButton(
                                        onPressed: _busy ? null : _forgetBiometric,
                                        child: const Text('Forget fingerprint sign-in'),
                                      ),
                                    ],
                                    const SizedBox(height: 8),
                                    if (_staff)
                                      Padding(
                                        padding: const EdgeInsets.symmetric(vertical: 12),
                                        child: Text('Forgot your password? Ask your company\'s administrator to set a new one.',
                                            textAlign: TextAlign.center, style: theme.textTheme.bodySmall),
                                      )
                                    else ...[
                                      TextButton(
                                        onPressed: _busy ? null : () => setState(() {
                                          _signUp = !_signUp;
                                          _message = null;
                                        }),
                                        child: Text(_signUp ? 'I have an account: sign in' : 'New user? Create an account'),
                                      ),
                                      if (!_signUp)
                                        TextButton(onPressed: _busy ? null : _resetPassword, child: const Text('Forgot password?')),
                                    ],
                                  ],
                                ),
                              ),
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}

String? validateEmail(String? value) {
  final v = value?.trim() ?? '';
  if (v.isEmpty) return 'Enter your e-mail';
  if (!RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$').hasMatch(v)) return 'Enter a valid e-mail';
  return null;
}

String? validatePassword(String? value, {bool newPassword = false}) {
  final v = value ?? '';
  if (v.isEmpty) return 'Enter your password';
  if (newPassword && v.length < 8) return 'Use at least 8 characters';
  return null;
}
