import 'package:supabase_flutter/supabase_flutter.dart';

import '../../company/domain/company_details.dart';

/// E-mail sign-in through Supabase Auth (replaces the desktop's fl_user password check). The session is kept on the
/// device by supabase_flutter and refreshed automatically.
class AuthRepository {
  AuthRepository(this._auth, {this.staffEmail});

  /// Where the confirmation and password-reset e-mails send the user: this app (Android intent filter, iOS URL type),
  /// where supabase_flutter finishes the sign-in. It must be listed in the project's Auth > URL Configuration.
  static const redirectUrl = 'com.teracoding.flexibillinglite://login-callback';

  final GoTrueClient _auth;

  /// The address a staff user name signs in with (public.staff_sign_in_email): the administrator's e-mail finds the
  /// company, the user name the user in it. The server answers alike for any e-mail and name, so a wrong one simply
  /// fails at the password.
  final Future<String> Function(String adminEmail, String userName)? staffEmail;

  Stream<AuthState> get changes => _auth.onAuthStateChange;

  User? get currentUser => _auth.currentUser;

  Future<void> signIn({required String email, required String password}) =>
      _auth.signInWithPassword(email: email.trim(), password: password);

  /// A staff user: the company administrator's e-mail, the user's own user name and password.
  Future<void> signInStaff({required String adminEmail, required String userName, required String password}) async {
    final email = await staffEmail!(adminEmail.trim(), userName.trim());
    try {
      await _auth.signInWithPassword(email: email, password: password);
    } on AuthException catch (e) {
      if (e.statusCode == '400' || e.message.toLowerCase().contains('invalid')) {
        throw const AuthException('Wrong administrator e-mail, user name or password, or the user is blocked.');
      }
      rethrow;
    }
  }

  /// Returns true when the user is signed in at once, false when the project asks them to confirm the e-mail first.
  /// The company is registered by the server when the e-mail is confirmed (app.register_signup_company).
  Future<bool> signUp({required String email, required String password, required CompanyDetails company, String fullName = ''}) async {
    final response = await _auth.signUp(
      email: email.trim(),
      password: password,
      emailRedirectTo: redirectUrl,
      data: {if (fullName.trim().isNotEmpty) 'full_name': fullName.trim(), 'company': company.toJson()},
    );
    return response.session != null;
  }

  /// The company details the signed-in user gave at sign-up, if any.
  CompanyDetails? get signUpCompany => CompanyDetails.fromJson(_auth.currentUser?.userMetadata?['company']);

  Future<void> sendPasswordReset(String email) => _auth.resetPasswordForEmail(email.trim(), redirectTo: redirectUrl);

  /// After a password-reset link signed the user in.
  Future<void> updatePassword(String password) => _auth.updateUser(UserAttributes(password: password));

  /// More › Settings › Change password, for every signed-in account (owner, staff user, administrator): the current
  /// password is checked by signing in again with it, then the new one is set.
  Future<void> changePassword({required String current, required String newPassword}) async {
    final email = _auth.currentUser?.email;
    if (email == null || email.isEmpty) throw const AuthException('Sign in again, then change the password.');
    try {
      await _auth.signInWithPassword(email: email, password: current);
    } on AuthException {
      throw const AuthException('The current password is wrong.');
    }
    await _auth.updateUser(UserAttributes(password: newPassword));
  }

  Future<void> signOut() => _auth.signOut();
}
