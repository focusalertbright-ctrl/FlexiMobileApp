import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/rpc_result.dart';
import '../domain/company_details.dart';

/// The locked company's details (fl_companydetails row 1), for the Company details form: the fields a company needs
/// to bill; the rest of the desktop's Edit Company keeps its values.
class CompanyDetailsRepository {
  CompanyDetailsRepository(this._db);

  final CompanyScopedDb _db;

  Future<CompanyDetails> load() async {
    final row = await _db
        .select('fl_companydetails', 'fname, fmobile, femail, fcompanyaddress, fcity, fstate, fpin, fgstin, fpan')
        .eq('fmasterid', 1)
        .maybeSingle();
    if (row == null) return const CompanyDetails(name: '');
    Future<String> name(String table, Object? id) async {
      final n = (id as num?)?.toInt() ?? 0;
      if (n <= 0) return '';
      return _text((await _db.select(table, 'fname').eq('fmasterid', n).maybeSingle())?['fname']);
    }

    final (city, state) = await (name('fl_city', row['fcity']), name('fl_state', row['fstate'])).wait;
    return CompanyDetails(
      name: _text(row['fname']),
      mobile: _text(row['fmobile']),
      email: _text(row['femail']),
      address: _text(row['fcompanyaddress']),
      city: city,
      // The template's state names match IndianStates codes ignoring case and spaces.
      state: IndianStates.codeOf(state) ?? '',
      pincode: _text(row['fpin']),
      gstin: _text(row['fgstin']),
      pan: _text(row['fpan']),
    );
  }

  Future<RpcResult> save(CompanyDetails details) async =>
      RpcResult.fromJson(await _db.rpc<dynamic>('save_company_details', params: {'p_details': details.toJson()}));

  static String _text(Object? v) => '${v ?? ''}'.trim();
}
