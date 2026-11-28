import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../application/auth_providers.dart';
import 'login_screen.dart';

/// Set a new password after a password-reset link signed the user in.
Future<void> showNewPasswordDialog(BuildContext context) =>
    showDialog<void>(context: context, barrierDismissible: false, builder: (_) => const _NewPasswordDialog());

class _NewPasswordDialog extends ConsumerStatefulWidget {
  const _NewPasswordDialog();

  @override
  ConsumerState<_NewPasswordDialog> createState() => _NewPasswordDialogState();
}

class _NewPasswordDialogState extends ConsumerState<_NewPasswordDialog> {
  final _form = GlobalKey<FormState>();
  final _password = TextEditingController();
  bool _busy = false;
  String? _message;

  @override
  void dispose() {
    _password.dispose();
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
      await ref.read(authRepositoryProvider).updatePassword(_password.text);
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
  Widget build(BuildContext context) => AlertDialog(
        title: const Text('Set a new password'),
        content: Form(
          key: _form,
          child: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.stretch, children: [
            TextFormField(
              controller: _password,
              autofocus: true,
              obscureText: true,
              decoration: const InputDecoration(labelText: 'New password'),
              autofillHints: const [AutofillHints.newPassword],
              validator: (v) => validatePassword(v, newPassword: true),
              onFieldSubmitted: (_) => _busy ? null : _save(),
            ),
            if (_message != null) ...[
              const SizedBox(height: 12),
              Text(_message!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
            ],
          ]),
        ),
        actions: [
          TextButton(onPressed: _busy ? null : () => Navigator.pop(context), child: const Text('Later')),
          FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
        ],
      );
}
