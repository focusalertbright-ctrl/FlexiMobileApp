import 'dart:ui';

import 'package:flutter/material.dart';
import 'package:flutter/scheduler.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:integration_test/integration_test.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:manishee/features/transactions/presentation/voucher_list_screen.dart';

import '../test/fakes/fake_vouchers.dart';

// Invoice Search on a real phone (H2 / I4): 5,000 invoices scrolled through at a fast flick's speed while every frame
// the engine draws is timed (FrameTiming: its build and raster time). The driver (test_driver/perf_driver.dart) fails
// the run when frames miss the budget. Run on a connected phone, in profile mode (debug-mode timings mean nothing):
//   flutter drive --profile --no-dds --driver=test_driver/perf_driver.dart --target=integration_test/invoice_scroll_test.dart
//       --android-project-arg=kotlin.incremental=false -d <device>
// Keep the phone's screen on for the minute it runs. The invoices come from the test's own server (no sign-in, no
// network): the list's own cost is what is timed.

void main() {
  final binding = IntegrationTestWidgetsFlutterBinding.ensureInitialized();

  testWidgets('5,000 invoices scroll top to bottom within the frame budget', (tester) async {
    final repo = FakeVouchers(byYear: {2: invoices(5000)});
    await tester.pumpWidget(ProviderScope(
      retry: (_, _) => null,
      overrides: [
        voucherRepositoryProvider.overrideWithValue(repo),
        accessProvider.overrideWith((ref) async => Access.everything),
        workingYearProvider.overrideWith((ref) async => WorkingYear(years: years, currentId: 2)),
      ],
      child: const MaterialApp(home: VoucherListScreen(type: VoucherTypes.salesInvoice)),
    ));
    await tester.pumpAndSettle();
    final list = find.descendant(of: find.byKey(const Key('pagedList')), matching: find.byType(Scrollable));
    final position = tester.state<ScrollableState>(list).position;

    // Every frame the engine draws while scrolling, as a user would see them (not only frames the test asks for).
    final frames = <FrameTiming>[];
    void collect(List<FrameTiming> t) => frames.addAll(t);
    binding.framePolicy = LiveTestWidgetsFlutterBindingFramePolicy.benchmarkLive;
    SchedulerBinding.instance.addTimingsCallback(collect);
    final started = DateTime.now();
    // Down through the year at a fast flick's speed (5,000 px a second), the pages loading ahead as it goes; then back
    // up to the top.
    for (var i = 0; i < 6; i++) {
      await position.animateTo(position.pixels + 20000, duration: const Duration(seconds: 4), curve: Curves.linear);
      await Future<void>.delayed(const Duration(milliseconds: 300));
    }
    await position.animateTo(0, duration: const Duration(seconds: 6), curve: Curves.easeOut);
    final scrolled = DateTime.now().difference(started);
    await Future<void>.delayed(const Duration(seconds: 2)); // the engine reports timings in batches
    SchedulerBinding.instance.removeTimingsCallback(collect);
    binding.framePolicy = LiveTestWidgetsFlutterBindingFramePolicy.fadePointers;

    double ms(Duration d) => d.inMicroseconds / 1000;
    binding.reportData = {
      'invoice_scroll': {
        'seconds': scrolled.inMilliseconds / 1000,
        'refreshRate': PlatformDispatcher.instance.views.first.display.refreshRate,
        'build': [for (final f in frames) ms(f.buildDuration)],
        'raster': [for (final f in frames) ms(f.rasterDuration)],
        'total': [for (final f in frames) ms(f.totalSpan)],
      },
    };

    expect(frames, isNotEmpty);
    expect(repo.mostAtOnce, 1);
    expect(repo.asked.length, greaterThan(20), reason: 'pages were read as the list was scrolled');
    expect(tester.takeException(), isNull);
  });
}
