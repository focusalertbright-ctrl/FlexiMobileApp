import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/l10n/app_language.dart';

/// Settings › Language: English and every language of the Eighth Schedule; the choice stays on this phone.
class LanguageScreen extends ConsumerWidget {
  const LanguageScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final current = ref.watch(languageProvider);
    final theme = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: Text(context.tr('Language'))),
      body: RadioGroup<String>(
        groupValue: current,
        onChanged: (code) {
          if (code != null) ref.read(languageProvider.notifier).choose(code);
        },
        child: ListView(children: [
          for (final l in appLanguages)
            RadioListTile<String>(
              key: Key('language-${l.code}'),
              value: l.code,
              title: Text(l.native),
              subtitle: Text(l.translated ? l.english : '${l.english} · menus in English for now',
                  style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
            ),
        ]),
      ),
    );
  }
}
