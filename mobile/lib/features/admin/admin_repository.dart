import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../company/application/company_providers.dart';

/// A company signing up, as the platform administrator is told (public.admin_notifications).
class AdminNotice {
  const AdminNotice({required this.id, required this.companyName, required this.ownerEmail, required this.createdAt, this.companyId, this.kind = 'company_signup'});

  /// company_signup, or payment_request (a company sent a plan payment to verify).
  final String kind;

  final int id;
  final String? companyId;
  final String companyName, ownerEmail;
  final DateTime createdAt;
}

/// The platform administrator's tools (supabase/migrations/20261207000100_admin_company_data.sql): sign-up notices and
/// deleting a company's transactions, its data (default masters kept) or the company. The server refuses everyone else.
class AdminRepository {
  AdminRepository(this._client);

  final SupabaseClient _client;

  /// Sign-ups not yet marked read, the newest first.
  Future<List<AdminNotice>> unreadNotices() async {
    final rows = await _client
        .from('admin_notifications')
        .select('id, kind, company_id, company_name, owner_email, created_at')
        .isFilter('read_at', null)
        .order('created_at', ascending: false)
        .limit(100);
    return [
      for (final r in rows)
        AdminNotice(
          id: (r['id'] as num).toInt(),
          companyId: r['company_id'] as String?,
          kind: '${r['kind'] ?? 'company_signup'}',
          companyName: '${r['company_name'] ?? ''}',
          ownerEmail: '${r['owner_email'] ?? ''}',
          createdAt: DateTime.parse('${r['created_at']}').toLocal(),
        ),
    ];
  }

  Future<void> markRead(Iterable<int> ids) async {
    if (ids.isEmpty) return;
    await _client.from('admin_notifications').update({'read_at': DateTime.now().toUtc().toIso8601String()}).inFilter('id', ids.toList());
  }

  /// Every company (not the template), by name, and whether it is blocked (companies.status 0).
  Future<List<({String id, String name, bool blocked})>> companies() async {
    final rows = await _client.from('companies').select('id, name, status').eq('is_template', false).order('name');
    return [for (final r in rows) (id: '${r['id']}', name: '${r['name'] ?? ''}', blocked: (r['status'] as num?) != 1)];
  }

  /// Blocks (no one can work in it, the app says "Company blocked") or unblocks a company.
  Future<RpcResult> setBlocked(String companyId, bool blocked) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_set_company_blocked', params: {'p_company_id': companyId, 'p_blocked': blocked}));

  /// [kind] 'transactions', 'all' or 'company'; [confirm] is the company's name as typed.
  Future<RpcResult> delete(String kind, String companyId, String confirm) async {
    final function = switch (kind) {
      'transactions' => 'admin_delete_transactions',
      'all' => 'admin_delete_all_data',
      _ => 'admin_delete_company',
    };
    return RpcResult.fromJson(await _client.rpc<dynamic>(function, params: {'p_company_id': companyId, 'p_confirm': confirm}));
  }
}

/// Every company with its blocked flag, for Company data.
final adminCompaniesProvider = FutureProvider.autoDispose((ref) => ref.watch(adminRepositoryProvider).companies());

final adminRepositoryProvider = Provider<AdminRepository>((ref) => AdminRepository(ref.watch(supabaseClientProvider)));

/// Unread sign-up notices; none for anyone but the platform administrator.
final adminNoticesProvider = FutureProvider<List<AdminNotice>>((ref) async {
  final admin = await ref.watch(canCreateCompanyProvider.future);
  if (!admin) return const [];
  return ref.watch(adminRepositoryProvider).unreadNotices();
});
