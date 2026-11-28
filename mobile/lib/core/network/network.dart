import 'dart:async';
import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;
import 'package:http/io_client.dart';

/// What the app last saw of the internet: every Supabase call goes through [NetworkClient], which reports it.
enum NetState { online, slow, offline }

/// The internet as the last calls found it; the banner above every screen follows it.
final networkState = ValueNotifier<NetState>(NetState.online);

/// A Supabase call took longer than [NetworkClient.timeout].
class SlowNetworkException implements Exception {
  const SlowNetworkException();

  @override
  String toString() => 'The internet is too slow right now.';
}

/// The sockets the app keeps to the server: at most [maxConnectionsPerHost] at once (a burst of taps queues instead of
/// opening dozens), reused while busy (keep-alive) and closed after [idleTimeout]; connecting gives up after
/// [connectionTimeout]. The database's own connections are pooled on the server (PostgREST's pool behind the API).
http.Client pooledClient({int maxConnectionsPerHost = 6, Duration idleTimeout = const Duration(seconds: 15),
        Duration connectionTimeout = const Duration(seconds: 10)}) =>
    IOClient(HttpClient()
      ..maxConnectionsPerHost = maxConnectionsPerHost
      ..idleTimeout = idleTimeout
      ..connectionTimeout = connectionTimeout);

/// Every Supabase request (database, sign-in, functions) with a time limit, telling [networkState] how it went: a
/// request still waiting after [slowAfter] makes the state slow; one that cannot connect makes it offline; one that
/// answers makes it online again. No request (its answer read to the end) takes longer than [timeout].
///
/// The answer is read here, whole, and handed on with its length: Supabase sends answers compressed and in chunks,
/// without a Content-Length, and the database client decodes JSON on its background isolate only when the length says
/// it is large (over 10 KB). With it, a large answer is decoded off the screen's isolate; and the time limit covers
/// the whole answer, not only its first bytes.
class NetworkClient extends http.BaseClient {
  NetworkClient({http.Client? inner, this.slowAfter = const Duration(seconds: 8), this.timeout = const Duration(seconds: 25)})
      : _inner = inner ?? pooledClient();

  final http.Client _inner;
  final Duration slowAfter, timeout;

  @override
  Future<http.StreamedResponse> send(http.BaseRequest request) async {
    final slow = Timer(slowAfter, () {
      if (networkState.value == NetState.online) networkState.value = NetState.slow;
    });
    try {
      final (response, body) = await () async {
        final r = await _inner.send(request);
        return (r, await r.stream.toBytes());
      }()
          .timeout(timeout);
      networkState.value = NetState.online;
      return http.StreamedResponse(
        http.ByteStream.fromBytes(body),
        response.statusCode,
        contentLength: body.length,
        request: response.request,
        headers: response.headers,
        isRedirect: response.isRedirect,
        persistentConnection: response.persistentConnection,
        reasonPhrase: response.reasonPhrase,
      );
    } on TimeoutException {
      networkState.value = NetState.slow;
      throw const SlowNetworkException();
    } catch (e) {
      if (isNoInternet(e)) networkState.value = NetState.offline;
      rethrow;
    } finally {
      slow.cancel();
    }
  }

  @override
  void close() => _inner.close();
}

/// Could not reach the server at all: no connection, no DNS, the connection dropped or the secure link failed.
bool isNoInternet(Object e) {
  if (e is http.ClientException) return true;
  final text = '${e.runtimeType} $e';
  return text.contains('SocketException') ||
      text.contains('HandshakeException') ||
      text.contains('Failed host lookup') ||
      text.contains('Connection refused') ||
      text.contains('Connection reset') ||
      text.contains('Network is unreachable') ||
      text.contains('Connection closed');
}

/// The call gave up waiting.
bool isSlowNetwork(Object e) => e is SlowNetworkException || e is TimeoutException;

const noInternetText = 'No internet connection. Check Wi-Fi or mobile data and try again.';
const slowInternetText = 'The internet is too slow right now. Please try again.';
