import 'dart:typed_data';

import 'package:supabase_flutter/supabase_flutter.dart';

/// A row was about to be written for a company other than the locked one.
class CompanyMismatchException implements Exception {
  CompanyMismatchException(this.expected, this.actual);
  final String expected;
  final Object? actual;

  @override
  String toString() => 'Row belongs to company $actual, not the active company $expected';
}

/// Returns [values] (a row or a list of rows) with `company_id` set to [companyId]; refuses a row that names another.
Object stampCompany(Object values, String companyId) {
  Map<String, dynamic> stamp(Map<String, dynamic> row) {
    final current = row['company_id'];
    if (current != null && current != companyId) throw CompanyMismatchException(companyId, current);
    return {...row, 'company_id': companyId};
  }

  return switch (values) {
    Map<String, dynamic> row => stamp(row),
    List<Object?> rows when rows.every((r) => r is Map<String, dynamic>) => [
        for (final r in rows) stamp(r as Map<String, dynamic>),
      ],
    _ => throw ArgumentError.value(values, 'values', 'a row map or a list of row maps'),
  };
}

/// Report RPC parameters: `p_company_id` first, as every report function in supabase/migrations expects.
Map<String, dynamic> companyParams(String companyId, Map<String, dynamic>? params) {
  final given = params?['p_company_id'];
  if (given != null && given != companyId) throw CompanyMismatchException(companyId, given);
  return {...?params, 'p_company_id': companyId};
}

/// Every table and report access of the app, bound to the company locked at sign-in.
///
/// Reads, updates and deletes are filtered on `company_id`, inserts and upserts carry it, RPCs receive it as
/// `p_company_id`. Row Level Security enforces the same rule on the server; this keeps every request explicit and
/// stops a mistake (a row from another screen, a stale id) before it is sent. Repositories get this from
/// `companyDbProvider` and never use the Supabase client for data directly.
class CompanyScopedDb {
  CompanyScopedDb(this._client, this.companyId);

  final SupabaseClient _client;
  final String companyId;

  PostgrestFilterBuilder<PostgrestList> select(String table, [String columns = '*']) =>
      _client.from(table).select(columns).eq('company_id', companyId);

  PostgrestFilterBuilder<dynamic> insert(String table, Object values) =>
      _client.from(table).insert(stampCompany(values, companyId));

  PostgrestFilterBuilder<dynamic> upsert(String table, Object values, {String? onConflict}) =>
      _client.from(table).upsert(stampCompany(values, companyId), onConflict: onConflict);

  PostgrestFilterBuilder<dynamic> update(String table, Map<String, dynamic> values) =>
      _client.from(table).update(stampCompany(values, companyId) as Map<String, dynamic>).eq('company_id', companyId);

  PostgrestFilterBuilder<dynamic> delete(String table) => _client.from(table).delete().eq('company_id', companyId);

  PostgrestFilterBuilder<T> rpc<T>(String function, {Map<String, dynamic>? params}) =>
      _client.rpc<T>(function, params: companyParams(companyId, params));

  /// The private bucket of the company files (logo, photos, attachments), every path under the company id
  /// (supabase/migrations/20261018000100_tenancy.sql); its storage policies keep each company to its own folder.
  static const fileBucket = 'manishee';

  /// [relative] inside the company's folder: the company id, '/', then [relative].
  String filePath(String relative) => '$companyId/$relative';

  /// Writes [bytes] at [relative] in the company's folder (over a file there); its full path.
  Future<String> uploadFile(String relative, Uint8List bytes, {required String contentType}) async {
    final path = filePath(relative);
    await _client.storage.from(fileBucket).uploadBinary(path, bytes, fileOptions: FileOptions(contentType: contentType, upsert: true));
    return path;
  }

  /// A company file by its full path (as a table stores it); a path outside the company's folder is refused.
  Future<Uint8List> downloadFile(String path) => _client.storage.from(fileBucket).download(_own(path));

  Future<void> removeFile(String path) => _client.storage.from(fileBucket).remove([_own(path)]);

  String _own(String path) {
    if (!path.startsWith('$companyId/')) throw CompanyMismatchException(companyId, path);
    return path;
  }
}
