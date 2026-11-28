# Voucher reports (desktop Report menu → frm_reportsetting_report)

Ported for the voucher types the web saves: Sales Invoice (3000), Purchase Bill (1), Sales Return (101),
Purchase Return (3101), Receipt (701), Payment (3701). Web: Reports menu → `/Reports/{SalesInvoice|...}`.

## Desktop design

- One screen for every voucher type (`frm_reportsetting_report(vtype)`), 5,000+ lines, plus a report designer
  (`frm_reportsettings`, not ported).
- Views (`fl_reportvchcolumn.fcol2` / `fl_reportconditionsetting.typewise`): voucherwise, detail, monthwise, weekwise,
  annualwise, account1 (fdebitacc), account2 (fcreditacc), product, costcenter, warehouse. Receipt / payment have no
  product or warehouse views.
- Columns per view and type in `fl_reportvchcolumn`: `freportcolumn` (a `flview_datareport` column), `falies` (caption),
  `faggregate` (max / sum), `findex` (order, stored as text), `ftotal`, `fvisible`, `fconvertion` + `fquery` (show the
  name for fdebitacc1, fcreditacc1, fprodid1, fcostcenter1, fwarehouse1), `fcol1` (String / Int32 / Double).
- The SQL is assembled from these fragments over `flview_datareport` (one row per line with its screen data and
  footer) and patched with string replacements. Only approved vouchers are reported (fsuspendflg 1 suspended, 2 deleted,
  3 transaction import left out; "Suspend Only" shows the suspended ones instead); month / week / year labels:
  `April-2026`, `2026-April(14week)` (SQL DATEPART(WEEK), DATEFIRST 7), `2026-2027` (financial year from April; this
  view ignores the dates). Vouchers sort by number naturally (prefix, then the digits padded).
- A chosen master includes its whole group (`LoadChainGroupForReport`).

## Deliberate difference: correct totals

The desktop applies `faggregate` as stored, and the shipped settings use `max` for amounts in most views: a voucher-wise
row shows the voucher's **largest line** (invoice 1 of the demo company: Gross 255 instead of 2,055). On the web
(decided 2026-10-03):

- amounts and quantities are summed per row;
- the voucher-level amounts (net `fscreenvalue16` / `fscreenper16`, round-off `fscreenvalue15`, footer values) count
  once per voucher; in the detail view the net is the line's own (its add-to-net columns, the desktop's `pronetamount`)
  and the round-off is on the voucher's first line; in the product view the net is the lines' nets and the round-off is
  not shown;
- rates and percentages (`frate`, `…per`), and text (date, number, names, status), are shown only when the whole row
  group shares one value; totals add amounts only.

Captions, order and visibility still come from `fl_reportvchcolumn`, so the web shows the columns each company set up.

## Web extras

Date range (defaults to the selected financial year), CSV export (opens in Excel; plain numbers), print view, voucher
rows link to the voucher. Reports follow the voucher type's view right (the desktop has no report rights).

Not ported: the report designer, paging, the desktop's RDLC report viewer for this screen. Tested by
`tests/e2e/report-test.ps1` and `tests/Manishee.Tests/Reports/VoucherReportBuilderTests.cs`.
