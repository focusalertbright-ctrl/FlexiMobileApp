import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/network/network.dart';
import 'package:manishee/core/paging.dart';
import 'package:manishee/core/widgets/paged_list.dart';
import 'package:manishee/features/masters/application/master_providers.dart';
import 'package:manishee/features/masters/data/master_repositories.dart';
import 'package:manishee/features/masters/domain/master_models.dart';
import 'package:manishee/features/masters/presentation/product_screens.dart';

/// A server list of [count] names, read as master_page does: in order, the rows after the cursor, [size] at a time.
class FakeServer {
  FakeServer(int count) : rows = [for (var i = 0; i < count; i++) 'Item ${i.toString().padLeft(4, '0')}'];

  final List<String> rows;
  final asked = <(String, PageCursor?)>[];
  int running = 0, mostAtOnce = 0;

  /// Pages that fail once (by their number, from 1), or never answer.
  final failOnce = <int>{};
  final neverAnswer = <int>{};
  Duration delay = Duration.zero;

  Future<ItemPage<String>> load(String query, PageCursor? after, {int size = pageSize}) async {
    asked.add((query, after));
    running++;
    if (running > mostAtOnce) mostAtOnce = running;
    try {
      if (neverAnswer.contains(asked.length)) await Completer<void>().future;
      if (delay > Duration.zero) await Future<void>.delayed(delay);
      if (failOnce.remove(asked.length)) throw const SlowNetworkException();
      final matching = [for (final (i, r) in rows.indexed) if (r.toLowerCase().contains(query.toLowerCase())) (i, r)];
      final from = after == null ? 0 : matching.indexWhere((m) => m.$1 > after.id);
      final taken = from < 0 ? <(int, String)>[] : matching.skip(from).take(size + 1).toList();
      final page = pageOf(taken, size, (last) => PageCursor(last.$2.toLowerCase(), last.$1));
      return ItemPage([for (final (_, r) in page.items) r], page.next);
    } finally {
      running--;
    }
  }
}

Widget list(FakeServer server, {Duration timeout = pageTimeout}) => MaterialApp(
      home: Scaffold(
        body: PagedSearchList<String>(
          load: server.load,
          timeout: timeout,
          itemBuilder: (context, s) => ListTile(key: Key(s), title: Text(s)),
        ),
      ),
    );

Finder get scrollable => find.descendant(of: find.byKey(const Key('pagedList')), matching: find.byType(Scrollable));

void main() {
  test('a page asked with one row more: that row only says another page follows', () {
    final more = pageOf([1, 2, 3, 4], 3, (n) => PageCursor('k$n', n));
    expect(more.items, [1, 2, 3]);
    expect(more.next, const PageCursor('k3', 3), reason: 'the cursor is the last row kept');
    final last = pageOf([1, 2, 3], 3, (n) => PageCursor('k$n', n));
    expect(last.items, [1, 2, 3]);
    expect(last.isLast, isTrue);
  });

  testWidgets('1,000 rows: a page at a time as it scrolls, each once, in order, one page asked at a time', (tester) async {
    final server = FakeServer(1000);
    await tester.pumpWidget(list(server));
    await tester.pumpAndSettle();
    expect(find.text('Item 0000'), findsOneWidget);
    expect(server.asked, hasLength(1), reason: 'the first page fills the screen');

    await tester.scrollUntilVisible(find.byKey(const Key('pageEnd')), 2000, scrollable: scrollable, maxScrolls: 400);
    await tester.pumpAndSettle();
    expect(find.text('1000 in all'), findsOneWidget);
    expect(find.text('Item 0999'), findsOneWidget);
    expect(server.asked, hasLength(25), reason: '1,000 rows in pages of 40');
    for (var i = 1; i < server.asked.length; i++) {
      expect(server.asked[i].$2, PageCursor('item ${(i * pageSize - 1).toString().padLeft(4, '0')}', i * pageSize - 1), reason: 'page ${i + 1} after the last row of page $i');
    }
    expect(server.mostAtOnce, 1);
    // Only the rows on screen (and a little either side) are built, however many are loaded: the frame cost stays flat.
    expect(find.byType(ListTile).evaluate().length, lessThan(30));
  });

  testWidgets('a failed page ends the list with Try again; the list then goes on', (tester) async {
    final server = FakeServer(200)..failOnce.add(2);
    await tester.pumpWidget(list(server));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.byKey(const Key('pageFailed')), 2000, scrollable: scrollable);
    await tester.pumpAndSettle();
    expect(find.text(slowInternetText), findsOneWidget);

    await tester.tap(find.byKey(const Key('pageRetry')));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.byKey(const Key('pageEnd')), 2000, scrollable: scrollable, maxScrolls: 200);
    expect(find.text('200 in all'), findsOneWidget);
    expect(server.asked[2].$2, server.asked[1].$2, reason: 'the failed page asked again from the same cursor');
  });

  testWidgets('a page that never answers stops after the time limit, with Try again: never an endless spinner', (tester) async {
    final server = FakeServer(100)..neverAnswer.add(1);
    await tester.pumpWidget(list(server, timeout: const Duration(seconds: 15)));
    await tester.pump(const Duration(seconds: 14));
    expect(find.byType(CircularProgressIndicator), findsOneWidget);
    await tester.pump(const Duration(seconds: 2));
    expect(find.byType(CircularProgressIndicator), findsNothing);
    expect(find.text(slowInternetText), findsOneWidget);

    await tester.tap(find.byKey(const Key('pageRetry')));
    await tester.pumpAndSettle();
    expect(find.text('Item 0000'), findsOneWidget);
  });

  testWidgets('a new search starts again from its first page; an older answer is dropped', (tester) async {
    final server = FakeServer(300)..delay = const Duration(seconds: 2);
    await tester.pumpWidget(list(server));
    await tester.pump(const Duration(seconds: 3));
    expect(find.text('Item 0000'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('pagedSearch')), 'Item 01');
    await tester.pump(const Duration(milliseconds: 350)); // the first search goes out
    await tester.enterText(find.byKey(const Key('pagedSearch')), 'Item 012');
    await tester.pump(const Duration(milliseconds: 350)); // the second, while the first waits
    await tester.pumpAndSettle();
    expect(server.asked.map((a) => a.$1).toList(), ['', 'Item 01', 'Item 012']);
    expect(find.text('Item 0120'), findsOneWidget);
    expect(find.text('Item 0100'), findsNothing, reason: 'the answer to "Item 01" came late and was dropped');
    await tester.scrollUntilVisible(find.byKey(const Key('pageEnd')), 300, scrollable: scrollable);
    expect(find.text('10 in all'), findsOneWidget);
  });

  testWidgets('Products reads its list a page at a time', (tester) async {
    final server = FakeServer(120);
    await tester.pumpWidget(ProviderScope(
      overrides: [productRepositoryProvider.overrideWithValue(Products(server))],
      child: const MaterialApp(home: ProductsScreen()),
    ));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('product-0')), findsOneWidget);
    await tester.scrollUntilVisible(find.byKey(const Key('pageEnd')), 2000, scrollable: scrollable);
    expect(find.text('120 in all'), findsOneWidget);
  });
}

class Products implements ProductRepository {
  Products(this.server);

  final FakeServer server;

  @override
  Future<ItemPage<MasterOption>> page(String query, {PageCursor? after, int size = pageSize}) async {
    final p = await server.load(query, after, size: size);
    return ItemPage([for (final s in p.items) MasterOption(id: int.parse(s.substring(5)), name: s, detail: 'Group')], p.next);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}
