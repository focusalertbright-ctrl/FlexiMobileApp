using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace Manishee
{
    interface ICommonFunctions
    {

        

        String GetCurrencyDecimalValue(int curid);//decimalvaluegetfordgv
        bool ConvertManisheeDateFormatDGV(String dt);//dgvdateformat

        DateTime ConvertManisheeDateFormat(String dt);//textbox dateformat

        void LoadTree(TreeView tree,String table);

        int AccountSearch(String StoreProc);

     //   int ShiptoSearch(String StoreProc);

        int GetAccountTypeUsingID(String acc, String table);
        String CheckDuplicate(String name, int mid, String Storeproc);

        String CheckDuplicateCode(String code, int mid, String Storeproc);

        int Dontrefreshprintname(String table);

        String GetAccountTitle(String table);

        bool AlterCustomTableDtype(String colname, String dtype, String table);

        bool SetCustomTableDtype(String colname, String dtype,String table);

        int GetSeqid(String mid,String table);

        int GetPropertyMasteridForMasterindex(int mid, int masterindex);

        int GetDefAccUsingMasterid(String mid,String table);

        bool UpdateAccountsSequence(int seqno, int fmid,String table);

        String GetGroupItemlistMasterIdEqualTO(String fmid, String view);

        String GetGroupItemlistMasterIdNotEqualTO(String fmid, String view);

        String GetGroupItemlistMasterUsingComma(String fmid, String view);

        bool UpdateAccountsSequenceZero(String table);

        bool UpdateAccountsSequenceOrderBy(int grpid, int seqno, String colname, String table);

        bool UpdateAccountsSequenceForMoveSequenceGroup(int seqnoselect, String fmidnotequal, String fmidequal, int totcnt, int grpid, int getmid, String table);

        bool UpdateAccountsSequenceForMoveSequence(int seqnoselect, String fmidnotequal, String fmidequal, int lastseq, int grpid, String table);

        bool UpdateAccountsSequenceForMoveSequenceBelow(int seqnoselect, String fmidnotequal, String fmidequal, int lastseq, int grpid, int totcnt, String table);

        int GetCustomColumnDataExist(String colname, String table);

        int LoadMaster(DataGridView dgv, String view, String table);

        int LoadMasterGroup(DataGridView dgv, String grpid, String view, String table);

        bool GetNodePath(String mid, DataGridView dgv, String table); //To get all previous parent

        void GetMasterList(DataGridView DGV, String Search, String SearchText, String active, String view,String table);

       // int AccountSearch(String StoreProc);
        int GetAccountDecimal(int currid);
        void GetDecimal(String amt, TextBox amount, int currid);
        bool LoadCity(ComboBox cmb);
        bool LoadState(ComboBox cmb);
        bool LoadCountry(ComboBox cmb);
        bool Loadbusinesstype(ComboBox cmb);
        bool Loadaccountype(ComboBox cmb);

        int GetStatusUsingId(int acc);
        bool Loadcostcenter(ComboBox cmb);

        bool Loadshipto(ComboBox cmb);
        bool Loadpaymentterms(ComboBox cmb);

        bool Loadaccountgroup(ComboBox cmb, String view, String storeprocsearch);

        bool LoadGeneralGroup(ComboBox cmb, String storeproc, String view);

        bool LoadaccountmasterByName(ComboBox cmb);

        bool LoadaccountmasterByCode(ComboBox cmb);

        int GetStateUsingCity(String city);
        bool ValidateEmail(String emailinput, TextBox emaill);
        byte[] ConvertImageToBytes(Image Img);

        Image ConvertByteToImage(byte[] data);
        bool LoadFinancialYear(ComboBox cmb);
        bool Loadtaxpayer(ComboBox cmb);

        int GetMasterIdUsingName(String name, String table);
        bool Textboxempty(String  text);

        String Settingvalue(String value, String FirstString);
        int GetCreditDays(String payterms);

        void FormatInteger(TextBox txtbox);

        

        String GetMasterCustomField(String columnname,String table);

        int GetMasterCustomFieldInteger(String columnname, String table);

        bool UpdateSettings(String sqlqry);

        bool UpdateCustomColumnUsingId(int id, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10,String table);

        bool Insertcustomcombobox(String columnindex, String masterindex, DataGridView dgv);

        bool Getcustomcombobox(String columnindex, String masterindex, DataGridView dgv);

        bool Loadcustomcombobox(DataGridView dgv);

        bool ListCustomCombobox(ComboBox cmb, int columnindex, String masterindex);

        String GetCustomization(TabPage tab_custom);

        String GetAttachmentCustomization(TabPage tab_attachment);

        String SettingvalueDouble(String value, String FirstString);

        byte[] ImageToStream(PictureBox picbox);

        bool ValidateMaskDate(MaskedTextBox ms);

        void SetDGVGroupBold(DataGridView dgv);

        bool GetDGVIsSelect(DataGridView dgv);

        int GetMultiGroupSelectDGV(DataGridView dgv);

        String GetDGVIsSelectedItem(DataGridView dgv);

        void SetDGVSelectAll(DataGridView dgv, int check, int count, int val);

        bool GetDGVIsSelectGroupOrNode(DataGridView dgv);




        int GetGroupIDUsingMid(String mid, String table);

        String GetSortType(String mid,String table);
        int GetGroupCountForSorting(String grpid, String view);

        int GetGroupItemCount(String mid, String table);

        String GetExtraColumnData(int mid, String column,String table);

        String GetExtraColumnDataDate(int mid, String column, String table);

        bool GetImage(PictureBox image, String colname, String table, String mid, byte[] picdef);

        bool UpdateInactive(String mid, int stat,String table);

        int IsMasterCustomFieldIdExist(int mid, String table);

        int IsMasterHeaderIdExist(int mid, String table);

        int IsMasterAttachIdExist(int mid, String table);

        bool InsertEmptyMasterCustomField(int mid, String table);

        bool InsertEmptyMasterHeader(int mid,String table);

        bool InsertEmptyMasterAttach(int mid,String table);

        //ratemaster
        bool LoadDGVAccountMaster(DataGridViewComboBoxColumn cmb_accountmaster);

        bool LoadDGVCostCenter(DataGridViewComboBoxColumn cmb_costcentermaster);

        bool LoadProduct(ComboBox cmb);

        String GetDecimalDGV(int currid);

        String LoadDecimalDGV(String amt,String outputzero);
        //completion of ratemaster

        //unitconversion
        void GetDecimalForUnitConversion(String amt, TextBox amount);

        //Completion of unitconversion

        //frm_ap_mastersettings
        int UpdateAPMasterSettings(String srate1, String srate2, String srate3, String srate4, String srate5, String srate6, String srate7, String srate8, String srate9, String brate1, String brate2, String brate3, String brate4, String brate5, String brate6, String brate7, String brate8, String brate9, int active);

        void GetDGVNamesForRateMaster(DataGridView dgv_selling, DataGridView dgv_buying);

        int LoadProductPageFields(TextBox srate1, TextBox srate2, TextBox srate3, TextBox srate4, TextBox srate5, TextBox srate6, TextBox srate7, TextBox srate8, TextBox srate9, TextBox brate10, TextBox brate11, TextBox brate12, TextBox brate13, TextBox brate14, TextBox brate15, TextBox brate16, TextBox brate17, TextBox brate18);

        //warehouse load
        bool Loadwarehouse(ComboBox cmb);

        bool LoadAccountBasedOn(int mid, ComboBox cmb);


        bool LoadCurrency(ComboBox cmb);

        void LoadConversionForCurrency(TextBox conversion, String mid);


        //salesinvoicetransactionsettings

        String GetTransactionCustomField(String columnname, String table, int vouchertype);

        String GetTransactionCustomization(TabPage tab_custom, TabPage tab_custom1, int vouchertype, String accst);

        String GetTransactionAttachmentCustomization(TabPage tab_attachment, int vouchertype, String accst);

        bool GetTransactioncustomcombobox(String columnindex, String voucherindex, DataGridView dgv, String table);

        bool Insertcustomcomboboxvoucher(String columnindex, String voucherindex, DataGridView dgv, String table);

        bool ListCustomComboboxVoucher(ComboBox cmb, int columnindex, String voucherindex);

        bool LoadAccountMasterSITS(ComboBox cmb);

        bool LoadcostcenterSITS(ComboBox cmb);

        bool LoadWarehouseSITS(ComboBox cmb);

        //load chain group
        bool LoadChainGroup(ComboBox cmb, String mid, String view, String table, String storedprocedure);

        int LoadChainGroupCount(String mid, String view);

        int LoadChainGroupGrpid(String mid, String view);
       
        //load accountmaster grpchk=0
        bool Loadaccountmaster(ComboBox cmb);
        //load shiptomaster grpchk=0
        bool Loadshiptomaster(ComboBox cmb, String mid);

        bool LoadChainGroupFordgvCmb(DataGridViewComboBoxColumn cmb, String mid, String view, String table, String storedprocedure);

        bool LoadmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view, String storedprocedure);


        //load baseunit in baseunitdgvtxtcell and saleunit load in unitdgvcomboboxcell
        int GetUnitForProduct(int mid, String name);

        //bool LoadUnitDgvCmb(DataGridViewComboBoxColumn cmb);

        //load customer state
        int LoadPlaceOfSupply(String mid);

        int LoadCompanyState();

        //taxmasterforDGV
        bool LoadTaxmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view);


        void LoadSGSTCGSTIGST(int flag, int mid, DataGridView dgv, int index);


        bool LoadUnitmasterForDgvCmb(int mid, DataGridView dgv, int index, int unit);

        String GetString(String table, int mid, String columnname);

        


       //preload working
        void GetRates(int productid, String date, int accountid, int costcenterid, int pricebookid, String values, String storedprocedure, int index, String dbname, DataGridView dgv, String decmalzero, int acctype);

        void SettingvalueforRates(String preload, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String dbname, DataGridView dgv, String cellname, String decmalzero);

        bool ActivateDgvForPreload(DataGridView dgv, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String cellname, String accst, int cnt, int proflag, String decmalzero);

        void SettingvalueforRatesWithDollar(String preload, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String dbname, DataGridView dgv, String cellname, String decmalzero);

        //preload working completed


        //load Tax for date and Product for dgvcmb
        int LoadTaxForDateAndProductinDGVcmb(int productid, String date, String taxname);

        
        //load the unitconversion rate
        void SettingvalueForUnit(int productid, String value, String equalString, DataGridView dgv, int index, String decmalzero);//setting for unit conversion rate.

        Double GetUnitConversionRate(String value, int productid, String name);

        String LoadSalesUnitInUnitDgv(int mid, int unit);

        //unit load completion


        //rateqtygross multiplication and division in sales invoice transaction
        void RateQtyGrossDgvColumn(DataGridView dgv, int index, String name, String decmalzero);//curid means currencyid// this function for rate,qty,gross.

       

        void ActivateDgvForFormulaType(String accst, String name, int cnt, DataGridView dgv, String valueper, int index, String decmalzero, double conversionrates);//without loop

      
        void ActivateDgvFormulaTypeForTaxableValAdd(String accst, int cnt, DataGridView dgv, int index, String decmalzero, double convrates);//customize taxable calculation2 without loop
        
        


        //checking extra column
        int ActivateDgvForExtraColumnDGV(DataGridView dgv, String accst, int cnt, String costcentertitle, String warehousetitle, String visfalseaccst, int visfalsecnt, int vouchertype);

        String ActivateDgvToGetColumnName(DataGridView dgv, String accst, int cnt, String name, int index);

        bool ListCustomComboboxVoucherDGV(DataGridViewComboBoxColumn cmb, int columnindex, String voucherindex);

        String GetCustomizationForFooter(Panel pnl, int vouchertype, DataGridView dgv, Label totaloftxt, TextBox netamount, String accst, int cnt, Label tcs, TextBox tcspercentage, Label overalldis, TextBox overalldiscount, Label overallfrie, TextBox overallfreight, Button btn_new, TextBox txtroff, int roffflag, Label titletcs, Label titleoverdis, Label titleoverfrieght, String decmalzerov, String footsettgs, int recpayflg, GroupBox groupBox1);


        void FooterCalculation(DataGridView dgv, TextBox a, Label li, String formula, String formulatype, String decmalzero, double conversionrates);//customize calculation for footer2


        //label calculation
        void FooterLabelAddition(Panel pnl, List<string> findlbl, Label totaloftxt, String decmalzero, Label tcs, Label overdis, Label overfreight);

        void FooterCalculationForTCSDisFreight(DataGridView dgv, TextBox a, Label li, String formula, String formulatype, String decmalzero, double conversionrates);

        

        Double GetBodyTotal(DataGridView dgv, Label txtvalper, String accst, int cnt, int flag);

        void Roundoff(Double total, TextBox txtroff, TextBox netamount, String decmalzero);


        //summary

        void SummaryDetails(String accst, int cnt, Panel summary, DataGridView dgv, Panel footer, Label tcs, Label ovrdis, Label ovrfrieght, int vouchertype, String decmalzero, int vtypeflag);

        

        String SettingValueForChkbox(String firststring, String name);

        String SettingValueForFieldType(String firststring, String name);

        String GetTransactionISettings(int voucherindex);

        bool LoadPriceBook(ComboBox cmb);

        bool LoadVoucherType(ComboBox cmb);

        String Loadfinancialyearsetting(int vind, int ffinid);

        String GetPrefix(int vind, int ffinid);

        void AutoMaticROFFWithoutAutoMaticRoff(int roffflag, TextBox txttroff, TextBox nettamount, String decmalzero, Double totalvalue);


        //increment of vno

        String GetNextCode(String maxvno);

        

        bool DeleteVnochk(String vno, int voucherindex, int finid, String customtable, String attachtable, String headerposttable, String scrnfootertable);


        String GetQuantityDecimalDGV(int currid);

        int GetDecimalFromInventorySetting();


        
        DataTable GetPreviousLoad(int vind, int ffinid, int grp, int costcenter);


        String GetExtraFieldTypes(int cnt, String accstring);


        String GetUnitId(String unitname);

        string GetCustomerMasterinformation(int masterid);


        String Getproduct(int fmid);

        void FormatIntegerDgv(String colname, String value, DataGridView dgv, int index);


        String GetFooterSettings(int voucherindex);


        String SettingForGetUnitEqualAfter(String name, String equal);


        String Getscreenfooter(int hid);

        String GetDBnameForDGV(String name, String accest);

        int GetMaxBodyid(String voucherno, int vindex, int finid);

        Double GetDgvColumnValuesFormulaSum(DataGridView dgv, int index, String fmula, Double convrates);
        

        bool Getheader(int hid, ComboBox cmbcurrency, TextBox custorderno, DateTimePicker custorderdate, Label createdondt, Label editedondt, Label createdonheading, Label editedonheading, Label username);


        String GetMaxPrefix(String maxvno);

        String MaxNo(String maxvno);

        String MinusVouchernumber(String maxvno, String minvoucherLength);

        String ToUpperCharacter(String maxvno);

        String GetPrefixMinno(int vind, int ffinid, String prefix, String like);

        String GetPrefixMaxno(int vind, int ffinid, String prefix, String like);

        int GetheaderID(String vno, int vindex, int finid);
        

        void GetvoucherListtransaction(DataGridView dgv_voucher, String Search, String SearchText, String view, int finid, int vindex, String per, String costcenter, String cus, String salesac, String vouname);

        

        void GetvoucherListtransactionBYId(DataGridView dgv_voucher, String Search, String SearchText, String view, int finid, int vindex, String fcostcenter, String cus, String salesac, String vouname);

       

        int searchdata(DataGridView dgv, int finid, int vindex, String costcenter, String cus, String salesac, String vouname);

        int insertheader(String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, String fcustomerorderdate);

        bool updateheader(int masid, String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, DateTime fcustomerorderdate);

        

        int insertattachheader(int fattid, byte[] fimage1, byte[] fimage2, byte[] fimage3, byte[] fimage4, byte[] fimage5);

        bool DeleteBidAndInsertUpdateStock(String table, String colidname, String bid, int vind, String voucherno, int finid, int maxbid, String frid, int flag, String Vbid, int Vsuspend);

        int Insertfl_data(int seqid, int compid, int inid, int vchindex, string voucherno, string date, string duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int fserialnoid, int freservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, double fstockvalue, double favgrate, int bid, int maxbid, int rid);


        String GetDeatilsMaster(String mid, String table);
        
        void ClickDGVHeaderAndLabel(int vindex, String acctype, int id, int flag, String name);
        

        String GetSavedDeatilsMaster(String name, String table);

        String GetDescriptionString(String table, int mid, String columnname);

        int GetFirstRowFlagData(String vno, int index, int finid);
        
        String GetVoucherTypeDetails(int index);

        String WithApostropheAndComma(String vals);


        bool insertextra(int feid, String table, String colname, String colvalue);

        bool InsertScreenData(int id, String table, String colidname, String colname, String values);

       

        DataTable Getcustom(int fmid, String table);

       

        bool DeleteAll(int hid, String vno, int vindex, int finid, String custable, String extratable, int userid, int roleid);

        int GetSavedDeatilsMasterActype(int mid, String table);

        int GetCustomerOrderno(int accid, String customerordno, String vno, int finid, int vindex);

        String finyear(DateTime dte, string yearid);

        
        String BillWiseAmountReference(int accid, int refid, int reftype);

        Int64 RefIdAdjustCount(String refid);

        int Getinventorysetting(string name);

       

        bool InsertUpdateStock(int productid, String date, int warehouse);

        

        Double UpdateProductQtyChk(int pid, String dt, String warehouse, String vno, int fiyid, int vindex);

        int StockCheck(int pid, String dt, String warehouse, String vno, int fiyid, int vindex, Double istockqtys, int loadingflags, int userflagnegative);

        

        Double GetPendingAmount(Int64 fref, int accid, int refid);

        DataTable GetProductWarehouse(String vno, int vindex, int finyid);

        int GetCostCenterVnoDetails(int vind, int ffinid);

        String GetccVnoDetails(int vind, int ffinid, int costcenter);

        

        String NextGetVno(int lflag, int vouchertype, int finyid, String txtboxvno);

        

        String LoadVnoCostCenterWise(int lflag, int costc, int vouchertype, int finyid, String txtboxvno);

        

        String userlogincheck(String name, String pass, String Storeproc);

        

        int lgn(String fname, String pass, Label uname, Label uRole, Label ucostcenter, Label uwarehouse);

        bool RoleInfo(int roleid, Label urole, Label urights, Label urestricts);

        bool Loadrolname(ComboBox cmb);


        bool BillWiseAdjustmentBody(int accid, int refid, String sign, DataGridView dgv, String txtdecimal, String get_string, TextBox newacc, TextBox onacc, String Get_string_id, int flg, DataGridView tdgv, int indexx, String drcr, String ovrrefid);
        

        
        int Financialcostcenter(int vind, int ffinid);
        

       

        void InvoiceReport(DataGridView dgv, String fromdate, String todate, String view);


        String companydetails(int masterid, String text);

        String DateDueDate(String date, String duedate);

        //product Master

        bool LoadProductType(ComboBox cmb);

        bool LoadProductCategory(ComboBox cmb);

        bool LoadProductValuationMethod(ComboBox cmb);

        bool LoadUnits(ComboBox cmb);

        bool LoadTax(ComboBox cmb);

        bool LoadProductpricebook(ComboBox cmb);

        String LoadDateFrom(String table);


        //Account Search
        bool LoadmasterByName(ComboBox cmb, String view);

        bool LoadmasterByCode(ComboBox cmb, String view);

        bool DeleteAccount(int mid, String table, String customtable, String headertable, String attachtable);

        bool DeleteAccountGroup(String mid, String table, String customtable, String headertable, String attachtable);

        String GetMasterName(String table);


       

        DataTable Reports(String qry, int finid, int vindex, String vno);

        DataTable CompanyReports();

        DataTable CustomReports(String qry, int finid, int vindex, String vno, String table);


        String printsettingsTable(String val1, String val2, String val3, String cstyle, String Textstyle, String tablevalue, String bordervalue, int v);

        String printsettings(String val1, String insertvalue, String insert, String removeto, String removefrom);


        String PrintRemoveTextboxSettings(String allvalue, String from, String to);


        String PrintRemoveSettings(String allvalue, String from, String to);

        String PrintHSettings(String allvalue, String from, String to);

        String printInsertsettings(String val1, String insertvalue, String insert);

        
        String printInsertBeforesettings(String val1, String insertvalue, String insert);
        

        String PrintFindMMent(String allvalue, String from, String to);


        String PrintSettingsForFindValues(String allvalue, String from, String to);

        String PrintSettingsLastValues(String allvalue, String from);

        String PrintSettingsLastValuesGet(String allvalue, String from);

        DataTable GetPrintDetails();


        DataTable GetPrintSettingCustom(String qry, int vindex, String table);

        String GetPrintSettingsDRCR(String table, int vindex);

        int LoadFileName(ComboBox cmb, int vindex);

        DataTable GetFileFound(int vindex, int mid);

        String SettingValueforsemi(String value, String FirstString);

        String CheckDuplicateDefaultFile(String name, int vindex, String Storeproc);

        String SettingsForLessGreater(String vals, String pattern, String replacement);


        // master file import
        void fileoption(ComboBox cmb_fileoption, Button btn_cancelfile, Panel pnl, Button btn_oks, String name);

        bool MasterFileSaveOption(String direct, String ffound, String fpath, String fname);

       

        // master file import comple


        //Get Data,Screendata,Extra
        bool GetDataScreenExtra(DataGridView dgv, ComboBox paymentterm, DateTimePicker date, DateTimePicker duedate, ComboBox placeofsupply, String voucherno, int vindex, int ffinyid, ComboBox account, ComboBox customer, ComboBox warehouse, ComboBox costcenter, ComboBox shipto, CheckBox updstock, CheckBox makerecept, CheckBox updfinance, ComboBox pricebook, TextBox exchangerate, String qtydecmalzero, String decmalzero, Label lblpending, CheckBox addshipto, String decmalzerovalue, int cnt, String accstring, String fieldtypes, String table, int vhrflag, String drcr);

        // Insert Custom Header
        bool insertcustomheader(int fcustomid, String table, String colname, String colvalue, String colupdatevalue);

        //Insert Screen footer
        bool InsertScreenFooter(int id, String table, String colname, String values, String updatevalues);

        //Insert Account Post
        bool InsertAccountPost(int id, String table, String colname, String values, String updateaccpost);

        //bank Info
        DataTable BankReports(int masid);


        //print settings
        String PrintSettVisibility(String txtvalue, int flag, String boxtype);

        //login details chk
        

        bool InsertLoginDetails(int userid, String username, int roleid, String systemname, String status, String logmode, String companycode, String ipaddress);

        bool DeleteLoginDetails(String query);

        //tooltip button
        void TooltipButton(Button btn, String msg, ToolTip tp);

        //License Module

        int LoadModuleFunctions();

        int GetMenuPosition(int vindex);

        int GetVoucherTypeUsingName(String name, String table);


        int GetTransactionsAllTable(String colname, String table, int id);

        //bool DeleteAllTransactions(String vno, int finid, int vindex, String custheadertable, String extratable);


        String GetSavedNormalMaster(String name, String table);

        int GetCurrencyIdMaster(String name, String table);


        String GetVoucherName(int vindex, String table);


        bool LoadProductMasterSITS(ComboBox cmb);//stock report product master load


        DataTable LoadChainGroupForReport(String mid, String view, String table, String storedprocedure);//load chain group for product and warehouse master in stock ledger report


        DataTable LoadStockLedger(String qry);//Load Stock Ledger

        String LoadDecimalDGVForStockReport(String amt, String outputzero);//Decimal Points for Stock Ledger

        bool DeleteRateMaster(int mid, String ratemastertable, String unitconvtable);

        bool DeleteRateMasterGroup(String mid, String ratemastertable, String unitconvtable);


        String GetPreviousDateFromFinYear(int yid);

       

        int GetProductValuationMethodId(int fprodid);


        Double GetVoucherStockValue(int fprodid, String voucherno, int finid, int vindex, String date, int warehouse);


        int GetandInsertTransactionFIFOStockValue(int fprodid, String date, int warehouse, String dateorder, String voucherno, int vindex, int finyid, int bid);


        bool GetStockValueForSalesReturn(int fprodid, String date, int warehouse, String voucherno, int vindex, int finyid, Double postqtys, int bid, String nobid);


        String GetVoucherBid(String voucherno, int vindex, int finyid);


        int GetandInsertTransactionLIFOStockValue(int fprodid, String date, int warehouse, String dateorder, String voucherno, int vindex, int finyid, int bid, String nobid);


        bool GetStockValueAndInsertRateGross(int bid, Double Postqty);


        bool GetCurrencyImage(Button btn, int mid);


        bool DeleteUnsavedVoucher(int hid, String voucherno, int vindex, int ffinid, String customtable, String extratable);


        int CheckingVnoInTable(String voucherno, int vindex, int finyid, String extratable);

        bool UpdateSUSpendflag(String bid, String voucherno, int vindex, int ffinid, int suspendflg);

        


        int GetCurrencyId(String Table);


        DataTable GetUnitProduct(String view, String cont, int prodid, int unit, String grpqry);

        Double GetUnitConvRateTI(String table, String cont, int prodid, String whcont);

        int Loadpaymentterms(String mid);


        bool UpdateSupplyLink(int bid, String link);


        int LoadLinkEnable(String mid, String value);



        int Checkisprint(int hid);


        DataTable CheckDocumentLinkEdit(int vindex, int finid, String vno, String link);


        String LinkName(String link);

        String LoadLinkVal(String mid, String value);

        Double LoadToleranceLink(String mid, String value);

      


        String GetBillAmtStr(int frefid, String drcr, String decmalzero);


        bool LoadChainGroupPRPC(ComboBox cmb, String view, String table, String storedprocedure);

        bool LoadChainGroupFordgvCmbPRPC(DataGridViewComboBoxColumn cmb, String view, String table, String storedprocedure);


        int GetSerialNoTracking();

        DataTable GetSNOT(String vno, int vtype, int finid);

        String GetSNOTValue(int sid);

        DataTable BillWiseValidation(String vno, int vtype, int finid);



        DataTable salestransactioncolumn(int vindex);

        DataTable paymentBillWiseAdjustmentBodyrdlc(int accid, int refid, String sign, String txtdecimal, String get_string, String Get_string_id, int flg, String drcr, String ovrrefid, int vtype);


        int paymentaccno(int vindex, string vno, int fid);

        string paymentdate(int vindex, string vno, int fid);

        string paymentaccsign(int vindex, string vno, int fid);

        double paymentdebitamnt(int vindex, string vno, int fid);


        int paymentbid(int vindex, string vno, int fid);

        bool LoadScreendataDGV(DataGridView dgv);


        bool LoadaccountmasterLike(DataGridView dgv, String Search, String SearchText, String active, String storedprocedure, Label lbl);

        bool LoadChainGroupLike(DataGridView dgv, String mid, String view, String table, String Search, String SearchText, String active, String storedprocedure, Label lbl);


        bool LoadChainGroupFordgvCmbPRPCLike(DataGridView dgv, String view, String table, String Search, String SearchText, String active, String storedprocedure, Label lbl);

        bool LoadmasterForDgvCmbLike(DataGridView dgv, String Search, String SearchText, String active, String storedprocedure, Label lbl);

        String BillWiseFindSuspendId(int refid);


        bool WhatsAppTableExistsorNot(String token, String phoneid, String vindex, int active, int whatstype);

        DataTable GetWhatsAppDetails(int vindex,int whatstype);


        DataTable GetWhatsAppDetailsAllToken(int vindex, int whatstype);

        bool EmailPrintSettTableExistsorNot(string username, string password, string vindex, int active, int emailtype, String googledrive);

        DataTable GetEmailPrintDetails(int vindex, int emailtype);


        DataTable GetEmailPrintSettingsDetails(int vindex, int emailtype);


        DataTable GetCustomerWiseMobileEmail(int id);


        DataTable Gettransactionsettings(String name, String table, int vtype);

        int LoadChainGroupForTransactionImport(String mid, String view, String table, String storedprocedure, int importid);


        int GetFinFromYear(String id, String table);


        bool TransactionLoadmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view, String storedprocedure, String Search, String Value, ComboBox cmb1, int flag);


        string AddIdIfNotExists(string ids, int fid);

        String GetSavedMasterIds(String vno, int vindex, int finid, String columnname);

        bool TransactionLoadChainGroup(DataGridViewComboBoxColumn cmb, String mid, String view, String table, String storedprocedure, ComboBox cmb1, String search, String lblvalue);

        bool TransactionLoadChainGroupPRPC(DataGridViewComboBoxColumn cmb, String view, String table, String storedprocedure, ComboBox cmb1, String search, String lblvalue);

        DataTable GetEmailAndWhatsappDataTable(String vno, int vindex, int fiyid);


        bool SaveOrUpdateEInvoice(int feinvId, int TransactionType, string irn, string ackNo, string ackDt, string signedQrCode, String einvoicecanceldt, int einvoicereason, String despatchname, String despatchaddress1, String despatchaddress2, int despatchcity, String despatchpin, int despatchstate, String qr_code);


        bool SaveOrUpdateEWayBill(int EwayId, int TransportMode, int TransType, int SupplyType, int SubSupplyType, int DocType, int CancelReason, Double Distance, Double RemainingDistance, Double Col11, Double Col12, Double Col13, Double Col14, Double Col15, String TransporterId, String TransDocNo, String VehicleNo, String EwbNo, String EwbValidTill, String EwbStatus, String TripSheetNo, String Col6, String Col7, String Col8, String Col9, String Col10, int Col1, int Col2, int Col3, int Col4, int Col5, DateTimePicker dtpTransDocDate, DateTimePicker dtpEwbGenDate, DateTimePicker dtpCancelDate, DateTimePicker dtpRejectDate, DateTimePicker dtpTripSheetDate, String transportername);

        bool SaveOrUpdateEexport(int ExpId, Double Col11, Double Col12, Double Col13, Double Col14, Double Col15, String PortCode, String ShippingBillNo, String PortOfLoading, String Destination, String ModeOfShipment, String Col6, String Col7, String Col8, String Col9, String Col10, int Col1, int Col2, int Col3, int Col4, int Col5, DateTimePicker dtpShippingBillDate, int ClaimRefund, int ExportType);


        DataTable getEinvoiceEwayview(int vtype, String Table, String column);


        DataSet Geteinvoiceandewaybilldata(int hid);

        DataSet GetEwayEinvMasterDetails(int cusid, int shiptoid);

        String GetSavedMasterIdsHSN(int mid, String wherecolumn, String table, String column);

        String changeDate(DateTimePicker dtfield);

        String changeDate1(DateTimePicker dtfield);

    }

    class CommonFunctionClass : ICommonFunctions
    {

        String  decimalzero = "";


        Double footfootertxt1 = 0;
        Double footfootertxt2 = 0;
        Double footfootertxt3 = 0;
        Double footfootertxt4 = 0;
        Double footfootertxt5 = 0;
        Double footfootertxt6 = 0;
        Double footfootertxt7 = 0;
        Double footfootertxt8 = 0;
        Double footfootertxt9 = 0;
        Double footfootertxt10 = 0;
        Double footfootertxt11 = 0;
        Double footfootertxt12 = 0;

        String p1;

        int curencyid = 0;

        //frm_accountsearch tabledetail = new frm_accountsearch();
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable(); 
        public SqlCommand cmd;

        

        IAccountMaster iaccmas = new AccountMasterClass();
        IShiptoMaster ishipto = new ShiptoMasterClass();
       // ICostcenterMaster icostcenter = new CostcenterMasterClass();
        GetRegistryValues getreg = new GetRegistryValues();

        

        public DateTime ConvertManisheeDateFormat(String dt)
        {


           // DateTime outtime = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime outtime;

            DateTime.TryParseExact(dt, "dd/MM/yyyy", provider, DateTimeStyles.None, out outtime);

            return outtime;
        }

        public int GetAccountTypeUsingID(String acc,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fAccounType from " + table + " where fmasterid='" + acc + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int AccountSearch(String StoreProc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + StoreProc + "]";
                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                int result = (int)cmd.Parameters["@status"].Value;


                con.Close();

                return result;
            }


            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }
        public void GetMasterList(DataGridView DGV, String Search, String SearchText, String active, String view,String table)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");



                if (active == "Both")
                {

                    query = "select top 10 Name,Code,Type,Grpid,Status,CreatedOn,mid,seqid,GrpChk,AccType,DefAcc,(select fname from " + table + " where fmasterid=Grpid) as AccountGroup from " + view + " WHERE " + Search + " LIKE '%" + SearchText + "%' and mid<>0  order by " + Search + "  asc";

                }


                else
                {
                    query = "select top 10 Name,Code,Type,Grpid,Status,CreatedOn,mid,seqid,GrpChk,AccType,DefAcc,(select fname from " + table + " where fmasterid=Grpid) as AccountGroup from " + view + " WHERE " + Search + " LIKE '%" + SearchText + "%' and Status='" + active + "' and mid<>0 order by " + Search + " asc";

                }

                //MessageBox.Show(query);

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);
                DGV.DataSource = dt;

                DGV.ClearSelection();



            }

            catch (Exception E)
            {
                con.Close();



            }

        }
        public bool GetNodePath(String mid, DataGridView dgv, String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlDataAdapter da = new SqlDataAdapter(";with name_tree as (select fmasterid, fseqid,fgrpid,fname from " + table + " where fmasterid = " + mid + " union all select C.fmasterid,C.fseqid, C.fgrpid,C.fname from " + table + " c join name_tree p on C.fmasterid = P.fgrpid AND C.fmasterid<>C.fgrpid) select fmasterid from name_tree where fmasterid<>" + mid + " order by fseqid", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgv.DataSource = dt;

                    int cnt = dgv.Rows.Count;

                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return true;

                }

            }
        }
        public int LoadMasterGroup(DataGridView dgv, String grpid, String view, String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlDataAdapter da = new SqlDataAdapter("select Name,Code,Type,(select fname from " + table + " where fmasterid=Grpid) as AccountGroup,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType,DefAcc from " + view + " where mid<>0 and grpid=" + grpid + " order by seqid", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgv.DataSource = dt;

                    int cnt = dgv.Rows.Count;

                    con.Close();


                    return cnt;
                }

                catch (Exception E)
                {
                    con.Close();

                    return 0;

                }

            }
        }
        public int LoadMaster(DataGridView dgv, String view, String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    //   String sql = "select Name,Code,Type,(select fname from fl_customermaster where fmasterid=Grpid) as Group,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType from flview_accountmaster where mid<>0 and grpid=-1 order by seqid";

                    SqlDataAdapter da = new SqlDataAdapter("select Name,Code,Type,(select fname from " + table + " where fmasterid=Grpid) as AccountGroup,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType,DefAcc from " + view + " where mid<>0 and grpid=-1 order by seqid", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgv.DataSource = dt;

                    int cnt = dgv.Rows.Count;

                    con.Close();

                    DataGridViewCheckBoxColumn dgvCmb = new DataGridViewCheckBoxColumn();
                    dgvCmb.ValueType = typeof(bool);
                    dgvCmb.Name = "Sel";
                    dgvCmb.HeaderText = "Select";
                    dgv.Columns.Add(dgvCmb);



                    try
                    {
                        dgv.Columns["Sel"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;


                    }
                    catch { }



                    return cnt;
                }

                catch (Exception E)
                {
                    con.Close();

                    return 0;

                }

            }
        }
        public int GetCustomColumnDataExist(String colname, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT isnull(COUNT(" + colname + "),0) FROM " + table + " where " + colname + "<>''", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;


            }

        }
        public bool UpdateAccountsSequenceForMoveSequenceBelow(int seqnoselect, String fmidnotequal, String fmidequal, int lastseq, int grpid, int totcnt, String table)
        {

            String sqlqry = "";
            int totsel = 0;

            totsel = seqnoselect + totcnt;

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >" + seqnoselect + " and " + fmidnotequal + ") UPDATE seq SET fseqid = " + totsel + "+row_num;   ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where " + fmidequal + ") UPDATE seq SET fseqid = " + seqnoselect + "+row_num,fgrpid=" + grpid + ";  ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >=0 and fmasterid!=0) UPDATE seq SET fseqid = 0+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }
        public bool UpdateAccountsSequenceForMoveSequence(int seqnoselect, String fmidnotequal, String fmidequal, int lastseq, int grpid, String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >" + seqnoselect + " and " + fmidnotequal + ") UPDATE seq SET fseqid = " + lastseq + "+row_num;   ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where " + fmidequal + ") UPDATE seq SET fseqid = " + seqnoselect + "+row_num,fgrpid=" + grpid + ";  ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >=0 and fmasterid!=0) UPDATE seq SET fseqid = 0+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }
        public bool UpdateAccountsSequenceForMoveSequenceGroup(int seqnoselect, String fmidnotequal, String fmidequal, int totcnt, int grpid, int getmid, String table)
        {

            String sqlqry = "";

            int totsel = 0;

            totsel = seqnoselect + totcnt;

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >" + seqnoselect + " and " + fmidnotequal + ") UPDATE seq SET fseqid = " + totsel + "+row_num;   ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where " + fmidequal + ") UPDATE seq SET fseqid = " + seqnoselect + "+row_num; Update " + table + " set fgrpid=" + grpid + " where fmasterid=" + getmid + "  ;WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >=0 and fmasterid!=0) UPDATE seq SET fseqid = 0+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }
        public bool UpdateAccountsSequenceOrderBy(int grpid, int seqno, String colname, String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY LEFT(" + colname + " ,CASE PATINDEX('%[0-9]%'," + colname + ") WHEN 0 THEN LEN(" + colname + ") ELSE PATINDEX('%[0-9]%'," + colname + ")-1 END),RIGHT(REPLICATE('0',100) + SUBSTRING(" + colname + ", CASE PATINDEX('%[0-9]%'," + colname + ") WHEN 0 THEN LEN(" + colname + ") ELSE PATINDEX('%[0-9]%'," + colname + ") END,LEN(" + colname + ")),100)) row_num FROM " + table + " where fgrpid=" + grpid + ") UPDATE seq SET fseqid = " + seqno + "+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }

        public bool InsertEmptyMasterCustomField(int mid,String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlCommand cmd = new SqlCommand("insert " + table + " (fcustomid,fcustom1,fcustom2,fcustom3,fcustom4,fcustom5,fcustom6,fcustom7,fcustom8,fcustom9,fcustom10) values (" + mid + ",'','','','','','','','','','')", con);
                    cmd.ExecuteNonQuery();


                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return false;

                }

            }
        }

       

        public bool InsertEmptyMasterHeader(int mid,String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlCommand cmd = new SqlCommand("insert " + table + " (fheaderid,fuser,fstatus,fcreationdt,fcreationtime,flasteditdt,flastedittime,fuserc) values (" + mid + ",1,1,'','','','',1)", con);
                    cmd.ExecuteNonQuery();


                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return false;

                }

            }
        }

        public bool InsertEmptyMasterAttach(int mid,String table)
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlCommand cmd = new SqlCommand("insert fl_customermasterAttach (fattid,fimage1,fimage2,fimage3,fimage4,fimage5) values (" + mid + ",'','','','','')", con);
                    cmd.ExecuteNonQuery();


                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return false;

                }

            }
        }
        public bool UpdateAccountsSequenceZero(String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >=0 and fmasterid!=0) UPDATE seq SET fseqid = 0+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }

        public String GetGroupItemlistMasterUsingComma(String fmid, String view)
        {
            String result = "";
            String retstring = "";
            String qry = "";
            String cond = "";
            try
            {


                con = connget.Getcompanyconnection();


                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                qry = "select distinct(fmasterid),fseqid from " + view + " where fgrpid=" + fmid + " order by fseqid";

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {

                    result = "";

                    result = row["fmasterid"].ToString();

                    retstring = "" + retstring + "" + cond + "" + result + "";
                    cond = ",";

                }

                if (retstring != "")
                {
                    retstring = "" + fmid + "" + cond + "" + retstring + "";
                }

                else
                {
                    retstring = "" + fmid + "";
                }



                return retstring;
            }

            catch { return retstring; }
        }
        public String GetGroupItemlistMasterIdNotEqualTO(String fmid, String view)
        {
            String result = "";
            String retstring = "";
            String qry = "";
            String cond = "";
            try
            {


                con = connget.Getcompanyconnection();


                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                qry = "select distinct(fmasterid),fseqid from flview_accountchaingroup where fgrpid=" + fmid + " order by fseqid";

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {

                    result = "";

                    result = row["fmasterid"].ToString();

                    retstring = "" + retstring + "" + cond + "fmasterid<>" + result + "";
                    cond = " and ";

                }

                if (retstring != "")
                {

                    retstring = "fmasterid<>" + fmid + " and " + retstring + "";
                }

                else
                {
                    retstring = "fmasterid<>" + fmid + "";
                }

                return retstring;
            }

            catch { return retstring; }
        }
        public String GetGroupItemlistMasterIdEqualTO(String fmid, String view)
        {
            String result = "";
            String retstring = "";
            String qry = "";
            String cond = "";
            try
            {


                con = connget.Getcompanyconnection();


                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                qry = "select distinct(fmasterid),fseqid from " + view + " where fgrpid=" + fmid + " order by fseqid";

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {

                    result = "";

                    result = row["fmasterid"].ToString();

                    retstring = "" + retstring + "" + cond + "fmasterid=" + result + "";
                    cond = " or ";

                }

                if (retstring != "")
                {
                    retstring = "fmasterid=" + fmid + " or " + retstring + "";
                }

                else
                {
                    retstring = "fmasterid=" + fmid + "";
                }

                return retstring;
            }

            catch { return retstring; }
        }

        public bool UpdateAccountsSequence(int seqno, int fmid,String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM " + table + " where fseqid >=" + seqno + " and fmasterid!=" + fmid + ") UPDATE seq SET fseqid = " + seqno + "+row_num;";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                MessageBox.Show("" + E);

                return false;

            }
        }
        public int GetDefAccUsingMasterid(String mid,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fdefaultacc from " + table + " where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public int GetSeqid(String mid,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fseqid from " + table + " where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int GetPropertyMasteridForMasterindex(int mid, int masterindex)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fmasterid from fl_customerpropertyy where fmid=" + mid + " and fmasterindex=" + masterindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public bool SetCustomTableDtype(String colname, String dtype,String table)
        {
            

            try
            {
                bool chkflg = false;

                if (dtype == "Text")
                {

                    chkflg = AlterCustomTableDtype(colname, "varchar(200)", table);
                    return chkflg;

                }

                else if (dtype == "Number")
                {
                    chkflg = AlterCustomTableDtype(colname, "int", table);
                    return chkflg;

                }

                else if (dtype == "Decimal")
                {
                    chkflg = AlterCustomTableDtype(colname, "float", table);
                    return chkflg;

                }

                else if (dtype == "Multiline Text")
                {
                    chkflg = AlterCustomTableDtype(colname, "varchar(max)", table);
                    return chkflg;

                }

                else if (dtype == "Combobox")
                {
                    chkflg = AlterCustomTableDtype(colname, "int", table);
                    return chkflg;

                }

                else if ((dtype == "Date") || (dtype == "Masked Date"))
                {
                    chkflg = AlterCustomTableDtype(colname, "Date", table);
                    return chkflg;

                }

                return false;

            }

            catch (Exception E)
            {

                return false;
            }

        }
        public bool AlterCustomTableDtype(String colname, String dtype, String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "ALTER TABLE " + table + " ALTER COLUMN " + colname + " " + dtype + ";";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);
              
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();


                return false;

            }
        }
        public String GetAccountTitle(String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fTitle from " + table + " where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result.ToString();

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }

        public int IsMasterCustomFieldIdExist(int mid, String table)
        {

            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select count(fcustomid) from " + table + " where fcustomid=" + mid +"", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        
                        result = reader.GetInt32(0);

                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int IsMasterHeaderIdExist(int mid, String table)
        {

            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select count(fheaderid) from " + table + " where fheaderid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt32(0);

                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int IsMasterAttachIdExist(int mid, String table)
        {

            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select count(fattid) from " + table + " where fattid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt32(0);

                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public int Dontrefreshprintname(String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select DontrefreshDescAccMaster from " + table + " where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public String CheckDuplicateCode(String code, int mid, String Storeproc)
        {

            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", code);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;
            }
            catch (Exception E)
            {
                con.Close();

                return "Y";

            }
        }
        public String CheckDuplicate(String name, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }


        }
       

        public void LoadTree(TreeView tree,String table)
        {


            String result = "";
            try
            {

                try
                {

                    tree.Nodes.Clear();
                }
                catch { }

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select * from " + table + " where fIsGrp=1 order by fseqid asc", con);

                da.Fill(_acountsTb);


                con.Close();




            }

            catch (Exception E)
            {
                con.Close();



            }


            PopulateTreeView(-1, null, tree);

            tree.ExpandAll();

            _acountsTb.Rows.Clear();





        }

        public void PopulateTreeView(int parentId, TreeNode parentNode, TreeView tree_accounts)
        {

            try
            {


                TreeNode childNode;
                String isgrp = "";

                foreach (DataRow dr in _acountsTb.Select("fgrpid=" + parentId))
                {
                    TreeNode t = new TreeNode();
                    t.Text = dr["fname"].ToString();
                    t.Name = dr["fmasterid"].ToString();
                    t.Tag = _acountsTb.Rows.IndexOf(dr);
                    isgrp = dr["fIsGrp"].ToString();
                    if (parentNode == null)
                    {
                        tree_accounts.Nodes.Add(t);
                        childNode = t;

                        if (isgrp == "1")
                        {
                            t.ImageIndex = 0;
                            t.SelectedImageIndex = 0;
                        }

                    }
                    else
                    {
                        parentNode.Nodes.Add(t);
                        childNode = t;
                        if (isgrp == "1")
                        {
                            t.ImageIndex = 0;
                            t.SelectedImageIndex = 0;
                        }

                    }
                    PopulateTreeView(Convert.ToInt32(dr["fmasterid"].ToString()), childNode, tree_accounts);
                }

            }
            catch { }
        }
        public bool GetImage(PictureBox image,String colname,String table,String mid,byte[] picdef)
        {

            String sqlqry = "";
        

            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);




                sqlqry = "select " + colname + " from " + table + " where fattid=" + mid +"";



                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        byte[] img = (byte[])(reader[0]);

                        if (img == null)
                            image.Image = null;

                        {

                            image.Image = Manishee.Properties.Resources.pictures;
                            Image fimg = ConvertByteToImage(img);
                            image.Image = fimg;
                            image.SizeMode = PictureBoxSizeMode.StretchImage;
                          //  image.Tag = tag;

                          if (img.Length == picdef .Length )
                          {

                              image.Tag = 0;

                              image.Image = Manishee.Properties.Resources.pictures;
                              
                              
                          }

                          else
                          {
                              image.Tag = 1;
                          }



                        }


                    }
                }




                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool LoadCity(ComboBox cmb)
        {
                       
                
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_citymastersearch order by name", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.DisplayMember = "name";
                    cmb.ValueMember = "id";

                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return false ;

                }

            
        }

        public bool ListCustomCombobox(ComboBox cmb,int columnindex,String masterindex)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select fname,fmasterid from fl_customcombobox where (fcolumnindex='" + columnindex + "' and fmasterindex='" + masterindex + "' and fview<>'Hidden') or fmasterid=0", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool Loadcostcenter(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

              //  int srch = icostcenter.CostcenterSearch();

                int srch = AccountSearch("CostcenterSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }



                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_costcentermaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

       public  bool Textboxempty(String text)
       {

           try {

               if (String.IsNullOrEmpty(text))
               {

                   return true;
                                      
               }

               else
               {

                   return false;
               }

              
           }

             catch (Exception E)
            {
                
                return false;

            }

       }
       
        public bool Loadpaymentterms(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_paymentterms order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool Loadaccountgroup(ComboBox cmb, String view, String storeprocsearch)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storeprocsearch + "");

                String srrchfld="";

                if (srch ==0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


             //   String sql = "select " + srrchfld + ",id from flview_accountgroupsearch order by " + srrchfld + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",id from " + view + " order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = ""+ srrchfld +"";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadGeneralGroup(ComboBox cmb,String storeproc,String view)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch(storeproc);

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


                //   String sql = "select " + srrchfld + ",id from flview_accountgroupsearch order by " + srrchfld + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",id from " + view + " order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadaccountmasterByName(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }


                //   String sql = "select " + srrchfld + ",id from flview_accountgroupsearch order by " + srrchfld + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                
                
                cmb.DataSource = dt;

                
                cmb.ValueMember = "mid";
                cmb.DisplayMember = "" + srrchfld + "";
                cmb.SelectedValue = 0;
                

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadaccountmasterByCode(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


                //   String sql = "select " + srrchfld + ",id from flview_accountgroupsearch order by " + srrchfld + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                String sql = "";

                sql = "select Code,mid from flview_accountmaster order by Code";

                SqlDataAdapter da = new SqlDataAdapter("select Code,mid from flview_accountmaster order by Code,mid", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "Code";
                cmb.ValueMember = "mid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }
        public bool Loadshipto(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("ShiptoSearch");

                String sql = "";

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }


                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                sql = "select " + srrchfld + ",id from flview_shiptosearch order by " + srrchfld + "";

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",id from flview_shiptosearch order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "id";
                //cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public byte[] ConvertImageToBytes(Image Img)
        {



            using(MemoryStream ms = new MemoryStream ())
            {
                Img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public Image ConvertByteToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);

            }

        }

        public bool ValidateEmail(String emailinput,TextBox emaill)
        {
            try
            {

                string email = emailinput;
                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(email);
                if (match.Success)
                {
                    return true;
                }

                else
                {
                    //MessageBox.Show("Invalid Email", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //emaill.Focus();
                    return false;

                }

            }
            catch { return false; }

        }

        public bool LoadState(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_statemastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadCountry(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_countrymastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue =1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool Loadaccountype(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_accountypesearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadFinancialYear(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_financialYearmastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool Loadbusinesstype(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_businesstypemastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool Loadtaxpayer(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_taxpayermastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public String Settingvalue(String value,String FirstString)
        {
            try
            {

                
                String middle = "";
                String LastString = ",";

                string FinalString;
                //09092023
                int chkpos = value.IndexOf(FirstString);
                String chkposstring = value.Substring(chkpos);
                //09092023

                int Pos1 = value.IndexOf(FirstString) + FirstString.Length;
                middle = value.Substring(Pos1);

                // MessageBox.Show(middle);


                int Pos2 = middle.IndexOf(LastString);
                FinalString = value.Substring(Pos1, Pos2);

                return FinalString;
            }

            catch (Exception E)
            {
                return "";
            }
        }

        public String SettingvalueDouble(String value, String FirstString)
        {
            try
            {


                String middle = "";
                String LastString = ",,";

                string FinalString;
                int Pos1 = value.IndexOf(FirstString) + FirstString.Length;
                middle = value.Substring(Pos1);

                // MessageBox.Show(middle);


                int Pos2 = middle.IndexOf(LastString);
                FinalString = value.Substring(Pos1, Pos2);

                return FinalString;
            }

            catch (Exception E)
            {
                return "";
            }
        }

        public void GetDecimal(String amt,TextBox amount,int currid)
        {
            String zero = "0";
            String outputzero = "";

            int dec = GetAccountDecimal(currid);

            for (int i = 1; i <= dec; i++)
            {
                outputzero = outputzero + zero;
                
            }
                                   

            try
            {
                String val = "";
                Double vall=0;

                val  = String.Format(new CultureInfo("en-IN", false), "{0:#,0." + outputzero +"}", Convert.ToDouble(amt));

                try
                {
                    

                    vall = Double.Parse(val);

                    if (vall!=0)
                    {
                        amount.Text = val;
                    }

                    else
                    {
                        amount.Text = "";
                    }

                }
                catch (Exception E)
                {
                    vall = 0;
                }
               
            }


            catch (Exception E)
            {
                amount.Text = "";

            }


        }

        public void FormatInteger(TextBox txtbox)
        {
            try
            {

                int parsedValue;

                if (!int.TryParse(txtbox.Text, out parsedValue))
                {
                    txtbox.Text = "";
                }
            }
            catch { }

        }

        public int GetStateUsingCity(String city)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT fstate from fl_city where fmasterid='"+ city +"'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int GetMasterIdUsingName(String name,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT fmasterid from " + table + " where fname='" + name + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public int GetCreditDays(String payterms)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fcreditdays from fl_paymentterms where fmasterid='" + payterms + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public int GetGroupIDUsingMid(String mid,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fgrpid from " + table + " where fmasterid='" + mid + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public String GetSortType(String mid,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fsortgroup from " + table + " where fmid='" + mid + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }

        public int GetGroupCountForSorting(String grpid,String view)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select count(mid) from " + view + " where mid<>0 and grpid=" + grpid + " and GrpChk=1", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public int GetGroupItemCount(String mid,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("WITH cte AS(SELECT [fmasterid],[fgrpid],[fname],[fseqid],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] = " + mid + " UNION ALL SELECT i.[fmasterid],i.[fgrpid],i.[fname],i.[fseqid],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid]) SELECT count([fMasterId])FROM cte", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        public String GetMasterCustomField(String columnname,String table)
        {


            //fl_customermastersettings
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString (0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }

        public int GetMasterCustomFieldInteger(String columnname,String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from fl_customermastersettings where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }
        

        public int GetStatusUsingId(int acc)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fstatus from dbo.fl_customermaster where fmasterid=" + acc + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        public bool UpdateSettings(String sqlqry)
        {

            



            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);
                                          
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool UpdateCustomColumnUsingId(int id, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, String table)
        {


            String sqlqry = "";

            sqlqry = "update " + table + " set fcustom1='" + fcustom1 + "',fcustom2='" + fcustom2 + "',fcustom3='" + fcustom3 + "',fcustom4='" + fcustom4 + "',fcustom5='" + fcustom5 + "',fcustom6='" + fcustom6 + "',fcustom7='" + fcustom7 + "',fcustom8='" + fcustom8 + "',fcustom9='" + fcustom9 + "',fcustom10='" + fcustom10 + "' where fcustomid=" + id + "";


            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool UpdateAccountCustomTable(String sqlqry)
        {





            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool UpdateInactive(String mid, int stat, String table)
        {


            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                sqlqry = "update " + table + " set fstatus=" + stat + " where fheaderid in (" + mid + ")";

                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool Insertcustomcombobox(String columnindex,String masterindex,DataGridView dgv)
        {
            
            try

            {
                
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                for (int x = 0; x < dgv.Rows.Count - 1; x++)
                {
                    String sqlqry = "";
                    String sno = "";
                    String name = "";
                    String view = "";
                    String mid = "";

                    sno = dgv.Rows[x].Cells[0].Value.ToString().Trim ();

                    try
                    {
                        name = dgv.Rows[x].Cells[1].Value.ToString().Trim();
                    }

                    catch (Exception E)
                    {
                        name = "";
                    }

                   
                    view = dgv.Rows[x].Cells[2].Value.ToString().Trim ();

                    try
                    {

                        mid = dgv.Rows[x].Cells[3].Value.ToString().Trim();
                    }

                    catch (Exception E)
                    {
                        mid = "";
                    }


                    if ((mid == "") && (name!=""))
                    {

                        sqlqry = "insert fl_customcombobox (fmasterid,fseqid,fname,fview,fcolumnindex,fmasterindex,fother1,fother2,fother3) values ((Select isnull(max(fmasterid),0)+1 from fl_customcombobox)," + sno +",'" + name + "','" + view + "','" + columnindex + "','" + masterindex + "','','','')";

                    }

                    else if ((mid != "") && (name!=""))
                    {
                        sqlqry = "update fl_customcombobox set fseqid=" + sno + ",fname='" + name + "',fview='" + view + "',fcolumnindex='" + columnindex + "',fmasterindex='" + masterindex + "' where fmasterid=" + mid + "";

                    }

                    else if ((mid != "") && (name == ""))
                    {

                        sqlqry = "update fl_customcombobox set fseqid=" + sno + ",fname='" + name + "',fview='" + view + "',fcolumnindex='" + columnindex + "',fmasterindex='" + masterindex + "' where fmasterid=" + mid + "";

                    }


                    else if ((mid == "") && (name == ""))
                    {
                        return true;
                    }

                    SqlCommand cmd = new SqlCommand(sqlqry, con);
                    cmd.ExecuteNonQuery();
                }

                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

         public bool Loadcustomcombobox(DataGridView dgv)
        {
            try
            {
                dgv.Rows.Clear();

                for (int i = 0; i <= 14; i++)
                {

                    var row = new DataGridViewRow();

                    dgv.Rows.Add(row);

                    dgv.Rows[i].Cells[0].Value = (i + 1).ToString();

                    dgv.Rows[i].Cells[1].Value = "";

                    dgv.Rows[i].Cells[2].Value = "Normal";

                    dgv.Rows[i].Cells[3].Value = "";

                }

                return true;
            }

            catch (Exception E)
            {
                

                return false;

            }

        }


        public bool Getcustomcombobox(String columnindex, String masterindex, DataGridView dgv)
        {
            
            try
            {

                String sno = "";
                String name = "";
                String view = "";
                String mid = "";


                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fseqid,fname,fview,fcolumnindex,fmasterindex from fl_customcombobox where fcolumnindex='" + columnindex + "' and fmasterindex='" + masterindex + "' order by fseqid", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                for (int x = 0; x < dt.Rows.Count; x++)
                {


                    sno = dt.Rows[x]["fseqid"].ToString ();
                    name = dt.Rows[x]["fname"].ToString();
                    view = dt.Rows[x]["fview"].ToString();
                    mid = dt.Rows[x]["fmasterid"].ToString();


                    dgv.Rows[x].Cells[0].Value = sno;
                    dgv.Rows[x].Cells[1].Value = name;
                    dgv.Rows[x].Cells[2].Value = view;
                    dgv.Rows[x].Cells[3].Value = mid;
                    
                    //mid = row["fmasterid"].ToString();
                    //name = row["fname"].ToString();
                    //view = row["fview"].ToString();


                    

                }

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }

        public int GetAccountDecimal(int currid)
        {



            try
            {
                
                
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetAccDecimal]";
                cmd.Parameters.AddWithValue("@currid", currid);


                cmd.Parameters.Add("@currdec", SqlDbType.Int);
                cmd.Parameters["@currdec"].Direction = ParameterDirection.Output;
                           
                cmd.ExecuteNonQuery();



                int fcurrdec = (int)cmd.Parameters["@currdec"].Value;
               


                con.Close();

                return fcurrdec;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return 0;

            }

        }

        public String GetAttachmentCustomization(TabPage tab_attachment)
        {
            try
            {
                String visiblechk = "";

                int lblx = 20;
                int lbly = 15;

                int txtx = 150;
                int txty = 10;

                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";
                    
                    colname = GetMasterCustomField("fimage" + (i + 1) + "Text",frm_accountsearch.instance.master_mastersettings);
                    filedview = GetMasterCustomField("fimage" + (i + 1) + "View",frm_accountsearch.instance.master_mastersettings);

                    if ((colname != "") && (filedview != "Hidden"))
                    {

                        visiblechk = "Yes";

                        Label l = new Label();

                        l.Name = "lfimage" + (i + 1) + "";

                        l.Text = colname.Trim();

                        l.Width = 130;

                        l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        l.ForeColor = Color.WhiteSmoke;

                        l.Location = new Point(lblx, lbly);

                        if (filedview == "Hidden")
                        {
                            l.Visible = false;
                        }

                        tab_attachment.Controls.Add(l);

                        if (filedview != "Hidden")
                        {
                            lblx = lblx + 355;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 230;
                            }
                        }

                        


                        PictureBox a = new PictureBox();

                        a.Name = "fimage" + (i + 1) + "";

                        a.Location = new Point(txtx, txty);

                        a.Width = 220;
                        a.Height = 150;
                        a.Tag = "0";

                        a.Image = Manishee.Properties.Resources.pictures;
                        a.SizeMode = PictureBoxSizeMode.StretchImage;
                        

                        if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                        {
                            a.Enabled = false;
                        }

                        Button b = new Button();
                        b.Name = "fimageremove" + (i + 1) + "";
                        b.Location = new Point(txtx, txty+160);
                        b.BackColor = Color.White;
                        b.ForeColor = Color.Black;
                        b.Text = "Remove";

                        Button c = new Button();
                        c.Name = "fimagezoom" + (i + 1) + "";
                        c.Location = new Point(txtx + 80, txty + 160);
                        c.BackColor = Color.White;
                        c.ForeColor = Color.Black;
                        c.Text = "Zoom";

                        Button d = new Button();
                        d.Name = "fimagedownload" + (i + 1) + "";
                        d.Location = new Point(txtx + 160, txty + 160);
                        d.BackColor = Color.White;
                        d.ForeColor = Color.Black;
                        d.Text = "Download";

                        a.DoubleClick += delegate
                               {
                                   OpenFileDialog open = new OpenFileDialog();
                                   // image filters  
                                   open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
                                   if (open.ShowDialog() == DialogResult.OK)
                                   {
                                       // display image in picture box  
                                       a.Image = new Bitmap(open.FileName);
                                       a.Tag = "1";
                                       // image file path  

                                   }  
                               };

                        b.Click += delegate
                        {

                            a.Image = Manishee.Properties.Resources.pictures;
                            a.Tag = "0";

                        };

                        c.Click += delegate
                        {

                            frm_picturezoom frm = new frm_picturezoom(a);
                            frm.StartPosition = FormStartPosition.CenterParent;
                            frm.ShowDialog();

                        };

                        d.Click += delegate
                        {
                            String dir = "";

                            dir = getreg.GetRegistryName("AttachmentDirectory");

                         //  MessageBox.Show("" + dir +"" + a.Name + ".jpeg");
                          

                           try
                           {
                               MemoryStream ms;
                               ms = new MemoryStream();
                               Bitmap bmp = new Bitmap(a.Image);

                               String nmm = frm_account_master.instance.refname.Text;
                               
                               bmp.Save("" + dir + "" + nmm +"" + a.Name + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

                             //  frm_accountsearch.instance.Commid.SelectedValue = mid;

                             
                             MessageBox.Show("File Downloaded to " + dir + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                           }
                           catch (Exception E)
                           { }

                        };


                        if (filedview == "Hidden")
                        {
                            a.Visible = false;
                            b.Visible = false;
                            c.Visible = false;
                            d.Visible = false;
                        }

                        tab_attachment.Controls.Add(a);
                        tab_attachment.Controls.Add(b);
                        tab_attachment.Controls.Add(c);
                        tab_attachment.Controls.Add(d);

                        if (filedview != "Hidden")
                        {

                            txtx = txtx + 355;

                            if (txtx < 1141)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 230;
                            }
                        }

                        


                    }
                    
                }

                return visiblechk;

            }

            catch (Exception E)
            {
                return "";
            }

        }
        public String GetCustomization(TabPage tab_custom)
        {
            try
            {
                String visiblechk = "";

                int lblx = 20;
                int lbly = 15;

                int txtx = 150;
                int txty = 10;

                for (int i = 0; i <= 9; i++)
                {
                    String colname = "";
                    String filedview = "";
                    String dtype = "";
                    colname = GetMasterCustomField("fcustom" + (i + 1) + "Text", frm_accountsearch.instance.master_mastersettings);
                    filedview = GetMasterCustomField("fcustom" + (i + 1) + "View", frm_accountsearch.instance.master_mastersettings);
                    dtype = GetMasterCustomField("fcustom" + (i + 1) + "dtype", frm_accountsearch.instance.master_mastersettings);

                    if ((colname != ""))
                    {
                        visiblechk = "Yes";
                        if ((dtype == "Text") || (dtype == "Number") || (dtype == "Decimal"))
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {

                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }

                            

                            TextBox a = new TextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.MaxLength = 100;

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            if (dtype == "Number")
                            {

                                a.TextChanged += delegate
                                {
                                    FormatInteger(a);
                                };
                            }

                            if (dtype == "Decimal")
                            {

                                a.Leave += delegate
                                {
                                    GetDecimal(a.Text, a, 1);
                                };
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {

                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }

                            


                        }

                        // combobox

                        if (dtype == "Combobox")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {

                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }

                            


                            ComboBox a = new ComboBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.AutoCompleteSource = AutoCompleteSource.ListItems;

                            a.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                            ListCustomCombobox(a, (i + 1), "1");

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }

                            
                        }

//combobox


// Multi Line Text box

                        else if (dtype == "Multiline Text")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }

                            


                            RichTextBox a = new RichTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.MaxLength = 1000;

                            a.Width = 213;
                            a.Height = 60;



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }

                            
                        }


//Multi line text box


//Date
                        else if (dtype == "Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;


                            

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {

                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }


                            


                            DateTimePicker a = new DateTimePicker();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;

                            a.Format = DateTimePickerFormat.Custom;
                            a.CustomFormat = "dd/MM/yyyy";

                            
                           

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {

                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }

                            
                        }

                        //Date

    //Image


                        else if (dtype == "Image")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;




                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {

                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }

                            

                            PictureBox a = new PictureBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;

                            



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }

                            
                        }




//Image

//Masked Date

                        else if (dtype == "Masked Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            
                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(l);

                            if (filedview != "Hidden")
                            {

                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 70;
                                }
                            }

                            

                            MaskedTextBox  a = new MaskedTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;
                            //a.Mask = "00/00/0000";//ori07092023

                            a.Mask = "00-00-0000";

                            a.Leave += delegate
                            {
                                bool maskchk = ValidateMaskDate(a);
                            };



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            //07092023
                            if (filedview == "Hidden")
                            {
                                l.Visible = false;
                            }
                            //07092023

                            tab_custom.Controls.Add(a);

                            if (filedview != "Hidden")
                            {

                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 70;
                                }
                            }


                            
                        }

    // Masked Date



                    }

                }


                return visiblechk;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);
                return "";
            }


        }

       
        public byte[] ImageToStream(PictureBox picbox)
        {

            MemoryStream ms;
            byte[] photo_aray=null;
                        
       // tryagain:
            try
            {
                ms = new MemoryStream();
                Bitmap bmp = new Bitmap(picbox.Image);
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
              //  cmd.Parameters.AddWithValue("@photo", photo_aray);
                return photo_aray;
            }
            catch (Exception ex)
            {
                picbox.Image = Manishee.Properties.Resources.Logo;
                ms = new MemoryStream();
                Bitmap bmp = new Bitmap(picbox.Image);
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
               
                return photo_aray;
                //goto tryagain;
            }

           
        }


        public bool ValidateMaskDate(MaskedTextBox ms)
        {
            try
            {

                String mt = "";

                mt = ms.Text;

                String dd = "";
                String mm = "";
                String yyyy = "";
                String sep = "/";
                String dt = "";

                dd = mt.Substring(0, 2);
                mm = mt.Substring(3, 2);
                yyyy = mt.Substring(6, 4);

                dt = "" + yyyy + "/" + mm + "/" + dd + "";



                DateTime dateValue;
                if (DateTime.TryParseExact(dt, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
                {
                    //Parsed Successfully 
 
                    return true;
                }

                else
                {
                    ms.Text = "";
                    return false;
                }
            }

            catch (Exception E)
            {
                ms.Text = "";
                return false;
            }

        }

        public void SetDGVGroupBold(DataGridView dgv)
        {
            try
            {

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    String currrow = "";
                    currrow = row.Cells["GrpChk"].Value.ToString();

                    if (currrow == "1")
                    {

                        row.DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);

                        
                    }

                   
                    

                    //More code here
                }


            }

            catch (Exception E)
            {
            }

        }

        public void SetDGVSelectAll(DataGridView dgv, int check, int count, int val)
        {
            try
            {

                for (int i = val; i <= count; i++)
                {

                    if (check == 1)
                    {

                        dgv.Rows[i].Cells["Sel"].Value = true;
                    }

                    else dgv.Rows[i].Cells["Sel"].Value = false;


                    
                }


            }

            catch (Exception E)
            {
            }

        }

        public bool GetDGVIsSelect(DataGridView dgv)
        {
            try
            {

                foreach (DataGridViewRow row in dgv.Rows)
                {

                    if (Convert.ToBoolean(row.Cells["Sel"].Value))
                    {
                        return true;
                    }


                    
                    
                }

                return false;
            }

            catch (Exception E)
            {
                return false;
            }

        }

        public int GetMultiGroupSelectDGV(DataGridView dgv)
        {
            int cnt = 0;
            try
            {

                cnt = 1;

                foreach (DataGridViewRow row in dgv.Rows)
                {

                    if (Convert.ToBoolean(row.Cells["Sel"].Value))
                    {
                        
                        String gchk = row.Cells["GrpChk"].Value.ToString();
                        
                        if (gchk=="1")
                        {
                            cnt = cnt + 1;
                        }


                    }

                    
                }

                return cnt;
            }

            catch (Exception E)
            {
                return cnt;
            }

        }

        public bool GetDGVIsSelectGroupOrNode(DataGridView dgv)
        {
            try
            {
                String isgrp = "";
                String isnode = "";

                foreach (DataGridViewRow row in dgv.Rows)
                {
                   

                    if (Convert.ToBoolean(row.Cells["Sel"].Value))
                    {
                        String chk = "";

                        chk = row.Cells["GrpChk"].Value.ToString();

                        if (chk == "1")
                        {
                            isgrp = "Y";
                        }

                        else
                        {
                            isnode = "Y";
                        }

                        if ((isgrp =="Y") && (isnode =="Y"))
                        {
                            return true;

                        }



                    }




                }

                return false;
            }

            catch (Exception E)
            {
                return false;
            }

        }

        public String GetDGVIsSelectedItem(DataGridView dgv)
        {
            String selnodes = "";
            try
            {
                             
              foreach (DataGridViewRow row in dgv.Rows)
                {


                    if (Convert.ToBoolean(row.Cells["Sel"].Value))
                    {
                        String chk = "";

                        chk = row.Cells["mid"].Value.ToString();

                        selnodes = ""+selnodes+"" + chk + ",";
                        



                    }




                }

                return selnodes;
            }

            catch (Exception E)
            {
                return selnodes;
            }

        }
        public String GetExtraColumnData(int mid, String column,String table)
        {

            String result = "";
            try
            {
                con = connget.Getcompanyconnection();



                String sql = "select " + column + " from " + table + " where fcustomid=" + mid + "";



                SqlCommand command = new SqlCommand("select " + column + " from " + table + " where fcustomid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String name = reader.GetDataTypeName(0);

                        if ((name == "varchar") || (name == "nvarchar"))
                        {
                            result = reader.GetString(0);
                            return result;
                        }

                        else if (name == "int")
                        {
                            result = reader.GetInt32(0).ToString();
                            return result;
                        }

                        else if (name == "float")
                        {
                            result = reader.GetDouble(0).ToString();
                            return result;
                        }

                        else if (name == "date")
                        {
                           // result = reader.GetDateTime(0).ToString();
                            
                            //return resultdt.ToString();

                            return "";
                        }

                        else
                        {
                            return result;
                        }

                        //  result = reader.GetDateTime(0);
                      //  con.Close();
                        //return result;

                    }

                    else
                    {
                        con.Close();

                        return result;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return result;
            }

        }

        public String GetExtraColumnDataDate(int mid, String column, String table)
        {

            String result = "";
            try
            {
                con = connget.Getcompanyconnection();



                String sql = "select (select convert(varchar, " + column + ", 103)) from " + table + " where fcustomid=" + mid + "";



                SqlCommand command = new SqlCommand("select (select convert(varchar, " + column + ", 103)) from " + table + " where fcustomid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {




                        result = reader.GetString(0);
                            
                            return result;
                        

                        //  result = reader.GetDateTime(0);
                       // con.Close();
                        

                    }

                    else
                    {
                        con.Close();

                        return result;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return result;
            }

        }

        public bool LoadDGVAccountMaster(DataGridViewComboBoxColumn cmb_accountmaster)
        {
            try
            {
                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select mid, " + srrchfld + " from flview_accountmaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb_accountmaster.DataSource = dt;

                cmb_accountmaster.DisplayMember = "" + srrchfld + "";

                cmb_accountmaster.ValueMember = "mid";

               
                con.Close();

                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }




        public bool LoadDGVCostCenter(DataGridViewComboBoxColumn cmb_costcentermaster)
        {
            try
            {
                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CostcenterSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select mid," + srrchfld + " from flview_costcentermaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb_costcentermaster.DataSource = dt;

                cmb_costcentermaster.DisplayMember = "" + srrchfld + "";

                cmb_costcentermaster.ValueMember = "mid";




                con.Close();

                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }



        public bool LoadProduct(ComboBox cmb)
        {




            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("ProductSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_productmaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public String GetDecimalDGV(int currid)
        {
            String zero = "0";
            String outputzero = "";
           
            try
            {
              

                int dec = GetAccountDecimal(currid);

                for (int i = 1; i <= dec; i++)
                {
                    outputzero = outputzero + zero;

                }

                return outputzero;
            }
            catch
            {
                outputzero = "";
                return outputzero;
            }
           
        }





        public String LoadDecimalDGV(String amt, String outputzero)
        {
            String amount = "";
            try
            {
                String val = "";
                Double vall = 0;

                val = String.Format(new CultureInfo("en-IN", false), "{0:#,0." + outputzero + "}", Convert.ToDouble(amt));

                try
                {


                    vall = Double.Parse(val);

                    if (vall != 0)
                    {
                        amount = val;
                        return amount;
                    }

                    else
                    {
                        amount = "";
                        return amount;
                    }



                }
                catch (Exception E)
                {
                    vall = 0;
                    amount = "";
                    return amount;
                }

            }


            catch (Exception E)
            {
                amount = "";
                return amount;

            }
        }




        public void GetDecimalForUnitConversion(String amt, TextBox amount)
        {
            
            try
            {
                String val = "";
                Double vall = 0;

                val = String.Format(new CultureInfo("en-IN", false), "{0:#,0.00}", Convert.ToDouble(amt));

                try
                {


                    vall = Double.Parse(val);

                    if (vall != 0)
                    {
                        amount.Text = val;
                    }

                    else
                    {
                        amount.Text = "";
                    }

                }
                catch (Exception E)
                {
                    vall = 0;
                }

            }


            catch (Exception E)
            {
                amount.Text = "";

            }


        }



        public int UpdateAPMasterSettings(String srate1, String srate2, String srate3, String srate4, String srate5, String srate6, String srate7, String srate8, String srate9, String brate1, String brate2, String brate3, String brate4, String brate5, String brate6, String brate7, String brate8, String brate9, int active)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_mastersettings set frate1='" + srate1 + "',frate2='" + srate2 + "',frate3='" + srate3 + "',frate4='" + srate4 + "',frate5='" + srate5 + "',frate6='" + srate6 + "',frate7='" + srate7 + "',frate8='" + srate8 + "',frate9='" + srate9 + "',frate10='" + brate1 + "',frate11='" + brate2 + "',frate12='" + brate3 + "',frate13='" + brate4 + "',frate14='" + brate5 + "',frate15='" + brate6 + "',frate16='" + brate7 + "',frate17='" + brate8 + "',frate18='" + brate9 + "',fisenable="+active+" where fmasterid=0", con);

                command.ExecuteNonQuery();

                con.Close();

                return 1;
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public void GetDGVNamesForRateMaster(DataGridView dgv_selling, DataGridView dgv_buying)
        {
            String rate1 = "";
            String rate2 = "";
            String rate3 = "";
            String rate4 = "";
            String rate5 = "";
            String rate6 = "";
            String rate7 = "";
            String rate8 = "";
            String rate9 = "";
            String rate10 = "";
            String rate11 = "";
            String rate12 = "";
            String rate13 = "";
            String rate14 = "";
            String rate15 = "";
            String rate16 = "";
            String rate17 = "";
            String rate18 = "";

            int enable = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,frate9,frate10,frate11,frate12,frate13,frate14,frate15,frate16,frate17,frate18,fisenable from fl_mastersettings where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        rate1 = reader.GetString(0);
                        rate2 = reader.GetString(1);
                        rate3 = reader.GetString(2);
                        rate4 = reader.GetString(3);
                        rate5 = reader.GetString(4);
                        rate6 = reader.GetString(5);
                        rate7 = reader.GetString(6);
                        rate8 = reader.GetString(7);
                        rate9 = reader.GetString(8);
                        rate10 = reader.GetString(9);
                        rate11 = reader.GetString(10);
                        rate12 = reader.GetString(11);
                        rate13 = reader.GetString(12);
                        rate14 = reader.GetString(13);
                        rate15 = reader.GetString(14);
                        rate16 = reader.GetString(15);
                        rate17 = reader.GetString(16);
                        rate18 = reader.GetString(17);

                        enable = reader.GetInt32(18);

                        if (enable == 1)
                        {
                            if (rate1 != "")
                            {
                                dgv_selling.Columns[2].HeaderText = rate1;//dgv_selling_rate column name="selling rate"
                            }

                            if (rate2 != "")
                            {
                                dgv_selling.Columns[3].HeaderText = rate2;
                            }

                            if (rate3 != "")
                            {
                                dgv_selling.Columns[4].HeaderText = rate3;
                            }

                            if (rate4 != "")
                            {
                                dgv_selling.Columns[5].HeaderText = rate4;
                            }

                            if (rate5 != "")
                            {
                                dgv_selling.Columns[6].HeaderText = rate5;
                            }

                            if (rate6 != "")
                            {
                                dgv_selling.Columns[7].HeaderText = rate6;
                            }

                            if (rate7 != "")
                            {
                                dgv_selling.Columns[8].HeaderText = rate7;
                            }

                            if (rate8 != "")
                            {
                                dgv_selling.Columns[9].HeaderText = rate8;
                            }

                            if (rate9 != "")
                            {
                                dgv_selling.Columns[10].HeaderText = rate9;
                            }

                            //buying selling rate
                            if (rate10 != "")
                            {
                                dgv_buying.Columns[2].HeaderText = rate10;
                            }

                            if (rate11 != "")
                            {
                                dgv_buying.Columns[3].HeaderText = rate11;
                            }

                            if (rate12 != "")
                            {
                                dgv_buying.Columns[4].HeaderText = rate12;
                            }

                            if (rate13 != "")
                            {
                                dgv_buying.Columns[5].HeaderText = rate13;
                            }

                            if (rate14 != "")
                            {
                                dgv_buying.Columns[6].HeaderText = rate14;
                            }

                            if (rate15 != "")
                            {
                                dgv_buying.Columns[7].HeaderText = rate15;
                            }

                            if (rate16 != "")
                            {
                                dgv_buying.Columns[8].HeaderText = rate16;
                            }

                            if (rate17 != "")
                            {
                                dgv_buying.Columns[9].HeaderText = rate17;
                            }

                            if (rate18 != "")
                            {
                                dgv_buying.Columns[10].HeaderText = rate18;
                            }


                        }
                        con.Close();
                    }
                    else
                    {
                        con.Close();

                       


                    }
                }
            }
            catch
            {
                con.Close();

               
            }
        }




        public int LoadProductPageFields(TextBox srate1,TextBox srate2,TextBox srate3,TextBox srate4,TextBox srate5,TextBox srate6,TextBox srate7,TextBox srate8,TextBox srate9,TextBox brate10,TextBox brate11,TextBox brate12,TextBox brate13,TextBox brate14,TextBox brate15,TextBox brate16,TextBox brate17,TextBox brate18)
        {
            String rate1 = "";
            String rate2 = "";
            String rate3 = "";
            String rate4 = "";
            String rate5 = "";
            String rate6 = "";
            String rate7 = "";
            String rate8 = "";
            String rate9 = "";
            String rate10 = "";
            String rate11 = "";
            String rate12 = "";
            String rate13 = "";
            String rate14 = "";
            String rate15 = "";
            String rate16 = "";
            String rate17 = "";
            String rate18 = "";

            int enable = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,frate9,frate10,frate11,frate12,frate13,frate14,frate15,frate16,frate17,frate18,fisenable from fl_mastersettings where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        rate1 = reader.GetString(0);
                        rate2 = reader.GetString(1);
                        rate3 = reader.GetString(2);
                        rate4 = reader.GetString(3);
                        rate5 = reader.GetString(4);
                        rate6 = reader.GetString(5);
                        rate7 = reader.GetString(6);
                        rate8 = reader.GetString(7);
                        rate9 = reader.GetString(8);
                        rate10 = reader.GetString(9);
                        rate11 = reader.GetString(10);
                        rate12 = reader.GetString(11);
                        rate13 = reader.GetString(12);
                        rate14 = reader.GetString(13);
                        rate15 = reader.GetString(14);
                        rate16 = reader.GetString(15);
                        rate17 = reader.GetString(16);
                        rate18 = reader.GetString(17);

                        enable = reader.GetInt32(18);

                        srate1.Text = rate1;
                        srate2.Text = rate2;
                        srate3.Text = rate3;
                        srate4.Text = rate4;
                        srate5.Text = rate5;
                        srate6.Text = rate6;
                        srate7.Text = rate7;
                        srate8.Text = rate8;
                        srate9.Text = rate9;


                        brate10.Text = rate10;
                        brate11.Text = rate11;
                        brate12.Text = rate12;
                        brate13.Text = rate13;
                        brate14.Text = rate14;
                        brate15.Text = rate15;
                        brate16.Text = rate16;
                        brate17.Text = rate17;
                        brate18.Text = rate18;

                        con.Close();
                        return enable;
                    }
                    else
                    {
                        con.Close();

                        return enable;


                    }
                }
            }
            catch
            {
                con.Close();

                return enable;
            }
        }


        public bool Loadwarehouse(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("WarehouseSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_warehousemaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool LoadAccountBasedOn(int mid,ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String sql = "";

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster where GrpChk=0 and AccType=" + mid + " order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";
               
                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadCurrency(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select currid,currName from fl_currency where currid <>0 order by currName", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "currName";
                cmb.ValueMember = "currid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public void LoadConversionForCurrency(TextBox conversion, String mid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fconvrate from fl_currency where currid=" + mid + " order by currName", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = reader.GetDouble(0);
                        con.Close();
                        conversion.Text = result.ToString();

                    }
                    else
                    {
                        con.Close();
                        conversion.Text = "";
                    }
                }
            }
            catch
            {
                con.Close();
                conversion.Text = "";
            }
        }




        public String GetTransactionCustomField(String columnname, String table, int vouchertype)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fvoucherindex=" + vouchertype + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }





        public String GetTransactionCustomization(TabPage tab_custom, TabPage tab_custom1, int vouchertype, String accst)
        {
           
            try
            {
                String visiblechk = "";

                int count = 0;

                int lblx = 20;
                int lbly = 5;

                int txtx = 150;
                int txty = 5;

                for (int i = 0; i <= 29; i++)
                {


                    String colname = "";
                    String filedview = "";
                    String dtype = "";
                    
                    colname = Settingvalue(accst, "fcustom" + (i + 1) + "Text=");
                    filedview = Settingvalue(accst, "fcustom" + (i + 1) + "View=");
                    dtype = Settingvalue(accst, "fcustom" + (i + 1) + "dtype=");

                    if ((colname != ""))
                    {



                        if ((dtype == "Text") || (dtype == "Number") || (dtype == "Decimal"))
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";



                            if (colname == "Mode/Terms Of Payment")
                            {
                                colname = "M/Terms Of Pay."; 
                            }
                            if (colname == "Despatch Document No")
                            {
                                colname = "Despatch Doc No.";
                            }
                            if (colname == "Despatched Through")
                            {
                                colname = "Despatched Thr.";
                            }
                            if (colname == "Terms Of Delivery")
                            {
                                colname = "Terms Of Del.";
                            }
                            if (colname == "Other Reference(s)")
                            {
                                colname = "Other Refer.";
                            }
                            
                            l.Text = colname.Trim();

                            l.Width = 130;
                            

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            if ((filedview == "Hidden"))
                            {
                                
                                l.Visible = false;
                            }

                            

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }


                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }

                            TextBox a = new TextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.MaxLength = 100;

                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                                
                            }

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            if (dtype == "Number")
                            {

                                a.TextChanged += delegate
                                {
                                    FormatInteger(a);
                                };
                            }

                            if (dtype == "Decimal")
                            {

                                a.Leave += delegate
                                {
                                    GetDecimal(a.Text, a, 1);
                                };
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }


                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }
                            }
                        }

                        // combobox

                        if (dtype == "Combobox")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            
                            if ((filedview == "Hidden"))
                            {
                                l.Visible = false;
                            }

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }


                            ComboBox a = new ComboBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.AutoCompleteSource = AutoCompleteSource.ListItems;

                            a.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                            ListCustomComboboxVoucher(a, (i + 1), vouchertype.ToString());

                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                            }

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }


                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }
                            }
                        }

//combobox


// Multi Line Text box

                        else if (dtype == "Multiline Text")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            
                            if ((filedview == "Hidden"))
                            {
                                l.Visible = false;
                            }

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }


                            RichTextBox a = new RichTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.MaxLength = 1000;

                            a.Width = 213;
                            a.Height = 25;

                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                            }

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }

                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }
                            }
                        }


//Multi line text box


//Date
                        else if (dtype == "Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";


                           


                            l.Text = colname.Trim();

                            l.Width = 130;




                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            
                            if ((filedview == "Hidden"))
                            {
                                l.Visible = false;
                            }

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }


                            DateTimePicker a = new DateTimePicker();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 25;

                            a.Format = DateTimePickerFormat.Custom;
                            a.CustomFormat = "dd/MM/yyyy";

                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                            }


                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }


                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }
                            }
                        }

                        //Date

    //Image


                        else if (dtype == "Image")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;




                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            
                            if ((filedview == "Hidden"))
                            {
                                l.Visible = false;
                            }

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }


                            PictureBox a = new PictureBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;


                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                            }


                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }


                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }
                            }
                        }




//Image

//Masked Date

                        else if (dtype == "Masked Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            if (colname == "Delivery Note Date")
                            {
                                colname = "Delivery No Dt.";
                            }


                            l.Text = colname.Trim();

                            l.Width = 130;


                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            
                            if ((filedview == "Hidden"))
                            {
                                l.Visible = false;
                            }

                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(l);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(l);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                lblx = lblx + 360;

                                if (lblx < 741)
                                {

                                    lblx = lblx;
                                }
                                else
                                {
                                    lblx = 20;
                                    lbly = lbly + 27;
                                }
                            }


                            MaskedTextBox a = new MaskedTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;
                           

                            a.Mask = "00-00-0000";

                            if ((filedview == "Hidden"))
                            {
                                a.Visible = false;
                            }

                            a.Leave += delegate
                            {
                                bool maskchk = ValidateMaskDate(a);
                            };



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            if (count <= 14)
                            {
                                tab_custom.Controls.Add(a);
                                visiblechk = "Yes";
                            }
                            else
                            {
                                tab_custom1.Controls.Add(a);
                                visiblechk = "Morethan15";
                            }

                            if ((filedview != "Hidden"))
                            {
                                txtx = txtx + 360;

                                if (txtx < 871)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 27;
                                }


                                if (count == 14)
                                {
                                    lblx = 20;
                                    lbly = 10;

                                    txtx = 150;
                                    txty = 10;
                                }

                            }
                        }

                        // Masked Date

                        //hidden
                        if (filedview != "Hidden")
                        {
                            count = count + 1;
                        }

                        



                    }




                }


                return visiblechk;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);
                return "";
            }


        }



        public String GetTransactionAttachmentCustomization(TabPage tab_attachment, int vouchertype, String accst)
        {
            String transaction_mastersettings = "fl_salesinvoicetransactionsettings";
            try
            {
                String visiblechk = "";

                int lblx = 20;
                int lbly = 10;

                int txtx = 150;
                int txty = 5;

                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";

                    
                    colname = Settingvalue(accst, "fimage" + (i + 1) + "Text=");
                    filedview = Settingvalue(accst, "fimage" + (i + 1) + "View=");

                    if (colname != "")
                    {

                        visiblechk = "Yes";

                        Label l = new Label();

                        l.Name = "lfimage" + (i + 1) + "";

                        l.Text = colname.Trim();

                        l.Width = 130;

                        l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        l.ForeColor = Color.WhiteSmoke;

                        l.Location = new Point(lblx, lbly);

                        if (filedview == "Hidden")
                        {
                            l.Visible = false;
                        }

                        tab_attachment.Controls.Add(l);

                        if (filedview != "Hidden")
                        {

                            lblx = lblx + 355;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 75;
                            }
                        }


                        PictureBox a = new PictureBox();

                        a.Name = "fimage" + (i + 1) + "";

                        a.Location = new Point(txtx, txty);

                        a.Width = 120;
                        a.Height = 50;
                        a.Tag = "0";

                        a.Image = Manishee.Properties.Resources.pictures;
                        a.SizeMode = PictureBoxSizeMode.StretchImage;

                        
                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            Button b = new Button();
                            b.Name = "fimageremove" + (i + 1) + "";
                            b.Location = new Point(txtx - 30, txty + 50);
                            b.BackColor = Color.White;
                            b.ForeColor = Color.Black;
                            b.Text = "Remove";

                            Button c = new Button();
                            c.Name = "fimagezoom" + (i + 1) + "";
                            c.Location = new Point(txtx + 40, txty + 50);
                            c.BackColor = Color.White;
                            c.ForeColor = Color.Black;
                            c.Text = "Zoom";

                            Button d = new Button();
                            d.Name = "fimagedownload" + (i + 1) + "";
                            d.Location = new Point(txtx + 110, txty + 50);
                            d.BackColor = Color.White;
                            d.ForeColor = Color.Black;
                            d.Text = "Download";

                            a.DoubleClick += delegate
                            {
                                OpenFileDialog open = new OpenFileDialog();
                                // image filters  
                                open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
                                if (open.ShowDialog() == DialogResult.OK)
                                {
                                    // display image in picture box  
                                    a.Image = new Bitmap(open.FileName);
                                    a.Tag = "1";
                                    // image file path  

                                }
                            };

                            b.Click += delegate
                            {

                                a.Image = Manishee.Properties.Resources.pictures;
                                a.Tag = "0";

                            };

                            c.Click += delegate
                            {

                                frm_picturezoom frm = new frm_picturezoom(a);
                                frm.StartPosition = FormStartPosition.CenterParent;
                                frm.ShowDialog();

                            };

                            d.Click += delegate
                            {
                                String dir = "";

                                dir = getreg.GetRegistryName("AttachmentDirectory");

                                


                                try
                                {
                                    MemoryStream ms;
                                    ms = new MemoryStream();
                                    Bitmap bmp = new Bitmap(a.Image);

                                    String nmm = frm_account_master.instance.refname.Text;

                                    bmp.Save("" + dir + "" + nmm + "" + a.Name + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

                                    


                                    MessageBox.Show("File Downloaded to " + dir + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                catch (Exception E)
                                { }

                            };


                            tab_attachment.Controls.Add(a);
                            tab_attachment.Controls.Add(b);
                            tab_attachment.Controls.Add(c);
                            tab_attachment.Controls.Add(d);

                            if (filedview == "Hidden")
                            {
                                a.Visible = false;
                                b.Visible = false;
                                c.Visible = false;
                                d.Visible = false;
                            }
                            if (filedview != "Hidden")
                            {
                                txtx = txtx + 355;

                                if (txtx < 1141)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 150;
                                    txty = txty + 75;
                                }

                            }


                    }

                }

                return visiblechk;

            }

            catch (Exception E)
            {
                return "";
            }

        }




        public bool GetTransactioncustomcombobox(String columnindex, String voucherindex, DataGridView dgv, String table)
        {

            try
            {

                String sno = "";
                String name = "";
                String view = "";
                String mid = "";


                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fseqid,fname,fview,fcolumnindex,fvoucherindex from " + table + " where fcolumnindex='" + columnindex + "' and fvoucherindex='" + voucherindex + "' order by fseqid", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                for (int x = 0; x < dt.Rows.Count; x++)
                {


                    sno = dt.Rows[x]["fseqid"].ToString();
                    name = dt.Rows[x]["fname"].ToString();
                    view = dt.Rows[x]["fview"].ToString();
                    mid = dt.Rows[x]["fmasterid"].ToString();


                    dgv.Rows[x].Cells[0].Value = sno;
                    dgv.Rows[x].Cells[1].Value = name;
                    dgv.Rows[x].Cells[2].Value = view;
                    dgv.Rows[x].Cells[3].Value = mid;

                    

                }

                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public bool Insertcustomcomboboxvoucher(String columnindex, String voucherindex, DataGridView dgv, String table)
        {

            try
            {

                con = connget.Getcompanyconnection();

                

                for (int x = 0; x < dgv.Rows.Count - 1; x++)
                {
                    String sqlqry = "";
                    String sno = "";
                    String name = "";
                    String view = "";
                    String mid = "";

                    sno = dgv.Rows[x].Cells[0].Value.ToString().Trim();

                    try
                    {
                        name = dgv.Rows[x].Cells[1].Value.ToString().Trim();
                    }

                    catch (Exception E)
                    {
                        name = "";
                    }


                    view = dgv.Rows[x].Cells[2].Value.ToString().Trim();

                    try
                    {

                        mid = dgv.Rows[x].Cells[3].Value.ToString().Trim();
                    }

                    catch (Exception E)
                    {
                        mid = "";
                    }


                    if ((mid == "") && (name != ""))
                    {

                        sqlqry = "insert " + table + " (fmasterid,fseqid,fname,fview,fcolumnindex,fvoucherindex,fother1,fother2,fother3) values ((Select isnull(max(fmasterid),0)+1 from " + table + ")," + sno + ",'" + name + "','" + view + "','" + columnindex + "','" + voucherindex + "','','','')";

                    }

                    else if ((mid != "") && (name != ""))
                    {
                        sqlqry = "update " + table + " set fseqid=" + sno + ",fname='" + name + "',fview='" + view + "',fcolumnindex='" + columnindex + "',fvoucherindex='" + voucherindex + "' where fmasterid=" + mid + "";

                    }

                    else if ((mid != "") && (name == ""))
                    {

                        sqlqry = "update " + table + " set fseqid=" + sno + ",fname='" + name + "',fview='" + view + "',fcolumnindex='" + columnindex + "',fvoucherindex='" + voucherindex + "' where fmasterid=" + mid + "";

                    }


                    else if ((mid == "") && (name == ""))
                    {
                        return true;
                    }

                    SqlCommand cmd = new SqlCommand(sqlqry, con);
                    cmd.ExecuteNonQuery();
                }

                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }



        public bool ListCustomComboboxVoucher(ComboBox cmb, int columnindex, String voucherindex)
        {


            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select fname,fmasterid from fl_customcomboboxvoucher where (fcolumnindex='" + columnindex + "' and fvoucherindex='" + voucherindex + "' and fview<>'Hidden') or fmasterid=0", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadAccountMasterSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String sql = "";

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool LoadcostcenterSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                

                int srch = AccountSearch("CostcenterSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }



                

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_costcentermaster order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";
                

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool LoadWarehouseSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("WarehouseSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_warehousemaster order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadChainGroup(ComboBox cmb, String mid, String view, String table, String storedprocedure)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);

               
                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }

                    int grpid = LoadChainGroupGrpid(mid, view);

                    

                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + grpid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);

                    
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                    cmb.SelectedValue = mid;
                    
                    con.Close();

                    return true;
                }
                else
                {
                   

                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);

                    
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                    cmb.SelectedValue = 0;

                    con.Close();

                    return true;
                }

                


              
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public int LoadChainGroupCount(String mid, String view)
        {


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select GrpChk from " + view + " where mid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {

                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }

                
                }

             
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }


        }


        public int LoadChainGroupGrpid(String mid, String view)
        {
            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select Grpid from " + view + " where mid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {

                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }


                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }
        }


        


        

        public bool Loadaccountmaster(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("CustomerSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


                

                SqlDataAdapter da = new SqlDataAdapter("select top 50 " + srrchfld + ",mid from flview_accountmaster where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool Loadshiptomaster(ComboBox cmb, String mid)
        {


            try
            {

                con = connget.Getcompanyconnection();

                cmb.SelectedValue = 0;

                int srch = AccountSearch("ShiptoSearch");


               

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "fname";

                }

                else
                {
                    srrchfld = "fcode";

                }




                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",fmasterid from fl_shiptomaster where fcustid=" + mid + " and fIsGrp=0 or fmasterid=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "fmasterid";
               

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool LoadChainGroupFordgvCmb(DataGridViewComboBoxColumn cmb, String mid, String view, String table, String storedprocedure)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);


                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }

                    int grpid = LoadChainGroupGrpid(mid, view);

                    

                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + grpid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                   

                    con.Close();

                    return true;
                }
                else
                {
                    

                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                  

                    con.Close();

                    return true;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view, String storedprocedure)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


                

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from " + view + " where GrpChk=0 order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                
                
                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }



        public int GetUnitForProduct(int mid, String name)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + name + " from fl_unitconversion where fproductid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }




        

        public int LoadPlaceOfSupply(String mid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fstate from fl_customermaster where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public int LoadCompanyState()
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fstate from fl_companydetails where fmasterid=1", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public bool LoadTaxmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view)
        {


            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select Name,Id from " + view + " order by Name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";


                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }



        public int LoadTaxForDateAndProductinDGVcmb(int productid, String date, String taxname)
        {
            try
            {
                con = connget.Getcompanyconnection();

                

                SqlCommand command = new SqlCommand("select top 1 " + taxname + " from fl_ratemaster where fprodid=" + productid + " and fdate<='" + date + "' and faccountid=0 and fcostcenterid=0 order by fdate DESC", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public void LoadSGSTCGSTIGST(int flag,int mid,DataGridView dgv,int index)
        {
            
            String query = "";
            try
            {
                con = connget.Getcompanyconnection();
                if (flag == 0)
                {
                    query = "select CGST,SGST from flview_taxmaster where Id=" + mid + "";
                    
                }
                else
                {
                    query ="select IGST from flview_taxmaster where Id=" + mid + "";
                    

                }

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (flag == 0)
                        {
                            String cgst = reader.GetString(0);

                            String sgst = reader.GetString(0);

                            
                            con.Close();

                            if (cgst == "0")
                            {
                                dgv.Rows[index].Cells["fcgstper"].Value = "";
                            }
                            else
                            {
                                dgv.Rows[index].Cells["fcgstper"].Value = cgst;
                            }

                            if (sgst == "0")
                            {
                                dgv.Rows[index].Cells["fsgstper"].Value = "";
                            }
                            else
                            {
                                dgv.Rows[index].Cells["fsgstper"].Value = sgst;
                            }

                            dgv.Rows[index].Cells["figstper"].Value = "";
                        }
                        else
                        {
                            String igst = reader.GetString(0);

                            con.Close();

                            dgv.Rows[index].Cells["fcgstper"].Value = "";

                            dgv.Rows[index].Cells["fsgstper"].Value = "";

                            if (igst == "0")
                            {
                                dgv.Rows[index].Cells["figstper"].Value = "";
                            }
                            else
                            {
                                dgv.Rows[index].Cells["figstper"].Value = igst;
                            }

                            
                        }
                        
                    }
                    else
                    {
                        con.Close();

                       
                    }
                }
            }
            catch
            {
                con.Close();

                
            }
        }


        public bool LoadUnitmasterForDgvCmb(int mid, DataGridView dgv, int index, int unit)
        {


            try
            {

                con = connget.Getcompanyconnection();


                
                SqlDataAdapter da = new SqlDataAdapter("with cte as(select (case when flview_unitlist.ProductId>0 then flview_unitlist.Name else '' end)as name,(case when flview_unitlist.ProductId>0 then flview_unitlist.Unit else 0 end)as unit from flview_unitlist where flview_unitlist.ProductId=0 or flview_unitlist.ProductId=" + mid + " and flview_unitlist.UnitMasterName<>'' group by (case when flview_unitlist.ProductId>0 then flview_unitlist.Name else '' end),(case when flview_unitlist.ProductId>0 then flview_unitlist.Unit else 0 end)) select MAX(case when cte.name ='' then '' else (cte.name)+'='+cast (cte.unit as Varchar(max)) end ) as Id,(select fname from fl_unitsmaster where fmasterid=cte.unit)as UnitMasterName  from cte group by cte.unit", con);
                
                DataTable dt = new DataTable();

                dt.Columns.Clear();

                da.Fill(dt);

                int j = 0;
                
                j = int.Parse(dgv.Columns["funit"].Index.ToString());
                dgv.Rows[index].Cells["funit"].Value = "";

                
                (dgv[j, index] as DataGridViewComboBoxCell).DataSource = dt;
                (dgv[j, index] as DataGridViewComboBoxCell).DisplayMember = "UnitMasterName";
                (dgv[j, index] as DataGridViewComboBoxCell).ValueMember = "Id";



                if (unit != 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        String name = dt.Rows[i]["Id"].ToString();

                        
                        String unitid = SettingForGetUnitEqualAfter(name, "=");

                        if (unitid == "" + unit + "")
                        {
                            dgv.Rows[index].Cells["funit"].Value = name;

                            break;
                        }
                    }

                }
              

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public String LoadSalesUnitInUnitDgv(int mid,int unit)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select max(name)+'='+(select convert(varchar(max),min(unit)))as Id from flview_unitlist where productid=" + mid + " and Unit<>0 and Unit=" + unit + " group by unit order by unit", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }



        


        


        public String GetString(String table, int mid, String columnname)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fvoucherindex=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }

        


        



        public bool ActivateDgvForPreload(DataGridView dgv, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String cellname, String accst, int cnt, int proflag, String decmalzero)
        {
            String preload = "";

            try
            {
                


                for (int i = 0; i <= cnt; i++)
                {
                   
                    String fdbname = "";
                  
                    String fpreload = "";
                   
                    fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");
                    fpreload = Settingvalue(accst, "preload" + (i + 1) + "=");
                    if (fpreload != "")
                    {
                        preload = fpreload;
                        
                            SettingvalueforRates(preload, productid, date, accountid, costcenterid, pricebookid, index, fdbname, dgv, cellname, decmalzero);
                        
                        
                    }

                }

                return true;
            }
            catch
            {
                return false;
            }

        }


        public void SettingvalueforRatesWithDollar(String preload, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String dbname, DataGridView dgv, String cellname, String decmalzero)
        {
            try
            {
                String type = "";

                int accounttype = 0;

                String rate = "";

                String rates = "";

                String firststring = "";

                String getdollar = preload.Substring(0, 1);

                int flag = 0;

                if (getdollar == "$")
                {
                    
                    type = preload.Substring(1, 1);

                   
                    if (type == "s")
                    {
                        accounttype = 1;
                    }
                    else if (type == "b")
                    {
                        accounttype = 2;
                        
                    }

                    else
                    {
                        
                        dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                        return;
                        
                    }

                    firststring = preload.Substring(2, 3);

                    

                    if (firststring == "ovr")//occ means overall
                    {
                        flag = 0;
                        rate = preload.Substring(5);
                        
                        flag = 1;
                        rates = rate;
                        

                        

                        if (flag == 1)
                        {
                            accountid = 0;
                            costcenterid = 0;
                            
                            GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                        }

                    }

                    else if (firststring == "acc")//acc means account
                    {
                        flag = 0;
                        rate = preload.Substring(5);
                        
                        flag = 2;
                        rates = rate;
                        

                        

                        if (flag == 2)
                        {
                            if (accountid != 0)
                            {
                                
                                costcenterid = 0;
                                
                                GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                                
                            }
                            else
                            {
                                dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                            }
                        }



                    }

                    else if (firststring == "cos")//ccc means costcenter
                    {
                        flag = 0;
                        rate = preload.Substring(5);
                        
                        flag = 3;
                        rates = rate;
                        

                        

                        if (flag == 3)
                        {
                            if (costcenterid != 0)
                            {
                                
                                accountid = 0;
                                
                                GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                                
                            }
                            else
                            {
                                dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                            }
                        }

                    }
                }

               
                
            }

            catch (Exception E)
            {
                dgv.Rows[index].Cells["" + dbname + ""].Value = "";
            }
        }


        public void SettingvalueforRates(String preload, int productid, String date, int accountid, int costcenterid, int pricebookid, int index, String dbname, DataGridView dgv, String cellname, String decmalzero)
        {
            try
            {
                String type = "";

                int accounttype = 0;

                String rate = "";

                String rates = "";

                String firststring = "";

                String getdollar = preload.Substring(0, 1);

                int flag = 0;

                if (getdollar == "$")
                {
                    SettingvalueforRatesWithDollar(preload, productid, date, accountid, costcenterid, pricebookid, index, dbname, dgv, cellname, decmalzero);
                }

                else 
                {
                    type = preload.Substring(0, 1);

                    if (type == "s")
                    {
                        accounttype = 1;
                    }
                    else if (type == "b")
                    {
                        accounttype = 2;

                    }
                    
                    firststring = preload.Substring(1, 3);
                   
                    if (dgv.Rows[index].Cells["" + dbname + ""].Value == null || dgv.Rows[index].Cells["" + dbname + ""].Value == DBNull.Value || String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["" + dbname + ""].Value.ToString()))
                    {



                        if (firststring == "ovr")//occ means overall
                        {

                           
                            flag = 0;
                            rate = preload.Substring(4);
                            
                            rates = rate;

                            flag = 1;
                            


                            

                            if (flag == 1)
                            {
                                accountid = 0;
                                costcenterid = 0;
                                GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                                
                            }

                        }

                        else if (firststring == "acc")//acc means account
                        {
                           

                            flag = 0;
                            rate = preload.Substring(4);
                            
                            rates = rate;

                            flag = 2;
                            

                            

                            if (flag == 2)
                            {
                                if (accountid != 0)
                                {
                                    
                                    costcenterid = 0;
                                    
                                    GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                                    
                                }
                                else
                                {
                                    dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                                }
                            }

                        }

                        else if (firststring == "cos")//ccc means costcenter
                        {
                            

                            flag = 0;
                            rate = preload.Substring(4);
                            
                            rates = rate;

                            flag = 3;
                            

                            

                            if (flag == 3)
                            {
                                if (costcenterid != 0)
                                {
                                    
                                    accountid = 0;
                                    
                                    GetRates(productid, date, accountid, costcenterid, pricebookid, rates, "overallRate", index, dbname, dgv, decmalzero, accounttype);
                                    
                                }
                                else
                                {
                                    dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                                }
                            }

                        }
                    }

                    


                }

               

                
            }

            catch (Exception E)
            {
                dgv.Rows[index].Cells["" + dbname + ""].Value = "";
            }
        }


        public void GetRates(int productid, String date, int accountid, int costcenterid, int pricebookid, String values, String storedprocedure, int index, String dbname, DataGridView dgv, String decmalzero, int acctype)
        {
            
            Double rate;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + storedprocedure + "]";
                cmd.Parameters.AddWithValue("@fproductid", productid);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@faccountid", accountid);
                cmd.Parameters.AddWithValue("@fcostcenterid", costcenterid);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fvalue", values);
                cmd.Parameters.AddWithValue("@facctype", acctype);

                cmd.Parameters.Add("@frates", SqlDbType.Float);
                cmd.Parameters["@frates"].Direction = ParameterDirection.Output;
                SqlParameter returnParameter = cmd.Parameters.Add("@frates", SqlDbType.Float);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                cmd.ExecuteNonQuery();


                

                try
                {
                    rate = (Double)cmd.Parameters["@frates"].Value;

                  

                    String rates = LoadDecimalDGV(rate.ToString(), decmalzero);
                   
                    dgv.Rows[index].Cells["" + dbname + ""].Value = rate;

                    
                }
                catch
                {
                    dgv.Rows[index].Cells["" + dbname + ""].Value = "";
                }


                con.Close();



            }
            catch (SqlException E)
            {
                con.Close();

                dgv.Rows[index].Cells["" + dbname + ""].Value = "";

            }

        }


        public void SettingvalueForUnit(int productid, String value, String equalString, DataGridView dgv, int index , String decmalzero)
        {
            try
            {
                

                dgv.Rows[index].Cells["fconv"].Value = "";

                try
                {
                    String name = "";

                    

                    int Pos1 = value.IndexOf(equalString);
                   
                    name = value.Substring(0, Pos1);

                    if ((name == "funit1") || (name == "funit2") || (name == "funit3"))
                    {
                        Double convrate = 0;
                        convrate = 1;
                        String conversionrate = LoadDecimalDGV(convrate.ToString(), decmalzero);
                        dgv.Rows[index].Cells["fconv"].Value = conversionrate;
                    }
                    else if ((name == "funit4") || (name == "funit5") || (name == "funit6"))
                    {
                        Double convrate = 0;
                        try
                        {
                            convrate = GetUnitConversionRate(value, productid, name);

                            String conversionrate = LoadDecimalDGV(convrate.ToString(), decmalzero);

                            dgv.Rows[index].Cells["fconv"].Value = conversionrate;
                        }
                        catch
                        {

                        }

                    }
                    
                }
                catch
                {
                   
                }
                
                

            }

            catch (Exception E)
            {
                
            }
        }



        public Double GetUnitConversionRate(String value, int productid, String name)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + name + "rate from fl_unitconversion where fproductid=" + productid + " and " + value + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = reader.GetDouble(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public void RateQtyGrossDgvColumn(DataGridView dgv, int index, String name , String decmalzero)
        {
          
            try
            {
               
                if ((name != "fgross"))
                {


                    
                    if (dgv.Rows[index].Cells["frate"].Value != null && dgv.Rows[index].Cells["frate"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["frate"].Value.ToString())))
                    {
                        String r = dgv.Rows[index].Cells["frate"].Value.ToString();
                        try
                        {
                            r = (Math.Abs(Double.Parse(r))).ToString();
                        }
                        catch
                        {
                            r = "";
                        }

                        String rts = LoadDecimalDGV(r, decmalzero);

                        dgv.Rows[index].Cells["frate"].Value = rts;

                    }


                    
                    if ((dgv.Rows[index].Cells["fqty"].Value != null && dgv.Rows[index].Cells["fqty"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["fqty"].Value.ToString()))) && (dgv.Rows[index].Cells["frate"].Value != null && dgv.Rows[index].Cells["frate"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["frate"].Value.ToString()))))
                    {
                        try
                        {


                            Double qty = Convert.ToDouble(dgv.Rows[index].Cells["fqty"].Value.ToString());

                           

                            Double rates = Convert.ToDouble(dgv.Rows[index].Cells["frate"].Value.ToString());


                            String amt = (rates * qty).ToString();

                            String amount = LoadDecimalDGV(amt, decmalzero);

                            dgv.Rows[index].Cells["fgross"].Value = amount;



                        }
                        catch
                        {
                            dgv.Rows[index].Cells["fgross"].Value = "";
                        }
                    }
                }
                

                if ((name == "fgross"))
                {
                    
                    if (dgv.Rows[index].Cells["fgross"].Value != null && dgv.Rows[index].Cells["fgross"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["fgross"].Value.ToString())))
                    {
                        String grss = dgv.Rows[index].Cells["fgross"].Value.ToString();
                        try
                        {
                            grss = (Math.Abs(Double.Parse(grss))).ToString();
                        }
                        catch
                        {
                            grss = "";
                        }

                        String gross = LoadDecimalDGV(grss, decmalzero);

                        dgv.Rows[index].Cells["fgross"].Value = gross;

                    }
                    
                    if ((dgv.Rows[index].Cells["fgross"].Value != null && dgv.Rows[index].Cells["fgross"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["fgross"].Value.ToString())))   &&  (dgv.Rows[index].Cells["fqty"].Value != null && dgv.Rows[index].Cells["fqty"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["fqty"].Value.ToString()))))
                    {
                        try
                        {
                            
                           

                            Double amount = Convert.ToDouble(dgv.Rows[index].Cells["fgross"].Value.ToString());

                            Double qty = Convert.ToDouble(dgv.Rows[index].Cells["fqty"].Value.ToString());

                            String rt = (amount / qty).ToString();

                            String rates = LoadDecimalDGV(rt, decmalzero);

                            

                            dgv.Rows[index].Cells["frate"].Value = rates;

                           
                        }
                        catch
                        {
                            
                        }
                    }


                    
                    if (dgv.Rows[index].Cells["frate"].Value != null && dgv.Rows[index].Cells["frate"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["frate"].Value.ToString())))
                    {
                        String r = dgv.Rows[index].Cells["frate"].Value.ToString();
                        try
                        {
                            r = (Math.Abs(Double.Parse(r))).ToString();
                        }
                        catch
                        {
                            r = "";
                        }

                        String rts = LoadDecimalDGV(r, decmalzero);

                        dgv.Rows[index].Cells["frate"].Value = rts;

                    }

                    
                    if ((dgv.Rows[index].Cells["fqty"].Value != null && dgv.Rows[index].Cells["fqty"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["fqty"].Value.ToString())))  && (dgv.Rows[index].Cells["frate"].Value != null && dgv.Rows[index].Cells["frate"].Value != DBNull.Value && (!String.IsNullOrWhiteSpace(dgv.Rows[index].Cells["frate"].Value.ToString()))))
                    {
                        try
                        {

                            

                            Double qty = Convert.ToDouble(dgv.Rows[index].Cells["fqty"].Value.ToString());

                            

                            Double rates = Convert.ToDouble(dgv.Rows[index].Cells["frate"].Value.ToString());


                            String amt = (rates * qty).ToString();

                            String amount = LoadDecimalDGV(amt, decmalzero);

                            dgv.Rows[index].Cells["fgross"].Value = amount;


                           
                        }
                        catch
                        {
                            dgv.Rows[index].Cells["fgross"].Value = "";
                        }
                    }

                    
                }
            }
            catch
            {

            }
        }

        



        public int ActivateDgvForExtraColumnDGV(DataGridView dgv, String accst, int cnt, String costcentertitle, String warehousetitle, String visfalseaccst, int visfalsecnt, int vouchertype)
        {

            List<int> arr = new List<int>();

            
            String pload = "";

            
            int indid = 0;
            try
            {

                

                for (int i = 0; i <= cnt; i++)
                {
                    String ffieldname = "";
                    String fdbname = "";
                    String fview = "";
                    String findex = "";
                    
                    String fieldtypes = "";
                    String width = "";

                    ffieldname = Settingvalue(accst, "Fieldname" + (i + 1) + "=");
                    findex = Settingvalue(accst, "index" + (i + 1) + "=");
                    fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");
                    fview = Settingvalue(accst, "view" + (i + 1) + "=");
                    fieldtypes = Settingvalue(accst, "fieldtypes" + (i + 1) + "=");
                    width = Settingvalue(accst, "width" + (i + 1) + "=");

                    

                    if ((fview == "Normal") || (fview == "Readonly") || (fview == "Mandatory"))
                    {
                        if (fieldtypes != "")
                        {
                            if (fieldtypes == "Combobox")
                            {
                                try
                                {
                                    int indx = dgv.Columns["" + fdbname + ""].DisplayIndex;

                                    dgv.Columns.Remove("" + fdbname + "");

                                    DataGridViewComboBoxColumn cmb = new DataGridViewComboBoxColumn();

                                    cmb.Name = "" + fdbname + "";

                                    cmb.HeaderText = ffieldname;

                                    cmb.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

                                    cmb.AutoComplete = true;

                                    cmb.Visible = true;

                                    dgv.Columns.Add(cmb);

                                    cmb.DisplayIndex = indx;

                                    fdbname = cmb.Name;

                                    ListCustomComboboxVoucherDGV(cmb, (i + 1), vouchertype.ToString());

                                }

                                catch
                                {

                                }
                            }

                            
                            else if (fieldtypes == "Text")
                            {
                                try
                                {
                                    
                                    ((DataGridViewTextBoxColumn)dgv.Columns["" + fdbname + ""]).MaxInputLength = 100;
                                }
                                catch { }
                            }
                            
                            
                            else if (fieldtypes == "Multiline Text")
                            {
                                try
                                {
                                    
                                    ((DataGridViewTextBoxColumn)dgv.Columns["" + fdbname + ""]).MaxInputLength = 1000;
                                }
                                catch { }
                            }
                            
                            
                            else if (fieldtypes == "Date")
                            {
                                try
                                {
                                    
                                    ((DataGridViewTextBoxColumn)dgv.Columns["" + fdbname + ""]).MaxInputLength = 10;
                                }
                                catch { }
                            }
                            
                            
                            else if (fieldtypes == "Masked Date")
                            {
                                try
                                {
                                   
                                    ((DataGridViewTextBoxColumn)dgv.Columns["" + fdbname + ""]).MaxInputLength = 10;
                                }
                                catch { }
                            }
                            

                          
                        }

                        if (fdbname == "fcostcenter")
                        {
                            if (costcentertitle != "")
                            {
                                dgv.Columns["" + fdbname + ""].HeaderText = costcentertitle;
                            }
                            else
                            {
                                dgv.Columns["" + fdbname + ""].HeaderText = ffieldname;
                            }
                        }

                        else if (fdbname == "fwarehouse")
                        {
                            if (warehousetitle != "")
                            {
                                dgv.Columns["" + fdbname + ""].HeaderText = warehousetitle;
                            }
                            else
                            {
                                dgv.Columns["" + fdbname + ""].HeaderText = ffieldname;
                            }
                        }

                        else
                        {
                            dgv.Columns["" + fdbname + ""].HeaderText = ffieldname;
                        }
                       


                        if (fview == "Normal")
                        {
                            try
                            {
                                dgv.Columns["" + fdbname + ""].Visible = true;
                                dgv.Columns["" + fdbname + ""].ReadOnly = false;

                                
                            }
                            catch
                            {

                            }

                        }
                        else if (fview == "Readonly")
                        {
                            try
                            {
                                dgv.Columns["" + fdbname + ""].ReadOnly = true;

                                
                            }
                            catch
                            {

                            }

                        }

                        if (width == "2")
                        {
                            int wid = 100 * 2;
                            try
                            {
                                dgv.Columns["" + fdbname + ""].Width = wid;
                            }
                            catch
                            {

                            }
                        }
                        else if (width == "3")
                        {
                            int wid = 100 * 3;
                            try
                            {
                                dgv.Columns["" + fdbname + ""].Width = wid;
                            }
                            catch
                            {

                            }
                        }
                        else if (width == "4")
                        {
                            int wid = 100 * 4;
                            try
                            {
                                dgv.Columns["" + fdbname + ""].Width = wid;
                            }
                            catch
                            {

                            }
                        }

                        //manual resize stop
                        try
                        {

                            dgv.Columns["" + fdbname + ""].Resizable = DataGridViewTriState.False;
                        }
                        catch
                        {

                        }

                        try
                        {

                            if (findex != "")
                            {
                                arr.Add(int.Parse(findex));
                            }

                            
                        }
                        catch
                        {

                        }


                    }


                    else
                    {
                        try
                        {
                            dgv.Columns["" + fdbname + ""].Visible = false;
                        }
                        catch
                        {

                        }
                        
                    }

                }


                try
                {
                    arr.Sort();
                }
                catch
                {

                }

                int flag = 0;
                for (int j = 0; j < arr.Count; j++)
                {

                    for (int i = 0; i <= cnt; i++)
                    {
                        String fdbname = "";
                        String findex = "";

                        String fview = "";
                        findex = Settingvalue(accst, "index" + (i + 1) + "=");
                        fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");
                        fview = Settingvalue(accst, "view" + (i + 1) + "=");

                        if ((fview == "Normal") || (fview == "Readonly") || (fview == "Mandatory"))
                        {

                            try
                            {
                                if (findex != "")
                                {
                                    if (arr[j] == int.Parse(findex))
                                    {
                                        dgv.Columns["" + fdbname + ""].DisplayIndex = int.Parse(findex);

                                        if (arr[j] == 1)
                                        {
                                            dgv.Columns["" + fdbname + ""].Frozen = true;
                                        }
                                        
                                            if (flag == 0)
                                            {
                                                indid = dgv.Columns["" + fdbname + ""].Index;
                                                flag = 1;
                                            }
                                       
                                    }
                                }

                            }
                            catch
                            {

                            }


                        }

                    }

                }




                return indid;
            }
            catch
            {
                return 0;
            }

        }

        public String ActivateDgvToGetColumnName(DataGridView dgv, String accst, int cnt, String name , int index)
        {
            


            String type = "";

            try
            {

                String fdbname = "";

                for (int i = 0; i <= cnt; i++)
                {
                    
                    fdbname = "";
                    
                    String fieldtypes = "";

                    
                    fieldtypes = Settingvalue(accst, "fieldtypes" + (i + 1) + "=");

                    fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");




                    if (name == "" + fdbname + "")
                    {
                        if (fieldtypes != "")
                        {
                            if (fieldtypes == "Combobox")
                            {
                                break;
                            }

                            else if(fieldtypes == "Date")
                            {
                                type = "Date";

                                break;
                            }

                            else if (fieldtypes == "Masked Date")
                            {
                                type = "Masked Date";

                                break;
                            }
                            else if (fieldtypes == "Decimal")
                            {
                                type = "Decimal";

                                break;
                            }
                            else if (fieldtypes == "Number")
                            {
                                type = "Number";

                                break;
                            }
                        }
                    }


                    

                }
                return type;
                
            }
            catch
            {
                return type;
            }

        }



        public bool ListCustomComboboxVoucherDGV(DataGridViewComboBoxColumn cmb, int columnindex, String voucherindex)
        {


            try
            {

                con = connget.Getcompanyconnection();

               

                SqlDataAdapter da = new SqlDataAdapter("select fname,fmasterid from fl_customdgvcomboboxvoucher where (fcolumnindex='" + columnindex + "' and fvoucherindex='" + voucherindex + "' and fview<>'Hidden') or fmasterid=0", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        


        public Double GetBodyTotal(DataGridView dgv, Label txtvalper, String accst, int cnt, int flag)
        {
            String fdbname = "";
            Double totalvalper = 0;
            Double tot = 0;
            Double dbnameval=0;
            
            try
            {
                try
                {
                    totalvalper = double.Parse(txtvalper.Text);
                }
                catch
                {
                    totalvalper = 0;
                }

                
                
                for (int i = 0; i <= cnt; i++)
                {
                    String faddtonet = "";
                    fdbname = "";
                    fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");
                    faddtonet = Settingvalue(accst, "addtonet" + (i + 1) + "=");

                    if (faddtonet == "Yes")
                    {
                        for (int j = 0; j < dgv.Rows.Count; j++)
                        {
                            try
                            {
                                dbnameval = Convert.ToDouble(dgv.Rows[j].Cells["" + fdbname + ""].Value.ToString());
                            }
                            catch
                            {
                                dbnameval = 0;
                            }

                            if (flag == 1)
                            {
                                if ((fdbname == "fdisval") || fdbname == ("fdisvalueval"))
                                {
                                    continue;
                                }
                            }

                            tot = tot + dbnameval;
                        }
                    }

                    
                   
                }

                tot = tot + totalvalper;

                

                return tot;
            }
            catch
            {
                return 0;
            }
        }

        public void Roundoff(Double total, TextBox txtroff, TextBox netamount, String decmalzero)
        {
            Double roffamt = 0;

            Double balance = 0;
            try
            {
                roffamt = Math.Round(total);

                

                balance = roffamt - total;

                String getroff = LoadDecimalDGV(balance.ToString(), decmalzero);

                txtroff.Text = getroff;

                String getnetamount = LoadDecimalDGV(roffamt.ToString(), decmalzero);

                netamount.Text = getnetamount;

                
            }
            catch
            {

            }
        }


        public bool ConvertManisheeDateFormatDGV(String dt)
        {
            bool chk = false;

            try
            {
                CultureInfo provider = CultureInfo.InvariantCulture;

                DateTime outtime;

                chk = DateTime.TryParseExact(dt, "dd/MM/yyyy", provider, DateTimeStyles.None, out outtime);

                return chk;
            }
            catch
            {
                return chk;
            }
            
        }



        //button summary

        public void SummaryDetails(String accst, int cnt, Panel summary, DataGridView dgv, Panel footer, Label tcs, Label ovrdis, Label ovrfrieght, int vouchertype, String decmalzero, int vtypeflag)
        {
            int flag = 0;
            int lblx = 20;
            int lbly = 5;

            int txtx = 110;
            int txty = 2;
            
            try
            {


                String transaction_salessettings = "fl_salesinvoicefootersettings";
                Double val = 0;
                Double dbnameval = 0;
                
                for (int i = 0; i <= cnt; i++)
                {
                    String ffieldname = "";
                    String fdbname = "";
                    String faddtonet = "";
                    ffieldname = Settingvalue(accst, "Fieldname" + (i + 1) + "=");
                    fdbname = Settingvalue(accst, "DBname" + (i + 1) + "=");
                    faddtonet = Settingvalue(accst, "addtonet" + (i + 1) + "=");


                    if (fdbname == "fqty")
                    {
                        faddtonet = "Yes";
                        
                    }

                    if ((fdbname == "ftaxableval") && (vtypeflag != 4) && (vtypeflag != 5) && (vtypeflag != 6))
                    {
                        faddtonet = "Yes";
                    }

                        if (faddtonet == "Yes")
                        {
                            val = 0;

                            

                            for (int j = 0; j < dgv.Rows.Count - 1; j++)
                            {
                                try
                                {
                                    dbnameval = Convert.ToDouble(dgv.Rows[j].Cells["" + fdbname + ""].Value.ToString());
                                }
                                catch
                                {
                                    dbnameval = 0;
                                }
                                try
                                {
                                    val = val + dbnameval;
                                }
                                catch
                                {

                                }
                                

                            }



                            
                            Label l = new Label();//title label
                            try
                            {
                                summary.Controls.Remove(summary.Controls.Find("l" + fdbname + "", true)[0]);
                            }
                            catch
                            {

                            }



                            l.Name = "l" + fdbname + "";

                            l.Text = ffieldname.Trim();

                            

                            l.Width = 90;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.White;

                            l.Location = new Point(lblx, lbly);

                            summary.Controls.Add(l);

                            lblx = lblx + 190;

                            if (lblx < 1151)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 30;

                            }

                            TextBox a = new TextBox();

                            try
                            {
                                summary.Controls.Remove(summary.Controls.Find("T1" + fdbname + "", true)[0]);
                            }
                            catch
                            {

                            }

                            a.Name = "T1" + fdbname + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 90;

                            a.MaxLength = 20;

                            a.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            a.ForeColor = Color.Black;

                            a.BorderStyle = BorderStyle.Fixed3D;

                            a.BackColor = Color.White;

                            
                            a.Enabled = false;

                            
                            if (fdbname == "fqty")
                            {
                                a.TextAlign = HorizontalAlignment.Center;
                            }
                            else
                            {
                                a.TextAlign = HorizontalAlignment.Right;
                            }

                            

                            

                            String bodytotal = LoadDecimalDGV(val.ToString(), decmalzero);

                            a.Text = bodytotal;

                            summary.Controls.Add(a);

                            txtx = txtx + 190;

                            if (txtx < 1151)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 110;
                                txty = txty + 30;
                            }
                            

                        }
                    
                }

                String val1 = "";
                ISalesInvoiceTransactionSettings isalinvts = new SalesInvoiceTransactionSettingsClass();
                for (int i = 0; i <= 14; i++)
                {

                    String colname = "";
                    String filedview = "";
                    String dtype = "";
                    String dbname = "";
                    String formula = "";
                    String formulatype = "";
                    String addtonet = "";
                    colname = GetTransactionCustomField("finput" + (i + 1) + "Text", transaction_salessettings, vouchertype);
                    filedview = GetTransactionCustomField("finput" + (i + 1) + "View", transaction_salessettings, vouchertype);
                    dtype = GetTransactionCustomField("finput" + (i + 1) + "dtype", transaction_salessettings, vouchertype);
                    dbname = GetTransactionCustomField("finput" + (i + 1) + "dbname", transaction_salessettings, vouchertype);
                    addtonet = GetTransactionCustomField("faddtonet" + (i + 1), transaction_salessettings, vouchertype);


                    if ((addtonet == "Yes") && (filedview != "Hidden") && (colname != ""))
                    {
                        if (dbname == "input12")
                        {
                          
                            try
                            {


                                val1 = "";
                                val1 = tcs.Text;
                            }
                            catch
                            {
                                val1 = "";
                            }
                        }
                        else if (dbname == "input13")
                        {
                           
                            try
                            {


                                val1 = "";
                                val1 = ovrdis.Text;
                            }
                            catch
                            {
                                val1 = "";
                            }
                        }
                        else if (dbname == "input14")
                        {
                            
                            try
                            {


                                val1 = "";
                                val1 = ovrfrieght.Text;
                            }
                            catch
                            {
                                val1 = "";
                            }
                        }
                        else
                        {
                           
                            try
                            {


                                val1 = "";
                                val1 = ((Label)footer.Controls["l" + dbname + "i"]).Text.ToString();
                            }
                            catch
                            {
                                val1 = "";
                            }
                        }
                        Label l = new Label();//title label
                        try
                        {
                            summary.Controls.Remove(summary.Controls.Find("ll" + dbname + "", true)[0]);
                        }
                        catch
                        {

                        }



                        l.Name = "fl" + dbname + "";

                        l.Text = colname.Trim();

                        l.Width = 90;

                        l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        l.ForeColor = Color.White;

                        l.Location = new Point(lblx, lbly);

                        summary.Controls.Add(l);

                        lblx = lblx + 190;

                        if (lblx < 1151)
                        {

                            lblx = lblx;
                        }
                        else
                        {
                            lblx = 20;
                            lbly = lbly + 30;

                        }

                        TextBox a = new TextBox();

                        try
                        {
                            summary.Controls.Remove(summary.Controls.Find("ft" + dbname + "", true)[0]);
                        }
                        catch
                        {

                        }

                        a.Name = "ft" + dbname + "";

                        a.Location = new Point(txtx, txty);

                        a.Width = 90;

                        a.MaxLength = 20;

                        a.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        a.ForeColor = Color.Black;

                        a.BorderStyle = BorderStyle.Fixed3D;

                        a.BackColor = Color.White;

                        a.Enabled = false;

                        a.Text = val1;

                        summary.Controls.Add(a);

                        txtx = txtx + 190;

                        if (txtx < 1151)
                        {

                            txtx = txtx;
                        }

                        else
                        {
                            txtx = 110;
                            txty = txty + 30;
                        }
                    }
                   
                }
            }
            catch
            {

            }
        }


        public String GetCurrencyDecimalValue(int curid)
        {
            String decimalvalue = "";
            try
            {
                decimalvalue = GetDecimalDGV(curid);
            }
            catch
            {
                decimalvalue = "";
            }

            

            return decimalvalue;
            
        }



        public Double GetDgvColumnValuesFormulaSum(DataGridView dgv, int index, String fmula)
        {
            Double val = 0;
            String plus = "+";
            String formula = "";

            try
            {
                if (fmula != "")
                {
                    fmula = fmula + plus;
                }
                try
                {
                    formula = fmula.Substring(0, 1);
                }
                catch
                {

                }
                if (formula == "-")
                {
                    fmula = fmula.Substring(1);
                }
                else
                {
                    fmula = fmula;
                }

                int i = 0;
                int j = 0;
                int k = 0;
                while (i == j)
                {
                    int value = fmula.IndexOf("+");
                    int l = fmula.IndexOf("+") + plus.Length;
                    String text = fmula.Substring(k, value);
                    
                    Double val0 = 0;
                    try
                    {
                        val0 = Convert.ToDouble(dgv.Rows[index].Cells["" + text + ""].Value.ToString());
                    }
                    catch
                    {
                        val0 = 0;
                    }
                    val = val + val0;

                    fmula = fmula.Remove(k, l);

                    if (fmula == "")
                    {
                        break;
                    }
                    else
                    {
                        i++;
                        j++;
                    }
                    

                }

                return val;

            }
            catch
            {
                return val;
            }
             
        }



        





        public void ActivateDgvForFormulaType(String accst, String name, int cnt, DataGridView dgv, String valueper, int index, String decmalzero, double conversionrates)
        {
            
            try
            {
                

                String perv = "";
                String doublevalue = "";
                String removeminus = "";
                try
                {
                    doublevalue = "";

                    perv = dgv.Rows[index].Cells["" + name + ""].Value.ToString();

                    doublevalue = LoadDecimalDGV(perv, decmalzero);

                    if (doublevalue == "")
                    {
                        dgv.Rows[index].Cells["" + name + ""].Value = doublevalue;

                        dgv.Rows[index].Cells["" + valueper + ""].Value = "";

                        return;
                    }
                    else
                    {
                        removeminus = "";

                        removeminus = (Math.Abs(Double.Parse(perv))).ToString();

                        perv = LoadDecimalDGV(removeminus, decmalzero);

                        dgv.Rows[index].Cells["" + name + ""].Value = perv;


                    }



                }
                catch
                {
                    perv = "";


                    dgv.Rows[index].Cells["" + valueper + ""].Value = "";

                }

                Double val = 0;
                Double val0 = 0;
                Double val1 = 0;
                int flag = 0;
                String fminuschk = "";
                String gross = "";
                String disval = "";
                String ftype = "";
                String fmula = "";
                String formulaminuschk = "";
                int i = 0;
                if (perv != "")
                {

                    
                    String txt = GetDBnameForDGV(name, accst);
                    i = 0;
                    try
                    {
                        i = int.Parse(txt);
                    }
                    catch
                    {
                        i = 0;
                    }

                        String fdbname = "";
                        String formulatype = "";
                        String formula = "";
                        fdbname = Settingvalue(accst, "DBname" + (i) + "=");
                        formulatype = Settingvalue(accst, "formulatype" + (i) + "=");
                        formula = Settingvalue(accst, "formula" + (i) + "=");
                        if (name == "" + fdbname + "")
                        {

                            fmula = formula;
                            ftype = formulatype;

                            if (fmula == "")
                            {

                               

                                if (ftype == "Value")
                                {
                                    flag = 1;
                                }

                            }

                            else if (fmula != "")
                            {
                                int count = fmula.Length;

                                if (count == 1)
                                {
                                    fminuschk = fmula.Substring(0, 1);
                                    if (fminuschk == "-")
                                    {
                                        if (ftype == "Value")
                                        {
                                            flag = 2;
                                        }

                                    }

                                }
                                else if (count > 1)
                                {
                                    formulaminuschk = fmula.Substring(0, 1);

                                    ftype = formulatype;

                                    flag = 3;
                                    
                                    Double valu = 0;
                                    try
                                    {
                                        
                                        valu = GetDgvColumnValuesFormulaSum(dgv, index, fmula, conversionrates);
                                    }
                                    catch
                                    {
                                        valu = 0;
                                    }

                                    if (formulaminuschk == "-")
                                    {

                                        val = -(valu);
                                    }
                                    else
                                    {
                                        val = (valu);
                                    }

                                }

                            }

                           
                        }

                   




                    if (ftype == "Value")
                    {

                        if (flag == 1 || flag == 2)
                        {


                            if (fminuschk == "-")
                            {
                                try
                                {
                                    Double nval = 0;

                                    nval = Double.Parse(perv);



                                    dgv.Rows[index].Cells["" + valueper + ""].Value = "-" + perv;

                                    
                                }
                                catch
                                {
                                    dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                                }
                            }
                            else
                            {
                                try
                                {



                                    dgv.Rows[index].Cells["" + valueper + ""].Value = perv;

                                    
                                }
                                catch
                                {
                                    dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                                }
                            }

                        }

                        else if (flag == 3)
                        {
                            try
                            {
                                Double nval = 0;

                                nval = Double.Parse(perv);

                                String Addvalue = (val + nval).ToString();

                                String value = LoadDecimalDGV(Addvalue, decmalzero);



                                dgv.Rows[index].Cells["" + valueper + ""].Value = value;

                                
                            }
                            catch
                            {
                                dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                            }
                        }

                    }
                    else
                    {

                        Double nval = 0;

                        nval = Double.Parse(perv);


                        try
                        {

                            Double per = (val * nval) / 100;

                            String percentage = LoadDecimalDGV(per.ToString(), decmalzero);

                            

                            dgv.Rows[index].Cells["" + valueper + ""].Value = percentage;

                          
                        }
                        catch
                        {
                            dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                        }


                    }

                }

            }
            catch
            {
                try
                {
                    dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                }
                catch
                {

                }
                
            }
        }


        


        public void ActivateDgvFormulaTypeForTaxableValAdd(String accst, int cnt, DataGridView dgv, int index, String decmalzero, double convrates)
        {
            
            String valueper = "ftaxableval";
            try
            {
               

                Double val = 0;
               
                int flag = 0;
                String fminuschk = "";
                
                String ftype = "";
                String fmula = "";
                String formulaminuschk = "";
                int i = 0;
                

                String txt = GetDBnameForDGV(valueper, accst);
                i = 0;
                try
                {
                    i = int.Parse(txt);
                }
                catch
                {
                    i = 0;
                }

                
                

                    String fdbname = "";
                    String formulatype = "";
                    String formula = "";
                    fdbname = Settingvalue(accst, "DBname" + (i) + "=");
                    formulatype = Settingvalue(accst, "formulatype" + (i) + "=");
                    formula = Settingvalue(accst, "formula" + (i) + "=");
                    if (valueper == "" + fdbname + "")//ftaxableper into ftaxableval
                    {

                        fmula = formula;

                        if (fmula == "")
                        {
                            return;
                        }

                        else if (fmula != "")
                        {
                            int count = fmula.Length;

                            if (count == 1)
                            {
                                fminuschk = fmula.Substring(0, 1);
                                if (fminuschk == "-")
                                {
                                    

                                    return;
                                }

                            }
                            else if (count > 1)
                            {
                                formulaminuschk = fmula.Substring(0, 1);

                                ftype = formulatype;



                                flag = 3;
                                


                                Double valu = 0;
                                try
                                {
                                   
                                    valu = GetDgvColumnValuesFormulaSum(dgv, index, fmula, convrates);
                                }
                                catch
                                {
                                    valu = 0;
                                }

                                if (formulaminuschk == "-")
                                {

                                    val = -(valu);
                                }
                                else
                                {
                                    val = (valu);
                                }


                            }

                        }

                        
                    }

                




                if (ftype == "Value")
                {

                    if (flag == 3)
                    {
                        try
                        {
                            String value = LoadDecimalDGV(val.ToString(), decmalzero);

                            dgv.Rows[index].Cells["" + valueper + ""].Value = value;
                        }
                        catch
                        {
                            dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                        }
                    }

                }
                else
                {

                    try
                    {

                        Double per = val;

                        String percentage = LoadDecimalDGV(per.ToString(), decmalzero);

                        dgv.Rows[index].Cells["" + valueper + ""].Value = percentage;
                    }
                    catch
                    {
                        dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                    }


                }
                




            }
            catch
            {
                try
                {
                    dgv.Rows[index].Cells["" + valueper + ""].Value = "";
                }
                catch
                {

                }
            }


        }



        public void FooterCalculation(DataGridView dgv, TextBox a, Label li, String formula, String formulatype, String decmalzero, double conversionrates)
        {
            try
            {

                String formulaminuschk = "";
                String fminuschk = "";
                String visiblechk = "";
                Double val = 0;
                Double totval = 0;
                int flag = 0;
                String valper = "";


                

                try
                {



                    totval = 0;

                    formula = formula;
                    
                    String gettxtvalue = LoadDecimalDGV(a.Text, decmalzero);

                    a.Text = gettxtvalue;

                    valper = "";
                    if (a.Text != "")
                    {


                        fminuschk = "";

                        if (formula == "")
                        {

                            

                            if (formulatype == "Value")
                            {
                                flag = 1;
                            }

                        }

                        else if (formula != "")
                        {

                            int count = formula.Length;

                            if (count == 1)
                            {

                                fminuschk = formula.Substring(0, 1);
                                if (fminuschk == "-")
                                {
                                    if (formulatype == "Value")
                                    {
                                        flag = 2;
                                    }

                                }

                            }

                            else if (count > 1)
                            {
                                formulaminuschk = "";

                                formulaminuschk = formula.Substring(0, 1);

                                flag = 3;

                                try
                                {
                                    for (int k = 0; k < dgv.Rows.Count; k++)
                                    {
                                        try
                                        {


                                           
                                            val = GetDgvColumnValuesFormulaSum(dgv, k, formula, conversionrates);

                                            totval = totval + val;
                                        }
                                        catch
                                        {

                                        }
                                    }

                                    if (formulaminuschk == "-")
                                    {
                                        totval = -(totval);
                                    }
                                    else
                                    {
                                        totval = totval;
                                    }

                                }
                                catch
                                {

                                }

                            }

                        }

                        if (formulatype == "Value")
                        {
                            if (flag == 1 || flag == 2)
                            {
                                if (fminuschk == "-")
                                {
                                    try
                                    {
                                        totval = 0;
                                        valper = "";

                                        totval = double.Parse(a.Text);

                                        totval = -(totval);

                                        valper = totval.ToString();

                                        li.Text = valper;

                                    }
                                    catch
                                    {
                                        li.Text = "";
                                    }
                                }

                                else
                                {
                                    try
                                    {

                                        valper = "";

                                        valper = a.Text;

                                        li.Text = valper;
                                    }
                                    catch
                                    {
                                        li.Text = "";
                                    }
                                }
                            }


                            else if (flag == 3)
                            {
                                try
                                {



                                    Double nval = 0;

                                    nval = Double.Parse(a.Text);

                                    Double Addvalue = (totval + nval);

                                    valper = "";

                                    valper = LoadDecimalDGV(Addvalue.ToString(), decmalzero);

                                    li.Text = valper;

                                    
                                }
                                catch
                                {
                                    li.Text = "";
                                }
                            }


                        }


                        else
                        {


                            Double nval = 0;

                            nval = Double.Parse(a.Text);


                            try
                            {

                                Double per = (totval * nval) / 100;

                                valper = "";

                                valper = LoadDecimalDGV(per.ToString(), decmalzero);

                                li.Text = valper;

                                
                            }
                            catch
                            {
                                li.Text = "";
                            }


                        }
                    }



                    if (a.Text == "")
                    {
                        li.Text = "";
                    }

                    
                   


                }
                catch
                {
                    li.Text = "";
                }


            }
            catch
            {
                li.Text = "";
            }

        }


        public void FooterLabelAddition(Panel pnl, List<string> findlbl, Label totaloftxt, String decmalzero, Label tcs, Label overdis,Label overfreight)
        {
            Double total = 0;
            String ovrlbltotal = "";
            Double value = 0;
            try
            {
                for (int j = 0; j < findlbl.Count; j++)
                {
                    try
                    {
                        String dblblname = findlbl[j].ToString();

                        

                        if (dblblname == "input12")
                        {
                            value = 0;
                            try
                            {
                                value = double.Parse(tcs.Text);
                            }
                            catch
                            {
                                value = 0;
                            }
                        }
                        else if (dblblname == "input13")
                        {
                            value = 0;
                            try
                            {
                                value = double.Parse(overdis.Text);
                            }
                            catch
                            {
                                value = 0;
                            }
                        }
                        else if (dblblname == "input14")
                        {
                            value = 0;
                            try
                            {
                                value = double.Parse(overfreight.Text);
                            }
                            catch
                            {
                                value = 0;
                            }
                        }
                        else
                        {
                            String val1 = "";
                            try
                            {
                                val1 = ((Label)pnl.Controls["l" + dblblname + "i"]).Text.ToString();
                            }
                            catch
                            {
                                val1 = "";
                            }

                            value = 0;
                            try
                            {
                                value = double.Parse(val1);
                            }
                            catch
                            {
                                value = 0;
                            }
                        }

                        total = total + value;
                    }
                    catch
                    {

                    }
                }

                ovrlbltotal = LoadDecimalDGV(total.ToString(), decmalzero);

                totaloftxt.Text = ovrlbltotal;
            }
            catch
            {

            }
        }



        public String GetCustomizationForFooter(Panel pnl, int vouchertype, DataGridView dgv, Label totaloftxt, TextBox netamount, String accst, int cnt, Label tcs, TextBox tcspercentage, Label overalldis, TextBox overalldiscount, Label overallfrie, TextBox overallfreight, Button btn_new, TextBox txtroff, int roffflag, Label titletcs, Label titleoverdis, Label titleoverfrieght, String decmalzerov, String footsettgs, int recpayflg, GroupBox groupBox1)
        {
            
           
            int nfindflg = 0;
            try
            {
               /* string collen = "";
                int leftPosition = groupBox1.Width+20;

                MessageBox.Show(leftPosition.ToString());
                List<string> len = new List<string>();
                len.Clear();
                for (int i = 0; i <= 14; i++)
                {
                    collen = Settingvalue(footsettgs, "finput" + (i + 1) + "Text=");
                    len.Add(collen);
                }
                string longestString = len.OrderByDescending(s => s.Length).FirstOrDefault();
                int maxLength = 0;
                if (longestString != null)
                {
                    maxLength = longestString.Length;
                }*/

                String visiblechk = "";

                List<string> dbstring = new List<string>();
                //leftPosition
                int lblx = 485;
                int lbly = 2;

                int liblx = 580;//value and percentage label
                int libly = 22;
                //leftPosition + maxLength+5
                int txtx = 576;
                int txty = 3;
               // pnl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                for (int i = 0; i <= 14; i++)
                {


                    String colname = "";
                    String filedview = "";
                    String dtype = "";
                    String dbname = "";
                    String formula = "";
                    String formulatype = "";
                    String addtonet = "";
                    

                    colname = Settingvalue(footsettgs, "finput" + (i + 1) + "Text=");
                    filedview = Settingvalue(footsettgs, "finput" + (i + 1) + "View=");
                    dtype = Settingvalue(footsettgs, "finput" + (i + 1) + "dtype=");
                    dbname = Settingvalue(footsettgs, "finput" + (i + 1) + "dbname=");
                    formula = Settingvalue(footsettgs, "fformula" + (i + 1)+"=");
                    formulatype = Settingvalue(footsettgs, "fformulatype" + (i + 1) + "=");
                    addtonet = Settingvalue(footsettgs, "faddtonet" + (i + 1) + "=");



                   

                    if ((colname != ""))
                    {
                        if ((dtype == "Decimal"))
                        {

                            Label l = new Label();//title label
                            Label li = new Label();//value and percentage label
                            TextBox a = new TextBox();



                            l.Anchor = AnchorStyles.None;
                            li.Anchor = AnchorStyles.None;
                            a.Anchor = AnchorStyles.Top | AnchorStyles.Left ;

                     


                            if ((filedview != "Hidden") && ((filedview != "Readonly")))
                            {
                                if (nfindflg == 0)
                                {
                                    visiblechk = dbname;
                                    nfindflg = 1;
                                }
                            }

                            if (addtonet == "Yes")
                            {
                                dbstring.Add(dbname);
                            }
                            if ((dbname != "input12") && (dbname != "input13") && (dbname != "input14"))
                            {
                                
//title label name
                                l.Name = "l" + dbname + "";

                                l.Text = colname.Trim();

                                l.Width = 90;

                                l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                                l.ForeColor = Color.WhiteSmoke;
                               
                                
                                if ((filedview == "Hidden"))
                                {
                                   
                                    l.Location = new Point(lblx, lbly);

                                    l.Visible = false;

                                    pnl.Controls.Add(l);
                                }
                                else
                                {
                                    l.Location = new Point(lblx, lbly);

                                    pnl.Controls.Add(l);

                                    lblx = lblx + 180;

                                    if (lblx < 1126)
                                    {

                                        lblx = lblx;
                                    }
                                    else
                                    {
                                        lblx = 485;
                                        lbly = lbly + 35;

                                    }
                                }
                              
                                


//value and percentage label
                                li.Name = "l" + dbname + "i";

                                li.Width = 90;

                                li.Height = 15;

                                li.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                                li.ForeColor = Color.WhiteSmoke;

                                
                                li.TextAlign = ContentAlignment.MiddleRight;
                                

                                if ((filedview == "Hidden"))
                                {
                                    li.Location = new Point(liblx, libly);

                                    li.Visible = false;

                                    pnl.Controls.Add(li);

                                }
                                else
                                {
                                   
                                    li.Location = new Point(liblx, libly);

                                    pnl.Controls.Add(li);

                                    liblx = liblx + 180;

                                    if (liblx < 1130)
                                    {

                                        liblx = liblx;
                                    }
                                    else
                                    {
                                        liblx = 580;
                                        libly = libly + 35;
                                    }
                                }
                               

//customize textbox
                            a.Name = dbname;
                          
                            a.Location = new Point(txtx, txty);

                            a.Width = 90;

                            a.MaxLength = 20;

                                
                            a.TextAlign = HorizontalAlignment.Right;

                                


                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            if (dtype == "Decimal")
                            {
                                a.Leave += delegate
                                {
                                    try
                                    {
                                        if ((dbname != "input12") && (dbname != "input13") && (dbname != "input14"))
                                        {
                                            FooterCalculation(dgv, a, li, formula, formulatype, decmalzerov,1);
                                        }

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        Double totamts = 0;
                                        try
                                        {
                                            totamts = GetBodyTotal(dgv, totaloftxt, accst, cnt, recpayflg);
                                        }
                                        catch
                                        {
                                            totamts = 0;
                                        }

                                        AutoMaticROFFWithoutAutoMaticRoff(roffflag, txtroff, netamount, decmalzerov, totamts);

                                        

                                    }
                                    catch
                                    {

                                    }
                                };

                            }

                            if ((filedview == "Hidden"))
                            {
                                a.Location = new Point(txtx, txty);

                                a.Visible = false;

                                pnl.Controls.Add(a);
                                
                            }
                            else
                            {
                                pnl.Controls.Add(a);

                                txtx = txtx + 180;

                                if (txtx < 1126)
                                {

                                    txtx = txtx;
                                }

                                else
                                {
                                    txtx = 576;
                                    txty = txty + 35;
                                }
                            }
                     
                            }
                            else if(dbname == "input12")
                            {
                                titletcs.Text = colname;

                                if ((filedview == "Hidden"))
                                {
                                    tcspercentage.Visible = false;
                                    tcs.Visible = false;
                                    titletcs.Visible = false;
                                }
                                
                            }
                            else if (dbname == "input13")
                            {
                                titleoverdis.Text = colname;

                                if ((filedview == "Hidden"))
                                {
                                    overalldiscount.Visible = false;
                                    overalldis.Visible = false;
                                    titleoverdis.Visible = false;
                                }
                                
                            }
                            else if (dbname == "input14")
                            {
                                titleoverfrieght.Text = colname;

                                if ((filedview == "Hidden"))
                                {
                                    overallfreight.Visible = false;
                                    overallfrie.Visible = false;
                                    titleoverfrieght.Visible = false;
                                }
                                
                            }


                            if (dtype == "Decimal")
                            {
                                
                                dgv.RowValidated += delegate
                                {
                                    try
                                    {
                                       
                                        if (dbname == "input12")
                                        {
                                           

                                            FooterCalculationForTCSDisFreight(dgv, tcspercentage, tcs, formula, formulatype,decmalzerov,1);
                                        }
                                        else if (dbname == "input13")
                                        {
                                            

                                            FooterCalculationForTCSDisFreight(dgv, overalldiscount, overalldis, formula, formulatype,decmalzerov,1);
                                        }

                                        else if (dbname == "input14")
                                        {
                                            

                                            FooterCalculationForTCSDisFreight(dgv, overallfreight, overallfrie, formula, formulatype,decmalzerov,1);
                                        }
                                        else
                                        {
                                            FooterCalculation(dgv, a, li, formula, formulatype, decmalzerov,1);
                                        }

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        
                                        
                                    }
                                    catch
                                    {

                                    }
                                };

                                dgv.RowsRemoved += delegate
                                {
                                    try
                                    {

                                        if (dbname == "input12")
                                        {
                                           

                                            FooterCalculationForTCSDisFreight(dgv, tcspercentage, tcs, formula, formulatype, decmalzerov,1);
                                        }
                                        else if (dbname == "input13")
                                        {
                                           

                                            FooterCalculationForTCSDisFreight(dgv, overalldiscount, overalldis, formula, formulatype, decmalzerov,1);
                                        }

                                        else if (dbname == "input14")
                                        {
                                            

                                            FooterCalculationForTCSDisFreight(dgv, overallfreight, overallfrie, formula, formulatype, decmalzerov,1);
                                        }
                                        else
                                        {
                                            FooterCalculation(dgv, a, li, formula, formulatype, decmalzerov,1);

                                            
                                        }

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        Double totamts = 0;
                                        try
                                        {
                                            totamts = GetBodyTotal(dgv, totaloftxt, accst, cnt,recpayflg);
                                        }
                                        catch
                                        {
                                            totamts = 0;
                                        }

                                        AutoMaticROFFWithoutAutoMaticRoff(roffflag, txtroff, netamount, decmalzerov, totamts);
                                    }
                                    catch
                                    {

                                    }
                                };

                                tcspercentage.Leave += delegate
                                {
                                    if (dbname == "input12")
                                    {
                                        

                                        FooterCalculationForTCSDisFreight(dgv, tcspercentage, tcs, formula, formulatype, decmalzerov,1);

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        Double totamts = 0;
                                        try
                                        {
                                            totamts = GetBodyTotal(dgv, totaloftxt, accst, cnt, recpayflg);
                                        }
                                        catch
                                        {
                                            totamts = 0;
                                        }
                                        AutoMaticROFFWithoutAutoMaticRoff(roffflag, txtroff, netamount, decmalzerov, totamts);
                                    }
                                    
                                };

                                overalldiscount.Leave += delegate
                                {
                                    if (dbname == "input13")
                                    {
                                       

                                        FooterCalculationForTCSDisFreight(dgv, overalldiscount, overalldis, formula, formulatype, decmalzerov,1);

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        Double totamts = 0;
                                        try
                                        {
                                            totamts = GetBodyTotal(dgv, totaloftxt, accst, cnt, recpayflg);
                                        }
                                        catch
                                        {
                                            totamts = 0;
                                        }
                                        AutoMaticROFFWithoutAutoMaticRoff(roffflag, txtroff, netamount, decmalzerov, totamts);
                                    }
                                    
                                };

                                overallfreight.Leave += delegate
                                {
                                    if (dbname == "input14")
                                    {
                                       

                                        FooterCalculationForTCSDisFreight(dgv, overallfreight, overallfrie, formula, formulatype, decmalzerov,1);

                                        FooterLabelAddition(pnl, dbstring, totaloftxt, decmalzerov, tcs, overalldis, overallfrie);

                                        Double totamts = 0;
                                        try
                                        {
                                            totamts = GetBodyTotal(dgv, totaloftxt, accst, cnt, recpayflg);
                                        }
                                        catch
                                        {
                                            totamts = 0;
                                        }

                                        AutoMaticROFFWithoutAutoMaticRoff(roffflag, txtroff, netamount, decmalzerov, totamts);
                                    }
                                    
                                };

                               
                                

                            }
                            

                        }
                        

                    }

                    else
                    {
                        if ((dbname == "input12"))
                        {
                            tcspercentage.Visible = false;
                            tcs.Visible = false;
                            titletcs.Visible = false;
                        }

                        else if ((dbname == "input13"))
                        {
                            overalldiscount.Visible = false;
                            overalldis.Visible = false;
                            titleoverdis.Visible = false;
                        }

                        else if ((dbname == "input14"))
                        {
                            overallfreight.Visible = false;
                            overallfrie.Visible = false;
                            titleoverfrieght.Visible = false;
                        }
                    }

                }
                return visiblechk;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);
                return "0";
            }


        }


        public void FooterCalculationForTCSDisFreight(DataGridView dgv, TextBox a, Label li, String formula, String formulatype, String decmalzero, double conversionrates)
        {
            try
            {

                String formulaminuschk = "";
                String fminuschk = "";
                String visiblechk = "";
                Double val = 0;
                Double totval = 0;
                int flag = 0;
                String valper = "";


                

                try
                {



                    totval = 0;

                    formula = formula;

                    String gettxtvalue = LoadDecimalDGV(a.Text, decmalzero);

                    a.Text = gettxtvalue;

                    valper = "";
                    if (a.Text != "")
                    {


                        fminuschk = "";

                       

                        if (formula != "")
                        {

                            int count = formula.Length;

                            if (count > 1)
                            {
                                formulaminuschk = "";

                                formulaminuschk = formula.Substring(0, 1);


                                try
                                {
                                    for (int k = 0; k < dgv.Rows.Count; k++)
                                    {
                                        try
                                        {


                                            
                                            val = GetDgvColumnValuesFormulaSum(dgv, k, formula, conversionrates);

                                            totval = totval + val;
                                        }
                                        catch
                                        {

                                        }
                                    }

                                    if (formulaminuschk == "-")
                                    {
                                        totval = -(totval);
                                    }
                                    else
                                    {
                                        totval = totval;
                                    }

                                }
                                catch
                                {

                                }

                            }

                        }

                        if (formulatype != "Value")
                        {


                            Double nval = 0;

                            nval = Double.Parse(a.Text);


                            try
                            {

                                Double per = (totval * nval) / 100;

                                valper = "";

                                valper = LoadDecimalDGV(per.ToString(), decmalzero);

                                li.Text = valper;


                            }
                            catch
                            {
                                li.Text = "";
                            }


                        }
                    }



                    if (a.Text == "")
                    {
                        li.Text = "";
                    }

                   

                }
                catch
                {
                    li.Text = "";
                }


            }
            catch
            {
                li.Text = "";
            }

        }



        



        
        public String SettingValueForChkbox(String firststring, String name)
        {
            string FinalString = "";
            String middle = "";
            String LastString = "+";
            try
            {
                name = name + LastString;



                int Pos1 = name.IndexOf(firststring);
                middle = name.Substring(Pos1);

                int Pos2 = middle.IndexOf(LastString);


                

                FinalString = name.Substring(Pos1, Pos2);
                



                return FinalString;

            }

            catch (Exception E)
            {
                return "";
            }
        }



        public String SettingValueForFieldType(String firststring, String name)
        {
            string FinalString = "";


            try
            {

                int Pos1 = name.IndexOf(firststring);

                if (Pos1 != -1)
                {
                    int pos = name.IndexOf(firststring) + firststring.Length;

                    FinalString = name.Substring(pos);
                }

                return FinalString;

            }

            catch (Exception E)
            {
                return "";
            }
        }



        public String GetTransactionISettings(int voucherindex)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetSalesInvoiceTransactionSettings]";

                cmd.Parameters.AddWithValue("@fvouindex", voucherindex);

                cmd.Parameters.Add("@fTitle", SqlDbType.VarChar, 100);
                cmd.Parameters["@fTitle"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30Text"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@fimage1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage1View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage2View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage3View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage4View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage5View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage1Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage2Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage3Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage4Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage5Text"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@fdebitAccdef", SqlDbType.Int);
                cmd.Parameters["@fdebitAccdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdebitAccview", SqlDbType.Int);
                cmd.Parameters["@fdebitAccview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditAccdef", SqlDbType.Int);
                cmd.Parameters["@fcreditAccdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditAccview", SqlDbType.Int);
                cmd.Parameters["@fcreditAccview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterdef", SqlDbType.Int);
                cmd.Parameters["@fcostcenterdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterview", SqlDbType.Int);
                cmd.Parameters["@fcostcenterview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehousedef", SqlDbType.Int);
                cmd.Parameters["@fwarehousedef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouseview", SqlDbType.Int);
                cmd.Parameters["@fwarehouseview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpaymenttermsdef", SqlDbType.Int);
                cmd.Parameters["@fpaymenttermsdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpaymenttermsview", SqlDbType.Int);
                cmd.Parameters["@fpaymenttermsview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcurrencydef", SqlDbType.Int);
                cmd.Parameters["@fcurrencydef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcurrencyview", SqlDbType.Int);
                cmd.Parameters["@fcurrencyview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fplaceofsupplydef", SqlDbType.Int);
                cmd.Parameters["@fplaceofsupplydef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fplaceofsupplyview", SqlDbType.Int);
                cmd.Parameters["@fplaceofsupplyview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshiptodef", SqlDbType.Int);
                cmd.Parameters["@fshiptodef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshiptoview", SqlDbType.Int);
                cmd.Parameters["@fshiptoview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustomerorderno", SqlDbType.Int);
                cmd.Parameters["@fcustomerorderno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@forderdate", SqlDbType.Int);
                cmd.Parameters["@forderdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatestockdef", SqlDbType.Int);
                cmd.Parameters["@fupdatestockdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatestockview", SqlDbType.Int);
                cmd.Parameters["@fupdatestockview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmakereceiptdef", SqlDbType.Int);
                cmd.Parameters["@fmakereceiptdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmakereceiptview", SqlDbType.Int);
                cmd.Parameters["@fmakereceiptview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoicedate", SqlDbType.Int);
                cmd.Parameters["@finvoicedate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoiceno", SqlDbType.Int);
                cmd.Parameters["@finvoiceno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatefinance", SqlDbType.Int);
                cmd.Parameters["@fupdatefinance"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdateinventory", SqlDbType.Int);
                cmd.Parameters["@fupdateinventory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flinewiseAcc", SqlDbType.Int);
                cmd.Parameters["@flinewiseAcc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterplace", SqlDbType.Int);
                cmd.Parameters["@fcostcenterplace"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouseplace", SqlDbType.Int);
                cmd.Parameters["@fwarehouseplace"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBview"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcustom1DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1Index", SqlDbType.Int);
                cmd.Parameters["@fcustom1Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2Index", SqlDbType.Int);
                cmd.Parameters["@fcustom2Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3Index", SqlDbType.Int);
                cmd.Parameters["@fcustom3Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4Index", SqlDbType.Int);
                cmd.Parameters["@fcustom4Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5Index", SqlDbType.Int);
                cmd.Parameters["@fcustom5Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6Index", SqlDbType.Int);
                cmd.Parameters["@fcustom6Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7Index", SqlDbType.Int);
                cmd.Parameters["@fcustom7Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8Index", SqlDbType.Int);
                cmd.Parameters["@fcustom8Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9Index", SqlDbType.Int);
                cmd.Parameters["@fcustom9Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10Index", SqlDbType.Int);
                cmd.Parameters["@fcustom10Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11Index", SqlDbType.Int);
                cmd.Parameters["@fcustom11Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12Index", SqlDbType.Int);
                cmd.Parameters["@fcustom12Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13Index", SqlDbType.Int);
                cmd.Parameters["@fcustom13Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14Index", SqlDbType.Int);
                cmd.Parameters["@fcustom14Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15Index", SqlDbType.Int);
                cmd.Parameters["@fcustom15Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16Index", SqlDbType.Int);
                cmd.Parameters["@fcustom16Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froundoffauto", SqlDbType.Int);
                cmd.Parameters["@froundoffauto"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froundoffaccpost", SqlDbType.Int);
                cmd.Parameters["@froundoffaccpost"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstockvalue", SqlDbType.VarChar,5000);
                cmd.Parameters["@fstockvalue"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();




                String fTitle = (string)cmd.Parameters["@fTitle"].Value;

                String fcustom1dtype = (string)cmd.Parameters["@fcustom1dtype"].Value;
                String fcustom2dtype = (string)cmd.Parameters["@fcustom2dtype"].Value;
                String fcustom3dtype = (string)cmd.Parameters["@fcustom3dtype"].Value;
                String fcustom4dtype = (string)cmd.Parameters["@fcustom4dtype"].Value;
                String fcustom5dtype = (string)cmd.Parameters["@fcustom5dtype"].Value;
                String fcustom6dtype = (string)cmd.Parameters["@fcustom6dtype"].Value;
                String fcustom7dtype = (string)cmd.Parameters["@fcustom7dtype"].Value;
                String fcustom8dtype = (string)cmd.Parameters["@fcustom8dtype"].Value;
                String fcustom9dtype = (string)cmd.Parameters["@fcustom9dtype"].Value;
                String fcustom10dtype = (string)cmd.Parameters["@fcustom10dtype"].Value;
                String fcustom11dtype = (string)cmd.Parameters["@fcustom11dtype"].Value;
                String fcustom12dtype = (string)cmd.Parameters["@fcustom12dtype"].Value;
                String fcustom13dtype = (string)cmd.Parameters["@fcustom13dtype"].Value;
                String fcustom14dtype = (string)cmd.Parameters["@fcustom14dtype"].Value;
                String fcustom15dtype = (string)cmd.Parameters["@fcustom15dtype"].Value;
                String fcustom16dtype = (string)cmd.Parameters["@fcustom16dtype"].Value;
                String fcustom17dtype = (string)cmd.Parameters["@fcustom17dtype"].Value;
                String fcustom18dtype = (string)cmd.Parameters["@fcustom18dtype"].Value;
                String fcustom19dtype = (string)cmd.Parameters["@fcustom19dtype"].Value;
                String fcustom20dtype = (string)cmd.Parameters["@fcustom20dtype"].Value;
                String fcustom21dtype = (string)cmd.Parameters["@fcustom21dtype"].Value;
                String fcustom22dtype = (string)cmd.Parameters["@fcustom22dtype"].Value;
                String fcustom23dtype = (string)cmd.Parameters["@fcustom23dtype"].Value;
                String fcustom24dtype = (string)cmd.Parameters["@fcustom24dtype"].Value;
                String fcustom25dtype = (string)cmd.Parameters["@fcustom25dtype"].Value;
                String fcustom26dtype = (string)cmd.Parameters["@fcustom26dtype"].Value;
                String fcustom27dtype = (string)cmd.Parameters["@fcustom27dtype"].Value;
                String fcustom28dtype = (string)cmd.Parameters["@fcustom28dtype"].Value;
                String fcustom29dtype = (string)cmd.Parameters["@fcustom29dtype"].Value;
                String fcustom30dtype = (string)cmd.Parameters["@fcustom30dtype"].Value;

                String fcustom1View = (string)cmd.Parameters["@fcustom1View"].Value;
                String fcustom2View = (string)cmd.Parameters["@fcustom2View"].Value;
                String fcustom3View = (string)cmd.Parameters["@fcustom3View"].Value;
                String fcustom4View = (string)cmd.Parameters["@fcustom4View"].Value;
                String fcustom5View = (string)cmd.Parameters["@fcustom5View"].Value;
                String fcustom6View = (string)cmd.Parameters["@fcustom6View"].Value;
                String fcustom7View = (string)cmd.Parameters["@fcustom7View"].Value;
                String fcustom8View = (string)cmd.Parameters["@fcustom8View"].Value;
                String fcustom9View = (string)cmd.Parameters["@fcustom9View"].Value;
                String fcustom10View = (string)cmd.Parameters["@fcustom10View"].Value;

                String fcustom11View = (string)cmd.Parameters["@fcustom11View"].Value;
                String fcustom12View = (string)cmd.Parameters["@fcustom12View"].Value;
                String fcustom13View = (string)cmd.Parameters["@fcustom13View"].Value;
                String fcustom14View = (string)cmd.Parameters["@fcustom14View"].Value;
                String fcustom15View = (string)cmd.Parameters["@fcustom15View"].Value;
                String fcustom16View = (string)cmd.Parameters["@fcustom16View"].Value;
                String fcustom17View = (string)cmd.Parameters["@fcustom17View"].Value;
                String fcustom18View = (string)cmd.Parameters["@fcustom18View"].Value;
                String fcustom19View = (string)cmd.Parameters["@fcustom19View"].Value;
                String fcustom20View = (string)cmd.Parameters["@fcustom20View"].Value;

                String fcustom21View = (string)cmd.Parameters["@fcustom21View"].Value;
                String fcustom22View = (string)cmd.Parameters["@fcustom22View"].Value;
                String fcustom23View = (string)cmd.Parameters["@fcustom23View"].Value;
                String fcustom24View = (string)cmd.Parameters["@fcustom24View"].Value;
                String fcustom25View = (string)cmd.Parameters["@fcustom25View"].Value;
                String fcustom26View = (string)cmd.Parameters["@fcustom26View"].Value;
                String fcustom27View = (string)cmd.Parameters["@fcustom27View"].Value;
                String fcustom28View = (string)cmd.Parameters["@fcustom28View"].Value;
                String fcustom29View = (string)cmd.Parameters["@fcustom29View"].Value;
                String fcustom30View = (string)cmd.Parameters["@fcustom30View"].Value;

                String fcustom1Text = (string)cmd.Parameters["@fcustom1Text"].Value;
                String fcustom2Text = (string)cmd.Parameters["@fcustom2Text"].Value;
                String fcustom3Text = (string)cmd.Parameters["@fcustom3Text"].Value;
                String fcustom4Text = (string)cmd.Parameters["@fcustom4Text"].Value;
                String fcustom5Text = (string)cmd.Parameters["@fcustom5Text"].Value;
                String fcustom6Text = (string)cmd.Parameters["@fcustom6Text"].Value;
                String fcustom7Text = (string)cmd.Parameters["@fcustom7Text"].Value;
                String fcustom8Text = (string)cmd.Parameters["@fcustom8Text"].Value;
                String fcustom9Text = (string)cmd.Parameters["@fcustom9Text"].Value;
                String fcustom10Text = (string)cmd.Parameters["@fcustom10Text"].Value;

                String fcustom11Text = (string)cmd.Parameters["@fcustom11Text"].Value;
                String fcustom12Text = (string)cmd.Parameters["@fcustom12Text"].Value;
                String fcustom13Text = (string)cmd.Parameters["@fcustom13Text"].Value;
                String fcustom14Text = (string)cmd.Parameters["@fcustom14Text"].Value;
                String fcustom15Text = (string)cmd.Parameters["@fcustom15Text"].Value;
                String fcustom16Text = (string)cmd.Parameters["@fcustom16Text"].Value;
                String fcustom17Text = (string)cmd.Parameters["@fcustom17Text"].Value;
                String fcustom18Text = (string)cmd.Parameters["@fcustom18Text"].Value;
                String fcustom19Text = (string)cmd.Parameters["@fcustom19Text"].Value;
                String fcustom20Text = (string)cmd.Parameters["@fcustom20Text"].Value;

                String fcustom21Text = (string)cmd.Parameters["@fcustom21Text"].Value;
                String fcustom22Text = (string)cmd.Parameters["@fcustom22Text"].Value;
                String fcustom23Text = (string)cmd.Parameters["@fcustom23Text"].Value;
                String fcustom24Text = (string)cmd.Parameters["@fcustom24Text"].Value;
                String fcustom25Text = (string)cmd.Parameters["@fcustom25Text"].Value;
                String fcustom26Text = (string)cmd.Parameters["@fcustom26Text"].Value;
                String fcustom27Text = (string)cmd.Parameters["@fcustom27Text"].Value;
                String fcustom28Text = (string)cmd.Parameters["@fcustom28Text"].Value;
                String fcustom29Text = (string)cmd.Parameters["@fcustom29Text"].Value;
                String fcustom30Text = (string)cmd.Parameters["@fcustom30Text"].Value;



                String fimage1View = (string)cmd.Parameters["@fimage1View"].Value;
                String fimage2View = (string)cmd.Parameters["@fimage2View"].Value;
                String fimage3View = (string)cmd.Parameters["@fimage3View"].Value;
                String fimage4View = (string)cmd.Parameters["@fimage4View"].Value;
                String fimage5View = (string)cmd.Parameters["@fimage5View"].Value;
                String fimage1Text = (string)cmd.Parameters["@fimage1Text"].Value;
                String fimage2Text = (string)cmd.Parameters["@fimage2Text"].Value;
                String fimage3Text = (string)cmd.Parameters["@fimage3Text"].Value;
                String fimage4Text = (string)cmd.Parameters["@fimage4Text"].Value;
                String fimage5Text = (string)cmd.Parameters["@fimage5Text"].Value;


                int fdebitAccdef = (int)cmd.Parameters["@fdebitAccdef"].Value;

                int fdebitAccview = (int)cmd.Parameters["@fdebitAccview"].Value;

                int fcreditAccdef = (int)cmd.Parameters["@fcreditAccdef"].Value;

                int fcreditAccview = (int)cmd.Parameters["@fcreditAccview"].Value;

                int fcostcenterdef = (int)cmd.Parameters["@fcostcenterdef"].Value;

                int fcostcenterview = (int)cmd.Parameters["@fcostcenterview"].Value;

                int fwarehousedef = (int)cmd.Parameters["@fwarehousedef"].Value;

                int fwarehouseview = (int)cmd.Parameters["@fwarehouseview"].Value;

                int fpaymenttermsdef = (int)cmd.Parameters["@fpaymenttermsdef"].Value;

                int fpaymenttermsview = (int)cmd.Parameters["@fpaymenttermsview"].Value;

                int fcurrencydef = (int)cmd.Parameters["@fcurrencydef"].Value;

                int fcurrencyview = (int)cmd.Parameters["@fcurrencyview"].Value;

                int fplaceofsupplydef = (int)cmd.Parameters["@fplaceofsupplydef"].Value;

                int fplaceofsupplyview = (int)cmd.Parameters["@fplaceofsupplyview"].Value;

                int fshiptodef = (int)cmd.Parameters["@fshiptodef"].Value;

                int fshiptoview = (int)cmd.Parameters["@fshiptoview"].Value;

                int fcustomerorderno = (int)cmd.Parameters["@fcustomerorderno"].Value;

                int forderdate = (int)cmd.Parameters["@forderdate"].Value;

                int fupdatestockdef = (int)cmd.Parameters["@fupdatestockdef"].Value;

                int fupdatestockview = (int)cmd.Parameters["@fupdatestockview"].Value;

                int fmakereceiptdef = (int)cmd.Parameters["@fmakereceiptdef"].Value;

                int fmakereceiptview = (int)cmd.Parameters["@fmakereceiptview"].Value;

                int finvoicedate = (int)cmd.Parameters["@finvoicedate"].Value;

                int finvoiceno = (int)cmd.Parameters["@finvoiceno"].Value;

                int fupdatefinance = (int)cmd.Parameters["@fupdatefinance"].Value;

                int fupdateinventory = (int)cmd.Parameters["@fupdateinventory"].Value;

                int flinewiseAcc = (int)cmd.Parameters["@flinewiseAcc"].Value;

                int fcostcenterplace = (int)cmd.Parameters["@fcostcenterplace"].Value;

                int fwarehouseplace = (int)cmd.Parameters["@fwarehouseplace"].Value;

                String fcustom1DBname = (string)cmd.Parameters["@fcustom1DBname"].Value;
                String fcustom2DBname = (string)cmd.Parameters["@fcustom2DBname"].Value;
                String fcustom3DBname = (string)cmd.Parameters["@fcustom3DBname"].Value;
                String fcustom4DBname = (string)cmd.Parameters["@fcustom4DBname"].Value;
                String fcustom5DBname = (string)cmd.Parameters["@fcustom5DBname"].Value;
                String fcustom6DBname = (string)cmd.Parameters["@fcustom6DBname"].Value;
                String fcustom7DBname = (string)cmd.Parameters["@fcustom7DBname"].Value;
                String fcustom8DBname = (string)cmd.Parameters["@fcustom8DBname"].Value;
                String fcustom9DBname = (string)cmd.Parameters["@fcustom9DBname"].Value;
                String fcustom10DBname = (string)cmd.Parameters["@fcustom10DBname"].Value;
                String fcustom11DBname = (string)cmd.Parameters["@fcustom11DBname"].Value;
                String fcustom12DBname = (string)cmd.Parameters["@fcustom12DBname"].Value;
                String fcustom13DBname = (string)cmd.Parameters["@fcustom13DBname"].Value;
                String fcustom14DBname = (string)cmd.Parameters["@fcustom14DBname"].Value;
                String fcustom15DBname = (string)cmd.Parameters["@fcustom15DBname"].Value;
                String fcustom16DBname = (string)cmd.Parameters["@fcustom16DBname"].Value;


                String fcustom1DBview = (string)cmd.Parameters["@fcustom1DBview"].Value;
                String fcustom2DBview = (string)cmd.Parameters["@fcustom2DBview"].Value;
                String fcustom3DBview = (string)cmd.Parameters["@fcustom3DBview"].Value;
                String fcustom4DBview = (string)cmd.Parameters["@fcustom4DBview"].Value;
                String fcustom5DBview = (string)cmd.Parameters["@fcustom5DBview"].Value;
                String fcustom6DBview = (string)cmd.Parameters["@fcustom6DBview"].Value;
                String fcustom7DBview = (string)cmd.Parameters["@fcustom7DBview"].Value;
                String fcustom8DBview = (string)cmd.Parameters["@fcustom8DBview"].Value;
                String fcustom9DBview = (string)cmd.Parameters["@fcustom9DBview"].Value;
                String fcustom10DBview = (string)cmd.Parameters["@fcustom10DBview"].Value;
                String fcustom11DBview = (string)cmd.Parameters["@fcustom11DBview"].Value;
                String fcustom12DBview = (string)cmd.Parameters["@fcustom12DBview"].Value;
                String fcustom13DBview = (string)cmd.Parameters["@fcustom13DBview"].Value;
                String fcustom14DBview = (string)cmd.Parameters["@fcustom14DBview"].Value;
                String fcustom15DBview = (string)cmd.Parameters["@fcustom15DBview"].Value;
                String fcustom16DBview = (string)cmd.Parameters["@fcustom16DBview"].Value;

                String fcustom1DBText = (string)cmd.Parameters["@fcustom1DBText"].Value;
                String fcustom2DBText = (string)cmd.Parameters["@fcustom2DBText"].Value;
                String fcustom3DBText = (string)cmd.Parameters["@fcustom3DBText"].Value;
                String fcustom4DBText = (string)cmd.Parameters["@fcustom4DBText"].Value;
                String fcustom5DBText = (string)cmd.Parameters["@fcustom5DBText"].Value;
                String fcustom6DBText = (string)cmd.Parameters["@fcustom6DBText"].Value;
                String fcustom7DBText = (string)cmd.Parameters["@fcustom7DBText"].Value;
                String fcustom8DBText = (string)cmd.Parameters["@fcustom8DBText"].Value;
                String fcustom9DBText = (string)cmd.Parameters["@fcustom9DBText"].Value;
                String fcustom10DBText = (string)cmd.Parameters["@fcustom10DBText"].Value;
                String fcustom11DBText = (string)cmd.Parameters["@fcustom11DBText"].Value;
                String fcustom12DBText = (string)cmd.Parameters["@fcustom12DBText"].Value;
                String fcustom13DBText = (string)cmd.Parameters["@fcustom13DBText"].Value;
                String fcustom14DBText = (string)cmd.Parameters["@fcustom14DBText"].Value;
                String fcustom15DBText = (string)cmd.Parameters["@fcustom15DBText"].Value;
                String fcustom16DBText = (string)cmd.Parameters["@fcustom16DBText"].Value;

                int fcustom1Index = (int)cmd.Parameters["@fcustom1Index"].Value;
                int fcustom2Index = (int)cmd.Parameters["@fcustom2Index"].Value;
                int fcustom3Index = (int)cmd.Parameters["@fcustom3Index"].Value;
                int fcustom4Index = (int)cmd.Parameters["@fcustom4Index"].Value;
                int fcustom5Index = (int)cmd.Parameters["@fcustom5Index"].Value;
                int fcustom6Index = (int)cmd.Parameters["@fcustom6Index"].Value;
                int fcustom7Index = (int)cmd.Parameters["@fcustom7Index"].Value;
                int fcustom8Index = (int)cmd.Parameters["@fcustom8Index"].Value;
                int fcustom9Index = (int)cmd.Parameters["@fcustom9Index"].Value;
                int fcustom10Index = (int)cmd.Parameters["@fcustom10Index"].Value;
                int fcustom11Index = (int)cmd.Parameters["@fcustom11Index"].Value;
                int fcustom12Index = (int)cmd.Parameters["@fcustom12Index"].Value;
                int fcustom13Index = (int)cmd.Parameters["@fcustom13Index"].Value;
                int fcustom14Index = (int)cmd.Parameters["@fcustom14Index"].Value;
                int fcustom15Index = (int)cmd.Parameters["@fcustom15Index"].Value;
                int fcustom16Index = (int)cmd.Parameters["@fcustom16Index"].Value;

                int froundoffauto = (int)cmd.Parameters["@froundoffauto"].Value;
                int froundoffaccpost = (int)cmd.Parameters["@froundoffaccpost"].Value;

                String fstockvalue = (string)cmd.Parameters["@fstockvalue"].Value;

                con.Close();

                String accstring = "";

                accstring = "fTitle=" + fTitle + ",";

                accstring = accstring + "fcustom1dtype=" + fcustom1dtype + ",";
                accstring = accstring + "fcustom2dtype=" + fcustom2dtype + ",";
                accstring = accstring + "fcustom3dtype=" + fcustom3dtype + ",";
                accstring = accstring + "fcustom4dtype=" + fcustom4dtype + ",";
                accstring = accstring + "fcustom5dtype=" + fcustom5dtype + ",";
                accstring = accstring + "fcustom6dtype=" + fcustom6dtype + ",";
                accstring = accstring + "fcustom7dtype=" + fcustom7dtype + ",";
                accstring = accstring + "fcustom8dtype=" + fcustom8dtype + ",";
                accstring = accstring + "fcustom9dtype=" + fcustom9dtype + ",";
                accstring = accstring + "fcustom10dtype=" + fcustom10dtype + ",";

                accstring = accstring + "fcustom11dtype=" + fcustom11dtype + ",";
                accstring = accstring + "fcustom12dtype=" + fcustom12dtype + ",";
                accstring = accstring + "fcustom13dtype=" + fcustom13dtype + ",";
                accstring = accstring + "fcustom14dtype=" + fcustom14dtype + ",";
                accstring = accstring + "fcustom15dtype=" + fcustom15dtype + ",";
                accstring = accstring + "fcustom16dtype=" + fcustom16dtype + ",";
                accstring = accstring + "fcustom17dtype=" + fcustom17dtype + ",";
                accstring = accstring + "fcustom18dtype=" + fcustom18dtype + ",";
                accstring = accstring + "fcustom19dtype=" + fcustom19dtype + ",";
                accstring = accstring + "fcustom20dtype=" + fcustom20dtype + ",";

                accstring = accstring + "fcustom21dtype=" + fcustom21dtype + ",";
                accstring = accstring + "fcustom22dtype=" + fcustom22dtype + ",";
                accstring = accstring + "fcustom23dtype=" + fcustom23dtype + ",";
                accstring = accstring + "fcustom24dtype=" + fcustom24dtype + ",";
                accstring = accstring + "fcustom25dtype=" + fcustom25dtype + ",";
                accstring = accstring + "fcustom26dtype=" + fcustom26dtype + ",";
                accstring = accstring + "fcustom27dtype=" + fcustom27dtype + ",";
                accstring = accstring + "fcustom28dtype=" + fcustom28dtype + ",";
                accstring = accstring + "fcustom29dtype=" + fcustom29dtype + ",";
                accstring = accstring + "fcustom30dtype=" + fcustom30dtype + ",";

                accstring = accstring + "fcustom1View=" + fcustom1View + ",";
                accstring = accstring + "fcustom2View=" + fcustom2View + ",";
                accstring = accstring + "fcustom3View=" + fcustom3View + ",";
                accstring = accstring + "fcustom4View=" + fcustom4View + ",";
                accstring = accstring + "fcustom5View=" + fcustom5View + ",";
                accstring = accstring + "fcustom6View=" + fcustom6View + ",";
                accstring = accstring + "fcustom7View=" + fcustom7View + ",";
                accstring = accstring + "fcustom8View=" + fcustom8View + ",";
                accstring = accstring + "fcustom9View=" + fcustom9View + ",";
                accstring = accstring + "fcustom10View=" + fcustom10View + ",";

                accstring = accstring + "fcustom11View=" + fcustom11View + ",";
                accstring = accstring + "fcustom12View=" + fcustom12View + ",";
                accstring = accstring + "fcustom13View=" + fcustom13View + ",";
                accstring = accstring + "fcustom14View=" + fcustom14View + ",";
                accstring = accstring + "fcustom15View=" + fcustom15View + ",";
                accstring = accstring + "fcustom16View=" + fcustom16View + ",";
                accstring = accstring + "fcustom17View=" + fcustom17View + ",";
                accstring = accstring + "fcustom18View=" + fcustom18View + ",";
                accstring = accstring + "fcustom19View=" + fcustom19View + ",";
                accstring = accstring + "fcustom20View=" + fcustom20View + ",";

                accstring = accstring + "fcustom21View=" + fcustom21View + ",";
                accstring = accstring + "fcustom22View=" + fcustom22View + ",";
                accstring = accstring + "fcustom23View=" + fcustom23View + ",";
                accstring = accstring + "fcustom24View=" + fcustom24View + ",";
                accstring = accstring + "fcustom25View=" + fcustom25View + ",";
                accstring = accstring + "fcustom26View=" + fcustom26View + ",";
                accstring = accstring + "fcustom27View=" + fcustom27View + ",";
                accstring = accstring + "fcustom28View=" + fcustom28View + ",";
                accstring = accstring + "fcustom29View=" + fcustom29View + ",";
                accstring = accstring + "fcustom30View=" + fcustom30View + ",";

                accstring = accstring + "fcustom1Text=" + fcustom1Text + ",";
                accstring = accstring + "fcustom2Text=" + fcustom2Text + ",";
                accstring = accstring + "fcustom3Text=" + fcustom3Text + ",";
                accstring = accstring + "fcustom4Text=" + fcustom4Text + ",";
                accstring = accstring + "fcustom5Text=" + fcustom5Text + ",";
                accstring = accstring + "fcustom6Text=" + fcustom6Text + ",";
                accstring = accstring + "fcustom7Text=" + fcustom7Text + ",";
                accstring = accstring + "fcustom8Text=" + fcustom8Text + ",";
                accstring = accstring + "fcustom9Text=" + fcustom9Text + ",";
                accstring = accstring + "fcustom10Text=" + fcustom10Text + ",";

                accstring = accstring + "fcustom11Text=" + fcustom11Text + ",";
                accstring = accstring + "fcustom12Text=" + fcustom12Text + ",";
                accstring = accstring + "fcustom13Text=" + fcustom13Text + ",";
                accstring = accstring + "fcustom14Text=" + fcustom14Text + ",";
                accstring = accstring + "fcustom15Text=" + fcustom15Text + ",";
                accstring = accstring + "fcustom16Text=" + fcustom16Text + ",";
                accstring = accstring + "fcustom17Text=" + fcustom17Text + ",";
                accstring = accstring + "fcustom18Text=" + fcustom18Text + ",";
                accstring = accstring + "fcustom19Text=" + fcustom19Text + ",";
                accstring = accstring + "fcustom20Text=" + fcustom20Text + ",";

                accstring = accstring + "fcustom21Text=" + fcustom21Text + ",";
                accstring = accstring + "fcustom22Text=" + fcustom22Text + ",";
                accstring = accstring + "fcustom23Text=" + fcustom23Text + ",";
                accstring = accstring + "fcustom24Text=" + fcustom24Text + ",";
                accstring = accstring + "fcustom25Text=" + fcustom25Text + ",";
                accstring = accstring + "fcustom26Text=" + fcustom26Text + ",";
                accstring = accstring + "fcustom27Text=" + fcustom27Text + ",";
                accstring = accstring + "fcustom28Text=" + fcustom28Text + ",";
                accstring = accstring + "fcustom29Text=" + fcustom29Text + ",";
                accstring = accstring + "fcustom30Text=" + fcustom30Text + ",";



                accstring = accstring + "fimage1View=" + fimage1View + ",";
                accstring = accstring + "fimage2View=" + fimage2View + ",";
                accstring = accstring + "fimage3View=" + fimage3View + ",";
                accstring = accstring + "fimage4View=" + fimage4View + ",";
                accstring = accstring + "fimage5View=" + fimage5View + ",";

                accstring = accstring + "fimage1Text=" + fimage1Text + ",";
                accstring = accstring + "fimage2Text=" + fimage2Text + ",";
                accstring = accstring + "fimage3Text=" + fimage3Text + ",";
                accstring = accstring + "fimage4Text=" + fimage4Text + ",";
                accstring = accstring + "fimage5Text=" + fimage5Text + ",";


                accstring = accstring + "fdebitAccdef=" + fdebitAccdef + ",";
                accstring = accstring + "fdebitAccview=" + fdebitAccview + ",";

                accstring = accstring + "fcreditAccdef=" + fcreditAccdef + ",";
                accstring = accstring + "fcreditAccview=" + fcreditAccview + ",";

                accstring = accstring + "fcostcenterdef=" + fcostcenterdef + ",";
                accstring = accstring + "fcostcenterview=" + fcostcenterview + ",";

                accstring = accstring + "fwarehousedef=" + fwarehousedef + ",";
                accstring = accstring + "fwarehouseview=" + fwarehouseview + ",";

                accstring = accstring + "fpaymenttermsdef=" + fpaymenttermsdef + ",";
                accstring = accstring + "fpaymenttermsview=" + fpaymenttermsview + ",";

                accstring = accstring + "fcurrencydef=" + fcurrencydef + ",";
                accstring = accstring + "fcurrencyview=" + fcurrencyview + ",";

                accstring = accstring + "fplaceofsupplydef=" + fplaceofsupplydef + ",";
                accstring = accstring + "fplaceofsupplyview=" + fplaceofsupplyview + ",";

                accstring = accstring + "fshiptodef=" + fshiptodef + ",";
                accstring = accstring + "fshiptoview=" + fshiptoview + ",";

                accstring = accstring + "fcustomerorderno=" + fcustomerorderno + ",";

                accstring = accstring + "forderdate=" + forderdate + ",";

                accstring = accstring + "fupdatestockdef=" + fupdatestockdef + ",";
                accstring = accstring + "fupdatestockview=" + fupdatestockview + ",";

                accstring = accstring + "fmakereceiptdef=" + fmakereceiptdef + ",";
                accstring = accstring + "fmakereceiptview=" + fmakereceiptview + ",";

                accstring = accstring + "finvoicedate=" + finvoicedate + ",";

                accstring = accstring + "finvoiceno=" + finvoiceno + ",";

                accstring = accstring + "fupdatefinance=" + fupdatefinance + ",";
                accstring = accstring + "fupdateinventory=" + fupdateinventory + ",";
                accstring = accstring + "flinewiseAcc=" + flinewiseAcc + ",";
                accstring = accstring + "fcostcenterplace=" + fcostcenterplace + ",";
                accstring = accstring + "fwarehouseplace=" + fwarehouseplace + ",";

                accstring = accstring + "fcustom1DBname=" + fcustom1DBname + ",";
                accstring = accstring + "fcustom2DBname=" + fcustom2DBname + ",";
                accstring = accstring + "fcustom3DBname=" + fcustom3DBname + ",";
                accstring = accstring + "fcustom4DBname=" + fcustom4DBname + ",";
                accstring = accstring + "fcustom5DBname=" + fcustom5DBname + ",";
                accstring = accstring + "fcustom6DBname=" + fcustom6DBname + ",";
                accstring = accstring + "fcustom7DBname=" + fcustom7DBname + ",";
                accstring = accstring + "fcustom8DBname=" + fcustom8DBname + ",";
                accstring = accstring + "fcustom9DBname=" + fcustom9DBname + ",";
                accstring = accstring + "fcustom10DBname=" + fcustom10DBname + ",";
                accstring = accstring + "fcustom11DBname=" + fcustom11DBname + ",";
                accstring = accstring + "fcustom12DBname=" + fcustom12DBname + ",";
                accstring = accstring + "fcustom13DBname=" + fcustom13DBname + ",";
                accstring = accstring + "fcustom14DBname=" + fcustom14DBname + ",";
                accstring = accstring + "fcustom15DBname=" + fcustom15DBname + ",";
                accstring = accstring + "fcustom16DBname=" + fcustom16DBname + ",";

                accstring = accstring + "fcustom1DBview=" + fcustom1DBview + ",";
                accstring = accstring + "fcustom2DBview=" + fcustom2DBview + ",";
                accstring = accstring + "fcustom3DBview=" + fcustom3DBview + ",";
                accstring = accstring + "fcustom4DBview=" + fcustom4DBview + ",";
                accstring = accstring + "fcustom5DBview=" + fcustom5DBview + ",";
                accstring = accstring + "fcustom6DBview=" + fcustom6DBview + ",";
                accstring = accstring + "fcustom7DBview=" + fcustom7DBview + ",";
                accstring = accstring + "fcustom8DBview=" + fcustom8DBview + ",";
                accstring = accstring + "fcustom9DBview=" + fcustom9DBview + ",";
                accstring = accstring + "fcustom10DBview=" + fcustom10DBview + ",";
                accstring = accstring + "fcustom11DBview=" + fcustom11DBview + ",";
                accstring = accstring + "fcustom12DBview=" + fcustom12DBview + ",";
                accstring = accstring + "fcustom13DBview=" + fcustom13DBview + ",";
                accstring = accstring + "fcustom14DBview=" + fcustom14DBview + ",";
                accstring = accstring + "fcustom15DBview=" + fcustom15DBview + ",";
                accstring = accstring + "fcustom16DBview=" + fcustom16DBview + ",";

                accstring = accstring + "fcustom1DBText=" + fcustom1DBText + ",";
                accstring = accstring + "fcustom2DBText=" + fcustom2DBText + ",";
                accstring = accstring + "fcustom3DBText=" + fcustom3DBText + ",";
                accstring = accstring + "fcustom4DBText=" + fcustom4DBText + ",";
                accstring = accstring + "fcustom5DBText=" + fcustom5DBText + ",";
                accstring = accstring + "fcustom6DBText=" + fcustom6DBText + ",";
                accstring = accstring + "fcustom7DBText=" + fcustom7DBText + ",";
                accstring = accstring + "fcustom8DBText=" + fcustom8DBText + ",";
                accstring = accstring + "fcustom9DBText=" + fcustom9DBText + ",";
                accstring = accstring + "fcustom10DBText=" + fcustom10DBText + ",";
                accstring = accstring + "fcustom11DBText=" + fcustom11DBText + ",";
                accstring = accstring + "fcustom12DBText=" + fcustom12DBText + ",";
                accstring = accstring + "fcustom13DBText=" + fcustom13DBText + ",";
                accstring = accstring + "fcustom14DBText=" + fcustom14DBText + ",";
                accstring = accstring + "fcustom15DBText=" + fcustom15DBText + ",";
                accstring = accstring + "fcustom16DBText=" + fcustom16DBText + ",";

                accstring = accstring + "fcustom1Index=" + fcustom1Index + ",";
                accstring = accstring + "fcustom2Index=" + fcustom2Index + ",";
                accstring = accstring + "fcustom3Index=" + fcustom3Index + ",";
                accstring = accstring + "fcustom4Index=" + fcustom4Index + ",";
                accstring = accstring + "fcustom5Index=" + fcustom5Index + ",";
                accstring = accstring + "fcustom6Index=" + fcustom6Index + ",";
                accstring = accstring + "fcustom7Index=" + fcustom7Index + ",";
                accstring = accstring + "fcustom8Index=" + fcustom8Index + ",";
                accstring = accstring + "fcustom9Index=" + fcustom9Index + ",";
                accstring = accstring + "fcustom10Index=" + fcustom10Index + ",";
                accstring = accstring + "fcustom11Index=" + fcustom11Index + ",";
                accstring = accstring + "fcustom12Index=" + fcustom12Index + ",";
                accstring = accstring + "fcustom13Index=" + fcustom13Index + ",";
                accstring = accstring + "fcustom14Index=" + fcustom14Index + ",";
                accstring = accstring + "fcustom15Index=" + fcustom15Index + ",";
                accstring = accstring + "fcustom16Index=" + fcustom16Index + ",";

                accstring = accstring + "froundoffauto=" + froundoffauto + ",";
                accstring = accstring + "froundoffaccpost=" + froundoffaccpost + ",";

                accstring = accstring + "fstockvalue=" + fstockvalue + ",";



                return accstring;
            }


            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return "";


            }


        }


        public void AutoMaticROFFWithoutAutoMaticRoff(int roffflag, TextBox txttroff, TextBox nettamount, String decmalzero, Double totalvalue)
        {
            try
            {
                if (roffflag == 1)
                {

                    Roundoff(totalvalue, txttroff, nettamount, decmalzero);
                }
                else
                {
                    

                    Double amount = 0;
                    try
                    {
                        amount = totalvalue;
                    }
                    catch
                    {
                        amount = 0;
                    }


                    Double rff = 0;
                    try
                    {
                        rff = Double.Parse(txttroff.Text);
                    }
                    catch
                    {
                        rff = 0;
                    }

                    try
                    {
                        if (rff < 0)
                        {
                            amount = amount + rff;//minus operation
                        }
                        else if (rff > 0)
                        {
                            amount = amount + rff;//addition operation
                        }
                    }
                    catch
                    {

                    }

                    String getroff = LoadDecimalDGV(rff.ToString(), decmalzero);//using in textbox

                    txttroff.Text = getroff;

                    String getnetamount = LoadDecimalDGV(amount.ToString(), decmalzero);

                    nettamount.Text = getnetamount;
                  

                }
            }
            catch
            {
                txttroff.Text = "";

                txttroff.Text = "";
            }
            
        }


        public bool LoadPriceBook(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_productpricebook order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadVoucherType(ComboBox cmb)
        {
            try
            {
                
                //int modulechk = 0;
                //modulechk = LoadModuleFunctions();
                String menuposition = "";
                String subqry = "";
                if (frm_main.instance.modulesw  > 0)
                {
                    if (frm_main.instance.lbl_versioncontrol.Text == "1.1")
                    {

                        subqry = " and ((fl_vouchertypes.fvouchertype between 3000 and 3100) or (fl_vouchertypes.fvouchertype between 1 and 100) or (fl_vouchertypes.fvouchertype between 101 and 200) or (fl_vouchertypes.fvouchertype between 201 and 300) or (fl_vouchertypes.fvouchertype between 301 and 400) or (fl_vouchertypes.fvouchertype between 1001 and 1100) or (fl_vouchertypes.fvouchertype between 3101 and 3200) or (fl_vouchertypes.fvouchertype between 3401 and 3500) or (fl_vouchertypes.fvouchertype between 701 and 800) or (fl_vouchertypes.fvouchertype between 3701 and 3800) or (fl_vouchertypes.fvouchertype between 3801 and 3900) or (fl_vouchertypes.fvouchertype between 3201 and 3300)  or (fl_vouchertypes.fvouchertype between 4101 and 4200)  or (fl_vouchertypes.fvouchertype between 801 and 901) or (fl_vouchertypes.fvouchertype between 3901 and 4001) or (fl_vouchertypes.fvouchertype between 4201 and 4300))";

                        if (frm_main.instance.modulesw == 1)
                        {
                            menuposition = "fmenupostion in(1)";

                            
                        }
                        else if((frm_main.instance.modulesw == 2))
                        {
                            menuposition = "fmenupostion in(1,2)";

                            
                        }
                        else if ((frm_main.instance.modulesw == 3))
                        {
                            menuposition = "fmenupostion in(1,2,3)";


                        }

                    }

                    
                }
                
                

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fvouchertype,fvouchername from fl_vouchertypes where " + menuposition + " "+ subqry + " order by fvouchername", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fvouchername";
                cmb.ValueMember = "fvouchertype";

                cmb.SelectedIndex = -1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public String Loadfinancialyearsetting(int vind, int ffinid)
        {
            String vno = "";

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select fvno from fl_financialyearsetting where fvind=" + vind + " and ffinid=" + ffinid + " ", con);

                DataTable dt = new DataTable();

                da.Fill(dt);
                DataRow dr;
                dr = dt.Rows[0];
                vno = dr["fvno"].ToString();


                con.Close();

                return vno;
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        


        public String GetPrefix(int vind, int ffinid)
        {
            String result = "";

            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select fprefix from fl_financialyearsetting where fvind=" + vind + " and ffinid=" + ffinid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public bool DeleteVnochk(String vno, int voucherindex, int finid, String customtable, String attachtable, String headerposttable, String scrnfootertable)//21092023
        {
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "if not exists (select fvoucherno from fl_data where fvoucherno='" + vno + "' and fvchindex=" + voucherindex + " and ffinid=" + finid + ") Begin Delete " + headerposttable + " from " + headerposttable + " INNER JOIN fl_header ON fl_header.hid = " + headerposttable + ".fhid where fl_header.vno='" + vno + "' and fl_header.vind=" + voucherindex + " and fl_header.ffinid=" + finid + " Delete " + customtable + " from " + customtable + " INNER JOIN fl_header ON fl_header.hid = " + customtable + ".fcustomid where fl_header.vno='" + vno + "' and fl_header.vind=" + voucherindex + " and fl_header.ffinid=" + finid + " Delete " + attachtable + " from " + attachtable + " INNER JOIN fl_header ON fl_header.hid = " + attachtable + ".fattid where fl_header.vno='" + vno + "' and fl_header.vind=" + voucherindex + " and fl_header.ffinid=" + finid + " Delete " + scrnfootertable + " from " + scrnfootertable + " INNER JOIN fl_header ON fl_header.hid = " + scrnfootertable + ".fscreenid where fl_header.vno='" + vno + "' and fl_header.vind=" + voucherindex + " and fl_header.ffinid=" + finid + " delete from fl_header where vno='" + vno + "' and vind=" + voucherindex + " and ffinid=" + finid + " end";

                SqlCommand cmd = new SqlCommand(sqlqry, con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch (Exception E)
            {
                con.Close();

                return false;
            }
        }


        public String GetNextCode(String maxvno)
        {

            try
            {
                String digit = "";

                string charsvno = "";

                char[] vno = maxvno.ToUpper().ToCharArray();
                for (int i = vno.Length - 1; i >= 0; i--)
                {
                    
                    if (char.IsDigit(maxvno, i) == false)
                    {

                        charsvno = maxvno.Substring(0, i + 1);

                        break;
                    }
                    
                    else
                    {
                        digit = digit + vno[i];



                    }
                   
                }

                if (digit != "")
                {
                    char[] array = digit.ToCharArray();

                    Array.Reverse(array);

                    digit = new string(array);

                    int id = 0;
                    id = 1;
                    

                    Int64 value = Int64.Parse(digit) + id;

                    String val=value.ToString("D"+digit.Length);
                    charsvno = charsvno + val;

                   
                }

                


                return charsvno;
            }
            catch
            {
                return "";
            }

        }


        public String GetQuantityDecimalDGV(int currid)
        {
            String zero = "0";
            String outputzero = "";

            try
            {


                int dec = currid;

                for (int i = 1; i <= dec; i++)
                {
                    outputzero = outputzero + zero;

                }

                return outputzero;
            }
            catch
            {
                outputzero = "";
                return outputzero;
            }

        }



        public int GetDecimalFromInventorySetting()
        {
            int result = 0;
            try
            {


                con = connget.Getcompanyconnection();
                string decm = " ";
                decm = "select fdecimal from fl_inventorysettings where fmasterid=0";

                SqlCommand cmd = new SqlCommand(decm, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = (int)(reader["fdecimal"]);

                        con.Close();

                        return result;

                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
                
            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }



        public DataTable GetPreviousLoad(int vind, int ffinid, int grp, int costcenter)
        {
            String vno = "";
            DataTable dt = new DataTable();
            String query = "";
            try
            {

                con = connget.Getcompanyconnection();

                

                if (grp <= 0)
                {
                    query = "select fl_header.hid as hid,fl_header.vno as vno from fl_header inner join fl_data on fl_header.hid = fl_data.fhid where fl_data.fvchindex in (" + vind + ") and fl_data.ffinid in (" + ffinid + ") and fl_data.fcostcenter in(" + costcenter + ") group by fl_header.vno,fl_header.hid ORDER BY LEFT(fl_header.vno ,CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_header.vno, CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno) END,LEN(fl_header.vno)),50)asc";
                }
                
                else
                {
                    query = "select fl_header.hid as hid,fl_header.vno as vno from fl_header inner join fl_data on fl_header.hid = fl_data.fhid where fl_data.fvchindex in (" + vind + ") and fl_data.ffinid in (" + ffinid + ") group by fl_header.vno,fl_header.hid ORDER BY LEFT(fl_header.vno ,CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_header.vno, CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno) END,LEN(fl_header.vno)),50)asc";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }



        }



        



        public String GetDBnameForDGV(String name,String accest)
        {
            String Firstname = "DBname";
            String Lastname = "=" + name;
            String comma=",";
            String final = "";
            String accst = "";
            accst = accest;
            
            try
            {
                int pos = accst.IndexOf(Lastname);

                String remove = accst.Remove(pos);

                

                int pos1 = remove.LastIndexOf(comma) + comma.Length;
                
                String middle = remove.Substring(pos1);

                int pos3 = middle.IndexOf(Firstname) + Firstname.Length;

                middle = middle.Substring(pos3);

                final = middle;
              
                return final;
            }
            catch
            {
                return "";
            }
        }


        public String GetExtraFieldTypes(int cnt,String accstring)
        {
            String Fieldtype = "";
            String Fcolumnindex = "";
            try
            {
                for (int i = 0; i <= cnt; i++)
                {

                    String fdbname = "";
                    String ffieldtype = "";
                    String fview = "";
                    fdbname = Settingvalue(accstring, "DBname" + (i + 1) + "=");
                    ffieldtype = Settingvalue(accstring, "fieldtypes" + (i + 1) + "=");
                    fview = Settingvalue(accstring, "view" + (i + 1) + "=");
                    if (ffieldtype != "")
                    {
                        
                            if (ffieldtype == "Text")
                            {
                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";
                            }
                            else if (ffieldtype == "Decimal")
                            {

                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";
                            }

                            else if (ffieldtype == "Number")
                            {
                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";

                            }

                            else if (ffieldtype == "Multiline Text")
                            {
                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";
                            }


                            else if ((ffieldtype == "Date") || (ffieldtype == "Masked Date"))
                            {
                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";
                            }

                            else if (ffieldtype == "Combobox")
                            {
                                Fieldtype = Fieldtype + fdbname + "=" + ffieldtype + ",";

                                Fcolumnindex = Fcolumnindex + fdbname + "colindex=" + (i + 1) + ",";
                            }
                        }
                    }
                

                Fieldtype = Fieldtype + Fcolumnindex;

                return Fieldtype;
            }

            catch (Exception E)
            {
                return "";

            }

        }


        

        


        public String GetUnitId(String unitname)
        {
            String equal = "=";
            String id = "";
            try
            {
                int pos = unitname.IndexOf(equal) + equal.Length;

                id = unitname.Substring(pos);

                return id;

            }
            catch
            {
                return "";
            }
        }



        public string GetCustomerMasterinformation(int masterid)
        {
            string colIndex = " ";
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetCustomerMasterinformation]";

                cmd.Parameters.AddWithValue("@fmasterid", masterid);

                cmd.Parameters.Add("@fAccounType", SqlDbType.Int);
                cmd.Parameters["@fAccounType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftypeoftexpayer", SqlDbType.Int);
                cmd.Parameters["@ftypeoftexpayer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbusinesstype", SqlDbType.Int);
                cmd.Parameters["@fbusinesstype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditlimit", SqlDbType.Float);
                cmd.Parameters["@fcreditlimit"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditdays", SqlDbType.Float);
                cmd.Parameters["@fcreditdays"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();




                

                int AccounType = (int)cmd.Parameters["@fAccounType"].Value;

                int typeoftexpayer = (int)cmd.Parameters["@ftypeoftexpayer"].Value;

                int businesstype = (int)cmd.Parameters["@fbusinesstype"].Value;

                int state = (int)cmd.Parameters["@fstate"].Value;

                double creditlimit = (double)cmd.Parameters["@fcreditlimit"].Value;

                double creditdays = (double)cmd.Parameters["@fcreditdays"].Value;


                
                con.Close();

                colIndex = "facctype=" + AccounType.ToString() + "," + "ftaxpayer=" + typeoftexpayer.ToString() + "," + "fbusinesstype=" + businesstype.ToString() + "," + "fstate=" + state.ToString() + "," + "flimit=" + creditlimit.ToString() + "," + "fcreddays=" + creditdays.ToString() + ",";
                

                return colIndex;
            }
            catch (SqlException E)
            {

                

                con.Close();

                return "";

            }
        }



        public String Getproduct(int fmid)
        {
            String a = "";

            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetProduct]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);

                cmd.Parameters.Add("@fAccounType", SqlDbType.Int);
                cmd.Parameters["@fAccounType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fproductcategory", SqlDbType.Int);
                cmd.Parameters["@fproductcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fValuationMethod", SqlDbType.Int);
                cmd.Parameters["@fValuationMethod"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcounter", SqlDbType.Int);
                cmd.Parameters["@fcounter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbrand", SqlDbType.Int);
                cmd.Parameters["@fbrand"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fproductloc", SqlDbType.Int);
                cmd.Parameters["@fproductloc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmedicalorrestcategory", SqlDbType.Int);
                cmd.Parameters["@fmedicalorrestcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fSchedule", SqlDbType.Int);
                cmd.Parameters["@fSchedule"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpharmcology", SqlDbType.Int);
                cmd.Parameters["@fpharmcology"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformulation", SqlDbType.Int);
                cmd.Parameters["@fformulation"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmanufacturer", SqlDbType.Int);
                cmd.Parameters["@fmanufacturer"].Direction = ParameterDirection.Output;







                cmd.ExecuteNonQuery();




                int fAccounType = (int)cmd.Parameters["@fAccounType"].Value;

                int fproductcategory = (int)cmd.Parameters["@fproductcategory"].Value;


                int fValuationMethod = (int)cmd.Parameters["@fValuationMethod"].Value;


                int fcounter = (int)cmd.Parameters["@fcounter"].Value;


                int fbrand = (int)cmd.Parameters["@fbrand"].Value;


                int fproductloc = (int)cmd.Parameters["@fproductloc"].Value;


                int fmedicalorrestcategory = (int)cmd.Parameters["@fmedicalorrestcategory"].Value;


                int fSchedule = (int)cmd.Parameters["@fSchedule"].Value;


                int fpharmcology = (int)cmd.Parameters["@fpharmcology"].Value;


                int fformulation = (int)cmd.Parameters["@fformulation"].Value;


                int fmanufacturer = (int)cmd.Parameters["@fmanufacturer"].Value;
  

                con.Close();



                a = "fprodtype=" + fAccounType.ToString() + "," + "fprodcategory=" + fproductcategory.ToString() + "," + "fvaluationmethod =" + fValuationMethod.ToString() + "," + "fcounter=" + fcounter.ToString() + "," + "fbrand=" + fbrand.ToString() + "," + "fprodloc=" + fproductloc.ToString() + "," + "fmedicalcategory=" + fmedicalorrestcategory.ToString() + "," + "fschedule=" + fSchedule.ToString() + "," + "fpharmacology=" + fpharmcology.ToString() + "," + "fformulation=" + fformulation.ToString() + "," + "fmanufacturer=" + fmanufacturer.ToString() + ",";

                return a;

            }



            catch (Exception E)
            {



                con.Close();

                return "";

            }

        }

        public void FormatIntegerDgv(String colname, String value, DataGridView dgv, int index)
        {
            try
            {

                int parsedValue;

                if (!int.TryParse(value, out parsedValue))
                {
                    dgv.Rows[index].Cells["" + colname + ""].Value = "";
                }
            }
            catch { }

        }



        


        public Double GetDgvColumnValuesFormulaSum(DataGridView dgv, int index, String fmula, Double convrates)
        {
            Double val = 0;
            String plus = "+";
            String formula = "";

            try
            {
                if (fmula != "")
                {
                    fmula = fmula + plus;
                }
                try
                {
                    formula = fmula.Substring(0, 1);
                }
                catch
                {

                }
                if (formula == "-")
                {
                    fmula = fmula.Substring(1);
                }
                else
                {
                    fmula = fmula;
                }

                int i = 0;
                int j = 0;
                int k = 0;
                while (i == j)
                {
                    int value = fmula.IndexOf("+");
                    int l = fmula.IndexOf("+") + plus.Length;
                    String text = fmula.Substring(k, value);
                    Double val0 = 0;
                    if (text == "fgross")
                    {
                        
                            try
                            {
                                val0 = Convert.ToDouble(dgv.Rows[index].Cells["" + text + ""].Value.ToString());
                            }
                            catch
                            {
                                val0 = 0;
                            }

                            val0 = val0 * convrates;
                       
                    }
                    else
                    {
                        
                        try
                        {
                            val0 = Convert.ToDouble(dgv.Rows[index].Cells["" + text + ""].Value.ToString());
                        }
                        catch
                        {
                            val0 = 0;
                        }
                    }
                    val = val + val0;

                    

                    fmula = fmula.Remove(k, l);

                    

                    if (fmula == "")
                    {
                        break;
                    }
                    else
                    {
                        i++;
                        j++;
                    }
                    

                }

                return val;

            }
            catch
            {
                return val;
            }

        }


        


        



        public String GetFooterSettings(int voucherindex)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetFooterTransactionSettings]";

                cmd.Parameters.AddWithValue("@fvouindex", voucherindex);

                cmd.Parameters.Add("@finput1dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15dbname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15Text"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@faccountposting1", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting2", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting3", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting4", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting5", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting6", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting7", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting8", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting9", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting10", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting11", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting12", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting13", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting14", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting15", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddtonet1", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet2", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet3", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet4", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet5", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet6", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet7", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet8", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet9", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet10", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet11", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet12", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet13", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet14", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet15", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froff1", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff2", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff3", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff4", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff5", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff6", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff7", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff8", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff9", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff10", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff11", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff12", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff13", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff14", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff15", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpreload1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformula1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformulatype1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype15"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();

                String finput1dtype = (string)cmd.Parameters["@finput1dtype"].Value;
                String finput2dtype = (string)cmd.Parameters["@finput2dtype"].Value;
                String finput3dtype = (string)cmd.Parameters["@finput3dtype"].Value;
                String finput4dtype = (string)cmd.Parameters["@finput4dtype"].Value;
                String finput5dtype = (string)cmd.Parameters["@finput5dtype"].Value;
                String finput6dtype = (string)cmd.Parameters["@finput6dtype"].Value;
                String finput7dtype = (string)cmd.Parameters["@finput7dtype"].Value;
                String finput8dtype = (string)cmd.Parameters["@finput8dtype"].Value;
                String finput9dtype = (string)cmd.Parameters["@finput9dtype"].Value;
                String finput10dtype = (string)cmd.Parameters["@finput10dtype"].Value;
                String finput11dtype = (string)cmd.Parameters["@finput11dtype"].Value;
                String finput12dtype = (string)cmd.Parameters["@finput12dtype"].Value;
                String finput13dtype = (string)cmd.Parameters["@finput13dtype"].Value;
                String finput14dtype = (string)cmd.Parameters["@finput14dtype"].Value;
                String finput15dtype = (string)cmd.Parameters["@finput15dtype"].Value;

                String finput1dbname = (string)cmd.Parameters["@finput1dbname"].Value;
                String finput2dbname = (string)cmd.Parameters["@finput2dbname"].Value;
                String finput3dbname = (string)cmd.Parameters["@finput3dbname"].Value;
                String finput4dbname = (string)cmd.Parameters["@finput4dbname"].Value;
                String finput5dbname = (string)cmd.Parameters["@finput5dbname"].Value;
                String finput6dbname = (string)cmd.Parameters["@finput6dbname"].Value;
                String finput7dbname = (string)cmd.Parameters["@finput7dbname"].Value;
                String finput8dbname = (string)cmd.Parameters["@finput8dbname"].Value;
                String finput9dbname = (string)cmd.Parameters["@finput9dbname"].Value;
                String finput10dbname = (string)cmd.Parameters["@finput10dbname"].Value;
                String finput11dbname = (string)cmd.Parameters["@finput11dbname"].Value;
                String finput12dbname = (string)cmd.Parameters["@finput12dbname"].Value;
                String finput13dbname = (string)cmd.Parameters["@finput13dbname"].Value;
                String finput14dbname = (string)cmd.Parameters["@finput14dbname"].Value;
                String finput15dbname = (string)cmd.Parameters["@finput15dbname"].Value;

                String finput1View = (string)cmd.Parameters["@finput1View"].Value;
                String finput2View = (string)cmd.Parameters["@finput2View"].Value;
                String finput3View = (string)cmd.Parameters["@finput3View"].Value;
                String finput4View = (string)cmd.Parameters["@finput4View"].Value;
                String finput5View = (string)cmd.Parameters["@finput5View"].Value;
                String finput6View = (string)cmd.Parameters["@finput6View"].Value;
                String finput7View = (string)cmd.Parameters["@finput7View"].Value;
                String finput8View = (string)cmd.Parameters["@finput8View"].Value;
                String finput9View = (string)cmd.Parameters["@finput9View"].Value;
                String finput10View = (string)cmd.Parameters["@finput10View"].Value;
                String finput11View = (string)cmd.Parameters["@finput11View"].Value;
                String finput12View = (string)cmd.Parameters["@finput12View"].Value;
                String finput13View = (string)cmd.Parameters["@finput13View"].Value;
                String finput14View = (string)cmd.Parameters["@finput14View"].Value;
                String finput15View = (string)cmd.Parameters["@finput15View"].Value;

                String finput1Text = (string)cmd.Parameters["@finput1Text"].Value;
                String finput2Text = (string)cmd.Parameters["@finput2Text"].Value;
                String finput3Text = (string)cmd.Parameters["@finput3Text"].Value;
                String finput4Text = (string)cmd.Parameters["@finput4Text"].Value;
                String finput5Text = (string)cmd.Parameters["@finput5Text"].Value;
                String finput6Text = (string)cmd.Parameters["@finput6Text"].Value;
                String finput7Text = (string)cmd.Parameters["@finput7Text"].Value;
                String finput8Text = (string)cmd.Parameters["@finput8Text"].Value;
                String finput9Text = (string)cmd.Parameters["@finput9Text"].Value;
                String finput10Text = (string)cmd.Parameters["@finput10Text"].Value;
                String finput11Text = (string)cmd.Parameters["@finput11Text"].Value;
                String finput12Text = (string)cmd.Parameters["@finput12Text"].Value;
                String finput13Text = (string)cmd.Parameters["@finput13Text"].Value;
                String finput14Text = (string)cmd.Parameters["@finput14Text"].Value;
                String finput15Text = (string)cmd.Parameters["@finput15Text"].Value;

                String faccountposting1 = (string)cmd.Parameters["@faccountposting1"].Value;
                String faccountposting2 = (string)cmd.Parameters["@faccountposting2"].Value;
                String faccountposting3 = (string)cmd.Parameters["@faccountposting3"].Value;
                String faccountposting4 = (string)cmd.Parameters["@faccountposting4"].Value;
                String faccountposting5 = (string)cmd.Parameters["@faccountposting5"].Value;
                String faccountposting6 = (string)cmd.Parameters["@faccountposting6"].Value;
                String faccountposting7 = (string)cmd.Parameters["@faccountposting7"].Value;
                String faccountposting8 = (string)cmd.Parameters["@faccountposting8"].Value;
                String faccountposting9 = (string)cmd.Parameters["@faccountposting9"].Value;
                String faccountposting10 = (string)cmd.Parameters["@faccountposting10"].Value;
                String faccountposting11 = (string)cmd.Parameters["@faccountposting11"].Value;
                String faccountposting12 = (string)cmd.Parameters["@faccountposting12"].Value;
                String faccountposting13 = (string)cmd.Parameters["@faccountposting13"].Value;
                String faccountposting14 = (string)cmd.Parameters["@faccountposting14"].Value;
                String faccountposting15 = (string)cmd.Parameters["@faccountposting15"].Value;

                String faddtonet1 = (string)cmd.Parameters["@faddtonet1"].Value;
                String faddtonet2 = (string)cmd.Parameters["@faddtonet2"].Value;
                String faddtonet3 = (string)cmd.Parameters["@faddtonet3"].Value;
                String faddtonet4 = (string)cmd.Parameters["@faddtonet4"].Value;
                String faddtonet5 = (string)cmd.Parameters["@faddtonet5"].Value;
                String faddtonet6 = (string)cmd.Parameters["@faddtonet6"].Value;
                String faddtonet7 = (string)cmd.Parameters["@faddtonet7"].Value;
                String faddtonet8 = (string)cmd.Parameters["@faddtonet8"].Value;
                String faddtonet9 = (string)cmd.Parameters["@faddtonet9"].Value;
                String faddtonet10 = (string)cmd.Parameters["@faddtonet10"].Value;
                String faddtonet11 = (string)cmd.Parameters["@faddtonet11"].Value;
                String faddtonet12 = (string)cmd.Parameters["@faddtonet12"].Value;
                String faddtonet13 = (string)cmd.Parameters["@faddtonet13"].Value;
                String faddtonet14 = (string)cmd.Parameters["@faddtonet14"].Value;
                String faddtonet15 = (string)cmd.Parameters["@faddtonet15"].Value;

                String froff1 = (string)cmd.Parameters["@froff1"].Value;
                String froff2 = (string)cmd.Parameters["@froff2"].Value;
                String froff3 = (string)cmd.Parameters["@froff3"].Value;
                String froff4 = (string)cmd.Parameters["@froff4"].Value;
                String froff5 = (string)cmd.Parameters["@froff5"].Value;
                String froff6 = (string)cmd.Parameters["@froff6"].Value;
                String froff7 = (string)cmd.Parameters["@froff7"].Value;
                String froff8 = (string)cmd.Parameters["@froff8"].Value;
                String froff9 = (string)cmd.Parameters["@froff9"].Value;
                String froff10 = (string)cmd.Parameters["@froff10"].Value;
                String froff11 = (string)cmd.Parameters["@froff11"].Value;
                String froff12 = (string)cmd.Parameters["@froff12"].Value;
                String froff13 = (string)cmd.Parameters["@froff13"].Value;
                String froff14 = (string)cmd.Parameters["@froff14"].Value;
                String froff15 = (string)cmd.Parameters["@froff15"].Value;

                String fpreload1 = (string)cmd.Parameters["@fpreload1"].Value;
                String fpreload2 = (string)cmd.Parameters["@fpreload2"].Value;
                String fpreload3 = (string)cmd.Parameters["@fpreload3"].Value;
                String fpreload4 = (string)cmd.Parameters["@fpreload4"].Value;
                String fpreload5 = (string)cmd.Parameters["@fpreload5"].Value;
                String fpreload6 = (string)cmd.Parameters["@fpreload6"].Value;
                String fpreload7 = (string)cmd.Parameters["@fpreload7"].Value;
                String fpreload8 = (string)cmd.Parameters["@fpreload8"].Value;
                String fpreload9 = (string)cmd.Parameters["@fpreload9"].Value;
                String fpreload10 = (string)cmd.Parameters["@fpreload10"].Value;
                String fpreload11 = (string)cmd.Parameters["@fpreload11"].Value;
                String fpreload12 = (string)cmd.Parameters["@fpreload12"].Value;
                String fpreload13 = (string)cmd.Parameters["@fpreload13"].Value;
                String fpreload14 = (string)cmd.Parameters["@fpreload14"].Value;
                String fpreload15 = (string)cmd.Parameters["@fpreload15"].Value;

                String fformula1 = (string)cmd.Parameters["@fformula1"].Value;
                String fformula2 = (string)cmd.Parameters["@fformula2"].Value;
                String fformula3 = (string)cmd.Parameters["@fformula3"].Value;
                String fformula4 = (string)cmd.Parameters["@fformula4"].Value;
                String fformula5 = (string)cmd.Parameters["@fformula5"].Value;
                String fformula6 = (string)cmd.Parameters["@fformula6"].Value;
                String fformula7 = (string)cmd.Parameters["@fformula7"].Value;
                String fformula8 = (string)cmd.Parameters["@fformula8"].Value;
                String fformula9 = (string)cmd.Parameters["@fformula9"].Value;
                String fformula10 = (string)cmd.Parameters["@fformula10"].Value;
                String fformula11 = (string)cmd.Parameters["@fformula11"].Value;
                String fformula12 = (string)cmd.Parameters["@fformula12"].Value;
                String fformula13 = (string)cmd.Parameters["@fformula13"].Value;
                String fformula14 = (string)cmd.Parameters["@fformula14"].Value;
                String fformula15 = (string)cmd.Parameters["@fformula15"].Value;

                String fformulatype1 = (string)cmd.Parameters["@fformulatype1"].Value;
                String fformulatype2 = (string)cmd.Parameters["@fformulatype2"].Value;
                String fformulatype3 = (string)cmd.Parameters["@fformulatype3"].Value;
                String fformulatype4 = (string)cmd.Parameters["@fformulatype4"].Value;
                String fformulatype5 = (string)cmd.Parameters["@fformulatype5"].Value;
                String fformulatype6 = (string)cmd.Parameters["@fformulatype6"].Value;
                String fformulatype7 = (string)cmd.Parameters["@fformulatype7"].Value;
                String fformulatype8 = (string)cmd.Parameters["@fformulatype8"].Value;
                String fformulatype9 = (string)cmd.Parameters["@fformulatype9"].Value;
                String fformulatype10 = (string)cmd.Parameters["@fformulatype10"].Value;
                String fformulatype11 = (string)cmd.Parameters["@fformulatype11"].Value;
                String fformulatype12 = (string)cmd.Parameters["@fformulatype12"].Value;
                String fformulatype13 = (string)cmd.Parameters["@fformulatype13"].Value;
                String fformulatype14 = (string)cmd.Parameters["@fformulatype14"].Value;
                String fformulatype15 = (string)cmd.Parameters["@fformulatype15"].Value;

                String accstring = "";

                accstring = accstring + "finput1dtype=" + finput1dtype + ",";
                accstring = accstring + "finput2dtype=" + finput2dtype + ",";
                accstring = accstring + "finput3dtype=" + finput3dtype + ",";
                accstring = accstring + "finput4dtype=" + finput4dtype + ",";
                accstring = accstring + "finput5dtype=" + finput5dtype + ",";
                accstring = accstring + "finput6dtype=" + finput6dtype + ",";
                accstring = accstring + "finput7dtype=" + finput7dtype + ",";
                accstring = accstring + "finput8dtype=" + finput8dtype + ",";
                accstring = accstring + "finput9dtype=" + finput9dtype + ",";
                accstring = accstring + "finput10dtype=" + finput10dtype + ",";
                accstring = accstring + "finput11dtype=" + finput11dtype + ",";
                accstring = accstring + "finput12dtype=" + finput12dtype + ",";
                accstring = accstring + "finput13dtype=" + finput13dtype + ",";
                accstring = accstring + "finput14dtype=" + finput14dtype + ",";
                accstring = accstring + "finput15dtype=" + finput15dtype + ",";


                accstring = accstring + "finput1dbname=" + finput1dbname + ",";
                accstring = accstring + "finput2dbname=" + finput2dbname + ",";
                accstring = accstring + "finput3dbname=" + finput3dbname + ",";
                accstring = accstring + "finput4dbname=" + finput4dbname + ",";
                accstring = accstring + "finput5dbname=" + finput5dbname + ",";
                accstring = accstring + "finput6dbname=" + finput6dbname + ",";
                accstring = accstring + "finput7dbname=" + finput7dbname + ",";
                accstring = accstring + "finput8dbname=" + finput8dbname + ",";
                accstring = accstring + "finput9dbname=" + finput9dbname + ",";
                accstring = accstring + "finput10dbname=" + finput10dbname + ",";
                accstring = accstring + "finput11dbname=" + finput11dbname + ",";
                accstring = accstring + "finput12dbname=" + finput12dbname + ",";
                accstring = accstring + "finput13dbname=" + finput13dbname + ",";
                accstring = accstring + "finput14dbname=" + finput14dbname + ",";
                accstring = accstring + "finput15dbname=" + finput15dbname + ",";

                accstring = accstring + "finput1View=" + finput1View + ",";
                accstring = accstring + "finput2View=" + finput2View + ",";
                accstring = accstring + "finput3View=" + finput3View + ",";
                accstring = accstring + "finput4View=" + finput4View + ",";
                accstring = accstring + "finput5View=" + finput5View + ",";
                accstring = accstring + "finput6View=" + finput6View + ",";
                accstring = accstring + "finput7View=" + finput7View + ",";
                accstring = accstring + "finput8View=" + finput8View + ",";
                accstring = accstring + "finput9View=" + finput9View + ",";
                accstring = accstring + "finput10View=" + finput10View + ",";
                accstring = accstring + "finput11View=" + finput11View + ",";
                accstring = accstring + "finput12View=" + finput12View + ",";
                accstring = accstring + "finput13View=" + finput13View + ",";
                accstring = accstring + "finput14View=" + finput14View + ",";
                accstring = accstring + "finput15View=" + finput15View + ",";

                accstring = accstring + "finput1Text=" + finput1Text + ",";
                accstring = accstring + "finput2Text=" + finput2Text + ",";
                accstring = accstring + "finput3Text=" + finput3Text + ",";
                accstring = accstring + "finput4Text=" + finput4Text + ",";
                accstring = accstring + "finput5Text=" + finput5Text + ",";
                accstring = accstring + "finput6Text=" + finput6Text + ",";
                accstring = accstring + "finput7Text=" + finput7Text + ",";
                accstring = accstring + "finput8Text=" + finput8Text + ",";
                accstring = accstring + "finput9Text=" + finput9Text + ",";
                accstring = accstring + "finput10Text=" + finput10Text + ",";
                accstring = accstring + "finput11Text=" + finput11Text + ",";
                accstring = accstring + "finput12Text=" + finput12Text + ",";
                accstring = accstring + "finput13Text=" + finput13Text + ",";
                accstring = accstring + "finput14Text=" + finput14Text + ",";
                accstring = accstring + "finput15Text=" + finput15Text + ",";


                accstring = accstring + "faccountposting1=" + faccountposting1 + ",";
                accstring = accstring + "faccountposting2=" + faccountposting2 + ",";
                accstring = accstring + "faccountposting3=" + faccountposting3 + ",";
                accstring = accstring + "faccountposting4=" + faccountposting4 + ",";
                accstring = accstring + "faccountposting5=" + faccountposting5 + ",";
                accstring = accstring + "faccountposting6=" + faccountposting6 + ",";
                accstring = accstring + "faccountposting7=" + faccountposting7 + ",";
                accstring = accstring + "faccountposting8=" + faccountposting8 + ",";
                accstring = accstring + "faccountposting9=" + faccountposting9 + ",";
                accstring = accstring + "faccountposting10=" + faccountposting10 + ",";
                accstring = accstring + "faccountposting11=" + faccountposting11 + ",";
                accstring = accstring + "faccountposting12=" + faccountposting12 + ",";
                accstring = accstring + "faccountposting13=" + faccountposting13 + ",";
                accstring = accstring + "faccountposting14=" + faccountposting14 + ",";
                accstring = accstring + "faccountposting15=" + faccountposting15 + ",";

                accstring = accstring + "faddtonet1=" + faddtonet1 + ",";
                accstring = accstring + "faddtonet2=" + faddtonet2 + ",";
                accstring = accstring + "faddtonet3=" + faddtonet3 + ",";
                accstring = accstring + "faddtonet4=" + faddtonet4 + ",";
                accstring = accstring + "faddtonet5=" + faddtonet5 + ",";
                accstring = accstring + "faddtonet6=" + faddtonet6 + ",";
                accstring = accstring + "faddtonet7=" + faddtonet7 + ",";
                accstring = accstring + "faddtonet8=" + faddtonet8 + ",";
                accstring = accstring + "faddtonet9=" + faddtonet9 + ",";
                accstring = accstring + "faddtonet10=" + faddtonet10 + ",";
                accstring = accstring + "faddtonet11=" + faddtonet11 + ",";
                accstring = accstring + "faddtonet12=" + faddtonet12 + ",";
                accstring = accstring + "faddtonet13=" + faddtonet13 + ",";
                accstring = accstring + "faddtonet14=" + faddtonet14 + ",";
                accstring = accstring + "faddtonet15=" + faddtonet15 + ",";


                accstring = accstring + "froff1=" + froff1 + ",";
                accstring = accstring + "froff2=" + froff2 + ",";
                accstring = accstring + "froff3=" + froff3 + ",";
                accstring = accstring + "froff4=" + froff4 + ",";
                accstring = accstring + "froff5=" + froff5 + ",";
                accstring = accstring + "froff6=" + froff6 + ",";
                accstring = accstring + "froff7=" + froff7 + ",";
                accstring = accstring + "froff8=" + froff8 + ",";
                accstring = accstring + "froff9=" + froff9 + ",";
                accstring = accstring + "froff10=" + froff10 + ",";
                accstring = accstring + "froff11=" + froff11 + ",";
                accstring = accstring + "froff12=" + froff12 + ",";
                accstring = accstring + "froff13=" + froff13 + ",";
                accstring = accstring + "froff14=" + froff14 + ",";
                accstring = accstring + "froff15=" + froff15 + ",";


                accstring = accstring + "fpreload1=" + fpreload1 + ",";
                accstring = accstring + "fpreload2=" + fpreload2 + ",";
                accstring = accstring + "fpreload3=" + fpreload3 + ",";
                accstring = accstring + "fpreload4=" + fpreload4 + ",";
                accstring = accstring + "fpreload5=" + fpreload5 + ",";
                accstring = accstring + "fpreload6=" + fpreload6 + ",";
                accstring = accstring + "fpreload7=" + fpreload7 + ",";
                accstring = accstring + "fpreload8=" + fpreload8 + ",";
                accstring = accstring + "fpreload9=" + fpreload9 + ",";
                accstring = accstring + "fpreload10=" + fpreload10 + ",";
                accstring = accstring + "fpreload11=" + fpreload11 + ",";
                accstring = accstring + "fpreload12=" + fpreload12 + ",";
                accstring = accstring + "fpreload13=" + fpreload13 + ",";
                accstring = accstring + "fpreload14=" + fpreload14 + ",";
                accstring = accstring + "fpreload15=" + fpreload15 + ",";


                accstring = accstring + "fformula1=" + fformula1 + ",";
                accstring = accstring + "fformula2=" + fformula2 + ",";
                accstring = accstring + "fformula3=" + fformula3 + ",";
                accstring = accstring + "fformula4=" + fformula4 + ",";
                accstring = accstring + "fformula5=" + fformula5 + ",";
                accstring = accstring + "fformula6=" + fformula6 + ",";
                accstring = accstring + "fformula7=" + fformula7 + ",";
                accstring = accstring + "fformula8=" + fformula8 + ",";
                accstring = accstring + "fformula9=" + fformula9 + ",";
                accstring = accstring + "fformula10=" + fformula10 + ",";
                accstring = accstring + "fformula11=" + fformula11 + ",";
                accstring = accstring + "fformula12=" + fformula12 + ",";
                accstring = accstring + "fformula13=" + fformula13 + ",";
                accstring = accstring + "fformula14=" + fformula14 + ",";
                accstring = accstring + "fformula15=" + fformula15 + ",";


                accstring = accstring + "fformulatype1=" + fformulatype1 + ",";
                accstring = accstring + "fformulatype2=" + fformulatype2 + ",";
                accstring = accstring + "fformulatype3=" + fformulatype3 + ",";
                accstring = accstring + "fformulatype4=" + fformulatype4 + ",";
                accstring = accstring + "fformulatype5=" + fformulatype5 + ",";
                accstring = accstring + "fformulatype6=" + fformulatype6 + ",";
                accstring = accstring + "fformulatype7=" + fformulatype7 + ",";
                accstring = accstring + "fformulatype8=" + fformulatype8 + ",";
                accstring = accstring + "fformulatype9=" + fformulatype9 + ",";
                accstring = accstring + "fformulatype10=" + fformulatype10 + ",";
                accstring = accstring + "fformulatype11=" + fformulatype11 + ",";
                accstring = accstring + "fformulatype12=" + fformulatype12 + ",";
                accstring = accstring + "fformulatype13=" + fformulatype13 + ",";
                accstring = accstring + "fformulatype14=" + fformulatype14 + ",";
                accstring = accstring + "fformulatype15=" + fformulatype15 + ",";

                con.Close();

                return accstring;

            }
            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return "";


            }

        }



        


        public String SettingForGetUnitEqualAfter(String name, String equal)
        {
            String finalstring = "";
            try
            {
                int pos = name.IndexOf(equal)+equal.Length;

                finalstring = name.Substring(pos);
               
                return finalstring;
            }
            catch
            {
                return finalstring;
            }
        }


        


        public String Getscreenfooter(int hid)
        {
            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getfooter]";
                cmd.Parameters.AddWithValue("@fmasid", hid);

                cmd.Parameters.Add("@fscreenper0", SqlDbType.Float);
                cmd.Parameters["@fscreenper0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue0", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost0", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper1", SqlDbType.Float);
                cmd.Parameters["@fscreenper1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue1", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost1", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper2", SqlDbType.Float);
                cmd.Parameters["@fscreenper2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue2", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost2", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper3", SqlDbType.Float);
                cmd.Parameters["@fscreenper3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue3", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost3", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper4", SqlDbType.Float);
                cmd.Parameters["@fscreenper4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue4", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost4", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost4"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper5", SqlDbType.Float);
                cmd.Parameters["@fscreenper5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue5", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost5", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost5"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper6", SqlDbType.Float);
                cmd.Parameters["@fscreenper6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue6", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost6", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost6"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper7", SqlDbType.Float);
                cmd.Parameters["@fscreenper7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue7", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost7", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost7"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper8", SqlDbType.Float);
                cmd.Parameters["@fscreenper8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue8", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost8", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost8"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper9", SqlDbType.Float);
                cmd.Parameters["@fscreenper9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue9", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost9", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost9"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper10", SqlDbType.Float);
                cmd.Parameters["@fscreenper10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue10", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost10", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper11", SqlDbType.Float);
                cmd.Parameters["@fscreenper11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue11", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost11", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper12", SqlDbType.Float);
                cmd.Parameters["@fscreenper12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue12", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost12", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper13", SqlDbType.Float);
                cmd.Parameters["@fscreenper13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue13", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost13", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper14", SqlDbType.Float);
                cmd.Parameters["@fscreenper14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue14", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost14", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper15", SqlDbType.Float);
                cmd.Parameters["@fscreenper15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue15", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost15", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper16", SqlDbType.Float);
                cmd.Parameters["@fscreenper16"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue16", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue16"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost16", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost16"].Direction = ParameterDirection.Output;




                cmd.ExecuteNonQuery();



                double screenper0 = (double)cmd.Parameters["@fscreenper0"].Value;

                double screenvalue0 = (double)cmd.Parameters["@fscreenvalue0"].Value;

                int screenAccpost0 = (int)cmd.Parameters["@fscreenAccpost0"].Value;
                
                double screenper1 = (double)cmd.Parameters["@fscreenper1"].Value;

                double screenvalue1 = (double)cmd.Parameters["@fscreenvalue1"].Value;
                
                int screenAccpost1 = (int)cmd.Parameters["@fscreenAccpost1"].Value;
                
                double screenper2 = (double)cmd.Parameters["@fscreenper2"].Value;

                double screenvalue2 = (double)cmd.Parameters["@fscreenvalue2"].Value;

                int screenAccpost2 = (int)cmd.Parameters["@fscreenAccpost2"].Value;
               
                double screenper3 = (double)cmd.Parameters["@fscreenper3"].Value;
                
                double screenvalue3 = (double)cmd.Parameters["@fscreenvalue3"].Value;
                

                int screenAccpost3 = (int)cmd.Parameters["@fscreenAccpost3"].Value;
               

                double screenper4 = (double)cmd.Parameters["@fscreenper4"].Value;
                

                double screenvalue4 = (double)cmd.Parameters["@fscreenvalue4"].Value;
                


                int screenAccpost4 = (int)cmd.Parameters["@fscreenAccpost4"].Value;
                

                double screenper5 = (double)cmd.Parameters["@fscreenper5"].Value;
                

                double screenvalue5 = (double)cmd.Parameters["@fscreenvalue5"].Value;
                

                int screenAccpost5 = (int)cmd.Parameters["@fscreenAccpost5"].Value;
               
                double screenper6 = (double)cmd.Parameters["@fscreenper6"].Value;
                

                double screenvalue6 = (double)cmd.Parameters["@fscreenvalue6"].Value;
                

                int screenAccpost6 = (int)cmd.Parameters["@fscreenAccpost6"].Value;
                
                double screenper7 = (double)cmd.Parameters["@fscreenper7"].Value;
                
                double screenvalue7 = (double)cmd.Parameters["@fscreenvalue7"].Value;
                

                int screenAccpost7 = (int)cmd.Parameters["@fscreenAccpost7"].Value;
               
                double screenper8 = (double)cmd.Parameters["@fscreenper8"].Value;
                
                double screenvalue8 = (double)cmd.Parameters["@fscreenvalue8"].Value;
                

                int screenAccpost8 = (int)cmd.Parameters["@fscreenAccpost8"].Value;
                

                double screenper9 = (double)cmd.Parameters["@fscreenper9"].Value;
                

                double screenvalue9 = (double)cmd.Parameters["@fscreenvalue9"].Value;
                

                int screenAccpost9 = (int)cmd.Parameters["@fscreenAccpost9"].Value;
                

                double screenper10 = (double)cmd.Parameters["@fscreenper10"].Value;
               
                double screenvalue10 = (double)cmd.Parameters["@fscreenvalue10"].Value;
               
                int screenAccpost10 = (int)cmd.Parameters["@fscreenAccpost10"].Value;
               
                double screenper11 = (double)cmd.Parameters["@fscreenper11"].Value;
                

                double screenvalue11 = (double)cmd.Parameters["@fscreenvalue11"].Value;
                
                int screenAccpost11 = (int)cmd.Parameters["@fscreenAccpost11"].Value;
                

                double screenper12 = (double)cmd.Parameters["@fscreenper12"].Value;
               

                double screenvalue12 = (double)cmd.Parameters["@fscreenvalue12"].Value;
                

                int screenAccpost12 = (int)cmd.Parameters["@fscreenAccpost12"].Value;
                

                double screenper13 = (double)cmd.Parameters["@fscreenper13"].Value;
               

                double screenvalue13 = (double)cmd.Parameters["@fscreenvalue13"].Value;
                

                int screenAccpost13 = (int)cmd.Parameters["@fscreenAccpost13"].Value;
                

                double screenper14 = (double)cmd.Parameters["@fscreenper14"].Value;
               

                double screenvalue14 = (double)cmd.Parameters["@fscreenvalue14"].Value;
               
                int screenAccpost14 = (int)cmd.Parameters["@fscreenAccpost14"].Value;
                

                double screenper15 = (double)cmd.Parameters["@fscreenper15"].Value;
                
                double screenvalue15 = (double)cmd.Parameters["@fscreenvalue15"].Value;
                
                int screenAccpost15 = (int)cmd.Parameters["@fscreenAccpost15"].Value;
                
                double screenper16 = (double)cmd.Parameters["@fscreenper16"].Value;
                

                double screenvalue16 = (double)cmd.Parameters["@fscreenvalue16"].Value;
               


                int screenAccpost16 = (int)cmd.Parameters["@fscreenAccpost16"].Value;
                

                String footer = "";

                footer = footer + "input0=" + screenper0 + ",";
                footer = footer + "fscreenvalue0=" + screenvalue0 + ",";
                footer = footer + "fscreenAccpost0=" + screenAccpost0 + ",";

                footer = footer + "input1=" + screenper1 + ",";
                footer = footer + "fscreenvalue1=" + screenvalue1 + ",";
                footer = footer + "fscreenAccpost=" + screenAccpost1 + ",";



                footer = footer + "input2=" + screenper2 + ",";
                footer = footer + "fscreenvalue2=" + screenvalue2 + ",";
                footer = footer + "fscreenAccpost2=" + screenAccpost2 + ",";


                footer = footer + "input3=" + screenper3 + ",";
                footer = footer + "fscreenvalue3=" + screenvalue3 + ",";
                footer = footer + "fscreenAccpost3=" + screenAccpost3 + ",";


                footer = footer + "input4=" + screenper4 + ",";
                footer = footer + "fscreenvalue4=" + screenvalue4 + ",";
                footer = footer + "fscreenAccpost4=" + screenAccpost4 + ",";


                footer = footer + "input5=" + screenper5 + ",";
                footer = footer + "fscreenvalue5=" + screenvalue5 + ",";
                footer = footer + "fscreenAccpost5=" + screenAccpost5 + ",";


                footer = footer + "input6=" + screenper6 + ",";
                footer = footer + "fscreenvalue6=" + screenvalue6 + ",";
                footer = footer + "fscreenAccpost6=" + screenAccpost6 + ",";


                footer = footer + "input7=" + screenper7 + ",";
                footer = footer + "fscreenvalue7=" + screenvalue7 + ",";
                footer = footer + "fscreenAccpost7=" + screenAccpost7 + ",";


                footer = footer + "input8=" + screenper8 + ",";
                footer = footer + "fscreenvalue8=" + screenvalue8 + ",";
                footer = footer + "fscreenAccpost8=" + screenAccpost8 + ",";


                footer = footer + "input9=" + screenper9 + ",";
                footer = footer + "fscreenvalue9=" + screenvalue9 + ",";
                footer = footer + "fscreenAccpost9=" + screenAccpost9 + ",";


                footer = footer + "input10=" + screenper10 + ",";
                footer = footer + "fscreenvalue10=" + screenvalue10 + ",";
                footer = footer + "fscreenAccpost10=" + screenAccpost10 + ",";


                footer = footer + "input11=" + screenper11 + ",";
                footer = footer + "fscreenvalue11=" + screenvalue11 + ",";
                footer = footer + "fscreenAccpost11=" + screenAccpost11 + ",";


                footer = footer + "input12=" + screenper12 + ",";
                footer = footer + "fscreenvalue12=" + screenvalue12 + ",";
                footer = footer + "fscreenAccpost12=" + screenAccpost12 + ",";


                footer = footer + "input13=" + screenper13 + ",";
                footer = footer + "fscreenvalue13=" + screenvalue13 + ",";
                footer = footer + "fscreenAccpost13=" + screenAccpost13 + ",";


                footer = footer + "input14=" + screenper14 + ",";
                footer = footer + "fscreenvalue14=" + screenvalue14 + ",";
                footer = footer + "fscreenAccpost14=" + screenAccpost14 + ",";


                footer = footer + "input15=" + screenper15 + ",";
                footer = footer + "fscreenvalue15=" + screenvalue15 + ",";
                footer = footer + "fscreenAccpost15=" + screenAccpost15 + ",";


                footer = footer + "input16=" + screenper16 + ",";
                footer = footer + "fscreenvalue16=" + screenvalue16 + ",";
                footer = footer + "fscreenAccpost16=" + screenAccpost16 + ",";





                

                con.Close();

                return footer;
            }

            catch (Exception E)
            {

                

                con.Close();

                return "";

            }

        }

        



        public int GetMaxBodyid(String voucherno,int vindex,int finid)
        {
            int result = 0;
            try
            {
                con = connget.Getcompanyconnection();


                SqlCommand command = new SqlCommand("select max(fbid) from fl_data where fvoucherno='" + voucherno + "' and fvchindex=" + vindex + " and ffinid=" + finid + "", con);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();
                        return result;
                    }
                }
            }
            catch (Exception E)
            {
                con.Close();
                return result;
            }
        }



        


        public bool Getheader(int hid, ComboBox cmbcurrency, TextBox custorderno, DateTimePicker custorderdate, Label createdondt, Label editedondt, Label createdonheading, Label editedonheading, Label username)
        {

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getheader]";
                cmd.Parameters.AddWithValue("@fmasid", hid);

                cmd.Parameters.Add("@Version", SqlDbType.VarChar, 50);
                cmd.Parameters["@Version"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@Nofitems", SqlDbType.Int);
                cmd.Parameters["@Nofitems"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcurrency", SqlDbType.Int);
                cmd.Parameters["@fcurrency"].Direction = ParameterDirection.Output;

                

                cmd.Parameters.Add("@fuserid", SqlDbType.VarChar,70);
                cmd.Parameters["@fuserid"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@frole", SqlDbType.Int);
                cmd.Parameters["@frole"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@creationdate", SqlDbType.VarChar, 50);
                cmd.Parameters["@creationdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@creationtime", SqlDbType.VarChar, 50);
                cmd.Parameters["@creationtime"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@lasteditdate", SqlDbType.VarChar, 50);
                cmd.Parameters["@lasteditdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@lastedittime", SqlDbType.VarChar, 50);
                cmd.Parameters["@lastedittime"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@authorflag1", SqlDbType.Int);
                cmd.Parameters["@authorflag1"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@authorflag2", SqlDbType.Int);
                cmd.Parameters["@authorflag2"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@authorflag3", SqlDbType.Int);
                cmd.Parameters["@authorflag3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@vind", SqlDbType.Int);
                cmd.Parameters["@vind"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@vno", SqlDbType.VarChar, 50);
                cmd.Parameters["@vno"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr0", SqlDbType.Int);
                cmd.Parameters["@appr0"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr1", SqlDbType.Int);
                cmd.Parameters["@appr1"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr2", SqlDbType.Int);
                cmd.Parameters["@appr2"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr3", SqlDbType.Int);
                cmd.Parameters["@appr3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr4", SqlDbType.Int);
                cmd.Parameters["@appr4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@appr5", SqlDbType.Int);
                cmd.Parameters["@appr5"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fgross", SqlDbType.Float);
                cmd.Parameters["@fgross"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxable", SqlDbType.Float);
                cmd.Parameters["@ftaxable"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoicetot", SqlDbType.Float);
                cmd.Parameters["@finvoicetot"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreeno", SqlDbType.Int);
                cmd.Parameters["@fscreeno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@isprint", SqlDbType.Int);
                cmd.Parameters["@isprint"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@printlayoutno", SqlDbType.Int);
                cmd.Parameters["@printlayoutno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@Computername", SqlDbType.VarChar, 100);
                cmd.Parameters["@Computername"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffinid", SqlDbType.Int);
                cmd.Parameters["@ffinid"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcustomerorderno ", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustomerorderno "].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustomerorderdate", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustomerorderdate"].Direction = ParameterDirection.Output;





                cmd.ExecuteNonQuery();



                String fVersion = (string)cmd.Parameters["@Version"].Value;
                

                int fNofitems = (int)cmd.Parameters["@Nofitems"].Value;
                

                int currency = (int)cmd.Parameters["@fcurrency"].Value;

                cmbcurrency.SelectedValue = currency;
                

                String userid = (String)cmd.Parameters["@fuserid"].Value;
                
                username.Text = userid;
                
                

                int role = (int)cmd.Parameters["@frole"].Value;
                

                int fauthorflag1 = (int)cmd.Parameters["@authorflag1"].Value;
                


                int fauthorflag2 = (int)cmd.Parameters["@authorflag2"].Value;
                


                int fauthorflag3 = (int)cmd.Parameters["@authorflag3"].Value;
                

                int fvind = (int)cmd.Parameters["@vind"].Value;
                

                String fvno = (string)cmd.Parameters["@vno"].Value;
                

                int fappr0 = (int)cmd.Parameters["@appr0"].Value;
                

                int fappr1 = (int)cmd.Parameters["@appr1"].Value;
                

                int fappr2 = (int)cmd.Parameters["@appr2"].Value;

                int fappr3 = (int)cmd.Parameters["@appr3"].Value;
               

                int fappr4 = (int)cmd.Parameters["@appr4"].Value;
                

                int fappr5 = (int)cmd.Parameters["@appr5"].Value;
                


                double gross = (double)cmd.Parameters["@fgross"].Value;
               

                double taxable = (double)cmd.Parameters["@ftaxable"].Value;
                

                double invoicetot = (double)cmd.Parameters["@finvoicetot"].Value;
                


                int screeno = (int)cmd.Parameters["@fscreeno"].Value;
               

                int fisprint = (int)cmd.Parameters["@isprint"].Value;
               

                int fprintlayoutno = (int)cmd.Parameters["@printlayoutno"].Value;
                

                String fComputername = (string)cmd.Parameters["@Computername"].Value;
               
                int finid = (int)cmd.Parameters["@ffinid"].Value;
                

                String customerorderno = (string)cmd.Parameters["@fcustomerorderno "].Value;
                custorderno.Text = customerorderno;

                String customerorderdate = (string)cmd.Parameters["@fcustomerorderdate"].Value;
                custorderdate.Text = customerorderdate;




                String fcreationdt = (String)cmd.Parameters["@creationdate"].Value;
                String fcreationtime = (String)cmd.Parameters["@creationtime"].Value;

                
                createdonheading.Text = "Created On : ";
                createdondt.Text = fcreationtime;
                String flasteditdt = (String)cmd.Parameters["@lasteditdate"].Value;
                String flastedittime = (String)cmd.Parameters["@lastedittime"].Value;
               
                editedonheading.Text = "Modified On : ";
                editedondt.Text = flastedittime;



                con.Close();

                return true;
            }

            catch (Exception E)
            {

              

                con.Close();

                return false;

            }

        }


        


        public String GetMaxPrefix(String maxvno)
        {

            try
            {


                string charsvno = "";
                string digit = "";

                char[] vno = maxvno.ToUpper().ToCharArray();
                

                for(int i = vno.Length - 1; i >= 0; i--)
                {
                    if (char.IsDigit(maxvno,i) == false)
                    {
                       
                        charsvno = maxvno.Substring(0, i+1);

                        break;
                    }
                    
                   
                }

                

                return charsvno;
            }
            catch
            {
                return "";
            }

        }


        public String MaxNo(String maxvno)
        {

            try
            {


                string charsvno = "";
                string digit = "";

                char[] vno = maxvno.ToUpper().ToCharArray();
                

                for (int i = vno.Length - 1; i >= 0; i--)
                {
                    if (char.IsDigit(maxvno, i) == false)
                    {

                        

                        break;
                    }
                    else
                    {
                        digit = digit + vno[i];

                        

                    }

                }

                if (digit!="")
                {
                    char[] array = digit.ToCharArray();

                    Array.Reverse(array);

                    digit = new string(array);
                }



                return digit;
            }
            catch
            {
                return "";
            }

        }


        public String MinusVouchernumber(String maxvno,String minvoucherLength)
        {

            try
            {
                int flag = 0;
                String digit = "";
                string charsvno = "";

                char[] vno = maxvno.ToUpper().ToCharArray();
                

                    for (int i = vno.Length - 1; i >= 0; i--)
                    {
                        
                        
                        if (char.IsDigit(maxvno, i) == false)
                        {

                            charsvno = maxvno.Substring(0, i + 1);

                            flag = 1;

                            break;
                        }
                       
                        else
                        {
                            digit = digit + vno[i];



                        }
                    }

                    if (digit != "")
                    {
                        char[] array = digit.ToCharArray();

                        Array.Reverse(array);

                        digit = new string(array);

                        int id = 0;
                        id = 1;
                        

                        Int64 value = Int64.Parse(digit) - id;

                        String v = minvoucherLength;

                       
                        int l = 0;
                        if (flag == 1)
                        {
                            if (digit.Length == minvoucherLength.Length)
                            {
                                l = digit.Length;
                            }
                            else if (digit.Length > minvoucherLength.Length)
                            {
                                l = minvoucherLength.Length;
                            }
                            
                           
                        }
                        else
                        {
                            if (digit.Length == minvoucherLength.Length)
                            {
                                l = digit.Length;
                            }
                            else if (digit.Length > minvoucherLength.Length)
                            {
                                l = minvoucherLength.Length;
                           
                            }
                            
                        }

                        String val = value.ToString("D" + (l));
                        charsvno = charsvno + val;

                        
                    }
                

                


                return charsvno;
            }
            catch
            {
                return "";
            }

        }

        public String ToUpperCharacter(String maxvno)
        {

            try
            {


                string charsvno = "";

                char[] vno = maxvno.ToUpper().ToCharArray();

                charsvno = new string(vno);

                return charsvno;
            }
            catch
            {
                return "";
            }

        }


        public String GetPrefixMinno(int vind, int ffinid, String prefix, String like)
        {
            String result = "";

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select Top 1 Max(fl_header.vno) as vno from fl_header inner join fl_data on fl_header.hid = fl_data.fhid where fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + ffinid + " and fl_header.vno " + like + " '" + prefix + "%' group by fl_header.vno ORDER BY LEFT(fl_header.vno ,CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_header.vno, CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno) END,LEN(fl_header.vno)),50)asc", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetString(0);

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public String GetPrefixMaxno(int vind, int ffinid, String prefix, String like)
        {
            String result = "";

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select Top 1 Max(fl_header.vno) as vno from fl_header inner join fl_data on fl_header.hid = fl_data.fhid where fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + ffinid + " and fl_header.vno " + like + " '" + prefix + "%' group by fl_header.vno ORDER BY LEFT(fl_header.vno ,CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_header.vno, CASE PATINDEX('%[0-9]%',fl_header.vno) WHEN 0 THEN LEN(fl_header.vno) ELSE PATINDEX('%[0-9]%',fl_header.vno) END,LEN(fl_header.vno)),50)desc", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetString(0);

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        


        public int GetheaderID(String vno, int vindex, int finid)
        {

            try
            {
                
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getheaderid]";
                cmd.Parameters.AddWithValue("@vind", vindex);
                cmd.Parameters.AddWithValue("@vno", vno);
                cmd.Parameters.AddWithValue("@ffinid", finid);


                cmd.Parameters.Add("@hid", SqlDbType.Int);
                cmd.Parameters["@hid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@hid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                

                int hid = (int)returnParameter.Value;
              
                con.Close();

                return hid;

               
            }

            catch (Exception E)
            {

               

                con.Close();

                return 0;

            }

        }


        public void GetvoucherListtransaction(DataGridView dgv_voucher, String Search, String SearchText, String view, int finid, int vindex,String per, String costcenter, String cus, String salesac, String vouname)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();



                query = "select Voucherno as Voucherno,Date,Customer,SalesAccount  from " + view + " WHERE ffinid=" + finid + " and fvchindex=" + vindex + " and " + Search + " LIKE '" + per + "" + SearchText + "%' and hid<>0 and firstrowflag=0 "+costcenter+" GROUP BY Voucherno,Date,Customer,SalesAccount ORDER BY LEFT(Voucherno ,CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(Voucherno, CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno) END,LEN(Voucherno)),50)asc";

                

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();



                da.Fill(dt);
                dgv_voucher.DataSource = dt;

                
                dgv_voucher.Columns[0].HeaderText = vouname;
                dgv_voucher.Columns[2].HeaderText = cus;
                dgv_voucher.Columns[3].HeaderText = salesac;
                


                

            }

            catch (Exception E)
            {
                con.Close();



            }

        }


        public void GetvoucherListtransactionBYId(DataGridView dgv_voucher, String Search, String SearchText, String view, int finid, int vindex, String fcostcenter, String cus, String salesac, String vouname)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();



                query = "select Voucherno as Voucherno,Date,Customer,SalesAccount  from " + view + " WHERE ffinid=" + finid + " and fvchindex=" + vindex + " and " + Search + "=" + SearchText + " and hid<>0 and firstrowflag=0 "+fcostcenter+"  GROUP BY Voucherno,Date,Customer,SalesAccount ORDER BY LEFT(Voucherno ,CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(Voucherno, CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno) END,LEN(Voucherno)),50)asc";



                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();



                da.Fill(dt);
                dgv_voucher.DataSource = dt;

                
                dgv_voucher.Columns[0].HeaderText = vouname;
                dgv_voucher.Columns[2].HeaderText = cus;
                dgv_voucher.Columns[3].HeaderText = salesac;
                

               

            }

            catch (Exception E)
            {
                con.Close();



            }

        }
        


        public int searchdata(DataGridView dgv, int finid, int vindex, String costcenter, String cus,String salesac, String vouname)
        {
            int index = 0;
            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("SELECT  Voucherno as Voucherno,Date,Customer,SalesAccount FROM flview_voucherno where ffinid=" + finid + " and fvchindex=" + vindex + " and firstrowflag=0 " + costcenter + "  GROUP BY Voucherno,Date,Customer,SalesAccount ORDER BY LEFT(Voucherno ,CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(Voucherno, CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno) END,LEN(Voucherno)),50)asc", con);//original

               

                DataTable dt = new DataTable();

                da.Fill(dt);
                
                int cnt = dt.Rows.Count;

                dgv.DataSource = dt;

                

                dgv.Columns[0].HeaderText = vouname;

                dgv.Columns[2].HeaderText = cus;

                dgv.Columns[3].HeaderText = salesac;


                

                con.Close();

                return 0;


            }
            catch
            {
                con.Close();

                return 0;


            }
        }


        public int insertheader(String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, String fcustomerorderdate)
        {
            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertheader]";
                
                cmd.Parameters.AddWithValue("@Version", Version);
                cmd.Parameters.AddWithValue("@Nofitems", Nofitems);
                cmd.Parameters.AddWithValue("@fcurrency", fcurrency);
                cmd.Parameters.AddWithValue("@fuserid", fuserid);
                cmd.Parameters.AddWithValue("@frole", frole);
                cmd.Parameters.AddWithValue("@creationdate", currdt);
                cmd.Parameters.AddWithValue("@creationtime", currdt);
                cmd.Parameters.AddWithValue("@lasteditdate", currdt);
                cmd.Parameters.AddWithValue("@lastedittime", currdt);
                cmd.Parameters.AddWithValue("@authorflag1", authorflag1);
                cmd.Parameters.AddWithValue("@authorflag2", authorflag2);
                cmd.Parameters.AddWithValue("@authorflag3", authorflag3);
                cmd.Parameters.AddWithValue("@vind", vind);
                cmd.Parameters.AddWithValue("@vno", vno);
                cmd.Parameters.AddWithValue("@appr0", appr0);
                cmd.Parameters.AddWithValue("@appr1", appr1);
                cmd.Parameters.AddWithValue("@appr2", appr2);
                cmd.Parameters.AddWithValue("@appr3", appr3);
                cmd.Parameters.AddWithValue("@appr4", appr4);
                cmd.Parameters.AddWithValue("@appr5", appr5);
                cmd.Parameters.AddWithValue("@fgross", fgross);
                cmd.Parameters.AddWithValue("@ftaxable", ftaxable);
                cmd.Parameters.AddWithValue("@finvoicetot", finvoicetot);
                cmd.Parameters.AddWithValue("@fscreeno", fscreeno);
                cmd.Parameters.AddWithValue("@isprint", isprint);
                cmd.Parameters.AddWithValue("@printlayoutno", printlayoutno);
                cmd.Parameters.AddWithValue("@Computername", Computername);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fcustomerorderno", fcustomerorderno);
                cmd.Parameters.AddWithValue("@fcustomerorderdate", fcustomerorderdate);

                cmd.Parameters.Add("@hid", SqlDbType.Int);
                cmd.Parameters["@hid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@hid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                id = (int)returnParameter.Value;

                

                con.Close();

                return id;
            }

            catch (SqlException E)
            {



                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }

                return 0;

            }
        }


        public bool updateheader(int masid, String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, DateTime fcustomerorderdate)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updateheader]";
                cmd.Parameters.AddWithValue("@hid", masid);
                cmd.Parameters.AddWithValue("@Version", Version);
                cmd.Parameters.AddWithValue("@Nofitems", Nofitems);
                cmd.Parameters.AddWithValue("@fcurrency", fcurrency);
                cmd.Parameters.AddWithValue("@fuserid", fuserid);
                cmd.Parameters.AddWithValue("@frole", frole);
                
                cmd.Parameters.AddWithValue("@lasteditdate", currdt);
                cmd.Parameters.AddWithValue("@lastedittime", currdt);
                cmd.Parameters.AddWithValue("@authorflag1", authorflag1);
                cmd.Parameters.AddWithValue("@authorflag2", authorflag2);
                cmd.Parameters.AddWithValue("@authorflag3", authorflag3);
                cmd.Parameters.AddWithValue("@vind", vind);
                cmd.Parameters.AddWithValue("@vno", vno);
                cmd.Parameters.AddWithValue("@appr0", appr0);
                cmd.Parameters.AddWithValue("@appr1", appr1);
                cmd.Parameters.AddWithValue("@appr2", appr2);
                cmd.Parameters.AddWithValue("@appr3", appr3);
                cmd.Parameters.AddWithValue("@appr4", appr4);
                cmd.Parameters.AddWithValue("@appr5", appr5);
                cmd.Parameters.AddWithValue("@fgross", fgross);
                cmd.Parameters.AddWithValue("@ftaxable", ftaxable);
                cmd.Parameters.AddWithValue("@finvoicetot", finvoicetot);
                cmd.Parameters.AddWithValue("@fscreeno", fscreeno);
                cmd.Parameters.AddWithValue("@isprint", isprint);
                cmd.Parameters.AddWithValue("@printlayoutno", printlayoutno);
                cmd.Parameters.AddWithValue("@Computername", Computername);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fcustomerorderno", fcustomerorderno);
                cmd.Parameters.AddWithValue("@fcustomerorderdate", fcustomerorderdate);




                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

                con.Close();

                return true;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }

        }


        


        

        public int insertattachheader(int fattid, byte[] fimage1, byte[] fimage2, byte[] fimage3, byte[] fimage4, byte[] fimage5)
        {

            int id = 0;

            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertattachheader]";
                cmd.Parameters.AddWithValue("@fattid", fattid);
                cmd.Parameters.AddWithValue("@fimage1", fimage1);
                cmd.Parameters.AddWithValue("@fimage2", fimage2);
                cmd.Parameters.AddWithValue("@fimage3", fimage3);
                cmd.Parameters.AddWithValue("@fimage4", fimage4);
                cmd.Parameters.AddWithValue("@fimage5", fimage5);




                

                cmd.Parameters.Add("@statusid ", SqlDbType.Int);
                cmd.Parameters["@statusid "].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@statusid ", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                id = (int)returnParameter.Value;



                con.Close();

                return id;
            }

            catch (SqlException E)
            {



                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }

                return 0;

            }
        }


        public bool DeleteBidAndInsertUpdateStock(String table, String colidname, String bid, int vind, String voucherno, int finid, int maxbid, String frid, int flag, String Vbid, int Vsuspend)
        {
            try
            {

                con = connget.Getcompanyconnection();
                String stk_qry1 = "";
                String stk_qry2 = "";
                String Upd_susflg = "";
                String Stk_qry3 = "";
                String dStk_qry1 = "";
                String dStk_qry2 = "";
                String obid = "";
                if (flag == 0)
                {
                    obid = Vbid;
                }
                else
                {
                    if (bid == "")
                    {
                        obid = "0";
                    }
                    else
                    {
                        obid = bid;
                    }
                }

                if (bid == "")
                {
                    bid = "and fl_data.fbid in(0)";
                }
                else
                {
                    bid = "and fl_data.fbid in(" + bid + ")";
                }

                dStk_qry1 = @";DECLARE @StockOutt TABLE (id int identity primary key,fdate date,fprodid int,fwarehouse int); Insert into @StockOutt(fdate,fprodid,fwarehouse)Select fdate,fprodid,fwarehouse from fl_data where fvoucherno in('" + voucherno + "') and fvchindex in(" + vind + ") and ffinid in(" + finid + ") and fl_data.fprodid not in(0) and fl_data.fbid in(" + obid + ") group by fprodid,fdate,fwarehouse ;";

                dStk_qry2 = @";Declare @Rowout int=0; Declare @idout int=1; Declare @fdate date; Declare @fprodid int; Declare @fwarehouse int; Select @Rowout=COUNT(*) from @StockOutt; While @idout<=@Rowout Begin Select @fprodid=fprodid,@fdate=fdate,@fwarehouse=fwarehouse from @StockOutt where id=@idout;Declare @fval float=0;Declare @fqtyr float=0;Declare @fqtys float=0;set @fqtys=(select isnull(Abs(SUM(fpostqty)),0) from fl_data where fprodid in(@fprodid) and fpostqty<0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg  in(0) and fwarehouse in(@fwarehouse))  set @fqtyr=(select isnull(SUM(fpostqty),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fval=(select isnull(SUM(fstockvalue),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fqtys=(-@fqtys) if exists(select * from fl_stock where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse))Begin update fl_stock set fqtys=@fqtys,fqtyr=@fqtyr,fval=@fval,fwarehouse=@fwarehouse where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse) End else Begin insert into fl_stock(fprodid,fDate,fqtys,fqtyr,fval,fqty2,fwarehouse) values(@fprodid,@fdate,@fqtys,@fqtyr,@fval,0,@fwarehouse) End Set @idout=@idout+1; End";

                if (flag == 0)
                {
                    String stk_sub_qry1 = "";
                    String stk_sub_qry2 = "";

                    stk_sub_qry1 = @";DECLARE @StockOutt1 TABLE (id int identity primary key,fdate date,fprodid int,fwarehouse int); Insert into @StockOutt1(fdate,fprodid,fwarehouse)Select fdate,fprodid,fwarehouse from fl_data where fvoucherno in('" + voucherno + "') and fvchindex in(" + vind + ") and ffinid in(" + finid + ") and fl_data.fprodid not in(0) " + bid + " group by fprodid,fdate,fwarehouse ;";
                    stk_sub_qry2 = @";set @Rowout =0;set @idout =1; ; Select @Rowout=COUNT(*) from @StockOutt1; While @idout<=@Rowout Begin Select @fprodid=fprodid,@fdate=fdate,@fwarehouse=fwarehouse from @StockOutt1 where id=@idout;set @fval=0;set @fqtyr=0;set @fqtys=0;set @fqtys=(select isnull(Abs(SUM(fpostqty)),0) from fl_data where fprodid in(@fprodid) and fpostqty<0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse))  set @fqtyr=(select isnull(SUM(fpostqty),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fval=(select isnull(SUM(fstockvalue),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fqtys=(-@fqtys) if exists(select * from fl_stock where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse))Begin update fl_stock set fqtys=@fqtys,fqtyr=@fqtyr,fval=@fval,fwarehouse=@fwarehouse where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse) End Set @idout=@idout+1; End";

                    stk_qry1 = stk_sub_qry1;
                    stk_qry2 = "";
                    Upd_susflg = "";



                    Stk_qry3 = dStk_qry1 + dStk_qry2 + stk_sub_qry2;
                }
                else
                {
                    stk_qry1 = dStk_qry1;

                    stk_qry2 = dStk_qry2;

                    Upd_susflg = @"update fl_data set fsuspendflg=" + Vsuspend + " where fvoucherno in(" + voucherno + ") and fvchindex in(" + vind + ") and ffinid in(" + finid + ") and fbid in(" + Vbid + ")";

                    Stk_qry3 = @"Delete from @StockOutt;Insert into @StockOutt(fdate,fprodid,fwarehouse)Select fdate,fprodid,fwarehouse from fl_data where fvoucherno in('" + voucherno + "') and fvchindex in(" + vind + ") and ffinid in(" + finid + ") and fl_data.fprodid not in(0)  and fl_data.fbid in(" + Vbid + ") group by fprodid,fdate,fwarehouse ;  ;set @Rowout =0;set @idout =1; ; Select @Rowout=COUNT(*) from @StockOutt; While @idout<=@Rowout Begin Select @fprodid=fprodid,@fdate=fdate,@fwarehouse=fwarehouse from @StockOutt where id=@idout;set @fval=0;set @fqtyr=0;set @fqtys=0;set @fqtys=(select isnull(Abs(SUM(fpostqty)),0) from fl_data where fprodid in(@fprodid) and fpostqty<0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse))  set @fqtyr=(select isnull(SUM(fpostqty),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fval=(select isnull(SUM(fstockvalue),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg in(0) and fwarehouse in(@fwarehouse)) set @fqtys=(-@fqtys) if exists(select * from fl_stock where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse))Begin update fl_stock set fqtys=@fqtys,fqtyr=@fqtyr,fval=@fval,fwarehouse=@fwarehouse where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse) End Set @idout=@idout+1; End";

                }


                String qry = @"Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fbid<=" + maxbid + " and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ")  Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ")  " + bid + " Delete fl_billadjust from fl_billadjust inner join fl_data on fl_data.fbid=fl_billadjust.fRefId where fl_data.fbid in(" + frid + ") and fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ") " + stk_qry1 + " Delete from fl_data where fvoucherno in('" + voucherno + "') and fbid<=" + maxbid + " and fvchindex in(" + vind + ") and ffinid in(" + finid + ") Delete from fl_data where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ")  " + bid + " " + stk_qry2 + " " + Upd_susflg + " " + Stk_qry3 + "";

                


                SqlCommand cmd = new SqlCommand("Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fbid<=" + maxbid + " and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ") Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vind + ") and fl_data.ffinid in(" + finid + ") " + bid + "  " + qry + "", con);

                

                cmd.ExecuteNonQuery();


                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public int Insertfl_data(int seqid, int compid, int inid, int vchindex, string voucherno, string date, string duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int fserialnoid, int freservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, double fstockvalue, double favgrate, int bid, int maxbid, int rid)
        {

            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_data]";
                cmd.Parameters.AddWithValue("@fbyid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fcompid", compid);
                cmd.Parameters.AddWithValue("@ffinid", inid);
                cmd.Parameters.AddWithValue("@fvchindex", vchindex);
                cmd.Parameters.AddWithValue("@fvoucherno", voucherno);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fduedate", duedate);
                cmd.Parameters.AddWithValue("@fdebitacc", debitacc);
                cmd.Parameters.AddWithValue("@fcreditacc", creditacc);
                cmd.Parameters.AddWithValue("@fdebitamount", debitamount);
                cmd.Parameters.AddWithValue("@fcreditamount", creditamount);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@facctype", acctype);
                cmd.Parameters.AddWithValue("@ftaxpayer", taxpayer);
                cmd.Parameters.AddWithValue("@fbusinesstype", businesstype);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@flimit", limit);
                cmd.Parameters.AddWithValue("@fcreddays", creddays);
                cmd.Parameters.AddWithValue("@fprodid", prodid);
                cmd.Parameters.AddWithValue("@ffirstrowflag", firstrowflag);
                cmd.Parameters.AddWithValue("@fprodtype", prodtype);
                cmd.Parameters.AddWithValue("@fprodcategory", prodcategory);
                cmd.Parameters.AddWithValue("@fvaluationmethod", valuationmethod);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fpaymentterms", paymentterms);
                cmd.Parameters.AddWithValue("@fcounter", counter);
                cmd.Parameters.AddWithValue("@fbrand", brand);
                cmd.Parameters.AddWithValue("@fagent", agent);
                cmd.Parameters.AddWithValue("@fprodloc", prodloc);
                cmd.Parameters.AddWithValue("@fsalesman", salesman);
                cmd.Parameters.AddWithValue("@fmedicalcategory", medicalcategory);
                cmd.Parameters.AddWithValue("@fschedule", schedule);
                cmd.Parameters.AddWithValue("@fpharmacology", pharmacology);
                cmd.Parameters.AddWithValue("@fformulation", formulation);
                cmd.Parameters.AddWithValue("@fmanufacturer", manufacturer);
                cmd.Parameters.AddWithValue("@ftag0", tag0);
                cmd.Parameters.AddWithValue("@ftag1", tag1);
                cmd.Parameters.AddWithValue("@ftag2", tag2);
                cmd.Parameters.AddWithValue("@ftag3", tag3);
                cmd.Parameters.AddWithValue("@ftag4", tag4);
                cmd.Parameters.AddWithValue("@ftag5", tag5);
                cmd.Parameters.AddWithValue("@ftag6", tag6);
                cmd.Parameters.AddWithValue("@ftag7", tag7);
                cmd.Parameters.AddWithValue("@ftag8", tag8);
                cmd.Parameters.AddWithValue("@ftag9", tag9);
                cmd.Parameters.AddWithValue("@ftag10", tag10);
                cmd.Parameters.AddWithValue("@flink", link);
                cmd.Parameters.AddWithValue("@flink1", link1);
                cmd.Parameters.AddWithValue("@flink2", link2);
                cmd.Parameters.AddWithValue("@flink3", link3);
                cmd.Parameters.AddWithValue("@flink4", link4);
                cmd.Parameters.AddWithValue("@flink5", link5);
                cmd.Parameters.AddWithValue("@flink6", link6);
                cmd.Parameters.AddWithValue("@flink7", link7);
                cmd.Parameters.AddWithValue("@flink8", link8);
                cmd.Parameters.AddWithValue("@flink9", link9);
                cmd.Parameters.AddWithValue("@fbilloff", billoff);
                cmd.Parameters.AddWithValue("@ffinupdate", finupdate);
                cmd.Parameters.AddWithValue("@finvupdate", invupdate);
                cmd.Parameters.AddWithValue("@fsuspendflg", suspendflg);
                cmd.Parameters.AddWithValue("@fschemeid", schemeid);

                //SNOT
                if (fserialnoid == 0)
                {
                    cmd.Parameters.AddWithValue("@fserialnoid", System.DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fserialnoid", fserialnoid);
                }
                //SNOT

                
                cmd.Parameters.AddWithValue("@freservid", System.DBNull.Value);
                
                cmd.Parameters.AddWithValue("@freservflag", reservflag);
                cmd.Parameters.AddWithValue("@fexchangrate", exchangrate);
                cmd.Parameters.AddWithValue("@fmakerecipt", makerecipt);
                cmd.Parameters.AddWithValue("@faddition1", addition1);
                cmd.Parameters.AddWithValue("@faddition2", addition2);
                cmd.Parameters.AddWithValue("@faddition3", addition3);
                cmd.Parameters.AddWithValue("@faddition4", addition4);
                cmd.Parameters.AddWithValue("@faddition5", addition5);
                cmd.Parameters.AddWithValue("@faddition6", addition6);
                cmd.Parameters.AddWithValue("@faddition7", addition7);
                cmd.Parameters.AddWithValue("@faddition8", addition8);
                cmd.Parameters.AddWithValue("@faddition9", addition9);
                cmd.Parameters.AddWithValue("@faddition10", addition10);
                cmd.Parameters.AddWithValue("@faddition11", addition11);
                cmd.Parameters.AddWithValue("@faddition12", addition12);
                cmd.Parameters.AddWithValue("@faddition13", addition13);
                cmd.Parameters.AddWithValue("@faddition14", addition14);
                cmd.Parameters.AddWithValue("@faddition15", addition15);
                cmd.Parameters.AddWithValue("@ftax", tax);
                cmd.Parameters.AddWithValue("@funit", unit);
                cmd.Parameters.AddWithValue("@fconv", conv);
                cmd.Parameters.AddWithValue("@fbaseunit", baseunit);
                cmd.Parameters.AddWithValue("@fqty", qty);
                cmd.Parameters.AddWithValue("@fqty2", qty2);
                cmd.Parameters.AddWithValue("@fpostqty", postqty);
                cmd.Parameters.AddWithValue("@ffreeQty", freeQty);
                cmd.Parameters.AddWithValue("@fmrp", mrp);
                cmd.Parameters.AddWithValue("@fisinclusivetax", isinclusivetax);
                cmd.Parameters.AddWithValue("@frate", rate);
                cmd.Parameters.AddWithValue("@fgross", gross);
                cmd.Parameters.AddWithValue("@fcustomid", customid);
                cmd.Parameters.AddWithValue("@fscreenid", screenid);
                cmd.Parameters.AddWithValue("@fcustombid", custombid);
                cmd.Parameters.AddWithValue("@fbatchid", batchid);

                cmd.Parameters.AddWithValue("@fhid", hid);
                cmd.Parameters.AddWithValue("@fcreatedate", currdt);
                cmd.Parameters.AddWithValue("@fstockvalue", fstockvalue);
                cmd.Parameters.AddWithValue("@favgrate", favgrate);
                cmd.Parameters.AddWithValue("@fbid", bid);
                cmd.Parameters.AddWithValue("@fmaxbid", maxbid);
                cmd.Parameters.AddWithValue("@frid", rid);

                
                cmd.Parameters.Add("@fbodyid", SqlDbType.Int);
                cmd.Parameters["@fbodyid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fbodyid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();
                id = (int)returnParameter.Value;



                con.Close();

                return id;

            }


            catch (SqlException E)
            {
                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Try Again", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   
                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                  
                }
                return 0;
            }
        }


        


        public String GetDeatilsMaster(String mid, String table)
        {
            String result = "";
            int seqid = 0;
            int GrpChk = 0;
            int Grpid = 0;
            int AccType = 0;
            int DefAcc = 0;
            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select seqid,GrpChk,Grpid,AccType,DefAcc from " + table + " where mid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        seqid = reader.GetInt32(0);
                        GrpChk = reader.GetInt32(1);
                        Grpid = reader.GetInt32(2);
                        AccType = reader.GetInt32(3);
                        DefAcc = reader.GetInt32(4);

                        result = result + "fseqid=" + seqid + ",";
                        result = result + "fgrpchk=" + GrpChk + ",";
                        result = result + "fgrpid=" + Grpid + ",";
                        result = result + "facctype=" + AccType + ",";
                        result = result + "fdefacc=" + DefAcc + ",";

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public void ClickDGVHeaderAndLabel(int vindex, String acctype, int id, int flag, String name)
        {
            
            try
            {
                if (flag == 1)
                {
                    frm_account_master addfrm = new frm_account_master();
                    Form newMDIChild = new frm_accountsearch("1", addfrm);

                    frm_accountsearch.instance.master_table = "fl_customermaster";
                    frm_accountsearch.instance.master_tableheader = "fl_customerheader";
                    frm_accountsearch.instance.master_tablecustom = "fl_customermastercustom";
                    frm_accountsearch.instance.master_tableattach = "fl_customermasterAttach";
                    frm_accountsearch.instance.master_view = "flview_accountmaster";
                    frm_accountsearch.instance.master_viewchain = "flview_accountchaingroup";

                    frm_accountsearch.instance.master_storeprocexistname = "CustomermasterExists";
                    frm_accountsearch.instance.master_storeprocexistcode = "CustomermasterExistsCode";
                    frm_accountsearch.instance.master_mastersettings = "fl_customermastersettings";
                    frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
                    frm_accountsearch.instance.master_search = "CustomerSearch";
                    frm_accountsearch.instance.master_groupview = "flview_accountgroupsearch";

                    frm_accountsearch.instance.transacctype = acctype;

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transaddtype = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                        frm_accountsearch.instance.transDefaultacc = "0";
                        frm_accountsearch.instance.transgrpid = "";

                        frm_accountsearch.instance.transseqid = "";

                        frm_accountsearch.instance.cmbvarflg = "1";

                    }
                    else
                    {
                        mid = id.ToString();
                        String details = GetDeatilsMaster(mid, frm_accountsearch.instance.master_view);
                        if (details == "")
                        {
                            mid = mid;

                            frm_accountsearch.instance.transaddtype = "1";
                            frm_accountsearch.instance.transDefaultacc = "0";
                            frm_accountsearch.instance.transgrpid = "";

                            frm_accountsearch.instance.transseqid = "";
                        }
                        else
                        {
                            String seqid = Settingvalue(details, "fseqid=");

                            frm_accountsearch.instance.transseqid = seqid;

                            String grpchk = Settingvalue(details, "fgrpchk=");
                            if (grpchk == "0")
                            {
                                frm_accountsearch.instance.transaddtype = "1";

                            }

                            else
                            {
                                frm_accountsearch.instance.transaddtype = "0";

                            }

                            String grpid = Settingvalue(details, "fgrpid=");

                            frm_accountsearch.instance.transgrpid = grpid;

                            acctype = Settingvalue(details, "facctype=");

                            frm_accountsearch.instance.transacctype = acctype;

                            String fdefacc = Settingvalue(details, "fdefacc=");

                            frm_accountsearch.instance.transDefaultacc = fdefacc;
                        }
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                    }
                    frm_accountsearch.instance.transmid = mid;

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_Account_Name.Text = name;
                        }
                    }
                    addfrm.ShowDialog();
                }


                else if (flag == 3)
                {
                    frm_product_master addfrm = new frm_product_master();
                    
                    Form newMDIChild = new frm_accountsearch("3", addfrm);
                    

                    
                    frm_accountsearch.instance.master_table = "fl_productmaster";
                    frm_accountsearch.instance.master_tableheader = "fl_productheader";
                    frm_accountsearch.instance.master_tablecustom = "fl_productmastercustom";
                    frm_accountsearch.instance.master_tableattach = "fl_productmasterAttach";
                    frm_accountsearch.instance.master_view = "flview_productmaster";
                    frm_accountsearch.instance.master_viewchain = "flview_productchaingroup";

                    frm_accountsearch.instance.master_storeprocexistname = "ProductmasterExists";
                    frm_accountsearch.instance.master_storeprocexistcode = "ProductmasterExistsCode";
                    frm_accountsearch.instance.master_mastersettings = "fl_productmastersettings";
                    frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
                    frm_accountsearch.instance.master_search = "ProductSearch";
                    frm_accountsearch.instance.master_groupview = "flview_productgroupsearch";

                    frm_accountsearch.instance.transacctype = acctype;

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transaddtype = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                        frm_accountsearch.instance.transDefaultacc = "0";
                        frm_accountsearch.instance.transgrpid = "";

                        frm_accountsearch.instance.transseqid = "";

                        frm_accountsearch.instance.cmbvarflg = "1";
                    }
                    else
                    {
                        mid = id.ToString();
                        String details = GetDeatilsMaster(mid, frm_accountsearch.instance.master_view);
                        if (details == "")
                        {
                            mid = mid;

                            frm_accountsearch.instance.transaddtype = "1";
                            frm_accountsearch.instance.transDefaultacc = "0";
                            frm_accountsearch.instance.transgrpid = "";

                            frm_accountsearch.instance.transseqid = "";
                        }
                        else
                        {
                            String seqid = Settingvalue(details, "fseqid=");

                            frm_accountsearch.instance.transseqid = seqid;

                            String grpchk = Settingvalue(details, "fgrpchk=");
                            if (grpchk == "0")
                            {
                                frm_accountsearch.instance.transaddtype = "1";

                            }

                            else
                            {
                                frm_accountsearch.instance.transaddtype = "0";

                            }

                            String grpid = Settingvalue(details, "fgrpid=");

                            frm_accountsearch.instance.transgrpid = grpid;

                            acctype = Settingvalue(details, "facctype=");

                            frm_accountsearch.instance.transacctype = acctype;

                            String fdefacc = Settingvalue(details, "fdefacc=");

                            frm_accountsearch.instance.transDefaultacc = fdefacc;
                        }
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                    }
                    frm_accountsearch.instance.transmid = mid;

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_Account_Name.Text = name;
                        }
                    }
                    addfrm.ShowDialog();
                   
                }



                else if (flag == 4)
                {
                    frm_costcenter_master addfrm = new frm_costcenter_master();
                   
                    Form newMDIChild = new frm_accountsearch("4", addfrm);


                  
                    frm_accountsearch.instance.master_table = "fl_costcentermaster";
                    frm_accountsearch.instance.master_tableheader = "fl_costcenterheader";
                    frm_accountsearch.instance.master_tablecustom = "fl_costcentermastercustom";
                    frm_accountsearch.instance.master_tableattach = "fl_costcentermasterAttach";
                    frm_accountsearch.instance.master_view = "flview_costcentermaster";
                    frm_accountsearch.instance.master_viewchain = "flview_costcenterchaingroup";

                    frm_accountsearch.instance.master_storeprocexistname = "CostcentermasterExists";
                    frm_accountsearch.instance.master_storeprocexistcode = "CostcentermasterExistsCode";
                    frm_accountsearch.instance.master_mastersettings = "fl_costcentermastersettings";
                    frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
                    frm_accountsearch.instance.master_search = "CostcenterSearch";
                    frm_accountsearch.instance.master_groupview = "flview_costcentergroupsearch";

                    frm_accountsearch.instance.transacctype = acctype;

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transaddtype = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                        frm_accountsearch.instance.transDefaultacc = "0";
                        frm_accountsearch.instance.transgrpid = "";

                        frm_accountsearch.instance.transseqid = "";

                        frm_accountsearch.instance.cmbvarflg = "1";

                    }
                    else
                    {
                        mid = id.ToString();
                        String details = GetDeatilsMaster(mid, frm_accountsearch.instance.master_view);
                        if (details == "")
                        {
                            mid = mid;

                            frm_accountsearch.instance.transaddtype = "1";
                            frm_accountsearch.instance.transDefaultacc = "0";
                            frm_accountsearch.instance.transgrpid = "";

                            frm_accountsearch.instance.transseqid = "";
                        }
                        else
                        {
                            String seqid = Settingvalue(details, "fseqid=");

                            frm_accountsearch.instance.transseqid = seqid;

                            String grpchk = Settingvalue(details, "fgrpchk=");
                            if (grpchk == "0")
                            {
                                frm_accountsearch.instance.transaddtype = "1";

                            }

                            else
                            {
                                frm_accountsearch.instance.transaddtype = "0";

                            }

                            String grpid = Settingvalue(details, "fgrpid=");

                            frm_accountsearch.instance.transgrpid = grpid;

                            acctype = Settingvalue(details, "facctype=");

                            frm_accountsearch.instance.transacctype = acctype;

                            String fdefacc = Settingvalue(details, "fdefacc=");

                            frm_accountsearch.instance.transDefaultacc = fdefacc;
                        }
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                    }
                    frm_accountsearch.instance.transmid = mid;

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_Account_Name.Text = name;
                        }
                    }
                    addfrm.ShowDialog();
                }


                else if (flag == 5)
                {
                    frm_warehouse_master addfrm = new frm_warehouse_master();
                    Form newMDIChild = new frm_accountsearch("5", addfrm);


                    frm_accountsearch.instance.master_table = "fl_warehouse";
                    frm_accountsearch.instance.master_tableheader = "fl_warehouseheader";
                    frm_accountsearch.instance.master_tablecustom = "fl_warehousemastercustom";
                    frm_accountsearch.instance.master_tableattach = "fl_warehousemasterAttach";
                    frm_accountsearch.instance.master_view = "flview_warehousemaster";
                    frm_accountsearch.instance.master_viewchain = "flview_warehousechaingroup";

                    frm_accountsearch.instance.master_storeprocexistname = "WarehousemasterExists";
                    frm_accountsearch.instance.master_storeprocexistcode = "WarehousemasterExistsCode";
                    frm_accountsearch.instance.master_mastersettings = "fl_warehousemastersettings";
                    frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
                    frm_accountsearch.instance.master_search = "WarehouseSearch";
                    frm_accountsearch.instance.master_groupview = "flview_warehousegroupsearch";

                    frm_accountsearch.instance.transacctype = acctype;

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transaddtype = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                        frm_accountsearch.instance.transDefaultacc = "0";
                        frm_accountsearch.instance.transgrpid = "";

                        frm_accountsearch.instance.transseqid = "";

                        frm_accountsearch.instance.cmbvarflg = "1";

                    }
                    else
                    {
                        mid = id.ToString();
                        String details = GetDeatilsMaster(mid, frm_accountsearch.instance.master_view);
                        if (details == "")
                        {
                            mid = mid;

                            frm_accountsearch.instance.transaddtype = "1";
                            frm_accountsearch.instance.transDefaultacc = "0";
                            frm_accountsearch.instance.transgrpid = "";

                            frm_accountsearch.instance.transseqid = "";
                        }
                        else
                        {
                            String seqid = Settingvalue(details, "fseqid=");

                            frm_accountsearch.instance.transseqid = seqid;

                            String grpchk = Settingvalue(details, "fgrpchk=");
                            if (grpchk == "0")
                            {
                                frm_accountsearch.instance.transaddtype = "1";

                            }

                            else
                            {
                                frm_accountsearch.instance.transaddtype = "0";

                            }

                            String grpid = Settingvalue(details, "fgrpid=");

                            frm_accountsearch.instance.transgrpid = grpid;

                            acctype = Settingvalue(details, "facctype=");

                            frm_accountsearch.instance.transacctype = acctype;

                            String fdefacc = Settingvalue(details, "fdefacc=");

                            frm_accountsearch.instance.transDefaultacc = fdefacc;
                        }
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                    }
                    frm_accountsearch.instance.transmid = mid;

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_Account_Name.Text = name;
                        }
                    }
                    addfrm.ShowDialog();
                    
                }


                else if (flag == 6)
                {
                    int flaggg = 1;
                    frm_paymentterms addfrm = new frm_paymentterms(flaggg);
                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                    }
                    else
                    {
                        mid = id.ToString();
                    }

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_name.Text = name;
                        }
                    }
                    else
                    {
                        addfrm.paymentid = int.Parse(mid);
                    }
                   
                    addfrm.ShowDialog();
                }

                else if (flag == 7)
                {
                    int flaggg = 1;
                    frm_taxmaster addfrm = new frm_taxmaster(flaggg);
                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                    }
                    else
                    {
                        mid = id.ToString();
                    }

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_name.Text = name;
                        }
                    }
                    else
                    {
                        addfrm.taxeid = int.Parse(mid);
                    }

                    addfrm.ShowDialog();
                }


                else if (flag == 2)
                {
                    

                    frm_shipto_master addfrm = new frm_shipto_master();
                    Form newMDIChild = new frm_accountsearch("2", addfrm);


                    
                    frm_accountsearch.instance.master_table = "fl_shiptomaster";
                    frm_accountsearch.instance.master_tableheader = "fl_shiptoheader";
                    frm_accountsearch.instance.master_tablecustom = "fl_shiptomastercustom";
                    frm_accountsearch.instance.master_tableattach = "fl_shiptomasterAttach";
                    frm_accountsearch.instance.master_view = "flview_shiptomaster";
                    frm_accountsearch.instance.master_viewchain = "flview_shiptochaingroup";

                    frm_accountsearch.instance.master_storeprocexistname = "ShipToExists";
                    frm_accountsearch.instance.master_storeprocexistcode = "ShipToExistsCode";
                    frm_accountsearch.instance.master_mastersettings = "fl_shipTomastersettings";
                    frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
                    frm_accountsearch.instance.master_search = "ShiptoSearch";
                    frm_accountsearch.instance.master_groupview = "flview_shiptogroupsearch";

                    frm_accountsearch.instance.transacctype = acctype;

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transaddtype = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                        frm_accountsearch.instance.transDefaultacc = "0";
                        frm_accountsearch.instance.transgrpid = "";

                        frm_accountsearch.instance.transseqid = "";

                    }
                    else
                    {
                        mid = id.ToString();
                        String details = GetDeatilsMaster(mid, frm_accountsearch.instance.master_view);
                        if (details == "")
                        {
                            mid = mid;

                            frm_accountsearch.instance.transaddtype = "1";
                            frm_accountsearch.instance.transDefaultacc = "0";
                            frm_accountsearch.instance.transgrpid = "";

                            frm_accountsearch.instance.transseqid = "";
                        }
                        else
                        {
                            String seqid = Settingvalue(details, "fseqid=");

                            frm_accountsearch.instance.transseqid = seqid;

                            String grpchk = Settingvalue(details, "fgrpchk=");
                            if (grpchk == "0")
                            {
                                frm_accountsearch.instance.transaddtype = "1";

                            }

                            else
                            {
                                frm_accountsearch.instance.transaddtype = "0";

                            }

                            String grpid = Settingvalue(details, "fgrpid=");

                            frm_accountsearch.instance.transgrpid = grpid;

                            acctype = Settingvalue(details, "facctype=");

                            frm_accountsearch.instance.transacctype = acctype;

                            String fdefacc = Settingvalue(details, "fdefacc=");

                            frm_accountsearch.instance.transDefaultacc = fdefacc;
                        }
                        frm_accountsearch.instance.transfrmtree = "1";
                        frm_accountsearch.instance.transuser = frm_main.instance.usrid;
                    }
                    frm_accountsearch.instance.transmid = mid;

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_Account_Name.Text = name;
                        }
                    }
                    addfrm.ShowDialog();
                }

                else if (flag == 8) //unit master for product master
                {
                    int flaggg = 1;
                    frm_unitsmaster addfrm = new frm_unitsmaster(flaggg);
                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                    }
                    else
                    {
                        mid = id.ToString();
                    }

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_name.Text = name;
                        }
                    }
                    else
                    {
                        addfrm.unitid = int.Parse(mid);
                    }

                    addfrm.ShowDialog();
                }

                else if (flag == 9) //city master
                {
                    int flaggg = 1;

                    frm_city addfrm = new frm_city(flaggg);

                    String mid = "";
                    if (id == 0)
                    {
                        mid = "";
                    }
                    else
                    {
                        mid = id.ToString();
                    }

                    if (mid == "")
                    {
                        if (name != "")
                        {
                            addfrm.txt_city_name.Text = name;
                        }
                    }
                    else
                    {
                        addfrm.cityid = int.Parse(mid);
                    }

                    addfrm.ShowDialog();
                }
                
            }
            catch
            {

            }

        }


        public String GetSavedDeatilsMaster(String name, String table)
        {
            String result = "";
            int mid = 0;
            int AccType = 0;
            
            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select mid,AccType  from " + table + " where Name='" + name + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        mid = reader.GetInt32(0);
                        AccType = reader.GetInt32(1);

                        result = result + "fmid=" + mid + ",";
                        result = result + "fAccType=" + AccType + ",";

                        con.Close();
                       

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public String GetDescriptionString(String table, int mid, String columnname)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }


        public int GetFirstRowFlagData(String vno, int index, int finid)
        {
            int result = 0;
            
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fbid from fl_data where fvoucherno='" + vno + "' and fvchindex=" + index + " and ffinid=" + finid + " and ffirstrowflag=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetInt32(0);

                        con.Close();
                        
                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }



        }

        public String GetVoucherTypeDetails(int index)
        {
            String result = "";
            String fAccountSign = "";
            String fInventorySign = "";
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select AccountSign,InventorySign from fl_vouchertypes where fvouchertype=" + index + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        fAccountSign = reader.GetString(0);

                        fInventorySign = reader.GetString(1);

                        result = result + "AccountSign=" + fAccountSign + ",";

                        result = result + "InventorySign=" + fInventorySign + ",";

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public String WithApostropheAndComma(String vals)
        {
            String results = "";
            try
            {
                string pattern = "'";
                string replacement = "''";
                Regex rgx = new Regex(pattern);
                results = rgx.Replace(vals, replacement);
                return results;
                
            }
            catch
            {
                return "";
            }
            
        }


        

        


        public bool insertextra(int feid, String table, String colname, String colvalue)
        {
            
            try
            {

                con = connget.Getcompanyconnection();

                

                SqlCommand cmd = new SqlCommand("insert into " + table + " (feid," + colname + ") values (" + feid + "," + colvalue + ")", con);
                cmd.ExecuteNonQuery();
                

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool InsertScreenData(int id, String table, String colidname, String colname, String values)
        {
            try
            {

                con = connget.Getcompanyconnection();

                

                SqlCommand cmd = new SqlCommand("insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")", con);
                cmd.ExecuteNonQuery();


                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        



        

        public DataTable Getcustom(int fmid, String table)
        {

            DataTable dt = new DataTable();
            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select convert(varchar(max),fcustom1) as fcustom1,convert(varchar(max),fcustom2) as fcustom2,convert(varchar(max),fcustom3) as fcustom3,convert(varchar(max),fcustom4) as fcustom4,convert(varchar(max),fcustom5) as fcustom5,convert(varchar(max),fcustom6) as fcustom6,convert(varchar(max),fcustom7) as fcustom7,convert(varchar(max),fcustom8) as fcustom8,convert(varchar(max),fcustom9) as fcustom9,convert(varchar(max),fcustom10) as fcustom10,convert(varchar(max),fcustom11) as fcustom11,convert(varchar(max),fcustom12) as fcustom12,convert(varchar(max),fcustom13) as fcustom13,convert(varchar(max),fcustom14) as fcustom14,convert(varchar(max),fcustom15) as fcustom15,convert(varchar(max),fcustom16) as fcustom16,convert(varchar(max),fcustom17) as fcustom17,convert(varchar(max),fcustom18) as fcustom18,convert(varchar(max),fcustom19) as fcustom19,convert(varchar(max),fcustom20) as fcustom20,convert(varchar(max),fcustom21) as fcustom21,convert(varchar(max),fcustom22) as fcustom22,convert(varchar(max),fcustom23) as fcustom23,convert(varchar(max),fcustom24) as fcustom24,convert(varchar(max),fcustom25) as fcustom25,convert(varchar(max),fcustom26) as fcustom26,convert(varchar(max),fcustom27) as fcustom27,convert(varchar(max),fcustom28) as fcustom28,convert(varchar(max),fcustom29) as fcustom29,convert(varchar(max),fcustom30) as fcustom30 from " + table + " where fcustomid=" + fmid + "", con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }



        }


        public bool DeleteAll(int hid, String vno, int vindex, int finid, String custable, String extratable, int userid, int roleid)
        {
            String sqlqry = "";

            DateTime datetime = DateTime.Now;

            string format = "yyyy-MM-dd HH:mm:ss";

            string format1 = "yyyy-MM-dd";
            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "if exists(select hid from fl_header where hid=" + hid + ") Begin  INSERT INTO fl_headerdelete(hid,Version,Nofitems,fcurrency,fuserid,frole,creationdate,creationtime,lasteditdate,lastedittime,authorflag1,authorflag2,authorflag3,vind,vno,appr0,appr1,appr2,appr3,appr4,appr5,fgross,ftaxable,finvoicetot,fscreeno,isprint,printlayoutno,Computername,ffinid,fcustomerorderno,fcustomerorderdate)select hid,Version,Nofitems,fcurrency," + userid + "," + roleid + ",'" + datetime.ToString(format1) + "','" + datetime.ToString(format) + "','" + datetime.ToString(format1) + "','" + datetime.ToString(format) + "',authorflag1,authorflag2,authorflag3,vind,vno,appr0,appr1,appr2,appr3,appr4,appr5,fgross,ftaxable,finvoicetot,fscreeno,isprint,printlayoutno,Computername,ffinid,fcustomerorderno,fcustomerorderdate from fl_header where hid=" + hid + "  delete from fl_header where hid =" + hid + "  delete from fl_headerpost where fhid=" + hid + " Insert into fl_screenfooterdelete(fscreenid,fscreenper0,fscreenvalue0,fscreenAccpost0,fscreenper1,fscreenvalue1,fscreenAccpost1,fscreenper2,fscreenvalue2,fscreenAccpost2,fscreenper3,fscreenvalue3,fscreenAccpost3,fscreenper4,fscreenvalue4,fscreenAccpost4,fscreenper5,fscreenvalue5,fscreenAccpost5,fscreenper6,fscreenvalue6,fscreenAccpost6,fscreenper7,fscreenvalue7,fscreenAccpost7,fscreenper8,fscreenvalue8,fscreenAccpost8,fscreenper9,fscreenvalue9,fscreenAccpost9,fscreenper10,fscreenvalue10,fscreenAccpost10,fscreenper11,fscreenvalue11,fscreenAccpost11,fscreenper12,fscreenvalue12,fscreenAccpost12,fscreenper13,fscreenvalue13,fscreenAccpost13,fscreenper14,fscreenvalue14,fscreenAccpost14,fscreenper15,fscreenvalue15,fscreenAccpost15,fscreenper16,fscreenvalue16,fscreenAccpost16)select fscreenid,fscreenper0,fscreenvalue0,fscreenAccpost0,fscreenper1,fscreenvalue1,fscreenAccpost1,fscreenper2,fscreenvalue2,fscreenAccpost2,fscreenper3,fscreenvalue3,fscreenAccpost3,fscreenper4,fscreenvalue4,fscreenAccpost4,fscreenper5,fscreenvalue5,fscreenAccpost5,fscreenper6,fscreenvalue6,fscreenAccpost6,fscreenper7,fscreenvalue7,fscreenAccpost7,fscreenper8,fscreenvalue8,fscreenAccpost8,fscreenper9,fscreenvalue9,fscreenAccpost9,fscreenper10,fscreenvalue10,fscreenAccpost10,fscreenper11,fscreenvalue11,fscreenAccpost11,fscreenper12,fscreenvalue12,fscreenAccpost12,fscreenper13,fscreenvalue13,fscreenAccpost13,fscreenper14,fscreenvalue14,fscreenAccpost14,fscreenper15,fscreenvalue15,fscreenAccpost15,fscreenper16,fscreenvalue16,fscreenAccpost16 from fl_screenfooter where fscreenid=" + hid + " delete from fl_screenfooter where fscreenid=" + hid + " delete from " + custable + " where fcustomid=" + hid + " delete from fl_attachheader where fattid=" + hid + "    INSERT INTO fl_datadelete(fbid,fseqid,fcompid,ffinid,fvchindex,fvoucherno,fdate,fduedate,fdebitacc,fcreditacc,fdebitamount,fcreditamount,fshipto,facctype,ftaxpayer,fbusinesstype,fstate,flimit,fcreddays,fprodid,ffirstrowflag,fprodtype,fprodcategory,fvaluationmethod,fpricebookid,fcostcenter,fwarehouse,fpaymentterms,fcounter,fbrand,fagent,fprodloc,fsalesman,fmedicalcategory,fschedule,fpharmacology,fformulation,fmanufacturer,ftag0,ftag1,ftag2,ftag3,ftag4,ftag5,ftag6,ftag7,ftag8,ftag9,ftag10,flink,flink1,flink2,flink3,flink4,flink5,flink6,flink7,flink8,flink9,fbilloff,ffinupdate,finvupdate,fsuspendflg,fschemeid,fserialnoid,freservid,freservflag,fexchangrate,fmakerecipt,faddition1,faddition2,faddition3,faddition4,faddition5,faddition6,faddition7,faddition8,faddition9,faddition10,faddition11,faddition12,faddition13,faddition14,faddition15,ftax,funit,fconv,fbaseunit,fqty,fqty2,fpostqty,ffreeQty,fmrp,fisinclusivetax,frate,fgross,fcustomid,fscreenid,fcustombid,fbatchid,fhid,fcreatedate,fstockvalue,favgrate) select fbid,fseqid,fcompid,ffinid,fvchindex,fvoucherno,fdate,fduedate,fdebitacc,fcreditacc,fdebitamount,fcreditamount,fshipto,facctype,ftaxpayer,fbusinesstype,fstate,flimit,fcreddays,fprodid,ffirstrowflag,fprodtype,fprodcategory,fvaluationmethod,fpricebookid,fcostcenter,fwarehouse,fpaymentterms,fcounter,fbrand,fagent,fprodloc,fsalesman,fmedicalcategory,fschedule,fpharmacology,fformulation,fmanufacturer,ftag0,ftag1,ftag2,ftag3,ftag4,ftag5,ftag6,ftag7,ftag8,ftag9,ftag10,flink,flink1,flink2,flink3,flink4,flink5,flink6,flink7,flink8,flink9,fbilloff,ffinupdate,finvupdate,fsuspendflg,fschemeid,fserialnoid,freservid,freservflag,fexchangrate,fmakerecipt,faddition1,faddition2,faddition3,faddition4,faddition5,faddition6,faddition7,faddition8,faddition9,faddition10,faddition11,faddition12,faddition13,faddition14,faddition15,ftax,funit,fconv,fbaseunit,fqty,fqty2,fpostqty,ffreeQty,fmrp,fisinclusivetax,frate,fgross,fcustomid,fscreenid,fcustombid,fbatchid,fhid,fcreatedate,fstockvalue,favgrate from fl_data where fvoucherno='" + vno + "' and fvchindex=" + vindex + " and ffinid=" + finid + "  insert into fl_screendatadelete(fscreenid,fdisper,fdisval,fdisvalueper,fdisvalueval,fpackingper,fpackingval,ffreightper,ffrieightval,fbeforetaxper0,fbeforetaxval0,fbeforetaxper1,fbeforetaxval1,fbeforetaxper2,fbeforetaxval2,fbeforetaxper3,fbeforetaxval3,fbeforetaxper4,fbeforetaxval4,fbeforetaxper5,fbeforetaxval5,fbeforetaxper6,fbeforetaxval6,fbeforetaxper7,fbeforetaxval7,fbeforetaxper8,fbeforetaxval8,fbeforetaxper9,fbeforetaxval9,fbeforetaxper10,fbeforetaxval10,fbeforetaxper11,fbeforetaxval11,fbeforetaxper12,fbeforetaxval12,fbeforetaxper13,fbeforetaxval13,fbeforetaxper14,fbeforetaxval14,fbeforetaxper15,fbeforetaxval15,fbeforetaxper16,fbeforetaxval16,fbeforetaxper17,fbeforetaxval17,fbeforetaxper18,fbeforetaxval18,fbeforetaxper19,fbeforetaxval19,fbeforetaxper20,fbeforetaxval20,ftaxableper,ftaxableval,fcgstper,fcgstval,fsgstper,fsgstval,figstper,figstval,fcessper,fcessval,ftaxper1,ftaxval1,ftaxper2,ftaxval2,ftaxper3,ftaxval3,ftaxper4,ftaxval4,ftaxper5,ftaxval5,ftaxper6,ftaxval6,ftaxper7,ftaxval7,ftaxper8,ftaxval8,ftaxper9,ftaxval9,ftaxper10,ftaxval10,faftertaxper1,faftertaxval1,faftertaxper2,faftertaxval2,faftertaxper3,faftertaxval3,faftertaxper4,faftertaxval4,faftertaxper5,faftertaxval5,faftertaxper6,faftertaxval6,faftertaxper7,faftertaxval7,faftertaxper8,faftertaxval8,faftertaxper9,faftertaxval9,faftertaxper10,faftertaxval10,faftertaxper11,faftertaxval11,faftertaxper12,faftertaxval12,faftertaxper13,faftertaxval13,faftertaxper14,faftertaxval14,faftertaxper15,faftertaxval15,fnettotalper,fnettotalval)select fl_screendata.fscreenid,fl_screendata.fdisper,fl_screendata.fdisval,fl_screendata.fdisvalueper,fl_screendata.fdisvalueval,fl_screendata.fpackingper,fl_screendata.fpackingval,fl_screendata.ffreightper,fl_screendata.ffrieightval,fl_screendata.fbeforetaxper0,fl_screendata.fbeforetaxval0,fl_screendata.fbeforetaxper1,fl_screendata.fbeforetaxval1,fl_screendata.fbeforetaxper2,fl_screendata.fbeforetaxval2,fl_screendata.fbeforetaxper3,fl_screendata.fbeforetaxval3,fl_screendata.fbeforetaxper4,fl_screendata.fbeforetaxval4,fl_screendata.fbeforetaxper5,fl_screendata.fbeforetaxval5,fl_screendata.fbeforetaxper6,fl_screendata.fbeforetaxval6,fl_screendata.fbeforetaxper7,fl_screendata.fbeforetaxval7,fl_screendata.fbeforetaxper8,fl_screendata.fbeforetaxval8,fl_screendata.fbeforetaxper9,fl_screendata.fbeforetaxval9,fl_screendata.fbeforetaxper10,fl_screendata.fbeforetaxval10,fl_screendata.fbeforetaxper11,fl_screendata.fbeforetaxval11,fl_screendata.fbeforetaxper12,fl_screendata.fbeforetaxval12,fl_screendata.fbeforetaxper13,fl_screendata.fbeforetaxval13,fl_screendata.fbeforetaxper14,fl_screendata.fbeforetaxval14,fl_screendata.fbeforetaxper15,fl_screendata.fbeforetaxval15,fl_screendata.fbeforetaxper16,fl_screendata.fbeforetaxval16,fl_screendata.fbeforetaxper17,fl_screendata.fbeforetaxval17,fl_screendata.fbeforetaxper18,fl_screendata.fbeforetaxval18,fl_screendata.fbeforetaxper19,fl_screendata.fbeforetaxval19,fl_screendata.fbeforetaxper20,fl_screendata.fbeforetaxval20,fl_screendata.ftaxableper,fl_screendata.ftaxableval,fl_screendata.fcgstper,fl_screendata.fcgstval,fl_screendata.fsgstper,fl_screendata.fsgstval,fl_screendata.figstper,fl_screendata.figstval,fl_screendata.fcessper,fl_screendata.fcessval,ftaxper1,fl_screendata.ftaxval1,ftaxper2,fl_screendata.ftaxval2,ftaxper3,fl_screendata.ftaxval3,fl_screendata.ftaxper4,fl_screendata.ftaxval4,fl_screendata.ftaxper5,fl_screendata.ftaxval5,fl_screendata.ftaxper6,fl_screendata.ftaxval6,fl_screendata.ftaxper7,fl_screendata.ftaxval7,fl_screendata.ftaxper8,fl_screendata.ftaxval8,fl_screendata.ftaxper9,fl_screendata.ftaxval9,fl_screendata.ftaxper10,fl_screendata.ftaxval10,fl_screendata.faftertaxper1,fl_screendata.faftertaxval1,fl_screendata.faftertaxper2,fl_screendata.faftertaxval2,fl_screendata.faftertaxper3,fl_screendata.faftertaxval3,fl_screendata.faftertaxper4,fl_screendata.faftertaxval4,fl_screendata.faftertaxper5,fl_screendata.faftertaxval5,fl_screendata.faftertaxper6,fl_screendata.faftertaxval6,fl_screendata.faftertaxper7,fl_screendata.faftertaxval7,fl_screendata.faftertaxper8,fl_screendata.faftertaxval8,fl_screendata.faftertaxper9,fl_screendata.faftertaxval9,fl_screendata.faftertaxper10,fl_screendata.faftertaxval10,fl_screendata.faftertaxper11,fl_screendata.faftertaxval11,fl_screendata.faftertaxper12,fl_screendata.faftertaxval12,fl_screendata.faftertaxper13,fl_screendata.faftertaxval13,fl_screendata.faftertaxper14,fl_screendata.faftertaxval14,fl_screendata.faftertaxper15,fl_screendata.faftertaxval15,fl_screendata.fnettotalper,fl_screendata.fnettotalval from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vindex + " and fl_data.ffinid=" + finid + "    Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vindex + " and fl_data.ffinid=" + finid + "  Delete " + extratable + " from " + extratable + " INNER JOIN fl_data ON fl_data.fbid = " + extratable + ".feid where fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vindex + " and fl_data.ffinid=" + finid + "  Delete fl_billadjust from fl_billadjust inner join fl_data on fl_data.fbid=fl_billadjust.fRefId where fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vindex + " and fl_data.ffinid=" + finid + "   delete from fl_data where fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vindex + " and fl_data.ffinid=" + finid + " End";


                SqlCommand cmd = new SqlCommand(sqlqry, con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                
                return false;

            }
        }


        public int GetSavedDeatilsMasterActype(int mid, String table)
        {
           int result = 0;
           int AccType = 0;

            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select AccType  from " + table + " where mid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        
                        AccType = reader.GetInt32(0);

                        con.Close();

                        result = AccType;

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }



        public int GetCustomerOrderno(int accid, String customerordno, String vno, int finid, int vindex)
        {
            int result = 0;
            

            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("SELECT COUNT(fl_header.fcustomerorderno)  FROM fl_header INNER JOIN fl_data ON   fl_data.fhid=fl_header.hid where fl_header.fcustomerorderno='" + customerordno + "' and fl_data.fdebitacc=" + accid + " and fl_data.fvoucherno<>'" + vno + "' and fl_data.ffinid=" + finid + " and fl_data.fvchindex=" + vindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }



        public String finyear(DateTime dte, string yearid)
        {
            string x = "";
            try
            {
                con = connget.Getcompanyconnection();

                string qry = "";

                

                qry = "select fstdate,fenddt from fl_finacialyear where fmasterid=" + yearid + "";

                SqlCommand cmd = new SqlCommand(qry, con);

                using (SqlDataReader saReader = cmd.ExecuteReader())
                {

                    if (saReader.Read())
                    {
                        DateTime startdt = (DateTime)(saReader["fstdate"]);
                        DateTime enddt = (DateTime)(saReader["fenddt"]);

                        

                        con.Close();

                        
                         

                        if (dte < startdt || dte > enddt)
                        {

                            x = "invalid date";

                        }
                        else
                        {
                            x = "";
                        }

                    }
                    else
                    {

                        x = "invalid date";
                    }
                }

                return x;
            }
            catch
            {
                con.Close();

                return "invalid date";
            }
        }


        public String BillWiseAmountReference(int accid, int refid, int reftype)
        {
            
            String result = "";
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("SELECT fl_billadjust.fAmount FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid where fl_billadjust.freftype=" + reftype + " and fl_billadjust.faccid=" + accid + " and fl_billadjust.fRefId=" + refid + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                result = dt.Rows[0]["fAmount"].ToString();

                con.Close();

                return result;
               
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }

        }


        



        


        

        public Int64 RefIdAdjustCount(String refid)
        {
            Int64 result = 0;


            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("SELECT COUNT_BIG(fl_billadjust.fRef) FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid where fl_billadjust.fRef in(select (case when (fRef<0) then (fRef+432147483648) else 0 end) from fl_billadjust where fRefId in(" + refid + "))", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt64(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }



        public int Getinventorysetting(string name)
        {
            try
            {
                con = connget.Getcompanyconnection();


                



                SqlCommand command = new SqlCommand("select " + name + " from fl_inventorysettings where fmasterid =0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }



        public bool InsertUpdateStock(int productid,String date,int warehouse)
        {

            try
            {
               
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[InsertUpdateStock]";
                cmd.Parameters.AddWithValue("@fprodid", productid);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
               
                cmd.ExecuteNonQuery();
                
                con.Close();

                return true;

            }


            catch (SqlException E)
            {
                con.Close();

                return false;
            }
        }


        


        public Double UpdateProductQtyChk(int pid, String dt, String warehouse, String vno, int fiyid, int vindex)
        {

            Double result = 0;

            try
            {
                con = connget.Getcompanyconnection();

               

                SqlCommand command = new SqlCommand("select ISNULL(SUM(PostQty),0) from flview_StockValue where (fvoucherno not in ('" + vno + "') or ffinid not in (" + fiyid + ") or fvchindex not in (" + vindex + ")) and product in (" + pid + ") and Date<='" + dt + "' and fwarehouse in (" + warehouse + ") and finvupdate in (1) and fsuspendflg in (0)", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double fqtyss = reader.GetDouble(0);
                        
                        con.Close();

                        result = fqtyss;

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }


        public int StockCheck(int pid, String dt, String warehouse, String vno, int fiyid, int vindex, Double istockqtys, int loadingflags, int userflagnegative)
        {

            int result = 0;//StockCheck

            try
            {
                

                Double pending = 0;
                

                pending = UpdateProductQtyChk(pid, dt, warehouse, vno, fiyid, vindex);

                   

                if (istockqtys > pending)
                {
                    if (userflagnegative == 1)
                    {
                        MessageBox.Show("You do not have enough stock for this Product,You have " + pending.ToString() + " stock left", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return 1;
                    }
                    else
                    {
                        DialogResult dialogresult = MessageBox.Show("You do not have enough stock for this Product,You have " + pending.ToString() + " stock left.you want to continue", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dialogresult == DialogResult.No)
                        {
                            return 1;
                        }
                        else 
                        {
                            return 0;
                        }
                    }
                    
                }
                else
                {
                    return 0;
                }
            }

            catch (Exception E)
            {
                return 0;
            }

        }


        


        public Double GetPendingAmount(Int64 fref, int accid, int refid)
        {
            Double result = 0;
            //pendingchk

            try
            {
                con = connget.Getcompanyconnection();

               

                SqlCommand command = new SqlCommand("select isnull(sum(fAmount),0) from fl_billadjust where faccid=" + accid + " and fRefId<>" + refid + " group by (case when fRef<0 then (fRef+432147483648) else (fRef+432147483648-432147483648) end) having max((case when fRef<0 then (fRef+432147483648) else (fRef+432147483648-432147483648) end))=" + fref + "", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetDouble(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }

        public DataTable GetProductWarehouse(String vno, int vindex, int finyid)
        {
            DataTable dt = new DataTable();
            try
            {

                con = connget.Getcompanyconnection();

                String query = "select fprodid,fwarehouse from fl_data where fvoucherno='" + vno + "' and fvchindex=" + vindex + " and ffinid=" + finyid + " and fprodid<>0 group by fprodid,fwarehouse";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                

                da.Fill(dt);
                
                con.Close();

                

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }


        public int GetCostCenterVnoDetails(int vind, int ffinid)
        {
            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select COUNT(fvno) from fl_financialyearsetting1 where fvind =" + vind + " and ffinid =" + ffinid + " and fcostcenterflag =1", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }



        }


        public String GetccVnoDetails(int vind, int ffinid, int costcenter)
        {
            String result = "";
            String result1 = "";
            String result2 = "";
            String result3 = "";
            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select fvno,fprefix,fsuffix from fl_financialyearsetting1 where fvind =" + vind + " and ffinid =" + ffinid + " and fcostcenterid =" + costcenter + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result1 = reader.GetString(0);

                        result2 = reader.GetString(1);

                        result3 = reader.GetString(2);

                        con.Close();

                        result = "fvno=" + result1 + ",";

                        result = result + "fprefix=" + result2 + ",";

                        result = result + "fsuffix=" + result3 + ",";

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        

        



        public String NextGetVno(int lflag, int vouchertype, int finyid, String txtboxvno)
        {
            String vno = "";
            try
            {
                String getprefix = "";
                String like = "";
                String vnumchk = "";
                String prefix = "";
                String vnumber = "";
                if (lflag == 0)
                {
                    vnumchk = Loadfinancialyearsetting(vouchertype, finyid);

                    prefix = GetPrefix(vouchertype, finyid);
                   
                    if (vnumchk != "")
                    {


                        getprefix = prefix;
                        like = "";
                        if (getprefix == "")
                        {
                            getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                            like = "not like";
                        }
                        else
                        {

                            like = "like";
                        }

                       

                    }
                }
                else if (lflag == 1)
                {
                    if (txtboxvno != "")
                    {
                        vnumchk = Loadfinancialyearsetting(vouchertype, finyid);

                       

                        getprefix = GetMaxPrefix(txtboxvno);
                        like = "";
                        if (getprefix == "")
                        {
                            getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                            like = "not like";
                        }
                        else
                        {
                            
                            like = "like";
                        }
                    }

                   
                }

                else if (lflag == 2)
                {
                    vnumchk = Loadfinancialyearsetting(vouchertype, finyid);

                    prefix = GetPrefix(vouchertype, finyid);

                    if (vnumchk != "")
                    {
                        getprefix = GetMaxPrefix(vnumchk);
                        like = "";
                        if (getprefix == "")
                        {
                            getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                            like = "not like";
                        }
                        else
                        {

                        like = "like";
                        }
                    }
                }

               

                vnumber = GetPrefixMaxno(vouchertype, finyid, getprefix, like);
                

                vno = "";

                if (vnumber == "")
                {

                    vnumchk = ToUpperCharacter(vnumchk);
                    vno = vnumchk;
                }
                else
                {
                    String vnum = GetNextCode(vnumber);

                    vno = vnum;
                }

                

                return vno;
            }
            catch
            {
                return "";
            }

        }



        


        public String LoadVnoCostCenterWise(int lflag, int costc, int vouchertype, int finyid, String txtboxvno)
        {
            String txtvno = "";
            String getprefix = "";
            String like = "";
            int flg = 0;
            try
            {
                String details = GetccVnoDetails(vouchertype, finyid, costc);
                if (details == "")
                {
                    txtvno = "";
                }
                else
                {
                    String vnumchk = Settingvalue(details, "fvno=");
                    String prefix = Settingvalue(details, "fprefix=");
                    if (vnumchk == "")
                    {
                        txtvno = "";
                    }
                    else
                    {
                        if (lflag == 0)
                        {

                            if (vnumchk != "")
                            {


                                getprefix = prefix;
                                like = "";
                                if (getprefix == "")
                                {
                                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                                    like = "not like";
                                }
                                else
                                {

                                    like = "like";
                                }

                                flg = 1;

                            }


                        }
                        else if (lflag == 1)
                        {
                            if (txtboxvno != "")
                            {
                                getprefix = GetMaxPrefix(txtboxvno);
                                like = "";
                                if (getprefix == "")
                                {
                                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                                    like = "not like";
                                }
                                else
                                {

                                    like = "like";
                                }

                                flg = 1;
                            }


                        }

                        else if (lflag == 2)
                        {

                            if (vnumchk != "")
                            {
                                getprefix = prefix;
                                like = "";
                                if (getprefix == "")
                                {
                                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                                    like = "not like";
                                }
                                else
                                {

                                    like = "like";
                                }

                                flg = 1;
                            }

                        }


                        txtvno = "";
                        if (flg == 1)
                        {
                            String vnumber = GetPrefixMaxno(vouchertype, finyid, getprefix, like);
                            if (vnumber == "")
                            {
                                vnumchk = ToUpperCharacter(vnumchk);
                                txtvno = vnumchk;
                            }
                            else
                            {
                                String vnum = GetNextCode(vnumber);
                                txtvno = vnum;
                            }
                        }
                    }
                }

                return txtvno;
            }
            catch
            {
                return "";
            }
        }



      



        public String userlogincheck(String name, String pass, String Storeproc)
        {
            String details = "";
            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@pass", pass);

                cmd.Parameters.Add("@masid", SqlDbType.Int);
                cmd.Parameters["@masid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@block_user", SqlDbType.Int);
                cmd.Parameters["@block_user"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                int mid = (int)cmd.Parameters["@masid"].Value;

                int blockuser = (int)cmd.Parameters["@block_user"].Value;

                details = details + "masid=" + mid + ",";

                details = details + "block_user=" + blockuser + ",";

                con.Close();

                return details;

            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }
        }


        

        public int lgn(String fname, String pass, Label uname, Label uRole, Label ucostcenter, Label uwarehouse)
        {

            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getuser]";
                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@pass", pass);


                cmd.Parameters.Add("@fname1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname1"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@RoleId", SqlDbType.Int);
                cmd.Parameters["@RoleId"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouse", SqlDbType.Int);
                cmd.Parameters["@fwarehouse"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();

                String fname1 = (string)cmd.Parameters["@fname1"].Value;
                uname.Text = fname1;

                int fcostcenter = (int)cmd.Parameters["@fcostcenter"].Value;
                ucostcenter.Text = fcostcenter.ToString();
                
                int RoleId = (int)cmd.Parameters["@RoleId"].Value;
                uRole.Text = RoleId.ToString();

                int fwarehouse = (int)cmd.Parameters["@fwarehouse"].Value;
                uwarehouse.Text = fwarehouse.ToString();

                
                con.Close();
                return 1;

            }
            catch (Exception E)
            {
                

                con.Close();
                return 0;

            }


        }



        public bool RoleInfo(int roleid,Label urole,Label urights,Label urestricts)
        {

            

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select frolename,Rights,restricts from fl_role where froleid=" + roleid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        urole.Text = reader.GetString(0);

                        urights.Text = reader.GetString(1);

                        urestricts.Text = reader.GetString(2);

                        con.Close();

                        return true;

                    }

                    else
                    {
                        con.Close();

                        urole.Text = "";

                        urights.Text ="";

                        urestricts.Text = "";

                        return false;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                urole.Text = "";

                urights.Text = "";

                urestricts.Text = "";

                return false;
            }

        }


        public bool Loadrolname(ComboBox cmb)
        {
            
            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select Id,Name from flview_role order by Name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        


        public bool BillWiseAdjustmentBody(int accid, int refid, String sign, DataGridView dgv, String txtdecimal, String get_string, TextBox newacc, TextBox onacc, String Get_string_id, int flg, DataGridView tdgv, int indexx, String drcr, String ovrrefid)
        {
            Double result = 0;

            
            String l = "";
            if (txtdecimal == "")
            {
                l = "0";
            }
            else
            {
                l = txtdecimal.Length.ToString();
            }

            

            try
            {

                con = connget.Getcompanyconnection();

                String Adjmtstr = "";

                String Tds = "";

                String DebitAmt = "";

                if (flg == 0 || flg == 1)
                {

                    if (Get_string_id == "0")
                    {
                        Adjmtstr = " CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end)";

                        Tds = "Tds";

                        DebitAmt = "DebitAmt";


                    }
                    else
                    {
                        Adjmtstr = "''";

                        Tds = "'' Tds";

                        DebitAmt = "'' DebitAmt";

                        newacc.Text = "";

                        onacc.Text = "";


                    }
                }
                else
                {
                    Adjmtstr = "''";

                    Tds = "'' Tds";

                    DebitAmt = "'' DebitAmt";

                    newacc.Text = "";

                    onacc.Text = "";

                    
                    ovrrefid = " and fl_billadjust.fRefId not in(" + ovrrefid + ")";
                }


                String query = "WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (" + refid + ")) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (4)) then fl_billadjust.fAmount else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (5)) then fl_billadjust.fAmount else 0 end)) as DebitAmt FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 " + ovrrefid + " group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select (select fvoucherabr from fl_vouchertypes where fvouchertype=qry1.Vindex) as VoucherType,qry1.Voucherno as Voucher,qry1.BillNo as BillNo,qry1.faccid as faccid,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,convert(varchar,qry1.BillAmount) as BillAmount,CONVERT(varchar,Abs(qry1.PendingAmount)) as PendingAmount," + Adjmtstr + " as AdjAmt," + Tds + "," + DebitAmt + " from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.faccid in(" + accid + ") and qry1.drcr" + sign + "0 ORDER BY qry1.Vindex,LEFT(qry1.Voucherno ,CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(qry1.Voucherno, CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno) END,LEN(qry1.Voucherno)),50)asc";

                
             

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

               
                da.Fill(dt);

                
                

                int dtcnt = 0;

                dtcnt = dt.Rows.Count;



                if (flg == 2)
                {
                    for (int t = 0; t < tdgv.Rows.Count; t++)
                    {
                        
                            int taccid = 0;
                            try
                            {
                                taccid = Convert.ToInt32(tdgv.Rows[t].Cells["fdebitacc"].Value.ToString());
                            }
                            catch
                            {
                                taccid = 0;
                            }

                            int bid = 0;
                            try
                            {
                                bid = Convert.ToInt32(tdgv.Rows[t].Cells["fbid"].Value.ToString());
                            }
                            catch
                            {
                                bid = 0;
                            }


                            if (taccid == accid)
                            {
                                String add = "";
                                try
                                {
                                    add = tdgv.Rows[t].Cells["faddition1"].Value.ToString();
                                }
                                catch
                                {
                                    add = "";
                                }

                                if (add != "")
                                {
                                    String refvvalue = PrintRemoveTextboxSettings(add, "refvvalue=", ";");


                                    refvvalue = refvvalue.Replace(@";", string.Empty);

                                    refvvalue = refvvalue.Replace(@"refvvalue=", string.Empty);

                                    String newrefflg = PrintRemoveTextboxSettings(add, "newrefflg=", ";");

                                    newrefflg = newrefflg.Replace(@";", string.Empty);

                                    newrefflg = newrefflg.Replace(@"newrefflg=", string.Empty);

                                    String onaccrefflg = PrintRemoveTextboxSettings(add, "onaccrefflg=", ";");

                                    onaccrefflg = onaccrefflg.Replace(@";", string.Empty);

                                    onaccrefflg = onaccrefflg.Replace(@"onaccrefflg=", string.Empty);

                                    String dgvamtrefflg = PrintRemoveTextboxSettings(add, "dgvamtrefflg=", ";");

                                    dgvamtrefflg = dgvamtrefflg.Replace(@";", string.Empty);

                                    dgvamtrefflg = dgvamtrefflg.Replace(@"dgvamtrefflg=", string.Empty);

                                    String refformula = PrintRemoveTextboxSettings(add, "refformula=", ";");

                                    refformula = refformula.Replace(@";", string.Empty);

                                    refformula = refformula.Replace(@"refformula=", string.Empty);


                                    String refstrr = PrintRemoveTextboxSettings(add, "refstr=", ";");

                                    refstrr = refstrr.Replace(@";", string.Empty);

                                    refstrr = refstrr.Replace(@"refstr=", string.Empty);


                                    String fdrcr = PrintRemoveTextboxSettings(add, "refformula=", ";");

                                    fdrcr = fdrcr.Replace(@";", string.Empty);

                                    fdrcr = fdrcr.Replace(@"refformula=", string.Empty);

                                    if (fdrcr != drcr)
                                    {
                                        continue;
                                    }


                                    string[] separatorss = { "," };
                                    String[] strlistt = refvvalue.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                                    String[] refstr = refstrr.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);



                                    int cnt = strlistt.Count();
                                    int refcnt = refstr.Count();

                                    try
                                    {


                                        for (int i = 0; i < cnt; i++)
                                        {

                                            if (newrefflg != "0")
                                            {
                                                if (t == indexx)
                                                {
                                                    newacc.Text = LoadDecimalDGV(strlistt[i], txtdecimal);
                                                }

                                                newrefflg = "0";

                                                continue;

                                            }
                                            if (onaccrefflg != "0")
                                            {
                                                if (t == indexx)
                                                {
                                                    onacc.Text = LoadDecimalDGV(strlistt[i], txtdecimal);
                                                }

                                                onaccrefflg = "0";

                                                continue;

                                            }
                                            if (dgvamtrefflg != "0")
                                            {
                                                long frefs = 0;
                                                try
                                                {
                                                    frefs = Convert.ToInt64(refstr[i]);
                                                }
                                                catch
                                                {
                                                    frefs = 0;
                                                }

                                                try
                                                {
                                                    DataRow[] foundRows = dt.Select("fRef= " + frefs + "");


                                                    foreach (DataRow row in foundRows)
                                                    {




                                                        Double Adjval = 0;
                                                        try
                                                        {
                                                            Adjval = Convert.ToDouble(strlistt[i]);
                                                        }
                                                        catch
                                                        {
                                                            Adjval = 0;
                                                        }

                                                        if (t == indexx)
                                                        {
                                                            row.SetField("AdjAmt", Adjval);
                                                        }

                                                        Double rowvalue = Convert.ToDouble(row.Field<String>("PendingAmount").ToString());



                                                        if (t != indexx)
                                                        {
                                                            if ((rowvalue - Adjval) <= 0)
                                                            {
                                                                row.Delete();
                                                            }
                                                            else
                                                            {
                                                                row.SetField("PendingAmount", ((rowvalue) - Adjval));
                                                            }
                                                        }
                                                        
                                                    }
                                                }
                                                catch
                                                {

                                                }

                                                try
                                                {

                                                    dt.AcceptChanges();
                                                }
                                                catch
                                                {

                                                }

                                                continue;

                                            }

                                        }


                                    }
                                    catch
                                    {

                                    }
                                }
                            }

                        
                    }
                }



                if (flg == 1)
                {


                    if (Get_string_id != "0")
                    {


                        String refvvalue = PrintRemoveTextboxSettings(get_string, "refvvalue=", ";");


                        refvvalue = refvvalue.Replace(@";", string.Empty);

                        refvvalue = refvvalue.Replace(@"refvvalue=", string.Empty);

                        String newrefflg = PrintRemoveTextboxSettings(get_string, "newrefflg=", ";");

                        newrefflg = newrefflg.Replace(@";", string.Empty);

                        newrefflg = newrefflg.Replace(@"newrefflg=", string.Empty);

                        String onaccrefflg = PrintRemoveTextboxSettings(get_string, "onaccrefflg=", ";");

                        onaccrefflg = onaccrefflg.Replace(@";", string.Empty);

                        onaccrefflg = onaccrefflg.Replace(@"onaccrefflg=", string.Empty);

                        String dgvamtrefflg = PrintRemoveTextboxSettings(get_string, "dgvamtrefflg=", ";");

                        dgvamtrefflg = dgvamtrefflg.Replace(@";", string.Empty);

                        dgvamtrefflg = dgvamtrefflg.Replace(@"dgvamtrefflg=", string.Empty);

                        String refformula = PrintRemoveTextboxSettings(get_string, "refformula=", ";");

                        refformula = refformula.Replace(@";", string.Empty);

                        refformula = refformula.Replace(@"refformula=", string.Empty);


                        String refstrr = PrintRemoveTextboxSettings(get_string, "refstr=", ";");

                        refstrr = refstrr.Replace(@";", string.Empty);

                        refstrr = refstrr.Replace(@"refstr=", string.Empty);


                        String DueDatestr = PrintRemoveTextboxSettings(get_string, "DueDatestr=", ";");

                        DueDatestr = DueDatestr.Replace(@";", string.Empty);

                        DueDatestr = DueDatestr.Replace(@"DueDatestr=", string.Empty);


                        String tds = PrintRemoveTextboxSettings(get_string, "tds=", ";");

                        tds = tds.Replace(@";", string.Empty);

                        tds = tds.Replace(@"tds=", string.Empty);

                        String debitamt = PrintRemoveTextboxSettings(get_string, "debitamt=", ";");

                        debitamt = debitamt.Replace(@";", string.Empty);

                        debitamt = debitamt.Replace(@"debitamt=", string.Empty);





                        string[] separatorss = { "," };
                        String[] strlistt = refvvalue.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                        String[] refstr = refstrr.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        String[] tdsstr = tds.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);



                        String[] debtamtstr = debitamt.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int cnt = strlistt.Count();
                        int refcnt = refstr.Count();


                        try
                        {


                            for (int i = 0; i < cnt; i++)
                            {

                                if (newrefflg != "0")
                                {

                                    newacc.Text = LoadDecimalDGV(strlistt[i], txtdecimal);


                                    newrefflg = "0";

                                    continue;

                                }
                                if (onaccrefflg != "0")
                                {

                                    onacc.Text = LoadDecimalDGV(strlistt[i], txtdecimal);


                                    onaccrefflg = "0";

                                    continue;

                                }
                                if (dgvamtrefflg != "0")
                                {
                                    long frefs = 0;
                                    try
                                    {
                                        frefs = Convert.ToInt64(refstr[i]);
                                    }
                                    catch
                                    {
                                        frefs = 0;
                                    }

                                    try
                                    {
                                        DataRow[] foundRows = dt.Select("fRef= " + frefs + "");


                                        foreach (DataRow row in foundRows)
                                        {
                                            Double tdsval = 0;
                                            try
                                            {
                                                tdsval = Convert.ToDouble(tdsstr[i]);
                                            }
                                            catch
                                            {
                                                tdsval = 0;
                                            }


                                            row.SetField("Tds", tdsval);

                                            Double dbtval = 0;
                                            try
                                            {
                                                dbtval = Convert.ToDouble(debtamtstr[i]);
                                            }
                                            catch
                                            {
                                                dbtval = 0;
                                            }
                                            row.SetField("DebitAmt", dbtval);


                                            Double Adjval = 0;
                                            try
                                            {
                                                Adjval = Convert.ToDouble(strlistt[i]);
                                            }
                                            catch
                                            {
                                                Adjval = 0;
                                            }
                                            row.SetField("AdjAmt", Adjval);


                                        }
                                    }
                                    catch
                                    {

                                    }

                                    try
                                    {

                                        dt.AcceptChanges();
                                    }
                                    catch
                                    {

                                    }

                                    continue;

                                }

                            }


                        }
                        catch
                        {

                        }

                    }

                }





                if (dtcnt > 0)
                {

                    List<BillAdjustment> BillAdjust = new List<BillAdjustment>();
                    var source = new BindingSource();
                    BillAdjust = (from DataRow dr in dt.Rows
                                  select new BillAdjustment()
                                  {
                                      VoucherType = dr["VoucherType"].ToString(),

                                      Voucher = dr["Voucher"].ToString(),

                                      BillNo = dr["BillNo"].ToString(),

                                      faccid = dr["faccid"].ToString(),

                                      fRef = dr["fRef"].ToString(),

                                      Date = dr["Date"].ToString(),

                                      DueDate = dr["DueDate"].ToString(),

                                      BillAmount = LoadDecimalDGV(dr["BillAmount"].ToString(), txtdecimal),

                                      PendingAmount = LoadDecimalDGV(dr["PendingAmount"].ToString(), txtdecimal),

                                      AdjAmt = LoadDecimalDGV(dr["AdjAmt"].ToString(), txtdecimal),

                                      tds = LoadDecimalDGV(dr["Tds"].ToString(), txtdecimal),

                                      DebitAmt = LoadDecimalDGV(dr["DebitAmt"].ToString(), txtdecimal),


                                  }).ToList();

                    

                    source.DataSource = BillAdjust;

                    dgv.DataSource = source;

                    dgv.ReadOnly = false;
                }
               
                

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;
                
            }

        }

       

        public int Financialcostcenter(int vind,int ffinid)
        {

            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fcostcenterflag from fl_financialyearsetting1 where fvind=" + vind + " and ffinid=" + ffinid + " group by fcostcenterflag", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }
        



        


        public void InvoiceReport(DataGridView dgv, String fromdate, String todate, String view)
        {
            try
            {

                con = connget.Getcompanyconnection();



                

                SqlDataAdapter da = new SqlDataAdapter("select Date,vno,Customer,SalesAccount,Qty,Gross,CGST,SGST,IGST,Total from " + view + " where dt >= '" + fromdate + "' and dt <='" + todate + "'", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv.DataSource = dt;

                

                dgv.Columns["Qty"].DefaultCellStyle.Format = "#0.00";
                dgv.Columns["Gross"].DefaultCellStyle.Format = "#0.00";
                dgv.Columns["CGST"].DefaultCellStyle.Format = "#0.00";

                dgv.Columns["SGST"].DefaultCellStyle.Format = "#0.00";
                dgv.Columns["IGST"].DefaultCellStyle.Format = "#0.00";
                dgv.Columns["Total"].DefaultCellStyle.Format = "#0.00";

                dgv.Columns["vno"].HeaderText = "Invoice No";
                dgv.Columns["SalesAccount"].HeaderText = "Sales Account";

                con.Close();

               
            }

            catch (Exception E)
            {
                con.Close();

                

            }
        }


        public String companydetails(int masterid, String text)
        {
            String result = "";

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + text + " from fl_companydetails where fmasterid=" + masterid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }
        }





        public String DateDueDate(String date, String duedate)
        {
            string result = "";
            try
            {

                String fyear = date.Substring(0, 4);
                String fmonth = date.Substring(5, 2);
                String fday = date.Substring(8, 2);

                int fd = int.Parse(fday);
                int fm = int.Parse(fmonth);
                int fy = int.Parse(fyear);


                String tyear = duedate.Substring(0, 4);
                String tmonth = duedate.Substring(5, 2);
                String tday = duedate.Substring(8, 2);


                int td = int.Parse(tday);
                int tm = int.Parse(tmonth);
                int ty = int.Parse(tyear);





                if ((td < fd) && (tm == fm))
                {
                    result = "1";
                }

                else if ((tm < fm) && (ty == fy))
                {
                    result = "1";
                }

                else if ((ty < fy))
                {
                    result = "1";
                }

                else
                {
                    result = "";
                }

                return result;
            }
            catch
            {
                con.Close();

                return "1";
            }
        }

        //product Master

        public bool LoadProductType(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_productypesearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadProductCategory(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_productcategorysearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public bool LoadProductValuationMethod(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_productvaluationmethodsearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }

        public bool LoadUnits(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_unitsmaster order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;
                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                

                con.Close();
                return true;


            }

            catch (Exception E)
            {
                con.Close();
                return false;


            }

        }


        public bool LoadTax(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_taxmaster order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
               
                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }

        public bool LoadProductpricebook(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_productpricebook order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        public String LoadDateFrom(String table)
        {

            String result = "";
            try
            {
                con = connget.Getcompanyconnection();


                SqlCommand command = new SqlCommand("select top 1(select convert(varchar, fstdate , 103)) from " + table + " where fmasterid<>0 order by fname", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return result;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return result;
            }

        }

        //Account Search

        public bool LoadmasterByName(ComboBox cmb, String view)
        {


            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("select Name,mid from " + view + " order by Name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);



                cmb.DataSource = dt;


                cmb.ValueMember = "mid";
                cmb.DisplayMember = "Name";
                cmb.SelectedValue = 0;


                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadmasterByCode(ComboBox cmb, String view)
        {


            try
            {

                con = connget.Getcompanyconnection();

               

                String sql = "";

                sql = "select Code,mid from flview_accountmaster order by Code";

                SqlDataAdapter da = new SqlDataAdapter("select Code,mid from " + view + " order by Code,mid", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "Code";
                cmb.ValueMember = "mid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool DeleteAccount(int mid, String table, String customtable, String headertable, String attachtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();

                

                sqlqry = " if exists(select fmasterid from " + table + " where fmasterid=" + mid + ") Begin delete from " + table + " where fmasterid=" + mid + " if not exists(select fmasterid from " + table + " where fmasterid=" + mid + ") Begin delete from " + customtable + " where fcustomid=" + mid + " delete from " + headertable + " where fheaderid=" + mid + " delete from " + attachtable + " where fattid=" + mid + "  end end";

                

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                

                return false;

            }
        }


        public bool DeleteAccountGroup(String mid, String table, String customtable, String headertable, String attachtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();

                

                sqlqry = " if exists(select fmasterid from " + table + " where fmasterid in (" + mid + ")) Begin delete from " + table + " where fmasterid in (" + mid + ")  if not exists(select fmasterid from " + table + " where fmasterid in (" + mid + ")) Begin delete from " + customtable + " where fcustomid in (" + mid + ") delete from " + headertable + " where fheaderid in (" + mid + ") delete from " + attachtable + " where fattid in (" + mid + ") end end";

                

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                

                return false;

            }
        }


        public String GetMasterName(String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fTitle from " + table + " where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }



        

        public DataTable Reports(String qry, int finid, int vindex, String vno)
        {
            DataTable dt = new DataTable();

           
            String query = "";
            try
            {

                con = connget.Getcompanyconnection();


                

                if (qry != "")
                {
                    query = "with cte as(" + qry + ")select * from flview_printsettings inner join cte on  flview_printsettings.fbid = cte.feid where flview_printsettings.ffinid=" + finid + " and flview_printsettings.fvchindex=" + vindex + " and flview_printsettings.InvoiceNo='" + vno + "'";
                }
                else
                {
                    query = "select * from flview_printsettings where flview_printsettings.ffinid=" + finid + " and flview_printsettings.fvchindex=" + vindex + " and flview_printsettings.InvoiceNo='" + vno + "'";
                }

                

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);


                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public DataTable CompanyReports()
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select fname as companyname,fcompanyaddress as Address,(select fname from fl_state where fmasterid=fstate) as state,fgstin as gstin,(select fname from fl_city where fmasterid=fcity) as city,(select fcode from fl_state where fmasterid=fstate) as code,flogo,fpin as fpin,femail as email,fmobile as mobile,fpan as pan from fl_companydetails", con);

                da.Fill(dt);


                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public DataTable CustomReports(String qry, int finid, int vindex, String vno, String table)
        {
            DataTable dt = new DataTable();

            String query = "";
            try
            {

                con = connget.Getcompanyconnection();

                query = "select " + qry + "  from " + table + " INNER JOIN fl_header ON " + table + ".fcustomid = fl_header.hid where fl_header.vind=" + vindex + " and fl_header.vno='" + vno + "' and fl_header.ffinid=" + finid + "";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                

                da.Fill(dt);


                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public String printsettingsTable(String val1, String val2, String val3, String cstyle, String Textstyle, String tablevalue, String bordervalue, int v)
        {
            String value = "";
            try
            {
                String qu=@"""";

                String posfind = "";

                String txtbox = "<Textbox Name=" + qu + "lbl_product_tablix" + qu + ">";

                int pos = val1.IndexOf(txtbox) + txtbox.Length;

                String txtname = "<Textbox Name=" + qu + "tablix_txt" + v + "" + qu + ">";

                String txt = "<rd:DefaultName>tablix_txt" + v + "</rd:DefaultName>";

                val1 = val1.Insert(pos, txtname);

                val1 = val1.Remove(0, pos);

                String value1 = printsettings(val1, tablevalue, "</Value>", "</Value>", "<Value>");

                value1 = printsettings(value1, cstyle, "</Style>", "</Style>", "<Style>");
                
                
                
                String value2 = printsettings(val2, Textstyle, "<Style />", "<Style />", "<Style />");


                String value3 = printsettings(val3, txt, "</rd:DefaultName>", "</rd:DefaultName>", "<rd:DefaultName>");


                String value4 = printsettings(value3, bordervalue, "</Border>", "</Border>", "<Border>");


                

                if ((value1 != "") && (value2 != "") && (value4 != ""))
                {
                    value = value1 + value2 + value4;

                }
                else
                {
                    value = "";
                }
                return value;
               
            }
            catch
            {
                value = "";

                return value;
            }
        }


        public String printsettings(String val1, String insertvalue, String insert, String removeto, String removefrom)
        {
            String value = "";
            try
            {
                String posfind = "";

                int pos = val1.IndexOf(insert) + insert.Length;

                val1 = val1.Insert(pos, insertvalue);

                

                int oldpos = val1.IndexOf(removefrom);

                posfind = val1.Substring(oldpos);

                

                int oldpos2 = posfind.IndexOf(removeto) + removeto.Length;

                val1 = val1.Remove(oldpos, oldpos2);

                value = val1;

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }


        public String PrintRemoveTextboxSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";
                

                rectv1 = allvalue.IndexOf(from);

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOf(to) + to.Length;

                val = allvalue.Substring(rectv1, rectv2);

                

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }



        public String PrintRemoveSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from);

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOf(to) + to.Length;

                allvalue = allvalue.Remove(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }


        public String PrintHSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOf(to);

                allvalue = allvalue.Remove(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }



        public String printInsertsettings(String val1, String insertvalue, String insert)
        {
            String value = "";
            try
            {
               

                int pos = val1.IndexOf(insert) + insert.Length;

                val1 = val1.Insert(pos, insertvalue);

                value = val1;

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }


        public String printInsertBeforesettings(String val1, String insertvalue, String insert)
        {
            String value = "";
            try
            {


                int pos = val1.IndexOf(insert);

                if (pos < 0)
                {
                    value = "";
                }
                else
                {
                    val1 = val1.Insert(pos, insertvalue);

                    value = val1;
                }
                

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }


        public String PrintFindMMent(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOf(to);

                allvalue = allvalue.Substring(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }



        public String PrintSettingsForFindValues(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOf(to) + to.Length;

                allvalue = allvalue.Substring(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }


        public String PrintSettingsLastValues(String allvalue, String from)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from);

                allvalue = allvalue.Substring(rectv1);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }


        public String PrintSettingsLastValuesGet(String allvalue, String from)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOf(from) + from.Length;

                allvalue = allvalue.Substring(rectv1);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }



        public DataTable GetPrintDetails()
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select * from flview_printsettings where ffinid in(-1)", con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }



        public DataTable GetPrintSettingCustom(String qry,int vindex, String table)
        {
            DataTable dt = new DataTable();
            String query = "";
            try
            {

                con = connget.Getcompanyconnection();

                query = "select " + qry + " from " + table + " where fvoucherindex=" + vindex + "";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public String GetPrintSettingsDRCR(String table, int vindex)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select AccountSign from " + table + " where fvouchertype=" + vindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }


        public int LoadFileName(ComboBox cmb, int vindex)
        {

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,ffilename,fsdef from fl_printsettings where factive in(1) and fvoucherindex in(" + vindex + ") order by fsdef desc,fmasterid desc", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "ffilename";
                cmb.ValueMember = "fmasterid";
                


                int cnt = dt.Rows.Count;

                int flg = 0;
                for (int j = 0; j < cnt; j++)
                {
                    int chkdef = Convert.ToInt32(dt.Rows[j]["fsdef"]);
                    int masterid = Convert.ToInt32(dt.Rows[j]["fmasterid"]);
                    if (chkdef == 1)
                    {
                        cmb.SelectedValue = masterid.ToString();
                        flg = 1;
                        break;
                    }
                    else
                    {
                        flg = 0;
                        break;
                    }
                }

                if (flg == 0)
                {
                    cmb.SelectedIndex = -1;
                    
                }
                
                con.Close();

                return cnt;
            }

            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }


        public DataTable GetFileFound(int vindex, int mid)
        {

            DataTable dt = new DataTable();
            String query = "";
            try
            {

                con = connget.Getcompanyconnection();

                query = "select ffilename,foverall from fl_printsettings where fvoucherindex in(" + vindex + ") and fmasterid in(" + mid + ")";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }


        public String SettingValueforsemi(String value, String FirstString)
        {
            try
            {


                String middle = "";
                String LastString = ";";

                string FinalString;
                int Pos1 = value.IndexOf(FirstString) + FirstString.Length;
                middle = value.Substring(Pos1);

              
                int Pos2 = middle.IndexOf(LastString);
                FinalString = value.Substring(Pos1, Pos2);

                return FinalString;
            }

            catch (Exception E)
            {
                return "";
            }
        }


        public String CheckDuplicateDefaultFile(String name, int vindex, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fvindex", vindex);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }


        }


        public String SettingsForLessGreater(String vals, String pattern, String replacement)
        {
            String results = "";
            try
            {
                Regex rgx = new Regex(pattern);
                results = rgx.Replace(vals, replacement);
                return results;

            }
            catch
            {
                return "";
            }

        }


        public void fileoption(ComboBox cmb_fileoption, Button btn_cancelfile, Panel pnl, Button btn_oks, String name)
        {
            String filechk = "";
            try
            {
                
                SaveFileDialog sfd = new SaveFileDialog();

                

                sfd.Filter = "Excel File (.xlsx)|*.xlsx";

                sfd.FileName = name;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    String path = sfd.FileName;


                    String filepath = System.IO.Path.GetDirectoryName(path);

                    String filename = System.IO.Path.GetFileName(path);

                    String filefilter = System.IO.Path.GetExtension(path);

                    if (filefilter == ".xlsx")
                    {
                        String dir = getreg.GetRegistryName("ImportsDirectory");

                        String filefound = "";
                        String filefound1 = "";
                        String filefound2 = "";

                        if (File.Exists(@"" + dir + "" + name + ".xlsx"))
                        {
                            filefound1 = "" + name + ".xlsx";
                        }

                        if (File.Exists(@"" + dir + "" + name + ".xls"))
                        {
                            filefound2 = "" + name + ".xls";
                        }

                        if (filefound1 != "" && filefound2 != "")
                        {
                            pnl.Visible = true;

                            cmb_fileoption.Items.Add(filefound1);
                            cmb_fileoption.Items.Add(filefound2);
                            cmb_fileoption.SelectedItem = filefound1;

                            btn_cancelfile.Click += delegate
                            {
                                pnl.Visible = false;

                                MessageBox.Show("File Not Selected", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                                filefound = "";

                                return;
                            };

                            btn_oks.Click += delegate
                            {
                                pnl.Visible = false;

                                filefound = cmb_fileoption.SelectedItem.ToString();

                                bool fsaved = MasterFileSaveOption(dir, filefound, filepath, filename);

                                if (fsaved == true)
                                {
                                    MessageBox.Show("File downloaded successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("File download failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                                    return;
                                }

                            };

                            return;

                        }
                        else if (filefound1 != "")
                        {
                            filefound = filefound1;
                        }
                        else if (filefound2 != "")
                        {
                            filefound = filefound2;
                        }
                        else
                        {
                            MessageBox.Show("Sorry file not found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                            return;
                        }

                        bool ffsaved = MasterFileSaveOption(dir, filefound, filepath, filename);

                        if (ffsaved == true)
                        {
                            MessageBox.Show("File downloaded successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                        else
                        {
                            MessageBox.Show("File download failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sorry to download", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }

                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);

                return;
            }
        }


        public bool MasterFileSaveOption(String direct, String ffound, String fpath, String fname)
        {
            String sor = Path.Combine(direct, ffound);
            String des = Path.Combine(fpath, fname);
            try
            {
                if (File.Exists(des))
                {
                    File.Delete(des);
                }

                File.Copy(sor, des);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);

                return false;
            }
        }


        



        public bool GetDataScreenExtra(DataGridView dgv, ComboBox paymentterm, DateTimePicker date, DateTimePicker duedate, ComboBox placeofsupply, String voucherno, int vindex, int ffinyid, ComboBox account, ComboBox customer, ComboBox warehouse, ComboBox costcenter, ComboBox shipto, CheckBox updstock, CheckBox makerecept, CheckBox updfinance, ComboBox pricebook, TextBox exchangerate, String qtydecmalzero, String decmalzero, Label lblpending, CheckBox addshipto, String decmalzerovalue, int cnt, String accstring, String fieldtypes, String table, int vhrflag, String drcr)
        {

            try
            {



                con = connget.Getcompanyconnection();
                int prid = 0;




                SqlDataAdapter da = new SqlDataAdapter("select fl_data.fdate,fl_data.fduedate,fl_data.fsuspendflg,fl_data.fbid,fl_data.fprodid,(select fprintname from fl_productmaster where fmasterid=fl_data.fprodid) as fdesc,fl_data.ftax,fl_data.funit,fl_data.fdebitacc,fl_data.fcreditacc,fl_data.fshipto,fl_data.fstate,fl_data.fcostcenter,fl_data.fwarehouse,fl_data.fpaymentterms,fl_data.fpricebookid,fl_data.ffinupdate,fl_data.finvupdate,fl_data.fexchangrate,fl_data.fmakerecipt,fl_data.fqty,fl_data.frate,fl_data.fgross,fl_data.fconv,fl_data.fbaseunit,fdisper,fdisvalueper,fpackingper,ffreightper,fbeforetaxper0,fbeforetaxper1,fbeforetaxper2,fbeforetaxper3,fbeforetaxper4,fbeforetaxper5,fbeforetaxper6,fbeforetaxper7,fbeforetaxper8,fbeforetaxper9,fbeforetaxper10,fbeforetaxper11,fbeforetaxper12,fbeforetaxper13,fbeforetaxper14,fbeforetaxper15,fbeforetaxper16,fbeforetaxper17,fbeforetaxper18,fbeforetaxper19,fbeforetaxper20,ftaxableval,fcgstper,fsgstper,figstper,fcessper,ftaxper1,ftaxper2,ftaxper3,ftaxper4,ftaxper5,ftaxper6,ftaxper7,ftaxper8,ftaxper9,ftaxper10,faftertaxper1,faftertaxper2,faftertaxper3,faftertaxper4,faftertaxper5,faftertaxper6,faftertaxper7,faftertaxper8,faftertaxper9,faftertaxper10,faftertaxper11,faftertaxper12,faftertaxper13,faftertaxper14,faftertaxper15,fnettotalper,fnettotalval,convert(varchar(max)," + table + ".fextra1) as fextra1,convert(varchar(max)," + table + ".fextra2) as fextra2,convert(varchar(max)," + table + ".fextra3) as fextra3,convert(varchar(max)," + table + ".fextra4) as fextra4,convert(varchar(max)," + table + ".fextra5) as fextra5,convert(varchar(max)," + table + ".fextra6) as fextra6,convert(varchar(max)," + table + ".fextra7) as fextra7,convert(varchar(max)," + table + ".fextra8) as fextra8,convert(varchar(max)," + table + ".fextra9) as fextra9,convert(varchar(max)," + table + ".fextra10) as fextra10,convert(varchar(max)," + table + ".fextra11) as fextra11,convert(varchar(max)," + table + ".fextra12) as fextra12,convert(varchar(max)," + table + ".fextra13) as fextra13,convert(varchar(max)," + table + ".fextra14) as fextra14,convert(varchar(max)," + table + ".fextra15) as fextra15,fl_data.flink,fl_data.flink1,fl_data.flink2,fl_data.flink3,fl_data.flink4,fl_data.flink5,fl_data.flink6,fl_data.flink7,fl_data.flink8,fl_data.flink9,fl_data.fmrp,fl_data.faddition3,fl_data.fserialnoid,fl_data.fdebitamount,fl_data.fcreditamount,fl_data.faddition4,fl_data.faddition5 From fl_data INNER JOIN fl_screendata ON fl_data.fbid = fl_screendata.fscreenid  INNER JOIN " + table + " ON fl_data.fbid = " + table + ".feid where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + ffinyid + ") and ffirstrowflag not in(2) and fsuspendflg not in(2)", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                int rcnt = dt.Rows.Count;

                int dgvcnt = dgv.Rows.Count - 1;


                Double tdsvalue = 0;
                for (int i = 0; i < rcnt; i++)
                {
                    
                    if (i >= dgvcnt)
                    {
                        var row = new DataGridViewRow();

                        dgv.Rows.Add(row);

                        
                    }


                    

                    for (int j = 0; j < dt.Columns.Count; j++)
                    {


                        string values = "";
                        string colname = "";
                        colname = dt.Columns[j].ColumnName.ToString();


                        

                        try
                        {
                            values = dt.Rows[i]["" + colname + ""].ToString();
                        }
                        catch
                        {
                            values = "";
                        }


                        if (i == 0)
                        {
                            if (colname == "fdate")
                            {
                                date.Text = values;
                            }
                            else if (colname == "fduedate")
                            {
                                duedate.Text = values;
                            }
                            else if (colname == "fsuspendflg")
                            {
                                if (values == "1")
                                {
                                    lblpending.Text = "Suspended";
                                    lblpending.ForeColor = Color.Orange;

                                }
                                else if (values == "3")
                                {
                                    lblpending.Text = "Import";
                                    lblpending.ForeColor = Color.Red;
                                }
                                else
                                {
                                    lblpending.Text = "Approved";
                                    lblpending.ForeColor = Color.Lime;

                                }

                            }
                        }

                        if (colname == "fbid")
                        {
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);

                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;

                            }

                            if (vhrflag == 1)
                            {
                                String deccount = "0";
                                if (decmalzerovalue != "")
                                {
                                    deccount = decmalzerovalue.Length.ToString();
                                }
                                else
                                {
                                    deccount = "0";
                                }

                                String payrec = GetBillAmtStr(int.Parse(values), drcr, deccount);

                                String tdspayrec_str = PrintRemoveTextboxSettings(payrec, "tds=", ";");

                                tdspayrec_str = tdspayrec_str.Replace(@";", string.Empty);

                                tdspayrec_str = tdspayrec_str.Replace(@"tds=", string.Empty);

                                string[] separatorss = { "," };

                                String[] tdsstr = tdspayrec_str.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                                int cntt = tdsstr.Count();
                                

                                
                                for (int l = 0; l < cntt; l++)
                                {
                                    tdsvalue = tdsvalue + Convert.ToDouble(tdsstr[l]);
                                }
                                
                                payrec = payrec + "tdsvalue=" + tdsvalue + ",;";

                                payrec = payrec + "accid=" + dt.Rows[i]["fcreditacc"].ToString() + ";";

                                dgv.Rows[i].Cells["faddition1"].Value = payrec;



                                dgv.Rows[i].Cells["faddition2"].Value = 0;
                            }


                            if (vhrflag == 2)
                            {
                                String deccount = "0";
                                if (decmalzerovalue != "")
                                {
                                    deccount = decmalzerovalue.Length.ToString();
                                }
                                else
                                {
                                    deccount = "0";
                                }

                                String dbtamt = "";
                                try
                                {
                                    dbtamt = dt.Rows[i]["fdebitamount"].ToString();
                                }
                                catch
                                {
                                    dbtamt = "0";
                                }

                                Double amt = 0;

                                amt = Double.Parse(dbtamt);

                                if (amt < 0)
                                {
                                    drcr = "dr";

                                    dgv.Rows[i].Cells["fdebitamount"].Value = LoadDecimalDGV((-1 * amt).ToString(), decmalzero);
                                }
                                else if (amt > 0)
                                {
                                    drcr = "cr";

                                    dgv.Rows[i].Cells["fcreditamount"].Value = LoadDecimalDGV(dbtamt, decmalzero);
                                }
                                String payrec = GetBillAmtStr(int.Parse(values), drcr, deccount);

                                if (payrec != "")
                                {
                                    payrec = payrec + "accid=" + dt.Rows[i]["fdebitacc"].ToString() + ";";
                                }

                                dgv.Rows[i].Cells["faddition1"].Value = payrec;

                            }
                            

                        }

                        else if (colname == "fprodid")
                        {
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                                prid = int.Parse(values);
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                                prid = 0;
                            }

                        }
                        
                        else if (colname == "ftax")
                        {
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                            }
                        }
                        else if (colname == "funit")
                        {
                            int unit = 0;
                            try
                            {
                                unit = int.Parse(values);
                            }
                            catch
                            {
                                unit = 0;
                            }
                            
                            LoadUnitmasterForDgvCmb(prid, dgv, i, unit);
                        }
                        else if (colname == "fdebitacc")
                        {

                            if (vhrflag == 1)
                            {
                                values = dt.Rows[i]["fcreditacc"].ToString();
                            }

                            if (vhrflag != 1)
                            {
                                try
                                {
                                    dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                                }
                                catch
                                {
                                    dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                                }
                            }

                            if (vhrflag != 2)
                            {

                                if (i == 0)
                                {
                                    int custacc = 0;
                                    try
                                    {
                                        custacc = int.Parse(values);
                                    }
                                    catch
                                    {
                                        custacc = 0;
                                    }

                                    customer.SelectedValue = custacc.ToString();
                                }
                            }
                        }
                        else if (colname == "fcreditacc")
                        {

                            if (vhrflag == 1)
                            {
                                values = dt.Rows[i]["fdebitacc"].ToString();
                            }

                            if (vhrflag != 1)
                            {
                                try
                                {
                                    dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                                }
                                catch
                                {
                                    dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                                }
                            }

                            if (vhrflag != 2)
                            {
                                if (i == 0)
                                {
                                    int accacc = 0;
                                    try
                                    {
                                        accacc = int.Parse(values);
                                    }
                                    catch
                                    {
                                        accacc = 0;
                                    }

                                    account.SelectedValue = accacc.ToString();
                                }
                            }
                        }

                        else if (colname == "fshipto")
                        {
                            if (i == 0)
                            {
                                int fshipto = 0;
                                try
                                {
                                    fshipto = int.Parse(values);
                                }
                                catch
                                {
                                    fshipto = 0;
                                }

                                try
                                {
                                    shipto.SelectedValue = fshipto.ToString();
                                }
                                catch { }

                                if (fshipto > 0)
                                {
                                    addshipto.Checked = true;
                                }
                                else
                                {
                                    addshipto.Checked = false;
                                }


                            }
                        }


                        else if (colname == "fstate")
                        {
                            if (i == 0)
                            {
                                int fstate = 0;
                                try
                                {
                                    fstate = int.Parse(values);
                                }
                                catch
                                {
                                    fstate = 0;
                                }

                                placeofsupply.SelectedValue = fstate.ToString();
                            }
                        }

                        else if (colname == "fcostcenter")
                        {
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                            }

                            if (i == 0)
                            {
                                int costctr = 0;
                                try
                                {
                                    costctr = Convert.ToInt32(dgv.Rows[i].Cells["" + colname + ""].Value.ToString());
                                }
                                catch
                                {
                                    costctr = 0;
                                }

                                costcenter.SelectedValue = costctr.ToString();
                            }
                        }
                        else if (colname == "fwarehouse")
                        {
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(values);
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                            }

                            if (i == 0)
                            {
                                int wrhouse = 0;
                                try
                                {
                                    wrhouse = Convert.ToInt32(dgv.Rows[i].Cells["" + colname + ""].Value.ToString());
                                }
                                catch
                                {
                                    wrhouse = 0;
                                }

                                warehouse.SelectedValue = wrhouse.ToString();
                            }
                        }

                        else if (colname == "fpaymentterms")
                        {
                           

                            if (i == 0)
                            {
                                if (vhrflag == 0)
                                {
                                    int fpaymentterms = 0;
                                    try
                                    {
                                        fpaymentterms = int.Parse(values);
                                    }
                                    catch
                                    {
                                        fpaymentterms = 0;
                                    }

                                    paymentterm.SelectedValue = fpaymentterms.ToString();
                                }
                                else
                                {
                                    int fpaymentterms = 0;
                                    try
                                    {
                                        fpaymentterms = int.Parse(values);
                                    }
                                    catch
                                    {
                                        fpaymentterms = 0;
                                    }

                                    paymentterm.SelectedIndex = fpaymentterms;
                                }
                            }
                        }
                        else if (colname == "fpricebookid")
                        {
                            if (i == 0)
                            {
                                int fpricebookid = 0;
                                try
                                {
                                    fpricebookid = int.Parse(values);
                                }
                                catch
                                {
                                    fpricebookid = 0;
                                }

                                pricebook.SelectedValue = fpricebookid.ToString();
                            }
                        }
                        else if (colname == "ffinupdate")
                        {
                            if (i == 0)
                            {
                                int ffinupdate = 0;
                                try
                                {
                                    ffinupdate = int.Parse(values);
                                }
                                catch
                                {
                                    ffinupdate = 0;
                                }

                                if (ffinupdate == 0)
                                {
                                    updfinance.Checked = false;
                                }
                                else
                                {
                                    updfinance.Checked = true;
                                }
                            }
                        }
                        else if (colname == "finvupdate")
                        {
                            if (i == 0)
                            {
                                int fupdatestock = 0;
                                try
                                {
                                    fupdatestock = int.Parse(values);
                                }
                                catch
                                {
                                    fupdatestock = 0;
                                }

                                if (fupdatestock == 0)
                                {
                                    updstock.Checked = false;
                                }
                                else
                                {
                                    updstock.Checked = true;
                                }
                            }
                        }

                        else if (colname == "fexchangrate")
                        {
                            if (i == 0)
                            {
                                

                                exchangerate.Text = values;
                            }
                        }

                        else if (colname == "fmakerecipt")
                        {
                            if (i == 0)
                            {
                                int fmakerecipt = 0;
                                try
                                {
                                    fmakerecipt = int.Parse(values);
                                }
                                catch
                                {
                                    fmakerecipt = 0;
                                }

                                if (fmakerecipt == 0)
                                {
                                    makerecept.Checked = false;
                                }
                                else
                                {
                                    makerecept.Checked = true;
                                }
                            }
                        }
                        else if (colname == "fqty")
                        {
                            values = LoadDecimalDGV(values, qtydecmalzero);
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = values;
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                            }

                            if (vhrflag == 0)
                            {
                                try
                                {
                                    dgv.Rows[i].Cells["faddition1"].Value = values;
                                }
                                catch
                                {
                                    dgv.Rows[i].Cells["faddition1"].Value = 0;
                                }
                            }
                        }

                        else if ((colname == "frate") || (colname == "fgross") || (colname == "fconv") || (colname == "fmrp"))
                        {
                            values = LoadDecimalDGV(values, decmalzero);
                            try
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = values;
                            }
                            catch
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = 0;
                            }
                        }
                        else if (colname == "fbaseunit")
                        {
                            int baseunit = 0;
                            try
                            {
                                baseunit = int.Parse(values);
                            }
                            catch
                            {
                                baseunit = 0;
                            }
                            if (baseunit == 0)
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = "";
                            }
                            else
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = baseunit;
                            }

                        }
                        else if (colname == "fserialnoid")
                        {
                            int serialnoid = 0;
                            try
                            {
                                serialnoid = int.Parse(values);
                            }
                            catch
                            {
                                serialnoid = 0;
                            }
                            if (serialnoid == 0)
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = "";
                            }
                            else
                            {
                                dgv.Rows[i].Cells["faddition2"].Value = GetSNOTValue(serialnoid);

                                dgv.Rows[i].Cells["" + colname + ""].Value = serialnoid;


                            }

                        }
                        else
                        {
                           

                            if (colname == "fdisper")
                            {
                                String valname = "fdisval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                
                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                if (vhrflag == 1)
                                {
                                    dgv.Rows[i].Cells["" + valname + ""].Value = LoadDecimalDGV(tdsvalue.ToString(), decmalzerovalue);

                                    String tdsper = "";

                                    Double valu = 0;
                                    try
                                    {
                                        valu = Convert.ToDouble(values);
                                    }
                                    catch
                                    {
                                        valu = 0;
                                    }

                                    tdsper = "tdsper=" + valu + ";";

                                    String faddition1 = "";

                                    try
                                    {
                                        faddition1 = dgv.Rows[i].Cells["faddition1"].Value.ToString();
                                    }
                                    catch
                                    {
                                        faddition1 = "";
                                    }

                                    dgv.Rows[i].Cells["faddition1"].Value = faddition1 + tdsper;
                                }

                                continue;
                            }



                            else if (colname == "fdisvalueper")
                            {
                                String valname = "fdisvalueval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);


                                if (vhrflag == 1)
                                {
                                    

                                    String debitper = "";

                                    Double valu = 0;
                                    try
                                    {
                                        valu = Convert.ToDouble(values);
                                    }
                                    catch
                                    {
                                        valu = 0;
                                    }

                                    debitper = "debitper=" + valu + ";";

                                    String faddition1 = "";

                                    try
                                    {
                                        faddition1 = dgv.Rows[i].Cells["faddition1"].Value.ToString();
                                    }
                                    catch
                                    {
                                        faddition1 = "";
                                    }

                                    dgv.Rows[i].Cells["faddition1"].Value = faddition1 + debitper;
                                }

                                continue;
                            }


                            else if (colname == "fpackingper")
                            {
                                String valname = "fpackingval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }



                            else if (colname == "ffreightper")
                            {
                                String valname = "ffrieightval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }

                            else if (colname == "ftaxableval")
                            {

                                ActivateDgvFormulaTypeForTaxableValAdd(accstring, cnt, dgv, i, decmalzerovalue, 1);

                                continue;
                            }

                            else if (colname == "fcgstper")
                            {
                                String valname = "fcgstval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }



                            else if (colname == "fsgstper")
                            {
                                String valname = "fsgstval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }



                            else if (colname == "figstper")
                            {
                                String valname = "figstval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }



                            else if (colname == "fcessper")
                            {
                                String valname = "fcessval";

                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                continue;
                            }


                            else if (colname == "fnettotalper")
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                continue;
                            }
                            else if (colname == "fnettotalval")
                            {
                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                continue;
                            }

                            else if ((colname == "faddition4") || (colname == "faddition5"))
                            {
                               
                                dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                continue;
                            }


                            else
                            {
                                String beforetaxper = SettingValueForFieldType("fbeforetaxper", colname);//dgvname"fbeforetaxper"

                                if (beforetaxper != "")
                                {
                                    String valname = "fbeforetaxper" + beforetaxper + "";

                                    dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                    ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                    continue;
                                }

                                String taxper = SettingValueForFieldType("ftaxper", colname);

                                if (taxper != "")
                                {
                                    String valname = "ftaxval" + taxper + "";

                                    dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                    ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                    continue;
                                }


                                String aftertaxper = SettingValueForFieldType("faftertaxper", colname);

                                if (aftertaxper != "")
                                {
                                    String valname = "faftertaxval" + aftertaxper + "";

                                    dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                    ActivateDgvForFormulaType(accstring, colname, cnt, dgv, valname, i, decmalzerovalue, 1);

                                    continue;
                                }


                                if (vhrflag == 1)
                                {
                                    String addition = SettingValueForFieldType("faddition", colname);
                                    if ((addition != "") && (addition != "1") && (addition!="2"))
                                    {
                                        dgv.Rows[i].Cells["" + colname + ""].Value = values;

                                    }
                                }


                                //extra

                                String extra = SettingValueForFieldType("fextra", colname);
                                if (extra != "")
                                {
                                    
                                    String Ftypes = "";
                                    Ftypes = Settingvalue(fieldtypes, colname + "=");
                                    String Fcolumnindex = "";
                                    Fcolumnindex = Settingvalue(fieldtypes, colname + "colindex=");

                                    if (Ftypes == "Text")
                                    {
                                        String chkval = "";
                                        try
                                        {
                                            chkval = values;
                                        }
                                        catch
                                        {
                                            chkval = "";
                                        }

                                        if (colname == "fextra1")//fextra1 is fdesc ==> description
                                        {

                                            if (vhrflag == 0)
                                            {
                                                dgv.Columns["fdesc"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                                                try
                                                {
                                                    dgv.Rows[i].Cells["fdesc"].Value = values;

                                                }
                                                catch
                                                {
                                                    dgv.Rows[i].Cells["fdesc"].Value = "";

                                                }
                                            }
                                            else
                                            {
                                                dgv.Rows[i].Cells["" + colname + ""].Value = chkval;
                                            }
                                        }
                                        else
                                        {

                                            dgv.Rows[i].Cells["" + colname + ""].Value = chkval;
                                        }
                                    }
                                    else if (Ftypes == "Decimal")
                                    {
                                        String chkval = "";
                                        try
                                        {
                                            chkval = values;
                                        }
                                        catch
                                        {
                                            chkval = "";
                                        }

                                        chkval = LoadDecimalDGV(chkval, decmalzerovalue);

                                        dgv.Rows[i].Cells["" + colname + ""].Value = chkval;
                                    }

                                    else if (Ftypes == "Number")
                                    {
                                        String chkval = "";
                                        try
                                        {
                                            chkval = values;
                                        }
                                        catch
                                        {
                                            chkval = "";
                                        }
                                        if ((chkval != "") && (chkval != "0"))
                                        {

                                            dgv.Rows[i].Cells["" + colname + ""].Value = chkval;
                                        }

                                        else
                                        {
                                            dgv.Rows[i].Cells["" + colname + ""].Value = "";
                                        }

                                    }
                                    else if (Ftypes == "Multiline Text")
                                    {
                                        String chkval = "";
                                        try
                                        {
                                            chkval = values;
                                        }
                                        catch
                                        {
                                            chkval = "";
                                        }

                                        dgv.Rows[i].Cells["" + colname + ""].Value = chkval;
                                    }
                                    else if ((Ftypes == "Date") || (Ftypes == "Masked Date"))
                                    {
                                        String dateschk = "";
                                        try
                                        {
                                            dateschk = values;
                                            try
                                            {
                                                dateschk = Convert.ToDateTime(dateschk).ToString("dd-MM-yyyy");
                                            }
                                            catch
                                            {
                                                dateschk = "";
                                            }

                                            if ((dateschk == "") || (dateschk == "01-01-1950") || (dateschk == "01/01/1950") || (dateschk == "01.01.1950") || (dateschk == "01-01-1900") || (dateschk == "01/01/1900") || (dateschk == "01.01.1900"))
                                            {
                                                dgv.Rows[i].Cells["" + colname + ""].Value = "";
                                            }

                                            else
                                            {

                                                try
                                                {
                                                    dateschk = dateschk.Substring(0, 10);

                                                    String day = dateschk.Substring(0, 2);
                                                    String mon = dateschk.Substring(3, 2);
                                                    String yr = dateschk.Substring(6, 4);

                                                    dateschk = "" + day + "/" + mon + "/" + yr + "";
                                                }
                                                catch
                                                {
                                                    dateschk = "";
                                                }
                                                try
                                                {
                                                    dgv.Rows[i].Cells["" + colname + ""].Value = dateschk;
                                                }
                                                catch
                                                {

                                                }

                                            }


                                        }
                                        catch
                                        {

                                        }
                                    }

                                    else if (Ftypes == "Combobox")
                                    {
                                        String chkval = "";
                                        try
                                        {
                                            chkval = values;
                                        }
                                        catch
                                        {
                                            chkval = "";
                                        }
                                        
                                        DataGridViewComboBoxColumn cmb = new DataGridViewComboBoxColumn();

                                        
                                        try
                                        {
                                            cmb = (dgv.Columns["" + colname + ""]) as DataGridViewComboBoxColumn;

                                            ListCustomComboboxVoucherDGV(cmb, int.Parse(Fcolumnindex), vindex.ToString());
                                        }
                                        catch
                                        {

                                        }
                                        
                                        
                                        try
                                        {
                                            dgv.Rows[i].Cells["" + colname + ""].Value = int.Parse(chkval);
                                        }
                                        catch
                                        {
                                            dgv.Rows[i].Cells["" + colname + ""].Value = "";
                                        }

                                    }

                                }

                                //extra completed

                                if (colname == "flink")
                                {
                                    try
                                    {
                                        dgv.Rows[i].Cells["" + colname + ""].Value = values;
                                    }
                                    catch
                                    {
                                        dgv.Rows[i].Cells["" + colname + ""].Value = "";
                                    }
                                }
                                else
                                {
                                    String flink = SettingValueForFieldType("flink", colname);

                                    if (flink != "")
                                    {
                                        try
                                        {
                                            dgv.Rows[i].Cells["" + colname + ""].Value = values;
                                        }
                                        catch
                                        {
                                            dgv.Rows[i].Cells["" + colname + ""].Value = "";
                                        }
                                    }
                                }
                                
                            }
                        }

                    }

                }



                con.Close();
                return true;
            }
            catch
            {
                return false;
            }

        }



        public bool insertcustomheader(int fcustomid, String table, String colname, String colvalue, String colupdatevalue)
        {
            String result = "";
            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand("IF EXISTS (SELECT fcustomid FROM " + table + " WHERE fcustomid  = " + fcustomid + ") Update " + table + " set " + colupdatevalue + " WHERE fcustomid  = " + fcustomid + " else insert into " + table + " (fcustomid," + colname + ") values (" + fcustomid + "," + colvalue + ")", con);

                cmd.ExecuteNonQuery();
                
                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public bool InsertScreenFooter(int id, String table, String colname, String values, String updatevalues)
        {
            try
            {

                con = connget.Getcompanyconnection();


                SqlCommand cmd = new SqlCommand("IF EXISTS (SELECT fscreenid FROM " + table + " WHERE fscreenid =" + id + ") update " + table + " set " + updatevalues + " WHERE fscreenid =" + id + " else insert into " + table + " (fscreenid," + colname + ") values (" + id + "," + values + ")", con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public bool InsertAccountPost(int id, String table, String colname, String values, String updateaccpost)
        {
            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand("IF EXISTS(SELECT fhid FROM " + table + " WHERE fhid=" + id + ") update " + table + " set " + updateaccpost + " WHERE fhid=" + id + " else insert into " + table + " (fhid," + colname + ") values (" + id + "," + values + ")", con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        public DataTable BankReports(int masid)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select faccno,fifsccode,fbkname,fbkbranch,fbkaddress,fname from fl_bankmaster where fmasterid=" + masid + "", con);

                da.Fill(dt);


                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public String PrintSettVisibility(String txtvalue, int flag, String boxtype)
        {
            String value = txtvalue;
            try
            {
                String visiblechk = PrintRemoveTextboxSettings(value, "<Visibility>", "</Visibility>");

                if (visiblechk != "")
                {
                    value = PrintRemoveSettings(value, "<Visibility>", "</Visibility>");
                }
                string visible = "";
                if (flag == 0)
                {
                    visible = @"<Visibility><Hidden>true</Hidden></Visibility>";
                }
                else
                {
                    visible = @"<Visibility><Hidden>false</Hidden></Visibility>";
                }

                value = printInsertBeforesettings(value, visible, boxtype);

                return value;

            }
            catch
            {
                return "";
            }
        }


        


        public bool InsertLoginDetails(int userid, String username, int roleid, String systemname, String status, String logmode, String companycode, String ipaddress)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertLogindetails]";
                cmd.Parameters.AddWithValue("@fuserid", userid);
                cmd.Parameters.AddWithValue("@fusername", username);
                cmd.Parameters.AddWithValue("@froleid", roleid);
                cmd.Parameters.AddWithValue("@fsystemname", systemname);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flogintime", currdt);
                cmd.Parameters.AddWithValue("@floginmode", logmode);
                cmd.Parameters.AddWithValue("@fcompanycode", companycode);
                cmd.Parameters.AddWithValue("@fipaddress", ipaddress);


                cmd.Parameters.Add("@frstatus", SqlDbType.Int);
                cmd.Parameters["@frstatus"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@frstatus"].Value;

                con.Close();

                return true;
            }

            catch (Exception E)
            {

                

                con.Close();

                return false;

            }

        }


        public bool DeleteLoginDetails(String query)
        {
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = query;

                SqlCommand cmd = new SqlCommand(sqlqry, con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public void TooltipButton(Button btn, String msg, ToolTip tp)
        {
            try
            {
                tp.IsBalloon = true;
                tp.ShowAlways = true;
                tp.SetToolTip(btn, msg);
            }
            catch
            {

            }
        }



        public int LoadModuleFunctions()
        {
            int modulechk = 0;
            try
            {
                ILicensedetails ilcen = new LicensedetailsClass();

                DataTable dt = new DataTable();

                dt = ilcen.FindLicenseDetails();

                String modules = "";

                try
                {
                    modules = dt.Rows[0]["fmodules"].ToString();
                }
                catch
                {
                    modules = "";
                }

                String subscription = "";

                try
                {
                    subscription = dt.Rows[0]["fsubscriptiondt"].ToString();
                }
                catch
                {
                    subscription = "";
                }

                String keyText = ilcen.EncDecKeys();

                if (modules != "")
                {
                    modules = ilcen.Decryption(keyText, modules);
                }

                if (subscription != "")
                {
                    subscription = ilcen.Decryption(keyText, subscription);
                }

                if (subscription == "")
                {
                    modulechk = 3;
                }
                else
                {
                    modulechk = 0;
                    try
                    {
                        modulechk = int.Parse(modules);
                    }
                    catch
                    {
                        modulechk = 0;
                    }
                }

                

                return modulechk;
            }
            catch
            {
                return 0;
            }

        }




        public int GetMenuPosition(int vindex)
        {

            int result = 0;

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fmenupostion from fl_vouchertypes where fvouchertype=" + vindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = reader.GetInt32(0);

                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }



        public int GetVoucherTypeUsingName(String name, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT fvouchertype from " + table + " where fvoucherabr='" + name + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }


        public int GetTransactionsAllTable(String colname, String table, int id)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT COUNT(*) from " + table + " where " + colname + "='" + id + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }




        public String GetSavedNormalMaster(String name, String table)
        {
            String result = "";
            int mid = 0;
            int AccType = 0;

            try
            {
                con = connget.Getcompanyconnection();



                SqlCommand command = new SqlCommand("select Id  from " + table + " where Name='" + name + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        mid = reader.GetInt32(0);

                        result = result + "fmid=" + mid + ",";

                        con.Close();


                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }



        }


        public int GetCurrencyIdMaster(String name, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT currid from " + table + " where currName='" + name + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }






        public String GetVoucherName(int vindex, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT fTitle from " + table + " where fvoucherindex=" + vindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }




        public bool LoadProductMasterSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("ProductSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_productmaster order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public DataTable LoadChainGroupForReport(String mid, String view, String table, String storedprocedure)
        {
            DataTable dt2 = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);


                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }

                   

                    SqlDataAdapter da = new SqlDataAdapter("select fmasterid as fMasterId," + srrchfld + " from " + table + " where fmasterid=" + mid + "", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    con.Close();

                    return dt;
                }
                else
                {
                    

                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    

                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])Select SUBSTRING(( SELECT ',' + convert(varchar,[fMasterId]) AS 'data()' FROM cte  where [fIsGrp]=0 and [fMasterId]>0 FOR XML PATH('')),2,9999) as fMasterId", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    con.Close();

                    return dt;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return dt2;

            }


        }




        public DataTable LoadStockLedger(String qry)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.Fill(dt);

                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }



        public String LoadDecimalDGVForStockReport(String amt, String outputzero)
        {
            String amount = "";
            try
            {
                String val = "";
                Double vall = 0;

                val = String.Format(new CultureInfo("en-IN", false), "{0:#,0." + outputzero + "}", Convert.ToDouble(amt));

                try
                {


                    vall = Double.Parse(val);

                    if (vall != 0)
                    {
                        amount = val;
                        return amount;
                    }

                    else
                    {
                        amount = val;
                        
                        return amount;
                    }



                }
                catch (Exception E)
                {
                    vall = 0;
                    amount = "";
                    return amount;
                }

            }


            catch (Exception E)
            {
                amount = "";
                return amount;

            }
        }


        public bool DeleteRateMaster(int mid, String ratemastertable, String unitconvtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();


                sqlqry = "delete from " + ratemastertable + " where fprodid=" + mid + " delete from " + unitconvtable + " where fproductid=" + mid + "";


                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                

                return false;

            }
        }



        public bool DeleteRateMasterGroup(String mid, String ratemastertable, String unitconvtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();


                sqlqry = "delete from " + ratemastertable + " where fprodid in(" + mid + ") delete from " + unitconvtable + " where fproductid in(" + mid + ")";


                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                

                return false;

            }
        }




        public String GetPreviousDateFromFinYear(int yid)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fstdate from fl_finacialyear where fmasterid=" + yid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        DateTime result = reader.GetDateTime(0);

                        con.Close();

                        String datev = result.AddDays(-1).ToString("yyyy-MM-dd");

                        String day = "";
                        String month = "";
                        String year = "";

                        year = datev.Substring(0, 4);
                        month = datev.Substring(5, 2);
                        day = datev.Substring(8, 2);

                        datev = "" + day + "/" + month + "/" + year + "";

                        return datev;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }



        


        public int GetProductValuationMethodId(int fprodid)
        {



            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select (select fmasterid from fl_productvaluationmethod where fmasterid=fValuationMethod) as Id from fl_productmaster where fmasterid=" + fprodid + "";

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();



                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }




        public Double GetVoucherStockValue(int fprodid, String voucherno, int finid, int vindex, String date,int warehouse)
        {



            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select sum(fpostqty) from fl_data where (fvchindex<>" + vindex + " or fvoucherno<>'" + voucherno + "' or ffinid<>" + finid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and fpostqty<0 and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' and fprodid in(" + fprodid + ")";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = reader.GetDouble(0);

                        con.Close();



                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }




        public int GetandInsertTransactionFIFOStockValue(int fprodid, String date, int warehouse, String dateorder, String voucherno, int vindex, int finyid, int bid)
        {
            

            DataTable dt = new DataTable();

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                String dbs = "";

                dbs = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

                dbs = SettingValueforsemi(dbs, "Initial Catalog=");

                

                query = @"Declare  @fl_tmpStock TABLE (id int identity primary key,fvoucherno varchar(max),fvchindex int,fdate date,bid int,fprodid int,fwarehouse int,ffinid int,qtyrec float,qtyrecbalance float,rowN_out int);with RCTE as (select fdate,Max(fvoucherno) as fvoucherno,Max(fvchindex) as fvchindex ,Sum(fpostqty) as qtyrec,(Sum(fstockvalue)/Sum(fpostqty)) as qtyrecvalue,fprodid,fwarehouse,ffinid,Max(fbid) as fbid,1 as lvl from fl_data where fprodid in(" + fprodid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' and fpostqty>0 and fstockvalue<>0 group by fdate,fprodid,fwarehouse,ffinid )insert into @fl_tmpStock (fvoucherno, fvchindex, fdate, bid,fprodid,fwarehouse,ffinid,qtyrec,qtyrecbalance)select fvoucherno, fvchindex, fdate, fbid,  fprodid,fwarehouse,ffinid,qtyrec,qtyrecvalue from RCTE where qtyrec>0 order by fdate,fvchindex,LEFT(RCTE.fvoucherno ,CASE PATINDEX('%[0-9]%',RCTE.fvoucherno) WHEN 0 THEN LEN(RCTE.fvoucherno) ELSE PATINDEX('%[0-9]%',RCTE.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(RCTE.fvoucherno, CASE PATINDEX('%[0-9]%',RCTE.fvoucherno) WHEN 0 THEN LEN(RCTE.fvoucherno) ELSE PATINDEX('%[0-9]%',RCTE.fvoucherno) END,LEN(RCTE.fvoucherno)),50) option (maxrecursion 0);DECLARE @IdOut INT = 1;DECLARE @RowsOut INT = 0;DECLARE @fvoucherno VARCHAR(max);DECLARE @fvchindex INT=0;DECLARE @qtyissue float;DECLARE @date DATE;DECLARE @bid INT;DECLARE @StockOut TABLE (id int identity primary key, fdate date,fvoucherno varchar(max),fvchindex int,fqtyissue float,fprodid int,fwarehouse int,ffinid int,bid int,frate float,ffqtyissue float);insert into @StockOut (fdate, fvoucherno, fvchindex,fqtyissue,fprodid,fwarehouse,ffinid,bid,frate,ffqtyissue)select fdate,fvoucherno,fvchindex ,fpostqty as fqtyissue,fprodid,fwarehouse,ffinid,fbid,0,fpostqty as ffqtyissue from fl_data where fprodid in(" + fprodid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' and fpostqty<0 order by fdate ,fvchindex,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50);Declare @runningqty float=0;Declare @runningpurqty float=0;Declare @runningpurid int=0;Declare @runningflg int=0;Declare @runningpurate float=0; Declare @frate float=0;SELECT @RowsOut = COUNT(*) FROM @StockOut;WHILE @IdOut <= @RowsOut    BEGIN  set @runningqty=0;set @runningpurqty =0;set @runningpurid =0;set @runningflg =0;set @runningpurate =0; set @frate =0; SELECT @fvoucherno = fvoucherno, @qtyissue = fqtyissue, @date = fdate, @bid = bid,@frate=frate FROM @StockOut WHERE id = @IdOut;;  select Top 1 @runningpurqty=Coalesce(qtyrec,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0  and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc select Top 1 @runningpurate=Coalesce(qtyrecbalance,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0 and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc   select Top 1 @runningpurid=Coalesce(id,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0 and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc  select Top 1 @runningqty=Coalesce(Abs(fqtyissue),0) from @StockOut where fdate <= @date and fqtyissue<>0 and fqtyissue<0 if(@runningpurqty>@runningqty)Begin Update @fl_tmpStock set qtyrec=(@runningpurqty-@runningqty) where id=@runningpurid  UPDATE @StockOut SET fqtyissue =0 WHERE bid=@bid  UPDATE @StockOut SET frate = (Abs(@qtyissue)*@runningpurate)+@frate WHERE bid=@bid  SET @IdOut = @IdOut + 1; end  else begin if(@runningpurqty=0) begin SET @IdOut = @IdOut + 1; end else  if(@runningpurqty not in(0) and @qtyissue not in(0))  begin set @IdOut = @IdOut;UPDATE @StockOut SET fqtyissue =-1*(Abs(@qtyissue)-@runningpurqty) WHERE bid=@bid  UPDATE @StockOut SET frate = ((@runningpurqty*@runningpurate)+@frate) WHERE bid=@bid Update @fl_tmpStock set qtyrec=(@runningpurqty+@qtyissue) where id=@runningpurid   Declare @runningqtydate date; set @runningpurqty=(select qtyrec from @fl_tmpStock where id=@runningpurid) if(@runningpurqty<=0)begin set @runningqtydate=(select fdate from @fl_tmpStock where id=@runningpurid+1)if(@runningqtydate>@date) begin update @StockOut set fqtyissue=0 where id=@IdOut; set @IdOut = @IdOut+1 ;  end end   end else set @IdOut = @IdOut+1 end;END; update d set d.fstockvalue=so.frate,d.favgrate=so.frate/ABS(ffqtyissue) from fl_data d inner join @StockOut so on d.fbid=so.bid where d.fbid=" + bid + "";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }



        public bool GetStockValueForSalesReturn(int fprodid, String date, int warehouse, String voucherno, int vindex, int finyid, Double postqtys, int bid, String nobid)
        {
            String query = "";

            
                nobid = "";
           

                query = @"DECLARE @StockOut TABLE (id int identity primary key,fdate date,fvoucherno varchar(max),fvchindex int,ffinid int,Avg_rate float,qtyrecd float,qtyrecdvalue float,qtyissd float,qtyissdvalue float,valmethod int,qtybalance float,qtybalanceval float,bid int); Declare @Avgrate float=0; Declare @vid int; Declare @qtyrecd float;Declare @qtyrecdvalue float;Declare @qtyissd float; Declare @qtyissdvalue float;Declare @qtybalance float;Declare @qtybalanceval float;Declare @id int;    Declare @fl_tmptable2 table(id int primary key identity (1,1),fbid int,balance float,balvalue float,fprodid int,fwarehouse int,fvoucherno varchar(100),fvindex int,fdate date,ffinid int,row bigint,qtyrec float,qtyrecvalue float,qtyissue float,qtyissuevalue float,Valuation_Method int);       with leger as( select fdate,fvoucherno,fvchindex ,ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by fdate,fprodid asc,fvchindex asc,fwarehouse asc,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50)) as row,(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue,fprodid,fwarehouse,ffinid,(select fmasterid from fl_productvaluationmethod where fmasterid=(select fvaluationmethod from fl_productmaster where fmasterid=fl_data.fprodid))  as Valuation_Method,fl_data.fbid as fbid from fl_data where fprodid in(" + fprodid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' " + nobid + " ), cte as (SELECT SUM(l2.qtyrec+l2.qtyissue) AS balance,l1.fbid FROM leger l1 JOIN leger l2 ON l2.row <= l1.row AND l2.fwarehouse = l1.fwarehouse And l2.fprodid=l1.fprodid GROUP BY l1.fprodid,l1.fwarehouse,l1.fbid ),cte2 as (select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.row,l1.ffinid,l1.qtyrec,l1.qtyrecvalue,l1.qtyissue,l1.qtyissuevalue,c.balance,0 as balvalue,l1.fbid,l1.fprodid,l1.fwarehouse,l1.Valuation_Method from leger l1 inner join cte c on c.fbid=l1.fbid)  insert into @fl_tmptable2(fbid,balance,balvalue,fprodid,fwarehouse,fvoucherno,fvindex,fdate,ffinid,row,qtyrec,qtyrecvalue,qtyissue,qtyissuevalue,Valuation_Method) select cte2.fbid,cte2.balance,0,cte2.fprodid,cte2.fwarehouse,cte2.fvoucherno,cte2.fvchindex,cte2.fdate,cte2.ffinid,cte2.row,cte2.qtyrec,cte2.qtyrecvalue,cte2.qtyissue,cte2.qtyissuevalue,cte2.Valuation_Method from cte2 order by fprodid asc,fwarehouse asc,row;Declare @idd int=0;set @idd=(select id from @fl_tmptable2 where fbid in(" + bid + "));Delete from @fl_tmptable2 where id>@idd ;Declare @rowsout int=0;Declare @idout int=1;Declare @row bigint=0;Declare @prodid int=0;Declare @warehouse int=0;Declare @balance float=0;Declare @balvalue float=0;select @rowsout=COUNT(*) from @fl_tmptable2; While @idout<=@rowsout begin set @prodid=(select fprodid from @fl_tmptable2 where id in(@idout));set @warehouse=(select fwarehouse from @fl_tmptable2 where id in(@idout));set @row=(select row from @fl_tmptable2 where id in(@idout));set @balance=(select balance from @fl_tmptable2 where id in(@idout));if(@balance>0)begin if(@row=1)begin set @balvalue=(select (qtyrecvalue-qtyissuevalue) from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end else begin set @balvalue=((select isnull(balvalue,0) from @fl_tmptable2 where row in(@row-1) and fprodid in(@prodid) and fwarehouse in(@warehouse)) + (select qtyrecvalue-qtyissuevalue from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse)));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end end set @idout=@idout+1;end;  with cte2 as(select tmp.fdate as fdate,tmp.fvindex as fvindex,tmp.fvoucherno as voucherno,tmp.qtyrec as qtyrec,tmp.qtyrecvalue as qtyrecvalue,tmp.qtyissue as qtyissue,tmp.qtyissuevalue as qtyissuevalue,tmp.balance as balance ,tmp.balvalue as balvalue,tmp.fprodid,tmp.fwarehouse,tmp.row,tmp.ffinid,tmp.Valuation_Method,case when (tmp.Valuation_Method=1) then case when  tmp.qtyrec>0 and tmp.balance<=0 then tmp.qtyrecvalue/tmp.qtyrec when tmp.qtyrec>0 and tmp.balance>0 then coalesce(tmp.balvalue/Nullif(tmp.balance,0),0) when tmp.qtyissue<0 then coalesce(tmp.qtyissuevalue/Nullif(tmp.qtyissue,0),0) else 0 end when  (tmp.Valuation_Method=2 OR tmp.Valuation_Method=3 OR  tmp.Valuation_Method=4) then (case when qtyissue<0 then qtyissuevalue/qtyissue else (select coalesce(SUM(qtyissuevalue/Nullif(qtyissue,0)),0) from @fl_tmptable2 tmp2 where tmp2.fprodid IN(tmp.fprodid) and tmp2.fwarehouse IN(tmp.fwarehouse) and tmp2.row IN(tmp.row-1)) end) end as Avg_rate,tmp.fbid from @fl_tmptable2 tmp )  insert into @StockOut(fdate,fvoucherno,fvchindex,ffinid,Avg_rate,qtyrecd,qtyrecdvalue,qtyissd,qtyissdvalue,valmethod,qtybalance,qtybalanceval,bid)  select cte2.fdate,cte2.voucherno as voucherno,cte2.fvindex,cte2.ffinid, cte2.Avg_rate as Avg_rate,cte2.qtyrec,cte2.qtyrecvalue,cte2.qtyissue,cte2.qtyissuevalue,cte2.Valuation_Method,cte2.balance,cte2.balvalue,cte2.fbid from cte2 order by fprodid asc,row   ;if exists(select id from @StockOut where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + finyid + ") and bid in(" + bid + ")) Begin set @id=(select (id)-1 from @StockOut where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + finyid + ") and bid in(" + bid + "))  Set @Avgrate=(select Avg_rate from @StockOut where id in(@id)) set @vid=(select valmethod from @StockOut where id in(@id))  set @qtyrecd=(select qtyrecd from @StockOut where id in(@id))  set @qtyrecdvalue=(select qtyrecdvalue from @StockOut where id in(@id))  set @qtyissd=(select qtyissd from @StockOut where id in(@id))  set @qtyissdvalue=(select qtyissdvalue from @StockOut where id in(@id))  set @qtybalance=(select qtybalance from @StockOut where id in(@id))  set @qtybalanceval=(select qtybalanceval from @StockOut where id in(@id)) if(@vid=1)Begin update fl_data set fstockvalue=(Abs(@Avgrate))*" + postqtys + ",favgrate=(Abs(@Avgrate)) where fbid in(" + bid + ") end if(@vid=2 or @vid=4) Begin if(@Avgrate<0)Begin update fl_data set fstockvalue=(-1*@Avgrate)*" + postqtys + ",favgrate=(-1*@Avgrate) where fbid in(" + bid + ") end else Begin if(@qtyrecd<>0) Begin update fl_data set fstockvalue=(@qtyrecdvalue/@qtyrecd)*" + postqtys + ",favgrate=(@qtyrecdvalue/@qtyrecd) where fbid in(" + bid + ") end else Begin update fl_data set fstockvalue=(@qtyissdvalue/@qtyissd)*" + postqtys + ",favgrate=(@qtyissdvalue/@qtyissd) where fbid in(" + bid + ") end end end  if(@vid=3)Begin if(@Avgrate<0)Begin update fl_data set fstockvalue=(-1*@Avgrate)*" + postqtys + ",favgrate=(-1*@Avgrate) where fbid in(" + bid + ") end else Begin if(@qtyrecd<>0) Begin update fl_data set fstockvalue=(@qtyrecdvalue/@qtyrecd)*" + postqtys + ",favgrate=(@qtyrecdvalue/@qtyrecd)  where fbid in(" + bid + ") end else Begin update fl_data set fstockvalue=(@qtyissdvalue/@qtyissd)*" + postqtys + ",favgrate=(@qtyissdvalue/@qtyissd)  where fbid in(" + bid + ") end end end end ";


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public String GetVoucherBid(String voucherno, int vindex, int finyid)
        {


            

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";


                query = @"Select SUBSTRING(( SELECT ',' + convert(varchar,[fbid]) AS 'data()' FROM fl_data  where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + finyid + ") FOR XML PATH('')),2,9999) as fbid;";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }




        public int GetandInsertTransactionLIFOStockValue(int fprodid, String date, int warehouse, String dateorder, String voucherno, int vindex, int finyid, int bid, String nobid)
        {


            DataTable dt = new DataTable();

            
                nobid = "";
            

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                String dbs = "";

                dbs = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

                dbs = SettingValueforsemi(dbs, "Initial Catalog=");

                

                query = @"Declare  @fl_tmpStock TABLE (id int identity primary key,fvoucherno varchar(max),fvchindex int,fdate date,bid int,fprodid int,fwarehouse int,ffinid int,qtyrec float,qtyrecbalance float,rowN_out int);with RCTE as (select fdate,Max(fvoucherno) as fvoucherno,Max(fvchindex) as fvchindex ,Sum(fpostqty) as qtyrec,(Sum(fstockvalue)/Sum(fpostqty)) as qtyrecvalue,fprodid,fwarehouse,ffinid,Max(fbid) as fbid,1 as lvl from fl_data where fprodid in(" + fprodid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' and fpostqty>0 and fstockvalue<>0 group by fdate,fprodid,fwarehouse,ffinid )insert into @fl_tmpStock (fvoucherno, fvchindex, fdate, bid,fprodid,fwarehouse,ffinid,qtyrec,qtyrecbalance)select fvoucherno, fvchindex, fdate, fbid,  fprodid,fwarehouse,ffinid,qtyrec,qtyrecvalue from RCTE where qtyrec>0 order by fdate,fvchindex,LEFT(RCTE.fvoucherno ,CASE PATINDEX('%[0-9]%',RCTE.fvoucherno) WHEN 0 THEN LEN(RCTE.fvoucherno) ELSE PATINDEX('%[0-9]%',RCTE.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(RCTE.fvoucherno, CASE PATINDEX('%[0-9]%',RCTE.fvoucherno) WHEN 0 THEN LEN(RCTE.fvoucherno) ELSE PATINDEX('%[0-9]%',RCTE.fvoucherno) END,LEN(RCTE.fvoucherno)),50) option (maxrecursion 0);DECLARE @IdOut INT = 1;DECLARE @RowsOut INT = 0;DECLARE @fvoucherno VARCHAR(max);DECLARE @fvchindex INT=0;DECLARE @qtyissue float;DECLARE @date DATE;DECLARE @bid INT;DECLARE @StockOut TABLE (id int identity primary key, fdate date,fvoucherno varchar(max),fvchindex int,fqtyissue float,fprodid int,fwarehouse int,ffinid int,bid int,frate float,ffqtyissue float);insert into @StockOut (fdate, fvoucherno, fvchindex,fqtyissue,fprodid,fwarehouse,ffinid,bid,frate,ffqtyissue)select fdate,fvoucherno,fvchindex ,fpostqty as fqtyissue,fprodid,fwarehouse,ffinid,fbid,0,fpostqty as ffqtyissue from fl_data where fprodid in(" + fprodid + ") and fwarehouse in(" + warehouse + ") and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + date + "' and fpostqty<0 order by fdate ,fvchindex,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50);Declare @runningqty float=0;Declare @runningpurqty float=0;Declare @runningpurid int=0;Declare @runningflg int=0;Declare @runningpurate float=0; Declare @frate float=0;SELECT @RowsOut = COUNT(*) FROM @StockOut;WHILE @IdOut <= @RowsOut    BEGIN  set @runningqty=0;set @runningpurqty =0;set @runningpurid =0;set @runningflg =0;set @runningpurate =0; set @frate =0; SELECT @fvoucherno = fvoucherno, @qtyissue = fqtyissue, @date = fdate, @bid = bid,@frate=frate FROM @StockOut WHERE id = @IdOut;;  select Top 1 @runningpurqty=Coalesce(qtyrec,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0  and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc select Top 1 @runningpurate=Coalesce(qtyrecbalance,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0 and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc   select Top 1 @runningpurid=Coalesce(id,0) from @fl_tmpStock where fdate <= @date and qtyrec<>0 and qtyrec>0 order by fdate " + dateorder + ",fvchindex asc  select Top 1 @runningqty=Coalesce(Abs(fqtyissue),0) from @StockOut where fdate <= @date and fqtyissue<>0 and fqtyissue<0 if(@runningpurqty>=@runningqty)Begin Update @fl_tmpStock set qtyrec=(@runningpurqty-@runningqty) where id=@runningpurid  UPDATE @StockOut SET fqtyissue =0 WHERE bid=@bid  UPDATE @StockOut SET frate = (Abs(@qtyissue)*@runningpurate)+@frate WHERE bid=@bid  SET @IdOut = @IdOut + 1; end  else begin if(@runningpurqty=0) begin SET @IdOut = @IdOut + 1; end else  if(@runningpurqty not in(0) and @qtyissue not in(0))  begin set @IdOut = @IdOut;UPDATE @StockOut SET fqtyissue =-1*(Abs(@qtyissue)-@runningpurqty) WHERE bid=@bid  UPDATE @StockOut SET frate = ((@runningpurqty*@runningpurate)+@frate) WHERE bid=@bid Update @fl_tmpStock set qtyrec=(@runningpurqty+@qtyissue) where id=@runningpurid   Declare @runningqtydate date; set @runningpurqty=(select qtyrec from @fl_tmpStock where id=@runningpurid) if(@runningpurqty<=0)begin set @runningqtydate=(select fdate from @fl_tmpStock where id=@runningpurid+1)if(@runningqtydate>@date) begin update @StockOut set fqtyissue=0 where id=@IdOut; set @IdOut = @IdOut+1 ;  end end end else set @IdOut = @IdOut+1 end;END; update d set d.fstockvalue=so.frate,d.favgrate=so.frate/ABS(ffqtyissue) from fl_data d inner join @StockOut so on d.fbid=so.bid where d.fbid=" + bid + "";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }




        public bool GetStockValueAndInsertRateGross(int bid, Double Postqty)
        {
            String query = "";



            query = @"DECLARE @stockvalue float; set @stockvalue=(select fstockvalue from fl_data where fbid in(" + bid + ")); update fl_data set frate=@stockvalue/" + Postqty + ",fgross=@stockvalue where fbid in(" + bid + ") ";

            
            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        public bool GetCurrencyImage(Button btn, int mid)
        {

            String sqlqry = "";


            //get user photo from table
            try
            {
                con = connget.Getcompanyconnection();



                sqlqry = "select currImage from fl_currency where currid=" + mid + "";



                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        byte[] pho = (byte[])(reader[0]);

                        if (pho != null) //image.Image = null;
                        {


                            Image Photos = ConvertByteToImage(pho);

                            Image resize = new Bitmap(Photos, new Size((16), (16))); 
                            btn.BackgroundImage = resize;
                            btn.BackgroundImageLayout = ImageLayout.Center;


                        }
                        else
                        {
                            btn.BackgroundImage = null;
                        }

                    }
                }




                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool DeleteUnsavedVoucher(int hid, String voucherno, int vindex, int ffinid, String customtable, String extratable)
        {
            String query = "";



            query = @"Declare @status int=0 delete from fl_header where hid in(" + hid + ")  delete from fl_headerpost where fhid in(" + hid + ")  delete from fl_screenfooter where fscreenid in(" + hid + ") delete from " + customtable + " where fcustomid in(" + hid + ") delete from fl_attachheader where fattid in(" + hid + ")  Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vindex + ") and fl_data.ffinid in(" + ffinid + ")  Delete " + extratable + " from " + extratable + " INNER JOIN fl_data ON fl_data.fbid = " + extratable + ".feid where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vindex + ") and fl_data.ffinid in(" + ffinid + ")  Delete fl_billadjust from fl_billadjust inner join fl_data on fl_data.fbid=fl_billadjust.fRefId where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vindex + ") and fl_data.ffinid in(" + ffinid + ")  DECLARE @StockOutt TABLE (id int identity primary key,fdate date,fprodid int,fwarehouse int); Insert into @StockOutt(fdate,fprodid,fwarehouse)Select fdate,fprodid,fwarehouse from fl_data where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + ffinid + ") and fl_data.fprodid not in(0) and fl_data.fsuspendflg in(0) and fl_data.finvupdate in(1) group by fprodid,fdate,fwarehouse ;delete from fl_data where fl_data.fvoucherno in('" + voucherno + "') and fl_data.fvchindex in(" + vindex + ") and fl_data.ffinid in(" + ffinid + "); Declare @Rowout int=0; Declare @idout int=1; Declare @fdate date; Declare @fprodid int; Declare @fwarehouse int; Select @Rowout=COUNT(*) from @StockOutt; While @idout<=@Rowout Begin Select @fprodid=fprodid,@fdate=fdate,@fwarehouse=fwarehouse from @StockOutt where id=@idout;Declare @fval float=0;Declare @fqtyr float=0;Declare @fqtys float=0;set @fqtys=(select isnull(Abs(SUM(fpostqty)),0) from fl_data where fprodid in(@fprodid) and fpostqty<0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg not in(1) and fwarehouse in(@fwarehouse))  set @fqtyr=(select isnull(SUM(fpostqty),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg not in(1) and fwarehouse in(@fwarehouse)) set @fval=(select isnull(SUM(fstockvalue),0) from fl_data where fprodid in(@fprodid) and fpostqty>0 and fdate in(@fdate) and finvupdate in(1) and fsuspendflg not in(1) and fwarehouse in(@fwarehouse)) set @fqtys=(-@fqtys) if exists(select * from fl_stock where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse))Begin update fl_stock set fqtys=@fqtys,fqtyr=@fqtyr,fval=@fval,fwarehouse=@fwarehouse where fprodid in(@fprodid) and fDate in(@fdate) and fwarehouse in(@fwarehouse) End Set @idout=@idout+1; End    set @status=1 Select @status";


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        public int CheckingVnoInTable(String voucherno, int vindex, int finyid, String extratable)
        {




            try
            {
                con = connget.Getcompanyconnection();

                String query = "";


                query = @"SELECT top 1 fl_header.hid FROM fl_data INNER JOIN fl_header ON fl_data.fhid = fl_header.hid INNER JOIN fl_screendata ON fl_data.fbid = fl_screendata.fscreenid INNER JOIN fl_screenfooter ON fl_header.hid = fl_screenfooter.fscreenid INNER JOIN " + extratable + " ON fl_data.fbid = " + extratable + ".feid where fl_data.fvchindex in(" + vindex + ") and fl_data.fvoucherno in('" + voucherno + "') and fl_data.ffinid in(" + finyid + ")";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }



        public bool UpdateSUSpendflag(String bid, String voucherno, int vindex, int ffinid, int suspendflg)
        {
            String query = "";



            query = @"update fl_data set fsuspendflg=" + suspendflg + " where fvoucherno in(" + voucherno + ") and fvchindex in(" + vindex + ") and ffinid in(" + ffinid + ") and fbid in(" + bid + ")";


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        



        public int GetCurrencyId(String Table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select Top 1 currid from " + Table + " where currid<>0 order by currid", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }







        public DataTable GetUnitProduct(String view, String cont, int prodid, int unit, String grpqry)
        {
            DataTable dt = new DataTable();

            String query = @"select " + cont + " from " + view + " where ProductId in(" + prodid + ") and Unit in(" + unit + ") " + grpqry + "";

            try
            {
                

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);

                con.Close();

                return dt;


            }

            catch (Exception E)
            {
                con.Close();

                return dt;
            }

        }





        public Double GetUnitConvRateTI(String table, String cont ,int prodid,String whcont)
        {
            DataTable dt = new DataTable();

            String query = @"select " + cont + " from " + table + " where fproductid in(" + prodid + ") " + whcont + "";

            try
            {


                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = reader.GetDouble(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }


        
        public int Loadpaymentterms(String mid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fPayTerms from fl_customermaster where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }




        public bool UpdateSupplyLink(int bid, String link)
        {
            String query = "";



            query = @"update fl_data set flink" + link + "=(select isnull(MAX(flink" + link + "),0)+1 from fl_data) where fbid=" + bid + "";

            

            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public int LoadLinkEnable(String mid, String value)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + value + " from fl_supplychainsetting where fcol1=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }



        




        public int Checkisprint(int hid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select isprint from fl_header where hid=" + hid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }

        }


        public DataTable CheckDocumentLinkEdit(int vindex, int finid, String vno, String link)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("Declare @link Table(linkid int);insert into @link (linkid)select flink" + link + " from fl_data where fvchindex=" + vindex + " and fvoucherno=" + vno + " and ffinid=" + finid + " select flink" + link + " from fl_data where flink" + link + " in(select linkid from @link where linkid<>0) and fvchindex<>" + vindex + "", con);


                da.Fill(dt);

                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public String LinkName(String link)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select (select fvoucherabr from fl_vouchertypes where fvouchertype= fvchindex)+'-'+Max(fvoucherno) from fl_data  where " + link + " group by fvchindex", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }

        }


        public String LoadLinkVal(String mid, String value)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + value + " from fl_supplychainsetting where fcol1=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }


        public Double LoadToleranceLink(String mid, String value)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + value + " from fl_supplychainsetting where fcol1=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = reader.GetDouble(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }




       




        public String GetBillAmtStr(int frefid, String drcr, String decmalzero)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("declare  @frefid int=" + frefid + " select 'refvvalue='+isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=1 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs(cast(fl_billadjust.fAmount as decimal(38," + decmalzero + ")))) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=1 FOR XML PATH('')),2,9999))+',' else ',' end )+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=2 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs(cast(fl_billadjust.fAmount as decimal(38," + decmalzero + ")))) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=2 FOR XML PATH('')),2,9999))+',' else ',' end )+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs(cast(fl_billadjust.fAmount as decimal(38," + decmalzero + ")))) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))+',;'else ';' end ),';') +'newrefflg='+isnull((select convert(varchar,freftype) from fl_billadjust where fRefId=@frefid and freftype=1),0)+';'+'onaccrefflg='+isnull((select convert(varchar,freftype) from fl_billadjust where fRefId=@frefid and freftype=2),0)+';'+'dgvamtrefflg='+isnull((select Top 1 convert(varchar,freftype) from fl_billadjust where fRefId=@frefid and freftype=3),0)+';'+'refformula='+'" + drcr + ";'+'refstr='+isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=1 FOR XML PATH('')),2,9999))!='' then '0,' else ',' end )+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=2 FOR XML PATH('')),2,9999))!='' then '0,' else ',' end )+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,[fRef]) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + convert(varchar,[fRef]) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))+',;'else ';' end ),';')+'DueDatestr='+isnull((',')+(',')+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,[fDueDate],126) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + convert(varchar,[fDueDate],126) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))+',;'else ';' end ),';')+'tds='+isnull(isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=1 FOR XML PATH('')),2,9999))!='' then '0' +',' else ',' end ),',')+isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=2 FOR XML PATH('')),2,9999))!='' then '0' +',' else ',' end ),',')+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + ISNULL((select convert(varchar,Abs(cast(fl_billadjust.fAmount as decimal(38," + decmalzero + ")))) from fl_billadjust where fRefId=@frefid and fRef=b.fRef and freftype=4),'0')  AS 'data()' FROM fl_billadjust b where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))+',;'else ',;' end ),';')+'debitamt='+isnull(isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=1 FOR XML PATH('')),2,9999))!='' then '0' +',' else ',' end ),',')+isnull(( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=2 FOR XML PATH('')),2,9999))!='' then '0' +',' else ',' end ),',')+( case when (Select SUBSTRING(( SELECT ',' + convert(varchar,Abs([fAmount])) AS 'data()' FROM fl_billadjust  where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))!='' then (Select SUBSTRING(( SELECT ',' + ISNULL((select convert(varchar,Abs(cast(fl_billadjust.fAmount as decimal(38," + decmalzero + ")))) from fl_billadjust where fRefId=@frefid and fRef=b.fRef and freftype=5),'0')  AS 'data()' FROM fl_billadjust b where fRefId=@frefid and freftype=3 FOR XML PATH('')),2,9999))+',;'else ',;' end ),';');", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }





        public bool LoadChainGroupPRPC(ComboBox cmb, String view, String table, String storedprocedure)
        {


            try
            {

                con = connget.Getcompanyconnection();


                
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM [dbo].[" + table + "] WHERE [fMasterId]=0 or [fAccounType] in(4,5) UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "] FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0 group by [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "]", con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                    cmb.SelectedValue = 0;

                    con.Close();

                    return true;
               





            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool LoadChainGroupFordgvCmbPRPC(DataGridViewComboBoxColumn cmb, String view, String table, String storedprocedure)
        {


            try
            {

                con = connget.Getcompanyconnection();

                
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM [dbo].[" + table + "] WHERE [fMasterId]=0 or [fAccounType] in(4,5) UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "] FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0 group by [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "]", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "fMasterId";

                    cmb.DisplayMember = "" + srrchfld + "";

                    

                    con.Close();

                    return true;
               




            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }




        public int GetSerialNoTracking()
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select isnull(max(fserialnoid),0)+1 from fl_data", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }




        public DataTable GetSNOT(String vno, int vtype, int finid)
        {

            DataTable dt = new DataTable();
            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select fqty,isnull(fserialnoid,0) as fserialnoid from fl_data where fvchindex=" + vtype + " and fvoucherno='" + vno + "' and ffinid=" + finid + "", con);

                

                da.Fill(dt);

                
                con.Close();

                return dt;





            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }



        



        public String GetSNOTValue(int sid)
        {

            
            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select fproductid,fserialno,faliasno,fvoucherno,CONVERT(varchar,fvoucherdate,103) as fdate,fvoucherinfo,fwarid,fcostid,fquantity,fvindex from fl_snotracking where fserialid=" + sid + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                String values = "";

                if (dt.Rows.Count > 0)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        String colname = dt.Columns[j].ColumnName;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            String value = "";
                            try
                            {
                                value = dt.Rows[i]["" + colname + ""].ToString();
                            }
                            catch
                            {
                                value = "";
                            }

                            if (colname == "faliasno")
                            {
                                if (value == "")
                                {
                                    value = "''";
                                }
                                if (i == 0)
                                {
                                    values = values + colname + "=" + value;
                                }
                                else
                                {
                                    values = values + "," + value;
                                }

                                
                            }
                            else if ((colname == "fproductid") || (colname == "fwarid") || (colname == "fquantity"))
                            {
                                if (i == 0)
                                {
                                    values = values + colname + "=" + value;
                                }
                            }
                            else
                            {
                                if (i == 0)
                                {
                                    values = values + colname + "=" + value;
                                }
                                else
                                {
                                    values = values + "," + value;
                                }

                                
                            }
                            
                        }

                        values = values + ",;";
                    }
                }


                con.Close();

                return values;





            }

            catch (Exception E)
            {
                con.Close();

                return "";

            }


        }



        




        public DataTable BillWiseValidation(String vno, int vtype, int finid)
        {

            DataTable dt = new DataTable();
            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select b.fRef,sum(b.fAmount) as fAmount,b.faccid,(select (select fvoucherabr from fl_vouchertypes where fvouchertype in (fl_data.fvchindex))+' No:'+fl_data.fvoucherno from fl_data where fl_data.fbid in (select Max(fRefId) from fl_billadjust where fRef in(b.fRef))) as bvoucher from fl_billadjust b where b.fRef in(select fl_billadjust.fRef+432147483648 from fl_billadjust inner join fl_data on fl_data.fbid=fl_billadjust.fRefId where fl_data.fvchindex=" + vtype + " and fl_data.fvoucherno='" + vno + "' and fl_data.ffinid=" + finid + " and fl_billadjust.freftype=1) group by b.fRef,b.faccid", con);

                da.Fill(dt);


                con.Close();

                return dt;





            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }




        public DataTable salestransactioncolumn(int vindex)
        {
            DataTable dt = new DataTable();


            String query = "";
            try
            {

                con = connget.Getcompanyconnection();




                  query = "select fcustom2DBname from fl_salesinvoicetransactionsettings  where fvoucherindex="+vindex+"";
               



                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);


                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }




        public DataTable paymentBillWiseAdjustmentBodyrdlc(int accid, int refid, String sign, String txtdecimal, String get_string, String Get_string_id, int flg, String drcr, String ovrrefid, int vtype)
        {
            Double result = 0;
             DataTable dt = new DataTable();

            String l = "";
            if (txtdecimal == "")
            {
                l = "0";
            }
            else
            {
                l = txtdecimal.Length.ToString();
            }
            Get_string_id = "0";


            try
            {

                con = connget.Getcompanyconnection();

                String Adjmtstr = "";

                String Tds = "";

                String DebitAmt = "";

                if (flg == 0 || flg == 1)
                {

                    if (Get_string_id == "0")
                    {
                        Adjmtstr = " CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end)";

                        Tds = "Tds";

                        DebitAmt = "DebitAmt";


                    }
                    else
                    {
                        Adjmtstr = "''";

                        Tds = "'' Tds";

                        DebitAmt = "'' DebitAmt";

                       // newacc.Text = "";

                       // onacc.Text = "";


                    }
                }
                else
                {
                    Adjmtstr = "''";

                    Tds = "'' Tds";

                    DebitAmt = "'' DebitAmt";

                   // newacc.Text = "";

                  //  onacc.Text = "";


                    ovrrefid = " and fl_billadjust.fRefId not in(" + ovrrefid + ")";
                }


                //String query = "WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (" + refid + ")) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (4)) then fl_billadjust.fAmount else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (5)) then fl_billadjust.fAmount else 0 end)) as DebitAmt FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 " + ovrrefid + " group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select (select fvoucherabr from fl_vouchertypes where fvouchertype=qry1.Vindex) as VoucherType,qry1.Voucherno as Voucher,qry1.BillNo as BillNo,qry1.faccid as faccid,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,convert(varchar,qry1.BillAmount) as BillAmount,CONVERT(varchar,Abs(qry1.PendingAmount)) as PendingAmount," + Adjmtstr + " as AdjAmt," + Tds + "," + DebitAmt + " from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.faccid in(" + accid + ") and qry1.drcr" + sign + "0 ORDER BY qry1.Vindex,LEFT(qry1.Voucherno ,CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(qry1.Voucherno, CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno) END,LEN(qry1.Voucherno)),50)asc";

               // String query = "WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(select fdebitacc from fl_data where fcreditacc=fl_billadjust.faccid  and ffirstrowflag=0 and fvchindex=" + vtype + " and fbid=" + refid + ") as cashbank,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (" + refid + ")) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (4)) then fl_billadjust.fAmount else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (5)) then fl_billadjust.fAmount else 0 end)) as DebitAmt FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 " + ovrrefid + " group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select (select fvoucherabr from fl_vouchertypes where fvouchertype=qry1.Vindex) as VoucherType,qry1.Voucherno as Voucher,qry1.BillNo as BillNo,qry1.faccid as faccid,(select fname from fl_customermaster where fmasterid=qry1.faccid) as accname,(select faddress from fl_customermaster where fmasterid=qry1.faccid) as accaddress,(select fname from fl_state where fmasterid=(select fstate from fl_customermaster where fmasterid=qry1.faccid)) as state,(select fname from fl_city where fmasterid=(select fcity from fl_customermaster where fmasterid=qry1.faccid)) as city,(select fGSTIN from fl_customermaster where fmasterid=qry1.faccid) as gstin,(select fextra3 from fl_extrabody" + vtype + " where feid=" + refid + ") as narration,(select fname from fl_customermaster where fmasterid= qry1.cashbank) as cbank,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,convert(varchar,qry1.BillAmount) as BillAmount,CONVERT(varchar,Abs(qry1.PendingAmount)) as PendingAmount, " + Adjmtstr + " as AdjAmt," + Tds + "," + DebitAmt + " from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.faccid in(" + accid + ") and qry1.drcr" + sign + "0 ORDER BY qry1.Vindex,LEFT(qry1.Voucherno ,CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(qry1.Voucherno, CASE PATINDEX('%[0-9]%',qry1.Voucherno) WHEN 0 THEN LEN(qry1.Voucherno) ELSE PATINDEX('%[0-9]%',qry1.Voucherno) END,LEN(qry1.Voucherno)),50)asc";


                String query = "WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(select fdebitacc from fl_data where fcreditacc=fl_billadjust.faccid  and ffirstrowflag=0 and fvchindex=" + vtype + " and fbid=" + refid + ") as cashbank,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (" + refid + ")) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38," + l + ")) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (4)) then fl_billadjust.fAmount else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRefId in (" + refid + ") and fl_billadjust.freftype in (5)) then fl_billadjust.fAmount else 0 end)) as DebitAmt FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 " + ovrrefid + " group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0),paymentbill as( select (select fvoucherabr from fl_vouchertypes where fvouchertype=qry1.Vindex) as VoucherType,qry1.Voucherno as Voucher,qry1.BillNo as BillNo,qry1.faccid as faccid,(select fname from fl_customermaster where fmasterid=qry1.faccid) as accname,(select faddress from fl_customermaster where fmasterid=qry1.faccid) as accaddress,(select fname from fl_state where fmasterid=(select fstate from fl_customermaster where fmasterid=qry1.faccid)) as state,(select fname from fl_city where fmasterid=(select fcity from fl_customermaster where fmasterid=qry1.faccid)) as city,(select fGSTIN from fl_customermaster where fmasterid=qry1.faccid) as gstin,(select fextra3 from fl_extrabody" + vtype + " where feid=" + refid + ") as narration,(select fname from fl_customermaster where fmasterid= qry1.cashbank) as cbank,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,convert(varchar,qry1.BillAmount) as BillAmount,CONVERT(varchar,Abs(qry1.PendingAmount)) as PendingAmount,  " + Adjmtstr + " as AdjAmt," + Tds + "," + DebitAmt + " from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.faccid in(" + accid + ") and qry1.drcr" + sign + "0) select * from paymentbill where paymentbill.AdjAmt<>'' ORDER BY paymentbill.VoucherType,LEFT(paymentbill.Voucher ,CASE PATINDEX('%[0-9]%',paymentbill.Voucher) WHEN 0 THEN LEN(paymentbill.Voucher) ELSE PATINDEX('%[0-9]%',paymentbill.Voucher)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(paymentbill.Voucher, CASE PATINDEX('%[0-9]%',paymentbill.Voucher) WHEN 0 THEN LEN(paymentbill.Voucher) ELSE PATINDEX('%[0-9]%',paymentbill.Voucher) END,LEN(paymentbill.Voucher)),50)asc";




              

                SqlDataAdapter da = new SqlDataAdapter(query, con);

               


                da.Fill(dt);




                int dtcnt = 0;

                dtcnt = dt.Rows.Count;



              










                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }


        public int paymentaccno(int vindex,string vno,int fid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fcreditacc from fl_data  where fvchindex="+vindex+" and ffinid="+fid+" and fvoucherno='"+vno+"'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int payacc = reader.GetInt32(0);

                        con.Close();

                        return payacc;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }


        }

        public string paymentdate(int vindex, string vno, int fid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fdate from fl_data  where fvchindex=" + vindex + " and ffinid=" + fid + " and fvoucherno='" + vno + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string payacc = reader["fdate"].ToString(); 

                        con.Close();

                        return payacc;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }


        }


        public string paymentaccsign(int vindex, string vno, int fid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select AccountSign from fl_vouchertypes  where fvouchertype=" + vindex + " ", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string payacc = reader["AccountSign"].ToString();

                        con.Close();

                        return payacc;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }


        }

        public double paymentdebitamnt(int vindex, string vno, int fid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fgross from fl_data  where fvchindex=" + vindex + " and ffinid=" + fid + " and fvoucherno='" + vno + "'", con);

                //MessageBox.Show("select fgross from fl_data  where fvchindex=" + vindex + " and ffinid=" + fid + " and fvoucherno='" + vno + "'");
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        double payacc = Convert.ToDouble(reader["fgross"]);

                        con.Close();

                        return payacc;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }


        }


        public int paymentbid(int vindex, string vno, int fid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fbid from fl_data  where fvchindex=" + vindex + " and ffinid=" + fid + " and fvoucherno='" + vno + "'  and ffirstrowflag=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int payacc =Convert.ToInt32(reader["fbid"]);

                        con.Close();

                        return payacc;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }


        }



        public bool LoadScreendataDGV(DataGridView dgv)
        {


            try
            {

                con = connget.Getcompanyconnection();

                

                SqlDataAdapter da = new SqlDataAdapter("DECLARE @sql NVARCHAR(MAX);SELECT @sql ='SELECT ' +STRING_AGG(QUOTENAME(COLUMN_NAME),', ') WITHIN GROUP (ORDER BY ORDINAL_POSITION) + ' FROM FL_SCREENDATA WHERE fscreenid IN (0);' FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'FL_SCREENDATA' AND COLUMN_NAME NOT IN ('fscreenid'); EXEC sp_executesql @sql;", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv.DataSource = dt;

               
                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool LoadaccountmasterLike(DataGridView dgv,String Search, String SearchText,String active,String storedprocedure,Label lbl)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }



                SqlDataAdapter da = new SqlDataAdapter("SELECT  top 50   fmasterid as mid, fl_customermaster.fname as Name, fl_customermaster.fcode as Code,isnull((select fname from fl_customermaster cm where cm.fmasterid =fl_customermaster.fgrpid),'') as [Group],Case when fl_customerheader.fstatus=1 then 'Active' when fl_customerheader.fstatus=0 then 'Inactive' end as Status,fisgrp as fisgrp FROM fl_customermaster INNER JOIN fl_customerheader ON fl_customermaster.fheaderid = fl_customerheader.fheaderid where " + Search + " LIKE '%" + SearchText + "%' and fl_customerheader.fstatus in(" + active + ") and fisgrp=0 and fmasterid<>0 order by " + Search + "  asc", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv.DataSource = dt;

                lbl.Text = srrchfld;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }




        public bool LoadChainGroupLike(DataGridView dgv, String mid, String view, String table, String Search, String SearchText,String active,String storedprocedure,Label lbl)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);



                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }

                lbl.Text = srrchfld;


                if (idchk == 0)
                {
                    

                    int grpid = LoadChainGroupGrpid(mid, view);



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[fname],[fcode] FROM [dbo].[" + table + "] WHERE ([fgrpid] =" + grpid + " or [fMasterId]=0)  UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[fname],i.[fcode] FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT top 50 [fMasterId] as mid ,[fname] as Name,[fcode] as Code,(Case when fl_customerheader.fstatus=1 then 'Active' when fl_customerheader.fstatus=0 then 'Inactive' end) as Status,(select fname from fl_customermaster where fl_customermaster.fmasterid = cte.[fgrpid]) as [Group],[fIsGrp] FROM cte inner join fl_customerheader on cte.fmasterid=fl_customerheader.fheaderid where cte." + Search + " LIKE '%" + SearchText + "%' and fl_customerheader.fstatus in(" + active + ") and cte.[fIsGrp]=0 and cte.fmasterid<>0 order by cte." + Search + "  asc", con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgv.DataSource = dt;

                    

                    con.Close();

                    return true;
                }
                else
                {


                   



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[fname],[fcode],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE ([fgrpid] =" + mid + " or [fMasterId]=0) and (" + Search + " LIKE '%" + SearchText + "%') UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[fname],i.[fcode],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT top 50 [fMasterId] as mid,[fname] as Name,[fcode] as Code,(Case when fl_customerheader.fstatus=1 then 'Active' when fl_customerheader.fstatus=0 then 'Inactive' end) as Status,(select fname from fl_customermaster where fl_customermaster.fmasterid = cte.[fgrpid]) as [Group],[fIsGrp] FROM cte inner join fl_customerheader on cte.fmasterid=fl_customerheader.fheaderid where cte." + Search + " LIKE '%" + SearchText + "%' and fl_customerheader.fstatus in(" + active + ") and cte.[fIsGrp]=0 and cte.fmasterid<>0 order by cte." + Search + "  asc", con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgv.DataSource = dt;

                   

                    con.Close();

                    return true;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadChainGroupFordgvCmbPRPCLike(DataGridView dgv, String view, String table, String Search, String SearchText, String active,String storedprocedure,Label lbl)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }

                lbl.Text = srrchfld;


                SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[fname],[fcode] FROM [dbo].[" + table + "] WHERE [fMasterId]=0 or [fAccounType] in(4,5) UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[fname],i.[fcode] FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT top 50 [fMasterId] as mid,[fname] as Name,[fcode] as Code,(Case when fl_customerheader.fstatus=1 then 'Active' when fl_customerheader.fstatus=0 then 'Inactive' end) as Status,(select fname from fl_customermaster where fl_customermaster.fmasterid = cte.[fgrpid]) as [Group],[fIsGrp] FROM cte inner join fl_customerheader on cte.fmasterid=fl_customerheader.fheaderid where cte." + Search + " LIKE '%" + SearchText + "%' and fl_customerheader.fstatus in(" + active + ") and cte.[fIsGrp]=0 and cte.fmasterid<>0 group by [fMasterId] , [fgrpid],[fIsGrp],[fname],[fcode],[fstatus] order by cte." + Search + "  asc", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv.DataSource = dt;

                

                con.Close();

                return true;





            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public bool LoadmasterForDgvCmbLike(DataGridView dgv, String Search, String SearchText, String active,String storedprocedure,Label lbl)
        {


            try
            {

                con = connget.Getcompanyconnection();


                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";
                    
                }

                else
                {
                    srrchfld = "code";

                }

                

                SqlDataAdapter da = new SqlDataAdapter("SELECT   top 50  fmasterid as mid,fl_productmaster.fname as Name,fl_productmaster.fcode as Code,(select fname from fl_productmaster pm where pm.fmasterid=fl_productmaster.fgrpid) as [Group],Case when fl_productheader.fstatus=1 then 'Active' when fl_productheader.fstatus=0 then 'Inactive' end as Status,fisgrp as GrpChk FROM fl_productmaster INNER JOIN fl_productheader ON fl_productmaster.fheaderid = fl_productheader.fheaderid where " + Search + " LIKE '%" + SearchText + "%' and fl_productheader.fstatus in("+ active + ") and fisgrp=0 and fmasterid<>0  order by " + Search + "  asc", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgv.DataSource = dt;

                lbl.Text = srrchfld;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }




        public String BillWiseFindSuspendId(int refid)
        {

            String result = "";
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("SELECT top 1 fl_data.fsuspendflg FROM fl_data where fl_data.fbid in(" + refid + ")", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                result = dt.Rows[0]["fsuspendflg"].ToString();

                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "1";

            }

        }




        public bool WhatsAppTableExistsorNot(
    string token,
    string phoneid,
    string vindex,
    int active,
    int whatstype)
        {
            string query = @"
IF NOT EXISTS
(
    SELECT 1
    FROM sys.tables
    WHERE name = 'fl_whatsapp'
      AND schema_id = SCHEMA_ID('dbo')
)
BEGIN

    CREATE TABLE dbo.fl_whatsapp
    (
        fId INT IDENTITY(1,1) PRIMARY KEY,
        fvoucherindex INT NOT NULL,
        ftoken VARCHAR(MAX) NOT NULL,
        fphonenumberid VARCHAR(MAX) NOT NULL,
        factive INT NOT NULL,
        fwhatstype INT NOT NULL,

        fcol1 INT NOT NULL,
        fcol2 INT NOT NULL,
        fcol3 INT NOT NULL,
        fcol4 INT NOT NULL,
        fcol5 INT NOT NULL,

        fcol6 VARCHAR(MAX) NOT NULL,
        fcol7 VARCHAR(MAX) NOT NULL,
        fcol8 VARCHAR(MAX) NOT NULL,
        fcol9 VARCHAR(MAX) NOT NULL,
        fcol10 VARCHAR(MAX) NOT NULL
    );

END;


UPDATE dbo.fl_whatsapp
SET
    ftoken = @token,
    fphonenumberid = @phoneid,
    factive = @active,
    fwhatstype = @whatstype,

    fcol1 = 0,
    fcol2 = 0,
    fcol3 = 0,
    fcol4 = 0,
    fcol5 = 0,

    fcol6 = '',
    fcol7 = '',
    fcol8 = '',
    fcol9 = '',
    fcol10 = ''

WHERE fvoucherindex = @vindex;


IF @@ROWCOUNT = 0
BEGIN

    INSERT INTO dbo.fl_whatsapp
    (
        fvoucherindex,
        ftoken,
        fphonenumberid,
        factive,
        fwhatstype,

        fcol1,
        fcol2,
        fcol3,
        fcol4,
        fcol5,

        fcol6,
        fcol7,
        fcol8,
        fcol9,
        fcol10
    )
    VALUES
    (
        @vindex,
        @token,
        @phoneid,
        @active,
        @whatstype,

        0,
        0,
        0,
        0,
        0,

        '',
        '',
        '',
        '',
        ''
    );

END;
";

            try
            {
                con = connget.Getcompanyconnection();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@phoneid", phoneid);
                    cmd.Parameters.AddWithValue("@vindex", Convert.ToInt32(vindex));
                    cmd.Parameters.AddWithValue("@active", active);
                    cmd.Parameters.AddWithValue("@whatstype", whatstype);

                    cmd.ExecuteNonQuery();
                }

                con.Close();

                return true;
            }
            catch (Exception E)
            {
                if (con != null && con.State != System.Data.ConnectionState.Closed)
                    con.Close();

                MessageBox.Show(E.ToString());

                return false;
            }
        }




        public DataTable GetWhatsAppDetails(int vindex,int whatstype)
        {

            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select ftoken,fphonenumberid,factive from fl_whatsapp where fvoucherindex="+ vindex + " and fwhatstype="+ whatstype + "", con);

                

                da.Fill(dt);

               
                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }

        public DataTable GetWhatsAppDetailsAllToken(int vindex,int whatstype)
        {

            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select top 1 ftoken,fphonenumberid from fl_whatsapp where ftoken<>'' and fphonenumberid<>'' and fwhatstype="+ whatstype + "", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }






        public bool EmailPrintSettTableExistsorNot(string username,string password,string vindex,int active,int emailtype, String googledrive)
        {
            string query = @"IF NOT EXISTS
(
    SELECT 1
    FROM sys.tables
    WHERE name = 'fl_emailprintsettings'
      AND schema_id = SCHEMA_ID('dbo')
)
BEGIN

    CREATE TABLE dbo.fl_emailprintsettings
    (
        fId INT IDENTITY(1,1) PRIMARY KEY,
        fvoucherindex INT NOT NULL,

        fusername VARCHAR(MAX) NOT NULL,
        fpassword VARCHAR(MAX) NOT NULL,

        factive INT NOT NULL,
        femailtype INT NOT NULL,

        fcol1 INT NOT NULL,
        fcol2 INT NOT NULL,
        fcol3 INT NOT NULL,
        fcol4 INT NOT NULL,
        fcol5 INT NOT NULL,

        fcol6 VARCHAR(MAX) NOT NULL,
        fcol7 VARCHAR(MAX) NOT NULL,
        fcol8 VARCHAR(MAX) NOT NULL,
        fcol9 VARCHAR(MAX) NOT NULL,
        fcol10 VARCHAR(MAX) NOT NULL
    );

END;


UPDATE dbo.fl_emailprintsettings
SET
    fusername = @username,
    fpassword = @password,
    factive = @active,
    femailtype = @emailtype,

    fcol1 = 0,
    fcol2 = 0,
    fcol3 = 0,
    fcol4 = 0,
    fcol5 = 0,

    fcol6 = @fcol6,
    fcol7 = '',
    fcol8 = '',
    fcol9 = '',
    fcol10 = ''

WHERE fvoucherindex = @vindex;


IF @@ROWCOUNT = 0
BEGIN

    INSERT INTO dbo.fl_emailprintsettings
    (
        fvoucherindex,

        fusername,
        fpassword,

        factive,
        femailtype,

        fcol1,
        fcol2,
        fcol3,
        fcol4,
        fcol5,

        fcol6,
        fcol7,
        fcol8,
        fcol9,
        fcol10
    )
    VALUES
    (
        @vindex,

        @username,
        @password,

        @active,
        @emailtype,

        0,
        0,
        0,
        0,
        0,

        @fcol6,
        '',
        '',
        '',
        ''
    );

END;
";

            try
            {
                con = connget.Getcompanyconnection();

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@vindex", Convert.ToInt32(vindex));
                    cmd.Parameters.AddWithValue("@active", active);
                    cmd.Parameters.AddWithValue("@emailtype", emailtype);
                    cmd.Parameters.AddWithValue("@fcol6", googledrive);

                    cmd.ExecuteNonQuery();
                }

                con.Close();

                return true;
            }
            catch (Exception E)
            {
                if (con != null && con.State != System.Data.ConnectionState.Closed)
                    con.Close();

                MessageBox.Show(E.ToString());

                return false;
            }
        }



        public DataTable GetEmailPrintDetails(int vindex, int emailtype)
        {

            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select top 1 fusername ,fpassword, fcol6  from fl_emailprintsettings where fusername <>'' and fpassword <>'' and femailtype =" + emailtype + "", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }




        public DataTable GetEmailPrintSettingsDetails(int vindex,int emailtype)
        {

            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select fusername ,fpassword ,factive,fcol6 from fl_emailprintsettings where fvoucherindex=" + vindex + " and femailtype="+ emailtype + "", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }


        public DataTable GetCustomerWiseMobileEmail(int id)
        {

            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select fcountrycode,fmobile,femail from fl_customermaster where fmasterid in("+ id + ")", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }

        }



        public DataTable Gettransactionsettings(String name, String table,int vtype)
        {


            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select "+ name + " from "+ table + " where fvoucherindex in("+ vtype + ")", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }



        public int LoadChainGroupForTransactionImport(String mid, String view, String table, String storedprocedure,int importid)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);


                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }

                    int grpid = LoadChainGroupGrpid(mid, view);



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + grpid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT Count([fMasterId]) as [fMasterId] FROM cte where [fIsGrp]=0 and [fMasterId]=" + importid + "", con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    int count = int.Parse(dt.Rows[0]["fMasterId"].ToString());

                    con.Close();

                    return count;
                }
                else
                {


                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT Count([fMasterId]) as [fMasterId] FROM cte where [fIsGrp]=0 and [fMasterId]=" + importid + "", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    int count = int.Parse(dt.Rows[0]["fMasterId"].ToString());

                    con.Close();

                    return count;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return -1;

            }


        }



        public int GetFinFromYear(String id, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("SELECT Year(fstdate) AS Year from " + table + " where fmasterid=" + id + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }


        public bool TransactionLoadmasterForDgvCmb(DataGridViewComboBoxColumn cmb, String view, String storedprocedure, String Search, String Value,ComboBox cmb1,int flag)
        {
            

            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }

                int countval = 50;
                if (Value != "")
                {
                    Value = "" + Value + "";

                    //int itemCount = Value.Length - Value.Replace(",", "").Length;
                    //if (itemCount > 50)
                    //{
                    //    countval = countval + itemCount;
                    //}
                }
                else
                {
                    Value = "-1";
                }


                String query = "DECLARE @Search VARCHAR(max) = '"+ Search + "'; WITH Combined AS (SELECT "+ srrchfld + ", mid, SortOrder,ROW_NUMBER() OVER (PARTITION BY mid ORDER BY SortOrder ASC) as rn FROM (SELECT "+ srrchfld + ", mid, 1 AS SortOrder FROM (SELECT TOP 50 "+ srrchfld + ", mid  FROM " + view + " WHERE (GrpChk = 0) AND Status IN ('Active') AND (mid = 0 OR "+ srrchfld + " LIKE '%' + @Search + '%') ORDER BY "+ srrchfld + " ASC) AS SearchResults UNION SELECT " + srrchfld + ", mid, 2 AS SortOrder FROM " + view + " WHERE mid in(" + Value + ")) AS RawCombined)SELECT "+ srrchfld + ", mid FROM Combined WHERE rn = 1 ORDER BY SortOrder ASC, "+ srrchfld + " ASC;";

                //SqlDataAdapter da = new SqlDataAdapter(" DECLARE @Search VARCHAR(max) = '"+ Search + "';   select top " + countval + " " + srrchfld + ",mid from " + view + " where (GrpChk=0) AND Status IN ('Active') and (@Search = '' AND mid IN (0"+ Value + ")) OR (@Search <> '' AND (mid IN (0"+ Value + ") OR name LIKE '%' + @Search + '%'))  order by " + srrchfld + " asc", con);

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if (flag == 1)
                {

                    cmb.DataSource = dt;

                    cmb.DisplayMember = "" + srrchfld + "";
                    cmb.ValueMember = "mid";
                }
                else if (flag == 2)
                {
                    cmb1.DataSource = dt;

                    cmb1.DisplayMember = "" + srrchfld + "";
                    cmb1.ValueMember = "mid";
                }
                else if (flag == 3)
                {
                    cmb.DataSource = dt;

                    cmb.DisplayMember = "" + srrchfld + "";
                    cmb.ValueMember = "mid";

                    cmb1.DataSource = dt;

                    cmb1.DisplayMember = "" + srrchfld + "";
                    cmb1.ValueMember = "mid";
                }


                con.Close();

                

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }



        public string AddIdIfNotExists(string ids, int fid)
        {
            string cid = fid.ToString();

            List<string> list = ids
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (!list.Any(x => x == cid))
            {
                list.Add(cid);
            }

            return string.Join(",", list);
        }






        public String GetSavedMasterIds(String vno,int vindex,int finid,String columnname)
        {

            

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"SELECT ISNULL(SUBSTRING( (SELECT ',' + CONVERT(VARCHAR, ["+ columnname + "]) AS [text()]  FROM fl_data   WHERE fl_data.fvoucherno = '"+ vno + "' AND fl_data.fvchindex = "+ vindex + " AND fl_data.ffinid = "+ finid + " AND fl_data.fsuspendflg <> 2 AND fl_data."+ columnname + " <> 0 FOR XML PATH('')), 2, 9999), '') AS fMasterId;";

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();



                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }








        public bool TransactionLoadChainGroup(DataGridViewComboBoxColumn cmb, String mid, String view, String table, String storedprocedure,ComboBox cmb1,String search,String lblvalue)
        {


            try
            {

                con = connget.Getcompanyconnection();

                if (lblvalue == "")
                {
                    lblvalue = "-1";
                }
                

                int idchk = LoadChainGroupCount(mid, view);


                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "Name";

                    }

                    else
                    {
                        srrchfld = "Code";

                    }

                    int grpid = LoadChainGroupGrpid(mid, view);



                    //SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + grpid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);


                    String query = "DECLARE @Search VARCHAR(MAX) = '" + search + "'; WITH cte AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM [dbo].[" + view + "] WHERE [Grpid] = " + grpid + " OR [mid] = 0 UNION ALL  SELECT i.[mid], i.[Grpid], i.[GrpChk], i.[" + srrchfld + "],i.[Status] FROM [dbo].[" + view + "] i  INNER JOIN cte c ON c.[mid] = i.[Grpid]),CombinedResults AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], SortOrder,ROW_NUMBER() OVER (PARTITION BY [mid] ORDER BY SortOrder ASC) as rn FROM (SELECT TOP 50 [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 1 AS SortOrder FROM cte WHERE [GrpChk] = 0 AND [Status]='Active'  AND ([mid] = 0 OR [" + srrchfld + "] LIKE '%' + @Search + '%') ORDER BY [" + srrchfld + "] ASC UNION ALL SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 2 AS SortOrder FROM cte WHERE [mid] in ("+lblvalue+") AND [GrpChk] = 0 AND [Status]='Active') AS Raw)SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM CombinedResults WHERE rn = 1 ORDER BY SortOrder ASC, [" + srrchfld + "] ASC;";

                    

                    SqlDataAdapter da = new SqlDataAdapter(query, con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "mid";

                    cmb.DisplayMember = "" + srrchfld + "";


                    cmb1.DataSource = dt;

                    cmb1.ValueMember = "mid";

                    cmb1.DisplayMember = "" + srrchfld + "";

                    cmb1.SelectedValue = mid;

                    con.Close();

                    return true;
                }
                else
                {


                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "Name";

                    }

                    else
                    {
                        srrchfld = "Code";

                    }



                    // SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);

                    String query = "DECLARE @Search VARCHAR(MAX) = '"+ search + "'; WITH cte AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM [dbo].[" + view + "] WHERE [Grpid] = " + mid + " OR [mid] = 0 UNION ALL  SELECT i.[mid], i.[Grpid], i.[GrpChk], i.[" + srrchfld + "],i.[Status] FROM [dbo].[" + view + "] i  INNER JOIN cte c ON c.[mid] = i.[Grpid]),CombinedResults AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], SortOrder,ROW_NUMBER() OVER (PARTITION BY [mid] ORDER BY SortOrder ASC) as rn FROM (SELECT TOP 50 [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 1 AS SortOrder FROM cte WHERE [GrpChk] = 0 AND [Status]='Active'  AND ([mid] = 0 OR [" + srrchfld + "] LIKE '%' + @Search + '%') ORDER BY [" + srrchfld + "] ASC UNION ALL SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 2 AS SortOrder FROM cte WHERE [mid] in ("+lblvalue+") AND [GrpChk] = 0 AND [Status]='Active') AS Raw)SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM CombinedResults WHERE rn = 1 ORDER BY SortOrder ASC, [" + srrchfld + "] ASC;";

                   

                    SqlDataAdapter da = new SqlDataAdapter(query, con);


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.ValueMember = "mid";

                    cmb.DisplayMember = "" + srrchfld + "";


                    cmb1.DataSource = dt;

                    cmb1.ValueMember = "mid";

                    cmb1.DisplayMember = "" + srrchfld + "";

                    cmb1.SelectedValue = 0;

                    con.Close();

                    return true;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }



        public bool TransactionLoadChainGroupPRPC(DataGridViewComboBoxColumn cmb, String view, String table, String storedprocedure,ComboBox cmb1,String search,String lblvalue)
        {
            if (lblvalue == "")
            {
                lblvalue = "-1";
            }

            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }



                // SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT top 50 [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM [dbo].[" + table + "] WHERE [fMasterId]=0 or [fAccounType] in(4,5) UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "] FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0 group by [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "]", con);

                String query = "DECLARE @Search VARCHAR(MAX) = '" + search + "'; WITH cte AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM [dbo].[" + view + "] WHERE [mid] = 0 or [AccType] in(4,5) UNION ALL  SELECT i.[mid], i.[Grpid], i.[GrpChk], i.[" + srrchfld + "],i.[Status] FROM [dbo].[" + view + "] i  INNER JOIN cte c ON c.[mid] = i.[Grpid]),CombinedResults AS (SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], SortOrder,ROW_NUMBER() OVER (PARTITION BY [mid] ORDER BY SortOrder ASC) as rn FROM (SELECT TOP 50 [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 1 AS SortOrder FROM cte WHERE [GrpChk] = 0 AND [Status]='Active'  AND ([mid] = 0 OR [" + srrchfld + "] LIKE '%' + @Search + '%') ORDER BY [" + srrchfld + "] ASC UNION ALL SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status], 2 AS SortOrder FROM cte WHERE [mid] in (" + lblvalue + ") AND [GrpChk] = 0 AND [Status]='Active') AS Raw)SELECT [mid], [Grpid], [GrpChk], [" + srrchfld + "],[Status] FROM CombinedResults WHERE rn = 1 ORDER BY SortOrder ASC, [" + srrchfld + "] ASC;";



                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.ValueMember = "mid";

                cmb.DisplayMember = "" + srrchfld + "";

                cmb1.DataSource = dt;

                cmb1.ValueMember = "mid";

                cmb1.DisplayMember = "" + srrchfld + "";

                cmb1.SelectedValue = 0;

                con.Close();

                return true;






            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public DataTable GetEmailAndWhatsappDataTable(String vno,int vindex,int fiyid)
        {


            DataTable dt = new DataTable();
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select faddition4,faddition5 from fl_data where fvoucherno='"+ vno + "' and fvchindex="+ vindex + " and ffinid="+ fiyid + " and ffirstrowflag=0 and fsuspendflg=2", con);



                da.Fill(dt);


                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }


        public bool SaveOrUpdateEInvoice(int feinvId, int TransactionType, string irn, string ackNo, string ackDt, string signedQrCode,String einvoicecanceldt,int einvoicereason,String despatchname,String despatchaddress1,String despatchaddress2,int despatchcity,String despatchpin,int despatchstate,String qr_code)
        {
            // Check if feinvid exists, then Update or Insert accordingly
            string query = @"
        IF EXISTS (SELECT 1 FROM fl_einvoice WHERE feinvid = @feinvid)
        BEGIN
            UPDATE fl_einvoice 
            SET 
                fTransactionType = @fTransactionType, 
                firn = @firn, 
                fack_no = @fackNo, 
                fack_dt = @fackDt, 
                fsigned_qr_code = @fsignedQrCode,

                feinvoicecanceldt = @feinvoicecanceldt, 
                feinvoicereason = @feinvoicereason, 
                fdespatchname = @fdespatchname, 
                fdespatchaddress1 = @fdespatchaddress1, 
                fdespatchaddress2 = @fdespatchaddress2,

                fdespatchcity = @fdespatchcity, 
                fdespatchpin = @fdespatchpin, 
                fdespatchstate = @fdespatchstate, 
                fqr_code = @fqr_code


            WHERE feinvid = @feinvid;
        END
        ELSE
        BEGIN
            INSERT INTO fl_einvoice (
                feinvid, fTransactionType, firn, fack_no, fack_dt, fsigned_qr_code, 
                feinvoicecanceldt, feinvoicereason, fdespatchname, fdespatchaddress1, 
                fdespatchaddress2, fdespatchcity, fdespatchpin, fdespatchstate, fqr_code, 
                fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, 
                fcol11, fcol12, fcol13, fcol14, fcol15
            )
            VALUES (
                @feinvid, @fTransactionType, @firn, @fackNo, @fackDt, @fsignedQrCode, 
                @feinvoicecanceldt, @feinvoicereason, @fdespatchname, @fdespatchaddress1, @fdespatchaddress2,
                @fdespatchcity, @fdespatchpin, @fdespatchstate, @fqr_code, 
                0, 0, 0, 0, 0, '', '', '', '', '', 
                0, 0, 0, 0, 0
            );
        END";

            try
            {
                con = connget.Getcompanyconnection();

                using (SqlCommand command = new SqlCommand(query, con))
                {
                    // Map parameters securely
                    command.Parameters.AddWithValue("@feinvid", feinvId);
                    command.Parameters.AddWithValue("@fTransactionType", TransactionType);
                    command.Parameters.AddWithValue("@firn", irn);
                    command.Parameters.AddWithValue("@fackNo", ackNo);
                    command.Parameters.AddWithValue("@fackDt", ackDt);
                    command.Parameters.AddWithValue("@fsignedQrCode", signedQrCode);


                    command.Parameters.AddWithValue("@feinvoicecanceldt", einvoicecanceldt);
                    command.Parameters.AddWithValue("@feinvoicereason", einvoicereason);
                    command.Parameters.AddWithValue("@fdespatchname", despatchname);
                    command.Parameters.AddWithValue("@fdespatchaddress1", despatchaddress1);
                    command.Parameters.AddWithValue("@fdespatchaddress2", despatchaddress2);
                    command.Parameters.AddWithValue("@fdespatchcity", despatchcity);

                    command.Parameters.AddWithValue("@fdespatchpin", despatchpin);
                    command.Parameters.AddWithValue("@fdespatchstate", despatchstate);

                    command.Parameters.AddWithValue("@fqr_code", qr_code);

                    command.ExecuteNonQuery();

                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.ToString());
                return false;
            }
        }






        public bool SaveOrUpdateEWayBill(int EwayId,int TransportMode,int TransType,int SupplyType,int SubSupplyType,int DocType,int CancelReason, Double Distance, Double RemainingDistance, Double Col11, Double Col12, Double Col13, Double Col14, Double Col15,String TransporterId, String TransDocNo, String VehicleNo, String EwbNo, String EwbValidTill, String EwbStatus, String TripSheetNo,String Col6, String Col7, String Col8, String Col9, String Col10,int Col1, int Col2, int Col3, int Col4, int Col5,DateTimePicker dtpTransDocDate, DateTimePicker dtpEwbGenDate, DateTimePicker dtpCancelDate, DateTimePicker dtpRejectDate, DateTimePicker dtpTripSheetDate, String transportername)
        {
            // SQL Upsert Query (Updates if [fewayid] exists, otherwise Inserts)
            string query = @"
                IF EXISTS (SELECT 1 FROM [dbo].[fl_ewaybill] WHERE [fewayid] = @fewayid)
                BEGIN
                    UPDATE [dbo].[fl_ewaybill] SET
                        [ftransport_mode] = @ftransport_mode,
                        [feTransType] = @feTransType,
                        [fdistance] = @fdistance,
                        [ftransporter_id] = @ftransporter_id,
                        [ftrans_doc_no] = @ftrans_doc_no,
                        [ftrans_doc_date] = @ftrans_doc_date,
                        [fvehicle_no] = @fvehicle_no,
                        [fsupplytype] = @fsupplytype,
                        [fsub_supply_type] = @fsub_supply_type,
                        [fdoctype] = @fdoctype,
                        [fewbcancelreason] = @fewbcancelreason,
                        [fewb_no] = @fewb_no,
                        [fewb_gendt] = @fewb_gendt,
                        [fewb_valid_till] = @fewb_valid_till,
                        [fewbcanceldt] = @fewbcanceldt,
                        [fewbrejectdt] = @fewbrejectdt,
                        [fewb_status] = @fewb_status,
                        [fremaingdistance] = @fremaingdistance,
                        [ftripsheetno] = @ftripsheetno,
                        [ftripsheetdate] = @ftripsheetdate,
                        
                        
                        [fcol1] = @fcol1, [fcol2] = @fcol2, [fcol3] = @fcol3, [fcol4] = @fcol4, [fcol5] = @fcol5,
                        [fcol6] = @fcol6, [fcol7] = @fcol7, [fcol8] = @fcol8, [fcol9] = @fcol9, [fcol10] = @fcol10,
                        [fcol11] = @fcol11, [fcol12] = @fcol12, [fcol13] = @fcol13, [fcol14] = @fcol14, [fcol15] = @fcol15,
                        [ftransporter_name]=@ftransporter_name
                    WHERE [fewayid] = @fewayid;
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[fl_ewaybill] (
                        [fewayid], [ftransport_mode], [feTransType], [fdistance], [ftransporter_id], 
                        [ftrans_doc_no], [ftrans_doc_date], [fvehicle_no], [fsupplytype], [fsub_supply_type], 
                        [fdoctype], [fewbcancelreason], [fewb_no], [fewb_gendt], [fewb_valid_till], 
                        [fewbcanceldt], [fewbrejectdt], [fewb_status], [fremaingdistance], [ftripsheetno], 
                        [ftripsheetdate],  
                        [fcol1], [fcol2], [fcol3], [fcol4], [fcol5], [fcol6], [fcol7], [fcol8], 
                        [fcol9], [fcol10], [fcol11], [fcol12], [fcol13], [fcol14], [fcol15],[ftransporter_name]
                    ) VALUES (
                        @fewayid, @ftransport_mode, @feTransType, @fdistance, @ftransporter_id, 
                        @ftrans_doc_no, @ftrans_doc_date, @fvehicle_no, @fsupplytype, @fsub_supply_type, 
                        @fdoctype, @fewbcancelreason, @fewb_no, @fewb_gendt, @fewb_valid_till, 
                        @fewbcanceldt, @fewbrejectdt, @fewb_status, @fremaingdistance, @ftripsheetno, 
                        @ftripsheetdate,   
                        @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, 
                        @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15,@ftransporter_name
                    );
                END";

            try
            {
                // Obtain company connection using your custom getter pattern
                con = connget.Getcompanyconnection();

                using (SqlCommand command = new SqlCommand(query, con))
                {
                    
                    command.Parameters.AddWithValue("@fewayid", EwayId);
                    command.Parameters.AddWithValue("@ftransport_mode", TransportMode);
                    command.Parameters.AddWithValue("@feTransType", TransType);
                    command.Parameters.AddWithValue("@fdistance", Distance);
                    command.Parameters.AddWithValue("@ftransporter_id", TransporterId);
                    command.Parameters.AddWithValue("@ftrans_doc_no", TransDocNo);
                    command.Parameters.AddWithValue("@ftrans_doc_date", changeDate(dtpTransDocDate));
                    command.Parameters.AddWithValue("@fvehicle_no", VehicleNo);
                    command.Parameters.AddWithValue("@fsupplytype", SupplyType);
                    command.Parameters.AddWithValue("@fsub_supply_type", SubSupplyType);
                    command.Parameters.AddWithValue("@fdoctype", DocType);
                    command.Parameters.AddWithValue("@fewbcancelreason",CancelReason);
                    command.Parameters.AddWithValue("@fewb_no", EwbNo);

                    command.Parameters.AddWithValue("@fewb_gendt", changeDate(dtpEwbGenDate));

                    command.Parameters.AddWithValue("@fewb_valid_till", EwbValidTill);

                    command.Parameters.AddWithValue("@fewbcanceldt", changeDate1(dtpCancelDate));
                    command.Parameters.AddWithValue("@fewbrejectdt", changeDate1(dtpRejectDate));

                    command.Parameters.AddWithValue("@fewb_status", EwbStatus);
                    command.Parameters.AddWithValue("@fremaingdistance", RemainingDistance);
                    command.Parameters.AddWithValue("@ftripsheetno", TripSheetNo);

                    command.Parameters.AddWithValue("@ftripsheetdate", changeDate1(dtpTripSheetDate));


                    


                    command.Parameters.AddWithValue("@fcol1", Col1);
                    command.Parameters.AddWithValue("@fcol2", Col2);
                    command.Parameters.AddWithValue("@fcol3", Col3);
                    command.Parameters.AddWithValue("@fcol4", Col4);
                    command.Parameters.AddWithValue("@fcol5", Col5);

                    command.Parameters.AddWithValue("@fcol6", Col6);
                    command.Parameters.AddWithValue("@fcol7", Col7);
                    command.Parameters.AddWithValue("@fcol8", Col8);
                    command.Parameters.AddWithValue("@fcol9", Col9);
                    command.Parameters.AddWithValue("@fcol10", Col10);


                    command.Parameters.AddWithValue("@fcol11", Col11);
                    command.Parameters.AddWithValue("@fcol12", Col12);
                    command.Parameters.AddWithValue("@fcol13", Col13);
                    command.Parameters.AddWithValue("@fcol14", Col14);
                    command.Parameters.AddWithValue("@fcol15", Col15);

                    command.Parameters.AddWithValue("@ftransporter_name", transportername);

                    command.ExecuteNonQuery();

                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (con != null && con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }

                MessageBox.Show($"Error saving record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        public bool SaveOrUpdateEexport(int ExpId, Double Col11, Double Col12, Double Col13, Double Col14, Double Col15, String PortCode, String ShippingBillNo, String PortOfLoading, String Destination, String ModeOfShipment, String Col6, String Col7, String Col8, String Col9, String Col10, int Col1, int Col2, int Col3, int Col4, int Col5,DateTimePicker dtpShippingBillDate, int ClaimRefund, int ExportType)
        {
            // SQL Upsert Query (Updates if [fewayid] exists, otherwise Inserts)
            string query = @"
                IF EXISTS (SELECT 1 FROM [dbo].[fl_eexport] WHERE [fexpid] = @fexpid)
                BEGIN
                    UPDATE [dbo].[fl_eexport] SET
                        [fportcode] = @fportcode,
                        [fshippingbillno] = @fshippingbillno,
                        [fshippingbilldate] = @fshippingbilldate,
                        [fportofloading] = @fportofloading,
                        [fdestination] = @fdestination,
                        [fmodeofshipment] = @fmodeofshipment,
                        [fclaimrefund]=@fclaimrefund,
                        [fexporttype]=@fexporttype,
                        [fcol1] = @fcol1, [fcol2] = @fcol2, [fcol3] = @fcol3, [fcol4] = @fcol4, [fcol5] = @fcol5,
                        [fcol6] = @fcol6, [fcol7] = @fcol7, [fcol8] = @fcol8, [fcol9] = @fcol9, [fcol10] = @fcol10,
                        [fcol11] = @fcol11, [fcol12] = @fcol12, [fcol13] = @fcol13, [fcol14] = @fcol14, [fcol15] = @fcol15
                    WHERE [fexpid] = @fexpid;
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[fl_eexport] (
                        [fexpid], [fportcode], [fshippingbillno], 
                        [fshippingbilldate], [fportofloading], [fdestination], [fmodeofshipment], 
                        [fclaimrefund], [fexporttype],
                        [fcol1], [fcol2], [fcol3], [fcol4], [fcol5], [fcol6], [fcol7], [fcol8], 
                        [fcol9], [fcol10], [fcol11], [fcol12], [fcol13], [fcol14], [fcol15]
                    ) VALUES (
                        @fexpid,@fportcode, @fshippingbillno, 
                        @fshippingbilldate, @fportofloading, @fdestination, @fmodeofshipment,
                        @fclaimrefund, @fexporttype,
                        @fcol1, @fcol2, @fcol3, @fcol4, @fcol5, @fcol6, @fcol7, @fcol8, 
                        @fcol9, @fcol10, @fcol11, @fcol12, @fcol13, @fcol14, @fcol15
                    );
                END";

            try
            {
                // Obtain company connection using your custom getter pattern
                con = connget.Getcompanyconnection();

                using (SqlCommand command = new SqlCommand(query, con))
                {

                    command.Parameters.AddWithValue("@fexpid", ExpId);
                    
                    command.Parameters.AddWithValue("@fportcode", PortCode);
                    command.Parameters.AddWithValue("@fshippingbillno", ShippingBillNo);

                    command.Parameters.AddWithValue("@fshippingbilldate", dtpShippingBillDate.Value.Date);

                    command.Parameters.AddWithValue("@fportofloading", PortOfLoading);
                    command.Parameters.AddWithValue("@fdestination", Destination);
                    command.Parameters.AddWithValue("@fmodeofshipment", ModeOfShipment);

                    command.Parameters.AddWithValue("@fclaimrefund", ClaimRefund);
                    command.Parameters.AddWithValue("@fexporttype", ExportType);



                    command.Parameters.AddWithValue("@fcol1", Col1);
                    command.Parameters.AddWithValue("@fcol2", Col2);
                    command.Parameters.AddWithValue("@fcol3", Col3);
                    command.Parameters.AddWithValue("@fcol4", Col4);
                    command.Parameters.AddWithValue("@fcol5", Col5);

                    command.Parameters.AddWithValue("@fcol6", Col6);
                    command.Parameters.AddWithValue("@fcol7", Col7);
                    command.Parameters.AddWithValue("@fcol8", Col8);
                    command.Parameters.AddWithValue("@fcol9", Col9);
                    command.Parameters.AddWithValue("@fcol10", Col10);


                    command.Parameters.AddWithValue("@fcol11", Col11);
                    command.Parameters.AddWithValue("@fcol12", Col12);
                    command.Parameters.AddWithValue("@fcol13", Col13);
                    command.Parameters.AddWithValue("@fcol14", Col14);
                    command.Parameters.AddWithValue("@fcol15", Col15);

                    

                    command.ExecuteNonQuery();

                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (con != null && con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }

                MessageBox.Show($"Error saving record: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        public DataTable getEinvoiceEwayview(int vtype, String Table,String column)
        {
            DataTable dt = new DataTable();
            try
            {

                string sql = "";

                con = connget.Getcompanyconnection();
               
                sql = "select * from "+ Table + " where "+ column + "=" + vtype + "";
                
                SqlDataAdapter da = new SqlDataAdapter(sql, con);



                da.Fill(dt);


                con.Close();

                return dt;
            }
            catch (Exception E)
            {
                con.Close();
                return dt;
            }
        }




        public DataSet Geteinvoiceandewaybilldata(int hid)
        {
            DataSet ds = new DataSet();

            
            string query = "SELECT * FROM fl_ewaybill where fewayid="+ hid + "; SELECT * FROM fl_einvoice where feinvid="+ hid + "; SELECT * FROM fl_eexport where fexpid="+ hid + ";";

            try
            {
                
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                   
                        
                da.Fill(ds);

                con.Close();

                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "fl_ewaybill"; 
                }
                if (ds.Tables.Count > 1)
                {
                    ds.Tables[1].TableName = "fl_einvoice"; 
                }
                if (ds.Tables.Count > 2)
                {
                    ds.Tables[2].TableName = "fl_eexport";
                }


            }
            catch (Exception ex)
            {
                con.Close();
            }

            return ds;
        }


        public DataSet GetEwayEinvMasterDetails(int cusid,int shiptoid)
        {
            DataSet ds = new DataSet();


            string query = "select fgstin,fname,fcompanyaddress,(select fl_city.fname from fl_city where fl_city.fmasterid= fl_companydetails.fcity) as fcity,fpin,fstate from fl_companydetails; select fGSTIN,fname,faddress,(select fl_city.fname from fl_city where fl_city.fmasterid= fl_customermaster.fcity) as fcity,fpincode,fstate,(select fcode from fl_country where fmasterid in( fl_customermaster.fcountry)) as fcountry from fl_customermaster where fmasterid in(" + cusid + ")  ;select fGSTIN,fname,faddress,(select fl_city.fname from fl_city where fl_city.fmasterid= fl_shiptomaster.fcity) as fcity,fpincode,fstate from fl_shiptomaster where fmasterid in("+ shiptoid + ")";

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(query, con);


                da.Fill(ds);

                con.Close();

                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "fl_companydetails";
                }
                if (ds.Tables.Count > 1)
                {
                    ds.Tables[1].TableName = "fl_customermaster";
                }
                if (ds.Tables.Count > 2)
                {
                    ds.Tables[2].TableName = "fl_shiptomaster";
                }


            }
            catch (Exception ex)
            {
                con.Close();
            }

            return ds;
        }


        public String GetSavedMasterIdsHSN(int mid,String wherecolumn,String table,String column)
        {



            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select "+ column + " from "+ table + " where "+ wherecolumn + "="+ mid + "";

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();



                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }


        public String changeDate(DateTimePicker dtfield)
        {
            String Date = "";
            try
            {
                Date = dtfield.Value.ToString("yyyy-MM-dd HH:mm:ss.fff");

            }
            catch
            {

            }

            return Date;

        }

        public String changeDate1(DateTimePicker dtfield)
        {
            String Date = "";
            try
            {
                

                DateTime selectedDateTime = dtfield.Value.Date.Add(DateTime.Now.TimeOfDay);

                Date = selectedDateTime.ToString("yyyy-MM-dd HH:mm:ss");


            }
            catch
            {

            }

            return Date;

        }



    }
}
