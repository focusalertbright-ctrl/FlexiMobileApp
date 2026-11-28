/// Build-time settings: `flutter run --dart-define-from-file=env.json` (copy env.example.json; env.json is not
/// committed). The publishable key (the legacy anon key also works) is safe in the app: Row Level Security decides
/// what it can reach.
abstract final class Env {
  static const supabaseUrl = String.fromEnvironment('SUPABASE_URL');
  static const supabasePublishableKey = String.fromEnvironment('SUPABASE_PUBLISHABLE_KEY');

  static bool get isConfigured => supabaseUrl.isNotEmpty && supabasePublishableKey.isNotEmpty;
}
