import 'dart:typed_data';

import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/supabase/company_scoped_db.dart';
import '../../../core/supabase/supabase_providers.dart';
import '../../auth/application/auth_providers.dart';
import '../data/company_details_repository.dart';
import '../data/company_logo_repository.dart';
import '../data/company_repository.dart';
import '../data/financial_year_repository.dart';
import '../domain/company.dart';
import '../domain/company_details.dart';

final companyRepositoryProvider = Provider<CompanyRepository>((ref) => CompanyRepository(ref.watch(supabaseClientProvider)));

/// The company the session works in. Loaded after sign-in: the profile's active company if the user may still use
/// it, otherwise their only company (switched to on the server), otherwise the user registers it (one company per
/// e-mail; only a platform administrator chooses among several). Rebuilt on every sign-in / sign-out, and after
/// [switchTo] / [register] / [create].
final companyControllerProvider = AsyncNotifierProvider<CompanyController, CompanyState>(CompanyController.new);

class CompanyController extends AsyncNotifier<CompanyState> {
  @override
  Future<CompanyState> build() async {
    final userId = ref.watch(currentUserIdProvider);
    if (userId == null) return const SignedOut();
    return _load(userId);
  }

  CompanyRepository get _repo => ref.read(companyRepositoryProvider);

  Future<CompanyState> _load(String userId) async {
    final memberships = await _repo.memberships(userId);
    final resolution = resolveCompany(await _repo.activeCompanyId(userId), memberships);
    switch (resolution) {
      case ResumeCompany(:final membership):
        return CompanyActive(CompanySession.of(membership), memberships);
      case SwitchToOnly(:final membership):
        await _repo.switchCompany(membership.companyId);
        return CompanyActive(CompanySession.of(membership), memberships);
      case AskForCompany(:final memberships):
        return ChooseCompany(memberships);
      case NoCompanyYet():
        return const NoCompany();
      // The platform administrator is never kept out: they choose (or create) a company to work in.
      case BlockedCompanies(:final memberships):
        return await _repo.isPlatformAdmin() ? const NoCompany() : CompanyBlocked([for (final m in memberships) m.name]);
    }
  }

  Future<void> switchTo(String companyId) => _change(() => _repo.switchCompany(companyId));

  Future<void> register(CompanyDetails details) => _change(() => _repo.registerCompany(details));

  Future<void> create(String name, {String ownerEmail = ''}) => _change(() => _repo.createCompany(name, ownerEmail: ownerEmail));

  /// Re-reads the memberships (e.g. after being added to a company).
  Future<void> refresh() => _change(() async {});

  Future<void> _change(Future<void> Function() action) async {
    final userId = ref.read(currentUserIdProvider);
    if (userId == null) return;
    final previous = state;
    state = const AsyncLoading<CompanyState>();
    try {
      await action();
      state = AsyncData(await _load(userId));
    } catch (e) {
      // Stay where the user was; the caller shows the error.
      state = previous;
      rethrow;
    }
  }
}

/// May the signed-in user create companies (the platform administrator)? False when signed out.
final canCreateCompanyProvider = FutureProvider<bool>((ref) async {
  if (ref.watch(currentUserIdProvider) == null) return false;
  return ref.watch(companyRepositoryProvider).isPlatformAdmin();
});

/// The locked company. Only read below the company gate (CompanyActive); anywhere else it is a programming error.
final activeCompanyProvider = Provider<CompanySession>((ref) {
  final state = ref.watch(companyControllerProvider).value;
  if (state is CompanyActive) return state.session;
  throw StateError('No active company: activeCompanyProvider was read outside the company gate');
});

/// Data access for the locked company. Every repository of masters, transactions and reports is built from this,
/// so a company switch or sign-out rebuilds them all, and no query can leave the company.
final companyDbProvider = Provider<CompanyScopedDb>(
  (ref) => CompanyScopedDb(ref.watch(supabaseClientProvider), ref.watch(activeCompanyProvider).companyId),
);

final companyDetailsRepositoryProvider = Provider<CompanyDetailsRepository>((ref) => CompanyDetailsRepository(ref.watch(companyDbProvider)));

/// The locked company's details. Incomplete (registered at sign-up with its name only), its owner or admin is asked
/// for the rest before the app opens; invalidate it after saving them.
final companyDetailsProvider = FutureProvider<CompanyDetails>((ref) => ref.watch(companyDetailsRepositoryProvider).load());

final companyLogoRepositoryProvider = Provider<CompanyLogoRepository>((ref) => CompanyLogoRepository(ref.watch(companyDbProvider)));

/// The locked company's logo, shown beside its name and printed on its bills; invalidate it after a change.
final companyLogoProvider = FutureProvider<CompanyLogo>((ref) => ref.watch(companyLogoRepositoryProvider).load());

/// The logo a print carries ([pos]: a POS bill, else an invoice / voucher); null when that print leaves it off, there
/// is none, or it cannot be read (the bill prints without it).
Future<Uint8List?> logoForPrint(WidgetRef ref, {required bool pos}) =>
    ref.read(companyLogoProvider.future).then<Uint8List?>((l) => l.forPrint(pos: pos), onError: (_) => null);

final financialYearRepositoryProvider =Provider<FinancialYearRepository>((ref) => FinancialYearRepository(ref.watch(companyDbProvider)));

/// The locked company's financial years and the working one. Loading it rolls over to a new year when the latest one
/// has ended (roll_financial_year), so it is read once the company is open; invalidate it after a switch.
final workingYearProvider = FutureProvider<WorkingYear>((ref) => ref.watch(financialYearRepositoryProvider).load());
