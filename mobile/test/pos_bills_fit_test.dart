import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:manishee/core/supabase/company_scoped_db.dart';
import 'package:manishee/features/pos/pos_reports.dart';
import 'package:manishee/features/pos/pos_repository.dart' show PosBillRow;
import 'package:manishee/features/transactions/data/voucher_repository.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

PosBillRow bill(String no, {double cash = 0, double upi = 0, double igst = 0}) => PosBillRow.fromJson({
      'hid': 1, 'vno': no, 'fdate': '2026-11-11', 'customer': 'Walk-in Customer', 'mobile': '', 'taxable': 1000, 'cgst': 140, 'sgst': 140,
      'igst': igst, 'cess': 0, 'discount': 0, 'net': 1280, 'cash': cash, 'upi': upi, 'card': 0, 'other': 0, 'coupon': 0, 'credit': 0,
      'change': 0, 'due': 0, 'earned': 0, 'redeemed': 0,
    });

void main() {
  test('POS Bills fit: columns empty on every bill are left out; date, bill, customer, net stay', () {
    final t = posBillsTable([bill('PS-1', cash: 1280), bill('PS-2', upi: 1280)], withTaxes: true);
    expect([for (final c in t.columns) c.label], ['Date', 'Bill No', 'Customer', 'Mobile', 'Taxable', 'CGST', 'SGST', 'Net', 'Cash', 'UPI']);
    expect(t.rows.first, hasLength(t.columns.length));
    expect(t.totals, hasLength(t.columns.length));
    expect(t.rows[1][t.columns.indexWhere((c) => c.label == 'UPI')], 1280);

    final interState = posBillsTable([bill('PS-3', cash: 1280, igst: 280)], withTaxes: true);
    expect(interState.columns.map((c) => c.label), contains('IGST'));
    final inclusive = posBillsTable([bill('PS-1', cash: 1280)], withTaxes: false);
    expect([for (final c in inclusive.columns) c.label], ['Date', 'Bill No', 'Customer', 'Mobile', 'Amount', 'Cash']);
  });

  test('recent entries leave out the receipts POS made for its bills', () async {
    final client = SupabaseClient('https://example.supabase.co', 'anon-key', httpClient: MockClient((request) async {
      final body = request.url.path.endsWith('/flview_voucherlist')
          ? [
              {'hid': 12, 'vind': 701, 'vno': 'RC-12', 'fdate': '2026-11-11', 'party': 'Walk-in Customer', 'net': 1280, 'status': 0},
              {'hid': 11, 'vind': 4101, 'vno': 'PS-5', 'fdate': '2026-11-11', 'party': 'Walk-in Customer', 'net': 1280, 'status': 0},
              {'hid': 10, 'vind': 701, 'vno': 'RC-10', 'fdate': '2026-11-10', 'party': 'Ravi', 'net': 500, 'status': 0},
              {'hid': 9, 'vind': 3000, 'vno': 'TE-9', 'fdate': '2026-11-10', 'party': 'Ravi', 'net': 900, 'status': 1},
            ]
          : [
              {'freceipt': 12}, // PS-5's cash receipt; RC-10 was entered by hand
            ];
      return http.Response(jsonEncode(body), 200, headers: {'content-type': 'application/json'}, request: request);
    }));
    final recent = await VoucherRepository(CompanyScopedDb(client, '11111111-1111-1111-1111-111111111111')).recent(yearId: 1);
    expect([for (final (type, v) in recent) '$type ${v.number}'], ['4101 PS-5', '701 RC-10', '3000 TE-9']);
  });
}
