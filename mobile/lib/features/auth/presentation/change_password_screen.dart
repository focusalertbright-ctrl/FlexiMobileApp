import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../application/auth_providers.dart';
import '../data/biometric_sign_in.dart';
import 'login_screen.dart';

/// More › Settings › Change password: any signed-in account (owner, staff user, administrator) sets a new password
/// after giving its current one. A kept fingerprint sign-in for this account takes the new password too.
class ChangePasswordScreen extends ConsumerStatefulWidget {
  const ChangePasswordScreen({super.key});

  @override
  ConsumerState<ChangePasswordScreen> createState() => _ChangePasswordScreenState();
}

class _ChangePasswordScreenState extends ConsumerState<ChangePasswordScreen> {
  final _form = GlobalKey<FormState>();
  final _current = TextEditingController();
  final _new = TextEditingController();
  final _confirm = TextEditingController();
  bool _busy = false;
  bool _show = false;
  String? _message;

  @override
  void dispose() {
    _current.dispose();
    _new.dispose();
    _confirm.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    if (!_form.currentState!.validate()) return;
    setState(() {
      _busy = true;
      _message = null;
    });
    try {
      final auth = ref.read(authRepositoryProvider);
      await auth.changePassword(current: _current.text, newPassword: _new.text);
      final email = auth.currentUser?.email ?? '';
      final biometric = ref.read(biometricSignInProvider);
      if (BiometricSignIn.isAllowed(email) && (await biometric.savedEmail)?.toLowerCase() == email.toLowerCase()) {
        await biometric.save(email: email, password: _new.text);
      }
      if (!mounted) return;
      final messenger = ScaffoldMessenger.of(context);
      Navigator.pop(context);
      messenger.showSnackBar(const SnackBar(content: Text('Your password was changed.')));
    } catch (e) {
      if (mounted) setState(() => _message = errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final eye = IconButton(
      tooltip: _show ? 'Hide passwords' : 'Show passwords',
      icon: Icon(_show ? Icons.visibility_off_outlined : Icons.visibility_outlined),
      onPressed: () => setState(() => _show = !_show),
    );
    return Scaffold(
      appBar: AppBar(title: const Text('Change password')),
      body: Form(
        key: _form,
        child: ListView(padding: const EdgeInsets.all(16), children: [
          TextFormField(
            key: const Key('currentPassword'),
            controller: _current,
            enabled: !_busy,
            obscureText: !_show,
            autofocus: true,
            decoration: InputDecoration(labelText: 'Current password', prefixIcon: const Icon(Icons.lock_outline), suffixIcon: eye),
            autofillHints: const [AutofillHints.password],
            validator: (v) => validatePassword(v),
          ),
          const SizedBox(height: 16),
          TextFormField(
            key: const Key('newPassword'),
            controller: _new,
            enabled: !_busy,
            obscureText: !_show,
            decoration: const InputDecoration(labelText: 'New password', helperText: 'At least 8 characters', prefixIcon: Icon(Icons.password)),
            autofillHints: const [AutofillHints.newPassword],
            validator: (v) {
              final error = validatePassword(v, newPassword: true);
              if (error != null) return error;
              if (v == _current.text) return 'Use a password different from the current one';
              return null;
            },
          ),
          const SizedBox(height: 16),
          TextFormField(
            key: const Key('confirmPassword'),
            controller: _confirm,
            enabled: !_busy,
            obscureText: !_show,
            decoration: const InputDecoration(labelText: 'New password again', prefixIcon: Icon(Icons.password)),
            validator: (v) => v != _new.text ? 'The two new passwords differ' : null,
            onFieldSubmitted: (_) => _busy ? null : _save(),
          ),
          if (_message != null) ...[
            const SizedBox(height: 12),
            Text(_message!, style: TextStyle(color: theme.colorScheme.error)),
          ],
          const SizedBox(height: 24),
          FilledButton.icon(
            key: const Key('changePasswordSave'),
            onPressed: _busy ? null : _save,
            icon: _busy ? const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.check),
            label: const Text('Change password'),
          ),
        ]),
      ),
    );
  }
}
