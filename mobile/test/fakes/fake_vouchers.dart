import 'dart:async';

import 'package:manishee/core/paging.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

// The invoice server for Invoice Search's tests (test/invoice_search_test.dart, integration_test/invoice_scroll_test.dart).

final years = [
  FinancialYear(id: 2, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31)),
  FinancialYear(id: 1, start: DateTime(2025, 4, 1), end: DateTime(2026, 3, 31)),
];

/// [count] invoices of a year, the newest first, as voucher_page answers: INV-0001 is the oldest.
List<VoucherListItem> invoices(int count, {int year = 2, String party = 'Customer'}) => [
      for (var i = count; i >= 1; i--)
        VoucherListItem(
          id: year * 100000 + i,
          number: 'INV-${i.toString().padLeft(4, '0')}',
          date: DateTime(2026, 4, 1).add(Duration(days: i ~/ 3)),
          party: '$party ${i % 7}',
          net: 1000.0 + i,
          status: 0,
        ),
    ];

/// The server: pages of a year's invoices, after a cursor; each request can be held, failed or slowed.
class FakeVouchers implements VoucherRepository {
  FakeVouchers({Map<int, List<VoucherListItem>>? byYear}) : byYear = byYear ?? {2: invoices(120), 1: invoices(30, year: 1)};

  final Map<int, List<VoucherListItem>> byYear;
  final asked = <({int year, String query, PageCursor? after})>[];
  int running = 0, mostAtOnce = 0;

  /// What the next requests do (by their number, from 1): fail with an error, wait on a completer, or wait a while.
  final failWith = <int, Object>{};
  final holdOn = <int, Completer<void>>{};
  Duration delay = Duration.zero;

  @override
  Future<ItemPage<VoucherListItem>> page(VoucherType type, {required int yearId, String query = '', PageCursor? after, int size = pageSize}) async {
    asked.add((year: yearId, query: query, after: after));
    final n = asked.length;
    running++;
    if (running > mostAtOnce) mostAtOnce = running;
    try {
      if (holdOn[n] case final c?) await c.future;
      if (delay > Duration.zero) await Future<void>.delayed(delay);
      if (failWith.remove(n) case final e?) throw e;
      final q = query.toLowerCase();
      final all = [for (final v in byYear[yearId] ?? const <VoucherListItem>[]) if (q.isEmpty || v.number.toLowerCase().contains(q) || v.party.toLowerCase().contains(q)) v];
      final from = after == null ? 0 : all.indexWhere((v) => v.id == after.id) + 1;
      final rows = all.skip(from).take(size + 1).toList();
      return pageOf(rows, size, (last) => PageCursor('k${last.id}', last.id));
    } finally {
      running--;
    }
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}
