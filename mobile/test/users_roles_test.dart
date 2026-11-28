import 'package:flutter/material.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/home_screen.dart';
import 'package:manishee/app/menu_catalog.dart';
import 'package:manishee/core/supabase/rpc_result.dart';
import 'package:manishee/features/auth/application/auth_providers.dart';
import 'package:manishee/features/auth/data/auth_repository.dart';
import 'package:manishee/features/auth/presentation/login_screen.dart';
import 'package:manishee/features/company/application/company_providers.dart';
import 'package:manishee/features/company/data/financial_year_repository.dart';
import 'package:manishee/features/company/domain/company.dart';
import 'package:manishee/features/reminders/application/reminder_providers.dart';
import 'package:manishee/features/reports/presentation/monthly_chart.dart';
import 'package:manishee/features/security/rights.dart';
import 'package:manishee/features/security/users.dart';
import 'package:manishee/features/security/users_screens.dart';
import 'package:manishee/features/transactions/application/voucher_providers.dart';
import 'package:manishee/features/transactions/domain/voucher_types.dart';
import 'package:shared_preferences/shared_preferences.dart';

/// A Billing role: Sales Invoice (view, add) and its register only.
const billing = Access(rights: {'Sales Invoice,view', 'Sales Invoice,add', 'Sales Report,view'}, name: 'Ravi', role: 'Billing', userName: 'ravi');

Future<void> pumpHome(WidgetTester tester, Access access) async {
  tester.view.physicalSize = const Size(1080, 2400);
  tester.view.devicePixelRatio = 2.5;
  addTearDown(tester.view.reset);
  await tester.pumpWidget(ProviderScope(
    overrides: [
      activeCompanyProvider.overrideWithValue(const CompanySession(companyId: 'c-mkm', name: 'MKM Industries', role: 'member')),
      canCreateCompanyProvider.overrideWith((ref) async => false),
      accessProvider.overrideWith((ref) async => access),
      workingYearProvider.overrideWith((ref) async =>
          WorkingYear(years: [FinancialYear(id: 2, start: DateTime(2026, 4, 1), end: DateTime(2027, 3, 31))], currentId: 2)),
      monthlyTradeProvider.overrideWith((ref) async => null),
      dueRemindersProvider.overrideWith((ref) async => const []),
      recentVouchersProvider.overrideWith((ref) async => const []),
    ],
    child: const MaterialApp(home: HomeScreen()),
  ));
  await tester.pumpAndSettle();
}

class FakeUsers implements UsersRepository {
  final saved = <(int, String, Set<String>)>[];

  @override
  Future<RpcResult> saveRole(int id, String name, Set<String> rights) async {
    saved.add((id, name, rights));
    return const RpcResult(ok: true, id: 1);
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

class FakeAuth implements AuthRepository {
  final staff = <(String, String, String)>[];

  @override
  Future<void> signInStaff({required String adminEmail, required String userName, required String password}) async =>
      staff.add((adminEmail, userName, password));

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

void main() {
  setUp(() => SharedPreferences.setMockInitialValues({}));

  test('each voucher type and register has its rights item, as the server checks', () {
    expect(voucherRight(VoucherTypes.salesReturn), 'Sales Return');
    expect(voucherRight(VoucherTypes.openingBalance), 'Opening Balance');
    expect(registerRight(VoucherTypes.salesInvoice), 'Sales Report');
    expect(registerRight(VoucherTypes.purchaseBill), 'Purchase Bill Report');
    expect(registerRight(VoucherTypes.receipt), 'Receipt Report');
    final everyItem = {for (final s in rightSections) for (final i in s.items) i.name};
    for (final t in VoucherTypes.reported) {
      expect(everyItem, contains(voucherRight(t)), reason: '${t.title} can be granted');
      expect(everyItem, contains(registerRight(t)), reason: '${t.title} register can be granted');
    }
    for (final m in [...masters, ...favouriteReports]) {
      for (final r in m.rights) {
        expect(everyItem, contains(r), reason: '${m.title} can be granted');
      }
    }
  });

  test('access: everything, or the role\'s entries only', () {
    expect(Access.everything.can('Anything', 'delete'), isTrue);
    expect(billing.can('Sales Invoice', 'add'), isTrue);
    expect(billing.can('Sales Invoice', 'delete'), isFalse);
    expect(billing.can('Purchase Bill'), isFalse);
    expect(dayBook.allowedFor(billing), isFalse);
    expect(companyItems.firstWhere((i) => i.title == 'Users').allowedFor(billing), isFalse, reason: 'only owners and admins');
  });

  testWidgets('a Billing user sees only Sales Invoice and its register', (tester) async {
    await pumpHome(tester, billing);
    expect(find.byKey(Key('quick-entry-${VoucherTypes.salesInvoice.index}')), findsOneWidget);
    expect(find.byKey(Key('quick-entry-${VoucherTypes.receipt.index}')), findsNothing);

    await tester.tap(find.byKey(const Key('nav-entries')));
    await tester.pumpAndSettle();
    expect(find.byKey(Key('entry-${VoucherTypes.salesInvoice.index}')), findsOneWidget);
    expect(find.byKey(Key('entry-${VoucherTypes.purchaseBill.index}')), findsNothing);

    await tester.tap(find.byKey(const Key('nav-reports')));
    await tester.pumpAndSettle();
    expect(find.text('Sales Register'), findsOneWidget);
    expect(find.text('Day Book'), findsNothing);
    expect(find.text('Purchase Register'), findsNothing);

    await tester.tap(find.byKey(const Key('nav-more')));
    await tester.pumpAndSettle();
    expect(find.text('Ravi'), findsOneWidget);
    expect(find.textContaining('Role: Billing'), findsOneWidget);
    expect(find.byKey(const Key('menu-users')), findsNothing);

    await tester.tap(find.byKey(const Key('nav-masters')));
    await tester.pumpAndSettle();
    expect(find.text('Your role does not include any masters.'), findsOneWidget);
  });

  testWidgets('a blocked user sees only the way out', (tester) async {
    await pumpHome(tester, const Access(blocked: true));
    expect(find.byKey(const Key('userBlocked')), findsOneWidget);
    expect(find.byKey(const Key('nav-home')), findsNothing);
  });

  testWidgets('the role editor: an action brings View; View off clears the item; unknown rights are kept', (tester) async {
    tester.view.physicalSize = const Size(1080, 2400);
    tester.view.devicePixelRatio = 2.5;
    addTearDown(tester.view.reset);
    final users = FakeUsers();
    await tester.pumpWidget(ProviderScope(
      overrides: [usersRepositoryProvider.overrideWithValue(users)],
      child: const MaterialApp(home: RoleEditorScreen(role: Role(id: 4, name: 'Billing', rights: {'Contra Desk,view'}))),
    ));
    await tester.tap(find.text('Sales'));
    await tester.pumpAndSettle();
    await tester.tap(find.byKey(const Key('right-Sales Invoice-add')));
    await tester.pump();
    await tester.tap(find.byKey(const Key('right-Sales Return-delete')));
    await tester.pump();
    await tester.tap(find.byKey(const Key('right-Sales Return-view')));
    await tester.pump();
    await tester.tap(find.byKey(const Key('saveRole')));
    await tester.pumpAndSettle();
    expect(users.saved.single.$1, 4);
    expect(users.saved.single.$3, {'Contra Desk,view', 'Sales Invoice,add', 'Sales Invoice,view'});
  });

  for (final width in [393.0, 360.0]) {
    testWidgets('the sign-in switch shows "Administrator" whole on a ${width.toInt()} pt wide phone', (tester) async {
      tester.view.physicalSize = Size(width * 2.75, 851 * 2.75);
      tester.view.devicePixelRatio = 2.75;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(ProviderScope(
        overrides: [authRepositoryProvider.overrideWithValue(FakeAuth())],
        child: const MaterialApp(home: LoginScreen()),
      ));
      await tester.pumpAndSettle();
      final label = find.text('Administrator');
      final paragraph = tester.renderObject<RenderParagraph>(label);
      expect(paragraph.didExceedMaxLines, isFalse, reason: 'not cut to "Administr..."');
      final box = tester.getRect(find.ancestor(of: label, matching: find.byType(FittedBox)));
      final text = tester.getRect(label);
      expect(box.inflate(.5).contains(text.topLeft) && box.inflate(.5).contains(text.bottomRight), isTrue, reason: 'inside its half');
      expect(tester.takeException(), isNull, reason: 'no overflow');
    });
  }

  testWidgets('sign in as a user: the administrator\'s e-mail, the user name and the user\'s password', (tester) async {
    final auth = FakeAuth();
    await tester.pumpWidget(ProviderScope(
      overrides: [authRepositoryProvider.overrideWithValue(auth)],
      child: const MaterialApp(home: LoginScreen()),
    ));
    expect(find.byKey(const Key('userName')), findsNothing, reason: 'the administrator gives only e-mail and password');
    await tester.tap(find.text('User'));
    await tester.pumpAndSettle();
    expect(find.text('Administrator\'s e-mail'), findsOneWidget);
    expect(find.text('New user? Create an account'), findsNothing);
    await tester.enterText(find.byKey(const Key('email')), 'owner@shop.com');
    await tester.enterText(find.byKey(const Key('userName')), 'ravi');
    await tester.enterText(find.byKey(const Key('password')), 'secret1');
    await tester.ensureVisible(find.byKey(const Key('submit')));
    await tester.tap(find.byKey(const Key('submit')));
    await tester.pumpAndSettle();
    expect(auth.staff, [('owner@shop.com', 'ravi', 'secret1')]);
  });
}
