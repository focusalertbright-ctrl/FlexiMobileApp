# Manishee Billing → Supabase (Phase 1: schema, RLS, reports)

The Flutter app's database: one Supabase project for every company. The tables are the ones the ASP.NET Core web
uses (`fl_*`, `flview_*`), with the same columns, plus `company_id`. Migrations: `supabase/migrations/`.

| File | Content |
|---|---|
| `20261018000100_tenancy.sql` | `companies`, `profiles`, `company_users`; `app.current_company_id()`; per-company ids; secrets; `create_company`, `switch_company`, `add_company_member`; Storage bucket `manishee` |
| `20261018000200_manishee_tables.sql` | **Generated** by `tools/migration/gen-supabase-schema.ps1 -Database Manishee00001`: 141 tables (136 of a company database + 5 GST tables), keys, the 36 legacy foreign keys, indexes, RLS |
| `20261018000300_manishee_views.sql` | All 50 `flview_*` views |
| `20261018000400_reports.sql` | Report RPCs |
| `20261018000500_isolation_guard.sql` | `app.tenant_isolation_problems()`; the migration fails if it returns a row |
| `20261019000100_vouchers.sql` | Vouchers: `save_voucher`, `delete_voucher`, `voucher_input`, `voucher_settings`, `voucher_choices`, `voucher_open_bills`, `next_voucher_number`; `flview_voucherlist` |
| `20261019000200_masters.sql` | Account / Product Master records: `save_account`, `save_product`, `delete_master`, `master_settings` |
| `20261020000100_report_registers.sql` | Voucher registers by party (Invoice History); the party / account by the type's side |
| `20261021000100_customer_email_access.sql` | Customers by e-mail: invites (accepted on a confirmed e-mail), members, the template locked out |
| `20261021000200_template_company.sql` | **Generated** by `tools/migration/export-company.ps1 -Database Manishee00002 -Template`: the seed of new companies |

## Company isolation

- A legacy database (`Manishee00001`) becomes a `companies` row. Each Manishee table has `company_id uuid not null`, first
  in its primary key: `(company_id, fmasterid)`, `(company_id, hid)`, ... Tables without a key (`fl_billadjust`,
  `fl_stock`, the `*delete` tables, ...) get `rowid`; `fl_stock` keeps its daily key unique.
- A user works in one company at a time: `profiles.company_id`, valid only while they are an active member of it
  (`company_users`). `app.current_company_id()` returns it, or NULL (then every query returns nothing). Switching is
  `switch_company(id)`; `profiles.company_id` cannot be written directly.
- Every table: RLS with SELECT / INSERT / UPDATE / DELETE policies on `company_id = app.current_company_id()`;
  `company_id` defaults to it. `authenticated` gets only those four privileges (Supabase's default ALL would include
  TRUNCATE, which RLS does not cover); `anon` gets nothing.
- The legacy foreign keys are `(company_id, col) → (company_id, id)`: a voucher can only point at its own company's
  accounts, products, ... (deferred, so rows can be written in any order in a transaction).
- Views are `security_invoker` and join every lookup on `company_id`. Report functions are SECURITY INVOKER, take
  `p_company_id` and refuse any company but the caller's active one (`app.require_company`).
- Files: bucket `manishee`, path `<company_id>/...`; policies allow only the active company's folder.

## Differences from the SQL Server schema

| Legacy | Supabase | Why |
|---|---|---|
| Mixed-case names (`fGSTIN`, `RoleId`, `fl_shipTomastersettings`) | lower case (`fgstin`, `roleid`, `fl_shiptomastersettings`) | PostgreSQL folds unquoted names |
| Identity / `MAX + 1` ids per database | numbered per company by a trigger (`app_private.company_sequences`); an explicit id moves the counter past it | the code relies on fixed seed ids (group 9 Sundry Creditors, 18 Sundry Debtors, 23 Purchase Account) |
| `image` / `varbinary` columns (logo, photos, signatures, attachments, e-mail file) | `text`: the Storage object path | files belong in Storage, not in rows the phone downloads |
| Custom fields `fcustomN` / `fextraN` whose type each company sets (the web ALTERs the column) | `text` | one shared table cannot have a per-company column type; the app converts by the field's `dtype` setting |
| Passwords / tokens: `fl_user.pass`, `confirm_password`, `email_password`; `fl_companydetails.fpassword`, `fcnfrmpass`; `fl_emailsettings.fpassword`; `fl_emailprintsettings.fpassword`; `fl_whatsapp.ftoken`; `fl_gstconfiguration.fcol12`, `fcol14` | not columns; `app_private.company_secrets` via `set_company_secret` / `company_secret_exists`, read only by `service_role` (Edge Functions) | every member of a company could read a column. Sign-in is Supabase Auth; `fl_user.auth_user_id` links the Manishee user |
| `fl_licensedetails` (separate TFlxy database) | `companies.plan`, `max_users`, `valid_until` | the licence is the subscription |
| `fl_patchstatus` | dropped | SQL Server patch log |
| `flview_remainders` "Remainder Date" / "Periodic Date" | `remainder_date` / `periodic_date` | |
| `flview_GetCompanyDetails` Password / Confirmpass | dropped (`flview_getcompanydetails`) | secrets |
| `float` amounts | `double precision` | same values and rounding as the web; changing to `numeric` is a separate decision |

`fl_gstconfiguration`, `fl_gstvouchertype`, `fl_einvoice`, `fl_ewaybill`, `fl_eexport` are not in a fresh company
database; their columns are those `Manishee.Data/Gst/*` writes.

## Customers by e-mail

One database holds every customer's companies, each row with its `company_id`. A customer is their e-mail: they sign
in with it (Supabase Auth) and see only the companies it belongs to (`company_users`), one at a time. An owner or
admin gives the company to another e-mail with `add_company_member`: a member at once when that e-mail has a confirmed
account, else an invite (`company_invites`) that becomes membership when the person signs up **and confirms** the
e-mail - never on an unconfirmed sign-up. `company_members` lists them, `remove_company_member` takes one out. The
template company is never visible and cannot be switched to.

A customer's existing desktop database becomes their company with
`tools/migration/export-company.ps1 -Database Manishee000NN -OwnerEmail owner@example.com -Out x.sql` (run the SQL as
the database owner, not as a migration): every row of it under a new company id, and an owner invite for that e-mail.
For the hosted project add `-ChunkBytes 700000` and run the parts in order with
`npx supabase db query --linked -f <part>` (the Management API takes about 1 MB a request). Tables are written
referenced-first, each part is one transaction; if a part fails, `delete from companies where id = '<company>'` removes
what was loaded and the parts can run again. Manishee00001 was loaded so on 2026-10-18 (as "Manishee", renamed from its desktop name,
owner bhav2selva@gmail.com; every table's row count equal to SQL Server's, its postings balanced).

## New companies

`create_company(name)` makes the caller the owner, switches to it, and copies the template company's setting and
master rows (`app.tenant_tables.kind` = setting / master), the way the desktop's creation script seeds a database.
The template is Manishee00002 reduced to what a new company starts from: every setting table (transaction, footer,
report, print, master, inventory settings, voucher types, financial years and their numbering), taxes, units, states,
cities, roles, the standard account groups and ledgers (ids 0-30, the desktop's seed, and its purchase ledger), the top
group of each other tree master, user 1 (Administrator), the company row with its name and identifiers blank. Not its
customers, suppliers, products, rates, vouchers, bank accounts, GST / mail / WhatsApp settings; the print layouts'
embedded pictures (another business's logo) are replaced by a transparent pixel. One layout keeps a terms text
("50% PAYMENT ALONGWITH WORK ORDER ...") a company may want to change.

## Reports (RPC)

All take `p_company_id` first. Posting rule (every posted voucher's rows sum to 0): a row posts `fdebitamount` to
`fdebitacc` and `fcreditamount` to `fcreditacc`, signed credit − debit; approved (`fsuspendflg 0`) rows with
`ffinupdate 1` only (`flview_postings`).

| Function | Source |
|---|---|
| `report_voucher_register(company, type, from, to, suspended_only, party)`, `report_sales_register` (3000) | web voucher reports, corrected totals (reports.md); a party = its history. Receipts / payments take the party from `fcreditacc` |
| `report_stock_summary(company, from, to, products[], warehouses[])` | `stock-summary.sql` |
| `report_bill_outstanding(company, receivables, party, from, to)` | `AgeingReportRepository.BillsAsync` |
| `report_day_book`, `report_ledger`, `report_trial_balance` | new (posting rule above) |
| `report_profit_and_loss`, `report_balance_sheet` | new: by the account's primary group (`fgtype` 1 assets, 2 liabilities, 3 control → balance sheet; others → P&L); stock from Stock Summary unless `p_stock_from_inventory => false` |

Not yet: Stock Ledger and Stock Reconciliation (their valuation loop), the configurable report columns
(`fl_reportvchcolumn` over `flview_datareport`; the view is there).

## Vouchers and masters (Phase 3)

The server is authoritative. `save_voucher(company, type, input, suspend)` takes what the user entered - the web's
`VoucherInput` as JSON - and does `VoucherWriteService` + `VoucherWriteRepository` in one transaction: rights (the role's
`Rights` string; company owners / admins and Manishee user 1 have all), Transaction Settings (party / account groups,
modes, custom fields, footer inputs, round-off), the desktop's arithmetic (`app.calc_line`: 15 significant digits, half
away from zero; automatic round-off half to even), numbering from FinancialYear Setting, then `fl_header`, `fl_data`
(lines, footer and round-off posting rows), `fl_screendata`, `fl_extrabodyN`, `fl_screenfooter`, `fl_customheaderN`,
`fl_attachheader`, `fl_headerpost`, bills (`fl_billadjust`: new reference / on account + adjustments), average cost
and `fl_stock`. Edit, suspend and delete (archived to the `*delete` tables) as the web does them. It answers
`{ok, id, number}`, `{ok: false, errors: {field: message}}`, `{message}` or `{confirm}` (a stock shortage to accept).
The app's calculator (`mobile/lib/features/transactions/domain/voucher_calculator.dart`) only shows totals while typing.

Masters: `save_account` / `save_product` follow `TreeMasterService` (settings modes, GSTIN / PAN, group-type families,
units, Rate Master rows written only when changed); `delete_master` refuses records any voucher uses.

Estimation (3201) and Delivery Note (3401) in the app: on the home screen's Transactions with the other vouchers (and in
the voucher report), as the web defines them: customer, Sales A/c, Customer Order No; Delivery Note adds shipping and
posts no accounts (FinanceOff), so it offers no bill adjustment whatever its Transaction Settings say. Both hide the Sales A/c box
(the form keeps GST Sales, else the first regular sales account, as save_voucher needs one) and their lines leave out
Discount and Description. A company whose
Transaction Settings have no grid for them (Manishee's desktop never set them up) has no line columns to enter until it
gets one.

Petty Cash (3801) in the app: Paid To lists the accounts the Account Master lists (bank, cash, customer, supplier,
income, expense, purchase, sales, trading expenses; no groups, Opening / Closing Stock or the Opening Balance Control
A/c), whatever its Transaction Settings default to - `app.journal_accounts`, so `voucher_choices` and `save_voucher`
agree (20261202000100). The form is the amount and Remarks alone: no footer inputs (TCS %, Overall Discount, Overall
Freight) and no Net card; an edited voucher keeps any footer values it already stores. Remarks is the Reference No box
renamed (fcustomerorderno, at most 100 characters; 20261203000100), as Journal calls it Narration.

Opening Stock (201), Stock Adjustment+ (301) and Stock Adjustment- (1001) in the app: the line has no Tax box and the
line list shows no tax name; the line still carries the product's own tax, as picked.

Reminders (fl_remainder; frm_remainders, Form1's reminder grid; 20261204000100): Masters › Reminders lists, adds, edits
and deletes them (`save_reminder` / `delete_reminder`, rights "Reminder": Name required (70) and not a duplicate of a
live reminder, Description (1000), Reminder Date, Periodic Weekly / Monthly / Quarterly / Annually / Biannually,
Remind before in whole days). The home screen's bell shows how many are due (`due_reminders`: date - the company's
today <= Remind before, overdue ones too); its list has Done (`reminder_done`), which moves a reminder to its next
date. The desktop's Done is put right there: Weekly adds 7 days (it added 6), an overdue reminder goes to its first
date after today (it stopped at today and stayed due), and months count from the reminder's own date (31 Jan, 28 Feb,
31 Mar).

Reports in the app work as the web's report page (`mobile/lib/features/reports/presentation/report_frame.dart`,
`report_output.dart`): the period bar offers the web's 14 presets (ReportPeriods, in its order; weeks Sunday to Saturday,
the financial year the company's working one) and a date range of one's own; the app bar has Graph (hidden until asked
for, as the web's), Export (Excel .xlsx, PDF, CSV, through the phone's share sheet) and Print (the phone's print screen).
Exports and prints carry the company, title, period, filters and who printed it when; the PDF is landscape for wide
reports and includes the graph while it is shown; the graph card exports the graph alone (image .png or PDF) and
switches Value / Quantity where the web does.

The app's Sales Register is the web's voucher report (Reports/{type}; `voucher_report_screen.dart`,
`domain/voucher_report.dart`, a port of VoucherReportBuilder with the web's tests): any voucher type the app enters, the
View (Voucher-wise, Detail, Month-wise, Week-wise, Year-wise, by party / account / product / cost center / warehouse;
cash and journal vouchers without product and warehouse), the columns of the company's report settings
(fl_reportvchcolumn, read as the web reads them, Opening Balance falling back to the Journal's), filters by debit /
credit account, product, cost center and warehouse (choices from what the report covers, groups included and taking in
everything below them) and Suspended only, S.No, totals, and the web's drill-down on tapping a row (a voucher opens; a
master row shows it month-wise; a month or week its vouchers; a year its months). The lines come from
`report_voucher_lines` and the choices from `report_voucher_filter_options` (20261205000100 / 20261205000200; rights:
the type's report right, "Sales Report" / "<type> Report", view). Its graph is the web's: summary views only, net by
value or quantity, periods in date order, masters largest first with the rest past 15 as "Others (n)".

Every report shows as a grid (Day Book, Ledger, Trial Balance, Profit & Loss, Balance Sheet and Bill Outstanding too),
its columns autofit to their widest text (caption, rows, totals; 40-360 px on screen, 4-60 characters in Excel, the PDF's
shares by the same lengths). Statements show each group in bold with its total; Profit & Loss ends in bold Total income,
Total expenses and the Net profit / Net loss total; a statement's account opens its Ledger. The Ledger's account list is
the Account Master's (its account types, without Opening / Closing Stock). Bill Outstanding is the web's ageing report
for Receivables and Payables, Bill-wise (each party's bills and a bold Sub Total) or Summary (a row per party), with
Invoice / Adjust / Balance Amount, TCS (TDS), Credit (Debit) Amount and the 0-30 ... Above 180 days buckets; a bill opens
its voucher, a party's row its bills.

Every report pages as the web's (`report_grid.dart`): 20 rows to start, 20 / 30 / 40 / 50 per page, First / Previous /
Page n of m / Next / Last and "1-20 of 45"; grids number the rows on across pages, and a list report's group heading
stays with its first row. The graph can be drawn as Bar (the web's), Column, Line, Pie or Doughnut (`report_graph.dart`);
the graph exports (image, PDF) and the report PDF / print take it as drawn.

Stock Summary and Stock Ledger are the web's StockReports: Stock Summary (`report_stock_summary_for`: rights "Stock
Summary Report,view", a product / warehouse or group) shows the opening, received, issued and balance quantity and value
and the average rate, the values totalled; Stock Ledger (`report_stock_ledger`, 20261206000100, a port of
stock-ledger.sql; rights "Stock Ledger Report,view") shows each product's heading, opening balance, movements with the
received / issued quantity and value, the running balance quantity and value and the average rate, and a sub total; a
movement opens its voucher. The warehouse column and filter show with "Maintain warehouse-wise stock". A sale's issued
value is the average cost when it was saved (as on the desktop), so a sale saved before the purchases that cost it shows
0 until it is saved again. Graphs of the other reports: Stock Summary the 15 largest stock values, Day Book debit by voucher type, Ledger the balance at each month end, Trial Balance
and Profit & Loss by group, Balance Sheet by group, Bill Outstanding the balance by age (0-30, 31-60, 61-90, over 90
days). The .xlsx is written by the app itself (the `excel` package needs an older `xml` than `pdf`).

Refused with a message for now (the web / desktop saves them): serial numbers, supply chain links, accounts / cost
center / warehouse per line ("Body" views), "$" rate preloads, FIFO / LIFO stock values, attachments (pictures),
currencies with a conversion rate, master groups and moving records between groups.

Checked on PostgreSQL 17 with Manishee00001 / Manishee00002 loaded: every stored voucher re-saved through `save_voucher`
(edit, rolled back) and compared with what was stored - the vouchers the web saved come out identical in amounts,
postings, bills and stock (the only difference: footer account slots of vouchers saved before those footer settings
existed); desktop-saved ones differ only where masters changed since (product type / valuation copied from the master,
tax, `fupdatefinance`), and the average cost equals what the web's `average-cost.sql` gives on SQL Server today. 42
functional checks (masters, invoice, edit, receipt adjusting the bill, delete, journal, suspend, other company, rights)
pass. In the app, the calculator reproduces 120 lines the server calculated with real settings.

## Platform administrator: company data and sign-up notices (20261207000100)

For the platform administrator only (app_private.platform_admins: bhav2selva@gmail.com), on any company but the
template, each confirmed by typing the company's name (the app's Administrator › Company data works on the company
being worked in):

- `admin_delete_transactions`: every `transaction` table of app.tenant_tables emptied (vouchers, lines, screen data and
  footers, bills, stock, custom headers, extra bodies, posting rows, the deleted-voucher archives, e-invoice / e-way bill,
  login history). Masters and settings stay; voucher numbers start again (next_voucher_number reads the highest).
- `admin_delete_all_data`: the transactions, and every `master` row the template company does not have (by primary
  key): the default masters stay, as do fl_companydetails, fl_finacialyear, fl_user, fl_role, fl_userdashboard and every
  setting. A master a kept row still refers to stays (tried row by row). Tried on CFG Solutions and rolled back: 17
  vouchers gone, accounts 37 -> 33 (the template's), products 4 -> 2, users and the 22 voucher settings kept.
- `admin_delete_company`: the company row; every company table cascades, members keep their sign-in.

Company creation is unchanged: an AFTER INSERT trigger on public.companies (and the owner's company_users row, for the
e-mail) writes public.admin_notifications, never failing the sign-up. Only platform administrators can read them (RLS);
the app's bell counts the unread ones beside the reminders due, and lists them under New companies with Read / Mark all
read.

Block / unblock (20261208000100, `admin_set_company_blocked`): companies.status 0 / 1, platform administrator only,
from Administrator › Company data (every company listed with a switch). app.current_company_id() already needs status
1, so a blocked company's members cannot work in it; the app tells them "Company blocked" (a member of no usable company
but of a blocked one) and offers Try again / Sign out; the platform administrator is never kept out. Data stays.

Inventory Settings (`save_inventory_settings`, rights "InventorySettings,view"; the app's Company › Inventory Settings):
Decimal (required, 0-6, the web's messages) and Enable Stock Check (fdisablestockcheck 1: save_voucher's negative stock
check), Warehouse Stock, Serial No, Batch, Disable Expiry Date, Expiry MM DD, Show Alter Unit.

The app's vouchers now take Update Stock from Transaction Settings (fupdatestockdef; the switch shows where
fupdatestockview is 0), as the web: an Estimation (fupdatestockdef 0 everywhere) no longer moves stock. Before this the
app always sent updateStock true.

The home screen opens with this year's sales and purchases by month (the registers' net; columns or lines, either
series on or off) and the web's menus as folding lists: Sales, Purchase, Cash & Bank, Inventory, Masters, Accounts,
Company, Administrator, each with its entries (small tiles) and its registers and reports: Sales / Sales Return / Credit
Note / Estimation / Delivery Note, Purchase / Purchase Return / Debit Note, Receipt / Payment / Petty Cash / Journal /
Opening Balance, Opening Stock / Stock Adjustment+ / Stock Adjustment- registers. The finance Credit Note (901) and
Debit Note (4001) are reported on, not entered. Profit & Loss shows amounts without a minus sign.

Settings › Language (this phone; `mobile/lib/core/l10n`): English by default, or any of the 22 languages of the Eighth
Schedule. The menus, screen titles, voucher and report names (registers by their parts) and the common buttons are
translated (`translations.dart`, one list per language in the English order); Flutter's own widgets (date pickers,
OK / Cancel) follow where Flutter has the language (as, bn, gu, hi, kn, ml, mr, ne, or, pa, ta, te, ur), else English.
Kashmiri, Manipuri, Bodo and Santali are listed but stay English until a speaker gives the wording; Sindhi, Maithili,
Sanskrit, Konkani and Dogri want a speaker's check. Form field labels and messages are still English.

Profit & Loss shows Dr / Cr beside every amount (income Cr, expense Dr; net profit Cr, net loss Dr). Inventory Settings
shows Decimal and Enable Stock Check only; saving keeps the other switches as they are.

## Verified (2026-10-18, PostgreSQL 17)

Migrations applied to an empty database with stand-ins for Supabase's `auth` / `storage` schemas and roles;
Manishee00001 and Manishee00002 loaded as two companies (all keys and foreign keys hold). Isolation: 32 checks pass (no
other company's rows in any of the 141 tables or 52 views; foreign writes, row moves, cross-company references,
TRUNCATE, profile edits, other-company reports and Storage paths refused; anon denied; a new company seeded from the
template). Reports on Manishee00002 against SQL Server: Stock Summary equal row for row to `stock-summary.sql`; Sales
Register count / net / taxable equal; Bill Outstanding (Sundry Debtors) 34 bills, 5,36,828.20 on both; Trial
Balance, Day Book and Balance Sheet balance; a ledger's closing equals its trial balance line.
