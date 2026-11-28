import 'dart:convert';
import 'dart:typed_data';

import 'package:manishee/core/supabase/company_scoped_db.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

const companyA = '11111111-1111-1111-1111-111111111111';
const companyB = '22222222-2222-2222-2222-222222222222';

void main() {
  group('stampCompany', () {
    test('adds company_id to a row', () {
      expect(stampCompany({'fname': 'Cash'}, companyA), {'fname': 'Cash', 'company_id': companyA});
    });

    test('adds company_id to every row of a list', () {
      final rows = stampCompany([
        {'fname': 'A'},
        {'fname': 'B', 'company_id': companyA},
      ], companyA) as List;
      expect(rows.map((r) => (r as Map)['company_id']), [companyA, companyA]);
    });

    test('refuses a row of another company', () {
      expect(() => stampCompany({'company_id': companyB}, companyA), throwsA(isA<CompanyMismatchException>()));
      expect(() => stampCompany([{'company_id': companyB}], companyA), throwsA(isA<CompanyMismatchException>()));
    });

    test('refuses anything but rows', () {
      expect(() => stampCompany('x', companyA), throwsArgumentError);
    });
  });

  group('companyParams', () {
    test('passes p_company_id', () {
      expect(companyParams(companyA, {'p_from': '2026-04-01'}), {'p_from': '2026-04-01', 'p_company_id': companyA});
      expect(companyParams(companyA, null), {'p_company_id': companyA});
    });

    test('refuses another company', () {
      expect(() => companyParams(companyA, {'p_company_id': companyB}), throwsA(isA<CompanyMismatchException>()));
    });
  });

  group('requests sent to Supabase', () {
    late List<http.Request> sent;
    late CompanyScopedDb db;

    setUp(() {
      sent = [];
      final client = SupabaseClient(
        'https://example.supabase.co',
        'anon-key',
        httpClient: MockClient((request) async {
          sent.add(request);
          return http.Response('[]', 200, headers: {'content-type': 'application/json'}, request: request);
        }),
      );
      db = CompanyScopedDb(client, companyA);
    });

    test('company files: written under the company folder; another company path is refused unsent', () async {
      await db.uploadFile('fl_companydetails/1/logo-1.png', Uint8List.fromList([1, 2, 3]), contentType: 'image/png').catchError((_) => '');
      expect(sent.single.url.path, '/storage/v1/object/manishee/$companyA/fl_companydetails/1/logo-1.png');
      expect(db.filePath('x.png'), '$companyA/x.png');
      expect(() => db.downloadFile('$companyB/fl_companydetails/1/logo-1.png'), throwsA(isA<CompanyMismatchException>()));
      expect(() => db.removeFile('$companyB/x.png'), throwsA(isA<CompanyMismatchException>()));
      expect(sent, hasLength(1));
    });

    test('select filters on the company', () async {
      await db.select('fl_customermaster', 'fmasterid, fname').eq('fisgrp', 0);
      final q = sent.single.url.queryParameters;
      expect(sent.single.url.path, '/rest/v1/fl_customermaster');
      expect(q['company_id'], 'eq.$companyA');
      expect(q['fisgrp'], 'eq.0');
    });

    test('insert carries the company', () async {
      await db.insert('fl_bankmaster', {'fname': 'SBI'});
      expect(jsonDecode(sent.single.body), {'fname': 'SBI', 'company_id': companyA});
    });

    test('update and delete filter on the company', () async {
      await db.update('fl_bankmaster', {'fname': 'SBI'}).eq('fmasterid', 3);
      await db.delete('fl_bankmaster').eq('fmasterid', 3);
      for (final r in sent) {
        expect(r.url.queryParameters['company_id'], 'eq.$companyA');
        expect(r.url.queryParameters['fmasterid'], 'eq.3');
      }
      expect(sent.map((r) => r.method), ['PATCH', 'DELETE']);
    });

    test('rpc passes p_company_id', () async {
      await db.rpc<dynamic>('report_day_book', params: {'p_from': '2026-04-01', 'p_to': '2026-04-30'});
      expect(sent.single.url.path, '/rest/v1/rpc/report_day_book');
      expect(jsonDecode(sent.single.body), {'p_from': '2026-04-01', 'p_to': '2026-04-30', 'p_company_id': companyA});
    });
  });
}
