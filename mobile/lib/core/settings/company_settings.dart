import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../../features/company/application/company_providers.dart';
import '../../features/company/domain/company.dart';
import '../supabase/company_scoped_db.dart';
import '../supabase/supabase_providers.dart';

/// The company the session works in, or null (signed out, choosing a company, loading).
final settingsCompanyIdProvider = Provider<String?>((ref) {
  final state = ref.watch(companyControllerProvider).value;
  return state is CompanyActive ? state.session.companyId : null;
});

/// Every setting the company saved on the server ({key: value}; public.company_settings), read once per company.
final companySettingsProvider = FutureProvider<Map<String, dynamic>>((ref) async {
  final id = ref.watch(settingsCompanyIdProvider);
  if (id == null) return <String, dynamic>{};
  final r = await ref.watch(supabaseClientProvider).rpc<dynamic>('company_settings', params: companyParams(id, null));
  return Map<String, dynamic>.from(r as Map);
});

/// A setting of the company: saved on the server (so it follows the company to any phone and survives a sign-out),
/// with a copy on this phone for each company so it shows at once and offline.
///
/// Signed out (or before a company is open) it is the phone's own value under [legacyKey], as before; the first time a
/// company has none saved yet, that phone value is given to it.
abstract class CompanySettingController<T> extends Notifier<T> {
  /// The server key (public.fl_companysettings.fkey).
  String get key;

  /// Where the phone kept it before settings were the company's.
  String get legacyKey;

  T get defaults;
  T decode(Object? json);
  Object? encode(T value);

  /// The value under [legacyKey] in its old form (a JSON text unless overridden), or null.
  T? readLegacy(SharedPreferences prefs) {
    final s = prefs.getString(legacyKey);
    return s == null ? null : decode(jsonDecode(s));
  }

  Future<void> writeLegacy(SharedPreferences prefs, T value) => prefs.setString(legacyKey, jsonEncode(encode(value)));

  T? _readLegacySafe(SharedPreferences prefs) {
    try {
      return readLegacy(prefs);
    } catch (_) {
      return null; // an old value in another form
    }
  }

  /// Set once the user changes it, so a late restore does not undo it.
  bool _changed = false;
  String? _companyId;
  Future<void>? _restoring;

  String _localKey(String id) => '$legacyKey@$id';

  @override
  T build() {
    _companyId = ref.watch(settingsCompanyIdProvider);
    _changed = false;
    _restoring = _restore(_companyId);
    return defaults;
  }

  /// The setting once restored (read before using it, so a restore still running is not missed).
  Future<T> load() async {
    await _restoring;
    return state;
  }

  Future<void> _restore(String? id) async {
    SharedPreferences? prefs;
    try {
      prefs = await SharedPreferences.getInstance();
      final local = id == null ? _readLegacySafe(prefs) : _decodeText(prefs.getString(_localKey(id)));
      if (local != null && !_changed && _companyId == id) state = local;
    } catch (e) {
      // No storage (tests) or an old value: the defaults.
      debugPrint('settings $key: phone copy not read: $e');
    }
    if (id == null) return;
    try {
      final saved = await ref.read(companySettingsProvider.future);
      if (_changed || _companyId != id) return;
      if (saved.containsKey(key)) {
        state = decode(saved[key]);
        await prefs?.setString(_localKey(id), jsonEncode(encode(state)));
      } else if (prefs != null && prefs.getString(_localKey(id)) == null && prefs.getBool('$legacyKey#given') != true) {
        // The value this phone had before settings were the company's: given once, to the first company opened.
        final old = _readLegacySafe(prefs);
        await prefs.setBool('$legacyKey#given', true);
        if (old != null) {
          state = old;
          await prefs.setString(_localKey(id), jsonEncode(encode(old)));
          await _upload(id, old);
        }
      }
    } catch (e) {
      // Offline or not signed in: the copy on this phone.
      debugPrint('settings $key: company value not read: $e');
    }
  }

  Future<void> save(T value) async {
    _changed = true;
    state = value;
    final id = _companyId;
    try {
      final prefs = await SharedPreferences.getInstance();
      if (id != null) await prefs.setString(_localKey(id), jsonEncode(encode(value)));
      // Also the phone's last choice, for the screens before sign-in.
      await writeLegacy(prefs, value);
    } catch (e) {
      // No storage (tests): kept for this run.
      debugPrint('settings $key: not kept on this phone: $e');
    }
    if (id != null) {
      try {
        await _upload(id, value);
      } catch (e) {
        // Offline: kept on this phone; saved to the company the next time it is changed.
        debugPrint('settings $key: not saved to the company: $e');
      }
    }
  }

  T? _decodeText(String? text) {
    if (text == null) return null;
    try {
      return decode(jsonDecode(text));
    } catch (_) {
      return null;
    }
  }

  Future<void> _upload(String id, T value) async {
    final json = encode(value);
    await ref.read(supabaseClientProvider).rpc<dynamic>('save_company_setting', params: companyParams(id, {'p_key': key, 'p_value': json}));
    final cached = ref.read(companySettingsProvider).value;
    if (cached != null) cached[key] = json;
  }
}
