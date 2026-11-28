import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/features/pos/pos_printer.dart';
import 'package:manishee/features/pos/pos_printer_section.dart';
import 'package:manishee/features/pos/pos_repository.dart';
import 'package:manishee/features/pos/pos_screen.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

import 'pos_test.dart' show FakePos, pos;

/// A printer that keeps what it is sent.
class FakeLink implements PrinterLink {
  final sent = <(String, List<int>)>[];

  @override
  Future<List<(String, String)>> paired() async => const [('RPP02N', '66:22:11:AA:BB:CC'), ('Earbuds', '11:22:33:44:55:66')];

  @override
  Future<void> bluetooth(String address, List<int> bytes) async => sent.add((address, bytes));

  @override
  Future<void> network(String host, int port, List<int> bytes) async => sent.add(('$host:$port', bytes));
}

class Printer extends PrinterSettingsController {
  Printer(this.settings);

  final PrinterSettings settings;

  @override
  PrinterSettings build() => settings;
}

void main() {
  test('a picture as ESC/POS: reset, raster rows (dark = dots), feed and cut', () {
    // 10 × 2: the first row dark, the second white but for its last dot; a transparent dot is paper.
    final rgba = Uint8List(10 * 2 * 4);
    for (var x = 0; x < 10; x++) {
      rgba.setAll(x * 4, [0, 0, 0, 255]);
      rgba.setAll(40 + x * 4, x == 9 ? [0, 0, 0, 255] : [255, 255, 255, 255]);
    }
    rgba.setAll(4, [0, 0, 0, 0]); // the second dot of the first row: transparent
    final b = escPosImage(rgba, 10, 2, dots: 384);
    expect(b.sublist(0, 2), [0x1B, 0x40]);
    expect(b.sublist(2, 10), [0x1D, 0x76, 0x30, 0x00, 2, 0, 2, 0], reason: '2 bytes a row, 2 rows');
    expect(b.sublist(10, 14), [0xBF, 0xC0, 0x00, 0x40]);
    expect(b.sublist(14), [0x1B, 0x64, 0x04, 0x1D, 0x56, 0x42, 0x00]);
    expect(escPosImage(rgba, 10, 2, dots: 384, cut: false).length, b.length - 4);
    // Wider than the paper: cut to its dots.
    expect(escPosImage(rgba, 10, 2, dots: 8).sublist(6, 8), [1, 0]);
  });

  test('printer settings: kept and read back; ready when the printer is chosen', () {
    const s = PrinterSettings(way: PrintWay.network, host: '192.168.1.50', width: PrinterWidth.mm58, cut: false);
    final back = PrinterSettings.fromJson(s.toJson());
    expect((back.way, back.host, back.port, back.width, back.cut), (PrintWay.network, '192.168.1.50', 9100, PrinterWidth.mm58, false));
    expect(back.ready, isTrue);
    expect(const PrinterSettings(way: PrintWay.bluetooth).ready, isFalse);
    expect(const PrinterSettings().way, PrintWay.system);
  });

  testWidgets('POS Settings › Printer: Bluetooth printer chosen from the paired ones', (tester) async {
    tester.view.physicalSize = const Size(1080, 2412);
    tester.view.devicePixelRatio = 2.75;
    addTearDown(tester.view.reset);
    final link = FakeLink();
    late WidgetRef ref;
    await tester.pumpWidget(ProviderScope(
      overrides: [printerLinkProvider.overrideWithValue(link)],
      child: MaterialApp(
        home: Scaffold(
          body: Consumer(builder: (c, r, _) {
            ref = r;
            return const SingleChildScrollView(child: PrinterSection());
          }),
        ),
      ),
    ));
    await tester.tap(find.byKey(const Key('printWay-bluetooth')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('chooseBtPrinter')));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('btPrinter-66:22:11:AA:BB:CC')));
    await tester.pumpAndSettle();
    final s = ref.read(printerSettingsProvider);
    expect((s.way, s.btName, s.btAddress), (PrintWay.bluetooth, 'RPP02N', '66:22:11:AA:BB:CC'));
    expect(find.text('Printer: RPP02N'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  testWidgets('the payment buttons fit a narrow phone: Save & Print full width, Back and Save under it', (tester) async {
    tester.view.physicalSize = const Size(720, 1520);
    tester.view.devicePixelRatio = 2.0; // 360 wide
    addTearDown(tester.view.reset);
    await tester.pumpWidget(ProviderScope(
      overrides: [posRepositoryProvider.overrideWithValue(FakePos())],
      child: MaterialApp(home: Scaffold(body: PaymentSheet(bill: VoucherDraft(type: VoucherTypes.pos), net: 1280, settings: pos(), customerId: 40))),
    ));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
    final print = tester.getRect(find.byKey(const Key('paySavePrint')));
    final back = tester.getRect(find.byKey(const Key('payBack'))), save = tester.getRect(find.byKey(const Key('payComplete')));
    expect(print.width, greaterThan(300));
    expect(back.top, greaterThan(print.bottom));
    expect(back.top, save.top);
    expect(back.width, closeTo(save.width, 1));
    expect(find.text('Save & Print'), findsOneWidget);
    expect(find.text('Back'), findsOneWidget);
    expect(find.text('Save'), findsOneWidget);
  });
}
