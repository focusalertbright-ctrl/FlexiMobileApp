/// What the save / delete RPCs return (supabase/migrations: save_voucher, save_account, save_product, ...):
/// `{ok: true, id, number}`, `{ok: false, errors: {field: message}}`, `{ok: false, message}` or
/// `{ok: false, confirm: message}` (a stock shortage the user may accept).
class RpcResult {
  const RpcResult({required this.ok, this.id, this.number, this.errors = const {}, this.message, this.confirm});

  factory RpcResult.fromJson(Object? json) {
    final map = json is Map ? Map<String, dynamic>.from(json) : const <String, dynamic>{};
    final errors = map['errors'] is Map ? Map<String, dynamic>.from(map['errors'] as Map) : const <String, dynamic>{};
    return RpcResult(
      ok: map['ok'] == true,
      id: (map['id'] as num?)?.toInt(),
      number: map['number'] as String?,
      errors: errors.map((k, v) => MapEntry(k, '$v')),
      message: map['message'] as String?,
      confirm: map['confirm'] as String?,
    );
  }

  final bool ok;
  final int? id;
  final String? number;

  /// Field errors by the input's key ("partyId", "lines.0.quantity", "custom.3", "footer.0").
  final Map<String, String> errors;
  final String? message;
  final String? confirm;

  String? error(String field) => errors[field];

  /// One line for a snack bar: the message, or the first field error.
  String get summary => message ?? confirm ?? (errors.isEmpty ? 'Not saved.' : errors.values.first);
}
