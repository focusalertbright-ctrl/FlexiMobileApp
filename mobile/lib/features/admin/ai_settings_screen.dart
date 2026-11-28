import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../support/support.dart';

// Administrator › AI assistant (supabase/migrations/20261222000100_support_ai.sql): the customers' AI assistant on
// OpenRouter (its API key, model, the questions a user may ask a day, on / off) and the support e-mail.

class AiSettingsScreen extends ConsumerStatefulWidget {
  const AiSettingsScreen({super.key});

  @override
  ConsumerState<AiSettingsScreen> createState() => _AiSettingsScreenState();
}

class _AiSettingsScreenState extends ConsumerState<AiSettingsScreen> {
  late final Future<AiSettings> _loading = ref.read(aiSettingsRepositoryProvider).load();
  final _key = TextEditingController(), _model = TextEditingController(), _limit = TextEditingController(), _email = TextEditingController();
  bool _enabled = false, _keySet = false, _loaded = false, _busy = false, _hide = true;
  RpcResult? _result;

  @override
  void dispose() {
    for (final c in [_key, _model, _limit, _email]) {
      c.dispose();
    }
    super.dispose();
  }

  void _fill(AiSettings s) {
    if (_loaded) return;
    _loaded = true;
    _enabled = s.enabled;
    _keySet = s.keySet;
    _model.text = s.model;
    _limit.text = '${s.dailyLimit}';
    _email.text = s.supportEmail;
  }

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref
          .read(aiSettingsRepositoryProvider)
          .save(enabled: _enabled, model: _model.text, dailyLimit: _limit.text, supportEmail: _email.text, apiKey: _key.text);
      if (!mounted) return;
      setState(() {
        _result = r;
        if (r.ok && _key.text.trim().isNotEmpty) {
          _keySet = true;
          _key.clear();
        }
      });
      ScaffoldMessenger.of(context)
        ..hideCurrentSnackBar()
        ..showSnackBar(SnackBar(content: Text(r.ok ? 'Saved.' : r.summary)));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('AI assistant')),
      body: FutureBuilder<AiSettings>(
        future: _loading,
        builder: (context, snap) {
          if (snap.hasError) return Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(snap.error!))));
          if (!snap.hasData) return const Center(child: CircularProgressIndicator());
          _fill(snap.data!);
          return ListView(
            padding: const EdgeInsets.fromLTRB(16, 4, 16, 32),
            children: [
              Text('Customers ask the assistant in Help & support. It answers only on masters, entries, reports and their own '
                  'settings; it is never given your administrator settings.', style: theme.textTheme.bodyMedium),
              const SizedBox(height: 12),
              Card(
                child: SwitchListTile(
                  key: const Key('aiEnabled'),
                  value: _enabled,
                  onChanged: (v) => setState(() => _enabled = v),
                  secondary: const Icon(Icons.auto_awesome),
                  title: const Text('AI assistant for customers'),
                  subtitle: Text(_enabled ? 'On' : 'Off: customers see only the e-mail'),
                ),
              ),
              const SizedBox(height: 16),
              TextField(
                key: const Key('aiKey'),
                controller: _key,
                obscureText: _hide,
                autocorrect: false,
                enableSuggestions: false,
                decoration: InputDecoration(
                  labelText: 'OpenRouter API key',
                  hintText: _keySet ? 'Saved: leave blank to keep it' : 'sk-or-v1-...',
                  helperText: _keySet ? 'An API key is saved' : null,
                  prefixIcon: const Icon(Icons.key_outlined),
                  errorText: _result?.error('apiKey'),
                  suffixIcon: IconButton(icon: Icon(_hide ? Icons.visibility : Icons.visibility_off), onPressed: () => setState(() => _hide = !_hide)),
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('aiModel'),
                controller: _model,
                autocorrect: false,
                decoration: InputDecoration(
                  labelText: 'Model',
                  helperText: 'As OpenRouter names it, e.g. openai/gpt-4o-mini or google/gemini-2.0-flash-001',
                  prefixIcon: const Icon(Icons.memory),
                  errorText: _result?.error('model'),
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('aiLimit'),
                controller: _limit,
                keyboardType: TextInputType.number,
                inputFormatters: [FilteringTextInputFormatter.digitsOnly],
                decoration: InputDecoration(
                  labelText: 'Questions a user may ask a day',
                  helperText: 'Keeps the OpenRouter cost in hand',
                  prefixIcon: const Icon(Icons.speed),
                  errorText: _result?.error('dailyLimit'),
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('supportEmailField'),
                controller: _email,
                keyboardType: TextInputType.emailAddress,
                decoration: InputDecoration(
                  labelText: 'Support e-mail (customers write to it)',
                  prefixIcon: const Icon(Icons.mail_outline),
                  errorText: _result?.error('supportEmail'),
                ),
              ),
              const SizedBox(height: 8),
              Card(
                color: theme.colorScheme.secondaryContainer.withValues(alpha: .5),
                child: const Padding(
                  padding: EdgeInsets.all(14),
                  child: Text('Make a key at openrouter.ai: sign in › Keys › Create Key (set a credit limit on it), add credits, then paste '
                      'the key here. It is kept encrypted on the server and never shown again; the phones never see it.'),
                ),
              ),
              const SizedBox(height: 8),
              FilledButton(key: const Key('saveAi'), onPressed: _busy ? null : _save, child: Text(_busy ? 'Saving...' : 'Save')),
            ],
          );
        },
      ),
    );
  }
}
