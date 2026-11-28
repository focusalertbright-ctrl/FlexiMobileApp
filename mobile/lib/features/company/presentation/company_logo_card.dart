import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:image_picker/image_picker.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../application/company_providers.dart';
import '../data/company_logo_repository.dart';

/// Picks a picture from the phone's gallery, made at most [CompanyLogoCard.maxSide] px on its longer side; null when
/// none was chosen. (A seam for tests.)
typedef LogoPicker = Future<({Uint8List bytes, String name})?> Function();

Future<({Uint8List bytes, String name})?> pickLogoFromGallery() async {
  final file = await ImagePicker().pickImage(
    source: ImageSource.gallery,
    maxWidth: CompanyLogoCard.maxSide,
    maxHeight: CompanyLogoCard.maxSide,
    imageQuality: 90,
  );
  if (file == null) return null;
  return (bytes: await file.readAsBytes(), name: file.name);
}

/// The company's logo, shown in [size] (rounded), or [fallback] while there is none.
class CompanyLogoImage extends ConsumerWidget {
  const CompanyLogoImage({super.key, required this.size, required this.fallback, this.radius = 14});

  final double size, radius;
  final Widget fallback;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final bytes = ref.watch(companyLogoProvider).value?.bytes;
    if (bytes == null) return fallback;
    return ClipRRect(
      borderRadius: BorderRadius.circular(radius),
      child: Container(
        key: const Key('companyLogo'),
        width: size,
        height: size,
        color: Colors.white,
        padding: EdgeInsets.all(size / 16),
        child: Image.memory(bytes, fit: BoxFit.contain, gaplessPlayback: true, errorBuilder: (_, _, _) => fallback),
      ),
    );
  }
}

/// Company details › Logo: choose / change / remove it, and whether invoices and POS bills print it. Each change is
/// saved at once (owners and admins; the server says so to anyone else).
class CompanyLogoCard extends ConsumerStatefulWidget {
  const CompanyLogoCard({super.key, this.picker = pickLogoFromGallery, this.enabled = true});

  /// The longer side a logo is kept at: sharp on an A4 header, small to load.
  static const double maxSide = 600;

  /// The largest picture accepted after resizing.
  static const maxBytes = 1024 * 1024;

  final LogoPicker picker;
  final bool enabled;

  @override
  ConsumerState<CompanyLogoCard> createState() => _CompanyLogoCardState();
}

class _CompanyLogoCardState extends ConsumerState<CompanyLogoCard> {
  bool _busy = false;

  CompanyLogoRepository get _repo => ref.read(companyLogoRepositoryProvider);

  Future<void> _run(Future<RpcResult?> Function() action, String done) async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    final messenger = ScaffoldMessenger.of(context);
    try {
      final r = await action();
      if (r == null) return; // nothing chosen
      if (r.ok) ref.invalidate(companyLogoProvider);
      messenger.showSnackBar(SnackBar(content: Text(r.ok ? done : r.summary)));
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _choose(CompanyLogo current) => _run(() async {
        final picked = await widget.picker();
        if (picked == null) return null;
        if (picked.bytes.length > CompanyLogoCard.maxBytes) {
          return const RpcResult(ok: false, message: 'That picture is too large: choose one under 1 MB.');
        }
        final ext = picked.name.split('.').last.toLowerCase();
        return _repo.upload(picked.bytes, const {'png', 'jpg', 'jpeg', 'webp'}.contains(ext) ? ext : 'jpg', previous: current.path);
      }, 'Logo saved');

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final loaded = ref.watch(companyLogoProvider);
    final logo = loaded.value ?? const CompanyLogo();
    final enabled = widget.enabled && !_busy && loaded.hasValue;
    return Card(
      key: const Key('companyLogoCard'),
      margin: EdgeInsets.zero,
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 14, 8, 6),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            CompanyLogoImage(
              size: 72,
              fallback: Container(
                width: 72,
                height: 72,
                decoration: BoxDecoration(
                  color: theme.colorScheme.surfaceContainerHighest,
                  borderRadius: BorderRadius.circular(14),
                ),
                child: loaded.isLoading
                    ? const Center(child: SizedBox.square(dimension: 22, child: CircularProgressIndicator(strokeWidth: 2)))
                    : Icon(Icons.add_photo_alternate_outlined, color: theme.colorScheme.onSurfaceVariant, size: 32),
              ),
            ),
            const SizedBox(width: 16),
            Expanded(
              child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                Text('Company logo', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
                Text(logo.has ? 'Shown beside the company name and on your bills.' : 'Add your logo: shown beside the company name and on your bills.',
                    style: theme.textTheme.bodySmall),
                const SizedBox(height: 6),
                Wrap(spacing: 8, children: [
                  FilledButton.tonalIcon(
                    key: const Key('chooseLogo'),
                    onPressed: enabled ? () => _choose(logo) : null,
                    icon: _busy
                        ? const SizedBox.square(dimension: 16, child: CircularProgressIndicator(strokeWidth: 2))
                        : const Icon(Icons.photo_library_outlined, size: 18),
                    label: Text(logo.has ? 'Change' : 'Choose logo'),
                  ),
                  if (logo.path.isNotEmpty)
                    TextButton(
                      key: const Key('removeLogo'),
                      onPressed: enabled ? () => _run(() => _repo.remove(logo.path), 'Logo removed') : null,
                      child: const Text('Remove'),
                    ),
                ]),
              ]),
            ),
          ]),
          if (logo.has) ...[
            const SizedBox(height: 4),
            SwitchListTile(
              key: const Key('logoOnInvoices'),
              contentPadding: const EdgeInsets.only(right: 8),
              dense: true,
              value: logo.onInvoices,
              onChanged: enabled ? (v) => _run(() => _repo.setPrinting(onInvoices: v), v ? 'Invoices print the logo' : 'Invoices print no logo') : null,
              title: const Text('Print on invoices (A4)'),
            ),
            SwitchListTile(
              key: const Key('logoOnPos'),
              contentPadding: const EdgeInsets.only(right: 8),
              dense: true,
              value: logo.onPos,
              onChanged: enabled ? (v) => _run(() => _repo.setPrinting(onPos: v), v ? 'POS bills print the logo' : 'POS bills print no logo') : null,
              title: const Text('Print on POS bills'),
              subtitle: const Text('A thermal printer prints it in black and white.'),
            ),
          ],
        ]),
      ),
    );
  }
}
