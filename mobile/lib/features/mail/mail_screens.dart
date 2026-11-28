import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import '../../core/format.dart';
import '../../core/widgets/single_flight.dart';
import '../transactions/domain/voucher_types.dart';
import 'voucher_mail.dart';

/// More › Company › E-mail settings: per voucher type, whether mails go to the party, the Gmail account they are sent
/// from, whether to ask "Do you want to send a mail to the customer?" after saving, and the subject and message.
class MailSettingsListScreen extends ConsumerWidget {
  const MailSettingsListScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final settings = ref.watch(voucherMailSettingsProvider);
    final muted = Theme.of(context).textTheme.bodySmall?.copyWith(color: Theme.of(context).colorScheme.onSurfaceVariant);
    return Scaffold(
      appBar: AppBar(title: const Text('E-mail settings')),
      body: settings.when(
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (e, _) => Center(child: Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(e)))),
        data: (map) => ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Text('Each voucher type has its own settings. The mail goes from your Gmail with the voucher\'s PDF attached; '
                'a mail sent is marked on the voucher, one not sent is kept in More › Mails not sent.', style: muted),
            const SizedBox(height: 12),
            Card(
              child: Column(children: [
                for (final t in mailVoucherTypes)
                  for (final s in [map[t.index] ?? VoucherMailSetting(type: t.index)])
                    ListTile(
                      key: Key('mailType-${t.index}'),
                      leading: Icon(s.ready ? Icons.mark_email_read_outlined : Icons.mail_outline,
                          color: s.ready ? Colors.green.shade700 : Theme.of(context).colorScheme.onSurfaceVariant),
                      title: Text(t.title),
                      subtitle: Text(!s.active
                          ? 'Off'
                          : !s.ready
                              ? 'On · app password missing'
                              : '${s.ask ? 'Asks after saving' : 'Sends after saving'} · ${s.from}'),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () async {
                        final saved = await Navigator.of(context).push<bool>(
                            MaterialPageRoute(builder: (_) => MailSettingScreen(type: t, setting: s)));
                        if (saved == true) ref.invalidate(voucherMailSettingsProvider);
                      },
                    ),
              ]),
            ),
          ],
        ),
      ),
    );
  }
}

class MailSettingScreen extends ConsumerStatefulWidget {
  const MailSettingScreen({super.key, required this.type, required this.setting});

  final VoucherType type;
  final VoucherMailSetting setting;

  @override
  ConsumerState<MailSettingScreen> createState() => _MailSettingScreenState();
}

class _MailSettingScreenState extends ConsumerState<MailSettingScreen> with SingleFlight {
  late bool _active = widget.setting.active, _ask = widget.setting.ask;
  late final _from = TextEditingController(text: widget.setting.from);
  final _password = TextEditingController();
  late final _subject = TextEditingController(text: widget.setting.subject.isEmpty ? defaultMailSubject : widget.setting.subject);
  late final _body = TextEditingController(text: widget.setting.body.isEmpty ? defaultMailBody : widget.setting.body);
  late bool _hasPassword = widget.setting.hasPassword;
  Map<String, String> _errors = const {};
  bool _busy = false, _showPassword = false;

  VoucherMailSetting get _current => VoucherMailSetting(
      type: widget.type.index, from: _from.text.trim(), active: _active, ask: _ask, subject: _subject.text, body: _body.text);

  Future<bool> _store() async {
    final r = await ref.read(voucherMailRepositoryProvider).save(_current, _password.text);
    if (!mounted) return false;
    setState(() => _errors = r.errors);
    if (!r.ok) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
      return false;
    }
    if (_password.text.trim().isNotEmpty) _hasPassword = true;
    return true;
  }

  Future<void> _save() => singleFlight('_save', () async {
        setState(() => _busy = true);
        try {
          if (await _store() && mounted) {
            ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('${widget.type.title} e-mail settings saved')));
            Navigator.of(context).pop(true);
          }
        } catch (e) {
          if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
        } finally {
          if (mounted) setState(() => _busy = false);
        }
      });

  /// Saves first, then a test mail to the Gmail address itself.
  Future<void> _test() => singleFlight('_test', () async {
        setState(() => _busy = true);
        final messenger = ScaffoldMessenger.of(context);
        try {
          if (!await _store()) return;
          ref.invalidate(voucherMailSettingsProvider);
          messenger.showSnackBar(const SnackBar(content: Text('Sending a test mail…'), duration: Duration(seconds: 20)));
          final (ok, message) = await ref.read(voucherMailRepositoryProvider).test(widget.type.index);
          messenger.showSnackBar(SnackBar(content: Text(ok ? 'Test mail sent to ${_from.text.trim()}' : message), duration: const Duration(seconds: 6)));
        } catch (e) {
          messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
        } finally {
          if (mounted) setState(() => _busy = false);
        }
      });

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final muted = theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant);
    final party = widget.type.partyLabel.toLowerCase();
    InputDecoration field(String label, String key, {String? hint, String? helper, Widget? suffix}) => InputDecoration(
        labelText: label, hintText: hint, helperText: helper, helperMaxLines: 3, border: const OutlineInputBorder(), errorText: _errors[key], suffixIcon: suffix);
    return Scaffold(
      appBar: AppBar(title: Text('${widget.type.title} e-mail')),
      body: ListView(
        padding: const EdgeInsets.fromLTRB(16, 8, 16, 96),
        children: [
          SwitchListTile(
            key: const Key('mailActive'),
            contentPadding: EdgeInsets.zero,
            title: Text('Send ${widget.type.title} by e-mail'),
            subtitle: Text('To the $party\'s e-mail, with the PDF attached'),
            value: _active,
            onChanged: _busy ? null : (v) => setState(() => _active = v),
          ),
          SwitchListTile(
            key: const Key('mailAsk'),
            contentPadding: EdgeInsets.zero,
            title: const Text('Ask before sending'),
            subtitle: Text(_ask
                ? 'After saving: "Do you want to send a mail to the $party?" No keeps it in Mails not sent.'
                : 'Sent as soon as it is saved (asked only when the $party has no e-mail)'),
            value: _ask,
            onChanged: _busy || !_active ? null : (v) => setState(() => _ask = v),
          ),
          const SizedBox(height: 12),
          TextField(
            key: const Key('mailFrom'),
            controller: _from,
            enabled: !_busy,
            keyboardType: TextInputType.emailAddress,
            decoration: field('Gmail address (sent from)', 'from', hint: 'yourshop@gmail.com'),
          ),
          const SizedBox(height: 12),
          TextField(
            key: const Key('mailPassword'),
            controller: _password,
            enabled: !_busy,
            obscureText: !_showPassword,
            autocorrect: false,
            enableSuggestions: false,
            decoration: field('Gmail app password', 'password',
                hint: _hasPassword ? 'Saved: leave blank to keep it' : '16 letters',
                helper: 'Not your Gmail password: Google Account › Security › 2-Step Verification › App passwords.',
                suffix: IconButton(
                    icon: Icon(_showPassword ? Icons.visibility_off : Icons.visibility),
                    onPressed: () => setState(() => _showPassword = !_showPassword))),
          ),
          const SizedBox(height: 12),
          TextField(key: const Key('mailSubject'), controller: _subject, enabled: !_busy, decoration: field('Subject', 'subject')),
          const SizedBox(height: 12),
          TextField(
              key: const Key('mailBody'), controller: _body, enabled: !_busy, minLines: 4, maxLines: 10, decoration: field('Message', 'body')),
          const SizedBox(height: 6),
          Text('These words are filled in: {type} {number} {date} {amount} {customer} {company}', style: muted),
          const SizedBox(height: 16),
          OutlinedButton.icon(
            key: const Key('mailTest'),
            onPressed: _busy ? null : _test,
            icon: const Icon(Icons.outgoing_mail),
            label: const Text('Save and send a test mail to myself'),
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        key: const Key('mailSave'),
        onPressed: _busy ? null : _save,
        icon: _busy ? const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.save),
        label: const Text('Save'),
      ),
    );
  }
}

/// More › Mails not sent: vouchers whose mail was not sent (No after saving, no address, or it failed). Send or drop.
class OpenMailsScreen extends ConsumerStatefulWidget {
  const OpenMailsScreen({super.key});

  @override
  ConsumerState<OpenMailsScreen> createState() => _OpenMailsScreenState();
}

class _OpenMailsScreenState extends ConsumerState<OpenMailsScreen> with SingleFlight {
  Future<void> _send(OpenMail m) => singleFlight('_send', () async {
        final type = m.voucherType;
        if (type == null) return;
        await mailVoucher(context, ref, type, m.voucherId, m.number, initial: m.to);
        ref.invalidate(openMailsProvider);
      });

  Future<void> _dismiss(OpenMail m) async {
    try {
      await ref.read(voucherMailRepositoryProvider).dismiss(m.id);
      ref.invalidate(openMailsProvider);
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  @override
  Widget build(BuildContext context) {
    final mails = ref.watch(openMailsProvider);
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Mails not sent')),
      body: RefreshIndicator(
        onRefresh: () => ref.refresh(openMailsProvider.future),
        child: mails.when(
          loading: () => const Center(child: CircularProgressIndicator()),
          error: (e, _) => ListView(children: [Padding(padding: const EdgeInsets.all(24), child: Text(errorMessage(e)))]),
          data: (list) => list.isEmpty
              ? ListView(children: const [
                  Padding(padding: EdgeInsets.all(32), child: Center(child: Text('Every mail has been sent.', textAlign: TextAlign.center))),
                ])
              : ListView.separated(
                  padding: const EdgeInsets.only(bottom: 24),
                  itemCount: list.length,
                  separatorBuilder: (_, _) => const Divider(height: 1),
                  itemBuilder: (context, i) {
                    final m = list[i];
                    return ListTile(
                      key: Key('openMail-${m.id}'),
                      leading: Icon(m.failed ? Icons.error_outline : Icons.schedule_send_outlined,
                          color: m.failed ? theme.colorScheme.error : Colors.orange.shade700),
                      title: Text('${m.voucherType?.title ?? 'Voucher'} ${m.number}'),
                      subtitle: Text([
                        if (m.party.isNotEmpty) m.party,
                        '${day(m.date)} · ${money(m.net)}',
                        m.to.isEmpty ? 'No e-mail address' : m.to,
                        if (m.failed && m.error.isNotEmpty) m.error,
                      ].join('\n')),
                      isThreeLine: true,
                      trailing: Row(mainAxisSize: MainAxisSize.min, children: [
                        IconButton(tooltip: 'Send', icon: const Icon(Icons.send), onPressed: () => _send(m)),
                        IconButton(tooltip: 'Remove from the list', icon: const Icon(Icons.close), onPressed: () => _dismiss(m)),
                      ]),
                      onTap: () => _send(m),
                    );
                  },
                ),
        ),
      ),
    );
  }
}
