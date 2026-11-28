import 'dart:convert';
import 'dart:io';
import 'dart:math';

import 'package:integration_test/integration_test_driver.dart';

// The frame report of an on-device test (integration_test/invoice_scroll_test.dart): every frame's build and raster
// time, written to build/invoice_scroll.frames.json. The app's own work (build) must fit a 120 Hz screen: its 90th
// percentile within 8.3 ms. Drawing (raster) is judged at the rate the phone ran (its automatic mode keeps a scroll
// with no finger on it at 60 Hz, and the GPU clocks for that): its 90th percentile within that frame, and no more
// than 1% of frames over twice it.

double percentile(List<double> v, double p) {
  if (v.isEmpty) return 0;
  final s = [...v]..sort();
  return s[min(s.length - 1, (p / 100 * s.length).floor())];
}

Future<void> main() => integrationDriver(
      responseDataCallback: (data) async {
        final r = data?['invoice_scroll'];
        if (r is! Map) throw StateError('No frame report came back from the phone.');
        final build = [for (final v in r['build'] as List) (v as num).toDouble()];
        final raster = [for (final v in r['raster'] as List) (v as num).toDouble()];
        final rate = (r['refreshRate'] as num?)?.toDouble() ?? 60;
        const buildBudget = 1000 / 120;
        final budget = 1000 / (rate > 0 ? rate : 60);
        final slow = [for (var i = 0; i < build.length; i++) if (build[i] > 2 * budget || raster[i] > 2 * budget) i].length;
        final report = {
          'refreshRate': rate,
          'budgetMs': budget,
          'buildBudgetMs': buildBudget,
          'frames': build.length,
          'seconds': r['seconds'],
          'framesPerSecond': build.length / ((r['seconds'] as num?)?.toDouble() ?? 1),
          'build': {'p50': percentile(build, 50), 'p90': percentile(build, 90), 'p99': percentile(build, 99), 'worst': build.isEmpty ? 0 : build.reduce(max)},
          'raster': {'p50': percentile(raster, 50), 'p90': percentile(raster, 90), 'p99': percentile(raster, 99), 'worst': raster.isEmpty ? 0 : raster.reduce(max)},
          'framesOverTwiceBudget': slow,
        };
        await Directory('build').create(recursive: true);
        await File('build/invoice_scroll.frames.json').writeAsString(const JsonEncoder.withIndent(' ').convert({...report, 'all': r}));
        // ignore: avoid_print
        print('Invoice scroll: ${jsonEncode(report)}');
        final problems = [
          if (percentile(build, 90) > buildBudget) 'build 90th percentile ${percentile(build, 90).toStringAsFixed(2)} ms > ${buildBudget.toStringAsFixed(1)} ms (120 Hz)',
          if (percentile(raster, 90) > budget) 'raster 90th percentile ${percentile(raster, 90).toStringAsFixed(2)} ms > ${budget.toStringAsFixed(1)} ms',
          if (slow > build.length / 100) '$slow of ${build.length} frames over ${(2 * budget).toStringAsFixed(1)} ms',
        ];
        if (problems.isNotEmpty) throw StateError('Frames missed the budget: ${problems.join('; ')}');
      },
    );
