import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../company/application/company_providers.dart';
import '../data/voucher_repository.dart';
import '../domain/voucher_settings.dart';
import '../domain/voucher_types.dart';

final voucherRepositoryProvider = Provider<VoucherRepository>((ref) => VoucherRepository(ref.watch(companyDbProvider)));

/// A voucher type's Transaction Settings of the locked company.
final voucherSettingsProvider = FutureProvider.family<VoucherSettings, VoucherType>((ref, type) => ref.watch(voucherRepositoryProvider).settings(type));

final companyStateProvider = FutureProvider<int>((ref) => ref.watch(voucherRepositoryProvider).companyState());

/// The vouchers last made in the working financial year (the home screen's Recent entries); invalidate after a save.
final recentVouchersProvider = FutureProvider.autoDispose<List<(VoucherType, VoucherListItem)>>((ref) async {
  final year = (await ref.watch(workingYearProvider.future)).current;
  if (year == null) return const [];
  final rows = await ref.watch(voucherRepositoryProvider).recent(yearId: year.id);
  return [
    for (final (index, v) in rows)
      if ([...VoucherTypes.all, VoucherTypes.pos].where((t) => t.index == index).firstOrNull case final t?) (t, v),
  ];
});
