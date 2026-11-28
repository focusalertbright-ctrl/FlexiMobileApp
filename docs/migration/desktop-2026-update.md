# Desktop 2026 update → web (ported 2026-10-04)

The legacy `Manishee/` source was replaced with the user's latest WinForms code (commit `ea453a9`). Only changes to
behaviour the web already has were carried over; everything built for the web stays as it was.

## Ported

| Desktop change | Web |
|---|---|
| `frm_account_master`: Bank / Cash / Petty Cash group checks commented out | Account Master no longer checks them; Ship To still does (`AccountProfileDefinition.CheckBankCashGroup`) |
| Menu captions "Remainder" → "Reminder", "POS" → "Pos"; Admin gets "WhatsApp", "Email Print Settings" | `RightsCatalog` items renamed / added (rights are stored by caption) |
| `frm_salinv` save: "&lt;Invoice Date&gt; cannot be a future date." | Same check in `VoucherWriteService`; date pickers capped at today |
| `frm_salinv` edit keeps the WhatsApp / email print counts (`faddition4` / `faddition5`) | Web edit carries them to the re-written rows |
| `Report.cs`: extra / custom date fields through `CONVERT(DATETIME, col, 120)` | Print data sets (`VoucherPrintRepository.PrintDate`) |
| `ReportDS.xsd`: `Dt_BankInfo.fname` | Added to the print bank data set |
| `frm_reportsetting_report`: suspended and transaction-import vouchers left out; "Suspend Only" option | Reports show approved vouchers; "Suspended only" filter |

## Already matching (no change)

Zero-value vouchers get no bill-wise row; product attributes on `fl_data` from the product master; `fl_screendata`
written for its own columns only; report month / week / year labels and net once per voucher; dashboard monthly
chart (approved, first row); `CopyType` multi-copy printing.

## Not ported (desktop-only or not yet in the web)

Edition / version-based menu hiding (`Releases.xml`, `modulesw`; decided 2026-10-04: the web keeps every menu visible
for now); e-invoice / e-way bill (`TransportTabBuilder`,
`PeriOneEInvoiceService`); WhatsApp / email sending; POS (vouchers 4101-4200) and its transaction settings; supply-chain
link changes; billwise ageing, stock ledger, chart redesign (Funnel), report date presets, Excel export / print of the
report screen; keyboard and search-as-you-type changes in the voucher grid; transaction import; GST configuration.
