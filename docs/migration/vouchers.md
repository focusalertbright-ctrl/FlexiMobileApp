# Vouchers (frm_salinv)

The desktop runs **all 20 voucher types** through one form, `frm_salinv(vouchertype)` (≈22,000 lines;
`SaveFunction` alone ≈9,700). The type (`fl_vouchertypes.fvouchertype`) selects settings, side tables
and captions. Sales Invoice is `3000`.

| Menu | Type | Menu | Type |
|---|---|---|---|
| Purchase Bill | 1 | Sales Invoice | 3000 |
| Sales Return | 101 | Purchase Return | 3101 |
| Opening Stock | 201 | Estimation | 3201 |
| Stock Excess | 301 | Sales Order | 3301 |
| Purchase Order | 501 | Delivery Note | 3401 |
| Good Received Note | 601 | Sales Quotation | 3501 |
| Receipt | 701 | Payment | 3701 |
| Contra | 801 | Petty Cash | 3801 |
| Credit Note | 901 | Journal | 3901 |
| Stock Shortage | 1001 | Debit Note | 4001 |

## Storage

| Table | Content |
|---|---|
| `fl_header` (hid) | one row per voucher: `vind` (type), `vno`, currency, user, created/edited, `fgross` = **total before round-off**, `ftaxable`, `finvoicetot` = −net for sales |
| `fl_data` (fbid, `fhid`) | one row per line; header values (date, party, accounts, ship to, state, cost center, warehouse, terms, flags) repeated on every row |
| `fl_screendata` (fscreenid = `fl_data.fbid`) | ~110 calculated columns per line: discount, packing, freight, 21 before-tax, taxable, CGST/SGST/IGST/cess, 10 taxes, 15 after-tax (`…per` = rate/entry, `…val` = amount) |
| `fl_extrabody<type>` (feid = fbid) | line extra fields `fextra1..15` |
| `fl_customheader<type>` (fcustomid = hid) | header custom fields `fcustom1..30` |
| `fl_screenfooter` (fscreenid = hid) | 17 slots of (`fscreenperN`, `fscreenvalueN`, `fscreenAccpostN`): 0–14 footer inputs, **15 round-off, 16 net** |
| `fl_headerpost` (fhid) | footer posting accounts |

`fl_data` row flags: `ffirstrowflag` 0 = first line (carries the voucher posting), 1 = other lines,
2 = round-off posting row (not a line). `fsuspendflg` 0 approved, 1 suspended, 2 deleted, 3 imported.
Vouchers belong to a financial year (`ffinid`); the working year is company-wide,
`fl_companydetails.ffyear` (Financial Master).

## Settings

`fl_salesinvoicetransactionsettings` (one row per type, 202 columns):
- header field modes `f<field>view`: 0 normal, 1 read-only, 2 hidden, 3 mandatory
- custom fields `fcustomN{Text,dtype,View}` (30)
- `fdgvsettings`: the grid, `"DBname6=fprodid,Fieldname6=Product,view6=Normal,formula18=-fgross,formulatype18=Percentage,addtonet17=Yes,..."`

`fl_salesinvoicefootersettings`: footer inputs `finputN{Text,dbname,View,dtype}`, `faddtonetN`, `fformulaN`, `fformulatypeN`.

## Calculation rules (verified)

`tools/migration/voucher-consistency.ps1` checks these against every stored voucher of a type.
For the Demo Company's 33 sales invoices, all 31 posted ones satisfy every rule; the 2 imported
(status 3) are not totalled.

- `fgross = fqty × frate`
- percentage columns: `<x>val = base × <x>per / 100`, base = the column's `formula` (e.g. discount `-fgross`, CGST `ftaxableval`)
- `ftaxableval = fgross + fdisval + fpackingval + ffrieightval` (its formula, type Value)
- line net = sum of the `addtonet=Yes` columns (`fl_screendata.fnettotalval` is stored as **0** — do not rely on it)
- footer net (slot 16) = Σ line net + footer add-to-net inputs + round-off (slot 15)
- first row: `fcreditamount` = Σ line net (unrounded, credited to the sales account); `fdebitamount` = −net (rounded, the party)
- round-off row (flag 2) carries the difference; `fl_header.fgross` = Σ line net; `finvoicetot` = −net

## What a desktop save writes (reference vouchers)

Captured on 2026-10-02 with `tools/migration/db-diff.ps1` against a database snapshot, from Sales Invoices
TE-26-27-0001..0007 entered in the desktop app (Demo Company). Raw diffs: `reference/`.

**Create** (`sales-invoice-round1-create.txt`) — 11 tables:
- `fl_header` (+1): `Version='Manishee 1.1'`, currency, user, created = last edited, `Computername`, `fgross` = Σ line net
  (unrounded), `ftaxable`, `finvoicetot` = −net, `fcustomerorderdate` = today even without an order number
- `fl_data`: one row per line (`fseqid` 1..n, `ffirstrowflag` 0 for the first line, 1 for the rest) + a round-off row
  (`ffirstrowflag=2`, no `fseqid`, `frate` = `fcreditamount` = round-off, may be negative). Every row repeats the header:
  date, due date, party/account, `fstate` (place of supply), terms, price book, flags, and copies the party's `facctype`,
  `ftaxpayer`, `fbusinesstype` and the product's `fprodtype`, `fprodcategory`, `fvaluationmethod`. `fqty2` = −qty,
  `fpostqty` = −qty × `fconv` (base units), `faddition3`=1, `fcustomid`=`fscreenid`=`fcustombid`=`fbatchid`=`fbid`.
  First row only: `fdebitamount` = −net (rounded), `fcreditamount` = Σ line net (unrounded)
- `fl_screendata` (+1 per line), `fl_extrabody3000` (+1 per line; `fextra1` = product code)
- `fl_screenfooter` (+1): slot 15 round-off, slot 16 net, `fscreenAccpost15` = the sales account
- `fl_customheader3000` (+1, date custom fields `1950-01-01`), `fl_attachheader` (+1, 5 placeholder images),
  `fl_headerpost` (+1, empty)
- `fl_billadjust` (+1): the receivable — `fRefId` = first line's `fbid`, `faccid` = party, `fAmount` = −net,
  `fDate_`, `fDueDate`, `freftype`=1, `fRef` a negative counter (−432147483612, −…611, …) to trace in SaveFunction
- `fl_stock`: daily total per (product, date, warehouse): `fqtys` += −qty in base units
- `fl_financialyearsetting`: on the first voucher of the year, `fvno`/`fprefix` set to the starting number (not advanced later)

**Edit** (`sales-invoice-round1b-edit.txt`): every `fl_data`, `fl_screendata`, `fl_extrabody` row of the voucher is
deleted and re-inserted with new `fbid`s; `fl_billadjust` re-created with `fRefId` = new first `fbid` (same `fRef`
when the party is unchanged, a new one otherwise); `fl_header` updated in place (last edit time, totals),
`fl_screenfooter` updated; custom / attach / headerpost rows untouched; `fl_stock` adjusted by the difference.

**Suspend**: all rows `fsuspendflg=1`; **no** `fl_billadjust` row and **no** stock movement.

**Unit conversion** (TE-26-27-0007): `funit` = chosen unit, `fconv` = its rate, `fbaseunit` = product base unit,
`fqty`/`frate` in the chosen unit (`fgross` = qty × rate), `fpostqty` and stock in base units.

**Delete** (`sales-invoice-round3-unitconversion-delete.txt`): header, lines, screen data and footer are copied to
`fl_headerdelete` (edit time = deletion time), `fl_datadelete`, `fl_screendatadelete`, `fl_screenfooterdelete`, then
removed from all voucher tables (incl. bill, custom, attach, headerpost); the `fl_stock` row is set back (to 0), not deleted.

Placeholder images: current desktop builds write a 1686-byte re-encoding (SHA-256 `6C2CE783…`) as well as the older
1425-byte one (`4D3BCA38…`); both mean "no image".

## Purchase Bill (type 1) — differences from Sales Invoice

Reference bills 13-17 (2026-10-02, eference/purchase-bill-*):
- l_vouchertypes.AccountSign = cr: the supplier is still debitacc, but every amount has the opposite sign —
  first row debit = +net, credit = −total; bill Amount = +net; invoicetot = +net; qty2/postqty positive (stock in)
- Stock value: settings stockvalue = formula (purchase: gross) written to l_data.fstockvalue for stock-in
  vouchers only (purchase, opening stock, purchase order, receipt note); l_stock.fval sums it
- No automatic round-off: the user types it; footer slot 15 = as typed, round-off row creditamount = rate = −round-off
  (sales: +round-off) — i.e. −Sign × round-off
- Suppliers from group 9 (Sundry Creditors), accounts from group 23 (Purchase Account); Freight is a visible Value column
- Numbering: the starting number has no prefix (1), so the desktop's no-prefix pattern applies (see Numbering below)

## Numbering (ICommonFunctions.NextGetVno, lflag 0)

Driven only by the working financial year's row in `fl_financialyearsetting` (FinancialYear Setting):
- `fprefix` selects the series: next = highest `vno` of that type and year `LIKE fprefix%` (natural order: letter part,
  then the digits as a number) + 1, keeping the digit width (`GetNextCode`); none yet → `fvno` upper-cased.
- Empty `fprefix`: numbers `NOT LIKE '%[^0-9a-zA-Z $@$.$-$''$,]%'` count. `$-$` is a range of `$` alone, so numbers
  containing `-` or `/` are excluded; all-digit numbers sort first, so they win when present.
- No row, or an empty `fvno`: no number is suggested (the desktop leaves the box empty); saving without typing one is
  refused with "Enter the …: no starting number is set …".
- The prefix is the `fprefix` column, not the letters of `fvno` (the web derived it from `fvno` until 2026-10-03).
- Tested by tests/e2e/numbering-test.ps1 against the desktop's own SQL for every type.
- No document number, no voucher: a blank number is refused (the shown number is re-taken at save time if left as is).

## Header custom fields (frm_salinv tabControl_header, ICommonFunctions.GetTransactionCustomization)

- Tabs Header | Custom | Custom1: fcustomNText set and fcustomNView not Hidden; the first 15 visible fields go on
  "Custom", the rest on "Custom1" (the desktop's `count <= 14`). After a failed save the tab of the first custom error
  opens (when the header itself has none) and is marked, as the desktop selects the tab and focuses the box.
- Types (fcustomNdtype): Text / Number / Decimal (100 chars), Multiline Text (1000), Combobox (fl_customcomboboxvoucher by
  fvoucherindex + fcolumnindex, stores the fmasterid), Date (DateTimePicker: always a date, today on a new voucher and
  when left empty), Masked Date (may be empty: 1950-01-01), Image (not editable on the web).
- Views: Mandatory and "ReadOnly and Mandatory" must be filled ("Enter <field>"); ReadOnly boxes are read-only.
- Stored as the desktop does: every value a text literal converted by SQL Server to the column's type; empty
  number / decimal / combobox '0'. Edit reloads typed columns; details show dates dd-MM-yyyy and combobox names.
- Parity tests skip custom columns whose reference value is 1900-01-01 (the column was added after the reference was
  saved). Tested by tests/e2e/custom-fields-test.ps1.
- Not ported: the body "Custom" (summary) tab; Receipt / Payment have no custom fields set up.

## Footer inputs (GetCustomizationForFooter, FooterCalculation, frm_salinv footer save)

- fl_salesinvoicefootersettings finput1-15: a Decimal box per named, non-Hidden slot (slot = N-1, dbname inputN-1).
  The typed value is rounded to the company decimals and stored in fl_screenfooter.fscreenperN.
- Amount (fscreenvalueN): Value type = the input ("-": negated; longer formula: the lines' formula sum + input);
  Percentage = the lines' formula sum × input / 100, so **0 without a formula** (as the desktop). Formula = grid
  columns joined by '+', optional leading '-'.
- faddtonet Yes: the amount joins the total before round-off and posts on its own fl_data row (ffirstrowflag 2, party /
  footer account, fcreditamount = frate = amount with the voucher's sign); the first row's credit and fl_header.fgross
  are the body total only. fscreenAccpostN = faccountpostingN, or the voucher's account for add-to-net slots without one.
- Every named slot is written (Hidden too); unnamed slots stay 0. Mandatory / "ReadOnly and Mandatory": 0 refused
  ("Enter {label}"). ReadOnly and Hidden boxes cannot be typed in: new vouchers store 0, edits keep the stored input.
- input12-14 (TCS%, Overall Dis, Overall Freight: txt_tcspercentage / txt_overalldis / txt_overallfreight) are saved,
  checked (Mandatory: "Enter {label}") and posted exactly like the others; only their amount differs
  (FooterCalculationForTCSDisFreight): Percentage = the formula's line sum × input / 100 (0 without a formula, as in
  Manishee00002's own settings); a **Value type gives 0** (the desktop has no Value branch there). A ReadOnly view does not
  disable them (only Hidden hides them).
- Receipt / Payment / Petty Cash (voucherfdflg 15-17) take footers too: same amounts and fl_screenfooter; each add-to-net
  row posts with the party and the footer account swapped (fdebitacc = footer account, fcreditacc = party) and frate 0.
- Journal / Contra / Opening Balance: no footers on the web (each line posts its own amount; the desktop's footer rows
  there would not balance) — a visible footer box refuses the save with a message.
- No desktop voucher with footer values exists yet to compare byte for byte; tested against the desktop code by
  tests/e2e/footer-test.ps1 (incl. TCS / overall boxes) and tests/e2e/footer-roundoff-test.ps1 (receipt footer).

## Round off (frm_salinv: froundoffauto, froundoffaccpost, Roundoff / AutoMaticROFFWithoutAutoMaticRoff)

- froundoffauto 1: net = Math.Round(body + add-to-net footers) (banker's rounding), round-off = net − total. Applied at
  save to **every** voucher with the setting on — the round-off box is hidden on stock (voucherfdflg 4-6), cash (15-17)
  and journal-kind vouchers, the rounding is not (a journal's net is 0). Otherwise the typed round-off is added (product
  vouchers only; hidden boxes give 0).
- The round-off row (ffirstrowflag 2) posts to froundoffaccpost (Transaction Settings' Round Off Account), else the
  voucher's account (row 0's fcreditacc); fscreenAccpost15 holds the same. Cash vouchers: party and account swapped, frate
  0, as for footers. (Until 2026-10-15 the web posted the row to the voucher's account even with a Round Off Account set.)
- Tested by tests/e2e/footer-roundoff-test.ps1 (receipt: 1010.5 → 1010, −0.5 to the Round Off Account; opening stock:
  103.3 → 103).

## Attachment tab (frm_salinv tab_attachments, GetTransactionAttachmentCustomization)

- Slots 1-5 with a label (fimageNText) that are not Hidden; a picture per slot in fl_attachheader.fimageN, the
  desktop's "no picture" placeholder in empty slots. JPEG / PNG / GIF / BMP up to 5 MB.
- Mandatory and "ReadOnly and Mandatory" slots refuse the save without a picture ("{label} Attachment Mandatory");
  ReadOnly slots ignore uploads. Edit keeps stored pictures unless replaced or "Remove" is ticked.
- Pictures are served (zoom) and downloaded with the type's view right; the details page shows thumbnails of the
  visible slots holding a picture. Tested by tests/e2e/attachment-test.ps1.

Lines: Unit and Rate are mandatory (no default unit, rate must be above 0), as Product and Quantity.

## Price book and currency conversion (frm_salinv cmb_pricebook, txt_conv)

- Price book: hidden on the desktop form and set to 1 (Default) for new vouchers; the web does the same (edits keep the
  stored value; 14 older invoices carry 0).
- Conversion: read-only box beside Currency showing `fl_currency.fconvrate` (LoadConversionForCurrency), refreshed when
  the currency changes. The desktop multiplies gross, formula columns, footer and stock value by this rate and stores
  frate = amount / rate. The web calculates at rate 1, so a currency whose rate is not 1 is refused on the web
  ("enter it in the desktop app") until converted-currency vouchers are ported with desktop reference vouchers.
  Demo Company has only INR (rate 1).

## Add Shipping / Ship To (frm_salinv chkb_add_shipping, ICommonFunctions.Loadshiptomaster)

- Only Sales Invoice and Sales Return have Add Shipping (voucherfdflg 2, 3); purchase bills/returns always save fshipto 0.
- Default from the settings `fshiptodef` (0 = unticked); `fshiptoview` 1 = Ship To box disabled.
- The box lists only the selected customer's records: `fl_shiptomaster WHERE fcustid = customer AND fIsGrp = 0`,
  shown by name or code per `dbo.ShiptoSearch` (0 = name); it refreshes when the customer changes.
- Ticked: a ship to is required ("Please select shipto") and must belong to the customer; unticked: fshipto = 0.
- No column stores the tick: a saved voucher reloads ticked when fshipto &lt;&gt; 0 (GetDataScreenExtra).
- Tested by tests/e2e/shipto-voucher-test.ps1.

## Selected financial year (Form1 year button)

- The header's "FY …" button lists fl_finacialyear; choosing one re-issues the sign-in cookie (claim manishee:financial-year)
  and every voucher screen follows it: register (no per-register year picker any more), numbering, date range, new
  voucher date (today clamped into the year), dashboard. Editing an existing voucher keeps that voucher's own year.
- The desktop keeps the switch only until the program closes; the web remembers it per user and company in a browser
  cookie (Manishee.Year.{company}.{userId}, 1 year) and restores it at sign-in while that year still exists. Default at
  sign-in: the company's working year (GetFinanceIDForCompany), as the desktop.

## Returns (types 101, 3101), average cost, bill-wise adjustment

Reference rounds R1/R2 (2026-10-02, eference/returns-*):
- Sales Return: AccountSign cr (customer credited, stock in), same tables and rules as the invoice with the sign reversed.
  Purchase Return: dr (supplier debited, stock out). No document links (supply-chain links cover quotation/order/
  delivery/purchase-order chains only, and are off in the Demo Company).
- **Average cost**: for weighted-average products, sales invoice, sales return, purchase return (and orders, delivery
  note, stock excess/shortage) lines get stockvalue = |average rate| x base qty and avgrate from the product's stock
  ledger, computed right after each row is inserted by ICommonFunctions.GetStockValueForSalesReturn. The web runs that
  SQL verbatim (src/Manishee.Data/Vouchers/average-cost.sql, values as parameters). Return 2 (Apple) = 175 per Pcs.
- On edit the desktop first marks the old rows suspendflg = 2 (out of the ledger), then inserts and values the new
  rows, then deletes the old ones; Updateheader records the **editing** user, role and computer; the attachment
  placeholder images are re-saved (old 1425-byte placeholder becomes the current one).
- **Bill-wise adjustment** (Ibilladjust.Insertfl_billadjust): the bill amount splits into a new reference (freftype 1,
  the part not adjusted; omitted when fully adjusted), on account (2) and adjustments against open bills (3: Ref =
  bill number = new-reference fRef + 432147483648, DueDate = that bill's due date). Amounts carry the voucher sign
  (dr negated). A bill's balance is the sum of all its rows; a voucher adjusts bills of the opposite sign.

## Receipt (701) and Payment (3701)

Reference rounds C1/C2 (2026-10-02, eference/cashbank-*):
- One line per voucher (the amount), allocated in the bill grid to any number of bills.
- The cash/bank account is debitacc, the party creditacc (both types). The party's side carries Sign x amount
  (receipt cr: +, payment dr: -), the account's side the opposite; invoicetot = Sign x amount.
- Line row: no product (prodtype = -1, conv 1, gross = amount), no stock; state from the party, payment terms
  and price book from the header combos; duedate = date. Extra fields per settings: Cheque No (extra1, Text),
  Cheque Date (extra2, a **date** column, "Masked Date"; empty = 1950-01-01), Narration (extra3, Multiline Text).
- Bills: adjustments (freftype 3) + the part not adjusted as **on account** (2, the default) or a **new reference** (1),
  chosen by the user; rows point at the line (RefId = its fbid).

## Journal (3901), Contra (801), Opening Balance (4201): bill-wise adjustment

frm_salinv voucherfdflg 18 / 19 / 22, `dgv_salinv_CellEndEdit` (frm_salinv.cs ≈5405-5740):
- When a row's debit or credit is entered and its account is a customer / supplier (account type 7, 8, 9) with
  Update Finance ticked (`fupdatefinance` "1"), `Frm_billadjustment` opens with `flgchk = 2`: the account's open bills
  on the other side (`BillWiseAdjustmentBody`: a debit line, "dr", lists bills whose original amount is positive; a
  credit line, "cr", negative ones), the voucher's own rows left out (`ovrrefids`), new reference / on account boxes
  empty. The result is kept in the row's `faddition1` (`refvvalue=…;refformula=dr|cr;refstr=…`).
- Since 2026 only the **first line** may hold a customer / supplier account (a later one is cleared), so a voucher has at
  most one bill-wise line.
- Save (≈15630) is meant to call `Insertfl_billadjust` for that row (`refid` = the row's fbid, `faccid` = its account,
  `refformula` = dr / cr), but its condition is `(voucherfdflg == 18) && (voucherfdflg == 22)` — never true — so current
  desktop builds **write no bills** for these rows (Journal 4157, Opening Balances 4152 / 4155 have none). Journal 4143
  (31-03-2026) was saved with one: a new reference on the first row, `fAmount` = the row's `fdebitamount` (debit 100000 →
  −100000), `fDate_` = `fDueDate` = the voucher date.
- Contra lines list only cash / bank accounts (and Update Finance is off in Manishee00002), so a Contra never has bills.

Web (since 2026-10-15) writes what the desktop means to:
- Journal / Opening Balance form: a "Bill adjustment" section under the grid, shown when line 1 is a customer / supplier
  with an amount (`/Journal/Bills?party=&side=-1|1&id=` answers `{ billWise, bills }`). The part not adjusted is a new
  reference (the default, as Journal 4143) or on account.
- Rows: new reference (1) / on account (2) for the rest, adjustments (3) with the bill number and its due date; all on
  the first row, signed by the line's side (debit −, credit +). Edits keep the bill number when the account and type are
  unchanged; a voucher whose bill others adjusted cannot be edited or deleted (BillWiseValidation).
- Tested by tests/e2e/journal-billwise-test.ps1 (25 checks); journal-save-test.ps1 checks the first-line bill against the
  4143 pattern (the parity references were saved without bills).

## Printing

The desktop prints with RDLC layouts (Microsoft ReportViewer): per voucher type, named layouts in l_printsettings
(filename, active, sdef = default, **overall = the RDLC XML**). Report.cs writes the XML to
<ReportsDirectory>\<company db>\<voucher type>\<name>.rdlc (registry HKCU\Software\TManishee\ReportsDirectory; an existing
Default.rdlc is not overwritten) and binds: Dt_Invoice (flview_printsettings + the type's typed extra fields),
Dt_companydetails, Dt_custom (custom header fields), Dt_BankInfo (fl_bankmaster 1), Dt_Invoice2 (lines grouped
by HSN), Dt_Salestransactionsetting, Dt_Paymentreport (receipt/payment bills). Printing sets l_header.isprint = 1.
Prompted report parameters (e.g. CopyType 1 Original / 2 Duplicate / 3 Triplicate) are asked by the viewer.

Web: the same layouts and data sets rendered with ReportViewerCore.NETCore (MIT-declared community port of
Microsoft ReportViewer) to PDF (Word/Excel via ormat=), /<Voucher>/Print/{id}?layout=&copy=, "print" right.
Desktop bug not copied: its receipt/payment bill query ends in RefId not in() (a swallowed SQL error), so desktop
prints show no bills; the web lists them. Purchase Bill has no layout in the Demo Company (the desktop cannot print it).

## E_Way Bill / E-Invoice / Export (frm_salinv + TransportTabBuilder, PeriOneEInvoiceService)

Desktop:
- A voucher type mapped in GST › Voucher Type (`fl_gstvouchertype`) gets extra header tabs: **E_Way Bill** when GST
  Configuration's e-way bill is active (`fl_gstconfiguration.fcol2` "1"), **E-Invoice** when its e-invoice is (`fcol3`),
  **Export** when a mapping row is business type EXP. Manishee00002: Sales Invoice (B2B, B2C, EXP), both active.
- Rows keyed by `fl_header.hid`: `fl_ewaybill` (fewayid), `fl_einvoice` (feinvid), `fl_eexport` (fexpid); lists stored as
  the combo boxes' indexes; picker dates as text — `changeDate` "yyyy-MM-dd HH:mm:ss.fff", `changeDate1` the date at the
  current time "yyyy-MM-dd HH:mm:ss"; EWB validity "dd/MM/yyyy hh:mm:ss" (12-hour).
- Save: while the IRN or the e-way bill number is empty, ShowOptionSelectionDialog (None / e-Invoice / e-Way Bill / Both);
  choosing a part whose switch is off: "Gst config e-waybill (e-invoice) active is off,please turn on". Both generated:
  "update in database only". After the voucher is saved, within the e-invoice part: GENERATE (IRN; payload: B2B INV, the
  company, the customer, ShipDtls by Transaction Type — 1 the customer, 2 the voucher's ship to, 3 the despatch address
  typed on the tab — the lines with HSN / unit / taxable / taxes (add-to-net columns only), ValDtls with TotInvVal =
  taxable + taxes and RndOffAmt, ExpDtls.CntCode for EXP), then for e-Way Bill / Both GENERATE_EWAYBILL from the IRN
  (transporter id / doc no only when one is typed; VehType R). A refusal shows the GSP's errors; the voucher stays saved.
- Suspending a saved voucher cancels its e-way bill (reason 1, "Order cancelled") and IRN (2, "Wrong data entered in
  application"); the rows stay. Delete leaves the rows (Deletesall does not touch them).
- The desktop's PeriOne account (staging URL, email, username, password, client id / secret, GSTIN) is **hard-coded in
  PeriOneEInvoiceService.cs**.

Web (2026-10-15): the same tabs on the product, cash and journal forms (`_VoucherEDocuments`), the generation choice as a
select, the same requests and rows (`Manishee.Web/Gst/PeriOneClient`, `EDocumentProcessor`, `Manishee.Data/Gst/EDocumentRepository`),
messages after the save, an e-document summary on the voucher view. The PeriOne account comes from configuration
(`PeriOne:BaseUrl` — default the desktop's staging URL —, `Email`, `Username`, `Password`, `IpAddress`, `ClientId`,
`ClientSecret`, `Gstin`; user-secrets or environment variables); without it the tabs are saved and generation reports
that the account is not set up. Tested by tests/e2e/edoc-test.ps1 (22 checks, against a fake GSP the suite runs).

## Print › choose: Printer / WhatsApp / Email (frm_printsettings_choose, Report.btn_send_Click)

Desktop (every voucher of the Sales, Purchase, Cash and Bank and Stock menus — all go through frm_salinv's Print):
- Print opens frm_printsettings_choose: File Name (`LoadFileName`: active layouts, default first and selected; none
  default → nothing selected), radio Printer (default), WhatsApp when the type's `fl_whatsapp` row (fwhatstype 1) has
  factive 1, Email when its `fl_emailprintsettings` row (femailtype 1) does. Choosing WhatsApp / Email fills the boxes
  from the header party (`GetCustomerWiseMobileEmail`: fl_customermaster fcountrycode, fmobile, femail). One layout and
  neither sender: it prints straight away. Checks: "Please Enter Country Code and Mobile No", "Please Enter EmailId".
- The report window's Send exports the PDF (the Original copy, `{InvoiceNo}_{ddMMyy_HHmm}.pdf`) and sends it:
  WhatsApp = Graph API v23.0, upload to `/{phone id}/media`, then template `manishee_invoice` (en_US; header = the PDF,
  body {{1}} InvoiceNo, {{2}} Dt_Invoice.fscreenvalue16, {{3}} company name) to country code + mobile (+, spaces, -, ()
  removed); Email = Gmail SMTP 587 SSL with the type's username / password, subject "Invoice {no}", the desktop's HTML
  body, the PDF attached. Success: `UPDATE fl_data SET faddition4 (WhatsApp) / faddition5 (email) = ISNULL(…,0) + 1` on
  the voucher's rows; the form shows "WhatsApp Print Is: n" / "Email Print Is: n" (lbl_whatsapp). Edits keep the counts.
- Senders are set up in Admin › WhatsApp Print Settings / Email Print Settings (already on the web).

Web (2026-10-15): the same dialog on the voucher's edit form and view (`_VoucherPrintChoice`, `print-choice.js`), Printer
opening the PDF, `POST /{Voucher}/Send/{id}` (print right) for WhatsApp / Email (`VoucherSender`), counts updated in place.
The voucher number is made safe for the file name ("/" → "-"; the desktop would fail on it). Endpoints are configurable
(`Sending:GraphApiBase`, `SmtpHost`, `SmtpPort`; defaults the desktop's). Tested by tests/e2e/print-send-test.ps1 (16
checks, against a fake Graph API the suite runs; email checked only for its failure path — see the script's header for
how to start the app).

## Web status

- **Sales Invoice** (/SalesInvoice, Sales menu):
  - register per financial year with search; voucher view driven by the settings
  - **create / edit / suspend / delete**, rights Sales Invoice,add|edit|suspend|delete
  - amounts from VoucherCalculator (golden test: reproduces all stored invoices exactly)
  - rows written as the desktop writes them; parity e2e test compares every row against the reference vouchers
  - numbering continues the desktop sequence; one writer per type/year (sp_getapplock) keeps numbers and ids unique (the desktop had no guard)
  - negative stock: exactly the desktop's rule (inventory setting disablestockcheck = 1 runs the check; users **with** the
    lownegativestock right are blocked, users without it are warned and may confirm)
- **Not yet on the web** (refused with a message; use the desktop):
  - FIFO/LIFO products (stock value on sale not ported; all Demo Company products are weighted average)
  - footer charges on journal, contra and opening balance vouchers
  - editing/deleting vouchers linked to other documents or whose bill was adjusted by a receipt
  - serial numbers / batches, warehouse-wise stock
  - e-invoice, printing
- **Desktop quirks kept for parity**: creddays filled from the credit limit; SGST rate read from the CGST column;
  l_header.fcustomerorderdate = today when no order number.