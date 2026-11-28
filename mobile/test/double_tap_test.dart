import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/core/request_id.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/core/widgets/single_flight.dart';
import 'package:manishee/features/masters/data/bank_repository.dart';
import 'package:manishee/features/masters/presentation/bank_screens.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/transactions/domain/voucher_draft.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';

import 'pos_test.dart' show pumpPayment;

// Rapid taps send one request: a button greyed by a busy flag still takes a second tap in the same frame (its
// callback was taken at the last build), so each handler checks its flag, or holds a lock, before anything else.

class SlowBanks implements BankRepository {
  final release = Completer<void>();
  int saves = 0;

  @override
  Future<RpcResult> save(Bank b) async {
    saves++;
    await release.future;
    return const RpcResult(ok: true, id: 1);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class _Probe extends StatefulWidget {
  const _Probe();

  @override
  State<_Probe> createState() => ProbeState();
}

class ProbeState extends State<_Probe> with SingleFlight {
  @override
  Widget build(BuildContext context) => const SizedBox();
}

void main() {
  testWidgets('SingleFlight: a second run while the first runs does nothing; after it ends, it runs again', (tester) async {
    await tester.pumpWidget(const _Probe());
    final state = tester.state<ProbeState>(find.byType(_Probe));
    final gate = Completer<void>();
    var runs = 0;
    Future<void> action() async {
      runs++;
      await gate.future;
    }

    final first = state.singleFlight('save', action);
    unawaited(state.singleFlight('save', action));
    unawaited(state.singleFlight('save', action));
    expect(runs, 1);
    expect(state.isRunning('save'), isTrue);
    gate.complete();
    await first;
    expect(state.isRunning('save'), isFalse);
    await state.singleFlight('save', action);
    expect(runs, 2);
  });

  testWidgets('a new bank: three quick taps on Save send one save', (tester) async {
    final repo = SlowBanks();
    await tester.pumpWidget(ProviderScope(
      overrides: [bankRepositoryProvider.overrideWithValue(repo), accessProvider.overrideWith((ref) async => Access.everything)],
      child: const MaterialApp(home: BankFormScreen()),
    ));
    await tester.pumpAndSettle();
    await tester.enterText(find.byKey(const Key('bankName')), 'HDFC Current');
    // The tick in the app bar; no frame between the taps, so it has not greyed yet.
    await tester.tap(find.byTooltip('Save'));
    await tester.tap(find.byTooltip('Save'));
    await tester.tap(find.byTooltip('Save'));
    expect(repo.saves, 1);
    repo.release.complete();
    await tester.pumpAndSettle();
    expect(repo.saves, 1);
  });

  testWidgets('POS: two quick taps on Complete sale save one bill', (tester) async {
    final repo = await pumpPayment(tester);
    final gate = Completer<void>();
    repo.hold = gate.future;
    await tester.ensureVisible(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    await tester.tap(find.byKey(const Key('payComplete')));
    expect(repo.calls, 1);
    gate.complete();
    await tester.pumpAndSettle();
    expect(repo.calls, 1);
    expect(repo.saved, hasLength(1));
  });

  test('a request id: a random UUID (version 4), one per draft, the same for every try of it', () {
    final uuid = RegExp(r'^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$');
    final ids = {for (var i = 0; i < 1000; i++) newRequestId()};
    expect(ids, hasLength(1000));
    expect(ids.every(uuid.hasMatch), isTrue);
    final d = VoucherDraft(type: VoucherTypes.salesInvoice);
    expect(d.requestId, d.requestId);
    expect(VoucherDraft(type: VoucherTypes.salesInvoice).requestId, isNot(d.requestId));
  });
}
