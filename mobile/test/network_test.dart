import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:manishee/core/errors/error_message.dart';
import 'package:manishee/core/network/network.dart';
import 'package:manishee/core/network/network_banner.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

void main() {
  setUp(() => networkState.value = NetState.online);

  group('every Supabase call is timed and reported', () {
    test('cannot connect: offline, and the error goes on', () async {
      final client = NetworkClient(inner: MockClient((_) => throw http.ClientException('SocketException: Failed host lookup')));
      await expectLater(client.get(Uri.parse('https://x.supabase.co/rest/v1/t')), throwsA(isA<http.ClientException>()));
      expect(networkState.value, NetState.offline);
    });

    test('too long: slow, and a clear error instead of waiting for ever', () async {
      final client = NetworkClient(
        inner: MockClient((_) => Future.delayed(const Duration(milliseconds: 300), () => http.Response('[]', 200))),
        slowAfter: const Duration(milliseconds: 50),
        timeout: const Duration(milliseconds: 150),
      );
      await expectLater(client.get(Uri.parse('https://x.supabase.co/rest/v1/t')), throwsA(isA<SlowNetworkException>()));
      expect(networkState.value, NetState.slow);
    });

    test('an answer: online again', () async {
      networkState.value = NetState.offline;
      final client = NetworkClient(inner: MockClient((_) async => http.Response('[]', 200)));
      expect((await client.get(Uri.parse('https://x.supabase.co/rest/v1/t'))).statusCode, 200);
      expect(networkState.value, NetState.online);
    });
  });

  test('the messages say what is wrong with the internet', () {
    expect(errorMessage(http.ClientException('SocketException: Network is unreachable')), noInternetText);
    expect(errorMessage(const SlowNetworkException()), slowInternetText);
    expect(errorMessage(TimeoutException('x')), slowInternetText);
    expect(errorMessage(AuthRetryableFetchException(message: 'ClientException with SocketException')), noInternetText);
    expect(errorMessage(AuthRetryableFetchException(message: 'Service unavailable', statusCode: '503')), contains('server is not answering'));
    expect(errorMessage(const AuthException('Invalid login credentials')), 'Invalid login credentials');
  });

  testWidgets('the banner: shown while offline, Retry brings the app back when the server answers', (tester) async {
    var up = false;
    var back = 0;
    await tester.pumpWidget(MaterialApp(
      builder: (context, child) => NetworkBanner(check: () async => up, onBack: () => back++, child: child!),
      home: const Scaffold(body: Text('screen')),
    ));
    expect(find.byKey(const Key('bannerOffline')), findsNothing);

    networkState.value = NetState.offline;
    await tester.pump();
    expect(find.byKey(const Key('bannerOffline')), findsOneWidget);
    expect(find.text('screen'), findsOneWidget, reason: 'the screen stays under the banner');

    await tester.tap(find.text('Retry'));
    await tester.pump();
    expect(find.byKey(const Key('bannerOffline')), findsOneWidget, reason: 'still no answer');

    up = true;
    await tester.tap(find.text('Retry'));
    await tester.pump();
    expect(find.byKey(const Key('bannerOffline')), findsNothing);
    expect(back, 1);

    networkState.value = NetState.slow;
    await tester.pump();
    expect(find.byKey(const Key('bannerSlow')), findsOneWidget);
    networkState.value = NetState.online;
    await tester.pump();
  });

  testWidgets('a failed load says so at once: no retries behind a spinner', (tester) async {
    final failing = FutureProvider<String>((ref) => throw http.ClientException('SocketException: Failed host lookup'));
    await tester.pumpWidget(ProviderScope(
      retry: (_, _) => null,
      child: MaterialApp(
        home: Consumer(builder: (context, ref, _) => switch (ref.watch(failing)) {
              AsyncError(:final error) => Text(errorMessage(error)),
              _ => const CircularProgressIndicator(),
            }),
      ),
    ));
    await tester.pump();
    await tester.pump();
    expect(find.text(noInternetText), findsOneWidget);
  });
}
