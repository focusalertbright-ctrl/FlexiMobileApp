import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../company/application/company_providers.dart';
import '../data/master_repositories.dart';

// Built on companyDbProvider: a company switch or sign-out rebuilds them, so no query leaves the locked company.
final customerRepositoryProvider = Provider<CustomerRepository>((ref) => CustomerRepository(ref.watch(companyDbProvider)));
final productRepositoryProvider = Provider<ProductRepository>((ref) => ProductRepository(ref.watch(companyDbProvider)));
final cityRepositoryProvider = Provider<CityRepository>((ref) => CityRepository(ref.watch(companyDbProvider)));
final paymentTermRepositoryProvider = Provider<PaymentTermRepository>((ref) => PaymentTermRepository(ref.watch(companyDbProvider)));
final unitRepositoryProvider = Provider<UnitRepository>((ref) => UnitRepository(ref.watch(companyDbProvider)));
final lookupRepositoryProvider = Provider<LookupRepository>((ref) => LookupRepository(ref.watch(companyDbProvider)));

/// Tax Master, loaded once per company (voucher lines and their totals).
final taxesProvider = FutureProvider((ref) => ref.watch(lookupRepositoryProvider).taxes());
