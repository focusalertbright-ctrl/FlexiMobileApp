import 'dart:async';

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_tts/flutter_tts.dart';
import 'package:speech_to_text/speech_to_text.dart';
import '../../../core/settings/company_settings.dart';

/// The recognition languages offered: English as spoken in India first (Indian names and accents).
const voiceLocales = {'en_IN': 'English (India)', 'ta_IN': 'தமிழ் (Tamil)', 'en_US': 'English (US)', 'en_GB': 'English (UK)'};

/// POS › Voice sales, kept on this phone (each counter has its own microphone, voice and printer).
class VoiceSettings {
  const VoiceSettings({
    this.enabled = false,
    this.locale = 'en_IN',
    this.speak = true,
    this.keepListening = true,
    this.tamilReplies = false,
  });

  factory VoiceSettings.fromJson(Map<String, dynamic> j) => VoiceSettings(
        enabled: j['enabled'] == true,
        locale: voiceLocales.containsKey(j['locale']) ? j['locale'] as String : 'en_IN',
        speak: j['speak'] != false,
        keepListening: j['keepListening'] != false,
        tamilReplies: j['tamilReplies'] == true,
      );

  /// The microphone button on the POS screen.
  final bool enabled;

  /// What recognition listens for, as speech_to_text names it (en_IN).
  final String locale;

  /// Replies spoken aloud ("Added 2 milk. Total 96 rupees").
  final bool speak;

  /// Listens again after each command, until stopped (else one command per tap).
  final bool keepListening;


  /// Replies shown and spoken in Tamil (POS Settings › Tamil replies), with the phone's Tamil voice.
  final bool tamilReplies;

  /// Listening for Tamil (the commands in Tamil or English).
  bool get tamil => locale == 'ta_IN';

  /// The language replies are spoken in, as text-to-speech names it: Tamil for Tamil replies, else English (India)
  /// when listening for Tamil, else the listening language.
  String get ttsLanguage => tamilReplies ? 'ta-IN' : (tamil ? 'en-IN' : locale.replaceAll('_', '-'));

  Map<String, dynamic> toJson() =>
      {'enabled': enabled, 'locale': locale, 'speak': speak, 'keepListening': keepListening, 'tamilReplies': tamilReplies};

  VoiceSettings copyWith({bool? enabled, String? locale, bool? speak, bool? keepListening, bool? tamilReplies}) => VoiceSettings(
        enabled: enabled ?? this.enabled,
        locale: locale ?? this.locale,
        speak: speak ?? this.speak,
        keepListening: keepListening ?? this.keepListening,
        tamilReplies: tamilReplies ?? this.tamilReplies,
      );
}

/// The company's voice sales settings (saved on the server).
class VoiceSettingsController extends CompanySettingController<VoiceSettings> {
  @override
  String get key => 'posVoice';
  @override
  String get legacyKey => 'pos.voice';
  @override
  VoiceSettings get defaults => const VoiceSettings();

  @override
  VoiceSettings decode(Object? json) => VoiceSettings.fromJson(Map<String, dynamic>.from(json as Map));
  @override
  Object? encode(VoiceSettings value) => value.toJson();
}

final voiceSettingsProvider = NotifierProvider<VoiceSettingsController, VoiceSettings>(VoiceSettingsController.new);

/// The phone's speech recognition and text-to-speech, behind an interface the tests replace.
abstract class VoiceEngine {
  /// Asks for the microphone the first time; false when refused or the phone has no recognition.
  Future<bool> ready();

  /// Listens once: [onWords] with the words so far ([done] on the last, with the recogniser's other guesses in
  /// [alternates], best first), then [onEnd]: with nothing heard too, and null for a passing hiccup (try again).
  Future<void> listen(
      {required String locale,
      required void Function(String words, bool done, List<String> alternates) onWords,
      required void Function(String? error) onEnd});

  Future<void> stop();

  /// Says [text] and completes when it has been said.
  Future<void> speak(String text, {required String language});

  Future<void> silence();

  /// The phone has a text-to-speech voice for [language] (ta-IN).
  Future<bool> hasVoice(String language);
}

class DeviceVoiceEngine implements VoiceEngine {
  final _speech = SpeechToText();
  FlutterTts? _tts;
  bool? _ready;
  void Function(String?)? _onEnd;

  /// The recogniser has said "listening" for the listen now on: an end ("done", "notListening") before that is the
  /// previous listen's, late, and must not end this one.
  bool _started = false;

  void _end([String? error]) {
    final end = _onEnd;
    _onEnd = null;
    end?.call(error);
  }

  @override
  Future<bool> ready() async {
    if (_ready == true) return true;
    _ready = await _speech.initialize(
      onStatus: (status) {
        if (status == SpeechToText.listeningStatus) {
          _started = true;
        } else if ((status == SpeechToText.doneStatus || status == SpeechToText.notListeningStatus) && _started) {
          // The final words come just before or after "done": let them in first.
          final end = _onEnd;
          Future<void>.delayed(const Duration(milliseconds: 300), () {
            if (identical(end, _onEnd)) _end();
          });
        }
      },
      onError: (e) => _end(switch (e.errorMsg) {
        'error_permission' || 'error_insufficient_permissions' => 'Microphone permission is off for the app.',
        'error_network' || 'error_network_timeout' || 'error_server' => 'Speech recognition needs the internet on this phone.',
        'error_language_not_supported' || 'error_language_unavailable' =>
          "This phone can't recognise the chosen language: choose English (India) in Voice sales, or add the language in Google voice typing.",
        // Nothing said, or the recogniser busy / restarting: listen again.
        _ => null,
      }),
    );
    return _ready!;
  }

  @override
  Future<void> listen(
      {required String locale,
      required void Function(String words, bool done, List<String> alternates) onWords,
      required void Function(String? error) onEnd}) async {
    if (!await ready()) {
      onEnd('Speech recognition is not available: allow the microphone for the app, or install Google speech services.');
      return;
    }
    // Let the last listen finish (a new one while it runs is refused as "busy"), and the speaker's last word fade.
    for (var waited = 0; _speech.isListening && waited < 1500; waited += 50) {
      await Future<void>.delayed(const Duration(milliseconds: 50));
    }
    if (_speech.isListening) await _speech.cancel();
    await Future<void>.delayed(const Duration(milliseconds: 250));
    _started = false;
    _onEnd = onEnd;
    try {
      await _speech.listen(
        onResult: (r) => onWords(r.recognizedWords, r.finalResult, [for (final a in r.alternates) a.recognizedWords]),
        listenOptions: SpeechListenOptions(
          localeId: locale,
          partialResults: true,
          cancelOnError: true,
          listenMode: ListenMode.dictation,
          listenFor: const Duration(seconds: 60),
          pauseFor: const Duration(seconds: 3),
        ),
      );
    } catch (_) {
      _end(); // refused: listen again
    }
  }

  @override
  Future<void> stop() async {
    _onEnd = null;
    if (_speech.isListening) await _speech.stop();
  }

  @override
  Future<void> speak(String text, {required String language}) async {
    final tts = _tts ??= FlutterTts();
    try {
      await tts.awaitSpeakCompletion(true);
      await tts.setLanguage(language);
      await tts.setSpeechRate(.5);
      await tts.speak(text);
    } catch (_) {
      // No voice on the phone: the words are on the screen anyway.
    }
  }

  @override
  Future<void> silence() async {
    await _tts?.stop();
  }

  @override
  Future<bool> hasVoice(String language) async {
    try {
      return await (_tts ??= FlutterTts()).isLanguageAvailable(language) == true;
    } catch (_) {
      return false;
    }
  }
}

final voiceEngineProvider = Provider<VoiceEngine>((ref) => DeviceVoiceEngine());
