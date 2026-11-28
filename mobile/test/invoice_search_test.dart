import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:manishee/core/errors/error_message.dart';
import 'package:manishee/core/network/network.dart';
import 'package:manishee/core/paging.dart';
import 'package:manishee/core/widgets/list_row.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/voucher_list_screen.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import 'fakes/fake_vouchers.dart';

// Invoice Search (Entries › Sales Invoice): the year's invoices a page at a time, searched by number or customer.
// U unit · W widget · N network dropouts · H heavy payloads · S slow database · R rapid navigation. The server side
// (paging, rights, timeouts) is supabase/tests/voucher_pages.sql; frame timing on a phone is
// integration_test/invoice_scroll_test.dart.

/// The working year, switchable by the test.
class YearChoice extends Notifier<int> {
  @override
  int build() => 2;

  void choose(int id) => state = id;
}

final yearChoice = NotifierProvider<YearChoice, int>(YearChoice.new);

Widget app(FakeVouchers repo, {Widget? home}) => ProviderScope(
      retry: (_, _) => null,
      overrides: [
        voucherRepositoryProvider.overrideWithValue(repo),
        accessProvider.overrideWith((ref) async => Access.everything),
        workingYearProvider.overrideWith((ref) async => WorkingYear(years: years, currentId: ref.watch(yearChoice))),
      ],
      child: MaterialApp(home: home ?? const VoucherListScreen(type: VoucherTypes.salesInvoice)),
    );

Finder get list => find.descendant(of: find.byKey(const Key('pagedList')), matching: find.byType(Scrollable));

Future<void> toEnd(WidgetTester tester) async {
  await tester.scrollUntilVisible(find.byKey(const Key('pageEnd')), 1500, scrollable: list, maxScrolls: 500);
  await tester.pumpAndSettle();
}

void main() {
  // ---------------------------------------------------------------- U: unit

  group('U', () {
    test('U1 the search text cannot break the server filter', () {
      expect(searchPattern('INV,(1)*%'), '*INV  1*', reason: 'commas, brackets, * and % taken out');
      expect(searchPattern(r'a:b"c\d'), '*a b c d*');
    });

    test('U3 a row with gaps reads: no party, no net, a whole-number net', () {
      final v = VoucherListItem.fromRow({'id': 7, 'number': 'INV-7', 'fdate': '2026-05-01', 'party': null, 'net': null, 'status': null});
      expect((v.party, v.net, v.status), ('', 0.0, 0));
      expect(VoucherListItem.fromRow({'id': 8, 'number': 'INV-8', 'fdate': '2026-05-01', 'net': 1250}).net, 1250.0);
    });

    test('U4 a page asked with one row more: that row says another page follows; the cursor is the last row kept', () {
      Map<String, dynamic> row(int id) => {'id': id, 'number': 'INV-$id', 'fdate': '2026-05-01', 'party': 'P', 'net': 1, 'status': 0, 'sort_key': '2026-05-01|$id'};
      final more = voucherPageOf([for (var i = 1; i <= 41; i++) row(i)], 40);
      expect(more.items, hasLength(40));
      expect(more.next, const PageCursor('2026-05-01|40', 40));
      final last = voucherPageOf([for (var i = 1; i <= 12; i++) row(i)], 40);
      expect((last.items.length, last.isLast), (12, true));
    });

    test('U8 a date the app cannot read fails the page with a clear message, not a crash', () {
      expect(() => VoucherListItem.fromRow({'id': 9, 'number': 'INV-9', 'fdate': 'garbage'}), throwsFormatException);
      expect(errorMessage(const FormatException('x')), unreadableText);
    });

    testWidgets('U2 U5 U6 a blank search is everything; number or customer; only the working year', (tester) async {
      final repo = FakeVouchers();
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      expect(repo.asked.first, (year: 2, query: '', after: null));
      await tester.enterText(find.byKey(const Key('pagedSearch')), '   ');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      expect(repo.asked.last.query, '', reason: 'spaces are no search');
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'customer 3');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      expect(find.textContaining('Customer 3'), findsWidgets);
      expect(find.textContaining('Customer 4'), findsNothing);
      expect(repo.asked.every((a) => a.year == 2), isTrue);
    });
  });

  // ---------------------------------------------------------------- W: widget

  group('W', () {
    testWidgets('W1 first open: a spinner, then the newest invoices', (tester) async {
      final repo = FakeVouchers()..delay = const Duration(seconds: 1);
      await tester.pumpWidget(app(repo));
      await tester.pump();
      await tester.pump();
      expect(find.byType(CircularProgressIndicator), findsOneWidget);
      await tester.pump(const Duration(seconds: 1));
      await tester.pumpAndSettle();
      expect(find.text('INV-0120 · ${'07/05/2026'}'), findsNothing); // the subtitle carries the date: just check the row
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget, reason: 'the newest first');
      expect(tester.takeException(), isNull);
    });

    testWidgets('W2 an empty year says so; New is still there', (tester) async {
      await tester.pumpWidget(app(FakeVouchers(byYear: {2: []})));
      await tester.pumpAndSettle();
      expect(find.text('No sales invoice in FY 2026-27'), findsOneWidget);
      expect(find.text('New Sales Invoice'), findsOneWidget);
    });

    testWidgets('W3 typing quickly sends one search, for the last text', (tester) async {
      final repo = FakeVouchers();
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      for (final t in ['I', 'IN', 'INV', 'INV-01']) {
        await tester.enterText(find.byKey(const Key('pagedSearch')), t);
        await tester.pump(const Duration(milliseconds: 100));
      }
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      expect([for (final a in repo.asked) a.query], ['', 'INV-01']);
    });

    testWidgets('W4 a slow answer to an older search is dropped', (tester) async {
      final repo = FakeVouchers();
      final slow = Completer<void>();
      repo.holdOn[2] = slow; // the search "INV-00" waits
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'INV-00');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'INV-011');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      slow.complete();
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200119')), findsOneWidget, reason: 'INV-0119, the newest match of INV-011');
      expect(find.byKey(const Key('voucher-200009')), findsNothing, reason: 'INV-0009 matches only the dropped search');
    });

    testWidgets('W5 more than 50 invoices: every one reachable, a page at a time, one page asked at a time', (tester) async {
      final repo = FakeVouchers(byYear: {2: invoices(500)});
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await toEnd(tester);
      expect(find.text('500 in all'), findsOneWidget);
      expect(find.byKey(const Key('voucher-200001')), findsOneWidget, reason: 'the oldest, the 500th row');
      expect(repo.asked, hasLength(13));
      expect(repo.mostAtOnce, 1);
    });

    testWidgets('W6 pull down reads the list again from the first page', (tester) async {
      final repo = FakeVouchers();
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await tester.fling(list, const Offset(0, 400), 1000);
      await tester.pumpAndSettle();
      expect(repo.asked.where((a) => a.after == null), hasLength(2));
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget);
    });

    testWidgets('W9 a row\'s more (⋮) opens Print and Delete where it is tapped', (tester) async {
      await tester.pumpWidget(app(FakeVouchers()));
      await tester.pumpAndSettle();
      await tester.tap(find.byKey(const Key('voucherMore-200120')));
      await tester.pumpAndSettle();
      expect(find.text('Print'), findsOneWidget);
      expect(find.text('Delete'), findsOneWidget);
      expect(find.bySemanticsLabel('More'), findsWidgets, reason: 'still announced as a button');
      await tester.tapAt(const Offset(5, 5));
      await tester.pumpAndSettle();
      expect(find.text('Print'), findsNothing);
    });

    testWidgets('W8 a long name and a big amount fit the row', (tester) async {
      final big = VoucherListItem(id: 1, number: 'INV-1', date: DateTime(2026, 5, 1), party: 'A' * 200, net: 9999999999.99, status: 0);
      await tester.pumpWidget(app(FakeVouchers(byYear: {2: [big]})));
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull, reason: 'no overflow');
      expect(find.text('9,99,99,99,999.99'), findsOneWidget);
    });
  });

  // ---------------------------------------------------------------- N: network dropouts

  group('N', () {
    testWidgets('N1 offline on open: the reason and Try again, never a blank page', (tester) async {
      final repo = FakeVouchers()..failWith[1] = http.ClientException('SocketException: Network is unreachable');
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      expect(find.text(noInternetText), findsOneWidget);
      await tester.tap(find.byKey(const Key('pageRetry')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget);
    });

    testWidgets('N2 dropped mid-scroll: the rows stay; Try again goes on from the same place', (tester) async {
      final repo = FakeVouchers()..failWith[2] = http.ClientException('Connection reset by peer');
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await tester.scrollUntilVisible(find.byKey(const Key('pageFailed')), 1500, scrollable: list);
      expect(find.text(noInternetText), findsOneWidget);
      expect(find.byKey(const Key('voucher-200081')), findsOneWidget, reason: 'the 40th row is still there');
      await tester.tap(find.byKey(const Key('pageRetry')));
      await tester.pumpAndSettle();
      expect(repo.asked[2].after, repo.asked[1].after);
      await toEnd(tester);
      expect(find.text('120 in all'), findsOneWidget);
    });

    testWidgets('N3 dropped while searching: the search text is kept', (tester) async {
      final repo = FakeVouchers()..failWith[2] = http.ClientException('Failed host lookup');
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'INV-01');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      expect(find.text(noInternetText), findsOneWidget);
      expect(find.widgetWithText(TextField, 'INV-01'), findsOneWidget);
    });

    testWidgets('N5 secure-link and DNS failures read as no internet', (tester) async {
      for (final e in ['HandshakeException: Connection terminated', "Failed host lookup: 'x.supabase.co'"]) {
        expect(errorMessage(Exception(e)), noInternetText, reason: e);
      }
    });

    test('N4 N6 through the real HTTP client: offline, then back online', () async {
      var fail = true;
      final client = NetworkClient(inner: MockClient((r) async => fail ? throw http.ClientException('SocketException') : http.Response('[]', 200)));
      await expectLater(client.get(Uri.parse('https://x.supabase.co/rest/v1/rpc/voucher_page')), throwsA(isA<http.ClientException>()));
      expect(networkState.value, NetState.offline);
      fail = false;
      await client.get(Uri.parse('https://x.supabase.co/rest/v1/rpc/voucher_page'));
      expect(networkState.value, NetState.online);
    });

    testWidgets('N7 Try again tapped five times while offline: one request at a time', (tester) async {
      final repo = FakeVouchers();
      final hold = Completer<void>();
      repo.failWith[1] = http.ClientException('SocketException');
      repo.holdOn[2] = hold;
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      for (var i = 0; i < 5; i++) {
        await tester.tap(find.byKey(const Key('pageRetry')), warnIfMissed: false);
      }
      expect(repo.asked, hasLength(2));
      hold.complete();
      await tester.pumpAndSettle();
      expect(repo.mostAtOnce, 1);
    });
  });

  // ---------------------------------------------------------------- H: heavy payloads

  group('H', () {
    testWidgets('H1 H5 5,000 invoices: read a page at a time, only the rows on screen built', (tester) async {
      final repo = FakeVouchers(byYear: {2: invoices(5000)});
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      expect(repo.asked, hasLength(1), reason: 'one page, not 5,000 rows');
      await tester.fling(list, const Offset(0, -20000), 8000);
      await tester.pumpAndSettle();
      expect(find.byType(ListRow).evaluate().length, lessThan(30));
      expect(tester.takeException(), isNull);
    });

    testWidgets('H4 Tamil, emoji, right-to-left and markup show as plain text and are found', (tester) async {
      final odd = [
        for (final (i, p) in ['முருகன் ஸ்டோர்ஸ்', 'Chai ☕ Corner', 'متجر النور', '<script>alert(1)</script>'].indexed)
          VoucherListItem(id: i + 1, number: 'INV-${i + 1}', date: DateTime(2026, 5, 1), party: p, net: 10, status: 0),
      ];
      await tester.pumpWidget(app(FakeVouchers(byYear: {2: odd})));
      await tester.pumpAndSettle();
      expect(find.text('<script>alert(1)</script>'), findsOneWidget);
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'முருகன்');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      expect(find.text('முருகன் ஸ்டோர்ஸ்'), findsOneWidget);
      expect(find.text('Chai ☕ Corner'), findsNothing);
      expect(tester.takeException(), isNull);
    });
  });

  // ---------------------------------------------------------------- S: slow database

  group('S', () {
    testWidgets('S1 slow but within the limit: the spinner until it comes', (tester) async {
      final repo = FakeVouchers()..delay = const Duration(seconds: 12);
      await tester.pumpWidget(app(repo));
      await tester.pump(const Duration(seconds: 11));
      expect(find.byType(CircularProgressIndicator), findsOneWidget);
      await tester.pump(const Duration(seconds: 2));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget);
    });

    testWidgets('S2 never answers: stopped at the page limit with Try again', (tester) async {
      final repo = FakeVouchers()..holdOn[1] = Completer<void>();
      await tester.pumpWidget(app(repo));
      await tester.pump(); // the working year
      await tester.pump(); // the list, asking its first page: the time limit starts here
      await tester.pump(pageTimeout - const Duration(seconds: 1));
      expect(find.byType(CircularProgressIndicator), findsOneWidget);
      await tester.pump(const Duration(seconds: 2));
      expect(find.text(slowInternetText), findsOneWidget);
      await tester.tap(find.byKey(const Key('pageRetry')));
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget);
    });

    testWidgets('S3 S6 the database gave up (statement or lock time-out): a plain message, not SQL', (tester) async {
      for (final code in ['57014', '55P03']) {
        final repo = FakeVouchers()..failWith[1] = PostgrestException(message: 'canceling statement due to statement timeout', code: code);
        await tester.pumpWidget(app(repo));
        await tester.pumpAndSettle();
        expect(find.text(serverBusyText), findsOneWidget, reason: code);
        expect(find.textContaining('canceling statement'), findsNothing);
        await tester.pumpWidget(const SizedBox());
      }
    });

    testWidgets('D5 a role without the right is told which right, not "another company"', (tester) async {
      final repo = FakeVouchers()..failWith[1] = const PostgrestException(message: "You don't have rights to Sales Invoice.", code: '42501');
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      expect(find.text("You don't have rights to Sales Invoice."), findsOneWidget);
    });

    testWidgets('S4 a slow first page, then a search: the search wins', (tester) async {
      final repo = FakeVouchers();
      final first = Completer<void>();
      repo.holdOn[1] = first;
      await tester.pumpWidget(app(repo));
      await tester.pump();
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'INV-0005');
      await tester.pump(const Duration(milliseconds: 350));
      await tester.pumpAndSettle();
      first.complete();
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200005')), findsOneWidget);
      expect(find.byKey(const Key('voucher-200120')), findsNothing, reason: 'the late first page was dropped');
    });
  });

  // ---------------------------------------------------------------- R: rapid navigation

  group('R', () {
    Widget launcher() => Builder(
          builder: (context) => Scaffold(
            body: TextButton(
              onPressed: () => Navigator.of(context).push(MaterialPageRoute(builder: (_) => const VoucherListScreen(type: VoucherTypes.salesInvoice))),
              child: const Text('open'),
            ),
          ),
        );

    testWidgets('R1 left before the answer: nothing breaks when it comes', (tester) async {
      final repo = FakeVouchers();
      final hold = Completer<void>();
      repo.holdOn[1] = hold;
      await tester.pumpWidget(app(repo, home: launcher()));
      await tester.tap(find.text('open'));
      await tester.pumpAndSettle();
      await tester.pageBack();
      await tester.pumpAndSettle();
      hold.complete();
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
    });

    testWidgets('R2 opened and closed 20 times quickly, answers pending: no errors, no timers left', (tester) async {
      final repo = FakeVouchers()..delay = const Duration(milliseconds: 500);
      await tester.pumpWidget(app(repo, home: launcher()));
      final navigator = tester.state<NavigatorState>(find.byType(Navigator));
      for (var i = 0; i < 20; i++) {
        navigator.push(MaterialPageRoute<void>(builder: (_) => const VoucherListScreen(type: VoucherTypes.salesInvoice)));
        await tester.pump(Duration(milliseconds: 50 + i * 20)); // left at a different moment each time
        navigator.pop();
        await tester.pump(const Duration(milliseconds: 50));
      }
      await tester.pumpAndSettle(const Duration(seconds: 1));
      expect(tester.takeException(), isNull);
    });

    testWidgets('R3 the screen gone while the search waits to go: it never goes', (tester) async {
      final repo = FakeVouchers();
      await tester.pumpWidget(app(repo));
      await tester.pumpAndSettle();
      await tester.enterText(find.byKey(const Key('pagedSearch')), 'INV-01');
      await tester.pump(const Duration(milliseconds: 100));
      await tester.pumpWidget(const SizedBox()); // gone, 200 ms before the search would go
      await tester.pump(const Duration(seconds: 1));
      expect([for (final a in repo.asked) a.query], [''], reason: 'the 300 ms wait was cancelled with the screen');
      expect(tester.takeException(), isNull);
    });

    testWidgets('R4 the year switched while a page loads: only the new year shows', (tester) async {
      final repo = FakeVouchers();
      final hold = Completer<void>();
      repo.holdOn[1] = hold;
      await tester.pumpWidget(app(repo));
      await tester.pump();
      ProviderScope.containerOf(tester.element(find.byType(VoucherListScreen))).read(yearChoice.notifier).choose(1);
      await tester.pumpAndSettle();
      hold.complete();
      await tester.pumpAndSettle();
      expect(find.text('FY 2025-26'), findsOneWidget);
      expect(find.byKey(const Key('voucher-100030')), findsOneWidget);
      expect(find.byKey(const Key('voucher-200120')), findsNothing, reason: 'the old year\'s late page was dropped');
    });

    testWidgets('R6 turned (a new size) mid-scroll: the rows stay, no layout error', (tester) async {
      addTearDown(tester.view.reset);
      await tester.pumpWidget(app(FakeVouchers()));
      await tester.pumpAndSettle();
      await tester.fling(list, const Offset(0, -1500), 3000);
      await tester.pump(const Duration(milliseconds: 100));
      tester.view.physicalSize = const Size(2400, 1080);
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
      expect(find.byType(ListRow), findsWidgets);
    });

    testWidgets('R7 to the background and back while a page loads: it still lands', (tester) async {
      final repo = FakeVouchers();
      final hold = Completer<void>();
      repo.holdOn[1] = hold;
      await tester.pumpWidget(app(repo));
      await tester.pump();
      // Android's order: resumed, inactive, hidden, paused; and back.
      for (final s in [AppLifecycleState.inactive, AppLifecycleState.hidden, AppLifecycleState.paused]) {
        tester.binding.handleAppLifecycleStateChanged(s);
      }
      hold.complete();
      await tester.pump();
      for (final s in [AppLifecycleState.hidden, AppLifecycleState.inactive, AppLifecycleState.resumed]) {
        tester.binding.handleAppLifecycleStateChanged(s);
      }
      await tester.pumpAndSettle();
      expect(find.byKey(const Key('voucher-200120')), findsOneWidget);
      expect(tester.takeException(), isNull);
    });

    testWidgets('R8 a row tapped twice quickly opens one voucher', (tester) async {
      final pushed = <Route<dynamic>>[];
      final repo = FakeVouchers();
      await tester.pumpWidget(ProviderScope(
        retry: (_, _) => null,
        overrides: [
          voucherRepositoryProvider.overrideWithValue(repo),
          accessProvider.overrideWith((ref) async => Access.everything),
          workingYearProvider.overrideWith((ref) async => WorkingYear(years: years, currentId: 2)),
        ],
        child: MaterialApp(
          navigatorObservers: [_Pushes(pushed)],
          home: const VoucherListScreen(type: VoucherTypes.salesInvoice),
        ),
      ));
      await tester.pumpAndSettle();
      pushed.clear();
      await tester.tap(find.byKey(const Key('voucher-200120')));
      await tester.tap(find.byKey(const Key('voucher-200120')));
      await tester.pump();
      expect(pushed, hasLength(1));
    });
  });
}

class _Pushes extends NavigatorObserver {
  _Pushes(this.pushed);

  final List<Route<dynamic>> pushed;

  @override
  void didPush(Route<dynamic> route, Route<dynamic>? previousRoute) => pushed.add(route);
}
