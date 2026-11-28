import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:url_launcher/url_launcher.dart';

import '../../app/brand.dart';
import '../../app/theme.dart';
import '../../core/errors/error_message.dart';
import '../auth/application/auth_providers.dart';
import '../company/application/company_providers.dart';
import '../security/rights.dart';
import 'support.dart';

/// More › Help & support: the AI assistant (when the platform administrator has turned it on) and e-mail to support.
class SupportScreen extends ConsumerWidget {
  const SupportScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    final info = ref.watch(supportInfoProvider);
    return Scaffold(
      appBar: AppBar(title: const Text('Help & support')),
      body: switch (info) {
        AsyncError(:final error) => Center(
            child: Padding(
              padding: const EdgeInsets.all(32),
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                Text(errorMessage(error), textAlign: TextAlign.center),
                const SizedBox(height: 16),
                FilledButton(onPressed: () => ref.invalidate(supportInfoProvider), child: const Text('Try again')),
              ]),
            ),
          ),
        AsyncData(:final value) => ListView(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 32),
            children: [
              Text('How can we help?', style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w800)),
              const SizedBox(height: 4),
              Text('Ask about masters, entries, reports or your settings.', style: theme.textTheme.bodyMedium?.copyWith(color: scheme.onSurfaceVariant)),
              const SizedBox(height: 16),
              if (value.aiEnabled)
                Card(
                  key: const Key('supportAi'),
                  color: scheme.primaryContainer,
                  child: InkWell(
                    onTap: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => AssistantScreen(supportEmail: value.email))),
                    child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Row(children: [
                        IconBadge(Icons.auto_awesome, color: scheme.primary, size: 48),
                        const SizedBox(width: 14),
                        Expanded(
                          child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                            Text('Ask the AI assistant', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700, color: scheme.onPrimaryContainer)),
                            const SizedBox(height: 2),
                            Text('Instant answers on how to use $appName, any time.', style: theme.textTheme.bodySmall?.copyWith(color: scheme.onPrimaryContainer)),
                          ]),
                        ),
                        Icon(Icons.chevron_right, color: scheme.onPrimaryContainer),
                      ]),
                    ),
                  ),
                ),
              const SizedBox(height: 8),
              if (value.email.isNotEmpty)
                Card(
                  key: const Key('supportEmail'),
                  child: Column(children: [
                    ListTile(
                      contentPadding: const EdgeInsets.fromLTRB(16, 8, 8, 8),
                      leading: const IconBadge(Icons.mail_outline, size: 44),
                      title: const Text('E-mail support', style: TextStyle(fontWeight: FontWeight.w700)),
                      subtitle: Text(value.email),
                      trailing: IconButton(
                        tooltip: 'Copy e-mail',
                        icon: const Icon(Icons.copy, size: 20),
                        onPressed: () {
                          Clipboard.setData(ClipboardData(text: value.email));
                          ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('E-mail copied')));
                        },
                      ),
                    ),
                    Padding(
                      padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
                      child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                        Text('Tell us what you were doing and what happened; a screenshot helps.', style: theme.textTheme.bodySmall),
                        const SizedBox(height: 12),
                        FilledButton.tonalIcon(
                          key: const Key('writeEmail'),
                          onPressed: () => _write(context, ref, value.email),
                          icon: const Icon(Icons.send_outlined),
                          label: const Text('Write an e-mail'),
                        ),
                      ]),
                    ),
                  ]),
                ),
            ],
          ),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }

  Future<void> _write(BuildContext context, WidgetRef ref, String email) async {
    final access = accessOf(ref);
    final user = access.userName ?? ref.read(authRepositoryProvider).currentUser?.email ?? '';
    final uri = supportMail(email, company: ref.read(activeCompanyProvider).name, user: user);
    final ok = await launchUrl(uri, mode: LaunchMode.externalApplication).catchError((_) => false);
    if (!ok && context.mounted) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('No e-mail app found. Write to $email from any e-mail app.')));
    }
  }
}

/// The AI assistant: a conversation about using the app.
class AssistantScreen extends ConsumerStatefulWidget {
  const AssistantScreen({super.key, required this.supportEmail});

  final String supportEmail;

  @override
  ConsumerState<AssistantScreen> createState() => _AssistantScreenState();
}

const assistantSuggestions = [
  'How do I make a Sales Invoice?',
  'How do I add a new product with GST?',
  'How do I give a discount in POS?',
  'Where can I see what a customer owes?',
  'How do I record money received from a customer?',
  'Why does it ask about negative stock?',
];

class _AssistantScreenState extends ConsumerState<AssistantScreen> {
  final _messages = <ChatMessage>[];
  final _input = TextEditingController();
  final _scroll = ScrollController();
  bool _busy = false;

  @override
  void dispose() {
    _input.dispose();
    _scroll.dispose();
    super.dispose();
  }

  void _toEnd() => WidgetsBinding.instance.addPostFrameCallback((_) {
        if (_scroll.hasClients) _scroll.animateTo(_scroll.position.maxScrollExtent, duration: const Duration(milliseconds: 250), curve: Curves.easeOut);
      });

  Future<void> _send([String? text]) async {
    final q = (text ?? _input.text).trim();
    if (q.isEmpty || _busy) return;
    _input.clear();
    setState(() {
      _messages.add(ChatMessage(true, q));
      _busy = true;
    });
    _toEnd();
    try {
      final r = await ref.read(supportRepositoryProvider).ask(List.of(_messages));
      if (!mounted) return;
      setState(() => _messages.add(r.ok ? ChatMessage(false, r.answer!) : ChatMessage(false, r.message!, failed: true)));
    } catch (e) {
      if (mounted) setState(() => _messages.add(ChatMessage(false, errorMessage(e), failed: true)));
    } finally {
      if (mounted) setState(() => _busy = false);
      _toEnd();
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final scheme = theme.colorScheme;
    return Scaffold(
      appBar: AppBar(
        title: const Text('AI assistant'),
        actions: [
          if (_messages.isNotEmpty)
            IconButton(tooltip: 'New conversation', icon: const Icon(Icons.refresh), onPressed: _busy ? null : () => setState(_messages.clear)),
        ],
      ),
      body: Column(children: [
        Expanded(
          child: ListView(
            controller: _scroll,
            padding: const EdgeInsets.fromLTRB(12, 8, 12, 8),
            children: [
              if (_messages.isEmpty) ...[
                const SizedBox(height: 16),
                Center(child: IconBadge(Icons.auto_awesome, color: scheme.primary, size: 56)),
                const SizedBox(height: 12),
                Text('Ask me about $appName', textAlign: TextAlign.center, style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
                const SizedBox(height: 4),
                Text('Masters, entries, reports and your own settings.', textAlign: TextAlign.center, style: theme.textTheme.bodySmall),
                const SizedBox(height: 16),
                Wrap(spacing: 8, runSpacing: 8, alignment: WrapAlignment.center, children: [
                  for (final s in assistantSuggestions) ActionChip(label: Text(s), onPressed: () => _send(s)),
                ]),
              ],
              for (final (i, m) in _messages.indexed) _Bubble(m, key: Key('message-$i')),
              if (_busy)
                const Padding(
                  key: Key('thinking'),
                  padding: EdgeInsets.all(12),
                  child: Row(children: [SizedBox.square(dimension: 18, child: CircularProgressIndicator(strokeWidth: 2)), SizedBox(width: 10), Text('Thinking...')]),
                ),
            ],
          ),
        ),
        Padding(
          padding: const EdgeInsets.symmetric(horizontal: 16),
          child: Text('AI answers can be wrong; check before you act. For anything else, e-mail ${widget.supportEmail}.',
              textAlign: TextAlign.center, style: theme.textTheme.labelSmall?.copyWith(color: scheme.onSurfaceVariant)),
        ),
        SafeArea(
          top: false,
          child: Padding(
            padding: const EdgeInsets.fromLTRB(12, 6, 8, 8),
            child: Row(children: [
              Expanded(
                child: TextField(
                  key: const Key('askInput'),
                  controller: _input,
                  minLines: 1,
                  maxLines: 4,
                  maxLength: 1000,
                  textCapitalization: TextCapitalization.sentences,
                  decoration: const InputDecoration(hintText: 'Type your question', counterText: ''),
                  onSubmitted: (_) => _send(),
                ),
              ),
              const SizedBox(width: 6),
              IconButton.filled(key: const Key('askSend'), tooltip: 'Send', onPressed: _busy ? null : _send, icon: const Icon(Icons.send)),
            ]),
          ),
        ),
      ]),
    );
  }
}

class _Bubble extends StatelessWidget {
  const _Bubble(this.m, {super.key});

  final ChatMessage m;

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    final (bg, fg) = m.fromUser
        ? (scheme.primary, scheme.onPrimary)
        : m.failed
            ? (scheme.errorContainer, scheme.onErrorContainer)
            : (scheme.surfaceContainerHigh, scheme.onSurface);
    return Align(
      alignment: m.fromUser ? Alignment.centerRight : Alignment.centerLeft,
      child: ConstrainedBox(
        constraints: BoxConstraints(maxWidth: MediaQuery.sizeOf(context).width * .82),
        child: Container(
          margin: const EdgeInsets.symmetric(vertical: 4),
          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
          decoration: BoxDecoration(
            color: bg,
            borderRadius: BorderRadius.only(
              topLeft: const Radius.circular(18),
              topRight: const Radius.circular(18),
              bottomLeft: Radius.circular(m.fromUser ? 18 : 4),
              bottomRight: Radius.circular(m.fromUser ? 4 : 18),
            ),
          ),
          child: SelectableText(m.text.replaceAll('**', ''), style: TextStyle(color: fg, height: 1.35)),
        ),
      ),
    );
  }
}
