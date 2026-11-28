import '../../../core/network/network.dart';
import '../../../core/paging.dart';
import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../masters/domain/master_models.dart';
import '../domain/printed_voucher.dart';
import '../domain/voucher_draft.dart';
import '../domain/voucher_settings.dart';
import '../domain/voucher_types.dart';

/// One row of a voucher register (flview_voucherlist / voucher_page).
class VoucherListItem {
  const VoucherListItem({required this.id, required this.number, required this.date, required this.party, required this.net, required this.status, this.mail = 0});

  /// A row as the server sends it: a missing party is blank, a missing net 0, a whole-number net a double. A date that
  /// cannot be read fails the page with a FormatException (shown with Try again), never a crash.
  factory VoucherListItem.fromRow(Map<String, dynamic> r) {
    final date = DateTime.tryParse('${r['fdate']}');
    if (date == null) throw FormatException('Voucher ${r['vno'] ?? r['number'] ?? r['hid'] ?? r['id']} came with a date the app cannot read', '${r['fdate']}');
    return VoucherListItem(
      id: ((r['hid'] ?? r['id']) as num).toInt(),
      number: '${r['vno'] ?? r['number'] ?? ''}',
      date: date,
      party: '${r['party'] ?? ''}',
      net: (r['net'] as num?)?.toDouble() ?? 0,
      status: (r['status'] as num?)?.toInt() ?? 0,
      mail: (r['mail'] as num?)?.toInt() ?? 0,
    );
  }

  final int id;
  final String number;
  final DateTime date;
  final String party;
  final double net;

  /// fsuspendflg: 0 approved, 1 suspended, 3 imported.
  final int status;

  /// The e-mail to the party (fl_vouchermail): 0 none, 1 sent, 2 not sent or failed.
  final int mail;
}

/// The rows voucher_page answered (asked with one more than [size]) as a page: the extra row only says another page
/// follows; the cursor is the last row kept (its sort_key and id).
ItemPage<VoucherListItem> voucherPageOf(List<dynamic> rows, int size) {
  final read = [
    for (final r in rows)
      (VoucherListItem.fromRow(Map<String, dynamic>.from(r as Map)), PageCursor('${r['sort_key'] ?? ''}', ((r['id'] ?? r['hid']) as num).toInt())),
  ];
  final page = pageOf(read, size, (last) => last.$2);
  return ItemPage([for (final (item, _) in page.items) item], page.next);
}

/// A currency of the company (fl_currency).
class VoucherCurrency {
  const VoucherCurrency({required this.id, required this.name});

  final int id;
  final String name;
}

/// A payment term (fl_paymentterms): its credit days set a bill's due date.
class PaymentTermOption {
  const PaymentTermOption({required this.id, required this.name, required this.creditDays});

  final int id;
  final String name;
  final int creditDays;
}

/// A stored voucher loaded for editing.
class StoredVoucher {
  const StoredVoucher({required this.input, required this.status});

  final Map<String, dynamic> input;
  final int status;
}

/// Vouchers of the locked company (supabase/migrations/20261019000100_vouchers.sql). The server checks, calculates and
/// writes; this only passes what the user entered.
class VoucherRepository {
  VoucherRepository(this._db);

  final CompanyScopedDb _db;

  Future<VoucherSettings> settings(VoucherType type) async =>
      VoucherSettings.fromJson(Map<String, dynamic>.from(await _db.rpc<dynamic>('voucher_settings', params: {'p_type': type.index}) as Map));

  /// The type's vouchers of financial year [yearId] (the working year), newest first.
  /// A page of a voucher type's register in [yearId] (public.voucher_page, migration 20261225000100): [size] vouchers
  /// after [after] (null: the first page), the newest first, matching [query] in the number or the party. One row more
  /// is asked only to know whether another page follows; a page not come within [pageTimeout] fails as a slow network.
  Future<ItemPage<VoucherListItem>> page(VoucherType type, {required int yearId, String query = '', PageCursor? after, int size = pageSize}) async {
    final rows = await _db
        .rpc<dynamic>('voucher_page', params: {
          'p_type': type.index,
          'p_year': yearId,
          'p_query': query.trim(),
          'p_after_key': after?.key,
          'p_after_id': after?.id,
          'p_limit': size + 1,
        })
        .timeout(pageTimeout, onTimeout: () => throw const SlowNetworkException());
    return voucherPageOf(rows as List? ?? const [], size);
  }

  /// The vouchers last made in financial year [yearId], of the types the app enters, newest first: (type index, voucher).
  /// The receipts POS makes for its bills' payments are left out (the POS bill itself shows).
  Future<List<(int, VoucherListItem)>> recent({required int yearId, int limit = 5}) async {
    final out = <(int, VoucherListItem)>[];
    // A busy shop's latest rows may all be POS receipts: read on, a few pages at most.
    const page = 30;
    for (var from = 0; from < page * 4 && out.length < limit; from += page) {
      final rows = await _db
          .select('flview_voucherlist', 'hid, vind, vno, fdate, party, net, status')
          .eq('ffinid', yearId)
          .inFilter('vind', [for (final t in [...VoucherTypes.all, VoucherTypes.pos]) t.index])
          .order('creationtime', ascending: false, nullsFirst: false)
          .order('hid', ascending: false)
          .range(from, from + page - 1);
      final receipts = [for (final r in rows) if ((r['vind'] as num).toInt() == VoucherTypes.receipt.index) (r['hid'] as num).toInt()];
      final pos = receipts.isEmpty
          ? const <int>{}
          : {for (final p in await _db.select('fl_pospayment', 'freceipt').inFilter('freceipt', receipts)) (p['freceipt'] as num).toInt()};
      for (final r in rows) {
        final type = (r['vind'] as num).toInt(), id = (r['hid'] as num).toInt();
        if (type == VoucherTypes.receipt.index && pos.contains(id)) continue;
        out.add((
          type,
          VoucherListItem(id: id, number: '${r['vno']}', date: DateTime.parse('${r['fdate']}'), party: '${r['party'] ?? ''}',
              net: (r['net'] as num?)?.toDouble() ?? 0, status: (r['status'] as num?)?.toInt() ?? 0),
        ));
        if (out.length == limit) break;
      }
      if (rows.length < page) break;
    }
    return out;
  }

  /// What a box offers for this voucher type (party, account, costcenter, warehouse), as the server will accept it.
  Future<List<MasterOption>> choices(VoucherType type, String box, String query) async {
    final rows = await _db.rpc<dynamic>('voucher_choices', params: {'p_type': type.index, 'p_box': box, 'p_query': query, 'p_limit': 50}) as List;
    return [
      for (final r in rows.cast<Map>())
        MasterOption(id: (r['id'] as num).toInt(), name: '${r['name']}'.trim(), code: '${r['code'] ?? ''}'.trim(), tag: (r['state'] as num?)?.toInt() ?? 0),
    ];
  }

  Future<String?> nextNumber(VoucherType type) async => await _db.rpc<dynamic>('next_voucher_number', params: {'p_type': type.index}) as String?;

  /// The type's numbering in the active financial year (Financial Year Setting): starting number and prefix, blank
  /// when none is set; and the year's label from its dates (01/04/2026 - 31/03/2027: 26-27, as app.fy_tag).
  /// [locked]: vouchers are saved with it this year, so only the platform administrator may change it.
  Future<({String voucherNo, String prefix, String yearTag, bool locked})> numbering(VoucherType type) async {
    final year = await _db.select('fl_companydetails', 'ffyear').eq('fmasterid', 1).maybeSingle();
    final yearId = (year?['ffyear'] as num?)?.toInt() ?? 0;
    final (r, fy, locked) = await (
      _db.select('fl_financialyearsetting', 'fvno, fprefix').eq('fvind', type.index).eq('ffinid', yearId).order('fmasterid').limit(1).maybeSingle(),
      _db.select('fl_finacialyear', 'fstdate, fenddt').eq('fmasterid', yearId).maybeSingle(),
      _db.rpc<dynamic>('voucher_numbering_locked', params: {'p_type': type.index}),
    ).wait;
    String yy(Object? date) => DateTime.tryParse('${date ?? ''}') == null ? '' : '${DateTime.parse('$date').year % 100}'.padLeft(2, '0');
    final tag = fy == null ? '' : '${yy(fy['fstdate'])}-${yy(fy['fenddt'])}';
    return (voucherNo: '${r?['fvno'] ?? ''}'.trim(), prefix: '${r?['fprefix'] ?? ''}'.trim(), yearTag: tag.length == 5 ? tag : '', locked: locked == true);
  }

  /// A voucher of [type] is saved in the working financial year (voucher_has_entries): until one is, its number may
  /// be set as wanted.
  Future<bool> hasEntries(VoucherType type) async => await _db.rpc<dynamic>('voucher_has_entries', params: {'p_type': type.index}) == true;

  /// None of [type] is saved yet in the year; false when that cannot be told (the "set the bill number" hint is left out).
  Future<bool> noEntriesYet(VoucherType type) async {
    try {
      return !await hasEntries(type);
    } catch (_) {
      return false;
    }
  }

  /// Where [type]'s Sales A/c (Purchase A/c) box goes: Transaction Settings fcreditaccview.
  Future<RpcResult> saveAccountMode(VoucherType type, AccountMode mode) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_voucher_account_mode', params: {'p_type': type.index, 'p_mode': mode.code}));

  /// save_voucher_numbering: the result, and on success the number the next voucher takes.
  Future<(RpcResult, String?)> saveNumbering(VoucherType type, {required String voucherNo, required String prefix}) async {
    final r = await _db.rpc<dynamic>('save_voucher_numbering', params: {'p_type': type.index, 'p_input': {'voucherNo': voucherNo, 'prefix': prefix}});
    return (RpcResult.fromJson(r), r is Map ? r['next'] as String? : null);
  }

  Future<StoredVoucher?> load(VoucherType type, int id) async {
    final r = await _db.rpc<dynamic>('voucher_input', params: {'p_type': type.index, 'p_id': id});
    if (r == null) return null;
    final m = Map<String, dynamic>.from(r as Map);
    return StoredVoucher(input: Map<String, dynamic>.from(m['input'] as Map), status: (m['status'] as num?)?.toInt() ?? 0);
  }

  /// A stored voucher as it is printed; null when there is none.
  Future<PrintedVoucher?> printData(VoucherType type, int id) async {
    final r = await _db.rpc<dynamic>('voucher_print', params: {'p_type': type.index, 'p_id': id});
    return r == null ? null : PrintedVoucher.fromJson(Map<String, dynamic>.from(r as Map));
  }

  /// Saves the draft once however often it is sent: with its request id, a repeat gets the first answer back (and a
  /// changed repeat edits the voucher it made) instead of a second voucher.
  Future<RpcResult> save(VoucherDraft draft, {bool suspend = false}) async => RpcResult.fromJson(await _db.rpc<dynamic>('save_voucher_once',
      params: {'p_type': draft.type.index, 'p_input': draft.toJson(), 'p_suspend': suspend, 'p_request_id': draft.requestId}));

  Future<RpcResult> delete(VoucherType type, int id) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('delete_voucher', params: {'p_type': type.index, 'p_id': id}));

  /// The party's bills this voucher can adjust: those on the other side of the type (a receipt adjusts invoices, a
  /// return invoices, an invoice advances), or of [side] for a journal line (a debit line, -1, adjusts credit bills).
  /// Oldest first, leaving out this voucher's own rows.
  Future<List<DraftAdjustment>> openBills(VoucherType type, int partyId, {int voucherId = 0, int? side}) async {
    final rows = await _db.rpc<dynamic>('voucher_open_bills',
        params: {'p_type': type.index, 'p_party': partyId, 'p_voucher_id': voucherId, 'p_side': ?side}) as List;
    return [
      for (final r in rows.cast<Map>())
        DraftAdjustment(
          billNo: (r['billno'] as num).toInt(),
          voucher: '${r['voucher']}',
          balance: (r['balance'] as num).toDouble(),
          // 1900-01-01: the bill's voucher was not found.
          date: switch (DateTime.tryParse('${r['date'] ?? ''}')) { final d? when d.year > 1900 => d, _ => null },
        ),
    ];
  }

  /// The company's state (fl_companydetails.fstate): CGST + SGST inside it, IGST outside.
  Future<int> companyState() async =>
      ((await _db.select('fl_companydetails', 'fstate').eq('fmasterid', 1).maybeSingle())?['fstate'] as num?)?.toInt() ?? 0;

  /// The company's payment terms, shortest credit first.
  Future<List<PaymentTermOption>> paymentTerms() async {
    final rows = await _db.select('fl_paymentterms', 'fmasterid, fname, fcreditdays').neq('fmasterid', 0).order('fcreditdays').order('fname');
    return [
      for (final r in rows)
        PaymentTermOption(id: (r['fmasterid'] as num).toInt(), name: '${r['fname'] ?? ''}'.trim(), creditDays: (r['fcreditdays'] as num?)?.toInt() ?? 0),
    ];
  }

  /// The payment terms set on an account master (fpayterms), 0 when none.
  Future<int> partyPaymentTerms(int partyId) async =>
      ((await _db.select('fl_customermaster', 'fpayterms').eq('fmasterid', partyId).maybeSingle())?['fpayterms'] as num?)?.toInt() ?? 0;

  /// The company's currencies, for the voucher's Currency box (the first is the default).
  Future<List<VoucherCurrency>> currencies() async {
    final rows = await _db.select('fl_currency', 'currid, currname, currcode').neq('currid', 0).order('currid');
    return [
      for (final r in rows)
        VoucherCurrency(
          id: (r['currid'] as num).toInt(),
          name: [('${r['currname'] ?? ''}').trim(), ('${r['currcode'] ?? ''}').trim()].firstWhere((s) => s.isNotEmpty, orElse: () => '#${r['currid']}'),
        ),
    ];
  }

  /// The first currency (the server needs one; vouchers are entered at conversion rate 1).
  Future<int> defaultCurrency() async =>
      ((await _db.select('fl_currency', 'currid').neq('currid', 0).order('currid').limit(1).maybeSingle())?['currid'] as num?)?.toInt() ?? 0;
}
