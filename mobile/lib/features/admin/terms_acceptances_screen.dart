import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/supabase_providers.dart';

// Administrator › Accepted terms (supabase/migrations/20270107000100_admin_terms_acceptances.sql): every user who
// accepted the terms of use on the first-launch screen, the newest first.

class TermsAcceptance {
  const TermsAcceptance({required this.email, required this.company, required this.version, required this.platform, required this.appVersion, required this.acceptedAt});

  factory TermsAcceptance.fromJson(Map<String, dynamic> j) => TermsAcceptance(
        email: '${j['email'] ?? ''}',
        company: '${j['company'] ?? ''}',
        version: '${j['version'] ?? ''}',
        platform: '${j['platform'] ?? ''}',
        appVersion: '${j['appVersion'] ?? ''}',
        acceptedAt: DateTime.parse('${j['acceptedAt']}').toLocal(),
      );

  final String email, company, version, platform, appVersion;
  final DateTime acceptedAt;
}

class TermsAcceptancesRepository {
  TermsAcceptancesRepository(this._client);

  final SupabaseClient _client;

  Future<List<TermsAcceptance>> load() async => [
        for (final r in await _client.rpc<dynamic>('admin_terms_acceptances') as List) TermsAcceptance.fromJson(Map<String, dynamic>.from(r as Map)),
      ];
}

final termsAcceptancesRepositoryProvider = Provider<TermsAcceptancesRepository>((ref) => TermsAcceptancesRepository(ref.watch(supabaseClientProvider)));

final termsAcceptancesProvider = FutureProvider.autoDispose<List<TermsAcceptance>>((ref) => ref.watch(termsAcceptancesRepositoryProvider).load());

final _when = DateFormat('dd/MM/yyyy hh:mm a');

class TermsAcceptancesScreen extends ConsumerWidget {
  const TermsAcceptancesScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final rows = ref.watch(termsAcceptancesProvider);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Accepted terms'),
        actions: [IconButton(tooltip: 'Refresh', icon: const Icon(Icons.refresh), onPressed: () => ref.invalidate(termsAcceptancesProvider))],
      ),
      body: switch (rows) {
        AsyncData(:final value) when value.isEmpty => const Center(child: Text('No one has accepted the terms yet.')),
        AsyncData(:final value) => RefreshIndicator(
            onRefresh: () => ref.refresh(termsAcceptancesProvider.future),
            child: ListView.separated(
              itemCount: value.length + 1,
              separatorBuilder: (_, _) => const Divider(height: 1),
              itemBuilder: (context, i) {
                if (i == 0) {
                  return Padding(
                    padding: const EdgeInsets.fromLTRB(16, 12, 16, 8),
                    child: Text('${value.length} acceptance${value.length == 1 ? '' : 's'}', style: Theme.of(context).textTheme.labelLarge),
                  );
                }
                final a = value[i - 1];
                return ListTile(
                  leading: const Icon(Icons.verified_user_outlined),
                  title: Text(a.email.isEmpty ? '(no e-mail)' : a.email),
                  subtitle: Text([
                    if (a.company.isNotEmpty) a.company,
                    'Terms ${a.version} · ${a.platform} · app ${a.appVersion}',
                  ].join('\n')),
                  trailing: Text(_when.format(a.acceptedAt), textAlign: TextAlign.end, style: Theme.of(context).textTheme.bodySmall),
                  isThreeLine: a.company.isNotEmpty,
                );
              },
            ),
          ),
        AsyncError(:final error) => Center(
            child: Padding(
              padding: const EdgeInsets.all(32),
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                Text(errorMessage(error), textAlign: TextAlign.center),
                const SizedBox(height: 16),
                FilledButton(onPressed: () => ref.invalidate(termsAcceptancesProvider), child: const Text('Try again')),
              ]),
            ),
          ),
        _ => const Center(child: CircularProgressIndicator()),
      },
    );
  }
}
