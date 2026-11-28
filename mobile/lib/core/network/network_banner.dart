import 'dart:async';

import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;

import '../config/env.dart';
import 'network.dart';

/// Whether the server answers now (Supabase Auth's health check); [networkState] follows the answer.
Future<bool> checkServer(http.Client client) async {
  try {
    final r = await client.get(Uri.parse('${Env.supabaseUrl}/auth/v1/health'), headers: {'apikey': Env.supabasePublishableKey});
    return r.statusCode < 500;
  } catch (_) {
    return false;
  }
}

/// Above every screen while the internet is out or slow: says so, re-checks every 10 seconds (and on Retry) and goes
/// away once the server answers, calling [onBack] so what failed meanwhile loads again.
class NetworkBanner extends StatefulWidget {
  const NetworkBanner({super.key, required this.child, this.onBack, this.check});

  final Widget child;
  final VoidCallback? onBack;

  /// The re-check (tests give their own).
  final Future<bool> Function()? check;

  @override
  State<NetworkBanner> createState() => _NetworkBannerState();
}

class _NetworkBannerState extends State<NetworkBanner> {
  Timer? _again;
  bool _checking = false;
  late final http.Client _client = NetworkClient(timeout: const Duration(seconds: 10), slowAfter: const Duration(seconds: 6));

  @override
  void initState() {
    super.initState();
    networkState.addListener(_changed);
    _changed();
  }

  @override
  void dispose() {
    networkState.removeListener(_changed);
    _again?.cancel();
    _client.close();
    super.dispose();
  }

  void _changed() {
    if (!mounted) return;
    setState(() {});
    if (networkState.value == NetState.online) {
      _again?.cancel();
      _again = null;
    } else {
      _again ??= Timer.periodic(const Duration(seconds: 10), (_) => _retry());
    }
  }

  Future<void> _retry() async {
    if (_checking) return;
    final wasDown = networkState.value != NetState.online;
    setState(() => _checking = true);
    final up = await (widget.check?.call() ?? checkServer(_client));
    if (!mounted) return;
    setState(() => _checking = false);
    if (up) {
      networkState.value = NetState.online;
      if (wasDown) widget.onBack?.call();
    }
  }

  @override
  Widget build(BuildContext context) {
    final state = networkState.value;
    if (state == NetState.online) return widget.child;
    final scheme = Theme.of(context).colorScheme;
    final offline = state == NetState.offline;
    final (background, foreground) = offline ? (scheme.error, scheme.onError) : (const Color(0xFFB45309), Colors.white);
    return Column(children: [
      Material(
        key: Key(offline ? 'bannerOffline' : 'bannerSlow'),
        color: background,
        child: SafeArea(
          bottom: false,
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 6, 8, 6),
            child: Row(children: [
              Icon(offline ? Icons.wifi_off : Icons.network_check, color: foreground, size: 20),
              const SizedBox(width: 12),
              Expanded(
                child: Text(
                  offline ? 'No internet connection. Check Wi-Fi or mobile data.' : 'The internet is slow. Still trying…',
                  style: TextStyle(color: foreground, fontWeight: FontWeight.w600),
                ),
              ),
              _checking
                  ? Padding(padding: const EdgeInsets.all(12), child: SizedBox.square(dimension: 16, child: CircularProgressIndicator(strokeWidth: 2, color: foreground)))
                  : TextButton(onPressed: _retry, style: TextButton.styleFrom(foregroundColor: foreground), child: const Text('Retry')),
            ]),
          ),
        ),
      ),
      // The screens below no longer reach under the status bar: the banner holds it.
      Expanded(child: MediaQuery.removePadding(context: context, removeTop: true, child: widget.child)),
    ]);
  }
}
