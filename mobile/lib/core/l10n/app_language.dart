import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'translations.dart';
import '../settings/company_settings.dart';

/// A language the app can be shown in: English and the 22 languages of the Eighth Schedule.
class AppLanguage {
  const AppLanguage(this.code, this.english, this.native, {this.materialLocale = true});

  /// ISO 639 code (en, hi, ta, ...).
  final String code;
  final String english, native;

  /// Flutter's own widgets (date pickers, calendars, Cancel / OK) are translated for this language; else they stay in
  /// English while the app's words are translated.
  final bool materialLocale;

  /// The app's own words exist for it (the rest show in English).
  bool get translated => code == 'en' || translations.containsKey(code);
}

const appLanguages = [
  AppLanguage('en', 'English', 'English'),
  AppLanguage('as', 'Assamese', 'অসমীয়া'),
  AppLanguage('bn', 'Bengali', 'বাংলা'),
  AppLanguage('brx', 'Bodo', 'बड़ो', materialLocale: false),
  AppLanguage('doi', 'Dogri', 'डोगरी', materialLocale: false),
  AppLanguage('gu', 'Gujarati', 'ગુજરાતી'),
  AppLanguage('hi', 'Hindi', 'हिन्दी'),
  AppLanguage('kn', 'Kannada', 'ಕನ್ನಡ'),
  AppLanguage('ks', 'Kashmiri', 'کٲشُر', materialLocale: false),
  AppLanguage('kok', 'Konkani', 'कोंकणी', materialLocale: false),
  AppLanguage('mai', 'Maithili', 'मैथिली', materialLocale: false),
  AppLanguage('ml', 'Malayalam', 'മലയാളം'),
  AppLanguage('mni', 'Manipuri', 'মৈতৈলোন্', materialLocale: false),
  AppLanguage('mr', 'Marathi', 'मराठी'),
  AppLanguage('ne', 'Nepali', 'नेपाली'),
  AppLanguage('or', 'Odia', 'ଓଡ଼ିଆ'),
  AppLanguage('pa', 'Punjabi', 'ਪੰਜਾਬੀ'),
  AppLanguage('sa', 'Sanskrit', 'संस्कृतम्', materialLocale: false),
  AppLanguage('sat', 'Santali', 'ᱥᱟᱱᱛᱟᱲᱤ', materialLocale: false),
  AppLanguage('sd', 'Sindhi', 'سنڌي', materialLocale: false),
  AppLanguage('ta', 'Tamil', 'தமிழ்'),
  AppLanguage('te', 'Telugu', 'తెలుగు'),
  AppLanguage('ur', 'Urdu', 'اردو'),
];

AppLanguage languageOf(String code) => appLanguages.firstWhere((l) => l.code == code, orElse: () => appLanguages.first);

/// The company's language (Settings › Language, saved on the server); before sign-in the last one chosen on this phone;
/// English until one is chosen.
class LanguageController extends CompanySettingController<String> {
  @override
  String get key => 'language';
  @override
  String get legacyKey => 'app.language';
  @override
  String get defaults => 'en';

  @override
  String decode(Object? json) => json is String && appLanguages.any((l) => l.code == json) ? json : 'en';
  @override
  Object? encode(String value) => value;

  @override
  String? readLegacy(SharedPreferences prefs) {
    final saved = prefs.getString(legacyKey);
    return saved != null && appLanguages.any((l) => l.code == saved) ? saved : null;
  }

  @override
  Future<void> writeLegacy(SharedPreferences prefs, String value) => prefs.setString(legacyKey, value);

  Future<void> choose(String code) => save(code);
}

final languageProvider = NotifierProvider<LanguageController, String>(LanguageController.new);

/// The chosen language for the widgets below it; read with `context.tr('Sales')`.
class AppStrings extends InheritedWidget {
  const AppStrings({super.key, required this.code, required super.child});

  final String code;

  static String codeOf(BuildContext context) => context.dependOnInheritedWidgetOfExactType<AppStrings>()?.code ?? 'en';

  @override
  bool updateShouldNotify(AppStrings old) => old.code != code;
}

extension Translate on BuildContext {
  /// [english] in the chosen language, or as it is when there is no translation.
  String tr(String english) => translate(AppStrings.codeOf(this), english);
}

/// [english] in [code], or as it is.
String translate(String code, String english) {
  if (code == 'en') return english;
  final words = translations[code];
  if (words == null) return english;
  final whole = words[english];
  if (whole != null) return whole;
  // "Sales Return Register": the voucher's name, then "Register".
  if (english.endsWith(' Register')) {
    final base = english.substring(0, english.length - ' Register'.length);
    if (words.containsKey(base)) return '${words[base]} ${words['Register'] ?? 'Register'}';
  }
  return english;
}
