# Stored Procedure & SQL Inventory - Manishee WinForms

Generated 2026-10-02 by parsing `Manishee/*.cs` (`*.Designer.cs` and commented-out lines excluded).
Regenerate whenever the WinForms code changes (`tools/migration/sp-audit.ps1 -Out <dir>` then `tools/migration/gen-inventory.ps1 -Scratch <dir>`); this file is the checklist for the migration.

## Summary

| Metric | Count |
|---|---|
| Active `CommandType.StoredProcedure` call sites | 176 |
| ...with a literal SP name | 145 |
| ...with a runtime-built SP name (`"[dbo].[" + Storeproc + "]"`) | 31 |
| Distinct literal SP names | 132 |
| Distinct SP names passed into dynamic helpers | 31 |
| Files containing SP calls | 41 |
| Inline SQL statements (non-SP) | 638 |
| ...built by string concatenation (SQL-injection risk) | 478 |

> **Note on `DbHelper.cs`:** it contains no stored procedure calls. It is a 52-line unused helper (`FastSearchApp` namespace) with one inline query, a debug `MessageBox`, and a hard-coded `sa` password. All real data access goes through `Connection.cs` + the `I*.cs` classes. See [connection-map.md](connection-map.md).

## Defects found during audit

| Location | Issue | Migration action |
|---|---|---|
| `DbHelper.cs:20` | Hard-coded `sa` credentials in source | Rotate password; never port. Connection strings live in user-secrets / env vars |
| `Iheader.cs:1813` | `CommandText = "[dbo].[Getscreen,]"` - stray comma, SP cannot resolve; `Getscreenfooter` always fails | Verify intended SP (likely `Getscreenfooter`) against DB |
| `Iheader.cs:2755` | `"[dbo].[Insertcustomheader ]"` - trailing space inside identifier | Use exact name `Insertcustomheader` |
| `IBankMaster.cs:67-71` | `@fmasterid` added twice (Output **and** ReturnValue); id read from return value | Repository reads the SP return value only; confirm SP signature |
| `IBankMaster.cs:131-141` | `UpdateBankMaster` output `@status` read but ignored, always returns `true` | Surface `@status` to service layer |
| `IBankMaster.cs:166` | `DELETE ... WHERE fmasterid=" + mid` - concatenated SQL | Parameterised Dapper command |
| `IUser.cs:2240` `GetMasterList` | View name, column and search text all concatenated into SQL | Per-module repository search with whitelisted columns + parameters |
| `IUser.cs:2185` `CheckDuplicate` | Returns `"Y"` (duplicate) on any exception - DB errors masquerade as duplicates | Let exceptions propagate; log them |
| All `I*.cs` | `con.Close()` in `catch` on a possibly-null connection; no `using`; `MessageBox` inside data layer | Dapper + `using`/`await using`; no UI in data layer |

## Distinct stored procedures

| # | Stored procedure | Call sites |
|---|---|---|
| 1 | `CustomermasterExistsCode` | `IAccountMaster.cs:1099` |
| 2 | `Deletefl_data` | `IData.cs:1027` |
| 3 | `FinacialyearExists` | `ISaveFinancialYear.cs:166` |
| 4 | `FinacialyearExistsCode` | `ISaveFinancialYear.cs:196` |
| 5 | `GetAccDecimal` | `ICommonFunctions.cs:3993`, `IUser.cs:612` |
| 6 | `GetAccountingDateUsingID` | `ICompanyTableCreation.cs:754` |
| 7 | `GetAccountingNameUsingID` | `ICompanyTableCreation.cs:682` |
| 8 | `GetAccountSettings` | `IAccountMaster.cs:231` |
| 9 | `Getarea` | `Iarea.cs:172` |
| 10 | `GetBankMasterFields` | `IBankMaster.cs:188` |
| 11 | `GetCityMasterFields` | `IUser.cs:1768` |
| 12 | `GetCompanyFields` | `ICompanyTableCreation.cs:144` |
| 13 | `GetCostcenterMasterFields` | `ICostcenterMaster.cs:172` |
| 14 | `GetCostcenterSettings` | `ICostcenterMaster.cs:443` |
| 15 | `Getcurrency` | `Icurrency.cs:97` |
| 16 | `GetCustomerMasterFields` | `IAccountMaster.cs:1578` |
| 17 | `GetCustomerMasterinformation` | `ICommonFunctions.cs:13353` |
| 18 | `GetDefaultandViewSITSFields` | `ISalesInvoiceTransactionSettings.cs:85` |
| 19 | `Getextrabody` | `Iheader.cs:1324` |
| 20 | `GetFinanceIDForCompany` | `ICompanyTableCreation.cs:654` |
| 21 | `Getfinancialyearsetting` | `Iheader.cs:2348` |
| 22 | `Getfl_data` | `IData.cs:219` |
| 23 | `Getfl_emailsettings` | `Iemailsettings.cs:108` |
| 24 | `Getfl_emailtemplate` | `Iemailtemplate.cs:693` |
| 25 | `Getfooter` | `ICommonFunctions.cs:14370` |
| 26 | `GetFooterTransactionSettings` | `ICommonFunctions.cs:13668`, `ISalesInvoice.cs:1059` |
| 27 | `Getheader` | `ICommonFunctions.cs:14836`, `Iheader.cs:307` |
| 28 | `Getheaderid` | `ICommonFunctions.cs:15385` |
| 29 | `GetPaymentTermsMasterFields` | `IUser.cs:2012` |
| 30 | `GetPriceBookRateFields` | `IPriceBookRate.cs:251` |
| 31 | `GetProduct` | `ICommonFunctions.cs:13431` |
| 32 | `GetProductMasterFields` | `IProductMaster.cs:207` |
| 33 | `GetProductPriceBookFields` | `IUser.cs:3084` |
| 34 | `GetProductSettings` | `IProductMaster.cs:601` |
| 35 | `GetRemainder` | `Iremainder.cs:435` |
| 36 | `Getsales` | `Isales_man.cs:200` |
| 37 | `GetSalesInvoiceTransactionSettings` | `ICommonFunctions.cs:11718`, `ISalesInvoice.cs:34` |
| 38 | `GetSalesPriceBookFields` | `ISalesPriceBook.cs:230` |
| 39 | `Getscreen` | `Iheader.cs:1812` |
| 40 | `GetShiptoMasterFields` | `IShiptoMaster.cs:160` |
| 41 | `GetShiptoSettings` | `IShiptoMaster.cs:492` |
| 42 | `GetTaxMasterFields` | `IUser.cs:2383` |
| 43 | `GetUnitsMasterFields` | `IUser.cs:2847` |
| 44 | `Getuser` | `ICommonFunctions.cs:18021` |
| 45 | `GetUserMasterFields` | `IUser.cs:229` |
| 46 | `GetWarehouseMasterFields` | `IWarehouseMaster.cs:173` |
| 47 | `GetWarehouseSettings` | `IWarehouseMaster.cs:444` |
| 48 | `Insertarea` | `Iarea.cs:74` |
| 49 | `Insertattachheader` | `ICommonFunctions.cs:15754` |
| 50 | `InsertBankMaster` | `IBankMaster.cs:49` |
| 51 | `InsertCity` | `IUser.cs:1674` |
| 52 | `InsertCompanydetails` | `ICompanyTableCreation.cs:64` |
| 53 | `InsertCostcentermaster` | `ICostcenterMaster.cs:44` |
| 54 | `Insertcurrency` | `Icurrency.cs:56` |
| 55 | `InsertCustomermaster` | `IAccountMaster.cs:1447` |
| 56 | `Insertcustomheader` | `Iheader.cs:2754` |
| 57 | `Insertextrabody` | `Iheader.cs:1185` |
| 58 | `InsertFinancialyear` | `ISaveFinancialYear.cs:65` |
| 59 | `Insertfinancialyearsetting` | `Iheader.cs:2223` |
| 60 | `Insertfinancialyearsetting1` | `Iheader.cs:2643` |
| 61 | `Insertfl_barcode` | `Ibarcodesetting.cs:514` |
| 62 | `Insertfl_barcodefile` | `Ibarcdfilesetting.cs:274` |
| 63 | `Insertfl_billadjust` | `Ibilladjust.cs:49` |
| 64 | `Insertfl_data` | `ICommonFunctions.cs:15923`, `IData.cs:55` |
| 65 | `Insertfl_emailhistory` | `Iemailtemplate.cs:1231` |
| 66 | `Insertfl_emailsettings` | `Iemailsettings.cs:47` |
| 67 | `Insertfl_emailtemplate` | `Iemailtemplate.cs:620` |
| 68 | `Insertfl_mainbarcfile` | `Ibarcdfilesetting.cs:512` |
| 69 | `Insertfl_reportconditionsetting` | `Ireportvchcolumn.cs:4198` |
| 70 | `Insertfl_reportsetting` | `Ireportsetting.cs:230` |
| 71 | `Insertfl_reportvchcolumn` | `Ireportsetting_report.cs:4138`, `Ireportvchcolumn.cs:4259` |
| 72 | `Insertfl_role` | `Irole.cs:57` |
| 73 | `Insertfl_snotracking` | `Iserialnotrack.cs:86` |
| 74 | `InsertGstConfiguration` | `Igstconfiguration.cs:635` |
| 75 | `Insertgstvouchertype` | `Igstconfiguration.cs:122` |
| 76 | `Insertheader` | `ICommonFunctions.cs:15577`, `Iheader.cs:135` |
| 77 | `InsertLogindetails` | `ICommonFunctions.cs:21678` |
| 78 | `InsertPaymentTerms` | `IUser.cs:1918` |
| 79 | `InsertPriceBookRate` | `IPriceBookRate.cs:125` |
| 80 | `InsertPrintSettings` | `Imprintsetting.cs:271`, `IPrintSettings.cs:45` |
| 81 | `InsertProductmaster` | `IProductMaster.cs:70` |
| 82 | `InsertProductPriceBook` | `IUser.cs:2991` |
| 83 | `InsertRateMaster` | `IRateMaster.cs:142` |
| 84 | `InsertRemainder` | `Iremainder.cs:244` |
| 85 | `Insertreport3000` | `Ireportsetting_report.cs:4043`, `Ireportvchcolumn.cs:4067` |
| 86 | `insertsales` | `Isales_man.cs:91` |
| 87 | `InsertSalesPriceBook` | `ISalesPriceBook.cs:49` |
| 88 | `Insertscreenfooter` | `Iheader.cs:1597` |
| 89 | `InsertShiptomaster` | `IShiptoMaster.cs:1199` |
| 90 | `InsertSupplychainsetting` | `Isupplychainsetting.cs:57` |
| 91 | `InsertTaxMaster` | `IUser.cs:2280` |
| 92 | `InsertUnitsMaster` | `IUser.cs:2761` |
| 93 | `InsertUpdateStock` | `ICommonFunctions.cs:17402` |
| 94 | `InsertUser` | `IUser.cs:154` |
| 95 | `InsertWarehousemaster` | `IWarehouseMaster.cs:45` |
| 96 | `Updatearea` | `Iarea.cs:130` |
| 97 | `UpdateBankMaster` | `IBankMaster.cs:116` |
| 98 | `UpdateCity` | `IUser.cs:1845` |
| 99 | `UpdateCompanydetails` | `ICompanyTableCreation.cs:344` |
| 100 | `UpdateCostcenterMasterdetails` | `ICostcenterMaster.cs:1024` |
| 101 | `Updatecurrency` | `Icurrency.cs:392` |
| 102 | `UpdateCustomerMasterdetails` | `IAccountMaster.cs:813` |
| 103 | `updateextrabody` | `Iheader.cs:1262` |
| 104 | `UpdateFinacialyear` | `ISaveFinancialYear.cs:120` |
| 105 | `Updatefinancialyearsetting` | `Iheader.cs:2291` |
| 106 | `Updatefl_barcode` | `Ibarcodesetting.cs:581` |
| 107 | `Updatefl_barcodefile` | `Ibarcdfilesetting.cs:345` |
| 108 | `Updatefl_data` | `IData.cs:883` |
| 109 | `Updatefl_emailtemplate` | `Iemailtemplate.cs:936` |
| 110 | `Updatefl_report3000` | `Ireportsetting_report.cs:4102`, `Ireportvchcolumn.cs:4126` |
| 111 | `Updatefl_reportconditionsetting` | `Ireportvchcolumn.cs:4160` |
| 112 | `Updatefl_reportsetting` | `Ireportsetting.cs:292` |
| 113 | `Updatefl_reportvchcolumn` | `Ireportsetting_report.cs:4204`, `Ireportvchcolumn.cs:4329` |
| 114 | `Updatefl_role` | `Irole.cs:167` |
| 115 | `UpdateGstConfiguration` | `Igstconfiguration.cs:767` |
| 116 | `Updategstvouchertype` | `Igstconfiguration.cs:207` |
| 117 | `Updateheader` | `ICommonFunctions.cs:15669`, `Iheader.cs:228` |
| 118 | `UpdatePaymentTerms` | `IUser.cs:2085` |
| 119 | `UpdatePriceBookrate` | `IPriceBookRate.cs:197` |
| 120 | `UpdatePrintSettings` | `Imprintsetting.cs:365`, `IPrintSettings.cs:131` |
| 121 | `UpdateProductMasterdetails` | `IProductMaster.cs:488` |
| 122 | `UpdateProductPriceBook` | `IUser.cs:3184` |
| 123 | `UpdateRemainder` | `Iremainder.cs:321` |
| 124 | `updatesales` | `Isales_man.cs:153` |
| 125 | `UpdateSalesPriceBook` | `ISalesPriceBook.cs:328` |
| 126 | `Updatescreenfooter` | `Iheader.cs:1714` |
| 127 | `UpdateShiptoMasterdetails` | `IShiptoMaster.cs:1069` |
| 128 | `UpdateSupplychainsetting` | `Isupplychainsetting.cs:293` |
| 129 | `UpdateTaxMaster` | `IUser.cs:2672` |
| 130 | `UpdateUnitsMaster` | `IUser.cs:2917` |
| 131 | `UpdateUser` | `IUser.cs:468` |
| 132 | `UpdateWarehouseMasterdetails` | `IWarehouseMaster.cs:1023` |

## SP names resolved through dynamic helpers

These SPs are never named in a `CommandText` literal; callers pass the name into a shared helper. All `CheckDuplicate*` SPs share the contract `@master` / `@fmid` in, `@Status char(1)` out (`'Y'`/`'N'`).

| Helper | SP name | Caller |
|---|---|---|
| `AccountSearch` | `CostcenterSearch` | `Ivendorbillwiseageing.cs:66` |
| `AccountSearch` | `CostcenterSearch` | `Icustomerbillwiseaegingsummary.cs:68` |
| `AccountSearch` | `CostcenterSearch` | `ICommonFunctions.cs:7443` |
| `AccountSearch` | `CostcenterSearch` | `Icustomerbillwiseaeging.cs:77` |
| `AccountSearch` | `CostcenterSearch` | `IcustomerLedger.cs:71` |
| `AccountSearch` | `CostcenterSearch` | `ICommonFunctions.cs:2427` |
| `AccountSearch` | `CostcenterSearch` | `ICommonFunctions.cs:5385` |
| `AccountSearch` | `CostcenterSearch` | `Ivendorbilwiseageingsummary.cs:68` |
| `AccountSearch` | `CustomerSearch` | `Ivendorbilwiseageingsummary.cs:157` |
| `AccountSearch` | `CustomerSearch` | `Icustomerbillwiseaeging.cs:166` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:7385` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:5336` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:2670` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:5976` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:7768` |
| `AccountSearch` | `CustomerSearch` | `ICommonFunctions.cs:2732` |
| `AccountSearch` | `CustomerSearch` | `Ivendorbillwiseageing.cs:155` |
| `AccountSearch` | `CustomerSearch` | `IcustomerLedger.cs:160` |
| `AccountSearch` | `CustomerSearch` | `Icustomerbillwiseaegingsummary.cs:157` |
| `AccountSearch` | `ProductSearch` | `ICommonFunctions.cs:5440` |
| `AccountSearch` | `ProductSearch` | `ICommonFunctions.cs:22126` |
| `AccountSearch` | `ShiptoSearch` | `ICommonFunctions.cs:7825` |
| `AccountSearch` | `ShiptoSearch` | `ICommonFunctions.cs:2793` |
| `AccountSearch` | `WarehouseSearch` | `ICommonFunctions.cs:5921` |
| `AccountSearch` | `WarehouseSearch` | `ICommonFunctions.cs:7504` |
| `CheckDuplicate` | `areaname` | `frm_area.cs:215` |
| `CheckDuplicate` | `BankMasterExists` | `frm_bankmaster.cs:264` |
| `CheckDuplicate` | `barcodefilesExists` | `frm_barcodesetting.cs:606` |
| `CheckDuplicate` | `CityMasterExists` | `frm_city.cs:253` |
| `CheckDuplicate` | `currencyname` | `frm_currencymaster.cs:224` |
| `CheckDuplicate` | `EmailTemplateMasterExists` | `Email_Templates.cs:251` |
| `CheckDuplicate` | `PaymentTermsMasterExists` | `frm_paymentterms.cs:234` |
| `CheckDuplicate` | `PrintSettingsExists` | `frm_Mprintsetting.cs:207` |
| `CheckDuplicate` | `PrintSettingsExists` | `frm_reportsettings.cs:529` |
| `CheckDuplicate` | `ProductPriceBookExists` | `frm_productpricebook.cs:256` |
| `CheckDuplicate` | `RemainderExists` | `frm_remainders.cs:310` |
| `CheckDuplicate` | `RoleMasterExists` | `frm_role.cs:1088` |
| `CheckDuplicate` | `salesdupname` | `frm_sales_man.cs:289` |
| `CheckDuplicate` | `TaxMasterExists` | `frm_taxmaster.cs:481` |
| `CheckDuplicate` | `UnitsMasterExists` | `frm_unitsmaster.cs:243` |
| `CheckDuplicate` | `UserMasterExists` | `frm_gstfield.cs:48` |
| `CheckDuplicate` | `UserMasterExists` | `Email_Templates.cs:224` |
| `CheckDuplicate` | `UserMasterExists` | `frm_user.cs:125` |
| `CheckDuplicateCode` | `areaCode` | `frm_area_m.cs:313` |
| `CheckDuplicateCode` | `areaCode` | `frm_area.cs:225` |
| `CheckDuplicateCode` | `CitymasterExistsCode` | `frm_city.cs:265` |
| `CheckDuplicateCode` | `currencyCode` | `frm_currencymaster.cs:235` |
| `CheckDuplicateCode` | `PaymentTermsmasterExistsCode` | `frm_payterms.cs:325` |
| `CheckDuplicateCode` | `PaymentTermsmasterExistsCode` | `frm_paymentterms.cs:246` |
| `CheckDuplicateCode` | `ProductPriceBookExistsCode` | `frm_productpricebook.cs:266` |
| `CheckDuplicateCode` | `salesdupcode` | `frm_sales_m.cs:330` |
| `CheckDuplicateCode` | `salesdupcode` | `frm_sales_man.cs:302` |
| `CheckDuplicateCode` | `TaxmasterExistsCode` | `frm_tax.cs:341` |
| `CheckDuplicateCode` | `TaxmasterExistsCode` | `frm_taxmaster.cs:492` |
| `CheckDuplicateCode` | `UnitsmasterExistsCode` | `frm_unitsmaster.cs:254` |
| `CheckDuplicateCode` | `UnitsmasterExistsCode` | `frm_unitm.cs:313` |
| `CheckDuplicateDefaultFile` | `PrintSettingsDefaultExists` | `frm_reportsettings.cs:526` |
| `CheckSNOTracking` | `SNOTrackingFind` | `frm_salinv.cs:10964` |
| `userlogincheck` | `userlogincheck` | `frm_login.cs:404` |

## Call sites by file

Parameter notation: plain name = input; `[output:Type(len)]` / `[return]` = non-input direction.

### IAccountMaster.cs (7)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 231 | `GetSettings` | `GetAccountSettings` | ExecuteNonQuery | @fTitle [output:VarChar(100)], @fCodeView [output:VarChar(100)], @fgrpidView [output:VarChar(100)], @fprintnameView [output:VarChar(100)], @fmobileView [output:VarChar(100)], @falterphoneView [output:VarChar(100)], @femailView [output:VarChar(100)], @faddressView [output:VarChar(100)], @fareaView [output:VarChar(100)], @fpincodeView [output:VarChar(100)], @fcityView [output:VarChar(100)], @fstateView [output:VarChar(100)], @fcountryView [output:VarChar(100)], @fGSTINView [output:VarChar(100)], @fpanView [output:VarChar(100)], @ftypeoftexpayerView [output:VarChar(100)], @fbusinesstypeView [output:VarChar(100)], @fcreditdaysView [output:VarChar(100)], @fcreditlimitView [output:VarChar(100)], @fAccounTypeView [output:VarChar(100)], @fPaymentTermsView [output:VarChar(100)], @fCostcenterView [output:VarChar(100)], @ftamilnameView [output:VarChar(100)], @fstatusView [output:VarChar(100)], @fcustomer [output:Int], @fcustomerCodeAuto [output:Int], @fcustomerCodePrefix [output:VarChar(100)], @fcustomerCodeAutoNo [output:VarChar(100)], @listviewhght [output:Int], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom1Selection [output:VarChar(100)], @fcustom2Selection [output:VarChar(100)], @fcustom3Selection [output:VarChar(100)], @fcustom4Selection [output:VarChar(100)], @fcustom5Selection [output:VarChar(100)], @fcustom6Selection [output:VarChar(100)], @fcustom7Selection [output:VarChar(100)], @fcustom8Selection [output:VarChar(100)], @fcustom9Selection [output:VarChar(100)], @fcustom10Selection [output:VarChar(100)], @DontrefreshDescAccMaster [output:Int], @fset1 [output:Int], @fset2 [output:Int], @fset3 [output:Int], @fset4 [output:Int], @fset5 [output:Int], @fset6 [output:Int], @fset7 [output:Int], @fset8 [output:Int], @fset9 [output:Int], @fset10 [output:Int], @fset11 [output:Int], @fset12 [output:Int], @fset13 [output:Int], @fset14 [output:Int], @fset15 [output:Int], @fcustom1AccType [output:Int], @fcustom2AccType [output:Int], @fcustom3AccType [output:Int], @fcustom4AccType [output:Int], @fcustom5AccType [output:Int], @fcustom6AccType [output:Int], @fcustom7AccType [output:Int], @fcustom8AccType [output:Int], @fcustom9AccType [output:Int], @fcustom10AccType [output:Int], @fcustom1AccGrp [output:Int], @fcustom2AccGrp [output:Int], @fcustom3AccGrp [output:Int], @fcustom4AccGrp [output:Int], @fcustom5AccGrp [output:Int], @fcustom6AccGrp [output:Int], @fcustom7AccGrp [output:Int], @fcustom8AccGrp [output:Int], @fcustom9AccGrp [output:Int], @fcustom10AccGrp [output:Int], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)] |
| 813 | `UpdateCustomerMaster` | `UpdateCustomerMasterdetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @fgstin, @fpan, @ftaxpayertype, @fbusinesstype, @fshipto, @freffername, @freffermobileno, @fcustsource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 1028 | `GetAccountDescriptionSearchNildontuse` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |
| 1061 | `CheckDuplicateNil` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 1099 | `CheckDuplicateCodeNil` | `CustomermasterExistsCode` | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 1447 | `InsertAccount` | `InsertCustomermaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @fGSTIN, @fpan, @ftypeoftexpayer, @fbusinesstype, @fshipto, @freffername, @freffernamemobileno, @fcustomersource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @custflg, @headflg, @attflag, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fmasterid [output:Int], (return) [return] |
| 1578 | `GetAccountFields` | `GetCustomerMasterFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fprintname [output:VarChar(2000)], @fcountrycode [output:VarChar(100)], @fmobile [output:VarChar(100)], @fextn [output:VarChar(100)], @falterphone [output:VarChar(100)], @femail [output:VarChar(500)], @fdob [output:Date], @fannivarsary [output:Date], @faddress [output:VarChar(2000)], @farea [output:Int], @fpincode [output:VarChar(50)], @fcity [output:Int], @fstate [output:Int], @fcountry [output:Int], @fgstin [output:VarChar(50)], @fpan [output:VarChar(50)], @ftypeoftexpayer [output:Int], @fbusinesstype [output:Int], @fshipto [output:Int], @freffername [output:VarChar(50)], @freffernamemobileno [output:VarChar(50)], @fcustomersource [output:Int], @fcreditdays [output:Float], @fcreditlimit [output:Float], @ftamilname [output:VarChar(100)], @fAccounType [output:Int], @fGtype [output:Int], @fIsGrp [output:Int], @fPayTerms [output:Int], @fcostcenter [output:Int], @fdefaultacc [output:Int], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:VarChar(50)], @fcreationtime [output:VarChar(50)], @flasteditdt [output:VarChar(50)], @flastedittime [output:VarChar(50)], @fuserc [output:Int] |

### Iarea.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 74 | `insertarea` | `Insertarea` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fprintname, @faddress, @fgrpid, @fpin, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 130 | `Updatearea` | `Updatearea` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fprintname, @faddress, @fgrpid, @fpin, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @status [output:Int] |
| 172 | `Getarea` | `Getarea` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(50)], @fcode [output:VarChar(50)], @fprintname [output:VarChar(50)], @faddress [output:VarChar(50)], @fpin [output:VarChar(50)] |
| 347 | `CheckDuplicateCode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 381 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |

### IBankMaster.cs (3)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 49 | `InsertBankMaster` | `InsertBankMaster` | ExecuteNonQuery | @fmasid, @fname, @faccno, @fifsccode, @fbkname, @fbkbranch, @fbkaddress, @fuser, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 116 | `UpdateBankMaster` | `UpdateBankMaster` | ExecuteNonQuery | @fmasterid, @fname, @faccno, @fifsccode, @fbkname, @fbkbranch, @fbkaddress, @fuser, @flasteditdt, @flastedittime, @status [output:Int] |
| 188 | `GetBankMasterFields` | `GetBankMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @faccno [output:VarChar(100)], @fifsccode [output:VarChar(100)], @fbkname [output:VarChar(100)], @fbkbranch [output:VarChar(100)], @fbkaddress [output:VarChar(2000)] |

### Ibarcdfilesetting.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 274 | `Insertbarcodefile` | `Insertfl_barcodefile` | ExecuteNonQuery | @fmasterid, @fvoucherindex, @ffilename, @foverall, @fcol1, @fcol2, @fcol3, @fcol4, @dataid [output:Int], (return) [return] |
| 345 | `Updatebarcodefile` | `Updatefl_barcodefile` | ExecuteNonQuery | @fmasterid, @fvoucherindex, @ffilename, @foverall, @fcol1, @fcol2, @fcol3, @fcol4, @status [output:Int] |
| 512 | `Insertfl_mainbarcfile` | `Insertfl_mainbarcfile` | ExecuteNonQuery | @id, @fbarcodemaintb, @ffile, @dataid [output:Int], (return) [return] |
| 610 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |

### Ibarcodesetting.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 514 | `Insertfl_barcode` | `Insertfl_barcode` | ExecuteNonQuery | @fid, @fvouchertype, @fbarlname, @fwidth, @fheight, @fleftmargin, @fgap, @fhorizontal, @fvertical, @fcol1, @fcol2, @dataid [output:Int], (return) [return] |
| 581 | `Updatefl_barcode` | `Updatefl_barcode` | ExecuteNonQuery | @fid, @fvouchertype, @fbarlname, @fwidth, @fheight, @fleftmargin, @fgap, @fhorizontal, @fvertical, @fcol1, @fcol2, @status [output:Int] |

### Ibilladjust.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 49 | `Insertfl_billadjust` | `Insertfl_billadjust` | ExecuteNonQuery | @fRefId, @fRef, @fDate_, @faccid, @fcostid, @fAmount, @fDueDate, @freftype, @dataid [output:Int], (return) [return] |

### ICommonFunctions.cs (21)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 932 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |
| 2095 | `CheckDuplicateCode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 2129 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 3993 | `GetAccountDecimal` | `GetAccDecimal` | ExecuteNonQuery | @currid, @currdec [output:Int] |
| 8812 | `GetRates` | *(dynamic)* | ExecuteNonQuery | @fproductid, @fdate, @faccountid, @fcostcenterid, @fpricebookid, @fvalue, @facctype, @frates [output:Float], (return) [return] |
| 11718 | `GetTransactionISettings` | `GetSalesInvoiceTransactionSettings` | ExecuteNonQuery | @fvouindex, @fTitle [output:VarChar(100)], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom11dtype [output:VarChar(100)], @fcustom12dtype [output:VarChar(100)], @fcustom13dtype [output:VarChar(100)], @fcustom14dtype [output:VarChar(100)], @fcustom15dtype [output:VarChar(100)], @fcustom16dtype [output:VarChar(100)], @fcustom17dtype [output:VarChar(100)], @fcustom18dtype [output:VarChar(100)], @fcustom19dtype [output:VarChar(100)], @fcustom20dtype [output:VarChar(100)], @fcustom21dtype [output:VarChar(100)], @fcustom22dtype [output:VarChar(100)], @fcustom23dtype [output:VarChar(100)], @fcustom24dtype [output:VarChar(100)], @fcustom25dtype [output:VarChar(100)], @fcustom26dtype [output:VarChar(100)], @fcustom27dtype [output:VarChar(100)], @fcustom28dtype [output:VarChar(100)], @fcustom29dtype [output:VarChar(100)], @fcustom30dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom11View [output:VarChar(100)], @fcustom12View [output:VarChar(100)], @fcustom13View [output:VarChar(100)], @fcustom14View [output:VarChar(100)], @fcustom15View [output:VarChar(100)], @fcustom16View [output:VarChar(100)], @fcustom17View [output:VarChar(100)], @fcustom18View [output:VarChar(100)], @fcustom19View [output:VarChar(100)], @fcustom20View [output:VarChar(100)], @fcustom21View [output:VarChar(100)], @fcustom22View [output:VarChar(100)], @fcustom23View [output:VarChar(100)], @fcustom24View [output:VarChar(100)], @fcustom25View [output:VarChar(100)], @fcustom26View [output:VarChar(100)], @fcustom27View [output:VarChar(100)], @fcustom28View [output:VarChar(100)], @fcustom29View [output:VarChar(100)], @fcustom30View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom11Text [output:VarChar(100)], @fcustom12Text [output:VarChar(100)], @fcustom13Text [output:VarChar(100)], @fcustom14Text [output:VarChar(100)], @fcustom15Text [output:VarChar(100)], @fcustom16Text [output:VarChar(100)], @fcustom17Text [output:VarChar(100)], @fcustom18Text [output:VarChar(100)], @fcustom19Text [output:VarChar(100)], @fcustom20Text [output:VarChar(100)], @fcustom21Text [output:VarChar(100)], @fcustom22Text [output:VarChar(100)], @fcustom23Text [output:VarChar(100)], @fcustom24Text [output:VarChar(100)], @fcustom25Text [output:VarChar(100)], @fcustom26Text [output:VarChar(100)], @fcustom27Text [output:VarChar(100)], @fcustom28Text [output:VarChar(100)], @fcustom29Text [output:VarChar(100)], @fcustom30Text [output:VarChar(100)], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)], @fdebitAccdef [output:Int], @fdebitAccview [output:Int], @fcreditAccdef [output:Int], @fcreditAccview [output:Int], @fcostcenterdef [output:Int], @fcostcenterview [output:Int], @fwarehousedef [output:Int], @fwarehouseview [output:Int], @fpaymenttermsdef [output:Int], @fpaymenttermsview [output:Int], @fcurrencydef [output:Int], @fcurrencyview [output:Int], @fplaceofsupplydef [output:Int], @fplaceofsupplyview [output:Int], @fshiptodef [output:Int], @fshiptoview [output:Int], @fcustomerorderno [output:Int], @forderdate [output:Int], @fupdatestockdef [output:Int], @fupdatestockview [output:Int], @fmakereceiptdef [output:Int], @fmakereceiptview [output:Int], @finvoicedate [output:Int], @finvoiceno [output:Int], @fupdatefinance [output:Int], @fupdateinventory [output:Int], @flinewiseAcc [output:Int], @fcostcenterplace [output:Int], @fwarehouseplace [output:Int], @fcustom1DBname [output:VarChar(100)], @fcustom2DBname [output:VarChar(100)], @fcustom3DBname [output:VarChar(100)], @fcustom4DBname [output:VarChar(100)], @fcustom5DBname [output:VarChar(100)], @fcustom6DBname [output:VarChar(100)], @fcustom7DBname [output:VarChar(100)], @fcustom8DBname [output:VarChar(100)], @fcustom9DBname [output:VarChar(100)], @fcustom10DBname [output:VarChar(100)], @fcustom11DBname [output:VarChar(100)], @fcustom12DBname [output:VarChar(100)], @fcustom13DBname [output:VarChar(100)], @fcustom14DBname [output:VarChar(100)], @fcustom15DBname [output:VarChar(100)], @fcustom16DBname [output:VarChar(100)], @fcustom1DBview [output:VarChar(100)], @fcustom2DBview [output:VarChar(100)], @fcustom3DBview [output:VarChar(100)], @fcustom4DBview [output:VarChar(100)], @fcustom5DBview [output:VarChar(100)], @fcustom6DBview [output:VarChar(100)], @fcustom7DBview [output:VarChar(100)], @fcustom8DBview [output:VarChar(100)], @fcustom9DBview [output:VarChar(100)], @fcustom10DBview [output:VarChar(100)], @fcustom11DBview [output:VarChar(100)], @fcustom12DBview [output:VarChar(100)], @fcustom13DBview [output:VarChar(100)], @fcustom14DBview [output:VarChar(100)], @fcustom15DBview [output:VarChar(100)], @fcustom16DBview [output:VarChar(100)], @fcustom1DBText [output:VarChar(100)], @fcustom2DBText [output:VarChar(100)], @fcustom3DBText [output:VarChar(100)], @fcustom4DBText [output:VarChar(100)], @fcustom5DBText [output:VarChar(100)], @fcustom6DBText [output:VarChar(100)], @fcustom7DBText [output:VarChar(100)], @fcustom8DBText [output:VarChar(100)], @fcustom9DBText [output:VarChar(100)], @fcustom10DBText [output:VarChar(100)], @fcustom11DBText [output:VarChar(100)], @fcustom12DBText [output:VarChar(100)], @fcustom13DBText [output:VarChar(100)], @fcustom14DBText [output:VarChar(100)], @fcustom15DBText [output:VarChar(100)], @fcustom16DBText [output:VarChar(100)], @fcustom1Index [output:Int], @fcustom2Index [output:Int], @fcustom3Index [output:Int], @fcustom4Index [output:Int], @fcustom5Index [output:Int], @fcustom6Index [output:Int], @fcustom7Index [output:Int], @fcustom8Index [output:Int], @fcustom9Index [output:Int], @fcustom10Index [output:Int], @fcustom11Index [output:Int], @fcustom12Index [output:Int], @fcustom13Index [output:Int], @fcustom14Index [output:Int], @fcustom15Index [output:Int], @fcustom16Index [output:Int], @froundoffauto [output:Int], @froundoffaccpost [output:Int], @fstockvalue [output:VarChar(5000)] |
| 13353 | `GetCustomerMasterinformation` | `GetCustomerMasterinformation` | ExecuteNonQuery | @fmasterid, @fAccounType [output:Int], @ftypeoftexpayer [output:Int], @fbusinesstype [output:Int], @fstate [output:Int], @fcreditlimit [output:Float], @fcreditdays [output:Float] |
| 13431 | `Getproduct` | `GetProduct` | ExecuteNonQuery | @fmasid, @fAccounType [output:Int], @fproductcategory [output:Int], @fValuationMethod [output:Int], @fcounter [output:Int], @fbrand [output:Int], @fproductloc [output:Int], @fmedicalorrestcategory [output:Int], @fSchedule [output:Int], @fpharmcology [output:Int], @fformulation [output:Int], @fmanufacturer [output:Int] |
| 13668 | `GetFooterSettings` | `GetFooterTransactionSettings` | ExecuteNonQuery | @fvouindex, @finput1dtype [output:VarChar(100)], @finput2dtype [output:VarChar(100)], @finput3dtype [output:VarChar(100)], @finput4dtype [output:VarChar(100)], @finput5dtype [output:VarChar(100)], @finput6dtype [output:VarChar(100)], @finput7dtype [output:VarChar(100)], @finput8dtype [output:VarChar(100)], @finput9dtype [output:VarChar(100)], @finput10dtype [output:VarChar(100)], @finput11dtype [output:VarChar(100)], @finput12dtype [output:VarChar(100)], @finput13dtype [output:VarChar(100)], @finput14dtype [output:VarChar(100)], @finput15dtype [output:VarChar(100)], @finput1dbname [output:VarChar(100)], @finput2dbname [output:VarChar(100)], @finput3dbname [output:VarChar(100)], @finput4dbname [output:VarChar(100)], @finput5dbname [output:VarChar(100)], @finput6dbname [output:VarChar(100)], @finput7dbname [output:VarChar(100)], @finput8dbname [output:VarChar(100)], @finput9dbname [output:VarChar(100)], @finput10dbname [output:VarChar(100)], @finput11dbname [output:VarChar(100)], @finput12dbname [output:VarChar(100)], @finput13dbname [output:VarChar(100)], @finput14dbname [output:VarChar(100)], @finput15dbname [output:VarChar(100)], @finput1View [output:VarChar(100)], @finput2View [output:VarChar(100)], @finput3View [output:VarChar(100)], @finput4View [output:VarChar(100)], @finput5View [output:VarChar(100)], @finput6View [output:VarChar(100)], @finput7View [output:VarChar(100)], @finput8View [output:VarChar(100)], @finput9View [output:VarChar(100)], @finput10View [output:VarChar(100)], @finput11View [output:VarChar(100)], @finput12View [output:VarChar(100)], @finput13View [output:VarChar(100)], @finput14View [output:VarChar(100)], @finput15View [output:VarChar(100)], @finput1Text [output:VarChar(100)], @finput2Text [output:VarChar(100)], @finput3Text [output:VarChar(100)], @finput4Text [output:VarChar(100)], @finput5Text [output:VarChar(100)], @finput6Text [output:VarChar(100)], @finput7Text [output:VarChar(100)], @finput8Text [output:VarChar(100)], @finput9Text [output:VarChar(100)], @finput10Text [output:VarChar(100)], @finput11Text [output:VarChar(100)], @finput12Text [output:VarChar(100)], @finput13Text [output:VarChar(100)], @finput14Text [output:VarChar(100)], @finput15Text [output:VarChar(100)], @faccountposting1 [output:VarChar(100)], @faccountposting2 [output:VarChar(100)], @faccountposting3 [output:VarChar(100)], @faccountposting4 [output:VarChar(100)], @faccountposting5 [output:VarChar(100)], @faccountposting6 [output:VarChar(100)], @faccountposting7 [output:VarChar(100)], @faccountposting8 [output:VarChar(100)], @faccountposting9 [output:VarChar(100)], @faccountposting10 [output:VarChar(100)], @faccountposting11 [output:VarChar(100)], @faccountposting12 [output:VarChar(100)], @faccountposting13 [output:VarChar(100)], @faccountposting14 [output:VarChar(100)], @faccountposting15 [output:VarChar(100)], @faddtonet1 [output:VarChar(100)], @faddtonet2 [output:VarChar(100)], @faddtonet3 [output:VarChar(100)], @faddtonet4 [output:VarChar(100)], @faddtonet5 [output:VarChar(100)], @faddtonet6 [output:VarChar(100)], @faddtonet7 [output:VarChar(100)], @faddtonet8 [output:VarChar(100)], @faddtonet9 [output:VarChar(100)], @faddtonet10 [output:VarChar(100)], @faddtonet11 [output:VarChar(100)], @faddtonet12 [output:VarChar(100)], @faddtonet13 [output:VarChar(100)], @faddtonet14 [output:VarChar(100)], @faddtonet15 [output:VarChar(100)], @froff1 [output:VarChar(100)], @froff2 [output:VarChar(100)], @froff3 [output:VarChar(100)], @froff4 [output:VarChar(100)], @froff5 [output:VarChar(100)], @froff6 [output:VarChar(100)], @froff7 [output:VarChar(100)], @froff8 [output:VarChar(100)], @froff9 [output:VarChar(100)], @froff10 [output:VarChar(100)], @froff11 [output:VarChar(100)], @froff12 [output:VarChar(100)], @froff13 [output:VarChar(100)], @froff14 [output:VarChar(100)], @froff15 [output:VarChar(100)], @fpreload1 [output:VarChar(100)], @fpreload2 [output:VarChar(100)], @fpreload3 [output:VarChar(100)], @fpreload4 [output:VarChar(100)], @fpreload5 [output:VarChar(100)], @fpreload6 [output:VarChar(100)], @fpreload7 [output:VarChar(100)], @fpreload8 [output:VarChar(100)], @fpreload9 [output:VarChar(100)], @fpreload10 [output:VarChar(100)], @fpreload11 [output:VarChar(100)], @fpreload12 [output:VarChar(100)], @fpreload13 [output:VarChar(100)], @fpreload14 [output:VarChar(100)], @fpreload15 [output:VarChar(100)], @fformula1 [output:VarChar(100)], @fformula2 [output:VarChar(100)], @fformula3 [output:VarChar(100)], @fformula4 [output:VarChar(100)], @fformula5 [output:VarChar(100)], @fformula6 [output:VarChar(100)], @fformula7 [output:VarChar(100)], @fformula8 [output:VarChar(100)], @fformula9 [output:VarChar(100)], @fformula10 [output:VarChar(100)], @fformula11 [output:VarChar(100)], @fformula12 [output:VarChar(100)], @fformula13 [output:VarChar(100)], @fformula14 [output:VarChar(100)], @fformula15 [output:VarChar(100)], @fformulatype1 [output:VarChar(100)], @fformulatype2 [output:VarChar(100)], @fformulatype3 [output:VarChar(100)], @fformulatype4 [output:VarChar(100)], @fformulatype5 [output:VarChar(100)], @fformulatype6 [output:VarChar(100)], @fformulatype7 [output:VarChar(100)], @fformulatype8 [output:VarChar(100)], @fformulatype9 [output:VarChar(100)], @fformulatype10 [output:VarChar(100)], @fformulatype11 [output:VarChar(100)], @fformulatype12 [output:VarChar(100)], @fformulatype13 [output:VarChar(100)], @fformulatype14 [output:VarChar(100)], @fformulatype15 [output:VarChar(100)] |
| 14370 | `Getscreenfooter` | `Getfooter` | ExecuteNonQuery | @fmasid, @fscreenper0 [output:Float], @fscreenvalue0 [output:Float], @fscreenAccpost0 [output:Int], @fscreenper1 [output:Float], @fscreenvalue1 [output:Float], @fscreenAccpost1 [output:Int], @fscreenper2 [output:Float], @fscreenvalue2 [output:Float], @fscreenAccpost2 [output:Int], @fscreenper3 [output:Float], @fscreenvalue3 [output:Float], @fscreenAccpost3 [output:Int], @fscreenper4 [output:Float], @fscreenvalue4 [output:Float], @fscreenAccpost4 [output:Int], @fscreenper5 [output:Float], @fscreenvalue5 [output:Float], @fscreenAccpost5 [output:Int], @fscreenper6 [output:Float], @fscreenvalue6 [output:Float], @fscreenAccpost6 [output:Int], @fscreenper7 [output:Float], @fscreenvalue7 [output:Float], @fscreenAccpost7 [output:Int], @fscreenper8 [output:Float], @fscreenvalue8 [output:Float], @fscreenAccpost8 [output:Int], @fscreenper9 [output:Float], @fscreenvalue9 [output:Float], @fscreenAccpost9 [output:Int], @fscreenper10 [output:Float], @fscreenvalue10 [output:Float], @fscreenAccpost10 [output:Int], @fscreenper11 [output:Float], @fscreenvalue11 [output:Float], @fscreenAccpost11 [output:Int], @fscreenper12 [output:Float], @fscreenvalue12 [output:Float], @fscreenAccpost12 [output:Int], @fscreenper13 [output:Float], @fscreenvalue13 [output:Float], @fscreenAccpost13 [output:Int], @fscreenper14 [output:Float], @fscreenvalue14 [output:Float], @fscreenAccpost14 [output:Int], @fscreenper15 [output:Float], @fscreenvalue15 [output:Float], @fscreenAccpost15 [output:Int], @fscreenper16 [output:Float], @fscreenvalue16 [output:Float], @fscreenAccpost16 [output:Int] |
| 14836 | `Getheader` | `Getheader` | ExecuteNonQuery | @fmasid, @Version [output:VarChar(50)], @Nofitems [output:Int], @fcurrency [output:Int], @fuserid [output:VarChar(70)], @frole [output:Int], @creationdate [output:VarChar(50)], @creationtime [output:VarChar(50)], @lasteditdate [output:VarChar(50)], @lastedittime [output:VarChar(50)], @authorflag1 [output:Int], @authorflag2 [output:Int], @authorflag3 [output:Int], @vind [output:Int], @vno [output:VarChar(50)], @appr0 [output:Int], @appr1 [output:Int], @appr2 [output:Int], @appr3 [output:Int], @appr4 [output:Int], @appr5 [output:Int], @fgross [output:Float], @ftaxable [output:Float], @finvoicetot [output:Float], @fscreeno [output:Int], @isprint [output:Int], @printlayoutno [output:Int], @Computername [output:VarChar(100)], @ffinid [output:Int], @fcustomerorderdate [output:VarChar(100)] |
| 15385 | `GetheaderID` | `Getheaderid` | ExecuteNonQuery | @vind, @vno, @ffinid, @hid [output:Int], (return) [return] |
| 15577 | `insertheader` | `Insertheader` | ExecuteNonQuery | @Version, @Nofitems, @fcurrency, @fuserid, @frole, @creationdate, @creationtime, @lasteditdate, @lastedittime, @authorflag1, @authorflag2, @authorflag3, @vind, @vno, @appr0, @appr1, @appr2, @appr3, @appr4, @appr5, @fgross, @ftaxable, @finvoicetot, @fscreeno, @isprint, @printlayoutno, @Computername, @ffinid, @fcustomerorderno, @fcustomerorderdate, @hid [output:Int], (return) [return] |
| 15669 | `updateheader` | `Updateheader` | ExecuteNonQuery | @hid, @Version, @Nofitems, @fcurrency, @fuserid, @frole, @lasteditdate, @lastedittime, @authorflag1, @authorflag2, @authorflag3, @vind, @vno, @appr0, @appr1, @appr2, @appr3, @appr4, @appr5, @fgross, @ftaxable, @finvoicetot, @fscreeno, @isprint, @printlayoutno, @Computername, @ffinid, @fcustomerorderno, @fcustomerorderdate, @status [output:Int] |
| 15754 | `insertattachheader` | `Insertattachheader` | ExecuteNonQuery | @fattid, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, (return) [return] |
| 15923 | `Insertfl_data` | `Insertfl_data` | ExecuteNonQuery | @fbyid, @fseqid, @fcompid, @ffinid, @fvchindex, @fvoucherno, @fdate, @fduedate, @fdebitacc, @fcreditacc, @fdebitamount, @fcreditamount, @fshipto, @facctype, @ftaxpayer, @fbusinesstype, @fstate, @flimit, @fcreddays, @fprodid, @ffirstrowflag, @fprodtype, @fprodcategory, @fvaluationmethod, @fpricebookid, @fcostcenter, @fwarehouse, @fpaymentterms, @fcounter, @fbrand, @fagent, @fprodloc, @fsalesman, @fmedicalcategory, @fschedule, @fpharmacology, @fformulation, @fmanufacturer, @ftag0, @ftag1, @ftag2, @ftag3, @ftag4, @ftag5, @ftag6, @ftag7, @ftag8, @ftag9, @ftag10, @flink, @flink1, @flink2, @flink3, @flink4, @flink5, @flink6, @flink7, @flink8, @flink9, @fbilloff, @ffinupdate, @finvupdate, @fsuspendflg, @fschemeid, @fserialnoid, @freservid, @freservflag, @fexchangrate, @fmakerecipt, @faddition1, @faddition2, @faddition3, @faddition4, @faddition5, @faddition6, @faddition7, @faddition8, @faddition9, @faddition10, @faddition11, @faddition12, @faddition13, @faddition14, @faddition15, @ftax, @funit, @fconv, @fbaseunit, @fqty, @fqty2, @fpostqty, @ffreeQty, @fmrp, @fisinclusivetax, @frate, @fgross, @fcustomid, @fscreenid, @fcustombid, @fbatchid, @fhid, @fcreatedate, @fstockvalue, @favgrate, @fbid, @fmaxbid, @frid, @fbodyid [output:Int], (return) [return] |
| 17402 | `InsertUpdateStock` | `InsertUpdateStock` | ExecuteNonQuery | @fprodid, @fdate, @fwarehouse |
| 17974 | `userlogincheck` | *(dynamic)* | ExecuteNonQuery | @fname, @pass, @masid [output:Int], @block_user [output:Int] |
| 18021 | `lgn` | `Getuser` | ExecuteNonQuery | @fname, @pass, @fname1 [output:VarChar(100)], @fcostcenter [output:Int], @RoleId [output:Int], @fwarehouse [output:Int] |
| 20156 | `CheckDuplicateDefaultFile` | *(dynamic)* | ExecuteNonQuery | @master, @fvindex, @Status [output:Char(1)] |
| 21678 | `InsertLoginDetails` | `InsertLogindetails` | ExecuteNonQuery | @fuserid, @fusername, @froleid, @fsystemname, @fstatus, @flogintime, @floginmode, @fcompanycode, @fipaddress, @frstatus [output:Int] |

### ICompanyTableCreation.cs (6)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 64 | `InsertCompany` | `InsertCompanydetails` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fcompanyaddress, @ffyear, @fcity, @fpin, @fstate, @fcountry, @fgstin, @fgstindate, @fTurnover, @fpan, @ftaxpayertype, @fbusinesstype, @fpassword, @fcnfrmpass, @femail, @fextn, @fphone, @fcountrycode, @fmobile, @fwebsite, @fuser, @fStatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @flogo, @fmasterid [output:Int], (return) [return] |
| 144 | `GetCompanyFields` | `GetCompanyFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fcompanyaddress [output:VarChar(500)], @ffyear [output:Int], @fcity [output:Int], @fpin [output:VarChar(20)], @fstate [output:Int], @fcountry [output:Int], @fgstin [output:VarChar(20)], @fgstindate [output:Date], @fTurnover [output:Float], @fpan [output:VarChar(15)], @ftaxpayertype [output:Int], @fbusinesstype [output:Int], @fpassword [output:VarChar(50)], @fcnfrmpass [output:VarChar(50)], @femail [output:VarChar(200)], @fextn [output:VarChar(100)], @fphone [output:VarChar(100)], @fcountrycode [output:VarChar(100)], @fmobile [output:VarChar(100)], @fwebsite [output:VarChar(100)], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:Date], @fcreationtime [output:DateTime], @flasteditdt [output:Date], @flastedittime [output:DateTime] |
| 344 | `UpdateCompanyDetails` | `UpdateCompanydetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fcompanyaddress, @ffyear, @fcity, @fpin, @fstate, @fcountry, @fgstin, @fgstindate, @fTurnover, @fpan, @ftaxpayertype, @fbusinesstype, @fpassword, @fcnfrmpass, @femail, @fextn, @fphone, @fcountrycode, @fmobile, @fwebsite, @fuser, @fstatus, @flasteditdt, @flastedittime, @flogo, @status [output:Int] |
| 654 | `GetFinanceIDForCompany` | `GetFinanceIDForCompany` | ExecuteNonQuery | @Status [output:Int] |
| 682 | `GetAccountingNameUsingID` | `GetAccountingNameUsingID` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)] |
| 754 | `GetAccountingDate` | `GetAccountingDateUsingID` | ExecuteNonQuery | @fmasid, @fstdate [output:Date], @fenddt [output:Date] |

### ICostcenterMaster.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 44 | `InsertCostcenter` | `InsertCostcentermaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @fbudget, @farea, @fpincode, @fcity, @fstate, @fcountry, @fGSTIN, @fpan, @ftypeoftexpayer, @fbusinesstype, @fshipto, @freffername, @freffernamemobileno, @fcustomersource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @custflg, @headflg, @attflag, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fmasterid [output:Int], (return) [return] |
| 172 | `GetCostcenterFields` | `GetCostcenterMasterFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fprintname [output:VarChar(2000)], @fcountrycode [output:VarChar(100)], @fmobile [output:VarChar(100)], @fextn [output:VarChar(100)], @falterphone [output:VarChar(100)], @femail [output:VarChar(500)], @fdob [output:Date], @fannivarsary [output:Date], @faddress [output:VarChar(2000)], @fbudget [output:Float], @farea [output:Int], @fpincode [output:VarChar(50)], @fcity [output:Int], @fstate [output:Int], @fcountry [output:Int], @fgstin [output:VarChar(50)], @fpan [output:VarChar(50)], @ftypeoftexpayer [output:Int], @fbusinesstype [output:Int], @fshipto [output:Int], @freffername [output:VarChar(50)], @freffernamemobileno [output:VarChar(50)], @fcustomersource [output:Int], @fcreditdays [output:Float], @fcreditlimit [output:Float], @ftamilname [output:VarChar(100)], @fAccounType [output:Int], @fGtype [output:Int], @fIsGrp [output:Int], @fPayTerms [output:Int], @fcostcenter [output:Int], @fdefaultacc [output:Int], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:VarChar(50)], @fcreationtime [output:VarChar(50)], @flasteditdt [output:VarChar(50)], @flastedittime [output:VarChar(50)], @fuserc [output:Int] |
| 443 | `GetSettings` | `GetCostcenterSettings` | ExecuteNonQuery | @fTitle [output:VarChar(100)], @fCodeView [output:VarChar(100)], @fgrpidView [output:VarChar(100)], @fprintnameView [output:VarChar(100)], @fmobileView [output:VarChar(100)], @falterphoneView [output:VarChar(100)], @femailView [output:VarChar(100)], @faddressView [output:VarChar(100)], @fareaView [output:VarChar(100)], @fpincodeView [output:VarChar(100)], @fcityView [output:VarChar(100)], @fstateView [output:VarChar(100)], @fcountryView [output:VarChar(100)], @fGSTINView [output:VarChar(100)], @fpanView [output:VarChar(100)], @ftypeoftexpayerView [output:VarChar(100)], @fbusinesstypeView [output:VarChar(100)], @fcreditdaysView [output:VarChar(100)], @fcreditlimitView [output:VarChar(100)], @fAccounTypeView [output:VarChar(100)], @fPaymentTermsView [output:VarChar(100)], @fCostcenterView [output:VarChar(100)], @ftamilnameView [output:VarChar(100)], @fstatusView [output:VarChar(100)], @fcustomer [output:Int], @fcustomerCodeAuto [output:Int], @fcustomerCodePrefix [output:VarChar(100)], @fcustomerCodeAutoNo [output:VarChar(100)], @listviewhght [output:Int], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom1Selection [output:VarChar(100)], @fcustom2Selection [output:VarChar(100)], @fcustom3Selection [output:VarChar(100)], @fcustom4Selection [output:VarChar(100)], @fcustom5Selection [output:VarChar(100)], @fcustom6Selection [output:VarChar(100)], @fcustom7Selection [output:VarChar(100)], @fcustom8Selection [output:VarChar(100)], @fcustom9Selection [output:VarChar(100)], @fcustom10Selection [output:VarChar(100)], @DontrefreshDescAccMaster [output:Int], @fset1 [output:Int], @fset2 [output:Int], @fset3 [output:Int], @fset4 [output:Int], @fset5 [output:Int], @fset6 [output:Int], @fset7 [output:Int], @fset8 [output:Int], @fset9 [output:Int], @fset10 [output:Int], @fset11 [output:Int], @fset12 [output:Int], @fset13 [output:Int], @fset14 [output:Int], @fset15 [output:Int], @fcustom1AccType [output:Int], @fcustom2AccType [output:Int], @fcustom3AccType [output:Int], @fcustom4AccType [output:Int], @fcustom5AccType [output:Int], @fcustom6AccType [output:Int], @fcustom7AccType [output:Int], @fcustom8AccType [output:Int], @fcustom9AccType [output:Int], @fcustom10AccType [output:Int], @fcustom1AccGrp [output:Int], @fcustom2AccGrp [output:Int], @fcustom3AccGrp [output:Int], @fcustom4AccGrp [output:Int], @fcustom5AccGrp [output:Int], @fcustom6AccGrp [output:Int], @fcustom7AccGrp [output:Int], @fcustom8AccGrp [output:Int], @fcustom9AccGrp [output:Int], @fcustom10AccGrp [output:Int], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)] |
| 1024 | `UpdateCostcenterMaster` | `UpdateCostcenterMasterdetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @fbudget, @farea, @fpincode, @fcity, @fstate, @fcountry, @fgstin, @fpan, @ftaxpayertype, @fbusinesstype, @fshipto, @freffername, @freffermobileno, @fcustsource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |

### Icurrency.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 56 | `insert` | `Insertcurrency` | ExecuteNonQuery | @currid, @currName, @currCode, @currSymbol, @change, @fAccDecimal, @fconvrate, @currImage, @fcurrencyid [output:Int], (return) [return] |
| 97 | `Getcurrency` | `Getcurrency` | ExecuteNonQuery | @currid, @currName [output:VarChar(50)], @currCode [output:VarChar(50)], @currSymbol [output:VarChar(50)], @change [output:VarChar(50)], @fAccDecimal [output:Int], @fconvrate [output:Float] |
| 253 | `CheckDuplicateCode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 287 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @currid, @Status [output:Char(1)] |
| 392 | `Update` | `Updatecurrency` | ExecuteNonQuery | @currid, @currName, @currCode, @currSymbol, @change, @fAccDecimal, @fconvrate, @currImage, @status [output:Int] |

### Icustomerbillwiseaeging.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 130 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### Icustomerbillwiseaegingsummary.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 121 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### IcustomerLedger.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 124 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### IData.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 55 | `Insertfl_data` | `Insertfl_data` | ExecuteNonQuery | @fseqid, @fcompid, @ffinid, @fvchindex, @fvoucherno, @fdate, @fduedate, @fdebitacc, @fcreditacc, @fdebitamount, @fcreditamount, @fshipto, @facctype, @ftaxpayer, @fbusinesstype, @fstate, @flimit, @fcreddays, @fprodid, @ffirstrowflag, @fprodtype, @fprodcategory, @fvaluationmethod, @fpricebookid, @fcostcenter, @fwarehouse, @fpaymentterms, @fcounter, @fbrand, @fagent, @fprodloc, @fsalesman, @fmedicalcategory, @fschedule, @fpharmacology, @fformulation, @fmanufacturer, @ftag0, @ftag1, @ftag2, @ftag3, @ftag4, @ftag5, @ftag6, @ftag7, @ftag8, @ftag9, @ftag10, @flink, @flink1, @flink2, @flink3, @flink4, @flink5, @flink6, @flink7, @flink8, @flink9, @fbilloff, @ffinupdate, @finvupdate, @fsuspendflg, @fschemeid, @fserialnoid, @freservid, @freservflag, @fexchangrate, @fmakerecipt, @faddition1, @faddition2, @faddition3, @faddition4, @faddition5, @faddition6, @faddition7, @faddition8, @faddition9, @faddition10, @faddition11, @faddition12, @faddition13, @faddition14, @faddition15, @ftax, @funit, @fconv, @fbaseunit, @fqty, @fqty2, @fpostqty, @ffreeQty, @fmrp, @fisinclusivetax, @frate, @fgross, @fcustomid, @fscreenid, @fcustombid, @fbatchid, @fhid, @fstockvalue, @favgrate, @fbid, @fmaxbid, @fcreatedate, @fbodyid [output:Int], (return) [return] |
| 219 | `Getfl_data` | `Getfl_data` | ExecuteNonQuery | @fvoucherno, @fbid [output:Int], @fseqid [output:Int], @fcompid [output:Int], @ffinid [output:Int], @fvchindex [output:Int], @fdate [output:VarChar(50)], @fduedate [output:VarChar(50)], @fdebitacc [output:Int], @fcreditacc [output:Int], @fdebitamount [output:Float], @fcreditamount [output:Float], @fshipto [output:Int], @facctype [output:Int], @ftaxpayer [output:Int], @fbusinesstype [output:Int], @fstate [output:Int], @flimit [output:Float], @fcreddays [output:Int], @fprodid [output:Int], @ffirstrowflag [output:Int], @fprodtype [output:Int], @fprodcategory [output:Int], @fvaluationmethod [output:Int], @fpricebookid [output:Int], @fcostcenter [output:Int], @fwarehouse [output:Int], @fpaymentterms [output:Int], @fcounter [output:Int], @fbrand [output:Int], @fagent [output:Int], @fprodloc [output:Int], @fsalesman [output:Int], @fmedicalcategory [output:Int], @fschedule [output:Int], @fpharmacology [output:Int], @fformulation [output:Int], @fmanufacturer [output:Int], @ftag0 [output:Int], @ftag1 [output:Int], @ftag2 [output:Int], @ftag3 [output:Int], @ftag4 [output:Int], @ftag5 [output:Int], @ftag6 [output:Int], @ftag7 [output:Int], @ftag8 [output:Int], @ftag9 [output:Int], @ftag10 [output:Int], @flink [output:Int], @flink1 [output:Int], @flink2 [output:Int], @flink3 [output:Int], @flink4 [output:Int], @flink5 [output:Int], @flink6 [output:Int], @flink7 [output:Int], @flink8 [output:Int], @flink9 [output:Int], @fbilloff [output:Int], @ffinupdate [output:Int], @finvupdate [output:Int], @fsuspendflg [output:Int], @fschemeid [output:Int], @fserialnoid [output:Int], @freservid [output:Int], @freservflag [output:Int], @fexchangrate [output:Float], @fmakerecipt [output:Int], @faddition1 [output:Int], @faddition2 [output:Int], @faddition3 [output:Int], @faddition4 [output:Int], @faddition5 [output:Int], @faddition6 [output:Int], @faddition7 [output:Int], @faddition8 [output:Int], @faddition9 [output:Int], @faddition10 [output:Int], @faddition11 [output:Int], @faddition12 [output:Int], @faddition13 [output:Int], @faddition14 [output:Int], @faddition15 [output:Int], @ftax [output:Int], @funit [output:Int], @fconv [output:Float], @fbaseunit [output:Int], @fqty [output:Float], @fqty2 [output:Float], @fpostqty [output:Float], @ffreeQty [output:Float], @fmrp [output:Float], @fisinclusivetax [output:Int], @frate [output:Float], @fgross [output:Float], @fcustomid [output:Int], @fscreenid [output:Int], @fcustombid [output:Int], @fbatchid [output:Int], @fhid [output:Int], @feid [output:Int], @fcreatedate [output:DateTime] |
| 883 | `Updatefl_data` | `Updatefl_data` | ExecuteNonQuery | @fbid, @fseqid, @fcompid, @ffinid, @fvchindex, @fvoucherno, @fdate, @fduedate, @fdebitacc, @fcreditacc, @fdebitamount, @fcreditamount, @fshipto, @facctype, @ftaxpayer, @fbusinesstype, @fstate, @flimit, @fcreddays, @fprodid, @ffirstrowflag, @fprodtype, @fprodcategory, @fvaluationmethod, @fpricebookid, @fcostcenter, @fwarehouse, @fpaymentterms, @fcounter, @fbrand, @fagent, @fprodloc, @fsalesman, @fmedicalcategory, @fschedule, @fpharmacology, @fformulation, @fmanufacturer, @ftag0, @ftag1, @ftag2, @ftag3, @ftag4, @ftag5, @ftag6, @ftag7, @ftag8, @ftag9, @ftag10, @flink, @flink1, @flink2, @flink3, @flink4, @flink5, @flink6, @flink7, @flink8, @flink9, @fbilloff, @ffinupdate, @finvupdate, @fsuspendflg, @fschemeid, @fserialnoid, @freservid, @freservflag, @fexchangrate, @fmakerecipt, @faddition1, @faddition2, @faddition3, @faddition4, @faddition5, @faddition6, @faddition7, @faddition8, @faddition9, @faddition10, @faddition11, @faddition12, @faddition13, @faddition14, @faddition15, @ftax, @funit, @fconv, @fbaseunit, @fqty, @fqty2, @fpostqty, @ffreeQty, @fmrp, @fisinclusivetax, @frate, @fgross, @fcustomid, @fscreenid, @fcustombid, @fbatchid, @fhid, @feid, @fcreatedate, @status [output:Int] |
| 1027 | `Deletefl_data` | `Deletefl_data` | ExecuteNonQuery | @masterid [output:VarChar(50)] |

### Iemailsettings.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 47 | `Insertfl_emailsettings` | `Insertfl_emailsettings` | ExecuteNonQuery | @fmasterid, @femaildepartment, @fservertype, @fincomingaddress, @fincomingportno, @foutgoingaddress, @foutgoingportno, @fusername, @fpassword, @dataid [output:Int], (return) [return] |
| 108 | `Getfl_emailsettings` | `Getfl_emailsettings` | ExecuteNonQuery | @fmasterid, @femaildepartment [output:Int], @fservertype [output:Int], @fincomingaddress [output:VarChar(70)], @fincomingportno [output:VarChar(10)], @foutgoingaddress [output:VarChar(70)], @foutgoingportno [output:VarChar(10)], @fusername [output:VarChar(150)], @fpassword [output:VarChar(100)] |

### Iemailtemplate.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 620 | `Insertfl_emailtemplate` | `Insertfl_emailtemplate` | ExecuteNonQuery | @fmasterid, @fname, @fvindex, @fsubject, @fbody, @femail, @femailf, @fprintformat, @ftoemail, @faction, @dataid [output:Int], (return) [return] |
| 693 | `Getfl_emailtemplate` | `Getfl_emailtemplate` | ExecuteNonQuery | @fmasterid, @fname [output:VarChar(70)], @fvindex [output:VarChar(70)], @fsubject [output:VarChar(100)], @fbody [output:VarChar(300)], @femail [output:VarChar(300)], @femailf [output:VarBinary(7000)], @fprintformat [output:Int], @ftoemail [output:VarChar(150)], @faction [output:VarChar(70)] |
| 936 | `Updatefl_emailtemplate` | `Updatefl_emailtemplate` | ExecuteNonQuery | @fmasterid, @fname, @fvindex, @fsubject, @fbody, @femail, @femailf, @fprintformat, @ftoemail, @faction, @status [output:Int] |
| 978 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 1231 | `Insertfl_emailhistory` | `Insertfl_emailhistory` | ExecuteNonQuery | @fmasterid, @ftemplate, @femail, @fvouchertype, @fisfailure, @dataid [output:Int], (return) [return] |

### Igstconfiguration.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 122 | `Insertgstvouchertype` | `Insertgstvouchertype` | ExecuteNonQuery | @fmasid, @fvouchertype, @fbusinesstype, @fnatureofdoc, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15, @fmasterid [output:Int], (return) [return] |
| 207 | `Updategstvouchertype` | `Updategstvouchertype` | ExecuteNonQuery | @fmasterid, @fvouchertype, @fbusinesstype, @fnatureofdoc, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15, @status [output:Int] |
| 635 | `InsertAccount` | `InsertGstConfiguration` | ExecuteNonQuery | @fmasid, @fname, @flegalname, @fgstin, @fgstdate, @ftin, @fstate, @fpin, @faggregate1, @fpan, @ftaxpayertype, @fbankname, @fbranch, @faccountno, @fbranchifsc, @finvoiceno, @fgstvoucher, @faccountmaster, @fdateapplyfrom, @feinvoicehsn, @fqrcode, @fcontactperson, @fmobileno, @fphoneno, @faddress1, @faddress2, @fcity, @fdistrict, @femail, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15, @fcol16, @fcol17, @fcol18, @fcol19, @fcol20, @fcol21, @fcol22, @fcol23, @fcol24, @fcol25, @fcol26, @fcol27, @fcol28, @fcol29, @fcol30, @fmasterid [output:Int], (return) [return] |
| 767 | `Updatedata` | `UpdateGstConfiguration` | ExecuteNonQuery | @fmasterid, @fname, @flegalname, @fgstin, @fgstdate, @ftin, @fstate, @fpin, @faggregate1, @fpan, @ftaxpayertype, @fbankname, @fbranch, @faccountno, @fbranchifsc, @finvoiceno, @fgstvoucher, @faccountmaster, @fdateapplyfrom, @feinvoicehsn, @fqrcode, @fcontactperson, @fmobileno, @fphoneno, @faddress1, @faddress2, @fcity, @fdistrict, @femail, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15, @fcol16, @fcol17, @fcol18, @fcol19, @fcol20, @fcol21, @fcol22, @fcol23, @fcol24, @fcol25, @fcol26, @fcol27, @fcol28, @fcol29, @fcol30, @status [output:Int] |

### Iheader.cs (14)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 135 | `?` | `Insertheader` | ExecuteNonQuery | @Version, @Nofitems, @fcurrency, @fuserid, @frole, @creationdate, @creationtime, @lasteditdate, @lastedittime, @authorflag1, @authorflag2, @authorflag3, @vind, @vno, @appr0, @appr1, @appr2, @appr3, @appr4, @appr5, @fgross, @ftaxable, @finvoicetot, @fscreeno, @isprint, @printlayoutno, @Computername, @ffinid, @fcustomerorderno, @fcustomerorderdate, @hid [output:Int], (return) [return] |
| 228 | `?` | `Updateheader` | ExecuteNonQuery | @hid, @Version, @Nofitems, @fcurrency, @fuserid, @frole, @lasteditdate, @lastedittime, @authorflag1, @authorflag2, @authorflag3, @vind, @vno, @appr0, @appr1, @appr2, @appr3, @appr4, @appr5, @fgross, @ftaxable, @finvoicetot, @fscreeno, @isprint, @printlayoutno, @Computername, @ffinid, @fcustomerorderno, @fcustomerorderdate, @status [output:Int] |
| 307 | `?` | `Getheader` | ExecuteNonQuery | @fmasid, @Version [output:VarChar(50)], @Nofitems [output:Int], @fcurrency [output:Int], @fuserid [output:Int], @frole [output:Int], @authorflag1 [output:Int], @authorflag2 [output:Int], @authorflag3 [output:Int], @vind [output:Int], @vno [output:VarChar(50)], @appr0 [output:Int], @appr1 [output:Int], @appr2 [output:Int], @appr3 [output:Int], @appr4 [output:Int], @appr5 [output:Int], @fgross [output:Float], @ftaxable [output:Float], @finvoicetot [output:Float], @fscreeno [output:Int], @isprint [output:Int], @printlayoutno [output:Int], @Computername [output:VarChar(100)], @ffinid [output:Int] |
| 1185 | `insertextrabody` | `Insertextrabody` | ExecuteNonQuery | @feid, @fextra1, @fextra2, @fextra3, @fextra4, @fextra5, @fextra6, @fextra7, @fextra8, @fextra9, @fextra10, @fextra11, @fextra12, @fextra13, @fextra14, @fextra15, (return) [return] |
| 1262 | `updateextrabody` | `updateextrabody` | ExecuteNonQuery | @feid, @fextra1, @fextra2, @fextra3, @fextra4, @fextra5, @fextra6, @fextra7, @fextra8, @fextra9, @fextra10, @fextra11, @fextra12, @fextra13, @fextra14, @fextra15, @status [output:Int] |
| 1324 | `Getextrabody` | `Getextrabody` | ExecuteNonQuery | @fmasid, @fextra1 [output:VarChar(100)], @fextra2 [output:VarChar(100)], @fextra3 [output:VarChar(100)], @fextra4 [output:VarChar(100)], @fextra5 [output:VarChar(100)], @fextra6 [output:VarChar(100)], @fextra7 [output:VarChar(100)], @fextra8 [output:VarChar(100)], @fextra9 [output:VarChar(100)], @fextra10 [output:VarChar(100)], @fextra11 [output:VarChar(100)], @fextra12 [output:VarChar(100)], @fextra13 [output:VarChar(100)], @fextra14 [output:VarChar(100)], @fextra15 [output:VarChar(100)] |
| 1597 | `insertscreenfooter` | `Insertscreenfooter` | ExecuteNonQuery | @fmasid, @fscreenper0, @fscreenvalue0, @fscreenAccpost0, @fscreenper1, @fscreenvalue1, @fscreenAccpost1, @fscreenper2, @fscreenvalue2, @fscreenAccpost2, @fscreenper3, @fscreenvalue3, @fscreenAccpost3, @fscreenper4, @fscreenvalue4, @fscreenAccpost4, @fscreenper5, @fscreenvalue5, @fscreenAccpost5, @fscreenper6, @fscreenvalue6, @fscreenAccpost6, @fscreenper7, @fscreenvalue7, @fscreenAccpost7, @fscreenper8, @fscreenvalue8, @fscreenAccpost8, @fscreenper9, @fscreenvalue9, @fscreenAccpost9, @fscreenper10, @fscreenvalue10, @fscreenAccpost10, @fscreenper11, @fscreenvalue11, @fscreenAccpost11, @fscreenper12, @fscreenvalue12, @fscreenAccpost12, @fscreenper13, @fscreenvalue13, @fscreenAccpost13, @fscreenper14, @fscreenvalue14, @fscreenAccpost14, @fscreenper15, @fscreenvalue15, @fscreenAccpost15, @fscreenper16, @fscreenvalue16, @fscreenAccpost16, @fscreenid [output:Int], (return) [return] |
| 1714 | `updatescreenfooter` | `Updatescreenfooter` | ExecuteNonQuery | @fscreenid, @fscreenper0, @fscreenvalue0, @fscreenAccpost0, @fscreenper1, @fscreenvalue1, @fscreenAccpost1, @fscreenper2, @fscreenvalue2, @fscreenAccpost2, @fscreenper3, @fscreenvalue3, @fscreenAccpost3, @fscreenper4, @fscreenvalue4, @fscreenAccpost4, @fscreenper5, @fscreenvalue5, @fscreenAccpost5, @fscreenper6, @fscreenvalue6, @fscreenAccpost6, @fscreenper7, @fscreenvalue7, @fscreenAccpost7, @fscreenper8, @fscreenvalue8, @fscreenAccpost8, @fscreenper9, @fscreenvalue9, @fscreenAccpost9, @fscreenper10, @fscreenvalue10, @fscreenAccpost10, @fscreenper11, @fscreenvalue11, @fscreenAccpost11, @fscreenper12, @fscreenvalue12, @fscreenAccpost12, @fscreenper13, @fscreenvalue13, @fscreenAccpost13, @fscreenper14, @fscreenvalue14, @fscreenAccpost14, @fscreenper15, @fscreenvalue15, @fscreenAccpost15, @fscreenper16, @fscreenvalue16, @fscreenAccpost16, @status [output:Int] |
| 1812 | `Getscreenfooter` | `Getscreen !! malformed name 'Getscreen,'` | ExecuteNonQuery | @fmasid, @fscreenper0 [output], @fscreenvalue0 [output:Float], @fscreenAccpost0 [output], @fscreenper1 [output:Float], @fscreenvalue1 [output:Float], @fscreenAccpost1 [output:Int], @fscreenper2 [output:Float], @fscreenvalue2 [output:Float], @fscreenAccpost2 [output:Int], @fscreenper3 [output:Float], @fscreenvalue3 [output:Float], @fscreenAccpost3 [output:Int], @fscreenper4 [output:Float], @fscreenvalue4 [output:Float], @fscreenAccpost4 [output:Int], @fscreenper5 [output:Float], @fscreenvalue5 [output:Float], @fscreenAccpost5 [output:Int], @fscreenper6 [output:Float], @fscreenvalue6 [output:Float], @fscreenAccpost6 [output:Int], @fscreenper7 [output:Float], @fscreenvalue7 [output:Float], @fscreenAccpost7 [output:Int], @fscreenper8 [output:Float], @fscreenvalue8 [output:Float], @fscreenAccpost8 [output:Int], @fscreenper9 [output:Float], @fscreenvalue9 [output:Float], @fscreenAccpost9 [output:Int], @fscreenper10 [output:Float], @fscreenvalue10 [output:Float], @fscreenAccpost10 [output:Int], @fscreenper11 [output:Float], @fscreenvalue11 [output:Float], @fscreenAccpost11 [output:Int], @fscreenper12 [output:Float], @fscreenvalue12 [output:Float], @fscreenAccpost12 [output:Int], @fscreenper13 [output:Float], @fscreenvalue13 [output:Float], @fscreenAccpost13 [output:Int], @fscreenper14 [output:Float], @fscreenvalue14 [output:Float], @fscreenAccpost14 [output:Int], @fscreenper15 [output:Float], @fscreenvalue15 [output:Float], @fscreenAccpost15 [output:Int], @fscreenper16 [output:Float], @fscreenvalue16 [output:Float], @fscreenAccpost16 [output:Int] |
| 2223 | `insertfinancialyearsetting` | `Insertfinancialyearsetting` | ExecuteNonQuery | @fmasid, @fvno, @fvind, @ffinid, @fprefix, @fsuffix, @billwiseadjustment, @fmasterid [output:Int], (return) [return] |
| 2291 | `updatefinancialyearsetting` | `Updatefinancialyearsetting` | ExecuteNonQuery | @fmasterid, @fvno, @fvind, @ffinid, @fprefix, @fsuffix, @billwiseadjustment, @status [output:Int] |
| 2348 | `Getfinancialyearsetting` | `Getfinancialyearsetting` | ExecuteNonQuery | @fvind, @ffinid, @fmasid [output:Int], @fvno [output:VarChar(100)], @fprefix [output:VarChar(10)], @fsuffix [output:VarChar(10)], @billwiseadjustment [output:Int] |
| 2643 | `insertfinancialyearsetting1` | `Insertfinancialyearsetting1` | ExecuteNonQuery | @fmasid, @fvno, @fvind, @ffinid, @fprefix, @fsuffix, @billwiseadjustment, @fcostcenterid, @fcostcenterflag, @fmasterid [output:Int], (return) [return] |
| 2754 | `insertcustomheader` | `Insertcustomheader !! malformed name 'Insertcustomheader '` | ExecuteNonQuery | @fcustomid, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fcustom11, @fcustom12, @fcustom13, @fcustom14, @fcustom15, @fcustom16, @fcustom17, @fcustom18, @fcustom19, @fcustom20, @fcustom21, @fcustom22, @fcustom23, @fcustom24, @fcustom25, @fcustom26, @fcustom27, @fcustom28, @fcustom29, @fcustom30, @statusid [output:Int], (return) [return] |

### Imprintsetting.cs (3)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 271 | `InsertPrintSettings` | `InsertPrintSettings` | ExecuteNonQuery | @fmasid, @fvoucherindex, @ffilename, @fheader, @fshipto, @fcomplogo, @fname, @fhname, @fhsn, @fdgvcustom, @fdgvbody, @fdgvbodycnt, @fdgvfooter, @fdgvfootercnt, @fbody, @fpage, @foverall, @fflg, @fflg1, @fdocname, @fdocformula, @fsdef, @ffootervd, @factive, @ffsname, @fmasterid [output:Int], (return) [return] |
| 365 | `UpdatePrintSettings` | `UpdatePrintSettings` | ExecuteNonQuery | @fmasterid, @fvoucherindex, @ffilename, @fheader, @fshipto, @fcomplogo, @fname, @fhname, @fhsn, @fdgvcustom, @fdgvbody, @fdgvbodycnt, @fdgvfooter, @fdgvfootercnt, @fbody, @fpage, @foverall, @fflg, @fflg1, @fdocname, @fdocformula, @fsdef, @ffootervd, @factive, @ffsname, @status [output:Int] |
| 584 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @vindex, @fmid, @Status [output:Char(1)] |

### IPriceBookRate.cs (3)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 125 | `InsertPriceBookRateMaster` | `InsertPriceBookRate` | ExecuteNonQuery | @fmasid, @fpricebookid, @fproductid, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @fmasterid [output:Int], (return) [return] |
| 197 | `UpdatePriceBookRateMaster` | `UpdatePriceBookrate` | ExecuteNonQuery | @fpricebookid, @fproductid, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @flasteditdt, @flastedittime, @fuserc, @status [output:Int] |
| 251 | `GetPriceBookRateMasterFields` | `GetPriceBookRateFields` | ExecuteNonQuery | @fpricebookid, @fproductid, @fsellingrate1 [output:Float], @fsellingrate2 [output:Float], @fsellingrate3 [output:Float], @fsellingrate4 [output:Float], @fsellingrate5 [output:Float] |

### IPrintSettings.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 45 | `InsertPrintSettings` | `InsertPrintSettings` | ExecuteNonQuery | @fmasid, @fvoucherindex, @ffilename, @fheader, @fshipto, @fcomplogo, @fname, @fhname, @fhsn, @fdgvcustom, @fdgvbody, @fdgvbodycnt, @fdgvfooter, @fdgvfootercnt, @fbody, @fpage, @foverall, @fflg, @fflg1, @fdocname, @fdocformula, @fsdef, @ffootervd, @factive, @ffsname, @fmasterid [output:Int], (return) [return] |
| 131 | `UpdatePrintSettings` | `UpdatePrintSettings` | ExecuteNonQuery | @fmasterid, @fvoucherindex, @ffilename, @fheader, @fshipto, @fcomplogo, @fname, @fhname, @fhsn, @fdgvcustom, @fdgvbody, @fdgvbodycnt, @fdgvfooter, @fdgvfootercnt, @fbody, @fpage, @foverall, @fflg, @fflg1, @fdocname, @fdocformula, @fsdef, @ffootervd, @factive, @ffsname, @status [output:Int] |

### IProductMaster.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 70 | `InsertProductMaster` | `InsertProductmaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fproductcategory, @fHSNCode, @ftax, @fbrand, @fcounter, @fproductloc, @fcostcenter, @fwarehouse, @fpricebookid, @fratetype, @ftaxpurchase, @fsafe1, @fsafe2, @fsafe3, @fIsalesitem, @fAllowNegativeStk, @fIsReturnAllow, @fValuationMethod, @fRoorder, @fIgnoreExpiry, @fbarcode, @fbarcode1, @fbarcode2, @fmanufacturer, @fpharmcology, @fmedicalorrestcategory, @fformulation, @fSchedule, @fIndication, @fbom, @fsetid, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @custflg, @headflg, @attflag, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fmasterid [output:Int], (return) [return] |
| 207 | `GetProductFields` | `GetProductMasterFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fprintname [output:VarChar(2000)], @ftamilname [output:VarChar(100)], @fAccounType [output:Int], @fGtype [output:Int], @fIsGrp [output:Int], @fproductcategory [output:Int], @fHSNCode [output:VarChar(50)], @ftax [output:Int], @fbrand [output:Int], @fcounter [output:Int], @fproductloc [output:Int], @fcostcenter [output:Int], @fwarehouse [output:Int], @fratetype [output:Int], @fIsalesitem [output:Int], @fAllowNegativeStk [output:Int], @fIsReturnAllow [output:Int], @fValuationMethod [output:Int], @fRoorder [output:Float], @fIgnoreExpiry [output:Int], @fbarcode [output:VarChar(70)], @fbarcode1 [output:VarChar(70)], @fbarcode2 [output:VarChar(70)], @fmanufacturer [output:Int], @fpharmcology [output:Int], @fmedicalorrestcategory [output:Int], @fformulation [output:Int], @fSchedule [output:Int], @fIndication [output:VarChar(2000)], @fbom [output:Int], @fsetid [output:Int], @fdefaultacc [output:Int], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:VarChar(50)], @fcreationtime [output:VarChar(50)], @flasteditdt [output:VarChar(50)], @flastedittime [output:VarChar(50)], @fuserc [output:Int] |
| 488 | `UpdateProductMaster` | `UpdateProductMasterdetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fproductcategory, @fHSNCode, @ftax, @fbrand, @fcounter, @fproductloc, @fcostcenter, @fwarehouse, @fpricebookid, @fratetype, @ftaxpurchase, @fsafe1, @fsafe2, @fsafe3, @fIsalesitem, @fAllowNegativeStk, @fIsReturnAllow, @fValuationMethod, @fRoorder, @fIgnoreExpiry, @fbarcode, @fbarcode1, @fbarcode2, @fmanufacturer, @fpharmcology, @fmedicalorrestcategory, @fformulation, @fSchedule, @fIndication, @fbom, @fsetid, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 601 | `GetSettings` | `GetProductSettings` | ExecuteNonQuery | @fTitle [output:VarChar(100)], @fCodeView [output:VarChar(100)], @fgrpidView [output:VarChar(100)], @fprintnameView [output:VarChar(100)], @fmobileView [output:VarChar(100)], @falterphoneView [output:VarChar(100)], @femailView [output:VarChar(100)], @faddressView [output:VarChar(100)], @fareaView [output:VarChar(100)], @fpincodeView [output:VarChar(100)], @fcityView [output:VarChar(100)], @fstateView [output:VarChar(100)], @fcountryView [output:VarChar(100)], @fGSTINView [output:VarChar(100)], @fpanView [output:VarChar(100)], @ftypeoftexpayerView [output:VarChar(100)], @fbusinesstypeView [output:VarChar(100)], @fcreditdaysView [output:VarChar(100)], @fcreditlimitView [output:VarChar(100)], @fAccounTypeView [output:VarChar(100)], @fPaymentTermsView [output:VarChar(100)], @fCostcenterView [output:VarChar(100)], @ftamilnameView [output:VarChar(100)], @fstatusView [output:VarChar(100)], @fcustomer [output:Int], @fcustomerCodeAuto [output:Int], @fcustomerCodePrefix [output:VarChar(100)], @fcustomerCodeAutoNo [output:VarChar(100)], @listviewhght [output:Int], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom1Selection [output:VarChar(100)], @fcustom2Selection [output:VarChar(100)], @fcustom3Selection [output:VarChar(100)], @fcustom4Selection [output:VarChar(100)], @fcustom5Selection [output:VarChar(100)], @fcustom6Selection [output:VarChar(100)], @fcustom7Selection [output:VarChar(100)], @fcustom8Selection [output:VarChar(100)], @fcustom9Selection [output:VarChar(100)], @fcustom10Selection [output:VarChar(100)], @DontrefreshDescAccMaster [output:Int], @fset1 [output:Int], @fset2 [output:Int], @fset3 [output:Int], @fset4 [output:Int], @fset5 [output:Int], @fset6 [output:Int], @fset7 [output:Int], @fset8 [output:Int], @fset9 [output:Int], @fset10 [output:Int], @fset11 [output:Int], @fset12 [output:Int], @fset13 [output:Int], @fset14 [output:Int], @fset15 [output:Int], @fcustom1AccType [output:Int], @fcustom2AccType [output:Int], @fcustom3AccType [output:Int], @fcustom4AccType [output:Int], @fcustom5AccType [output:Int], @fcustom6AccType [output:Int], @fcustom7AccType [output:Int], @fcustom8AccType [output:Int], @fcustom9AccType [output:Int], @fcustom10AccType [output:Int], @fcustom1AccGrp [output:Int], @fcustom2AccGrp [output:Int], @fcustom3AccGrp [output:Int], @fcustom4AccGrp [output:Int], @fcustom5AccGrp [output:Int], @fcustom6AccGrp [output:Int], @fcustom7AccGrp [output:Int], @fcustom8AccGrp [output:Int], @fcustom9AccGrp [output:Int], @fcustom10AccGrp [output:Int], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)] |
| 1563 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### IProductmasternames.cs (3)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 158 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |
| 233 | `CheckDuplicatebarcode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 273 | `CheckDuplicatebarcode1` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |

### IRateMaster.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 142 | `InsertRateMaster` | `InsertRateMaster` | ExecuteNonQuery | @fmasid, @fprodid, @fpricebookid, @faccountid, @faccounttype, @fcostcenterid, @fdate, @frate, @frate1, @frate2, @frate3, @frate4, @frate5, @frate6, @frate7, @frate8, @fsalestax, @fpurchasetax, @fmasterid [output:Int], (return) [return] |

### Iremainder.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 244 | `insert` | `InsertRemainder` | ExecuteScalar | @fmasid, @fname, @fdescription, @fremainderdate, @fperiodicremainderdate, @fflags, @fperiodicdays, @fperiodicbefore, @flastdate, @fmasterid [output:Int], (return) [return] |
| 321 | `update` | `UpdateRemainder` | ExecuteScalar | @fmasterid, @fname, @fdescription, @fremainderdate, @fperiodicremainderdate, @fflags, @fperiodicdays, @fperiodicbefore, @flastdate, @Status [output:Int], (return) [return] |
| 435 | `Getloadata` | `GetRemainder` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fdescription [output:VarChar(-1)], @fremainderdate [output:Date], @fperiodicremainderdate [output:Date], @fflags [output:Int], @fperiodicdays [output:Int], @fperiodicbefore [output:Int], @flastdate [output:Int], @fmasterid [output:Int] |
| 621 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)], @fflags [output:Int] |
| 668 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @flg, @fmid, @Status [output:Char(1)] |

### Ireportsetting.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 230 | `Insertfl_reportsetting` | `Insertfl_reportsetting` | ExecuteNonQuery | @id, @name, @query1, @query2, @query3, @type, @indexs, @dataid [output:Int], (return) [return] |
| 292 | `Insertfl_reportsetting` | `Updatefl_reportsetting` | ExecuteNonQuery | @id, @query, @type, @indexs, @status [output:Int] |

### Ireportsetting_report.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 4043 | `Insertreport3000` | `Insertreport3000` | ExecuteNonQuery | @freportid, @freportcolumn, @fnametext, @fcolumntype, @fflg, @dataid [output:Int], (return) [return] |
| 4102 | `Updatefl_report3000` | `Updatefl_report3000` | ExecuteNonQuery | @freportid, @freportcolumn, @fnametext, @fcolumntype, @fflg, @status [output:Int] |
| 4138 | `Insertfl_reportvchcolumn` | `Insertfl_reportvchcolumn` | ExecuteNonQuery | @freportid, @freportcolumn, @faggregate, @fconvertion, @fquery, @fdecimal, @fwidth, @findex, @ftotal, @fvisible, @falies, @fflg, @dataid [output:Int], (return) [return] |
| 4204 | `Updatefl_reportvchcolumn` | `Updatefl_reportvchcolumn` | ExecuteNonQuery | @freportid, @freportcolumn, @faggregate, @fconvertion, @fquery, @fdecimal, @fwidth, @findex, @ftotal, @fvisible, @falies, @fflg, @status [output:Int] |

### Ireportvchcolumn.cs (6)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 4067 | `Insertreport3000` | `Insertreport3000` | ExecuteNonQuery | @freportid, @freportcolumn, @fnametext, @fcolumntype, @fflg, @dataid [output:Int], (return) [return] |
| 4126 | `Updatefl_report3000` | `Updatefl_report3000` | ExecuteNonQuery | @freportid, @freportcolumn, @fnametext, @fcolumntype, @fflg, @status [output:Int] |
| 4160 | `Updatefl_reportconditionsetting` | `Updatefl_reportconditionsetting` | ExecuteNonQuery | @fflg, @fwhere, @fgroupby, @forderby, @typewise, @status [output:Int] |
| 4198 | `Insertfl_reportconditionsetting` | `Insertfl_reportconditionsetting` | ExecuteNonQuery | @fid, @fflg, @fwhere, @fgroupby, @forderby, @typewise, @dataid [output:Int], (return) [return] |
| 4259 | `Insertfl_reportvchcolumn` | `Insertfl_reportvchcolumn` | ExecuteNonQuery | @freportid, @freportcolumn, @faggregate, @fconvertion, @fquery, @fdecimal, @fwidth, @findex, @ftotal, @fvisible, @falies, @fflg, @fcolquery, @fcol1, @fcol2, @dataid [output:Int], (return) [return] |
| 4329 | `Updatefl_reportvchcolumn` | `Updatefl_reportvchcolumn` | ExecuteNonQuery | @freportid, @freportcolumn, @faggregate, @fconvertion, @fquery, @fdecimal, @fwidth, @findex, @ftotal, @fvisible, @falies, @fflg, @fcolquery, @fcol1, @fcol2, @status [output:Int] |

### Irole.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 57 | `Insertfl_role` | `Insertfl_role` | ExecuteNonQuery | @froleid, @frolename, @Rights, @restricts, @dataid [output:Int], (return) [return] |
| 167 | `Updatefl_role` | `Updatefl_role` | ExecuteNonQuery | @froleid, @frolename, @Rights, @restricts, @status [output:Int] |

### Isales_man.cs (5)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 91 | `insertsales` | `insertsales` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountercode, @fmobile, @fextn, @falterphone, @fmail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @fmasterid [output:Int], (return) [return] |
| 153 | `updatesales` | `updatesales` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountercode, @fmobile, @fextn, @falterphone, @fmail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @status [output:Int] |
| 200 | `Getsales` | `Getsales` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fprintname [output:VarChar(50)], @fcountercode [output:VarChar(50)], @fmobile [output:VarChar(50)], @fextn [output:VarChar(50)], @falterphone [output:VarChar(50)], @fmail [output:VarChar(50)], @faddress [output:VarChar(50)], @farea [output:Int], @fpincode [output:VarChar(50)], @fcity [output:Int], @fstate [output:Int], @fcountry [output:Int] |
| 424 | `CheckDuplicateCode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 458 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |

### ISalesInvoice.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 34 | `?` | `GetSalesInvoiceTransactionSettings` | ExecuteNonQuery | @fvouindex, @fTitle [output:VarChar(100)], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom11dtype [output:VarChar(100)], @fcustom12dtype [output:VarChar(100)], @fcustom13dtype [output:VarChar(100)], @fcustom14dtype [output:VarChar(100)], @fcustom15dtype [output:VarChar(100)], @fcustom16dtype [output:VarChar(100)], @fcustom17dtype [output:VarChar(100)], @fcustom18dtype [output:VarChar(100)], @fcustom19dtype [output:VarChar(100)], @fcustom20dtype [output:VarChar(100)], @fcustom21dtype [output:VarChar(100)], @fcustom22dtype [output:VarChar(100)], @fcustom23dtype [output:VarChar(100)], @fcustom24dtype [output:VarChar(100)], @fcustom25dtype [output:VarChar(100)], @fcustom26dtype [output:VarChar(100)], @fcustom27dtype [output:VarChar(100)], @fcustom28dtype [output:VarChar(100)], @fcustom29dtype [output:VarChar(100)], @fcustom30dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom11View [output:VarChar(100)], @fcustom12View [output:VarChar(100)], @fcustom13View [output:VarChar(100)], @fcustom14View [output:VarChar(100)], @fcustom15View [output:VarChar(100)], @fcustom16View [output:VarChar(100)], @fcustom17View [output:VarChar(100)], @fcustom18View [output:VarChar(100)], @fcustom19View [output:VarChar(100)], @fcustom20View [output:VarChar(100)], @fcustom21View [output:VarChar(100)], @fcustom22View [output:VarChar(100)], @fcustom23View [output:VarChar(100)], @fcustom24View [output:VarChar(100)], @fcustom25View [output:VarChar(100)], @fcustom26View [output:VarChar(100)], @fcustom27View [output:VarChar(100)], @fcustom28View [output:VarChar(100)], @fcustom29View [output:VarChar(100)], @fcustom30View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom11Text [output:VarChar(100)], @fcustom12Text [output:VarChar(100)], @fcustom13Text [output:VarChar(100)], @fcustom14Text [output:VarChar(100)], @fcustom15Text [output:VarChar(100)], @fcustom16Text [output:VarChar(100)], @fcustom17Text [output:VarChar(100)], @fcustom18Text [output:VarChar(100)], @fcustom19Text [output:VarChar(100)], @fcustom20Text [output:VarChar(100)], @fcustom21Text [output:VarChar(100)], @fcustom22Text [output:VarChar(100)], @fcustom23Text [output:VarChar(100)], @fcustom24Text [output:VarChar(100)], @fcustom25Text [output:VarChar(100)], @fcustom26Text [output:VarChar(100)], @fcustom27Text [output:VarChar(100)], @fcustom28Text [output:VarChar(100)], @fcustom29Text [output:VarChar(100)], @fcustom30Text [output:VarChar(100)], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)], @fdebitAccdef [output:Int], @fdebitAccview [output:Int], @fcreditAccdef [output:Int], @fcreditAccview [output:Int], @fcostcenterdef [output:Int], @fcostcenterview [output:Int], @fwarehousedef [output:Int], @fwarehouseview [output:Int], @fpaymenttermsdef [output:Int], @fpaymenttermsview [output:Int], @fcurrencydef [output:Int], @fcurrencyview [output:Int], @fplaceofsupplydef [output:Int], @fplaceofsupplyview [output:Int], @fshiptodef [output:Int], @fshiptoview [output:Int], @fcustomerorderno [output:Int], @forderdate [output:Int], @fupdatestockdef [output:Int], @fupdatestockview [output:Int], @fmakereceiptdef [output:Int], @fmakereceiptview [output:Int], @finvoicedate [output:Int], @finvoiceno [output:Int], @fupdatefinance [output:Int], @fupdateinventory [output:Int], @flinewiseAcc [output:Int], @fcostcenterplace [output:Int], @fwarehouseplace [output:Int], @fcustom1DBname [output:VarChar(100)], @fcustom2DBname [output:VarChar(100)], @fcustom3DBname [output:VarChar(100)], @fcustom4DBname [output:VarChar(100)], @fcustom5DBname [output:VarChar(100)], @fcustom6DBname [output:VarChar(100)], @fcustom7DBname [output:VarChar(100)], @fcustom8DBname [output:VarChar(100)], @fcustom9DBname [output:VarChar(100)], @fcustom10DBname [output:VarChar(100)], @fcustom11DBname [output:VarChar(100)], @fcustom12DBname [output:VarChar(100)], @fcustom13DBname [output:VarChar(100)], @fcustom14DBname [output:VarChar(100)], @fcustom15DBname [output:VarChar(100)], @fcustom16DBname [output:VarChar(100)], @fcustom1DBview [output:VarChar(100)], @fcustom2DBview [output:VarChar(100)], @fcustom3DBview [output:VarChar(100)], @fcustom4DBview [output:VarChar(100)], @fcustom5DBview [output:VarChar(100)], @fcustom6DBview [output:VarChar(100)], @fcustom7DBview [output:VarChar(100)], @fcustom8DBview [output:VarChar(100)], @fcustom9DBview [output:VarChar(100)], @fcustom10DBview [output:VarChar(100)], @fcustom11DBview [output:VarChar(100)], @fcustom12DBview [output:VarChar(100)], @fcustom13DBview [output:VarChar(100)], @fcustom14DBview [output:VarChar(100)], @fcustom15DBview [output:VarChar(100)], @fcustom16DBview [output:VarChar(100)], @fcustom1DBText [output:VarChar(100)], @fcustom2DBText [output:VarChar(100)], @fcustom3DBText [output:VarChar(100)], @fcustom4DBText [output:VarChar(100)], @fcustom5DBText [output:VarChar(100)], @fcustom6DBText [output:VarChar(100)], @fcustom7DBText [output:VarChar(100)], @fcustom8DBText [output:VarChar(100)], @fcustom9DBText [output:VarChar(100)], @fcustom10DBText [output:VarChar(100)], @fcustom11DBText [output:VarChar(100)], @fcustom12DBText [output:VarChar(100)], @fcustom13DBText [output:VarChar(100)], @fcustom14DBText [output:VarChar(100)], @fcustom15DBText [output:VarChar(100)], @fcustom16DBText [output:VarChar(100)], @fcustom1Index [output:Int], @fcustom2Index [output:Int], @fcustom3Index [output:Int], @fcustom4Index [output:Int], @fcustom5Index [output:Int], @fcustom6Index [output:Int], @fcustom7Index [output:Int], @fcustom8Index [output:Int], @fcustom9Index [output:Int], @fcustom10Index [output:Int], @fcustom11Index [output:Int], @fcustom12Index [output:Int], @fcustom13Index [output:Int], @fcustom14Index [output:Int], @fcustom15Index [output:Int], @fcustom16Index [output:Int], @froundoffauto [output:Int] |
| 1059 | `GetFooterSettings` | `GetFooterTransactionSettings` | ExecuteNonQuery | @fvouindex, @finput1dtype [output:VarChar(100)], @finput2dtype [output:VarChar(100)], @finput3dtype [output:VarChar(100)], @finput4dtype [output:VarChar(100)], @finput5dtype [output:VarChar(100)], @finput6dtype [output:VarChar(100)], @finput7dtype [output:VarChar(100)], @finput8dtype [output:VarChar(100)], @finput9dtype [output:VarChar(100)], @finput10dtype [output:VarChar(100)], @finput11dtype [output:VarChar(100)], @finput12dtype [output:VarChar(100)], @finput13dtype [output:VarChar(100)], @finput14dtype [output:VarChar(100)], @finput15dtype [output:VarChar(100)], @finput1dbname [output:VarChar(100)], @finput2dbname [output:VarChar(100)], @finput3dbname [output:VarChar(100)], @finput4dbname [output:VarChar(100)], @finput5dbname [output:VarChar(100)], @finput6dbname [output:VarChar(100)], @finput7dbname [output:VarChar(100)], @finput8dbname [output:VarChar(100)], @finput9dbname [output:VarChar(100)], @finput10dbname [output:VarChar(100)], @finput11dbname [output:VarChar(100)], @finput12dbname [output:VarChar(100)], @finput13dbname [output:VarChar(100)], @finput14dbname [output:VarChar(100)], @finput15dbname [output:VarChar(100)], @finput1View [output:VarChar(100)], @finput2View [output:VarChar(100)], @finput3View [output:VarChar(100)], @finput4View [output:VarChar(100)], @finput5View [output:VarChar(100)], @finput6View [output:VarChar(100)], @finput7View [output:VarChar(100)], @finput8View [output:VarChar(100)], @finput9View [output:VarChar(100)], @finput10View [output:VarChar(100)], @finput11View [output:VarChar(100)], @finput12View [output:VarChar(100)], @finput13View [output:VarChar(100)], @finput14View [output:VarChar(100)], @finput15View [output:VarChar(100)], @finput1Text [output:VarChar(100)], @finput2Text [output:VarChar(100)], @finput3Text [output:VarChar(100)], @finput4Text [output:VarChar(100)], @finput5Text [output:VarChar(100)], @finput6Text [output:VarChar(100)], @finput7Text [output:VarChar(100)], @finput8Text [output:VarChar(100)], @finput9Text [output:VarChar(100)], @finput10Text [output:VarChar(100)], @finput11Text [output:VarChar(100)], @finput12Text [output:VarChar(100)], @finput13Text [output:VarChar(100)], @finput14Text [output:VarChar(100)], @finput15Text [output:VarChar(100)], @faccountposting1 [output:VarChar(100)], @faccountposting2 [output:VarChar(100)], @faccountposting3 [output:VarChar(100)], @faccountposting4 [output:VarChar(100)], @faccountposting5 [output:VarChar(100)], @faccountposting6 [output:VarChar(100)], @faccountposting7 [output:VarChar(100)], @faccountposting8 [output:VarChar(100)], @faccountposting9 [output:VarChar(100)], @faccountposting10 [output:VarChar(100)], @faccountposting11 [output:VarChar(100)], @faccountposting12 [output:VarChar(100)], @faccountposting13 [output:VarChar(100)], @faccountposting14 [output:VarChar(100)], @faccountposting15 [output:VarChar(100)], @faddtonet1 [output:VarChar(100)], @faddtonet2 [output:VarChar(100)], @faddtonet3 [output:VarChar(100)], @faddtonet4 [output:VarChar(100)], @faddtonet5 [output:VarChar(100)], @faddtonet6 [output:VarChar(100)], @faddtonet7 [output:VarChar(100)], @faddtonet8 [output:VarChar(100)], @faddtonet9 [output:VarChar(100)], @faddtonet10 [output:VarChar(100)], @faddtonet11 [output:VarChar(100)], @faddtonet12 [output:VarChar(100)], @faddtonet13 [output:VarChar(100)], @faddtonet14 [output:VarChar(100)], @faddtonet15 [output:VarChar(100)], @froff1 [output:VarChar(100)], @froff2 [output:VarChar(100)], @froff3 [output:VarChar(100)], @froff4 [output:VarChar(100)], @froff5 [output:VarChar(100)], @froff6 [output:VarChar(100)], @froff7 [output:VarChar(100)], @froff8 [output:VarChar(100)], @froff9 [output:VarChar(100)], @froff10 [output:VarChar(100)], @froff11 [output:VarChar(100)], @froff12 [output:VarChar(100)], @froff13 [output:VarChar(100)], @froff14 [output:VarChar(100)], @froff15 [output:VarChar(100)], @fpreload1 [output:VarChar(100)], @fpreload2 [output:VarChar(100)], @fpreload3 [output:VarChar(100)], @fpreload4 [output:VarChar(100)], @fpreload5 [output:VarChar(100)], @fpreload6 [output:VarChar(100)], @fpreload7 [output:VarChar(100)], @fpreload8 [output:VarChar(100)], @fpreload9 [output:VarChar(100)], @fpreload10 [output:VarChar(100)], @fpreload11 [output:VarChar(100)], @fpreload12 [output:VarChar(100)], @fpreload13 [output:VarChar(100)], @fpreload14 [output:VarChar(100)], @fpreload15 [output:VarChar(100)], @fformula1 [output:VarChar(100)], @fformula2 [output:VarChar(100)], @fformula3 [output:VarChar(100)], @fformula4 [output:VarChar(100)], @fformula5 [output:VarChar(100)], @fformula6 [output:VarChar(100)], @fformula7 [output:VarChar(100)], @fformula8 [output:VarChar(100)], @fformula9 [output:VarChar(100)], @fformula10 [output:VarChar(100)], @fformula11 [output:VarChar(100)], @fformula12 [output:VarChar(100)], @fformula13 [output:VarChar(100)], @fformula14 [output:VarChar(100)], @fformula15 [output:VarChar(100)], @fformulatype1 [output:VarChar(100)], @fformulatype2 [output:VarChar(100)], @fformulatype3 [output:VarChar(100)], @fformulatype4 [output:VarChar(100)], @fformulatype5 [output:VarChar(100)], @fformulatype6 [output:VarChar(100)], @fformulatype7 [output:VarChar(100)], @fformulatype8 [output:VarChar(100)], @fformulatype9 [output:VarChar(100)], @fformulatype10 [output:VarChar(100)], @fformulatype11 [output:VarChar(100)], @fformulatype12 [output:VarChar(100)], @fformulatype13 [output:VarChar(100)], @fformulatype14 [output:VarChar(100)], @fformulatype15 [output:VarChar(100)] |

### ISalesInvoiceTransactionSettings.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 85 | `GetDefaultandView` | `GetDefaultandViewSITSFields` | ExecuteNonQuery | @fvouindex, @fdebitAccdef [output:Int], @fdebitAccview [output:Int], @fcreditAccdef [output:Int], @fcreditAccview [output:Int], @fcostcenterdef [output:Int], @fcostcenterview [output:Int], @fwarehousedef [output:Int], @fwarehouseview [output:Int], @fpaymenttermsdef [output:Int], @fpaymenttermsview [output:Int], @fcurrencydef [output:Int], @fcurrencyview [output:Int], @fplaceofsupplydef [output:Int], @fplaceofsupplyview [output:Int], @fshiptodef [output:Int], @fshiptoview [output:Int], @fcustomerorderno [output:Int], @forderdate [output:Int], @fupdatestockdef [output:Int], @fupdatestockview [output:Int], @fmakereceiptdef [output:Int], @fmakereceiptview [output:Int], @finvoicedate [output:Int], @finvoiceno [output:Int], @fupdatefinance [output:Int], @froundoffauto [output:Int], @froundoffaccpost [output:Int], @fstockvalue [output:VarChar(5000)] |

### ISalesPriceBook.cs (3)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 49 | `InsertSalesPriceBookMaster` | `InsertSalesPriceBook` | ExecuteNonQuery | @fmasid, @fpricebookid, @fproductid, @fdate, @fcustomer, @fwarehouse, @fcostcenter, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @fmasterid [output:Int], (return) [return] |
| 230 | `GetSalesPriceBookMasterFields` | `GetSalesPriceBookFields` | ExecuteNonQuery | @fpricebookid, @fproductid, @fcustomer [output:Int], @fwarehouse [output:Int], @fcostcenter [output:Int], @fsellingrate1 [output:Float], @fsellingrate2 [output:Float], @fsellingrate3 [output:Float], @fsellingrate4 [output:Float], @fsellingrate5 [output:Float] |
| 328 | `UpdateSalesPriceBookMaster` | `UpdateSalesPriceBook` | ExecuteNonQuery | @fpricebookid, @fproductid, @fdate, @fcustomer, @fwarehouse, @fcostcenter, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @flasteditdt, @flastedittime, @fuserc, @status [output:Int] |

### ISaveFinancialYear.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 65 | `SaveFinancialYear` | `InsertFinancialyear` | ExecuteScalar | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fstdate, @fenddt, @fopenended, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 120 | `UpdateFinancialYear` | `UpdateFinacialyear` | ExecuteScalar | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fstdate, @fenddt, @fopenended, @fuser, @fstatus, @flasteditdt, @flastedittime, @Status [output:Int], (return) [return] |
| 166 | `CheckDuplicate` | `FinacialyearExists` | ExecuteNonQuery | @financialyear, @fmid, @Status [output:Char(1)] |
| 196 | `CheckDuplicateCode` | `FinacialyearExistsCode` | ExecuteNonQuery | @financialyear, @fmid, @Status [output:Char(1)] |

### Iserialnotrack.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 86 | `InsertAccount` | `Insertfl_snotracking` | ExecuteNonQuery | @fserialid, @fproductid, @fserialno, @faliasno, @fvoucherno, @fvoucherdate, @fvoucherinfo, @fwarid, @fcostid, @fquantity, @fstype, @foth1, @foth2, @foth3, @foth4, @foth5, @fvindex, @dataid [output:Int], (return) [return] |
| 888 | `CheckSNOTracking` | *(dynamic)* | ExecuteNonQuery | @fmid, @Status [output:Char(1)] |

### IShiptoMaster.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 160 | `GetAccountFields` | `GetShiptoMasterFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fprintname [output:VarChar(2000)], @fcountrycode [output:VarChar(100)], @fmobile [output:VarChar(100)], @fextn [output:VarChar(100)], @falterphone [output:VarChar(100)], @femail [output:VarChar(500)], @fdob [output:Date], @fannivarsary [output:Date], @faddress [output:VarChar(2000)], @farea [output:Int], @fpincode [output:VarChar(50)], @fcity [output:Int], @fstate [output:Int], @fcountry [output:Int], @fgstin [output:VarChar(50)], @fpan [output:VarChar(50)], @ftypeoftexpayer [output:Int], @fbusinesstype [output:Int], @fshipto [output:Int], @freffername [output:VarChar(50)], @freffernamemobileno [output:VarChar(50)], @fcustomersource [output:Int], @fcreditdays [output:Float], @fcreditlimit [output:Float], @ftamilname [output:VarChar(100)], @fAccounType [output:Int], @fGtype [output:Int], @fIsGrp [output:Int], @fPayTerms [output:Int], @fcostcenter [output:Int], @fdefaultacc [output:Int], @fcustid [output:Int], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:VarChar(50)], @fcreationtime [output:VarChar(50)], @flasteditdt [output:VarChar(50)], @flastedittime [output:VarChar(50)], @fuserc [output:Int] |
| 492 | `GetSettings` | `GetShiptoSettings` | ExecuteNonQuery | @fTitle [output:VarChar(100)], @fCodeView [output:VarChar(100)], @fgrpidView [output:VarChar(100)], @fprintnameView [output:VarChar(100)], @fmobileView [output:VarChar(100)], @falterphoneView [output:VarChar(100)], @femailView [output:VarChar(100)], @faddressView [output:VarChar(100)], @fareaView [output:VarChar(100)], @fpincodeView [output:VarChar(100)], @fcityView [output:VarChar(100)], @fstateView [output:VarChar(100)], @fcountryView [output:VarChar(100)], @fGSTINView [output:VarChar(100)], @fpanView [output:VarChar(100)], @ftypeoftexpayerView [output:VarChar(100)], @fbusinesstypeView [output:VarChar(100)], @fcreditdaysView [output:VarChar(100)], @fcreditlimitView [output:VarChar(100)], @fAccounTypeView [output:VarChar(100)], @fPaymentTermsView [output:VarChar(100)], @fCostcenterView [output:VarChar(100)], @ftamilnameView [output:VarChar(100)], @fstatusView [output:VarChar(100)], @fcustomer [output:Int], @fcustomerCodeAuto [output:Int], @fcustomerCodePrefix [output:VarChar(100)], @fcustomerCodeAutoNo [output:VarChar(100)], @listviewhght [output:Int], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom1Selection [output:VarChar(100)], @fcustom2Selection [output:VarChar(100)], @fcustom3Selection [output:VarChar(100)], @fcustom4Selection [output:VarChar(100)], @fcustom5Selection [output:VarChar(100)], @fcustom6Selection [output:VarChar(100)], @fcustom7Selection [output:VarChar(100)], @fcustom8Selection [output:VarChar(100)], @fcustom9Selection [output:VarChar(100)], @fcustom10Selection [output:VarChar(100)], @DontrefreshDescAccMaster [output:Int], @fset1 [output:Int], @fset2 [output:Int], @fset3 [output:Int], @fset4 [output:Int], @fset5 [output:Int], @fset6 [output:Int], @fset7 [output:Int], @fset8 [output:Int], @fset9 [output:Int], @fset10 [output:Int], @fset11 [output:Int], @fset12 [output:Int], @fset13 [output:Int], @fset14 [output:Int], @fset15 [output:Int], @fcustom1AccType [output:Int], @fcustom2AccType [output:Int], @fcustom3AccType [output:Int], @fcustom4AccType [output:Int], @fcustom5AccType [output:Int], @fcustom6AccType [output:Int], @fcustom7AccType [output:Int], @fcustom8AccType [output:Int], @fcustom9AccType [output:Int], @fcustom10AccType [output:Int], @fcustom1AccGrp [output:Int], @fcustom2AccGrp [output:Int], @fcustom3AccGrp [output:Int], @fcustom4AccGrp [output:Int], @fcustom5AccGrp [output:Int], @fcustom6AccGrp [output:Int], @fcustom7AccGrp [output:Int], @fcustom8AccGrp [output:Int], @fcustom9AccGrp [output:Int], @fcustom10AccGrp [output:Int], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)] |
| 1069 | `UpdateCustomerMaster` | `UpdateShiptoMasterdetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @fgstin, @fpan, @ftaxpayertype, @fbusinesstype, @fshipto, @freffername, @freffermobileno, @fcustsource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustid, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 1199 | `InsertAccount` | `InsertShiptomaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @farea, @fpincode, @fcity, @fstate, @fcountry, @fGSTIN, @fpan, @ftypeoftexpayer, @fbusinesstype, @fshipto, @freffername, @freffernamemobileno, @fcustomersource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustid, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @custflg, @headflg, @attflag, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fmasterid [output:Int], (return) [return] |

### Isupplychainsetting.cs (2)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 57 | `InsertSupplychainsetting` | `InsertSupplychainsetting` | ExecuteNonQuery | @fmasid, @fcustomeronly, @fcostcenteronly, @fwarehouseonly, @fdocumenteenable, @flinkval, @ftolerance, @fmandatory, @flinkex, @fenable, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fproductonly, @fmasterid [output:Int], (return) [return] |
| 293 | `UpdateSupplychainsetting` | `UpdateSupplychainsetting` | ExecuteNonQuery | @fmasterid, @fcustomeronly, @fcostcenteronly, @fwarehouseonly, @fdocumenteenable, @flinkval, @ftolerance, @fmandatory, @flinkex, @fenable, @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, @fcol9, @fcol10, @fproductonly, @status [output:Int] |

### IUser.cs (21)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 154 | `Insert` | `InsertUser` | ExecuteNonQuery | @fmasid, @fname, @empid, @password, @confirmpassword, @email, @emailpassword, @fcountrycode, @mobile, @fextn, @phone, @blockuser, @fcostcenter, @photo, @signature, @roleid, @fwarehouse, @fmasterid [output:Int], (return) [return] |
| 229 | `GetUserFields` | `GetUserMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(70)], @empid [output:Int], @password [output:VarChar(70)], @confirmpassword [output:VarChar(70)], @email [output:VarChar(150)], @emailpassword [output:VarChar(70)], @fcountrycode [output:VarChar(50)], @mobile [output:VarChar(70)], @fextn [output:VarChar(50)], @phone [output:VarChar(70)], @blockuser [output:Int], @fcostcenter [output:Int], @roleid [output:Int], @fwarehouse [output:Int] |
| 468 | `Update` | `UpdateUser` | ExecuteNonQuery | @fmasterid, @fname, @empid, @password, @confirmpassword, @email, @emailpassword, @fcountrycode, @mobile, @fextn, @phone, @blockuser, @fcostcenter, @photo, @signature, @roleid, @fwarehouse, @status [output:Int] |
| 612 | `GetAccountDecimal` | `GetAccDecimal` | ExecuteNonQuery | @currid, @currdec [output:Int] |
| 1674 | `InsertCityMaster` | `InsertCity` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fstate, @fcountry, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 1768 | `GetCityFields` | `GetCityMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fstate [output:Int], @fcountry [output:Int], @fstatus [output:Int] |
| 1845 | `UpdateCityMaster` | `UpdateCity` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fstate, @fcountry, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 1918 | `InsertPaymentTermsMaster` | `InsertPaymentTerms` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fcreditdays, @fdiscount, @ftermtype, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 2012 | `GetPaymentTermsFields` | `GetPaymentTermsMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fcreditdays [output:Int], @fstatus [output:Int] |
| 2085 | `UpdatePaymentTermsMaster` | `UpdatePaymentTerms` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fcreditdays, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 2160 | `CheckDuplicateCode` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 2194 | `CheckDuplicate` | *(dynamic)* | ExecuteNonQuery | @master, @fmid, @Status [output:Char(1)] |
| 2280 | `InsertTaxMaster` | `InsertTaxMaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @ftamilname, @ftaxtype, @fCGST, @fSGST, @fIGST, @fCESS, @ftax1, @ftax2, @ftax3, @ftax4, @ftax5, @ftax6, @ftax7, @ftax8, @ftax9, @ftax10, @ftaxvoucher, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 2383 | `GetTaxMasterFields` | `GetTaxMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fprintname [output:VarChar(2000)], @ftamilname [output:VarChar(100)], @ftaxtype [output:Int], @fCGST [output:Float], @fSGST [output:Float], @fIGST [output:Float], @fCESS [output:Float], @ftax1 [output:Float], @ftax2 [output:Float], @ftax3 [output:Float], @ftax4 [output:Float], @ftax5 [output:Float], @ftax6 [output:Float], @ftax7 [output:Float], @ftax8 [output:Float], @ftax9 [output:Float], @ftax10 [output:Float], @ftaxvoucher [output:Int], @fstatus [output:Int] |
| 2672 | `UpdateTaxMaster` | `UpdateTaxMaster` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @ftamilname, @ftaxtype, @fCGST, @fSGST, @fIGST, @fCESS, @ftax1, @ftax2, @ftax3, @ftax4, @ftax5, @ftax6, @ftax7, @ftax8, @ftax9, @ftax10, @ftaxvoucher, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 2761 | `InsertUnitsMaster` | `InsertUnitsMaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fdecimalpoints, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fmasterid [output:Int], (return) [return] |
| 2847 | `GetUnitsMasterFields` | `GetUnitsMasterFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fdecimalpoints [output:Float], @fstatus [output:Int] |
| 2917 | `UpdateUnitsMaster` | `UpdateUnitsMaster` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fdecimalpoints, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |
| 2991 | `InsertProductPriceBookMaster` | `InsertProductPriceBook` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @fmasterid [output:Int], (return) [return] |
| 3084 | `GetProductPriceBookMasterFields` | `GetProductPriceBookFields` | ExecuteNonQuery | @fmasid, @fname [output:VarChar(100)], @fcode [output:VarChar(50)], @fprintname [output:VarChar(2000)], @fsellingrate1 [output:Float], @fsellingrate2 [output:Float], @fsellingrate3 [output:Float], @fsellingrate4 [output:Float], @fsellingrate5 [output:Float], @fstatus [output:Int] |
| 3184 | `UpdateProductPriceBookMaster` | `UpdateProductPriceBook` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fsellingrate1, @fsellingrate2, @fsellingrate3, @fsellingrate4, @fsellingrate5, @fIsGrp, @fuser, @fstatus, @flasteditdt, @flastedittime, @fuserc, @status [output:Int] |

### Ivendorbillwiseageing.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 119 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### Ivendorbilwiseageingsummary.cs (1)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 121 | `AccountSearch` | *(dynamic)* | ExecuteNonQuery | @status [output:Int] |

### IWarehouseMaster.cs (4)

| Line | Method | SP | Exec | Parameters |
|---|---|---|---|---|
| 45 | `InsertWarehouse` | `InsertWarehousemaster` | ExecuteNonQuery | @fmasid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @fprinter, @farea, @fpincode, @fcity, @fstate, @fcountry, @fGSTIN, @fpan, @ftypeoftexpayer, @fbusinesstype, @fshipto, @freffername, @freffernamemobileno, @fcustomersource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fuser, @fstatus, @fcreationdt, @fcreationtime, @flasteditdt, @flastedittime, @fuserc, @custflg, @headflg, @attflag, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fmasterid [output:Int], (return) [return] |
| 173 | `GetWarehouseFields` | `GetWarehouseMasterFields` | ExecuteNonQuery | @fmasid, @fseqid [output:Int], @fname [output:VarChar(100)], @fcode [output:VarChar(100)], @fgrpid [output:Int], @fprintname [output:VarChar(2000)], @fcountrycode [output:VarChar(100)], @fmobile [output:VarChar(100)], @fextn [output:VarChar(100)], @falterphone [output:VarChar(100)], @femail [output:VarChar(500)], @fdob [output:Date], @fannivarsary [output:Date], @faddress [output:VarChar(2000)], @fprinter [output:Int], @farea [output:Int], @fpincode [output:VarChar(50)], @fcity [output:Int], @fstate [output:Int], @fcountry [output:Int], @fgstin [output:VarChar(50)], @fpan [output:VarChar(50)], @ftypeoftexpayer [output:Int], @fbusinesstype [output:Int], @fshipto [output:Int], @freffername [output:VarChar(50)], @freffernamemobileno [output:VarChar(50)], @fcustomersource [output:Int], @fcreditdays [output:Float], @fcreditlimit [output:Float], @ftamilname [output:VarChar(100)], @fAccounType [output:Int], @fGtype [output:Int], @fIsGrp [output:Int], @fPayTerms [output:Int], @fcostcenter [output:Int], @fdefaultacc [output:Int], @fuser [output:Int], @fstatus [output:Int], @fcreationdt [output:VarChar(50)], @fcreationtime [output:VarChar(50)], @flasteditdt [output:VarChar(50)], @flastedittime [output:VarChar(50)], @fuserc [output:Int] |
| 444 | `GetSettings` | `GetWarehouseSettings` | ExecuteNonQuery | @fTitle [output:VarChar(100)], @fCodeView [output:VarChar(100)], @fgrpidView [output:VarChar(100)], @fprintnameView [output:VarChar(100)], @fmobileView [output:VarChar(100)], @falterphoneView [output:VarChar(100)], @femailView [output:VarChar(100)], @faddressView [output:VarChar(100)], @fareaView [output:VarChar(100)], @fpincodeView [output:VarChar(100)], @fcityView [output:VarChar(100)], @fstateView [output:VarChar(100)], @fcountryView [output:VarChar(100)], @fGSTINView [output:VarChar(100)], @fpanView [output:VarChar(100)], @ftypeoftexpayerView [output:VarChar(100)], @fbusinesstypeView [output:VarChar(100)], @fcreditdaysView [output:VarChar(100)], @fcreditlimitView [output:VarChar(100)], @fAccounTypeView [output:VarChar(100)], @fPaymentTermsView [output:VarChar(100)], @fCostcenterView [output:VarChar(100)], @ftamilnameView [output:VarChar(100)], @fstatusView [output:VarChar(100)], @fcustomer [output:Int], @fcustomerCodeAuto [output:Int], @fcustomerCodePrefix [output:VarChar(100)], @fcustomerCodeAutoNo [output:VarChar(100)], @listviewhght [output:Int], @fcustom1dtype [output:VarChar(100)], @fcustom2dtype [output:VarChar(100)], @fcustom3dtype [output:VarChar(100)], @fcustom4dtype [output:VarChar(100)], @fcustom5dtype [output:VarChar(100)], @fcustom6dtype [output:VarChar(100)], @fcustom7dtype [output:VarChar(100)], @fcustom8dtype [output:VarChar(100)], @fcustom9dtype [output:VarChar(100)], @fcustom10dtype [output:VarChar(100)], @fcustom1View [output:VarChar(100)], @fcustom2View [output:VarChar(100)], @fcustom3View [output:VarChar(100)], @fcustom4View [output:VarChar(100)], @fcustom5View [output:VarChar(100)], @fcustom6View [output:VarChar(100)], @fcustom7View [output:VarChar(100)], @fcustom8View [output:VarChar(100)], @fcustom9View [output:VarChar(100)], @fcustom10View [output:VarChar(100)], @fcustom1Text [output:VarChar(100)], @fcustom2Text [output:VarChar(100)], @fcustom3Text [output:VarChar(100)], @fcustom4Text [output:VarChar(100)], @fcustom5Text [output:VarChar(100)], @fcustom6Text [output:VarChar(100)], @fcustom7Text [output:VarChar(100)], @fcustom8Text [output:VarChar(100)], @fcustom9Text [output:VarChar(100)], @fcustom10Text [output:VarChar(100)], @fcustom1Selection [output:VarChar(100)], @fcustom2Selection [output:VarChar(100)], @fcustom3Selection [output:VarChar(100)], @fcustom4Selection [output:VarChar(100)], @fcustom5Selection [output:VarChar(100)], @fcustom6Selection [output:VarChar(100)], @fcustom7Selection [output:VarChar(100)], @fcustom8Selection [output:VarChar(100)], @fcustom9Selection [output:VarChar(100)], @fcustom10Selection [output:VarChar(100)], @DontrefreshDescAccMaster [output:Int], @fset1 [output:Int], @fset2 [output:Int], @fset3 [output:Int], @fset4 [output:Int], @fset5 [output:Int], @fset6 [output:Int], @fset7 [output:Int], @fset8 [output:Int], @fset9 [output:Int], @fset10 [output:Int], @fset11 [output:Int], @fset12 [output:Int], @fset13 [output:Int], @fset14 [output:Int], @fset15 [output:Int], @fcustom1AccType [output:Int], @fcustom2AccType [output:Int], @fcustom3AccType [output:Int], @fcustom4AccType [output:Int], @fcustom5AccType [output:Int], @fcustom6AccType [output:Int], @fcustom7AccType [output:Int], @fcustom8AccType [output:Int], @fcustom9AccType [output:Int], @fcustom10AccType [output:Int], @fcustom1AccGrp [output:Int], @fcustom2AccGrp [output:Int], @fcustom3AccGrp [output:Int], @fcustom4AccGrp [output:Int], @fcustom5AccGrp [output:Int], @fcustom6AccGrp [output:Int], @fcustom7AccGrp [output:Int], @fcustom8AccGrp [output:Int], @fcustom9AccGrp [output:Int], @fcustom10AccGrp [output:Int], @fimage1View [output:VarChar(100)], @fimage2View [output:VarChar(100)], @fimage3View [output:VarChar(100)], @fimage4View [output:VarChar(100)], @fimage5View [output:VarChar(100)], @fimage1Text [output:VarChar(100)], @fimage2Text [output:VarChar(100)], @fimage3Text [output:VarChar(100)], @fimage4Text [output:VarChar(100)], @fimage5Text [output:VarChar(100)] |
| 1023 | `UpdateWarehouseMaster` | `UpdateWarehouseMasterdetails` | ExecuteNonQuery | @fmasterid, @fseqid, @fname, @fcode, @fgrpid, @fprintname, @fcountrycode, @fmobile, @fextn, @falterphone, @femail, @fdob, @fannivarsary, @faddress, @fprinter, @farea, @fpincode, @fcity, @fstate, @fcountry, @fgstin, @fpan, @ftaxpayertype, @fbusinesstype, @fshipto, @freffername, @freffermobileno, @fcustsource, @fcreditdays, @fcreditlimit, @ftamilname, @fAccounType, @fGtype, @fIsGrp, @fPayTerms, @fcostcenter, @fdefaultacc, @fcustom1, @fcustom2, @fcustom3, @fcustom4, @fcustom5, @fcustom6, @fcustom7, @fcustom8, @fcustom9, @fcustom10, @fimage1, @fimage2, @fimage3, @fimage4, @fimage5, @fuser, @fstatus, @flasteditdt, @flastedittime, @status [output:Int] |

## Inline (non-SP) SQL by file

Statements matched by `"select|insert|update|delete|exec|truncate|alter|create|drop ...`. Each concatenated statement must become a parameterised query (or SP) when its module is migrated.

| File | Inline SQL | Concatenated |
|---|---|---|
| `ICommonFunctions.cs` | 198 | 171 |
| `Ireportvchcolumn.cs` | 59 | 47 |
| `IRateMaster.cs` | 26 | 25 |
| `Ireportsetting_report.cs` | 24 | 11 |
| `IUser.cs` | 21 | 13 |
| `Igstconfiguration.cs` | 19 | 11 |
| `IBrQr.cs` | 19 | 17 |
| `frm_reportsetting_report.cs` | 16 | 16 |
| `Iheader.cs` | 12 | 9 |
| `Iserialnotrack.cs` | 12 | 12 |
| `Icustomerbillwiseaeging.cs` | 11 | 11 |
| `IcustomerLedger.cs` | 11 | 11 |
| `Iremainder.cs` | 10 | 3 |
| `ILicensedetails.cs` | 10 | 8 |
| `Iemailtemplate.cs` | 9 | 4 |
| `Ibarcodesetting.cs` | 7 | 3 |
| `Ivendorbilwiseageingsummary.cs` | 7 | 7 |
| `Ivendorbillwiseageing.cs` | 7 | 7 |
| `Irole.cs` | 7 | 4 |
| `Ireportsetting.cs` | 7 | 3 |
| `Icustomerbillwiseaegingsummary.cs` | 7 | 7 |
| `IAccountMaster.cs` | 6 | 4 |
| `IChartSettings.cs` | 6 | 5 |
| `IProductMaster.cs` | 6 | 5 |
| `Ipatch.cs` | 6 | 1 |
| `IProductmasternames.cs` | 6 | 4 |
| `Isupplychainsetting.cs` | 5 | 2 |
| `ISalesInvoiceTransactionSettings.cs` | 5 | 5 |
| `frm_mastersettings.cs` | 5 | 5 |
| `Igstoffline.cs` | 5 | 4 |
| `GetFirstCompany.cs` | 5 | 0 |
| `Isales_man.cs` | 4 | 2 |
| `ISaveFinancialYear.cs` | 4 | 2 |
| `Imprintsetting.cs` | 4 | 3 |
| `IPrintSettings.cs` | 4 | 4 |
| `ISalesPriceBook.cs` | 4 | 2 |
| `Icurrency.cs` | 4 | 3 |
| `Report.cs` | 4 | 3 |
| `Ibarcode.cs` | 4 | 2 |
| `Ibarcdfilesetting.cs` | 4 | 2 |
| `Iarea.cs` | 3 | 2 |
| `Form1.cs` | 3 | 3 |
| `ICompanyTableCreation.cs` | 3 | 2 |
| `frm_salesinvoice_transactionsettings.cs` | 3 | 3 |
| `IPriceBookRate.cs` | 2 | 0 |
| `frm_companydetails.cs` | 2 | 1 |
| `IBankMaster.cs` | 2 | 1 |
| `AccountSearch.cs` | 2 | 0 |
| `frm_licensedetails.cs` | 2 | 1 |
| `frm_masterimport.cs` | 1 | 0 |
| `frm_login.cs` | 1 | 0 |
| `frm_logindetails.cs` | 1 | 0 |
| `frm_payterms.cs` | 1 | 0 |
| `DbHelper.cs` | 1 | 0 |
| `Iyearid.cs` | 1 | 0 |
| `Ibilladjust.cs` | 1 | 1 |
| `frm_area_m.cs` | 1 | 0 |
| `frm_inventorysettings.cs` | 1 | 1 |
| `frm_financialyear.cs` | 1 | 1 |
| `frm_costcenter_m.cs` | 1 | 0 |
| `frm_product_m.cs` | 1 | 0 |
| `frm_transaction_import.cs` | 1 | 0 |
| `IInventorysettings.cs` | 1 | 1 |
| `frm_transactionmastersettings.cs` | 1 | 1 |
| `frm_unitm.cs` | 1 | 0 |
| `IData.cs` | 1 | 0 |
| `frm_warehousemaster.cs` | 1 | 0 |
| `frm_unit_conversion.cs` | 1 | 1 |
| `frm_sales_m.cs` | 1 | 0 |
| `frm_restore.cs` | 1 | 0 |
| `frm_purinv.cs` | 1 | 0 |
| `frm_Serialnotrack.cs` | 1 | 1 |
| `ILogindetails.cs` | 1 | 0 |
| `frm_tax.cs` | 1 | 0 |
| `frm_shipto_m  .cs` | 1 | 0 |
