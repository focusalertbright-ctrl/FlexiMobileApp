import 'dart:typed_data';

import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';

/// The company's logo (supabase/migrations/20270112000100_company_logo.sql): the picture, and where it is printed.
class CompanyLogo {
  const CompanyLogo({this.path = '', this.bytes, this.onInvoices = true, this.onPos = true});

  /// Its object in the company's storage folder; empty without a logo.
  final String path;

  /// The picture; null without a logo (or when it could not be read).
  final Uint8List? bytes;

  /// Printed on A4 invoices and vouchers; on POS bills.
  final bool onInvoices, onPos;

  bool get has => bytes != null;

  /// The picture for a print: POS bills or the rest; null when that print leaves it off.
  Uint8List? forPrint({required bool pos}) => (pos ? onPos : onInvoices) ? bytes : null;
}

/// Company details › Logo: upload the picture to the company's folder, record it, take it off, the print switches.
class CompanyLogoRepository {
  CompanyLogoRepository(this._db);

  final CompanyScopedDb _db;

  Future<CompanyLogo> load() async {
    final row = await _db.select('fl_companydetails', 'flogo, flogoprint, flogopos').eq('fmasterid', 1).maybeSingle();
    if (row == null) return const CompanyLogo();
    final path = '${row['flogo'] ?? ''}'.trim();
    Uint8List? bytes;
    if (path.isNotEmpty) {
      try {
        bytes = await _db.downloadFile(path);
      } catch (_) {
        // Gone or unreadable: shown as no logo; the owner picks it again.
      }
    }
    return CompanyLogo(path: path, bytes: bytes, onInvoices: row['flogoprint'] != false, onPos: row['flogopos'] != false);
  }

  /// Uploads [bytes] ([extension]: png, jpg, jpeg or webp) as the logo; the old picture is removed once it is replaced.
  Future<RpcResult> upload(Uint8List bytes, String extension, {String previous = ''}) async {
    final ext = extension.toLowerCase();
    final type = switch (ext) { 'png' => 'image/png', 'webp' => 'image/webp', _ => 'image/jpeg' };
    final path = await _db.uploadFile('fl_companydetails/1/logo-${DateTime.now().millisecondsSinceEpoch}.$ext', bytes, contentType: type);
    final r = await _save({'path': path});
    await _removeQuietly(r.ok ? previous : path);
    return r;
  }

  /// Takes the logo off (its picture is removed).
  Future<RpcResult> remove(String previous) async {
    final r = await _save({'path': ''});
    if (r.ok) await _removeQuietly(previous);
    return r;
  }

  Future<RpcResult> setPrinting({bool? onInvoices, bool? onPos}) =>
      _save({'onInvoices': ?onInvoices, 'onPos': ?onPos});

  Future<RpcResult> _save(Map<String, dynamic> input) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_company_logo', params: {'p_input': input}));

  Future<void> _removeQuietly(String path) async {
    if (path.isEmpty) return;
    try {
      await _db.removeFile(path);
    } catch (_) {
      // A picture left behind only takes space.
    }
  }
}
