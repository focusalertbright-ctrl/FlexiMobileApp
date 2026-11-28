import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../app/brand.dart';
import '../../core/supabase/supabase_providers.dart';
import '../auth/application/auth_providers.dart';

/// The terms' version. Change it whenever [termsSections] change: every phone then asks again before the app opens,
/// and the new acceptance is recorded again (app_private.terms_acceptances).
const termsVersion = '2026-10-30';

/// The Terms of Use, as the first-launch screen shows them (title, text).
const termsSections = <(String, String)>[
  (
    '1. The service',
    '$appName keeps your company\'s accounts, bills and reports on cloud servers, so the app needs the internet to work. '
        'By using the app you take up this cloud service under these terms.',
  ),
  (
    '2. Cloud usage is charged',
    'Storing your data, processing your transactions, backups, e-mails and the AI assistant use paid cloud resources. '
        'After the free trial, the service is charged at the plan prices published in the app (Plans & billing) at the time '
        'of use, which follow the market price of these cloud resources and may change. A change of price applies from '
        'your next billing period and is shown in the app before it applies. Charges are paid in advance, taxes extra, and '
        'are not refundable except where the law requires it.',
  ),
  (
    '3. When a plan is not paid',
    'When the trial or a paid period ends without payment, or the monthly transaction limit of your plan is reached, the '
        'company becomes read-only: you can still see and print your data, but not add or change it until the plan is '
        'renewed or upgraded.',
  ),
  (
    '4. Your data',
    'Your company\'s data remains yours. You are responsible for what you enter, for its accuracy, and for your tax and '
        'GST filings made from it. Keep your own copies of important reports. We keep your data separate from other '
        'companies\' and do not sell it.',
  ),
  (
    '5. Your account and staff',
    'One e-mail holds one company. Keep your password secret. The company owner is responsible for the staff users they '
        'add and for what those users do in the app.',
  ),
  (
    '6. Fair use',
    'Do not misuse the service: no unlawful records, no attempts to reach other companies\' data, no automated load that '
        'harms the service. We may block a company that does.',
  ),
  (
    '7. Limitation of liability',
    'The app is provided as it is. We take reasonable care to keep it working and your data safe, but are not liable for '
        'indirect losses, lost profit, or losses from internet, device or third-party failures. Our total liability is '
        'limited to the charges you paid in the three months before the claim.',
  ),
  (
    '8. Changes to these terms',
    'When these terms change, the app shows the new terms and asks you to accept them before you continue.',
  ),
  (
    '9. Law',
    'These terms are governed by the laws of India.',
  ),
];

/// What the app uses on the phone, and why (none of these is asked for until a feature needs it).
const termsPermissions = <(String, String)>[
  ('Internet', 'To keep your company\'s data on the cloud and in step across your phones.'),
  ('Fingerprint / face', 'Only if the platform administrator turns on fingerprint sign-in on this phone.'),
  ('Other apps', 'UPI apps to pay for a plan, e-mail apps for Help & support, and Share / Print for bills and reports.'),
];

/// Where this phone's acceptance is kept, and where it is recorded once the user signs in.
class TermsRepository {
  TermsRepository(this._client);

  final SupabaseClient _client;

  static const _acceptedKey = 'terms.accepted';
  static String _recordedKey(String userId) => 'terms.recorded.$userId';

  /// The terms' version accepted on this phone, or null.
  Future<String?> acceptedVersion() async {
    try {
      return (await SharedPreferences.getInstance()).getString(_acceptedKey);
    } catch (_) {
      return null; // No storage: ask.
    }
  }

  Future<void> accept() async {
    try {
      await (await SharedPreferences.getInstance()).setString(_acceptedKey, termsVersion);
    } catch (_) {
      // Kept for this run only; asked again next time.
    }
  }

  /// Records the acceptance against [userId] on the server, once per user and version on this phone. A failure
  /// (offline, an older server) is retried at the next start.
  Future<void> recordOnce(String userId) async {
    try {
      final prefs = await SharedPreferences.getInstance();
      if (prefs.getString(_recordedKey(userId)) == termsVersion) return;
      await _client.rpc<dynamic>('accept_terms',
          params: {'p_version': termsVersion, 'p_platform': defaultTargetPlatform.name, 'p_app_version': appVersion});
      await prefs.setString(_recordedKey(userId), termsVersion);
    } catch (e) {
      debugPrint('Terms not recorded yet: $e');
    }
  }
}

final termsRepositoryProvider = Provider<TermsRepository>((ref) => TermsRepository(ref.watch(supabaseClientProvider)));

/// Whether this phone accepted the current terms; null while reading.
class TermsController extends Notifier<bool?> {
  @override
  bool? build() {
    _restore();
    return null;
  }

  Future<void> _restore() async {
    final version = await ref.read(termsRepositoryProvider).acceptedVersion();
    state = version == termsVersion;
  }

  Future<void> accept() async {
    await ref.read(termsRepositoryProvider).accept();
    state = true;
  }
}

final termsProvider = NotifierProvider<TermsController, bool?>(TermsController.new);

/// Records the signed-in user's acceptance; watched by the gate so it runs at sign-in and at each start.
final termsRecordingProvider = FutureProvider<void>((ref) async {
  final user = ref.watch(currentUserIdProvider);
  if (user == null || ref.watch(termsProvider) != true) return;
  await ref.read(termsRepositoryProvider).recordOnce(user);
});
