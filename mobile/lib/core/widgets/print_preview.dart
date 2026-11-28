import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:pdf/pdf.dart';
import 'package:printing/printing.dart';

import '../errors/error_message.dart';

/// The pages of a PDF as PNG images (sharp enough to zoom into).
typedef PdfRasterizer = Stream<Uint8List> Function(Uint8List pdf);

Stream<Uint8List> _raster(Uint8List pdf) async* {
  await for (final page in Printing.raster(pdf, dpi: 200)) {
    yield await page.toPng();
  }
}

/// Every print (vouchers, POS bills, reports): the document full screen first, to zoom into, then Print or Share.
Future<void> showPrintPreview(
  BuildContext context, {
  required String title,
  required Future<Uint8List> Function(PdfPageFormat format) build,
  PdfPageFormat format = PdfPageFormat.a4,
  PdfRasterizer? rasterize,
}) =>
    Navigator.of(context).push(MaterialPageRoute(
      builder: (_) => PrintPreviewScreen(title: title, build: build, format: format, rasterize: rasterize ?? _raster),
    ));

/// A PDF straight to the phone's share sheet (WhatsApp, mail, save to Files, ...), without the preview.
Future<void> sharePdfFile(BuildContext context, {required String title, required Future<Uint8List> Function() build}) async {
  final messenger = ScaffoldMessenger.of(context);
  try {
    final pdf = await build();
    await Printing.sharePdf(bytes: pdf, filename: '${pdfFileName(title)}.pdf');
  } catch (e) {
    messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
  }
}

/// [title] without the characters a file name cannot have.
String pdfFileName(String title) => title.replaceAll(RegExp(r'[\\/:*?"<>|]'), '-');

/// The document's pages, one under the other: pinch to zoom (up to 5x), double-tap to zoom in or back, +, - and Fit;
/// drag to move around. Print opens the phone's print screen; Share sends the PDF.
class PrintPreviewScreen extends StatefulWidget {
  const PrintPreviewScreen({super.key, required this.title, required this.build, required this.format, required this.rasterize});

  final String title;
  final Future<Uint8List> Function(PdfPageFormat format) build;
  final PdfPageFormat format;
  final PdfRasterizer rasterize;

  @override
  State<PrintPreviewScreen> createState() => _PrintPreviewScreenState();
}

class _PrintPreviewScreenState extends State<PrintPreviewScreen> {
  static const _min = 1.0, _max = 5.0;
  final _view = TransformationController();
  Uint8List? _pdf;
  final _pages = <Uint8List>[];
  Object? _error;
  bool _done = false;
  Offset _tap = Offset.zero;

  String get _fileName => pdfFileName(widget.title);

  @override
  void initState() {
    super.initState();
    _load();
  }

  @override
  void dispose() {
    _view.dispose();
    super.dispose();
  }

  Future<void> _load() async {
    try {
      final pdf = await widget.build(widget.format);
      if (!mounted) return;
      setState(() => _pdf = pdf);
      await for (final png in widget.rasterize(pdf)) {
        if (!mounted) return;
        setState(() => _pages.add(png));
      }
    } catch (e) {
      if (mounted) setState(() => _error = e);
    } finally {
      if (mounted) setState(() => _done = true);
    }
  }

  double get _scale => _view.value.getMaxScaleOnAxis();

  /// Zooms to [scale] about [focus] (the screen's centre unless given), within 1x-5x.
  void _zoomTo(double scale, {Offset? focus}) {
    final size = context.size ?? Size.zero;
    final f = focus ?? Offset(size.width / 2, size.height / 2);
    final target = scale.clamp(_min, _max);
    if (target == _min) {
      setState(() => _view.value = Matrix4.identity());
      return;
    }
    // The point under the focus stays under it.
    final scene = _view.toScene(f);
    setState(() => _view.value = Matrix4.identity()
      ..translateByDouble(f.dx - scene.dx * target, f.dy - scene.dy * target, 0, 1)
      ..scaleByDouble(target, target, 1, 1));
  }

  Future<void> _print() async {
    final pdf = _pdf;
    if (pdf == null) return;
    try {
      await Printing.layoutPdf(name: _fileName, format: widget.format, onLayout: (f) async => f == widget.format ? pdf : await widget.build(f));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  Future<void> _share() async {
    final pdf = _pdf;
    if (pdf == null) return;
    try {
      await Printing.sharePdf(bytes: pdf, filename: '$_fileName.pdf');
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
  }

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    final ready = _pdf != null;
    return Scaffold(
      backgroundColor: scheme.surfaceContainerHighest,
      appBar: AppBar(
        title: Text(widget.title, maxLines: 1, overflow: TextOverflow.ellipsis),
        actions: [
          IconButton(key: const Key('previewShare'), tooltip: 'Share', icon: const Icon(Icons.ios_share), onPressed: ready ? _share : null),
          IconButton(key: const Key('previewPrint'), tooltip: 'Print', icon: const Icon(Icons.print), onPressed: ready ? _print : null),
        ],
      ),
      body: _error != null
          ? Center(child: Padding(padding: const EdgeInsets.all(32), child: Text(errorMessage(_error!), textAlign: TextAlign.center)))
          : _pages.isEmpty
              ? Center(child: _done ? const Text('Nothing to show.') : const CircularProgressIndicator())
              : LayoutBuilder(
                  builder: (context, box) => GestureDetector(
                    onDoubleTapDown: (d) => _tap = d.localPosition,
                    onDoubleTap: () => _zoomTo(_scale > 1.2 ? 1 : 2.5, focus: _tap),
                    child: InteractiveViewer(
                      key: const Key('previewZoom'),
                      transformationController: _view,
                      minScale: _min,
                      maxScale: _max,
                      constrained: false,
                      boundaryMargin: const EdgeInsets.all(40),
                      onInteractionEnd: (_) => setState(() {}),
                      child: SizedBox(
                        width: box.maxWidth,
                        child: Column(children: [
                          for (final (i, png) in _pages.indexed)
                            Padding(
                              padding: const EdgeInsets.fromLTRB(12, 12, 12, 0),
                              child: DecoratedBox(
                                decoration: BoxDecoration(color: Colors.white, boxShadow: [BoxShadow(color: Colors.black.withValues(alpha: .15), blurRadius: 6)]),
                                child: Image.memory(png, key: Key('previewPage-$i'), width: box.maxWidth - 24, fit: BoxFit.fitWidth, gaplessPlayback: true),
                              ),
                            ),
                          if (!_done) const Padding(padding: EdgeInsets.all(16), child: CircularProgressIndicator()),
                          const SizedBox(height: 88),
                        ]),
                      ),
                    ),
                  ),
                ),
      floatingActionButton: _pages.isEmpty
          ? null
          : Material(
              elevation: 4,
              borderRadius: BorderRadius.circular(28),
              color: scheme.surface,
              child: Row(mainAxisSize: MainAxisSize.min, children: [
                IconButton(key: const Key('zoomOut'), tooltip: 'Zoom out', icon: const Icon(Icons.zoom_out), onPressed: _scale > _min ? () => _zoomTo(_scale / 1.5) : null),
                Text('${(_scale * 100).round()}%', key: const Key('zoomLevel')),
                IconButton(key: const Key('zoomIn'), tooltip: 'Zoom in', icon: const Icon(Icons.zoom_in), onPressed: _scale < _max ? () => _zoomTo(_scale * 1.5) : null),
                TextButton(key: const Key('zoomFit'), onPressed: _scale == _min ? null : () => _zoomTo(_min), child: const Text('Fit')),
                if (_pages.length > 1) Padding(padding: const EdgeInsets.only(right: 12), child: Text('${_pages.length} pages')),
              ]),
            ),
      floatingActionButtonLocation: FloatingActionButtonLocation.centerFloat,
    );
  }
}
