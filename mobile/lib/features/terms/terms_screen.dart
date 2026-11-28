import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../app/brand.dart';
import 'terms.dart';

/// Before anything else on a new phone (or after the terms change): the terms of use and what the app uses on the
/// phone. Nothing opens — not even the login — until the customer accepts; declining closes the app.
class TermsGate extends ConsumerWidget {
  const TermsGate({super.key, required this.child});

  final Widget child;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    ref.watch(termsRecordingProvider);
    return switch (ref.watch(termsProvider)) {
      true => child,
      false => const TermsScreen(),
      null => const Scaffold(body: Center(child: CircularProgressIndicator())),
    };
  }
}

class TermsScreen extends ConsumerStatefulWidget {
  const TermsScreen({super.key});

  @override
  ConsumerState<TermsScreen> createState() => _TermsScreenState();
}

class _TermsScreenState extends ConsumerState<TermsScreen> {
  bool _terms = false, _charges = false, _saving = false;

  Future<void> _accept() async {
    setState(() => _saving = true);
    await ref.read(termsProvider.notifier).accept();
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final heading = theme.textTheme.titleSmall?.copyWith(fontWeight: FontWeight.w700);
    return Scaffold(
      appBar: AppBar(title: const Text('Terms & permissions'), automaticallyImplyLeading: false),
      body: SafeArea(
        child: Column(children: [
          Expanded(
            child: ListView(padding: const EdgeInsets.all(16), children: [
              Text('Welcome to $appName', style: theme.textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w800)),
              const SizedBox(height: 4),
              const Text('Please read and accept these terms before using the app.'),
              const SizedBox(height: 16),
              Text('What the app uses on this phone', style: heading),
              for (final (name, why) in termsPermissions)
                ListTile(contentPadding: EdgeInsets.zero, dense: true, leading: const Icon(Icons.check_circle_outline), title: Text(name), subtitle: Text(why)),
              const Divider(height: 24),
              Text('Terms of use (version $termsVersion)', style: heading),
              for (final (title, text) in termsSections) ...[
                const SizedBox(height: 12),
                Text(title, style: heading),
                const SizedBox(height: 4),
                Text(text),
              ],
            ]),
          ),
          // Capped and scrollable: with large system text the two check-boxes alone can be taller than a small phone.
          Material(
            elevation: 4,
            child: ConstrainedBox(
              constraints: BoxConstraints(maxHeight: MediaQuery.sizeOf(context).height * .55),
              child: SingleChildScrollView(
                padding: const EdgeInsets.fromLTRB(8, 4, 16, 12),
                child: Column(mainAxisSize: MainAxisSize.min, children: [
                  CheckboxListTile(
                    key: const Key('termsAccept'),
                    value: _terms,
                    onChanged: (v) => setState(() => _terms = v ?? false),
                    controlAffinity: ListTileControlAffinity.leading,
                    dense: true,
                    title: const Text('I have read and accept the terms of use and the permissions above.'),
                  ),
                  CheckboxListTile(
                    key: const Key('termsCharges'),
                    value: _charges,
                    onChanged: (v) => setState(() => _charges = v ?? false),
                    controlAffinity: ListTileControlAffinity.leading,
                    dense: true,
                    title: const Text('I agree that cloud usage is charged at the plan prices published in the app, which follow the market price.'),
                  ),
                  const SizedBox(height: 4),
                  // Side by side when they fit; stacked (right-aligned) with large text instead of overflowing.
                  OverflowBar(
                    alignment: MainAxisAlignment.spaceBetween,
                    overflowAlignment: OverflowBarAlignment.end,
                    overflowSpacing: 4,
                    children: [
                      TextButton(key: const Key('termsDecline'), onPressed: _saving ? null : () => SystemNavigator.pop(), child: const Text('Decline and exit')),
                      FilledButton(
                        key: const Key('termsAgree'),
                        onPressed: _terms && _charges && !_saving ? _accept : null,
                        child: const Text('Agree and continue'),
                      ),
                    ],
                  ),
                ]),
              ),
            ),
          ),
        ]),
      ),
    );
  }
}
