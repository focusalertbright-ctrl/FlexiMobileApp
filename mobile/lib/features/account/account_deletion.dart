import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';

// More › Settings › Delete account (Google Play's account deletion): shows what goes, asks for DELETE typed and a last
// confirmation, then the Edge Function delete-account deletes it (supabase/functions/delete-account,
// migration 20270110000100_account_deletion.sql). This phone's sign-in, settings and secure storage are cleared after,
// and the app is back at the sign-in screen.

/// What deleting the signed-in account would do (public.account_deletion_info).
class AccountDeletionInfo {
  const AccountDeletionInfo({required this.canDelete, this.reason, this.email = '', this.company = '', this.role = '', this.deletesCompany = false, this.otherUsers = 0});

  factory AccountDeletionInfo.fromJson(Map<String, dynamic> j) => AccountDeletionInfo(
        canDelete: j['canDelete'] == true,
        reason: j['reason'] as String?,
        email: '${j['email'] ?? ''}',
        company: '${j['company'] ?? ''}',
        role: '${j['role'] ?? ''}',
        deletesCompany: j['deletesCompany'] == true,
        otherUsers: (j['otherUsers'] as num?)?.toInt() ?? 0,
      );

  final bool canDelete, deletesCompany;
  final String? reason;
  final String email, company, role;

  /// The company's other members and staff, who lose it with the company.
  final int otherUsers;
}

class AccountDeletionRepository {
  AccountDeletionRepository(this._client);

  final SupabaseClient _client;

  Future<AccountDeletionInfo> info() async =>
      AccountDeletionInfo.fromJson(Map<String, dynamic>.from(await _client.rpc<dynamic>('account_deletion_info') as Map));

  Future<RpcResult> delete() async {
    try {
      final r = await _client.functions.invoke('delete-account', body: {'confirm': 'DELETE'});
      return RpcResult.fromJson(r.data);
    } on FunctionException catch (e) {
      final details = e.details;
      return details is Map ? RpcResult.fromJson(details) : RpcResult(ok: false, message: 'The server did not answer (${e.status}). Try again.');
    }
  }

  /// After the account is gone: this phone's session (local only: the server's is gone with the account), settings and
  /// secure storage. The sign-out sends the app to the sign-in screen.
  Future<void> clearLocal() async {
    try {
      await _client.auth.signOut(scope: SignOutScope.local);
    } catch (_) {
      // The session is already invalid on the server; what is kept here is cleared below.
    }
    try {
      await (await SharedPreferences.getInstance()).clear();
    } catch (_) {}
    try {
      await const FlutterSecureStorage().deleteAll();
    } catch (_) {}
  }
}

final accountDeletionRepositoryProvider = Provider<AccountDeletionRepository>((ref) => AccountDeletionRepository(ref.watch(supabaseClientProvider)));

final accountDeletionInfoProvider = FutureProvider.autoDispose<AccountDeletionInfo>((ref) => ref.watch(accountDeletionRepositoryProvider).info());

class DeleteAccountScreen extends ConsumerStatefulWidget {
  const DeleteAccountScreen({super.key});

  @override
  ConsumerState<DeleteAccountScreen> createState() => _DeleteAccountScreenState();
}

class _DeleteAccountScreenState extends ConsumerState<DeleteAccountScreen> {
  final _typed = TextEditingController();
  bool _busy = false;

  @override
  void initState() {
    super.initState();
    _typed.addListener(() => setState(() {}));
  }

  @override
  void dispose() {
    _typed.dispose();
    super.dispose();
  }

  Future<void> _delete(AccountDeletionInfo info) async {
    if (_busy) return;
    final yes = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        icon: Icon(Icons.warning_amber_rounded, color: Theme.of(context).colorScheme.error),
        title: const Text('Delete your account?'),
        content: Text(info.deletesCompany
            ? '${info.company} and everything in it will be deleted for good. This cannot be undone.'
            : 'Your sign-in will be deleted for good. This cannot be undone.'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
          FilledButton(
            key: const Key('deleteAccountConfirm'),
            style: FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error, foregroundColor: Theme.of(context).colorScheme.onError),
            onPressed: () => Navigator.pop(context, true),
            child: const Text('Delete'),
          ),
        ],
      ),
    );
    if (yes != true || !mounted) return;
    setState(() => _busy = true);
    final repo = ref.read(accountDeletionRepositoryProvider);
    final messenger = ScaffoldMessenger.of(context);
    final navigator = Navigator.of(context);
    try {
      final r = await repo.delete();
      if (!r.ok) {
        messenger.showSnackBar(SnackBar(content: Text(r.summary)));
        return;
      }
      navigator.popUntil((route) => route.isFirst);
      await repo.clearLocal();
      messenger.showSnackBar(const SnackBar(content: Text('Your account was deleted.')));
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final info = ref.watch(accountDeletionInfoProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Delete account')),
      body: switch (info) {
        AsyncData(:final value) when !value.canDelete => Center(
            child: Padding(
              padding: const EdgeInsets.all(32),
              child: Text(value.reason ?? 'This account cannot be deleted from the app.', key: const Key('deleteAccountRefused'), textAlign: TextAlign.center),
            ),
          ),
        AsyncData(:final value) => ListView(
            padding: const EdgeInsets.all(20),
            children: [
              Text(value.email, style: theme.textTheme.titleMedium),
              const SizedBox(height: 16),
              Text('What is deleted', style: theme.textTheme.titleSmall),
              const SizedBox(height: 8),
              if (value.deletesCompany) ...[
                _point(context, 'The company ${value.company} and everything in it: invoices, receipts, purchases, stock, clients, '
                    'products, reports and settings.'),
                if (value.otherUsers > 0)
                  _point(context, 'Its ${value.otherUsers} other user${value.otherUsers == 1 ? '' : 's'} lose access, and staff user names are deleted.'),
              ] else if (value.company.isNotEmpty)
                _point(context, 'Your access to ${value.company}. Its records stay with the company.'),
              _point(context, 'Your sign-in (${value.email}). You can sign up again later with the same e-mail, as a new account.'),
              _point(context, 'This phone\'s settings for the app.'),
              const SizedBox(height: 12),
              Text('Plan payment records are kept for tax purposes, as the privacy policy says. Print or share any invoices and reports you need first.',
                  style: theme.textTheme.bodySmall),
              const SizedBox(height: 24),
              TextField(
                key: const Key('deleteAccountTyped'),
                controller: _typed,
                textCapitalization: TextCapitalization.characters,
                decoration: const InputDecoration(labelText: 'Type DELETE to confirm'),
              ),
              const SizedBox(height: 16),
              FilledButton.icon(
                key: const Key('deleteAccount'),
                style: FilledButton.styleFrom(backgroundColor: theme.colorScheme.error, foregroundColor: theme.colorScheme.onError),
                icon: _busy
                    ? SizedBox.square(dimension: 18, child: CircularProgressIndicator(strokeWidth: 2, color: theme.colorScheme.onError))
                    : const Icon(Icons.delete_forever_outlined),
                label: const Text('Delete my account'),
                onPressed: _busy || _typed.text.trim() != 'DELETE' ? null : () => _delete(value),
              ),
            ],
          ),
        AsyncError(:final error) => Center(
            child: Padding(
              padding: const EdgeInsets.all(32),
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                Text(errorMessage(error), textAlign: TextAlign.center),
                const SizedBox(height: 16),
                FilledButton(onPressed: () => ref.invalidate(accountDeletionInfoProvider), child: const Text('Try again')),
              ]),
            ),
          ),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }

  Widget _point(BuildContext context, String text) => Padding(
        padding: const EdgeInsets.only(bottom: 6),
        child: Row(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Icon(Icons.remove_circle_outline, size: 18, color: Theme.of(context).colorScheme.error),
          const SizedBox(width: 8),
          Expanded(child: Text(text)),
        ]),
      );
}
