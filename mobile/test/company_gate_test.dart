import 'package:manishee/app/app.dart';
import 'package:manishee/app/home_screen.dart';
import 'package:manishee/core/supabase/supabase_providers.dart';
import 'package:manishee/features/auth/application/auth_providers.dart';
import 'package:manishee/features/auth/presentation/login_screen.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/company/data/company_details_repository.dart';
import 'package:manishee/features/company/data/company_repository.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/company/domain/company_details.dart';
import 'package:manishee/features/company/presentation/company_details_screen.dart';
import 'package:manishee/features/company/presentation/company_picker_screen.dart';
import 'package:manishee/features/company/presentation/register_company_screen.dart';
import 'package:manishee/features/terms/terms.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

const alpha = Membership(companyId: 'c-alpha', name: 'Alpha Traders', role: 'owner', companyActive: true);
const beta = Membership(companyId: 'c-beta', name: 'Beta Stores', role: 'member', companyActive: true);
const closed = Membership(companyId: 'c-closed', name: 'Closed Co', role: 'owner', companyActive: false);

/// The server side of the company switch, in memory.
class FakeCompanyRepository implements CompanyRepository {
  FakeCompanyRepository(this._memberships, {this.active, this.admin = false});

  final bool admin;

  @override
  Future<bool> isPlatformAdmin() async => admin;

  final List<Membership> _memberships;
  String? active;
  final switches = <String>[];

  @override
  Future<String?> activeCompanyId(String userId) async => active;

  @override
  Future<List<Membership>> memberships(String userId) async => _memberships;

  @override
  Future<void> switchCompany(String companyId) async {
    if (!_memberships.any((m) => m.companyId == companyId)) throw StateError('not a member');
    switches.add(companyId);
    active = companyId;
  }

  @override
  Future<String> createCompany(String name, {String ownerEmail = ''}) => throw UnimplementedError();

  final registered = <CompanyDetails>[];

  /// One company per e-mail, as public.register_company enforces.
  @override
  Future<String> registerCompany(CompanyDetails details) async {
    if (_memberships.any((m) => m.companyActive)) throw StateError('This e-mail already has a company');
    registered.add(details);
    _memberships.add(Membership(companyId: 'c-new', name: details.name, role: 'owner', companyActive: true));
    active = 'c-new';
    return 'c-new';
  }
}

const complete = CompanyDetails(
  name: 'Alpha Traders', mobile: '9876543210', email: 'alpha@example.com', address: '1 Main Road', city: 'Salem',
  state: 'TAMILNADU', pincode: '636001',
);

/// fl_companydetails row 1 and public.save_company_details, in memory.
class FakeCompanyDetailsRepository implements CompanyDetailsRepository {
  FakeCompanyDetailsRepository([this.details = complete]);

  CompanyDetails details;
  final saved = <CompanyDetails>[];

  @override
  Future<CompanyDetails> load() async => details;

  @override
  Future<RpcResult> save(CompanyDetails d) async {
    saved.add(d);
    details = d;
    return const RpcResult(ok: true);
  }
}

Widget app(FakeCompanyRepository repo, {String? user = 'user-1', FakeCompanyDetailsRepository? details}) => ProviderScope(
      overrides: [
        // Offline: no request reaches it (the repository is faked); the scoped db only needs a client to bind to.
        supabaseClientProvider.overrideWithValue(
          SupabaseClient('http://localhost', 'test-key', authOptions: const AuthClientOptions(autoRefreshToken: false)),
        ),
        currentUserIdProvider.overrideWithValue(user),
        companyRepositoryProvider.overrideWithValue(repo),
        companyDetailsRepositoryProvider.overrideWithValue(details ?? FakeCompanyDetailsRepository()),
        termsRepositoryProvider.overrideWithValue(AcceptedTerms()),
      ],
      child: const ManisheeApp(),
    );

/// This phone accepted the current terms (test/terms_test.dart covers the screen).
class AcceptedTerms implements TermsRepository {
  @override
  Future<String?> acceptedVersion() async => termsVersion;

  @override
  Future<void> accept() async {}

  @override
  Future<void> recordOnce(String userId) async {}
}

void main() {
  group('resolveCompany', () {
    test('resumes the profile company while still a member', () {
      expect(resolveCompany('c-beta', [alpha, beta]), isA<ResumeCompany>().having((r) => r.membership, 'm', beta));
    });

    test('switches to the only company', () {
      expect(resolveCompany(null, [alpha]), isA<SwitchToOnly>());
      expect(resolveCompany('c-gone', [alpha, closed]), isA<SwitchToOnly>().having((r) => r.membership, 'm', alpha));
    });

    test('asks when there are several', () {
      expect(resolveCompany(null, [alpha, beta]), isA<AskForCompany>());
    });

    test('a blocked (suspended) company is never used; its members are told it is blocked', () {
      expect(resolveCompany('c-closed', [closed]), isA<BlockedCompanies>());
      expect(resolveCompany(null, const []), isA<NoCompanyYet>());
    });
  });

  testWidgets('signed out shows the login', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([alpha]), user: null));
    await tester.pumpAndSettle();
    expect(find.byType(LoginScreen), findsOneWidget);
  });

  testWidgets('login validates the form before calling Supabase', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([alpha]), user: null));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('submit')));
    await tester.pump();
    expect(find.text('Enter your e-mail'), findsOneWidget);
    expect(find.text('Enter your password'), findsOneWidget);
  });

  testWidgets('sign-up asks only the company name', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([alpha]), user: null));
    await tester.pumpAndSettle();
    // Under the logo: scrolled to on a short screen.
    await tester.ensureVisible(find.text('New user? Create an account'));
    await tester.tap(find.text('New user? Create an account'));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('company-name')), findsOneWidget);
    await tester.ensureVisible(find.byKey(const Key('submit')));
    await tester.tap(find.byKey(const Key('submit')));
    await tester.pump();
    expect(find.text('Enter the company name'), findsOneWidget);
    expect(find.byKey(const Key('company-pincode')), findsNothing);
    expect(find.byKey(const Key('company-state')), findsNothing);
  });

  testWidgets('first sign-in after a name-only sign-up asks the company details, then opens the app', (tester) async {
    final details = FakeCompanyDetailsRepository(const CompanyDetails(name: 'Alpha Traders', email: 'owner@example.com', state: 'TAMILNADU'));
    await tester.pumpWidget(app(FakeCompanyRepository([alpha]), details: details));
    await tester.pumpAndSettle();
    expect(find.byType(CompanyDetailsScreen), findsOneWidget);
    expect(find.byType(HomeScreen), findsNothing);
    expect(find.byKey(const Key('company-pan')), findsOneWidget);

    await tester.enterText(find.byKey(const Key('company-mobile')), '9876543210');
    await tester.enterText(find.byKey(const Key('company-address')), '4 Market Street');
    await tester.enterText(find.byKey(const Key('company-city')), 'Salem');
    await tester.enterText(find.byKey(const Key('company-pincode')), '636001');
    await tester.ensureVisible(find.byKey(const Key('save-company-details')));
    await tester.tap(find.byKey(const Key('save-company-details')));
    await tester.pumpAndSettle();

    expect(details.saved.single.toJson(), {
      'name': 'Alpha Traders', 'mobile': '9876543210', 'address': '4 Market Street', 'city': 'Salem',
      'state': 'TAMILNADU', 'pincode': '636001', 'email': 'owner@example.com',
    });
    expect(find.byType(HomeScreen), findsOneWidget);
  });

  testWidgets('a member is not asked the company details', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([beta]), details: FakeCompanyDetailsRepository(const CompanyDetails(name: 'Beta Stores'))));
    await tester.pumpAndSettle();
    expect(find.byType(HomeScreen), findsOneWidget);
  });

  testWidgets('Company details opens from the home menu', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([alpha])));
    await tester.pumpAndSettle();
    // More › Company › Company details.
    await tester.tap(find.byKey(const Key('nav-more')));
    await tester.pumpAndSettle();
    await tester.scrollUntilVisible(find.text('Company details'), 200, scrollable: find.descendant(of: find.byKey(const Key('moreList')), matching: find.byType(Scrollable)).first);
    await tester.ensureVisible(find.text('Company details')); // to the top, clear of the navigation bar
    await tester.pumpAndSettle();
    await tester.tap(find.text('Company details'));
    await tester.pumpAndSettle();
    expect(find.byType(CompanyDetailsScreen), findsOneWidget);
    expect(find.text('1 Main Road'), findsOneWidget);
  });

  testWidgets('the only company is switched to and locked', (tester) async {
    final repo = FakeCompanyRepository([alpha]);
    await tester.pumpWidget(app(repo));
    await tester.pumpAndSettle();
    expect(repo.switches, ['c-alpha']);
    expect(find.byType(HomeScreen), findsOneWidget);
    expect(find.text('Alpha Traders'), findsOneWidget);
    final container = ProviderScope.containerOf(tester.element(find.byType(HomeScreen)));
    expect(container.read(companyDbProvider).companyId, 'c-alpha');
    expect(find.byTooltip('Switch company'), findsNothing, reason: 'only the platform administrator switches company');
  });

  testWidgets('several companies: the user picks one, and the scoped db follows', (tester) async {
    final repo = FakeCompanyRepository([alpha, beta]);
    await tester.pumpWidget(app(repo));
    await tester.pumpAndSettle();
    expect(find.byType(CompanyPickerScreen), findsOneWidget);
    final container = ProviderScope.containerOf(tester.element(find.byType(CompanyPickerScreen)));
    expect(() => container.read(companyDbProvider), throwsA(anything));

    await tester.tap(find.text('Beta Stores'));
    await tester.pumpAndSettle();
    expect(repo.switches, ['c-beta']);
    expect(find.byType(HomeScreen), findsOneWidget);
    expect(container.read(companyDbProvider).companyId, 'c-beta');
  });

  testWidgets('the platform administrator switching company replaces the locked company', (tester) async {
    final repo = FakeCompanyRepository([alpha, beta], active: 'c-alpha', admin: true);
    await tester.pumpWidget(app(repo));
    await tester.pumpAndSettle();
    expect(repo.switches, isEmpty, reason: 'the profile company is resumed without a switch');
    final container = ProviderScope.containerOf(tester.element(find.byType(HomeScreen)));
    expect(container.read(companyDbProvider).companyId, 'c-alpha');

    await tester.tap(find.byTooltip('Switch company'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Beta Stores'));
    await tester.pumpAndSettle();
    expect(container.read(activeCompanyProvider).name, 'Beta Stores');
    expect(container.read(companyDbProvider).companyId, 'c-beta');
  });

  testWidgets('a member of a blocked company is told so, not asked to register', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([closed])));
    await tester.pumpAndSettle();
    expect(find.byKey(const Key('companyBlocked')), findsOneWidget);
    expect(find.textContaining('has been blocked'), findsOneWidget);
    expect(find.byType(RegisterCompanyScreen), findsNothing);
  });

  testWidgets('no company: the e-mail registers its company and works in it', (tester) async {
    final repo = FakeCompanyRepository([]);
    await tester.pumpWidget(app(repo));
    await tester.pumpAndSettle();
    expect(find.byType(RegisterCompanyScreen), findsOneWidget);
    expect(find.text('New company'), findsNothing);

    await tester.ensureVisible(find.byKey(const Key('register')));
    await tester.tap(find.byKey(const Key('register')));
    await tester.pump();
    expect(find.text('Enter the company name'), findsOneWidget);
    expect(find.text('Choose the state'), findsOneWidget);

    await tester.enterText(find.byKey(const Key('company-name')), 'Gamma Agencies');
    await tester.enterText(find.byKey(const Key('company-mobile')), '9876543210');
    await tester.enterText(find.byKey(const Key('company-address')), '4 Market Street');
    await tester.enterText(find.byKey(const Key('company-city')), 'Salem');
    await tester.enterText(find.byKey(const Key('company-pincode')), '636001');
    await tester.ensureVisible(find.byKey(const Key('company-state')));
    await tester.tap(find.byKey(const Key('company-state')));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Bihar').last);
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.byKey(const Key('register')));
    await tester.tap(find.byKey(const Key('register')));
    await tester.pumpAndSettle();

    expect(repo.registered.single.toJson(), {
      'name': 'Gamma Agencies', 'mobile': '9876543210', 'address': '4 Market Street', 'city': 'Salem',
      'state': 'BIHAR', 'pincode': '636001',
    });
    expect(find.byType(HomeScreen), findsOneWidget);
    expect(find.text('Gamma Agencies'), findsOneWidget);
  });

  test('sign-up details read back from the user metadata', () {
    final d = CompanyDetails.fromJson({'name': 'Delta', 'state': 'Tamil Nadu', 'pincode': '600001'})!;
    expect(d.name, 'Delta');
    expect(IndianStates.codeOf(d.state), 'TAMILNADU');
    expect(CompanyDetails.fromJson(null), isNull);
    expect(validateGstin('33abcde1234f1z5'), isNull);
    expect(validateGstin('33ABCDE1234'), isNotNull);
  });

  testWidgets('the platform administrator may create a company', (tester) async {
    await tester.pumpWidget(app(FakeCompanyRepository([closed], admin: true)));
    await tester.pumpAndSettle();
    expect(find.text('New company'), findsOneWidget);
    await tester.tap(find.text('New company'));
    await tester.pumpAndSettle();
    expect(find.text("Customer's e-mail (owner, optional)"), findsOneWidget);
  });
}
