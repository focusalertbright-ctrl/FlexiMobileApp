import 'dart:io';
import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:pdf/pdf.dart';
import 'package:pdf/widgets.dart' as pw;
import 'package:print_bluetooth_thermal/print_bluetooth_thermal.dart';
import 'package:printing/printing.dart';

import '../../app/brand.dart';
import '../../core/errors/error_message.dart';
import '../company/application/company_providers.dart';
import '../transactions/application/voucher_providers.dart';
import '../transactions/domain/voucher_types.dart';
import 'pos_receipt_pdf.dart';
import 'pos_reports.dart';
import 'pos_repository.dart';
import '../../core/settings/company_settings.dart';

// POS Settings › Printer (this phone): how Save & Print and Print print a POS bill. Straight to a thermal printer over
// Bluetooth or Wi-Fi / LAN (no screen at all: the bill drawn as ESC/POS raster), or through the phone's print screen,
// or the preview first.

enum PrintWay {
  bluetooth('bluetooth', 'Bluetooth printer', 'Straight to the printer: no screen. Pair it in the phone\'s Bluetooth settings first.'),
  network('network', 'Wi-Fi / LAN printer', 'Straight to the printer by its IP address (port 9100): no screen.'),
  system('system', "Phone's print screen", 'Android\'s print screen with the bill; tap Print there.'),
  preview('preview', 'Preview first', 'The bill full screen; Print or Share from there.');

  const PrintWay(this.key, this.label, this.detail);

  final String key, label, detail;

  bool get direct => this == bluetooth || this == network;

  static PrintWay of(Object? key) => values.firstWhere((w) => w.key == key, orElse: () => system);
}

/// A thermal printer's paper: its printable width in dots (203 dpi heads).
enum PrinterWidth {
  mm58(384, '58 mm (2")'),
  mm80(576, '80 mm (3")'),
  mm104(832, '104 mm (4")');

  const PrinterWidth(this.dots, this.label);

  final int dots;
  final String label;

  static PrinterWidth of(Object? dots) => values.firstWhere((w) => w.dots == dots, orElse: () => mm80);
}

class PrinterSettings {
  const PrinterSettings({this.way = PrintWay.system, this.btAddress = '', this.btName = '', this.host = '', this.port = 9100, this.width = PrinterWidth.mm80, this.cut = true});

  factory PrinterSettings.fromJson(Map<String, dynamic> j) => PrinterSettings(
        way: PrintWay.of(j['way']),
        btAddress: '${j['btAddress'] ?? ''}',
        btName: '${j['btName'] ?? ''}',
        host: '${j['host'] ?? ''}',
        port: (j['port'] as num?)?.toInt() ?? 9100,
        width: PrinterWidth.of(j['dots']),
        cut: j['cut'] != false,
      );

  final PrintWay way;
  final String btAddress, btName, host;
  final int port;
  final PrinterWidth width;

  /// Cut the paper after the bill (printers without a cutter ignore it).
  final bool cut;

  /// The direct printer is chosen (a Bluetooth printer, or an IP address).
  bool get ready => switch (way) {
        PrintWay.bluetooth => btAddress.isNotEmpty,
        PrintWay.network => host.trim().isNotEmpty,
        _ => true,
      };

  String get printerName => way == PrintWay.bluetooth ? (btName.isEmpty ? btAddress : btName) : '$host:$port';

  Map<String, dynamic> toJson() =>
      {'way': way.key, 'btAddress': btAddress, 'btName': btName, 'host': host, 'port': port, 'dots': width.dots, 'cut': cut};

  PrinterSettings copyWith({PrintWay? way, String? btAddress, String? btName, String? host, int? port, PrinterWidth? width, bool? cut}) => PrinterSettings(
        way: way ?? this.way,
        btAddress: btAddress ?? this.btAddress,
        btName: btName ?? this.btName,
        host: host ?? this.host,
        port: port ?? this.port,
        width: width ?? this.width,
        cut: cut ?? this.cut,
      );
}

/// The company's POS printer (POS Settings › Printer), saved on the server so it follows the company.
class PrinterSettingsController extends CompanySettingController<PrinterSettings> {
  @override
  String get key => 'posPrinter';
  @override
  String get legacyKey => 'pos.printer';
  @override
  PrinterSettings get defaults => const PrinterSettings();

  @override
  PrinterSettings decode(Object? json) => PrinterSettings.fromJson(Map<String, dynamic>.from(json as Map));
  @override
  Object? encode(PrinterSettings value) => value.toJson();
}

final printerSettingsProvider = NotifierProvider<PrinterSettingsController, PrinterSettings>(PrinterSettingsController.new);

/// Sends bytes to a printer; the tests replace it.
class PrinterLink {
  const PrinterLink();

  /// The Bluetooth devices paired with the phone: (name, address).
  Future<List<(String, String)>> paired() async {
    if (!await PrintBluetoothThermal.isPermissionBluetoothGranted) {
      throw 'Allow "Nearby devices" (Bluetooth) for the app, then try again.';
    }
    if (!await PrintBluetoothThermal.bluetoothEnabled) throw 'Bluetooth is off: switch it on, then try again.';
    return [for (final d in await PrintBluetoothThermal.pairedBluetooths) (d.name, d.macAdress)];
  }

  Future<void> bluetooth(String address, List<int> bytes) async {
    if (!await PrintBluetoothThermal.bluetoothEnabled) throw 'Bluetooth is off: switch it on to print.';
    if (!await PrintBluetoothThermal.connectionStatus) {
      if (!await PrintBluetoothThermal.connect(macPrinterAddress: address)) {
        throw 'The Bluetooth printer did not answer: check it is on, paired and near.';
      }
    }
    if (!await PrintBluetoothThermal.writeBytes(bytes)) {
      // The link may have dropped since the last bill: once more, connected afresh.
      await PrintBluetoothThermal.disconnect;
      if (!await PrintBluetoothThermal.connect(macPrinterAddress: address) || !await PrintBluetoothThermal.writeBytes(bytes)) {
        throw 'The bill could not be sent to the Bluetooth printer.';
      }
    }
  }

  Future<void> network(String host, int port, List<int> bytes) async {
    Socket socket;
    try {
      socket = await Socket.connect(host.trim(), port, timeout: const Duration(seconds: 5));
    } catch (_) {
      throw 'The printer at $host:$port did not answer: check its IP address and that the phone is on the same Wi-Fi.';
    }
    try {
      socket.add(bytes);
      await socket.flush();
    } finally {
      await socket.close();
      socket.destroy();
    }
  }
}

final printerLinkProvider = Provider<PrinterLink>((ref) => const PrinterLink());

/// A picture (RGBA, [width] × [height]) as ESC/POS: reset, the picture in bands of raster rows (GS v 0), a few lines
/// fed, and the paper cut. Dark pixels print; transparent ones are paper. At most [dots] wide.
Uint8List escPosImage(Uint8List rgba, int width, int height, {required int dots, bool cut = true}) {
  final w = width < dots ? width : dots;
  final rowBytes = (w + 7) ~/ 8;
  final out = BytesBuilder()..add(const [0x1B, 0x40]); // ESC @
  const band = 128;
  for (var top = 0; top < height; top += band) {
    final rows = height - top < band ? height - top : band;
    out.add([0x1D, 0x76, 0x30, 0x00, rowBytes & 0xFF, rowBytes >> 8, rows & 0xFF, rows >> 8]);
    final data = Uint8List(rowBytes * rows);
    for (var y = 0; y < rows; y++) {
      final line = (top + y) * width * 4;
      for (var x = 0; x < w; x++) {
        final p = line + x * 4;
        final a = rgba[p + 3];
        final lum = (rgba[p] * 299 + rgba[p + 1] * 587 + rgba[p + 2] * 114) ~/ 1000;
        if (a > 127 && lum < 160) data[y * rowBytes + (x >> 3)] |= 0x80 >> (x & 7);
      }
    }
    out.add(data);
  }
  out.add(const [0x1B, 0x64, 0x04]); // ESC d 4: feed
  if (cut) out.add(const [0x1D, 0x56, 0x42, 0x00]); // GS V B: feed and cut
  return out.toBytes();
}

/// A roll PDF ([pageWidth] points wide) drawn for the printer: its first page at the printer's width.
Future<Uint8List> pdfToEscPos(Uint8List pdf, double pageWidth, PrinterSettings s) async {
  final dpi = s.width.dots / (pageWidth / PdfPageFormat.inch);
  await for (final page in Printing.raster(pdf, pages: const [0], dpi: dpi)) {
    return escPosImage(page.pixels, page.width, page.height, dots: s.width.dots, cut: s.cut);
  }
  throw 'The bill could not be drawn for the printer.';
}

Future<void> sendToPrinter(PrinterLink link, PrinterSettings s, List<int> bytes) => s.way == PrintWay.bluetooth
    ? link.bluetooth(s.btAddress, bytes)
    : link.network(s.host, s.port, bytes);

/// Prints a POS bill the way POS Settings › Printer says: straight to the Bluetooth / network printer (a message when
/// it fails, with the phone's print screen offered), else the phone's print screen or the preview. A4 paper always
/// goes through the print screen.
Future<void> printPosBillNow(BuildContext context, WidgetRef ref, int id) async {
  final s = ref.read(printerSettingsProvider);
  if (!s.way.direct || !s.ready) return printPosBill(context, ref, id, preview: s.way == PrintWay.preview);
  final messenger = ScaffoldMessenger.of(context);
  try {
    final (v, pos) = await (ref.read(voucherRepositoryProvider).printData(VoucherTypes.pos, id), ref.read(posRepositoryProvider).settings()).wait;
    if (v == null) {
      messenger.showSnackBar(const SnackBar(content: Text('POS bill not found. It may have been deleted.')));
      return;
    }
    if (!pos.paper.thermal) {
      if (context.mounted) await printPosBill(context, ref, id, preview: false);
      return;
    }
    final logo = await logoForPrint(ref, pos: true);
    final bytes = await pdfToEscPos(await posReceiptPdf(v, pos.paper, logo: logo), posRollFormat(pos.paper).width, s);
    await sendToPrinter(ref.read(printerLinkProvider), s, bytes);
    messenger.showSnackBar(SnackBar(content: Text('Printed on ${s.printerName}'), duration: const Duration(seconds: 2)));
  } catch (e) {
    messenger.showSnackBar(SnackBar(
      content: Text(e is String ? e : errorMessage(e)),
      duration: const Duration(seconds: 8),
      action: context.mounted ? SnackBarAction(label: 'Print screen', onPressed: () => printPosBill(context, ref, id, preview: false)) : null,
    ));
  }
}

/// A short test page for the printer chosen: its name, the paper width and a ruler.
Future<void> testPrint(PrinterLink link, PrinterSettings s) async {
  final format = PdfPageFormat(3 * PdfPageFormat.inch, double.infinity, marginAll: .12 * PdfPageFormat.inch);
  final doc = pw.Document()
    ..addPage(pw.Page(
      pageFormat: format,
      build: (_) => pw.Column(crossAxisAlignment: pw.CrossAxisAlignment.stretch, children: [
        pw.Text('$appName POS', textAlign: pw.TextAlign.center, style: pw.TextStyle(fontSize: 16, fontWeight: pw.FontWeight.bold)),
        pw.SizedBox(height: 4),
        pw.Text('Test print', textAlign: pw.TextAlign.center, style: const pw.TextStyle(fontSize: 12)),
        pw.Text('${s.way.label}: ${s.printerName}', textAlign: pw.TextAlign.center, style: const pw.TextStyle(fontSize: 9)),
        pw.Text('Paper ${s.width.label}', textAlign: pw.TextAlign.center, style: const pw.TextStyle(fontSize: 9)),
        pw.SizedBox(height: 6),
        pw.Container(height: 10, color: PdfColors.black),
        pw.SizedBox(height: 6),
        pw.Text('If this is clear and fills the paper width, POS bills will print straight away.', textAlign: pw.TextAlign.center, style: const pw.TextStyle(fontSize: 9)),
      ]),
    ));
  await sendToPrinter(link, s, await pdfToEscPos(await doc.save(), format.width, s));
}
