import 'dart:convert';

import 'package:archive/archive.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:share_plus/share_plus.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../../core/widgets/single_flight.dart';
import '../company/application/company_providers.dart';

/// Space used on Supabase (supabase/migrations/20270129000100_admin_storage_backup.sql).
class StorageUsage {
  const StorageUsage({
    required this.dbBytes,
    required this.dbLimitBytes,
    required this.fileBytes,
    required this.fileLimitBytes,
    required this.fileCount,
    required this.companies,
    required this.tables,
    required this.checkedAt,
  });

  factory StorageUsage.fromJson(Map<String, dynamic> j) => StorageUsage(
        dbBytes: (j['dbBytes'] as num).toInt(),
        dbLimitBytes: (j['dbLimitBytes'] as num).toInt(),
        fileBytes: (j['fileBytes'] as num).toInt(),
        fileLimitBytes: (j['fileLimitBytes'] as num).toInt(),
        fileCount: (j['fileCount'] as num).toInt(),
        companies: (j['companies'] as num).toInt(),
        tables: [
          for (final t in (j['tables'] as List? ?? const []))
            (name: '${(t as Map)['name']}', bytes: (t['bytes'] as num).toInt(), rows: (t['rows'] as num).toInt()),
        ],
        checkedAt: DateTime.parse('${j['checkedAt']}').toLocal(),
      );

  final int dbBytes, dbLimitBytes, fileBytes, fileLimitBytes, fileCount, companies;
  final List<({String name, int bytes, int rows})> tables;
  final DateTime checkedAt;
}

typedef CompanySize = ({String id, String name, int bytes, int fileBytes, int vouchers});

class StorageBackupRepository {
  StorageBackupRepository(this._client);

  final SupabaseClient _client;

  Future<StorageUsage> usage() async =>
      StorageUsage.fromJson(Map<String, dynamic>.from(await _client.rpc<dynamic>('admin_storage_usage') as Map));

  Future<List<CompanySize>> companySizes() async => [
        for (final r in await _client.rpc<dynamic>('admin_company_sizes') as List)
          (
            id: '${(r as Map)['id']}',
            name: '${r['name'] ?? ''}',
            bytes: (r['bytes'] as num).toInt(),
            fileBytes: (r['fileBytes'] as num).toInt(),
            vouchers: (r['vouchers'] as num).toInt(),
          ),
      ];

  Future<RpcResult> setLimits(int dbMb, int fileMb) async =>
      RpcResult.fromJson(await _client.rpc<dynamic>('admin_set_storage_limits', params: {'p_db_mb': dbMb, 'p_file_mb': fileMb}));

  /// Every table of the backup with its row count; [companyId] null = every company.
  Future<List<({String schema, String table, int rows})>> backupTables(String? companyId) async => [
        for (final r in await _client.rpc<dynamic>('admin_backup_tables', params: {'p_company_id': companyId}) as List)
          (schema: '${(r as Map)['schema']}', table: '${r['table']}', rows: (r['rows'] as num).toInt()),
      ];

  Future<List<dynamic>> backupRows(String schema, String table, String? companyId, int offset, int limit) async =>
      await _client.rpc<dynamic>('admin_backup_rows', params: {
        'p_schema': schema,
        'p_table': table,
        'p_company_id': companyId,
        'p_offset': offset,
        'p_limit': limit,
      }) as List;
}

final storageBackupRepositoryProvider = Provider((ref) => StorageBackupRepository(ref.watch(supabaseClientProvider)));
final storageUsageProvider = FutureProvider.autoDispose((ref) => ref.watch(storageBackupRepositoryProvider).usage());

String formatBytes(int b) {
  if (b < 1024) return '$b B';
  if (b < 1048576) return '${(b / 1024).toStringAsFixed(1)} KB';
  if (b < 1073741824) return '${(b / 1048576).toStringAsFixed(1)} MB';
  return '${(b / 1073741824).toStringAsFixed(2)} GB';
}

Uint8List _zip(Map<String, String> files) {
  final archive = Archive();
  for (final e in files.entries) {
    archive.add(ArchiveFile.string(e.key, e.value));
  }
  return Uint8List.fromList(ZipEncoder().encodeBytes(archive));
}

/// Storage & backup (bhav2selva@gmail.com only; the server refuses everyone else): the database and file space used
/// against the Supabase plan's limits, the biggest tables and companies, and a backup (.zip of JSON, one file a table)
/// of every company or the one being worked in, handed to the share sheet (Drive, Files, Gmail, ...).
class StorageBackupScreen extends ConsumerStatefulWidget {
  const StorageBackupScreen({super.key});

  @override
  ConsumerState<StorageBackupScreen> createState() => _StorageBackupScreenState();
}

class _StorageBackupScreenState extends ConsumerState<StorageBackupScreen> with SingleFlight {
  List<CompanySize>? _sizes;
  bool _sizesLoading = false;
  String? _progress;

  void _snack(String text) {
    if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(text)));
  }

  Future<void> _loadSizes() => singleFlight('_sizes', () async {
        setState(() => _sizesLoading = true);
        try {
          final s = await ref.read(storageBackupRepositoryProvider).companySizes();
          if (mounted) setState(() => _sizes = s);
        } catch (e) {
          _snack(errorMessage(e));
        } finally {
          if (mounted) setState(() => _sizesLoading = false);
        }
      });

  Future<void> _editLimits(StorageUsage u) => singleFlight('_limits', () async {
        final db = TextEditingController(text: '${u.dbLimitBytes ~/ 1048576}');
        final files = TextEditingController(text: '${u.fileLimitBytes ~/ 1048576}');
        final ok = await showDialog<bool>(
          context: context,
          builder: (context) => AlertDialog(
            title: const Text('Plan limits'),
            content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
              const Text('Supabase Free: 500 MB database, 1024 MB files.\nPro: 8192 MB database, 102400 MB files.'),
              const SizedBox(height: 12),
              TextField(
                  key: const Key('dbLimit'),
                  controller: db,
                  keyboardType: TextInputType.number,
                  decoration: const InputDecoration(labelText: 'Database limit (MB)', border: OutlineInputBorder(), isDense: true)),
              const SizedBox(height: 12),
              TextField(
                  key: const Key('fileLimit'),
                  controller: files,
                  keyboardType: TextInputType.number,
                  decoration: const InputDecoration(labelText: 'File storage limit (MB)', border: OutlineInputBorder(), isDense: true)),
            ]),
            actions: [
              TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Cancel')),
              FilledButton(onPressed: () => Navigator.pop(context, true), child: const Text('Save')),
            ],
          ),
        );
        if (ok != true) return;
        try {
          final r = await ref.read(storageBackupRepositoryProvider).setLimits(int.tryParse(db.text.trim()) ?? 0, int.tryParse(files.text.trim()) ?? 0);
          if (!r.ok) return _snack(r.summary);
          ref.invalidate(storageUsageProvider);
        } catch (e) {
          _snack(errorMessage(e));
        }
      });

  /// Reads every table page by page, zips one JSON file a table with a manifest, and shares the .zip.
  Future<void> _backup({required bool allCompanies}) => singleFlight('_backup', () async {
        final company = ref.read(activeCompanyProvider);
        final companyId = allCompanies ? null : company.companyId;
        final repo = ref.read(storageBackupRepositoryProvider);
        setState(() => _progress = 'Listing tables…');
        try {
          final tables = await repo.backupTables(companyId);
          final total = tables.fold<int>(0, (a, t) => a + t.rows);
          final files = <String, String>{};
          var done = 0;
          const page = 2000;
          for (final t in tables) {
            final rows = <dynamic>[];
            while (rows.length < t.rows) {
              final got = await repo.backupRows(t.schema, t.table, companyId, rows.length, page);
              if (got.isEmpty) break;
              rows.addAll(got);
              done += got.length;
              if (mounted) setState(() => _progress = 'Reading ${t.table}… $done of $total rows');
              if (got.length < page) break;
            }
            files['${t.schema}/${t.table}.json'] = jsonEncode(rows);
          }
          final now = DateTime.now();
          files['manifest.json'] = const JsonEncoder.withIndent('  ').convert({
            'app': 'Manishee',
            'takenAt': now.toUtc().toIso8601String(),
            'scope': allCompanies ? 'all companies' : 'one company',
            if (!allCompanies) 'company': {'id': company.companyId, 'name': company.name},
            'note': 'One JSON array of rows per table. Sign-ins (auth.users) and uploaded files (logos) are not included.',
            'tables': [for (final t in tables) {'schema': t.schema, 'table': t.table, 'rows': t.rows}],
          });
          if (mounted) setState(() => _progress = 'Compressing…');
          final bytes = await compute(_zip, files);
          String two(int n) => n.toString().padLeft(2, '0');
          final stamp = '${now.year}${two(now.month)}${two(now.day)}-${two(now.hour)}${two(now.minute)}';
          final who = allCompanies ? 'all-companies' : company.name.replaceAll(RegExp(r'[^A-Za-z0-9]+'), '-');
          final name = 'manishee-backup-$who-$stamp.zip';
          if (mounted) setState(() => _progress = null);
          await SharePlus.instance.share(ShareParams(
              files: [XFile.fromData(bytes, mimeType: 'application/zip', name: name)], fileNameOverrides: [name], title: name));
          _snack('Backup ready: $done rows, ${formatBytes(bytes.length)}.');
        } catch (e) {
          _snack(errorMessage(e));
        } finally {
          if (mounted) setState(() => _progress = null);
        }
      });

  Widget _meter(String title, int used, int limit, String extra) {
    final theme = Theme.of(context);
    final share = limit <= 0 ? 0.0 : used / limit;
    final color = share >= .9 ? theme.colorScheme.error : (share >= .75 ? Colors.orange : theme.colorScheme.primary);
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Text(title, style: theme.textTheme.titleMedium),
          const SizedBox(height: 8),
          Text('${formatBytes(limit - used < 0 ? 0 : limit - used)} free',
              style: theme.textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.w700, color: color)),
          const SizedBox(height: 8),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(value: share.clamp(0, 1).toDouble(), minHeight: 10, color: color),
          ),
          const SizedBox(height: 6),
          Text('${formatBytes(used)} used of ${formatBytes(limit)} (${(share * 100).toStringAsFixed(1)}%)$extra',
              style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
        ]),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final company = ref.watch(activeCompanyProvider);
    final usage = ref.watch(storageUsageProvider);
    final busy = _progress != null;
    final muted = theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Storage & backup'),
        actions: [
          IconButton(
              tooltip: 'Refresh',
              icon: const Icon(Icons.refresh),
              onPressed: () {
                ref.invalidate(storageUsageProvider);
                if (_sizes != null) _loadSizes();
              }),
          if (usage.hasValue)
            IconButton(tooltip: 'Plan limits', icon: const Icon(Icons.tune), onPressed: () => _editLimits(usage.requireValue)),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: () async => ref.refresh(storageUsageProvider.future),
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            usage.when(
              loading: () => const Padding(padding: EdgeInsets.all(24), child: Center(child: CircularProgressIndicator())),
              error: (e, _) => Text(errorMessage(e)),
              data: (u) => Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
                _meter('Database', u.dbBytes, u.dbLimitBytes, ' · ${u.companies} companies'),
                _meter('File storage', u.fileBytes, u.fileLimitBytes, ' · ${u.fileCount} files'),
                Padding(
                  padding: const EdgeInsets.fromLTRB(4, 4, 4, 12),
                  child: Text(
                      'Checked ${MaterialLocalizations.of(context).formatShortDate(u.checkedAt)} '
                      '${TimeOfDay.fromDateTime(u.checkedAt).format(context)}. Limits are the plan\'s (tap the tune icon to change).',
                      style: muted),
                ),
                ExpansionTile(
                  title: const Text('Biggest tables'),
                  children: [
                    for (final t in u.tables)
                      ListTile(dense: true, title: Text(t.name), subtitle: Text('${t.rows} rows'), trailing: Text(formatBytes(t.bytes))),
                  ],
                ),
              ]),
            ),
            ExpansionTile(
              key: const Key('companySizes'),
              title: const Text('Space by company'),
              subtitle: const Text('Reads every table, so only when opened'),
              onExpansionChanged: (open) {
                if (open && _sizes == null) _loadSizes();
              },
              children: [
                if (_sizesLoading) const Padding(padding: EdgeInsets.all(16), child: Center(child: CircularProgressIndicator())),
                for (final c in _sizes ?? const <CompanySize>[])
                  ListTile(
                    dense: true,
                    title: Text(c.name),
                    subtitle: Text('${c.vouchers} vouchers${c.fileBytes > 0 ? ' · files ${formatBytes(c.fileBytes)}' : ''}'),
                    trailing: Text(formatBytes(c.bytes)),
                  ),
              ],
            ),
            const SizedBox(height: 24),
            Text('Backup', style: theme.textTheme.titleMedium),
            const SizedBox(height: 4),
            Text(
                'A .zip with every table as JSON, shared to Google Drive, Files, Gmail, ... Keep it somewhere safe: it holds '
                'customer data. Sign-ins and uploaded logos are not included. The Supabase Free plan keeps no backups of its own.',
                style: muted),
            const SizedBox(height: 8),
            Card(
              child: Column(children: [
                ListTile(
                  key: const Key('backupAll'),
                  leading: const Icon(Icons.cloud_download_outlined),
                  title: const Text('Back up every company', style: TextStyle(fontWeight: FontWeight.w600)),
                  subtitle: const Text('The whole database: all companies, users, subscriptions and payments'),
                  enabled: !busy,
                  onTap: () => _backup(allCompanies: true),
                ),
                const Divider(height: 1),
                ListTile(
                  key: const Key('backupOne'),
                  leading: const Icon(Icons.save_alt),
                  title: Text('Back up ${company.name}', style: const TextStyle(fontWeight: FontWeight.w600)),
                  subtitle: const Text('Only the company being worked in (switch company first)'),
                  enabled: !busy,
                  onTap: () => _backup(allCompanies: false),
                ),
              ]),
            ),
            if (busy)
              Padding(
                padding: const EdgeInsets.all(16),
                child: Row(children: [
                  const SizedBox(width: 20, height: 20, child: CircularProgressIndicator(strokeWidth: 2)),
                  const SizedBox(width: 12),
                  Expanded(child: Text(_progress!)),
                ]),
              ),
          ],
        ),
      ),
    );
  }
}
