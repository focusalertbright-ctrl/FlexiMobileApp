import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../company/application/company_providers.dart';

// The company's users and roles (supabase/migrations/20261211000100_users_roles.sql and the staff-users Edge
// Function). Only owners and admins reach them; the server checks.

class Role {
  const Role({required this.id, required this.name, required this.rights, this.users = 0});

  factory Role.fromJson(Map<String, dynamic> j) => Role(
        id: (j['id'] as num).toInt(),
        name: '${j['name'] ?? ''}',
        rights: {for (final r in (j['rights'] as List? ?? const [])) '$r'},
        users: (j['users'] as num?)?.toInt() ?? 0,
      );

  final int id;
  final String name;
  final Set<String> rights;

  /// Users with this role (it cannot be deleted while any have it).
  final int users;
}

/// Someone who signs in to the company: an owner or admin (every right), an e-mail member or a staff user name (a
/// role's rights), or an e-mail invited but not yet signed up.
class CompanyUser {
  const CompanyUser({
    required this.name,
    required this.access,
    this.authUserId,
    this.email,
    this.userName,
    this.staff = false,
    this.roleId,
    this.roleName,
    this.blocked = false,
    this.pending = false,
    this.you = false,
  });

  factory CompanyUser.fromJson(Map<String, dynamic> j) => CompanyUser(
        name: '${j['name'] ?? ''}',
        access: '${j['access'] ?? 'member'}',
        authUserId: j['authUserId'] as String?,
        email: j['email'] as String?,
        userName: j['userName'] as String?,
        staff: j['staff'] == true,
        roleId: (j['roleId'] as num?)?.toInt(),
        roleName: j['roleName'] as String?,
        blocked: j['blocked'] == true,
        pending: j['pending'] == true,
        you: j['you'] == true,
      );

  final String name;

  /// owner, admin or member.
  final String access;
  final String? authUserId, email, userName, roleName;
  final bool staff, blocked, pending, you;
  final int? roleId;

  bool get fullAccess => access == 'owner' || access == 'admin';

  /// How they sign in: the user name (staff) or the e-mail.
  String get signIn => staff ? userName ?? '' : email ?? '';
}

class UsersRepository {
  UsersRepository(this._db, this._client);

  final CompanyScopedDb _db;
  final SupabaseClient _client;

  Future<List<Role>> roles() async =>
      [for (final r in (await _db.rpc<dynamic>('company_roles') as List? ?? const [])) Role.fromJson(Map<String, dynamic>.from(r as Map))];

  Future<RpcResult> saveRole(int id, String name, Set<String> rights) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_role', params: {'p_input': {'id': id, 'name': name, 'rights': rights.toList()..sort()}}));

  Future<RpcResult> deleteRole(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('delete_role', params: {'p_id': id}));

  Future<List<CompanyUser>> users() async => [
        for (final r in (await _db.rpc<dynamic>('company_user_list') as List? ?? const [])) CompanyUser.fromJson(Map<String, dynamic>.from(r as Map)),
      ];

  /// An e-mail member's or staff user's name, role and blocked flag.
  Future<RpcResult> saveUser(String authUserId, {required String name, required int roleId, required bool blocked}) async => RpcResult.fromJson(
      await _db.rpc<dynamic>('save_company_user', params: {'p_input': {'authUserId': authUserId, 'name': name, 'roleId': roleId, 'blocked': blocked}}));

  Future<RpcResult> _staff(Map<String, dynamic> body) async {
    try {
      final r = await _client.functions.invoke('staff-users', body: {...body, 'companyId': _db.companyId});
      return RpcResult.fromJson(r.data);
    } on FunctionException catch (e) {
      final details = e.details;
      return details is Map ? RpcResult.fromJson(details) : RpcResult(ok: false, message: 'The users service did not answer (${e.status}).');
    }
  }

  /// A new user name and password signing in to this company with [roleId]'s rights.
  Future<RpcResult> createStaff({required String userName, required String name, required String password, required int roleId}) =>
      _staff({'action': 'create', 'userName': userName, 'name': name, 'password': password, 'roleId': roleId});

  Future<RpcResult> setStaffPassword(String authUserId, String password) => _staff({'action': 'password', 'authUserId': authUserId, 'password': password});

  /// Deletes a staff user's sign-in (their user record stays for the vouchers they made).
  Future<RpcResult> deleteStaff(String authUserId) => _staff({'action': 'delete', 'authUserId': authUserId});

  /// Gives the company to an e-mail (public.add_company_member): true when they can sign in now, false when it waits
  /// for them to sign up.
  Future<bool> addMember(String email, {bool admin = false}) async {
    final r = await _db.rpc<dynamic>('add_company_member', params: {'p_email': email.trim(), 'p_role': admin ? 'admin' : 'member'}) as Map;
    return r['member'] == true;
  }

  Future<void> removeMember(String email) => _db.rpc<dynamic>('remove_company_member', params: {'p_email': email});
}

final usersRepositoryProvider = Provider<UsersRepository>((ref) => UsersRepository(ref.watch(companyDbProvider), ref.watch(supabaseClientProvider)));

final rolesProvider = FutureProvider.autoDispose<List<Role>>((ref) => ref.watch(usersRepositoryProvider).roles());

final companyUsersProvider = FutureProvider.autoDispose<List<CompanyUser>>((ref) => ref.watch(usersRepositoryProvider).users());
