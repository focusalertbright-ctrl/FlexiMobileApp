import 'dart:convert';
import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/company_logo_repository.dart';
import 'package:manishee/features/company/presentation/company_logo_card.dart';

// A 1x1 PNG.
final png = base64Decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==');

/// The server: one logo at most, and its print switches.
class FakeLogos implements CompanyLogoRepository {
  CompanyLogo stored = const CompanyLogo();
  final calls = <String>[];

  @override
  Future<CompanyLogo> load() async => stored;

  @override
  Future<RpcResult> upload(Uint8List bytes, String extension, {String previous = ''}) async {
    calls.add('upload $extension replacing "$previous"');
    stored = CompanyLogo(path: 'c1/fl_companydetails/1/logo-1.$extension', bytes: bytes, onInvoices: stored.onInvoices, onPos: stored.onPos);
    return const RpcResult(ok: true);
  }

  @override
  Future<RpcResult> remove(String previous) async {
    calls.add('remove $previous');
    stored = const CompanyLogo();
    return const RpcResult(ok: true);
  }

  @override
  Future<RpcResult> setPrinting({bool? onInvoices, bool? onPos}) async {
    calls.add('print invoices=$onInvoices pos=$onPos');
    stored = CompanyLogo(path: stored.path, bytes: stored.bytes, onInvoices: onInvoices ?? stored.onInvoices, onPos: onPos ?? stored.onPos);
    return const RpcResult(ok: true);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  Future<FakeLogos> pump(WidgetTester tester, {({Uint8List bytes, String name})? picked}) async {
    final logos = FakeLogos();
    await tester.pumpWidget(ProviderScope(
      overrides: [companyLogoRepositoryProvider.overrideWithValue(logos)],
      child: MaterialApp(home: Scaffold(body: CompanyLogoCard(picker: () async => picked))),
    ));
    await tester.pumpAndSettle();
    return logos;
  }

  testWidgets('no logo: choose one, it is uploaded, shown, and printing can be switched off', (tester) async {
    final logos = await pump(tester, picked: (bytes: png, name: 'shop.PNG'));
    expect(find.text('Choose logo'), findsOneWidget);
    expect(find.byKey(const Key('companyLogo')), findsNothing);
    expect(find.byKey(const Key('logoOnPos')), findsNothing);

    await tester.tap(find.byKey(const Key('chooseLogo')));
    await tester.pumpAndSettle();
    expect(logos.calls, ['upload png replacing ""']);
    expect(find.byKey(const Key('companyLogo')), findsOneWidget);
    expect(find.text('Change'), findsOneWidget);
    expect(find.text('Logo saved'), findsOneWidget);

    await tester.tap(find.byKey(const Key('logoOnPos')));
    await tester.pumpAndSettle();
    expect(logos.calls.last, 'print invoices=null pos=false');
    expect(logos.stored.forPrint(pos: true), isNull);
    expect(logos.stored.forPrint(pos: false), png);

    await tester.tap(find.byKey(const Key('removeLogo')));
    await tester.pumpAndSettle();
    expect(logos.calls.last, 'remove c1/fl_companydetails/1/logo-1.png');
    expect(find.text('Choose logo'), findsOneWidget);
  });

  testWidgets('nothing picked: nothing sent; a picture over 1 MB is refused', (tester) async {
    final none = await pump(tester);
    await tester.tap(find.byKey(const Key('chooseLogo')));
    await tester.pumpAndSettle();
    expect(none.calls, isEmpty);

    final big = await pump(tester, picked: (bytes: Uint8List(CompanyLogoCard.maxBytes + 1), name: 'big.jpg'));
    await tester.tap(find.byKey(const Key('chooseLogo')));
    await tester.pumpAndSettle();
    expect(big.calls, isEmpty);
    expect(find.text('That picture is too large: choose one under 1 MB.'), findsOneWidget);
  });
}
