import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../../core/errors/error_message.dart';
import '../../core/supabase/company_scoped_db.dart';
import '../../core/supabase/rpc_result.dart';
import '../../core/supabase/supabase_providers.dart';
import '../company/application/company_providers.dart';
import '../transactions/application/voucher_providers.dart';
import '../transactions/domain/voucher_types.dart';
import '../transactions/presentation/voucher_actions.dart';

/// The voucher types a mail can go to the party of (More › Company › E-mail settings).
const mailVoucherTypes = [
  VoucherTypes.salesInvoice,
  VoucherTypes.estimation,
  VoucherTypes.deliveryNote,
  VoucherTypes.salesReturn,
  VoucherTypes.receipt,
  VoucherTypes.purchaseBill,
  VoucherTypes.purchaseReturn,
  VoucherTypes.payment,
];

const defaultMailSubject = '{type} {number} from {company}';
const defaultMailBody = 'Dear {customer},\n\nPlease find attached {type} {number} dated {date} for {amount}.\n\nThank you,\n{company}';

/// A voucher type's e-mail settings (fl_emailprintsettings; supabase/migrations/20270130000100_voucher_mail.sql).
class VoucherMailSetting {
  const VoucherMailSetting({
    required this.type,
    this.from = '',
    this.active = false,
    this.ask = true,
    this.subject = '',
    this.body = '',
    this.hasPassword = false,
  });

  factory VoucherMailSetting.fromJson(Map<String, dynamic> j) => VoucherMailSetting(
        type: (j['type'] as num).toInt(),
        from: '${j['from'] ?? ''}',
        active: j['active'] == true,
        ask: j['ask'] != false,
        subject: '${j['subject'] ?? ''}',
        body: '${j['body'] ?? ''}',
        hasPassword: j['hasPassword'] == true,
      );

  final int type;
  final String from, subject, body;

  /// On: mails go for this type. [ask]: "Do you want to send a mail to the customer?" after saving; off: sent at once.
  final bool active, ask, hasPassword;

  bool get ready => active && from.isNotEmpty && hasPassword;
}

/// A mail not sent (said No, no address, or it failed), to send later.
class OpenMail {
  OpenMail.fromJson(Map<String, dynamic> j)
      : id = (j['id'] as num).toInt(),
        type = (j['type'] as num).toInt(),
        voucherId = (j['voucherId'] as num).toInt(),
        number = '${j['number'] ?? ''}',
        party = '${j['party'] ?? ''}',
        date = DateTime.tryParse('${j['date']}') ?? DateTime.now(),
        net = (j['net'] as num?)?.toDouble() ?? 0,
        to = '${j['to'] ?? ''}',
        failed = (j['status'] as num?)?.toInt() == 2,
        error = '${j['error'] ?? ''}';

  final int id, type, voucherId;
  final String number, party, to, error;
  final DateTime date;
  final double net;
  final bool failed;

  VoucherType? get voucherType => mailVoucherTypes.where((t) => t.index == type).firstOrNull;
}

class VoucherMailRepository {
  VoucherMailRepository(this._client, this._db);

  final SupabaseClient _client;
  final CompanyScopedDb _db;

  Future<Map<int, VoucherMailSetting>> settings() async => {
        for (final r in await _db.rpc<dynamic>('voucher_mail_settings') as List)
          for (final s in [VoucherMailSetting.fromJson(Map<String, dynamic>.from(r as Map))]) s.type: s,
      };

  Future<RpcResult> save(VoucherMailSetting s, String password) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_voucher_mail_setting', params: {
        'p_type': s.type,
        'p_from': s.from,
        'p_password': password,
        'p_active': s.active,
        'p_ask': s.ask,
        'p_subject': s.subject,
        'p_body': s.body,
      }));

  Future<RpcResult> later(VoucherType type, int id, String to) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('voucher_mail_later', params: {'p_type': type.index, 'p_id': id, 'p_to': to}));

  Future<List<OpenMail>> open() async => [
        for (final r in await _db.rpc<dynamic>('voucher_mails_open') as List) OpenMail.fromJson(Map<String, dynamic>.from(r as Map)),
      ];

  Future<void> dismiss(int mailId) => _db.rpc<dynamic>('voucher_mail_dismiss', params: {'p_mail_id': mailId});

  /// Sends through the voucher-mail Edge Function: (ok, message).
  Future<(bool, String)> _invoke(Map<String, dynamic> body) async {
    try {
      final r = await _client.functions.invoke('voucher-mail', body: {'companyId': _db.companyId, ...body});
      final m = r.data is Map ? r.data as Map : const {};
      return (m['ok'] == true, '${m['message'] ?? ''}');
    } on FunctionException catch (e) {
      final m = e.details is Map ? e.details as Map : const {};
      return (false, '${m['message'] ?? 'The mail was not sent (${e.status}).'}');
    }
  }

  Future<(bool, String)> send(VoucherType type, int id, String to, List<int> pdf, String fileName) =>
      _invoke({'type': type.index, 'id': id, 'to': to.trim(), 'pdf': base64Encode(pdf), 'fileName': fileName});

  Future<(bool, String)> test(int type) => _invoke({'type': type, 'test': true});
}

final voucherMailRepositoryProvider =
    Provider((ref) => VoucherMailRepository(ref.watch(supabaseClientProvider), ref.watch(companyDbProvider)));
final voucherMailSettingsProvider = FutureProvider.autoDispose((ref) => ref.watch(voucherMailRepositoryProvider).settings());
final openMailsProvider = FutureProvider.autoDispose((ref) => ref.watch(voucherMailRepositoryProvider).open());

final _emailPattern = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$');

/// The type's settings when mails are on for it, else null.
Future<VoucherMailSetting?> mailSettingFor(WidgetRef ref, VoucherType type) async {
  try {
    final s = (await ref.read(voucherMailRepositoryProvider).settings())[type.index];
    return s != null && s.ready ? s : null;
  } catch (_) {
    return null;
  }
}

/// Builds the voucher's PDF and mails it to [to]; a snack bar says how it went. True when sent.
Future<bool> sendVoucherMail(ScaffoldMessengerState messenger, WidgetRef ref, VoucherType type, int id, String to) async {
  final repo = ref.read(voucherMailRepositoryProvider);
  try {
    final doc = await voucherDocument(ref, type, id);
    if (doc == null) {
      messenger.showSnackBar(SnackBar(content: Text('${type.title} not found. It may have been deleted.')));
      return false;
    }
    final bytes = await doc.build();
    final name = '${doc.voucher.title} ${doc.voucher.number}.pdf'.replaceAll(RegExp(r'[\\/:*?"<>|]+'), '-');
    final (ok, message) = await repo.send(type, id, to, bytes, name);
    messenger.showSnackBar(SnackBar(
      content: Text(ok ? 'Mail sent to $to' : '$message\nKept in More › Mails not sent.'),
      duration: Duration(seconds: ok ? 3 : 6),
    ));
    return ok;
  } catch (e) {
    // Not sent: the voucher keeps an open mail, to send later.
    try {
      await repo.later(type, id, to);
    } catch (_) {}
    messenger.showSnackBar(SnackBar(content: Text('${errorMessage(e)}\nKept in More › Mails not sent.'), duration: const Duration(seconds: 6)));
    return false;
  }
}

/// The address to mail to: "Do you want to send a mail to the customer?" (or a plain Send when [asked] is false), the
/// party's e-mail filled in. The typed address, or null for Not now.
Future<String?> askMailAddress(BuildContext context, {required String title, required String initial, bool asked = true, String party = 'customer'}) =>
    showDialog<String>(
      context: context,
      barrierDismissible: false,
      builder: (_) => _MailDialog(title: title, initial: initial, asked: asked, party: party),
    );

class _MailDialog extends StatefulWidget {
  const _MailDialog({required this.title, required this.initial, required this.asked, required this.party});

  final String title, initial, party;
  final bool asked;

  @override
  State<_MailDialog> createState() => _MailDialogState();
}

class _MailDialogState extends State<_MailDialog> {
  late final _to = TextEditingController(text: widget.initial);
  String? _error;

  void _send() {
    final to = _to.text.trim();
    if (!_emailPattern.hasMatch(to)) return setState(() => _error = 'Enter a valid e-mail address');
    Navigator.pop(context, to);
  }

  @override
  Widget build(BuildContext context) => AlertDialog(
        key: const Key('mailAfterSave'),
        icon: const Icon(Icons.forward_to_inbox_outlined),
        title: Text(widget.title),
        content: Column(mainAxisSize: MainAxisSize.min, crossAxisAlignment: CrossAxisAlignment.start, children: [
          if (widget.asked) Text('Do you want to send a mail to the ${widget.party}?'),
          const SizedBox(height: 12),
          TextField(
            key: const Key('mailTo'),
            controller: _to,
            keyboardType: TextInputType.emailAddress,
            autofocus: widget.initial.isEmpty,
            decoration: InputDecoration(labelText: 'To', border: const OutlineInputBorder(), isDense: true, errorText: _error),
            onSubmitted: (_) => _send(),
          ),
        ]),
        actions: [
          TextButton(key: const Key('mailNo'), onPressed: () => Navigator.pop(context), child: Text(widget.asked ? 'No' : 'Cancel')),
          FilledButton.icon(key: const Key('mailYes'), onPressed: _send, icon: const Icon(Icons.send, size: 18), label: const Text('Send')),
        ],
      );
}

/// After a new voucher is saved: when mails are on for its type, ask (or send at once, as set). Not sent is kept
/// as an open mail of the voucher (More › Mails not sent).
Future<void> offerVoucherMail(BuildContext context, WidgetRef ref, VoucherType type, int id, String number) async {
  final setting = await mailSettingFor(ref, type);
  if (setting == null || !context.mounted) return;
  final messenger = ScaffoldMessenger.of(context);
  final repo = ref.read(voucherMailRepositoryProvider);
  String email = '';
  try {
    email = (await ref.read(voucherRepositoryProvider).printData(type, id))?.party?.email.trim() ?? '';
  } catch (_) {}
  String? to;
  if (setting.ask || !_emailPattern.hasMatch(email)) {
    if (!context.mounted) return;
    to = await askMailAddress(context, title: '${type.title} $number', initial: email, party: type.partyLabel.toLowerCase());
  } else {
    to = email;
  }
  if (to == null) {
    try {
      await repo.later(type, id, email);
      messenger.showSnackBar(const SnackBar(content: Text('Mail not sent: kept in More › Mails not sent.')));
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text(errorMessage(e))));
    }
    return;
  }
  messenger.showSnackBar(SnackBar(content: Text('Sending mail to $to…'), duration: const Duration(seconds: 20)));
  await sendVoucherMail(messenger, ref, type, id, to);
}

/// A stored voucher's Send e-mail (form, register): the address asked, the party's filled in.
Future<void> mailVoucher(BuildContext context, WidgetRef ref, VoucherType type, int id, String number, {String initial = ''}) async {
  final messenger = ScaffoldMessenger.of(context);
  final setting = await mailSettingFor(ref, type);
  if (setting == null) {
    messenger.showSnackBar(SnackBar(content: Text('E-mail is not set up for ${type.title} (More › Company › E-mail settings).')));
    return;
  }
  var email = initial;
  if (email.isEmpty) {
    try {
      email = (await ref.read(voucherRepositoryProvider).printData(type, id))?.party?.email.trim() ?? '';
    } catch (_) {}
  }
  if (!context.mounted) return;
  final to = await askMailAddress(context, title: 'E-mail ${type.title} $number', initial: email, asked: false);
  if (to == null) return;
  messenger.showSnackBar(SnackBar(content: Text('Sending mail to $to…'), duration: const Duration(seconds: 20)));
  await sendVoucherMail(messenger, ref, type, id, to);
}
