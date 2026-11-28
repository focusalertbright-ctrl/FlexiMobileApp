import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/format.dart';
import 'pos_voice.dart';
import 'voice_command.dart';

/// POS Settings › Voice sales: the microphone on the POS screen, its language, spoken replies, "Save?" before saving
/// and printing after a sale. Kept on this phone and saved as changed.
class VoiceSettingsScreen extends ConsumerStatefulWidget {
  const VoiceSettingsScreen({super.key});

  @override
  ConsumerState<VoiceSettingsScreen> createState() => _VoiceSettingsScreenState();
}

class _VoiceSettingsScreenState extends ConsumerState<VoiceSettingsScreen> {
  late final VoiceEngine _engine = ref.read(voiceEngineProvider);
  bool _trying = false;
  String _heard = '';
  String? _understood;

  /// The recogniser's other guesses for what was said.
  List<String> _others = const [];

  @override
  void initState() {
    super.initState();
    _engine;
  }

  @override
  void dispose() {
    _engine.stop();
    _engine.silence();
    super.dispose();
  }

  void _set(VoiceSettings s) => ref.read(voiceSettingsProvider.notifier).save(s);

  /// Listens once and shows what was heard and how POS would take it.
  Future<void> _try() async {
    if (_trying) return;
    final s = ref.read(voiceSettingsProvider), engine = _engine;
    setState(() {
      _trying = true;
      _heard = '';
      _understood = null;
      _others = const [];
    });
    final done = Completer<String?>();
    await engine.listen(
      locale: s.locale,
      onWords: (w, last, others) {
        if (mounted) {
          setState(() {
            _heard = w;
            _others = [for (final o in others) if (o.trim().isNotEmpty && o != w) o];
          });
        }
        if (last && !done.isCompleted) done.complete(null);
      },
      onEnd: (error) {
        if (!done.isCompleted) done.complete(error);
      },
    );
    final error = await done.future;
    if (!mounted) return;
    final text = error ?? (_heard.trim().isEmpty ? 'Nothing was heard. Tap and speak a little louder.' : describeCommand(parseVoice(_heard)));
    setState(() {
      _trying = false;
      _understood = text;
    });
    if (s.speak && error == null && _heard.trim().isNotEmpty) await engine.speak(text, language: s.ttsLanguage);
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final s = ref.watch(voiceSettingsProvider);
    Widget heading(String text) => Padding(
          padding: const EdgeInsets.only(top: 16, bottom: 4),
          child: Text(text, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
        );
    return Scaffold(
      appBar: AppBar(title: const Text('Voice sales')),
      body: ListView(padding: const EdgeInsets.fromLTRB(16, 4, 16, 32), children: [
        SwitchListTile(
          key: const Key('voiceEnabled'),
          contentPadding: EdgeInsets.zero,
          value: s.enabled,
          onChanged: (v) => _set(s.copyWith(enabled: v)),
          secondary: const Icon(Icons.mic_none),
          title: const Text('Sell by voice'),
          subtitle: const Text('A microphone button beside Pay: say the products, the customer and the payment.'),
        ),
        Text('Saved on this phone only, as you change it. Speech recognition uses the phone\'s Google speech service.',
            style: theme.textTheme.bodySmall),
        heading('Language'),
        DropdownButtonFormField<String>(
          key: Key('voiceLocale-${s.locale}'), // shown again when the saved one comes in
          initialValue: s.locale,
          decoration: const InputDecoration(prefixIcon: Icon(Icons.translate)),
          items: [for (final e in voiceLocales.entries) DropdownMenuItem(value: e.key, child: Text(e.value))],
          onChanged: s.enabled ? (v) => _set(s.copyWith(locale: v)) : null,
        ),
        Padding(
          padding: const EdgeInsets.only(top: 4),
          child: Text(
              s.tamil
                  ? 'Say the commands in Tamil or English ("ரெண்டு பால்", "கேஷ்ல 500", "சேவ் பண்ணி பிரிண்ட்"). Replies are spoken in English.'
                  : 'Commands are in English; say product names as they are saved in the product master. Choose Tamil to speak Tamil.',
              style: theme.textTheme.bodySmall),
        ),
        heading('While selling'),
        SwitchListTile(
          key: const Key('voiceSpeak'),
          contentPadding: EdgeInsets.zero,
          value: s.speak,
          onChanged: s.enabled ? (v) => _set(s.copyWith(speak: v)) : null,
          title: const Text('Speak the replies'),
          subtitle: const Text('"Added 2 milk. Total 96 rupees." "Give back 180 rupees."'),
        ),
        const TamilRepliesSwitch(),
        SwitchListTile(
          key: const Key('voiceKeepListening'),
          contentPadding: EdgeInsets.zero,
          value: s.keepListening,
          onChanged: s.enabled ? (v) => _set(s.copyWith(keepListening: v)) : null,
          title: const Text('Keep listening'),
          subtitle: const Text('Listens again after each command until you tap the microphone or say "stop". Off: one command per tap.'),
        ),
        Padding(
          padding: const EdgeInsets.only(top: 4),
          child: Text('After the payment mode it reads out the bill and asks: "Save, or save and print?"', style: theme.textTheme.bodySmall),
        ),
        heading('Save & Print'),
        Text('Straight to a Bluetooth or Wi-Fi printer, or the phone\'s print screen: set in POS Settings › Printer.', style: theme.textTheme.bodySmall),
        heading('Try it'),
        Card(
          child: Padding(
            padding: const EdgeInsets.all(14),
            child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
              Text('Tap and say, for example, "2 milk and 1 bread" or "cash 500". Nothing is added to a bill.', style: theme.textTheme.bodySmall),
              const SizedBox(height: 10),
              FilledButton.tonalIcon(
                key: const Key('voiceTry'),
                onPressed: s.enabled && !_trying ? _try : null,
                icon: Icon(_trying ? Icons.graphic_eq : Icons.mic),
                label: Text(_trying ? 'Listening…' : 'Try the microphone'),
              ),
              if (_heard.isNotEmpty) Padding(padding: const EdgeInsets.only(top: 10), child: Text('Heard: “$_heard”', key: const Key('voiceHeard'))),
              if (_others.isNotEmpty)
                Text('Also possible: ${_others.take(4).map((o) => '“$o”').join(', ')}', style: theme.textTheme.bodySmall),
              if (_understood != null)
                Padding(
                  padding: const EdgeInsets.only(top: 4),
                  child: Text(_understood!, key: const Key('voiceUnderstood'), style: const TextStyle(fontWeight: FontWeight.w700)),
                ),
            ]),
          ),
        ),
      ]),
    );
  }
}

/// POS Settings › Tamil replies: voice POS answers in Tamil, shown and spoken with the phone's Tamil voice. Kept on
/// this phone, saved as changed; warns when the phone has no Tamil voice.
class TamilRepliesSwitch extends ConsumerStatefulWidget {
  const TamilRepliesSwitch({super.key});

  @override
  ConsumerState<TamilRepliesSwitch> createState() => _TamilRepliesSwitchState();
}

class _TamilRepliesSwitchState extends ConsumerState<TamilRepliesSwitch> {
  bool? _hasVoice;

  Future<void> _check() async {
    final has = await ref.read(voiceEngineProvider).hasVoice('ta-IN');
    if (mounted) setState(() => _hasVoice = has);
  }

  @override
  Widget build(BuildContext context) {
    final s = ref.watch(voiceSettingsProvider);
    if (s.tamilReplies && _hasVoice == null) _check();
    return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
      SwitchListTile(
        key: const Key('voiceTamilReplies'),
        contentPadding: EdgeInsets.zero,
        secondary: const Icon(Icons.translate),
        value: s.tamilReplies,
        onChanged: s.enabled
            ? (v) {
                ref.read(voiceSettingsProvider.notifier).save(s.copyWith(tamilReplies: v));
                if (v) _check();
              }
            : null,
        title: const Text('தமிழில் பதில் (Tamil replies)'),
        subtitle: Text(s.enabled
            ? '"பால் 2 சேர்க்கப்பட்டது. மொத்தம் 96 ரூபாய்." Voice sales answer in Tamil on this phone.'
            : 'Switch on Voice sales first.'),
      ),
      if (s.tamilReplies && _hasVoice == false)
        Padding(
          padding: const EdgeInsets.only(bottom: 8),
          child: Text(
            "This phone has no Tamil voice yet: Settings › Accessibility › Text-to-speech › Google › Install voice data › Tamil. "
            'Until then the Tamil replies are shown but may not be spoken.',
            key: const Key('noTamilVoice'),
            style: TextStyle(color: Theme.of(context).colorScheme.error),
          ),
        ),
    ]);
  }
}

/// How POS takes a command, in words ("Add 2 × milk, 3 × bread").
String describeCommand(VoiceCommand c) => switch (c) {
      AddItems(:final items) => 'Add ${items.map((i) => '${quantity(i.quantity)}${i.unit.isEmpty ? '' : ' ${i.unit}'} × ${i.name}').join(', ')}',
      RemoveItem(:final name) => 'Remove $name',
      SetQuantity(:final name, quantity: final q) => 'Quantity of $name: ${quantity(q)}',
      Pay(:final payments) => 'Pay by ${payments.map((p) => '${p.mode.label}${p.amount == null ? '' : ' ${money(p.amount!)}'}').join(' + ')} and save',
      ChooseCustomer(:final query) => 'Customer: $query',
      Pick(:final index) => 'Choose number $index',
      UsePoints(:final on) => on ? "Use the customer's points" : 'Do not use points',
      GiveDiscount(:final value, :final rupees, :final product) => value == 0
          ? 'Remove the discount${product.isEmpty ? '' : ' on $product'}'
          : 'Discount ${rupees ? '₹${money(value)}' : '${quantity(value)}%'}${product.isEmpty ? ' on the bill' : ' on $product'}',
      Undo() => 'Undo the last product',
      ClearBill() => 'Clear the bill',
      Total() => 'Say the total',
      PrintBill() => 'Print the last bill',
      Help() => 'Show the commands',
      Yes() => 'Yes / Save',
      SaveAndPrint() => 'Save and print',
      No() => 'No',
      StopListening() => 'Stop listening',
      NotUnderstood() => 'Not understood. Try "2 milk" or "pay cash".',
    };
