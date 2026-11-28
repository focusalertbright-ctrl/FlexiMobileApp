import 'package:supabase_flutter/supabase_flutter.dart';

import '../domain/company.dart';
import '../domain/company_details.dart';

/// The user's companies and the switch between them (supabase/migrations/20261018000100_tenancy.sql). The only
/// data access outside CompanyScopedDb: it reads the user's own profile and memberships, before a company is locked.
class CompanyRepository {
  CompanyRepository(this._client);

  final SupabaseClient _client;

  Future<String?> activeCompanyId(String userId) async {
    final row = await _client.from('profiles').select('company_id').eq('id', userId).maybeSingle();
    return row?['company_id'] as String?;
  }

  Future<List<Membership>> memberships(String userId) async {
    final rows = await _client
        .from('company_users')
        .select('company_id, role, companies(name, status)')
        .eq('user_id', userId)
        .eq('is_active', true);
    final list = rows.map(Membership.fromRow).toList();
    // A platform administrator may open every company (supabase/migrations/20261022000100_platform_admins.sql).
    if (await isPlatformAdmin()) {
      final mine = {for (final m in list) m.companyId};
      final all = await _client.from('companies').select('id, name, status').eq('is_template', false);
      for (final c in all) {
        if (!mine.contains(c['id'])) {
          list.add(Membership(companyId: '${c['id']}', name: '${c['name'] ?? ''}', role: 'owner', companyActive: (c['status'] as num?) == 1));
        }
      }
    }
    list.sort((a, b) => a.name.toLowerCase().compareTo(b.name.toLowerCase()));
    return list;
  }

  /// Platform administrators create companies and may open every one (supabase can_create_company).
  Future<bool> isPlatformAdmin() async => await _client.rpc<dynamic>('can_create_company') == true;

  /// Makes [companyId] the active company of the profile; refused unless the user is an active member.
  Future<void> switchCompany(String companyId) => _client.rpc<dynamic>('switch_company', params: {'p_company_id': companyId});

  /// The signed-in e-mail's one company, created from the template with [details]; it becomes the active company.
  Future<String> registerCompany(CompanyDetails details) async =>
      (await _client.rpc<dynamic>('register_company', params: {'p_details': details.toJson()})) as String;

  /// Company › New Company (platform administrators): it becomes their active company (they open every company, without
  /// membership); with [ownerEmail], that customer becomes its owner (now, or when they sign up and confirm the e-mail). Returns its id.
  Future<String> createCompany(String name, {String ownerEmail = ''}) async => (await _client.rpc<dynamic>('create_company', params: {
        'p_name': name.trim(),
        if (ownerEmail.trim().isNotEmpty) 'p_owner_email': ownerEmail.trim(),
      })) as String;
}
