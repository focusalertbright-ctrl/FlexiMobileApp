/// A company the user belongs to (public.company_users joined to public.companies).
class Membership {
  const Membership({required this.companyId, required this.name, required this.role, required this.companyActive});

  factory Membership.fromRow(Map<String, dynamic> row) {
    final company = (row['companies'] as Map<String, dynamic>?) ?? const {};
    return Membership(
      companyId: row['company_id'] as String,
      name: (company['name'] as String?) ?? '',
      role: (row['role'] as String?) ?? 'member',
      companyActive: (company['status'] as num?) == 1,
    );
  }

  final String companyId;
  final String name;
  final String role;

  /// companies.status 1; a suspended company cannot be worked in.
  final bool companyActive;

  bool get isAdmin => role == 'owner' || role == 'admin';
}

/// The company the session is locked to.
class CompanySession {
  const CompanySession({required this.companyId, required this.name, required this.role});

  factory CompanySession.of(Membership m) => CompanySession(companyId: m.companyId, name: m.name, role: m.role);

  final String companyId;
  final String name;
  final String role;

  bool get isAdmin => role == 'owner' || role == 'admin';
}

sealed class CompanyState {
  const CompanyState();
}

final class SignedOut extends CompanyState {
  const SignedOut();
}

/// Signed in, member of no (active) company: create one or be added to one.
final class NoCompany extends CompanyState {
  const NoCompany();
}

/// Signed in, a member only of blocked companies (companies.status 0): they cannot be worked in.
final class CompanyBlocked extends CompanyState {
  const CompanyBlocked(this.names);
  final List<String> names;
}

/// Signed in, several companies and none active yet.
final class ChooseCompany extends CompanyState {
  const ChooseCompany(this.memberships);
  final List<Membership> memberships;
}

final class CompanyActive extends CompanyState {
  const CompanyActive(this.session, this.memberships);
  final CompanySession session;
  final List<Membership> memberships;
}

/// What to do with a signed-in user, from their profile's active company and their memberships. Mirrors
/// app.current_company_id() on the server: the profile's company counts only while the user is an active member
/// and the company is active.
sealed class CompanyResolution {
  const CompanyResolution();
}

final class ResumeCompany extends CompanyResolution {
  const ResumeCompany(this.membership);
  final Membership membership;
}

final class SwitchToOnly extends CompanyResolution {
  const SwitchToOnly(this.membership);
  final Membership membership;
}

final class AskForCompany extends CompanyResolution {
  const AskForCompany(this.memberships);
  final List<Membership> memberships;
}

final class NoCompanyYet extends CompanyResolution {
  const NoCompanyYet();
}

/// Every company of the user is blocked by the platform administrator.
final class BlockedCompanies extends CompanyResolution {
  const BlockedCompanies(this.memberships);
  final List<Membership> memberships;
}

CompanyResolution resolveCompany(String? profileCompanyId, List<Membership> memberships) {
  final usable = memberships.where((m) => m.companyActive).toList();
  for (final m in usable) {
    if (m.companyId == profileCompanyId) return ResumeCompany(m);
  }
  return switch (usable.length) {
    // A member of companies that are all blocked: say so, not "register a company".
    0 when memberships.isNotEmpty => BlockedCompanies(memberships),
    0 => const NoCompanyYet(),
    1 => SwitchToOnly(usable.single),
    _ => AskForCompany(usable),
  };
}
