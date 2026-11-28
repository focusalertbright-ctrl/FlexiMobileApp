import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../app/brand.dart';
import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../company/application/company_providers.dart';

// Help & support (supabase/migrations/20261222000100_support_ai.sql, functions/support-ai): e-mail to support, and the
// AI assistant that answers on using the app (masters, transactions, reports, the company's own settings).

/// What the Support screen offers: where to write, and whether the assistant is on.
class SupportInfo {
  const SupportInfo({required this.email, required this.aiEnabled});

  factory SupportInfo.fromJson(Map<String, dynamic> j) => SupportInfo(email: '${j['email'] ?? ''}'.trim(), aiEnabled: j['aiEnabled'] == true);

  final String email;
  final bool aiEnabled;
}

/// One message of the conversation with the assistant.
class ChatMessage {
  const ChatMessage(this.fromUser, this.text, {this.failed = false});

  final bool fromUser;
  final String text;

  /// The assistant did not answer: [text] says why (not sent back to it).
  final bool failed;

  Map<String, String> toJson() => {'role': fromUser ? 'user' : 'assistant', 'content': text};
}

/// The assistant's answer, or why there is none.
class AssistantReply {
  const AssistantReply.answer(String this.answer) : message = null;
  const AssistantReply.refused(String this.message) : answer = null;

  final String? answer, message;

  bool get ok => answer != null;
}

/// The e-mail to support, with the company, the user and the app's version filled in.
Uri supportMail(String to, {required String company, required String user}) => Uri(
      scheme: 'mailto',
      path: to,
      query: _query({
        'subject': '$appName support - $company',
        'body': '\n\n\n---\nCompany: $company\nUser: $user\nApp: $appName $appVersion',
      }),
    );

// mailto wants %20 for spaces (Uri.queryParameters would give +).
String _query(Map<String, String> q) => q.entries.map((e) => '${e.key}=${Uri.encodeComponent(e.value)}').join('&');

class SupportRepository {
  SupportRepository(this._client, this._db);

  final SupabaseClient _client;
  final CompanyScopedDb _db;

  Future<SupportInfo> info() async => SupportInfo.fromJson(Map<String, dynamic>.from(await _db.rpc<dynamic>('support_info') as Map));

  /// Asks the assistant, with the conversation so far (the last message is the question).
  Future<AssistantReply> ask(List<ChatMessage> conversation) async {
    try {
      final r = await _client.functions.invoke('support-ai', body: {
        'companyId': _db.companyId,
        'messages': [for (final m in conversation) if (!m.failed) m.toJson()],
      });
      return _reply(r.data);
    } on FunctionException catch (e) {
      final reply = _reply(e.details);
      return reply.ok || reply.message != null ? reply : AssistantReply.refused('The assistant did not answer (${e.status}). Please try again.');
    }
  }

  AssistantReply _reply(Object? data) {
    if (data is Map && data['ok'] == true && '${data['answer'] ?? ''}'.trim().isNotEmpty) return AssistantReply.answer('${data['answer']}'.trim());
    if (data is Map && data['message'] != null) return AssistantReply.refused('${data['message']}');
    return const AssistantReply.refused('The assistant could not answer just now. Please try again.');
  }
}

final supportRepositoryProvider =
    Provider<SupportRepository>((ref) => SupportRepository(ref.watch(supabaseClientProvider), ref.watch(companyDbProvider)));

final supportInfoProvider = FutureProvider.autoDispose<SupportInfo>((ref) => ref.watch(supportRepositoryProvider).info());

// ---------------------------------------------------------------- the platform administrator's settings

class AiSettings {
  const AiSettings({this.enabled = false, this.model = 'openai/gpt-4o-mini', this.dailyLimit = 30, this.supportEmail = '', this.keySet = false});

  factory AiSettings.fromJson(Map<String, dynamic> j) => AiSettings(
        enabled: j['enabled'] == true,
        model: '${j['model'] ?? ''}',
        dailyLimit: (j['dailyLimit'] as num?)?.toInt() ?? 30,
        supportEmail: '${j['supportEmail'] ?? ''}',
        keySet: j['keySet'] == true,
      );

  final bool enabled;
  final String model;

  /// Questions a user may ask a day.
  final int dailyLimit;
  final String supportEmail;

  /// An OpenRouter API key is saved (it is never sent back to the app).
  final bool keySet;
}

class AiSettingsRepository {
  AiSettingsRepository(this._client);

  final SupabaseClient _client;

  Future<AiSettings> load() async => AiSettings.fromJson(Map<String, dynamic>.from(await _client.rpc<dynamic>('admin_ai_settings') as Map));

  /// [apiKey] blank keeps the saved one.
  Future<RpcResult> save({required bool enabled, required String model, required String dailyLimit, required String supportEmail, required String apiKey}) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_save_ai_settings', params: {
        'p_input': {'enabled': enabled, 'model': model.trim(), 'dailyLimit': dailyLimit.trim(), 'supportEmail': supportEmail.trim(), 'apiKey': apiKey.trim()},
      }));
}

final aiSettingsRepositoryProvider = Provider<AiSettingsRepository>((ref) => AiSettingsRepository(ref.watch(supabaseClientProvider)));
