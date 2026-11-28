import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../core/errors/error_message.dart';
import 'pos_printer.dart';

/// POS Settings › Printer (this phone): how Save & Print prints, the Bluetooth or network printer, its paper width,
/// and a test print. Saved on the phone as changed.
class PrinterSection extends ConsumerStatefulWidget {
  const PrinterSection({super.key});

  @override
  ConsumerState<PrinterSection> createState() => _PrinterSectionState();
}

class _PrinterSectionState extends ConsumerState<PrinterSection> {
  final _host = TextEditingController(), _port = TextEditingController();
  bool _filled = false, _testing = false;

  @override
  void dispose() {
    _host.dispose();
    _port.dispose();
    super.dispose();
  }

  void _set(PrinterSettings s) => ref.read(printerSettingsProvider.notifier).save(s);

  Future<void> _chooseBluetooth(PrinterSettings s) async {
    final messenger = ScaffoldMessenger.of(context);
    List<(String, String)> devices;
    try {
      devices = await ref.read(printerLinkProvider).paired();
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(e is String ? e : errorMessage(e))));
      return;
    }
    if (!mounted) return;
    final picked = await showModalBottomSheet<(String, String)>(
      context: context,
      showDragHandle: true,
      builder: (c) => ListView(shrinkWrap: true, padding: const EdgeInsets.only(bottom: 24), children: [
        const Padding(
          padding: EdgeInsets.fromLTRB(16, 0, 16, 8),
          child: Text('Paired Bluetooth devices', style: TextStyle(fontSize: 18, fontWeight: FontWeight.w700)),
        ),
        for (final d in devices)
          ListTile(
            key: Key('btPrinter-${d.$2}'),
            leading: const Icon(Icons.print_outlined),
            title: Text(d.$1.isEmpty ? d.$2 : d.$1),
            subtitle: Text(d.$2),
            selected: d.$2 == s.btAddress,
            onTap: () => Navigator.pop(c, d),
          ),
        if (devices.isEmpty)
          const Padding(
            padding: EdgeInsets.all(16),
            child: Text("No paired devices. Pair the printer in the phone's Bluetooth settings (its PIN is often 0000 or 1234), then come back."),
          ),
      ]),
    );
    if (picked != null) _set(s.copyWith(btName: picked.$1, btAddress: picked.$2));
  }

  Future<void> _test(PrinterSettings s) async {
    final messenger = ScaffoldMessenger.of(context);
    setState(() => _testing = true);
    try {
      await testPrint(ref.read(printerLinkProvider), s);
      messenger.showSnackBar(SnackBar(content: Text('Test page sent to ${s.printerName}.')));
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(e is String ? e : errorMessage(e)), duration: const Duration(seconds: 8)));
    } finally {
      if (mounted) setState(() => _testing = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final s = ref.watch(printerSettingsProvider);
    if (!_filled || (_host.text.isEmpty && s.host.isNotEmpty)) {
      _host.text = s.host;
      _port.text = '${s.port}';
      _filled = true;
    }
    return Card(
      key: const Key('posPrinter'),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 12),
        child: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          Row(children: [
            const Icon(Icons.print_outlined),
            const SizedBox(width: 10),
            Expanded(child: Text('Printer (this phone)', style: theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700))),
          ]),
          const SizedBox(height: 4),
          Text('How Save & Print and Print print a POS bill on this phone. Saved as you change it.', style: theme.textTheme.bodySmall),
          RadioGroup<PrintWay>(
            groupValue: s.way,
            onChanged: (w) {
              if (w != null) _set(s.copyWith(way: w));
            },
            child: Column(children: [
              for (final w in PrintWay.values)
                RadioListTile<PrintWay>(
                  key: Key('printWay-${w.key}'),
                  contentPadding: EdgeInsets.zero,
                  value: w,
                  title: Text(w.label),
                  subtitle: Text(w.detail),
                ),
            ]),
          ),
          if (s.way == PrintWay.bluetooth)
            OutlinedButton.icon(
              key: const Key('chooseBtPrinter'),
              onPressed: () => _chooseBluetooth(s),
              icon: const Icon(Icons.bluetooth),
              label: Text(s.btAddress.isEmpty ? 'Choose the printer' : 'Printer: ${s.printerName}', overflow: TextOverflow.ellipsis),
            ),
          if (s.way == PrintWay.network)
            Row(children: [
              Expanded(
                flex: 3,
                child: TextField(
                  key: const Key('printerHost'),
                  controller: _host,
                  keyboardType: const TextInputType.numberWithOptions(decimal: true),
                  decoration: const InputDecoration(labelText: 'Printer IP address', hintText: '192.168.1.100'),
                  onChanged: (v) => _set(s.copyWith(host: v.trim())),
                ),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: TextField(
                  key: const Key('printerPort'),
                  controller: _port,
                  keyboardType: TextInputType.number,
                  inputFormatters: [FilteringTextInputFormatter.digitsOnly],
                  decoration: const InputDecoration(labelText: 'Port'),
                  onChanged: (v) => _set(s.copyWith(port: int.tryParse(v) ?? 9100)),
                ),
              ),
            ]),
          if (s.way.direct) ...[
            const SizedBox(height: 12),
            Text('Paper width', style: theme.textTheme.labelLarge),
            const SizedBox(height: 6),
            SegmentedButton<PrinterWidth>(
              key: const Key('printerWidth'),
              showSelectedIcon: false,
              segments: [for (final w in PrinterWidth.values) ButtonSegment(value: w, label: Text(w.label, textAlign: TextAlign.center))],
              selected: {s.width},
              onSelectionChanged: (v) => _set(s.copyWith(width: v.first)),
            ),
            SwitchListTile(
              contentPadding: EdgeInsets.zero,
              value: s.cut,
              onChanged: (v) => _set(s.copyWith(cut: v)),
              title: const Text('Cut the paper after each bill'),
            ),
            FilledButton.tonalIcon(
              key: const Key('testPrint'),
              onPressed: s.ready && !_testing ? () => _test(s) : null,
              icon: _testing ? const SizedBox.square(dimension: 18, child: CircularProgressIndicator(strokeWidth: 2)) : const Icon(Icons.receipt_outlined),
              label: Text(_testing ? 'Printing…' : 'Test print'),
            ),
            const SizedBox(height: 4),
            Text('A4 paper (Print, above) still prints through the phone\'s print screen.', style: theme.textTheme.bodySmall),
          ],
        ]),
      ),
    );
  }
}
