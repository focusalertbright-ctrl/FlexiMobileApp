import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';

// Administrator › E-mail alerts (supabase/migrations/20261214000100_admin_mail.sql, functions/admin-mail): a mail to
// the platform administrator when a company signs up or sends a plan payment, sent through their Gmail.

class MailSettings {
  const MailSettings({this.to = '', this.from = '', this.host = 'smtp.gmail.com', this.port = '465', this.onSignup = true, this.onPayment = true, this.passwordSet = false});

  factory MailSettings.fromJson(Map<String, dynamic> j) => MailSettings(
        to: '${j['to'] ?? ''}',
        from: '${j['from'] ?? ''}',
        host: '${j['host'] ?? ''}',
        port: '${j['port'] ?? ''}',
        onSignup: j['onSignup'] != false,
        onPayment: j['onPayment'] != false,
        passwordSet: j['passwordSet'] == true,
      );

  final String to, from, host, port;
  final bool onSignup, onPayment;

  /// An app password is saved (it is never sent back to the app).
  final bool passwordSet;
}

class MailSettingsRepository {
  MailSettingsRepository(this._client);

  final SupabaseClient _client;

  Future<MailSettings> load() async => MailSettings.fromJson(Map<String, dynamic>.from(await _client.rpc<dynamic>('admin_mail_settings') as Map));

  /// [password] blank keeps the saved one.
  Future<RpcResult> save(MailSettings s, String password) async => RpcResult.fromJson(await _client.rpc<dynamic>('admin_save_mail_settings', params: {
        'p_input': {'to': s.to, 'from': s.from, 'host': s.host, 'port': s.port, 'onSignup': s.onSignup, 'onPayment': s.onPayment, 'password': password},
      }));

  Future<RpcResult> sendTest() async {
    try {
      return RpcResult.fromJson((await _client.functions.invoke('admin-mail', body: {'action': 'test'})).data);
    } on FunctionException catch (e) {
      final d = e.details;
      return d is Map ? RpcResult.fromJson(d) : RpcResult(ok: false, message: 'The mail service did not answer (${e.status}).');
    }
  }
}

final mailSettingsRepositoryProvider = Provider<MailSettingsRepository>((ref) => MailSettingsRepository(ref.watch(supabaseClientProvider)));

class MailSettingsScreen extends ConsumerStatefulWidget {
  const MailSettingsScreen({super.key});

  @override
  ConsumerState<MailSettingsScreen> createState() => _MailSettingsScreenState();
}

class _MailSettingsScreenState extends ConsumerState<MailSettingsScreen> {
  late final Future<MailSettings> _loading = ref.read(mailSettingsRepositoryProvider).load();
  final _to = TextEditingController(), _from = TextEditingController(), _password = TextEditingController();
  final _host = TextEditingController(), _port = TextEditingController();
  bool _onSignup = true, _onPayment = true, _passwordSet = false, _loaded = false, _busy = false, _hide = true;
  RpcResult? _result;

  @override
  void dispose() {
    for (final c in [_to, _from, _password, _host, _port]) {
      c.dispose();
    }
    super.dispose();
  }

  void _fill(MailSettings s) {
    if (_loaded) return;
    _loaded = true;
    _to.text = s.to;
    _from.text = s.from;
    _host.text = s.host;
    _port.text = s.port;
    _onSignup = s.onSignup;
    _onPayment = s.onPayment;
    _passwordSet = s.passwordSet;
  }

  void _snack(String text) => ScaffoldMessenger.of(context)
    ..hideCurrentSnackBar()
    ..showSnackBar(SnackBar(content: Text(text)));

  Future<bool> _save({bool quiet = false}) async {
    if (_busy) return false; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(mailSettingsRepositoryProvider).save(
            MailSettings(to: _to.text, from: _from.text, host: _host.text, port: _port.text, onSignup: _onSignup, onPayment: _onPayment),
            _password.text,
          );
      if (!mounted) return false;
      setState(() {
        _result = r;
        if (r.ok && _password.text.trim().isNotEmpty) {
          _passwordSet = true;
          _password.clear();
        }
      });
      if (!quiet || !r.ok) _snack(r.ok ? 'Saved.' : r.summary);
      return r.ok;
    } catch (e) {
      if (mounted) _snack(errorMessage(e));
      return false;
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _test() async {
    if (_busy) return; // a second tap while it runs
    if (!await _save(quiet: true) || !mounted) return;
    setState(() => _busy = true);
    try {
      final r = await ref.read(mailSettingsRepositoryProvider).sendTest();
      if (mounted) _snack(r.ok ? 'Test e-mail sent to ${_to.text.trim()}. Check the inbox (and Spam).' : r.summary);
    } catch (e) {
      if (mounted) _snack(errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('E-mail alerts')),
      body: FutureBuilder<MailSettings>(
        future: _loading,
        builder: (context, snap) {
          if (snap.hasError) return Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(snap.error!))));
          if (!snap.hasData) return const Center(child: CircularProgressIndicator());
          _fill(snap.data!);
          return ListView(
            padding: const EdgeInsets.fromLTRB(16, 4, 16, 32),
            children: [
              Text('Get a mail when a company signs up and when a company sends a plan payment, with all its details.', style: theme.textTheme.bodyMedium),
              const SizedBox(height: 16),
              Card(
                child: Column(children: [
                  SwitchListTile(
                    key: const Key('mailOnSignup'),
                    value: _onSignup,
                    onChanged: (v) => setState(() => _onSignup = v),
                    secondary: const Icon(Icons.domain_add_outlined),
                    title: const Text('A company signs up'),
                  ),
                  const Divider(indent: 72),
                  SwitchListTile(
                    key: const Key('mailOnPayment'),
                    value: _onPayment,
                    onChanged: (v) => setState(() => _onPayment = v),
                    secondary: const Icon(Icons.currency_rupee),
                    title: const Text('A company sends a payment'),
                  ),
                ]),
              ),
              const SizedBox(height: 16),
              TextField(
                key: const Key('mailTo'),
                controller: _to,
                keyboardType: TextInputType.emailAddress,
                decoration: InputDecoration(labelText: 'Send alerts to', prefixIcon: const Icon(Icons.inbox_outlined), errorText: _result?.error('to')),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('mailFrom'),
                controller: _from,
                keyboardType: TextInputType.emailAddress,
                decoration: InputDecoration(
                    labelText: 'Gmail address that sends them', prefixIcon: const Icon(Icons.outgoing_mail), errorText: _result?.error('from')),
              ),
              const SizedBox(height: 12),
              TextField(
                key: const Key('mailPassword'),
                controller: _password,
                obscureText: _hide,
                autocorrect: false,
                decoration: InputDecoration(
                  labelText: 'Gmail app password',
                  hintText: _passwordSet ? 'Saved: leave blank to keep it' : '16 letters, e.g. abcd efgh ijkl mnop',
                  helperText: _passwordSet ? 'An app password is saved' : null,
                  prefixIcon: const Icon(Icons.key_outlined),
                  errorText: _result?.error('password'),
                  suffixIcon: IconButton(icon: Icon(_hide ? Icons.visibility : Icons.visibility_off), onPressed: () => setState(() => _hide = !_hide)),
                ),
              ),
              const SizedBox(height: 8),
              Card(
                color: theme.colorScheme.secondaryContainer.withValues(alpha: .5),
                child: const Padding(
                  padding: EdgeInsets.all(14),
                  child: Text('The app password is not your Gmail password. Make one in your Google Account: Security › 2-Step Verification '
                      '(turn it on) › App passwords › name it "Flexi-Billing Lite" › Create, then copy the 16 letters here. '
                      'It is kept encrypted on the server and never shown again.'),
                ),
              ),
              ExpansionTile(
                tilePadding: EdgeInsets.zero,
                title: const Text('Mail server'),
                subtitle: Text('${_host.text}:${_port.text}'),
                children: [
                  TextField(controller: _host, decoration: InputDecoration(labelText: 'SMTP server', errorText: _result?.error('host'))),
                  const SizedBox(height: 12),
                  TextField(
                      controller: _port, keyboardType: TextInputType.number, decoration: InputDecoration(labelText: 'Port (SSL)', errorText: _result?.error('port'))),
                  const SizedBox(height: 12),
                ],
              ),
              const SizedBox(height: 8),
              FilledButton(key: const Key('saveMail'), onPressed: _busy ? null : _save, child: const Text('Save')),
              const SizedBox(height: 8),
              OutlinedButton.icon(
                key: const Key('testMail'),
                onPressed: _busy ? null : _test,
                icon: const Icon(Icons.send_outlined),
                label: const Text('Save and send a test e-mail'),
              ),
            ],
          );
        },
      ),
    );
  }
}
