/// A company's details. Registered with (supabase app.register_company): at sign-up only the name, as the user's
/// metadata "company" (registered when the e-mail is confirmed), or through public.register_company; the rest is
/// saved with the Company details form (public.save_company_details), which also adds the e-mail and PAN.
class CompanyDetails {
  const CompanyDetails({
    required this.name,
    this.mobile = '',
    this.address = '',
    this.city = '',
    this.state = '',
    this.pincode = '',
    this.gstin = '',
    this.email = '',
    this.pan = '',
  });

  /// The details saved at sign-up, to fill the form again when the registration was refused then.
  static CompanyDetails? fromJson(Object? json) {
    if (json is! Map) return null;
    String s(String key) => '${json[key] ?? ''}';
    return CompanyDetails(
      name: s('name'),
      mobile: s('mobile'),
      address: s('address'),
      city: s('city'),
      state: s('state'),
      pincode: s('pincode'),
      gstin: s('gstin'),
      email: s('email'),
      pan: s('pan'),
    );
  }

  final String name;
  final String mobile;
  final String address;
  final String city;

  /// The template's state name (IndianStates codes), matched on the server ignoring case and spaces.
  final String state;
  final String pincode;
  final String gstin;
  final String email;
  final String pan;

  /// Everything the Company details form requires; a company registered with its name only is asked for the rest.
  bool get isComplete => [name, mobile, address, city, state, pincode, email].every((s) => s.trim().isNotEmpty);

  /// The details given; a name-only sign-up sends just the name.
  Map<String, String> toJson() => {
        'name': name.trim(),
        if (mobile.trim().isNotEmpty) 'mobile': mobile.trim(),
        if (address.trim().isNotEmpty) 'address': address.trim(),
        if (city.trim().isNotEmpty) 'city': city.trim(),
        if (state.isNotEmpty) 'state': state,
        if (pincode.trim().isNotEmpty) 'pincode': pincode.trim(),
        if (gstin.trim().isNotEmpty) 'gstin': gstin.trim().toUpperCase(),
        if (email.trim().isNotEmpty) 'email': email.trim().toLowerCase(),
        if (pan.trim().isNotEmpty) 'pan': pan.trim().toUpperCase(),
      };
}

/// The states and union territories of the template company's fl_state: (shown name, code the server matches).
abstract final class IndianStates {
  static const all = [
    ('Andaman and Nicobar Islands', 'ANDAMANANDNICOBARISLANDS'),
    ('Andhra Pradesh', 'ANDHRAPRADESH'),
    ('Arunachal Pradesh', 'ARUNACHALPRADESH'),
    ('Assam', 'ASSAM'),
    ('Bihar', 'BIHAR'),
    ('Chandigarh', 'CHANDIGARH'),
    ('Chhattisgarh', 'CHHATTISGARH'),
    ('Dadra and Nagar Haveli and Daman and Diu', 'DADRANAGARHAVELIDAMANDIU'),
    ('Daman and Diu', 'DAMANDIU'),
    ('Delhi', 'DELHI'),
    ('Goa', 'GOA'),
    ('Gujarat', 'GUJARAT'),
    ('Haryana', 'HARYANA'),
    ('Himachal Pradesh', 'HIMACHALPRADESH'),
    ('Jammu and Kashmir', 'JAMMUKASHMIR'),
    ('Jharkhand', 'JHARKHAND'),
    ('Karnataka', 'KARNATAKA'),
    ('Kerala', 'KERALA'),
    ('Ladakh', 'LADAKH'),
    ('Lakshadweep', 'LAKSHADWEEP'),
    ('Madhya Pradesh', 'MADHYAPRADESH'),
    ('Maharashtra', 'MAHARASHTRA'),
    ('Manipur', 'MANIPUR'),
    ('Meghalaya', 'MEGHALAYA'),
    ('Mizoram', 'MIZORAM'),
    ('Nagaland', 'NAGALAND'),
    ('Odisha', 'ODISHA'),
    ('Puducherry', 'PUDUCHERRY'),
    ('Punjab', 'PUNJAB'),
    ('Rajasthan', 'RAJASTHAN'),
    ('Sikkim', 'SIKKIM'),
    ('Tamil Nadu', 'TAMILNADU'),
    ('Telangana', 'TELANGANA'),
    ('Tripura', 'TRIPURA'),
    ('Uttar Pradesh', 'UTTARPRADESH'),
    ('Uttarakhand', 'UTTARAKHAND'),
    ('West Bengal', 'WESTBENGAL'),
    ('Other Territory', 'OTHERTERRITORY'),
  ];

  /// The code for a saved value (a code, or a name typed with spaces), or null.
  static String? codeOf(String value) {
    final key = value.toUpperCase().replaceAll(RegExp('[^A-Z0-9]'), '');
    for (final (_, code) in all) {
      if (code == key) return code;
    }
    return null;
  }
}

String? validateCompanyName(String? v) => (v ?? '').trim().isEmpty ? 'Enter the company name' : null;

String? validateMobile(String? v) =>
    RegExp(r'^\+?[0-9][0-9 -]{6,14}$').hasMatch((v ?? '').trim()) ? null : 'Enter a valid mobile number';

String? validateRequired(String? v, String what) => (v ?? '').trim().isEmpty ? 'Enter the $what' : null;

String? validatePincode(String? v) => RegExp(r'^[0-9]{6}$').hasMatch((v ?? '').trim()) ? null : 'Enter the 6-digit PIN code';

String? validateEmailAddress(String? v) =>
    RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$').hasMatch((v ?? '').trim()) ? null : 'Enter a valid e-mail';

String? validatePan(String? v) {
  final p = (v ?? '').trim().toUpperCase();
  if (p.isEmpty) return null;
  return RegExp(r'^[A-Z]{5}[0-9]{4}[A-Z]$').hasMatch(p) ? null : 'Enter a valid 10-character PAN or leave it empty';
}

String? validateGstin(String? v) {
  final g = (v ?? '').trim().toUpperCase();
  if (g.isEmpty) return null;
  return RegExp(r'^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$').hasMatch(g) ? null : 'Enter a valid 15-character GSTIN or leave it empty';
}
