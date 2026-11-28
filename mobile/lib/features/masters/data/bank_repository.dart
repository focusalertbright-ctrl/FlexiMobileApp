import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../company/application/company_providers.dart';

// Bank Master (fl_bankmaster; supabase/migrations/20261219000100_bank_master.sql): the company's bank accounts, one of
// them printed on the A4 Sales Invoice.

class Bank {
  Bank({
    this.id = 0,
    this.name = '',
    this.accountNo = '',
    this.ifsc = '',
    this.bankName = '',
    this.branch = '',
    this.address = '',
    this.printOnInvoice = false,
  });

  factory Bank.fromRow(Map<String, dynamic> r) {
    String s(String k) => '${r[k] ?? ''}'.trim();
    return Bank(
      id: (r['fmasterid'] as num).toInt(),
      name: s('fname'),
      accountNo: s('faccno'),
      ifsc: s('fifsccode'),
      bankName: s('fbkname'),
      branch: s('fbkbranch'),
      address: s('fbkaddress'),
      printOnInvoice: r['fprintoninvoice'] == 1,
    );
  }

  int id;
  String name, accountNo, ifsc, bankName, branch, address;

  /// Printed on the A4 Sales Invoice (one bank at a time).
  bool printOnInvoice;

  Map<String, dynamic> toJson() => {
        'id': id,
        'name': name,
        'accountNo': accountNo,
        'ifsc': ifsc,
        'bankName': bankName,
        'branch': branch,
        'address': address,
        'printOnInvoice': printOnInvoice,
      };
}

const _columns = 'fmasterid, fname, faccno, fifsccode, fbkname, fbkbranch, fbkaddress, fprintoninvoice';

class BankRepository {
  BankRepository(this._db);

  final CompanyScopedDb _db;

  Future<List<Bank>> list(String query) async {
    var q = _db.select('fl_bankmaster', _columns).neq('fmasterid', 0);
    final t = query.trim();
    if (t.isNotEmpty) {
      final p = '%${t.replaceAll('%', '').replaceAll(',', ' ')}%';
      q = q.or('fname.ilike.$p,fbkname.ilike.$p,faccno.ilike.$p,fifsccode.ilike.$p');
    }
    return [for (final r in await q.order('fname')) Bank.fromRow(r)];
  }

  Future<Bank?> load(int id) async {
    final r = await _db.select('fl_bankmaster', _columns).eq('fmasterid', id).maybeSingle();
    return r == null ? null : Bank.fromRow(r);
  }

  Future<RpcResult> save(Bank b) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_bank_master', params: {'p_input': b.toJson()}));

  Future<RpcResult> delete(int id) async => RpcResult.fromJson(await _db.rpc<dynamic>('delete_bank_master', params: {'p_id': id}));

  /// The bank the Sales Invoice prints: the one marked, else the only one; null when none is marked among several.
  Future<Bank?> invoiceBank() async {
    final banks = await list('');
    return banks.where((b) => b.printOnInvoice).firstOrNull ?? (banks.length == 1 ? banks.single : null);
  }
}

final bankRepositoryProvider = Provider<BankRepository>((ref) => BankRepository(ref.watch(companyDbProvider)));
