# Manishee mobile (Flutter)

Manishee Billing for Android and iOS on the shared Supabase database (`../supabase`, see
`../docs/migration/supabase.md`).

## Run

1. Apply `../supabase/migrations` to the Supabase project (`supabase db push`).
2. `cp env.example.json env.json` and fill in the project URL and its publishable key (or the legacy anon key). `env.json` is not
   committed.
3. `flutter run --dart-define-from-file=env.json`

Tests: `flutter test`.

## Layout

```
lib/
  main.dart                  Supabase.initialize, ProviderScope
  app/                       MaterialApp, the sign-in / company gate, home shell
  core/config/env.dart       SUPABASE_URL, SUPABASE_PUBLISHABLE_KEY (--dart-define)
  core/supabase/             the client provider, CompanyScopedDb
  core/errors/               user-facing error text
  features/
    auth/                    e-mail sign-in / sign-up (Supabase Auth)
    company/                 memberships, the active company, switch / create
    masters/                 Accounts, Products: lists, search, create / edit (save_account, save_product)
    transactions/            Sales Invoice, Purchase Bill, returns, Receipt, Payment, Journal (save_voucher)
    reports/                 Registers / invoice history, Stock Summary, Day Book, Ledger, Bill Outstanding,
                             Trial Balance, Profit & Loss, Balance Sheet (the report_* RPCs)
```

Each feature: `data/` (repositories), `domain/` (models, rules), `application/` (Riverpod providers),
`presentation/` (screens).

## The company lock

After sign-in `CompanyController` (`features/company/application`) loads the user's memberships and resumes the
profile's active company. A user with one company is switched to it; with several they choose; with none they
create one (`create_company`). Switching goes through `switch_company` on the server.

Repositories never use the Supabase client for data. They take `companyDbProvider`, a `CompanyScopedDb` bound to the
locked company:

```dart
final customerRepositoryProvider = Provider((ref) => CustomerRepository(ref.watch(companyDbProvider)));

// in the repository
db.select('fl_customermaster', 'fmasterid, fname').eq('fisgrp', 0);   // ...&company_id=eq.<company>
db.insert('fl_bankmaster', row);                                       // row + company_id
db.rpc('report_day_book', params: {'p_from': from, 'p_to': to});      // + p_company_id
```

A row naming another company is refused before it is sent; on the server, RLS refuses it anyway. On a company switch
or sign-out every provider built on `companyDbProvider` is rebuilt, and the home screen is keyed on the company, so no
screen keeps the previous company's data.

## Masters and vouchers

Every master lookup opens `MasterSearchScreen` (`features/masters/presentation/master_search.dart`): the box has focus,
results follow the typing, Up / Down / Enter / Esc work with a hardware keyboard. A voucher box offers only what the
server will accept (`voucher_choices`: Transaction Settings' groups). The form's totals come from the app's port of the
desktop calculator; `save_voucher` recalculates, checks and writes everything in one transaction and its messages land
on the fields they concern (`RpcResult.errors`: `partyId`, `lines.0.quantity`, `custom.3`, ...). A stock shortage asks
"Do you want to continue?" and saves again with `confirmNegativeStock`.

## Reports

Every report is worked out on the server (`report_*` RPCs, SECURITY INVOKER, refusing any company but the locked one)
for a period that starts as the working financial year to date (`ReportFrame`). Lines open what is behind them: a
voucher the app enters, or an account's ledger from Trial Balance, Profit & Loss and Balance Sheet.
`test/report_test.dart` runs the repository on the server's own answers for Manishee00002 (names anonymised):
the Sales Register's 45 invoices total 5,62,975.00 as on SQL Server, and the day book, trial balance and balance
sheet balance.
