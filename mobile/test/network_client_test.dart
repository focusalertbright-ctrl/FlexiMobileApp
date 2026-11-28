import 'dart:async';
import 'dart:convert';
import 'dart:io';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:manishee/core/network/network.dart';

// The app's HTTP client (core/network/network.dart): every Supabase request goes through it.

/// An answer sent as Supabase sends it: compressed and in chunks, so with no Content-Length.
http.StreamedResponse chunked(List<int> bytes, {Stream<List<int>>? stream}) => http.StreamedResponse(
      stream ?? Stream.fromIterable([for (var i = 0; i < bytes.length; i += 4096) bytes.sublist(i, i + 4096 > bytes.length ? bytes.length : i + 4096)]),
      200,
      headers: {'content-type': 'application/json; charset=utf-8', 'transfer-encoding': 'chunked'},
    );

void main() {
  test('a large chunked answer is handed on with its length, so it is decoded off the screen\'s isolate', () async {
    final rows = jsonEncode([for (var i = 0; i < 3000; i++) {'id': i, 'number': 'INV-$i', 'party': 'Customer $i', 'net': i * 10.5}]);
    final client = NetworkClient(inner: MockClient.streaming((request, body) async => chunked(utf8.encode(rows))));
    final streamed = await client.send(http.Request('POST', Uri.parse('https://x.supabase.co/rest/v1/rpc/voucher_page')));
    expect(streamed.contentLength, utf8.encode(rows).length);
    // What the database client reads: http.Response.fromStream, then "contentLength > 10000" to decode on its isolate.
    final response = await http.Response.fromStream(streamed);
    expect(response.contentLength, greaterThan(10000));
    expect((jsonDecode(response.body) as List).length, 3000);
  });

  test('an answer that stops halfway is cut at the time limit (headers alone are not enough)', () async {
    final stalled = StreamController<List<int>>();
    stalled.add(utf8.encode('[{"id": 1},'));
    final client = NetworkClient(
      inner: MockClient.streaming((request, body) async => chunked(const [], stream: stalled.stream)),
      timeout: const Duration(milliseconds: 300),
      slowAfter: const Duration(milliseconds: 100),
    );
    await expectLater(client.get(Uri.parse('https://x.supabase.co/rest/v1/rpc/report_ledger')), throwsA(isA<SlowNetworkException>()));
    expect(networkState.value, NetState.slow);
    await stalled.close();
  });

  test('a connection dropped halfway through the answer reads as no internet', () async {
    final dropping = StreamController<List<int>>();
    final client = NetworkClient(inner: MockClient.streaming((request, body) async => chunked(const [], stream: dropping.stream)));
    final call = client.get(Uri.parse('https://x.supabase.co/rest/v1/rpc/report_ledger'));
    dropping.add(utf8.encode('[{"id": 1},'));
    dropping.addError(const SocketException('Connection reset by peer'));
    await expectLater(call, throwsA(isA<SocketException>()));
    expect(networkState.value, NetState.offline);
    await dropping.close();
  });

  test('a burst of 30 requests uses at most 6 connections at once, each answered', () async {
    // A real server on this computer, counting the connections it has open at the same time.
    final server = await HttpServer.bind(InternetAddress.loopbackIPv4, 0);
    server.listen((request) async {
      await Future<void>.delayed(const Duration(milliseconds: 60)); // a query taking a moment
      request.response
        ..headers.contentType = ContentType.json
        ..write('{"ok": true}');
      await request.response.close();
    });
    var most = 0;
    final watch = Timer.periodic(const Duration(milliseconds: 2), (_) {
      final open = server.connectionsInfo().total;
      if (open > most) most = open;
    });
    final client = NetworkClient(inner: pooledClient(maxConnectionsPerHost: 6));
    final uri = Uri.parse('http://127.0.0.1:${server.port}/rest/v1/rpc/master_page');
    final answers = await Future.wait([for (var i = 0; i < 30; i++) client.get(uri)]);
    watch.cancel();
    expect(answers.every((r) => r.statusCode == 200), isTrue);
    expect(most, inInclusiveRange(1, 6), reason: 'the rest waited for a free connection, and connections were reused');
    client.close();
    await server.close(force: true);
  });
}
