import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:pdf/pdf.dart';

import '../../../core/errors/error_message.dart';
import '../../company/application/company_providers.dart';
import '../../masters/data/bank_repository.dart';
import '../../pos/pos_receipt_pdf.dart';
import '../../pos/pos_repository.dart';
import '../application/voucher_providers.dart';
import '../domain/printed_voucher.dart';
import '../domain/voucher_types.dart';
import 'estimation_paper.dart';
import 'voucher_pdf.dart';
import '../../../core/widgets/print_preview.dart';

/// Print a stored voucher: the system print screen (print, save as PDF, share).
Future<void> printVoucher(BuildContext context, WidgetRef ref, VoucherType type, int id) => _voucherDocument(context, ref, type, id, share: false);

/// A stored voucher's print layout as a PDF, straight to the phone's share sheet.
Future<void> shareVoucher(BuildContext context, WidgetRef ref, VoucherType type, int id) => _voucherDocument(context, ref, type, id, share: true);

/// A stored voucher as it prints: its data, its PDF builder and the paper (null when the voucher is gone).
Future<({PrintedVoucher voucher, Future<Uint8List> Function() build, PosPaper paper})?> voucherDocument(WidgetRef ref, VoucherType type, int id) async {
  final v = await ref.read(voucherRepositoryProvider).printData(type, id);
  if (v == null) return null;
  // The A4 Sales Invoice carries the bank customers pay into (Masters > Banks); without it, it still prints.
  final bank = type == VoucherTypes.salesInvoice ? await ref.read(bankRepositoryProvider).invoiceBank().then<Bank?>((b) => b, onError: (_) => null) : null;
  // An Estimation on the paper chosen on this phone (More › Settings › Estimation print): a thermal roll or A4.
  final paper = type == VoucherTypes.estimation ? await ref.read(estimationPaperProvider.notifier).load() : PosPaper.a4;
  final logo = await logoForPrint(ref, pos: type == VoucherTypes.pos);
  Future<Uint8List> build() => paper.thermal
      ? posReceiptPdf(v, paper, heading: 'ESTIMATE', numberLabel: 'Estimate No', closing: '', logo: logo)
      : voucherPdf(type, v, bank: bank, logo: logo);
  return (voucher: v, build: build, paper: paper);
}

Future<void> _voucherDocument(BuildContext context, WidgetRef ref, VoucherType type, int id, {required bool share}) async {
  final messenger = ScaffoldMessenger.of(context);
  try {
    final doc = await voucherDocument(ref, type, id);
    if (doc == null) {
      messenger.showSnackBar(SnackBar(content: Text('${type.title} not found. It may have been deleted.')));
      return;
    }
    final (v, build, paper) = (doc.voucher, doc.build, doc.paper);
    final title = '${v.title} ${v.number}';
    if (!context.mounted) return;
    if (share) return await sharePdfFile(context, title: title, build: build);
    // Full screen first, to zoom into; Print or Share from there.
    await showPrintPreview(context, title: title, format: paper.thermal ? posRollFormat(paper) : PdfPageFormat.a4, build: (_) => build());
  } catch (e) {
    messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
  }
}

/// The vouchers being deleted now (type, id): a second tap on Delete while one is asked or sent does nothing.
final _deleting = <(int, int)>{};

/// Ask, then delete a stored voucher. True when it was deleted.
Future<bool> deleteVoucher(BuildContext context, WidgetRef ref, VoucherType type, int id, String number) async {
  if (!_deleting.add((type.index, id))) return false;
  try {
    return await _deleteVoucher(context, ref, type, id, number);
  } finally {
    _deleting.remove((type.index, id));
  }
}

Future<bool> _deleteVoucher(BuildContext context, WidgetRef ref, VoucherType type, int id, String number) async {
  final messenger = ScaffoldMessenger.of(context);
  final yes = await showDialog<bool>(
    context: context,
    builder: (c) => AlertDialog(
      title: Text('Delete ${type.title} $number?'),
      content: const Text('It cannot be brought back.'),
      actions: [
        TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('No')),
        FilledButton(
          style: FilledButton.styleFrom(backgroundColor: Theme.of(c).colorScheme.error),
          onPressed: () => Navigator.pop(c, true),
          child: const Text('Delete'),
        ),
      ],
    ),
  );
  if (yes != true) return false;
  try {
    final r = await ref.read(voucherRepositoryProvider).delete(type, id);
    messenger.showSnackBar(SnackBar(content: Text(r.ok ? '${type.title} $number deleted' : r.summary)));
    return r.ok;
  } catch (e) {
    messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
    return false;
  }
}
