import 'dart:async';
import 'dart:isolate';

/// Rows from which work moves off the screen's isolate: below it, starting an isolate (a few milliseconds) costs more
/// than the work.
const backgroundThreshold = 300;

/// Work that grows with a company's data (parsing thousands of report rows, grouping a year's voucher lines, writing an
/// Excel file or a long PDF) on a background isolate, so the screen keeps scrolling and animating meanwhile. [size] is
/// the number of rows it works through; under [threshold] it runs here.
///
/// [work] is sent to the other isolate with everything it uses: it must not capture a widget's State, a BuildContext,
/// a Ref or a controller, only plain data (copy fields into local variables first).
Future<R> inBackground<R>(FutureOr<R> Function() work, {required int size, int threshold = backgroundThreshold}) =>
    size < threshold ? Future.sync(work) : Isolate.run(work);
