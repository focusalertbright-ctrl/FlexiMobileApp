
//using Microsoft.Office.Interop.Excel;


using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Excel = Microsoft.Office.Interop.Excel;

namespace Manishee
{
    public partial class frm_customerLedger : Form
    {

        IcustomerLedger CusBage = new customerledger();
        ICommonFunctions icommon = new CommonFunctionClass();
        DataTable customertable = new DataTable();
        frm_message mfrmu1 = new frm_message("Export Sucessfully");
        int flag = 0;
        private int currentPageIndex = 0;
        private int rowsPerPage = 22;
        private int totalRows = 0;
        private int totalPages = 0;
        int pageflg = 0;
        string voucherflg = "";
        string findte = "";
        string stringBeforeChar = "";
        string stringAfterChar = "";
        string stringBeforeChar1 = "";
        string stringAfterChar1 = "";
        int vtype = 0;
        int finyid = 0;
        string date1 = "";
        string date2 = "";
        string customercondition = "";
        string costcentercondition = "";
        int vindex = 0;
        string vno = "";
        int fid = 0;
        string cusname = "";

        DataTable dtstock1 = new DataTable();
        int startflg = 0;
        int lastpage = 0;
        int endflg = 0;
        int prevpage = 0;
        int dblclickflg = -1;
        int dbclkindex = -1;
        bool dblclick = false;
        String decimalzero = "00";

        int finid = 0;

        int fvchindex = 0;

        String fvoucherno = "";

        int drow = 0;
        int prod = 0;
        int warh = 0;

        String fromdate = "";
        String todate = "";
        String dateformat = "";
        String customer_Name = "";
        String costcenter_Name = "";

        int customer_id = 0;
        int costcenter_id = 0;

        public frm_customerLedger(Label findt, string x)
        {
            InitializeComponent();

            voucherflg = x;

            vtype = Convert.ToInt32(voucherflg);
            findte = findt.Text;
            // settingqury = mainqury;

            string todt = findte.Substring(findte.IndexOf("-") + 1);
            string todt1 = todt.Substring(todt.IndexOf(" ") + 1);
            stringAfterChar1 = todt1.Substring(todt1.IndexOf("(") + 1);

            stringBeforeChar1 = stringAfterChar1.Substring(0, stringAfterChar1.IndexOf(")"));

            string stringAfterChar = findte.Substring(findte.IndexOf("(") + 1);


            stringBeforeChar = stringAfterChar.Substring(0, stringAfterChar.IndexOf(")"));
        }

        private void frm_customerLedger_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = true;


            // cmb_customer.MaxDropDownItems = 10;
            //cmb_costcenter.MaxDropDownItems = 10;
            CusBage.LoadCustomermasterSITS(cmb_customer);
            CusBage.LoadcostcenterSITS(cmb_costcenter);
            cmb_dtformat.SelectedIndex = 0;

        }

        private void gridviewload()
        {

            DateTime dtime = new DateTime();
            DateTime dtime2 = new DateTime();
            costcentercondition = "";
            customercondition = "";
            int costcenternameparentid = 0;
            int costcenternamegrouid = 0;
            dtime = dt_frmdt.Value.Date;
            dtime2 = dt_todate.Value.Date;
            date1 = dtime.ToString("yyyy-MM-dd");
            date2 = dtime2.ToString("yyyy-MM-dd");
            int parentid = 0;
            int grouid = 0;




            if (cmb_customer.SelectedIndex != 0)
            {
                string wmid = cmb_customer.SelectedValue.ToString();
                if (wmid != "")
                {





                    // table.Clear();

                    var cname = cmb_customer.SelectedItem;
                    DataRowView selectedRow = cmb_customer.SelectedItem as DataRowView;

                    if (selectedRow != null)
                    {

                        cname = selectedRow["Name"];
                        cusname = cname.ToString();
                    }

                    string group = CusBage.parentcustomername(cname.ToString());

                    string[] parts = group.Split(',');
                    int cn = parts.Count();
                    for (int i = 0; i < cn; i++)
                    {
                        if (i == 0)
                        {
                            grouid = Convert.ToInt32(parts[i].ToString());


                        }
                        else
                        {
                            parentid = Convert.ToInt32(parts[i].ToString());
                        }

                    }


                }
            }

            if (cmb_costcenter.SelectedIndex != 0)
            {

                var costcentername = cmb_costcenter.SelectedItem;
                DataRowView costcenternameselectedRow = cmb_costcenter.SelectedItem as DataRowView;

                if (costcenternameselectedRow != null)
                {

                    costcentername = costcenternameselectedRow["Name"];
                }

                string costcenternamegroup = CusBage.parentcostcentername(costcentername.ToString());

                string[] costcenternameparts = costcenternamegroup.Split(',');
                int costcenternamecn = costcenternameparts.Count();
                for (int i = 0; i < costcenternamecn; i++)
                {
                    if (i == 0)
                    {
                        costcenternamegrouid = Convert.ToInt32(costcenternameparts[i].ToString());


                    }
                    else
                    {
                        costcenternameparentid = Convert.ToInt32(costcenternameparts[i].ToString());
                    }

                }

            }


            if (grouid == 1)
            {
                customercondition = CusBage.childget(parentid);

                if (customercondition != "")
                {
                    customercondition = customercondition.Substring(0, customercondition.LastIndexOf(","));
                }
                else if (customercondition == "")
                {
                    dgv_customerledger.DataSource = null;

                    dgv_customerledger.Rows.Clear();
                    return;
                }
            }
            else if (cmb_customer.SelectedIndex > 0)
            {
                string wmid = cmb_customer.SelectedValue.ToString();
                if (wmid != "" && cmb_customer.SelectedIndex > 0)
                {
                    DataTable table = new DataTable();
                    table = CusBage.LoadChainGroupForReport(wmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                    int co = table.Rows.Count;
                    DataRow row = table.Rows[0];
                    string s = row["fMasterId"].ToString();

                    if (s != "")
                    {
                        string[] separatorss = { "," };
                        String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int fs = strlistt.Count();

                        for (int c = 0; c < fs; c++)
                        {
                            customercondition += strlistt[c].ToString() + " ,";
                        }

                        customercondition = customercondition.Substring(0, customercondition.LastIndexOf(","));
                        // comb = condition;

                    }
                    else if (s == "")
                    {
                        customercondition = "";
                        //comb = condition;
                    }
                }
            }


            if (costcenternamegrouid == 1)
            {
                costcentercondition = CusBage.costcenterchildget(costcenternameparentid);
                if (costcentercondition != "")
                {
                    costcentercondition = costcentercondition.Substring(0, costcentercondition.LastIndexOf(","));
                }
                else if (costcentercondition == "")
                {
                    dgv_customerledger.DataSource = null;

                    dgv_customerledger.Rows.Clear();
                    return;
                }
            }
            else if (cmb_costcenter.SelectedIndex > 0)
            {


                costcentercondition = "";




             
                string wmid1 = cmb_costcenter.SelectedValue.ToString();
                if (wmid1 != "")
                {
                    DataTable table1 = new DataTable();




                    table1.Clear();

                    table1 = icommon.LoadChainGroupForReport(wmid1, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");

                    int co = table1.Rows.Count;
                    DataRow row = table1.Rows[0];
                    string s = row["fMasterId"].ToString();

                    if (s != "")
                    {
                        string[] separatorss = { "," };
                        String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int fs = strlistt.Count();

                        for (int c = 0; c < fs; c++)
                        {
                            costcentercondition += strlistt[c].ToString() + ",";
                        }

                        costcentercondition = costcentercondition.Substring(0, costcentercondition.LastIndexOf(","));
                        // comb = costcentercondition;
                    }

                    else if (s == "")
                    {
                        costcentercondition = "";
                        // comb = condition;
                    }
                }




            }






            CusBage.bilwiseageing(dgv_customerledger, date1, date2, customercondition, costcentercondition);


        }

        private void cmb_dtformat_SelectedIndexChanged(object sender, EventArgs e)
        {
            flag = 1;

            if (cmb_dtformat.SelectedItem != "Date range")
            {
                dt_frmdt.Enabled = false;
                dt_todate.Enabled = false;

                if (cmb_dtformat.SelectedItem == "Current month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime firstDay = today.AddDays(-today.Day + 1);
                    DateTime lastDay = today.AddDays(-today.Day + 1).AddMonths(1).AddDays(-1);
                    // string firstdy = firstDay.ToString("dd/MM/yyyy");
                    // string lastdy = lastDay.ToString("dd/MM/yyyy");
                    dt_frmdt.Value = firstDay;
                    dt_todate.Value = lastDay;
                    //return;

                }

                else if (cmb_dtformat.SelectedItem == "Today" || cmb_dtformat.SelectedItem == "As on date ")
                {
                    if (cmb_dtformat.SelectedItem == "As on date ")
                    {
                        // Form frm = new frm_Financialyearmaster(String mid,String seqid);
                        DateTime finyear = Convert.ToDateTime(stringBeforeChar);
                        var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);
                        dt_todate.Value = today;
                    }
                    else
                    {
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = today;
                        dt_todate.Value = today;
                        //return;

                    }




                }
                else if (cmb_dtformat.SelectedItem == "Previous month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime LastMonthLastDate = DateTime.Today.AddDays(0 - DateTime.Today.Day);
                    DateTime LastMonthFirstDate = LastMonthLastDate.AddDays(1 - LastMonthLastDate.Day);
                    // string lastmonfirstdy = LastMonthFirstDate.ToString("dd/MM/yyyy");
                    // string lastmonlastdy = LastMonthLastDate.ToString("dd/MM/yyyy");
                    dt_frmdt.Value = LastMonthFirstDate;
                    dt_todate.Value = LastMonthLastDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current week")
                {

                    DateTime today = DateTime.Now.Date;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime StartOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime EndOfLastWeek = StartOfWeek.AddDays(+6);
                    dt_frmdt.Value = StartOfWeek;
                    dt_todate.Value = EndOfLastWeek;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous week")
                {

                    DayOfWeek currentDay = DateTime.Now.DayOfWeek;
                   
                    DayOfWeek weekStart = DayOfWeek.Sunday; // or Sunday, or whenever
                    DateTime startingDate = DateTime.Today;

                    while (startingDate.DayOfWeek != weekStart)
                        startingDate = startingDate.AddDays(-1);

                    DateTime previousWeekStart = startingDate.AddDays(-7);
                    DateTime previousWeekEnd = startingDate.AddDays(-1);
                    dt_frmdt.Value = previousWeekStart;
                    dt_todate.Value = previousWeekEnd;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Current year")
                {

                    int currentyear = DateTime.Now.Year;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));

                    DateTime startDate = new DateTime(currentyear, 1, 1);
                    DateTime endDate = new DateTime(currentyear, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current Financial Year")
                {

                    int currentyear = DateTime.Now.Year;
                 
                    int previousdt = currentyear - 1;


                    DateTime startDate = new DateTime(previousdt, 4, 1);
                    DateTime endDate = new DateTime(previousdt + 1, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                   

                }
                else if (cmb_dtformat.SelectedItem == "Previous year")
                {

                    int currentyear = DateTime.Now.Year;
                    int previousdt = currentyear - 1;
              
                    DateTime startDate = new DateTime(previousdt, 1, 1);
                    DateTime endDate = new DateTime(previousdt, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Financial Year")
                {

                    int currentyear = DateTime.Now.Year;
                    int previousdt = currentyear - 2;
                 
                    DateTime startDate = new DateTime(previousdt, 4, 1);
                    DateTime endDate = new DateTime(previousdt + 1, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }

                else if (cmb_dtformat.SelectedItem == "Current Quarter")
                {

                    DateTime today = DateTime.Now.Date;

                    
                    int quarterNumber = (today.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(today.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);

                    dt_frmdt.Value = firstDayOfQuarter;
                    dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Quarter")
                {
                    DateTime today = DateTime.Now.Date;


                    //DateTime date = DateTime.Now;
                    DateTime firstDayOfQuarter;
                    DateTime lastDayOfQuarter;
                    int quarterNumber = (DateTime.Now.Month - 1) / 3 + 1;
                    if (quarterNumber == 1)
                    {
                        quarterNumber = 4;
                        firstDayOfQuarter = new DateTime(DateTime.Now.Year - 1, (quarterNumber - 1) * 3 + 1, 1);
                    }
                    else
                    {
                        quarterNumber--;
                        firstDayOfQuarter = new DateTime(DateTime.Now.Year, (quarterNumber - 1) * 3 + 1, 1);
                    }
                    lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    firstDayOfQuarter = firstDayOfQuarter.AddMonths(3 - 2).AddDays(-1);
                    var firstDayOfMonth = new DateTime(firstDayOfQuarter.Year, firstDayOfQuarter.Month, 1);
               
                    dt_frmdt.Value = firstDayOfMonth;
                    dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Yesterday")
                {

                    DateTime dtYesterday = DateTime.Now.Date.AddDays(-1);



                    dt_frmdt.Value = dtYesterday;
                    dt_todate.Value = dtYesterday;
                    //return;



                }


                if (dt_frmdt != null || dt_todate != null)
                {
                    //int a = 0;
                    DateTime dtime = new DateTime();
                    DateTime dtime2 = new DateTime();

                    dtime = dt_frmdt.Value.Date;
                    dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");
                    string date2 = dtime2.ToString("yyyy-MM-dd");

                }


            }
            else if (cmb_dtformat.SelectedItem == "Date range")
            {
                dt_frmdt.Enabled = true;
                dt_todate.Enabled = true;

              
                DateTime finyear = Convert.ToDateTime(stringBeforeChar);
                var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);
              




            }
          
        }

        private void dt_todate_Leave(object sender, EventArgs e)
        {
            if (dt_frmdt != null || dt_todate != null)
            {
                int a = 0;

               

                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                dtime2 = dt_todate.Value.Date;
              
            }
           
            dgv_customerledger.DataSource = null;

            dgv_customerledger.Rows.Clear();
           

            btn_sumbit.PerformClick();
        }

        private void btn_sumbit_Click(object sender, EventArgs e)
        {

            DateTime fdtime = new DateTime();
            DateTime tdtime2 = new DateTime();

            fdtime = dt_frmdt.Value.Date;
            tdtime2 = dt_todate.Value.Date;



            if (tdtime2 < fdtime)
            {
                MessageBox.Show("To Date Cannot Be Below From Date", "Manishee-" + lbl_customerledger.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            String fromdt = "";
            try
            {
                fromdt = dt_frmdt.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("From Date Error", "Manishee-" + lbl_customerledger.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            String todt = "";
            try
            {
                todt = dt_todate.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("To Date Error", "Manishee-" + lbl_customerledger.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }


            if (cmb_customer.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select Customer");

                return;
            }

            


            try
            {
               

                DataTable customerdt = new DataTable();
                DataTable costcenterdt = new DataTable();



                String cusmid = "";
                try
                {
                    cusmid = cmb_customer.SelectedValue.ToString();
                }
                catch
                {
                    MessageBox.Show("Customer Selection Error");

                    return;
                }


                


                

                    String costmid = "";
                    try
                    {
                       costmid = cmb_costcenter.SelectedValue.ToString();
                    }
                    catch
                    {

                        
                    }



                costcenterdt = icommon.LoadChainGroupForReport(costmid, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");//warehouse master
                
                


                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                Application.DoEvents();

                customerdt = icommon.LoadChainGroupForReport(cusmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");//product master


                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                String costcenter = "";
                String customer = "";
                String queryprdwh = ""; //query for sub total product and warehouse


                if (customerdt.Rows.Count > 0)
                {


                    for (int j = 0; j < customerdt.Rows.Count; j++)
                    {
                        String cusmmid = "";

                        cusmmid = customerdt.Rows[j]["fMasterId"].ToString();

                        customer = cusmmid;

                    }

                   
                    if (costcenterdt.Rows.Count > 0)
                        {

                            for (int i = 0; i < costcenterdt.Rows.Count; i++)
                            {
                                String costcmid = costcenterdt.Rows[i]["fMasterId"].ToString();

                                costcenter = costcmid;
                            }

                             
                        }
                        else
                        {

                          costcenter = "0";

                        }
                    

                }
                else
                {

                    MessageBox.Show("No child in customer", "Manishee-" + lbl_customerledger.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


               

                String query = "";

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                Application.DoEvents();

                try
                {

                    //query = @"DECLARE @StartDate DATE = '" + fromdt + "'; DECLARE @EndDate DATE = '" + todt + "'; DECLARE @AccIDsInput VARCHAR(MAX) = '" + customer + "'; DECLARE @CostIDsInput VARCHAR(MAX) = '" + costcenter + "'; CREATE TABLE #AccList (AccID INT PRIMARY KEY); INSERT INTO #AccList (AccID) SELECT TRY_CAST(TRIM(value) AS INT) FROM STRING_SPLIT(@AccIDsInput, ',') WHERE value IS NOT NULL AND TRIM(value) <> ''; CREATE TABLE #CostList (CostID INT PRIMARY KEY); INSERT INTO #CostList (CostID) SELECT TRY_CAST(TRIM(value) AS INT) FROM STRING_SPLIT(@CostIDsInput, ',') WHERE value IS NOT NULL AND TRIM(value) <> ''; WITH AccountBase AS (SELECT A.AccID AS TargetAccID, CM.fname AS CustomerName, D.fbid, D.fdate, D.fgross, D.fsuspendflg, D.fvchindex, D.fvoucherno, VT.fvoucherabr AS voucherabr, VT.InventorySign AS inventorysign, D.ffinid, OtherCM.fname AS Name, D.fdebitamount, D.fdebitacc, D.fcreditamount, D.fcreditacc, D.fcostcenter, D.fdebitamount AS NetAmt FROM fl_data D INNER JOIN #AccList A ON D.fdebitacc = A.AccID LEFT JOIN fl_customermaster CM ON CM.fmasterid = A.AccID LEFT JOIN fl_vouchertypes VT ON VT.fvouchertype = D.fvchindex LEFT JOIN fl_customermaster OtherCM ON OtherCM.fmasterid = D.fcreditacc WHERE D.fsuspendflg = 0 AND (EXISTS (SELECT 1 FROM #CostList C WHERE C.CostID = D.fcostcenter) OR NOT EXISTS (SELECT 1 FROM #CostList)) UNION ALL SELECT A.AccID AS TargetAccID, CM.fname AS CustomerName, D.fbid, D.fdate, D.fgross, D.fsuspendflg, D.fvchindex, D.fvoucherno, VT.fvoucherabr AS voucherabr, VT.InventorySign AS inventorysign, D.ffinid, OtherCM.fname AS Name, D.fdebitamount, D.fdebitacc, D.fcreditamount, D.fcreditacc, D.fcostcenter, D.fcreditamount AS NetAmt FROM fl_data D INNER JOIN #AccList A ON D.fcreditacc = A.AccID LEFT JOIN fl_customermaster CM ON CM.fmasterid = A.AccID LEFT JOIN fl_vouchertypes VT ON VT.fvouchertype = D.fvchindex LEFT JOIN fl_customermaster OtherCM ON OtherCM.fmasterid = D.fdebitacc WHERE D.fsuspendflg = 0 AND D.fdebitacc <> A.AccID AND (EXISTS (SELECT 1 FROM #CostList C WHERE C.CostID = D.fcostcenter) OR NOT EXISTS (SELECT 1 FROM #CostList))), CombinedLedger AS (SELECT A.TargetAccID, A.CustomerName, CONVERT(VARCHAR, @StartDate, 103) AS Date, CAST(@StartDate AS DATETIME) AS RawDate, 'Opening Balance' AS DocumentNo, A.CustomerName AS Name, ISNULL(OB.DebitAmount, 0) AS DebitAmount, ISNULL(OB.CreditAmount, 0) AS CreditAmount, CAST(NULL AS INT) AS vindex, CAST(NULL AS VARCHAR(20)) AS vno, OB.finid, OB.bid, A.TargetAccID AS debitacc, 0 AS SortOrder FROM (SELECT DISTINCT TargetAccID, CustomerName FROM AccountBase) A OUTER APPLY (SELECT SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) AS DebitAmount, SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) AS CreditAmount, MAX(ffinid) AS finid, MAX(fbid) AS bid FROM AccountBase B WHERE B.TargetAccID = A.TargetAccID AND B.fdate < @StartDate) OB UNION ALL SELECT TargetAccID, CustomerName, CONVERT(VARCHAR, fdate, 103) AS Date, fdate AS RawDate, voucherabr AS DocumentNo, Name, SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) AS DebitAmount, SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) AS CreditAmount, fvchindex AS vindex, fvoucherno AS vno, ffinid AS finid, fbid AS bid, fdebitacc AS debitacc, 1 AS SortOrder FROM AccountBase WHERE fdate >= @StartDate AND fdate <= @EndDate GROUP BY TargetAccID, CustomerName, fdate, voucherabr, Name, fvchindex, fvoucherno, ffinid, fbid, fdebitacc HAVING SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) <> 0 OR SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) <> 0), FilteredLedger AS (SELECT cl.* FROM CombinedLedger cl WHERE cl.TargetAccID IN (SELECT TargetAccID FROM CombinedLedger GROUP BY TargetAccID HAVING SUM(CASE WHEN SortOrder = 0 AND DebitAmount = 0 AND CreditAmount = 0 THEN 0 ELSE 1 END) > 0)), RunningBalanceCalc AS (SELECT TargetAccID, CustomerName, Date, RawDate, DocumentNo, Name, DebitAmount, CreditAmount, SUM(DebitAmount - CreditAmount) OVER (PARTITION BY TargetAccID ORDER BY SortOrder, RawDate, vno ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS CalcBalance, vindex, vno, finid, bid, debitacc, SortOrder FROM FilteredLedger), DetailAndTotals AS (SELECT TargetAccID, CustomerName, '' AS Date, CAST('1900-01-01' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, '' AS DebitAmount, '' AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, -1 AS SortOrder FROM (SELECT DISTINCT TargetAccID, CustomerName FROM RunningBalanceCalc) HB UNION ALL SELECT TargetAccID, CASE WHEN SortOrder = 0 THEN '' ELSE CustomerName END AS CustomerName, CASE WHEN SortOrder = 0 THEN '' ELSE Date END AS Date, RawDate, DocumentNo, CASE WHEN SortOrder = 0 THEN '' ELSE Name END AS Name, CAST(DebitAmount AS VARCHAR(30)) AS DebitAmount, CAST(CreditAmount AS VARCHAR(30)) AS CreditAmount, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(CalcBalance AS VARCHAR(30)) END AS Balance, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(vindex AS VARCHAR(20)) END AS vindex, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(vno AS VARCHAR(20)) END AS vno, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(finid AS VARCHAR(20)) END AS finid, CAST(bid AS VARCHAR(20)) AS bid, SortOrder FROM RunningBalanceCalc UNION ALL SELECT TargetAccID, '' AS CustomerName, 'Total' AS Date, CAST('9999-12-31' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, CASE WHEN SUM(DebitAmount) = 0 THEN '' ELSE CAST(SUM(DebitAmount) AS VARCHAR(30)) END AS DebitAmount, CASE WHEN SUM(CreditAmount) = 0 THEN '' ELSE CAST(SUM(CreditAmount) AS VARCHAR(30)) END AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, 2 AS SortOrder FROM RunningBalanceCalc GROUP BY TargetAccID UNION ALL SELECT 999999 AS TargetAccID, '' AS CustomerName, 'Total' AS Date, CAST('9999-12-31' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, CASE WHEN SUM(DebitAmount) = 0 THEN '' ELSE CAST(SUM(DebitAmount) AS VARCHAR(30)) END AS DebitAmount, CASE WHEN SUM(CreditAmount) = 0 THEN '' ELSE CAST(SUM(CreditAmount) AS VARCHAR(30)) END AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, 3 AS SortOrder FROM RunningBalanceCalc HAVING COUNT(*) > 0) SELECT Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, SortOrder as row FROM DetailAndTotals WHERE (SortOrder = -1 OR SortOrder = 2 OR SortOrder = 3 OR DebitAmount <> '' OR CreditAmount <> '') ORDER BY TargetAccID, SortOrder, RawDate, vno; DROP TABLE #AccList; DROP TABLE #CostList;";

                    query = @"DECLARE @StartDate DATE = '" + fromdt + "'; DECLARE @EndDate DATE = '" + todt + "'; DECLARE @AccIDsInput VARCHAR(MAX) = '" + customer + "'; DECLARE @CostIDsInput VARCHAR(MAX) = '" + costcenter + "'; CREATE TABLE #AccList (AccID INT PRIMARY KEY); INSERT INTO #AccList (AccID) SELECT TRY_CAST(TRIM(value) AS INT) FROM STRING_SPLIT(@AccIDsInput, ',') WHERE value IS NOT NULL AND TRIM(value) <> ''; CREATE TABLE #CostList (CostID INT PRIMARY KEY); INSERT INTO #CostList (CostID) SELECT TRY_CAST(TRIM(value) AS INT) FROM STRING_SPLIT(@CostIDsInput, ',') WHERE value IS NOT NULL AND TRIM(value) <> ''; WITH AccountBase AS (SELECT A.AccID AS TargetAccID, CM.fname AS CustomerName, D.fbid, D.fdate, D.fgross, D.fsuspendflg, D.fvchindex, D.fvoucherno, VT.fvoucherabr AS voucherabr, VT.InventorySign AS inventorysign, D.ffinid, OtherCM.fname AS Name, D.fdebitamount, D.fdebitacc, D.fcreditamount, D.fcreditacc, D.fcostcenter, CMCC.fname AS CostCenterName, D.fdebitamount AS NetAmt FROM fl_data D INNER JOIN #AccList A ON D.fdebitacc = A.AccID LEFT JOIN fl_customermaster CM ON CM.fmasterid = A.AccID LEFT JOIN fl_vouchertypes VT ON VT.fvouchertype = D.fvchindex LEFT JOIN fl_customermaster OtherCM ON OtherCM.fmasterid = D.fcreditacc LEFT JOIN fl_customermaster CMCC ON CMCC.fmasterid = D.fcostcenter WHERE D.fsuspendflg = 0 AND (EXISTS (SELECT 1 FROM #CostList C WHERE C.CostID = D.fcostcenter) OR NOT EXISTS (SELECT 1 FROM #CostList)) UNION ALL SELECT A.AccID AS TargetAccID, CM.fname AS CustomerName, D.fbid, D.fdate, D.fgross, D.fsuspendflg, D.fvchindex, D.fvoucherno, VT.fvoucherabr AS voucherabr, VT.InventorySign AS inventorysign, D.ffinid, OtherCM.fname AS Name, D.fdebitamount, D.fdebitacc, D.fcreditamount, D.fcreditacc, D.fcostcenter, CMCC.fname AS CostCenterName, D.fcreditamount AS NetAmt FROM fl_data D INNER JOIN #AccList A ON D.fcreditacc = A.AccID LEFT JOIN fl_customermaster CM ON CM.fmasterid = A.AccID LEFT JOIN fl_vouchertypes VT ON VT.fvouchertype = D.fvchindex LEFT JOIN fl_customermaster OtherCM ON OtherCM.fmasterid = D.fdebitacc LEFT JOIN fl_customermaster CMCC ON CMCC.fmasterid = D.fcostcenter WHERE D.fsuspendflg = 0 AND D.fdebitacc <> A.AccID AND (EXISTS (SELECT 1 FROM #CostList C WHERE C.CostID = D.fcostcenter) OR NOT EXISTS (SELECT 1 FROM #CostList))), CombinedLedger AS (SELECT A.TargetAccID, A.CustomerName, CONVERT(VARCHAR, @StartDate, 103) AS Date, CAST(@StartDate AS DATETIME) AS RawDate, 'Opening Balance' AS DocumentNo, A.CustomerName AS Name, CAST('' AS VARCHAR(100)) AS CostCenterName, ISNULL(OB.DebitAmount, 0) AS DebitAmount, ISNULL(OB.CreditAmount, 0) AS CreditAmount, CAST(NULL AS INT) AS vindex, CAST(NULL AS VARCHAR(20)) AS vno, OB.finid, OB.bid, A.TargetAccID AS debitacc, 0 AS SortOrder FROM (SELECT DISTINCT TargetAccID, CustomerName FROM AccountBase) A OUTER APPLY (SELECT SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) AS DebitAmount, SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) AS CreditAmount, MAX(ffinid) AS finid, MAX(fbid) AS bid FROM AccountBase B WHERE B.TargetAccID = A.TargetAccID AND B.fdate < @StartDate) OB WHERE (ISNULL(OB.DebitAmount, 0) <> 0 OR ISNULL(OB.CreditAmount, 0) <> 0) UNION ALL SELECT TargetAccID, CustomerName, CONVERT(VARCHAR, fdate, 103) AS Date, fdate AS RawDate, voucherabr AS DocumentNo, Name, ISNULL(CostCenterName, '') AS CostCenterName, SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) AS DebitAmount, SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) AS CreditAmount, fvchindex AS vindex, fvoucherno AS vno, ffinid AS finid, fbid AS bid, fdebitacc AS debitacc, 1 AS SortOrder FROM AccountBase WHERE fdate >= @StartDate AND fdate <= @EndDate GROUP BY TargetAccID, CustomerName, fdate, voucherabr, Name, CostCenterName, fvchindex, fvoucherno, ffinid, fbid, fdebitacc HAVING SUM(CASE WHEN NetAmt < 0 THEN NetAmt ELSE 0 END) <> 0 OR SUM(CASE WHEN NetAmt > 0 THEN NetAmt ELSE 0 END) <> 0), FilteredLedger AS (SELECT cl.* FROM CombinedLedger cl WHERE cl.TargetAccID IN (SELECT TargetAccID FROM CombinedLedger GROUP BY TargetAccID HAVING SUM(CASE WHEN SortOrder = 0 AND DebitAmount = 0 AND CreditAmount = 0 THEN 0 ELSE 1 END) > 0)), RunningBalanceCalc AS (SELECT TargetAccID, CustomerName, Date, RawDate, DocumentNo, Name, CostCenterName, DebitAmount, CreditAmount, SUM(DebitAmount - CreditAmount) OVER (PARTITION BY TargetAccID ORDER BY SortOrder, RawDate, vno ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS CalcBalance, vindex, vno, finid, bid, debitacc, SortOrder FROM FilteredLedger), DetailAndTotals AS (SELECT TargetAccID, CustomerName, '' AS Date, CAST('1900-01-01' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, '' AS CostCenterName, '' AS DebitAmount, '' AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, -1 AS SortOrder FROM (SELECT DISTINCT TargetAccID, CustomerName FROM RunningBalanceCalc) HB UNION ALL SELECT TargetAccID, CASE WHEN SortOrder = 0 THEN '' ELSE CustomerName END AS CustomerName, CASE WHEN SortOrder = 0 THEN '' ELSE Date END AS Date, RawDate, DocumentNo, CASE WHEN SortOrder = 0 THEN '' ELSE Name END AS Name, CASE WHEN SortOrder = 0 THEN '' ELSE CostCenterName END AS CostCenterName, CAST(DebitAmount AS VARCHAR(30)) AS DebitAmount, CAST(CreditAmount AS VARCHAR(30)) AS CreditAmount, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(CalcBalance AS VARCHAR(30)) END AS Balance, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(vindex AS VARCHAR(20)) END AS vindex, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(vno AS VARCHAR(20)) END AS vno, CASE WHEN SortOrder = 0 THEN '' ELSE CAST(finid AS VARCHAR(20)) END AS finid, CAST(bid AS VARCHAR(20)) AS bid, SortOrder FROM RunningBalanceCalc UNION ALL SELECT TargetAccID, '' AS CustomerName, 'Total' AS Date, CAST('9999-12-31' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, '' AS CostCenterName, CASE WHEN SUM(DebitAmount) = 0 THEN '' ELSE CAST(SUM(DebitAmount) AS VARCHAR(30)) END AS DebitAmount, CASE WHEN SUM(CreditAmount) = 0 THEN '' ELSE CAST(SUM(CreditAmount) AS VARCHAR(30)) END AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, 2 AS SortOrder FROM RunningBalanceCalc GROUP BY TargetAccID UNION ALL SELECT 999999 AS TargetAccID, '' AS CustomerName, 'Total' AS Date, CAST('9999-12-31' AS DATETIME) AS RawDate, '' AS DocumentNo, '' AS Name, '' AS CostCenterName, CASE WHEN SUM(DebitAmount) = 0 THEN '' ELSE CAST(SUM(DebitAmount) AS VARCHAR(30)) END AS DebitAmount, CASE WHEN SUM(CreditAmount) = 0 THEN '' ELSE CAST(SUM(CreditAmount) AS VARCHAR(30)) END AS CreditAmount, '' AS Balance, '' AS vindex, '' AS vno, '' AS finid, '' AS bid, 3 AS SortOrder FROM RunningBalanceCalc HAVING COUNT(*) > 0) SELECT Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, SortOrder as row, CostCenterName as CostCenter FROM DetailAndTotals WHERE (SortOrder = -1 OR SortOrder = 2 OR SortOrder = 3 OR DebitAmount <> '' OR CreditAmount <> '') ORDER BY TargetAccID, SortOrder, RawDate, vno; DROP TABLE #AccList; DROP TABLE #CostList;";

                }
                finally
                {
                    pictureBoxLoading.Visible = false;
                    this.Cursor = Cursors.Default;
                }



                dtstock1 = icommon.LoadStockLedger(query);

                

                if (dtstock1.Rows.Count > 0)
                {
                    startflg = 0;

                    prevpage = 0;

                    dgv_customerledger.Rows.Clear();

                    dgv_customerledger.Columns.Clear();

                    //stocklg.Clear();

                    for (int j = 0; j < dtstock1.Columns.Count; j++)
                    {

                        String colname = dtstock1.Columns[j].ColumnName;

                        dgv_customerledger.Columns.Add(colname, colname);

                        dgv_customerledger.Columns["" + colname + ""].SortMode = DataGridViewColumnSortMode.NotSortable;


                        //if (fstocktype == 1)
                        //{

                            if ((colname == "row") || (colname == "vno") || (colname == "finid") || (colname == "vindex") || (colname == "bid"))
                            {
                                dgv_customerledger.Columns["" + colname + ""].Visible = false;
                            }

                            

                            if (colname == "Date")
                            {
                                dgv_customerledger.Columns["" + colname + ""].Width = 100;
                            }

                            if ((colname == "DocumentNo"))
                            {

                                dgv_customerledger.Columns["" + colname + ""].Width = 150;
                            }

                        if (colname == "Name")
                        {
                            dgv_customerledger.Columns["" + colname + ""].Width = 300;
                        }

                        if ((colname == "CustomerName"))
                        {

                            dgv_customerledger.Columns["" + colname + ""].Width = 300;
                        }

                        if ((colname == "DebitAmount"))
                            {
                            dgv_customerledger.Columns["" + colname + ""].Width = 110;

                            dgv_customerledger.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            if ((colname == "CreditAmount"))
                            {
                            dgv_customerledger.Columns["" + colname + ""].Width = 110;

                            dgv_customerledger.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            if ((colname == "Balance"))
                            {
                               dgv_customerledger.Columns["" + colname + ""].Width = 130;
                               dgv_customerledger.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        if ((colname == "CostCenterName"))
                        {
                            dgv_customerledger.Columns["" + colname + ""].Width = 140;
                            
                        }

                        /*if ((colname == "balance"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Balance Qty";



                            dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        }
                        if ((colname == "balvalue"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Balance Value";



                            dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        if ((colname == "voucher"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Voucher";

                            dgv_repsetting.Columns["" + colname + ""].Width = 200;
                        }

                        if ((colname == "voucherno"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Voucher No";

                            dgv_repsetting.Columns["" + colname + ""].Width = 200;
                        }
                        if ((colname == "warehouse"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Warehouse";

                            dgv_repsetting.Columns["" + colname + ""].Width = 120;
                        }
                        if ((colname == "Avg_rate"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Avg Rate";

                            dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }

                        if ((colname == "fserialnoid"))
                        {
                            dgv_repsetting.Columns["" + colname + ""].HeaderText = "Serial No";

                        }*/
                        //}
                        /*else if (fstocktype == 2)
                        {

                            if (wflg == 0)
                            {
                                if ((colname == "Warehousename"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].Visible = false;
                                }
                            }

                            if ((colname == "Opening_qty"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Opening Qty";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


                            }
                            if ((colname == "Opening_value"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Opening Value";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            if ((colname == "balance_qty"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Balance Qty";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            }
                            if ((colname == "balance_value"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Balance Value";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            if ((colname == "received_qty"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Received Qty";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            }
                            if ((colname == "received_value"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Received Value";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if ((colname == "Issued_qty"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Issued Qty";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            }
                            if ((colname == "Issued_value"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Issued Value";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }


                            if ((colname == "Avg_rate"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Avg Rate";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                                dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }

                            if ((colname == "Sno"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "SNo";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            }
                            if ((colname == "Warehousename"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Warehouse";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            }

                            if ((colname == "ProductName"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Product Name";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            }
                            if ((colname == "Productcode"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Product Code";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            }
                            if ((colname == "Groupname"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Group Name";

                                dgv_repsetting.Columns["" + colname + ""].Width = 100;

                            }

                            if ((colname == "fserialnoid"))
                            {
                                dgv_repsetting.Columns["" + colname + ""].HeaderText = "Serial No";

                            }
                        }*/

                    }


                    dblclickflg = -1;

                    int dblflg = 0;



                    if (dblclick == true)//to find what row selected to change.
                    {

                        if (dblclickflg == -1)
                        {
                            Double qutts = 0;
                            int qutt = 0;

                            qutts = Convert.ToDouble(dtstock1.Rows.Count) / 24;

                            qutt = dtstock1.Rows.Count / 24;

                            qutts = qutts - qutt;

                            if (qutts != 0)
                            {
                                qutt = qutt + 1;
                            }

                            int rowfind = 0;

                            rowfind = int.Parse(lbl_totapage.Text);

                            if (rowfind == qutt)
                            {
                                lbl_totapage.Text = qutt.ToString();

                                if (qutt == 1)
                                {
                                    dblflg = 0;
                                }
                                else
                                {
                                    dblflg = 1;
                                }

                                rowfind = rowfind * 24;

                                startflg = rowfind - 24;

                                dblclickflg = -2;

                            }
                            else if (rowfind < qutt)
                            {

                                lbl_totapage.Text = rowfind.ToString();

                                if (rowfind == 1)
                                {
                                    dblflg = 0;
                                }
                                else
                                {
                                    dblflg = 1;
                                }

                                qutt = rowfind * 24;

                                startflg = qutt - 24;

                                dblclickflg = -2;
                            }
                            else
                            {
                                lbl_totapage.Text = qutt.ToString();

                                if (qutt == 1)
                                {
                                    dblflg = 0;
                                }
                                else
                                {
                                    dblflg = 1;
                                }

                                qutt = qutt * 24;

                                startflg = qutt - 24;

                                dblclickflg = -2;

                            }

                        }
                    }



                    int totcnt = dtstock1.Rows.Count;

                    btn_srt.Enabled = false;
                    btn_prev.Enabled = false;

                    if (totcnt <= 24)
                    {
                        btn_next.Enabled = false;
                        btn_end.Enabled = false;
                    }
                    else
                    {
                        btn_next.Enabled = true;
                        btn_end.Enabled = true;
                    }

                    if (dblflg == 1)
                    {
                        btn_next.PerformClick();

                        return;
                    }

                    for (int j = 0; j < dtstock1.Rows.Count; j++)
                    {

                        //if (fstocktype == 1)
                        //{



                            String rowid = dtstock1.Rows[j]["row"].ToString();

                            String date = dtstock1.Rows[j]["Date"].ToString();

                            var row = new DataGridViewRow();

                            dgv_customerledger.Rows.Add(row);

                            if ((rowid == "-1") || (rowid == "2") || (rowid == "3"))
                            {

                              dgv_customerledger.Rows[j].Selected = false;


                              dgv_customerledger.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            }

                            /*if (date == "Sub Total")
                            {

                                dgv_repsetting.Rows[j].Selected = false;



                                dgv_repsetting.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            }*/




                            for (int k = 0; k < dtstock1.Columns.Count; k++)
                            {
                                String colname = dtstock1.Columns[k].ColumnName;


                                String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                                if ((colname == "DebitAmount") || (colname == "CreditAmount") || (colname == "Balance"))
                                {

                                    if (rowid != "-1")
                                    {
                                    /*if (date == "Sub Total")
                                    {
                                        if ((colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                        {
                                            data = "";
                                        }
                                        else
                                        {
                                            data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                        }
                                    }
                                    else
                                    {
                                        data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }*/

                                    data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }
                                    /*else
                                    {
                                        data = "";
                                    }*/
                                }


                            dgv_customerledger.Rows[j].Cells["" + colname + ""].Value = data;




                            }


                            lbl_totapage.Text = "1";


                        //}


                        /*else if (fstocktype == 2)
                        {

                            var row = new DataGridViewRow();

                            dgv_repsetting.Rows.Add(row);


                            for (int k = 0; k < dtstock1.Columns.Count; k++)
                            {
                                String colname = dtstock1.Columns[k].ColumnName;


                                String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                                if ((colname == "Opening_qty") || (colname == "Opening_value") || (colname == "balance_qty") || (colname == "balance_value") || (colname == "received_qty") || (colname == "received_value") || (colname == "Issued_qty") || (colname == "Issued_value") || (colname == "Avg_rate"))
                                {

                                    data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                }


                                dgv_repsetting.Rows[j].Cells["" + colname + ""].Value = data;




                            }

                        }*/




                        if (j == 23)
                        {
                            btn_srt.Enabled = false;

                            btn_prev.Enabled = false;

                            startflg = j + 1;

                            break;
                        }



                    }


                    if (dblclick == true)
                    {

                        if (dblclickflg == -2)
                        {

                            if ((dgv_customerledger.Rows.Count) < dbclkindex)
                            {
                                try
                                {
                                    dgv_customerledger.Rows[dgv_customerledger.Rows.Count].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else if ((dgv_customerledger.Rows.Count) == dbclkindex)
                            {
                                try
                                {
                                    dgv_customerledger.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else
                            {
                                try
                                {
                                    dgv_customerledger.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }



                        }
                    }


                    customer_Name = cmb_customer.Text;
                    costcenter_Name = cmb_costcenter.Text;

                    

                    customer_id = int.Parse(cmb_customer.SelectedValue.ToString());

                    

                    if (costcenter_Name != "")
                    {

                        costcenter_id = int.Parse(cmb_costcenter.SelectedValue.ToString());
                    }

                    fromdate = dt_frmdt.Value.ToString("yyyy-MM-dd");
                    todate = dt_todate.Value.ToString("yyyy-MM-dd");
                    dateformat = cmb_dtformat.Text;

                }
                else
                {
                    try
                    {
                        dgv_customerledger.Rows.Clear();

                        dgv_customerledger.Columns.Clear();
                    }
                    catch
                    {

                    }

                   /* lbl_product_select.Text = "";
                    lbl_warehouse_select.Text = "";*/

                    btn_next.Enabled = false;
                    btn_end.Enabled = false;

                    btn_srt.Enabled = false;
                    btn_prev.Enabled = false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

                dblclick = false;
            }




            //
            



            //

            /*gridviewload();


            if (dgv_customerledger.Rows.Count < 22)
            {

                CalculateTotalPages();
                if (totalPages > 0)
                {
                    currentPageIndex = 0;
                    LoadPage();
                    UpdateButtonStates();
                }
                //gridviewload();
                btn_srt.Enabled = false;
                btn_next.Enabled = false;
                btn_end.Enabled = false;
                btn_prev.Enabled = false;

            }
            else
            {

                btn_srt.Enabled = true;
                btn_next.Enabled = true;
                btn_end.Enabled = true;
                btn_prev.Enabled = true;

            }
            btn_srt.PerformClick();*/
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            /*int count1 = 0;




            dgv.DataSource = null;
            dgv.Rows.Clear();
            if (dt_frmdt != null && dt_todate != null)
            {
                DateTime dtime = dt_frmdt.Value.Date;
                DateTime dtime2 = dt_todate.Value.Date;
                string date1 = dtime.ToString("yyyy-MM-dd");
                string date2 = dtime2.ToString("yyyy-MM-dd");
                string d = "From " + date1 + "   To " + date2;
                DataTable dt = CusBage.bilwiseageing(dgv, date1, date2, customercondition, costcentercondition);
                int dgvcount = dgv.Rows.Count;
                Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);
                Microsoft.Office.Interop.Excel._Worksheet worksheet = workbook.ActiveSheet;
                worksheet.Name = "CustomerBilwiseAgeing";
                SaveFileDialog sfd = new SaveFileDialog
                {
                    InitialDirectory = @"C:\",
                    Filter = "Excel (.xlsx)|*.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {


                    // Company details
                    string comdet = CusBage.comdetaile();
                    string[] separators = { "," };
                    String[] strlist = comdet.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    string comname = strlist.Length > 0 ? strlist[0] : "";
                    string add = strlist.Length > 1 ? strlist[1] : "";
                    string mob = strlist.Length > 2 ? strlist[2] : "";

                    worksheet.Cells[1, 4] = comname;
                    worksheet.Cells[1, 4].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[1, 4].Font.Bold = true;
                    worksheet.Cells[1, 4].Font.Size = 12;

                    worksheet.Cells[2, 4] = add + "     " + mob;
                    worksheet.Cells[2, 4].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    worksheet.Cells[3, 4] = "Customer Billwise Ageing Report";
                    worksheet.Cells[3, 4].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[3, 4].Font.Bold = true;
                    worksheet.Cells[3, 4].Font.Size = 12;

                    worksheet.Cells[4, 4] = d;
                    worksheet.Cells[4, 4].Font.Bold = true;
                    worksheet.Cells[4, 4].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    // Add column headers (ensure headers are added)
                    for (int i = 2; i <= 8; i++)
                    {
                        Excel.Range headerCell = worksheet.Cells[6, i-1]; // Start at row 6 and offset by 4 columns
                        headerCell.Value = dt.Columns[i - 1].ColumnName;
                        headerCell.Font.Bold = true;
                        headerCell.Font.Size = 12;
                        headerCell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    }

                    count1 = 6;  // Start inserting data from row 6




                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        bool isSubTotalRow = false;

                        for (int j = 0; j < 7; j++)
                        {
                            string cellValue = dt.Rows[i][j].ToString();

                            var fircol = dt.Rows[i][0];
                            if (j > 0)
                            {
                                worksheet.Cells[i + 7, j + 1] = cellValue;
                            }
                           
                                if (fircol == null || string.IsNullOrEmpty(fircol.ToString()) && j==0)
                                {
                                    isSubTotalRow = true;
                                }
                           
                        }

                        // If the row is a "Sub Total" row, apply bold formatting to the entire row
                        if (isSubTotalRow)
                        {
                            Excel.Range rowRange = worksheet.Rows[i + 7]; // Adjust for correct row index
                            rowRange.Font.Bold = true;
                            worksheet.Cells[i + 7, 4].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                        }
                    }


                    // Add the rows starting after the empty columns
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < 7; j++)
                        {
                            
                            int k = j + 1;
                            string columnName = dt.Columns[j].ColumnName;

                           


                            if (k == 5 || k ==6  || k == 7)
                            {
                                worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                            }
                           
                            else
                            {
                                string row = dt.Rows[i][0].ToString();

                                string val = dt.Rows[i][4].ToString();

                                if (row == "" && val != "")
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                }

                                else
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                                }
                            }



                            string value = dt.Rows[i][k].ToString();


                            //if (redbtn_voucherwise.Checked == true)
                            //{
                            DateTime dat = new DateTime();


                            if (k == 1 )
                            {
                                if (value == dat.ToString() && value != "")
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1] = dat;
                                }
                                else if (value != dat.ToString() && value != "")
                                {


                                    //MyDate = DateTime.Parse(dgv_repsetting.Rows[i].Cells[j].Value.ToString());
                                    DateTime enteredDate = DateTime.Parse(value);
                                    string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                    value = "'" + my_string_date;

                                }
                            }

                            worksheet.Cells[i + 7, j + 1] = value; // Adjusting row and column index
                        }

                    }


                    // Make the Excel application visible to the user

                    //2026//
                    worksheet.Columns.AutoFit();

                    // Save the workbook
                    workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    xlapp.Quit();

                    mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu1.ShowDialog();
                    //2026//

                }

               
            }*/

            if (dtstock1 == null || dtstock1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No data available to export.",
                    "Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            Excel.Application xlapp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;
            Excel.Range usedRange = null;

            try
            {
                // =========================================================
                // COMPANY INFORMATION
                // =========================================================
                DataTable dtCompany = null;
                try
                {
                    dtCompany = icommon.CompanyReports();
                }
                catch
                {
                    dtCompany = null;
                }

                string comname = "";
                string add = "";
                string mob = "";

                if (dtCompany != null && dtCompany.Rows.Count > 0)
                {
                    try
                    {
                        if (dtCompany.Columns.Contains("companyname"))
                        {
                            comname = dtCompany.Rows[0]["companyname"].ToString();
                        }
                    }
                    catch
                    {
                        comname = "";
                    }

                    try
                    {
                        if (dtCompany.Columns.Contains("Address"))
                        {
                            add = dtCompany.Rows[0]["Address"].ToString();
                        }
                    }
                    catch
                    {
                        add = "";
                    }

                    try
                    {
                        if (dtCompany.Columns.Contains("mobile"))
                        {
                            mob = dtCompany.Rows[0]["mobile"].ToString();
                        }
                    }
                    catch
                    {
                        mob = "";
                    }
                }

                string addressText = add ?? "";
                addressText = addressText.Replace("\\r\\n", "\n");
                addressText = addressText.Replace("/r/n", "\n");
                addressText = addressText.Replace("\\n", "\n");
                addressText = addressText.Replace("\r\n", "\n");
                addressText = addressText.Replace("\r", "\n");

                string[] addressParts = addressText.Split(
                    new string[] { "\n" },
                    StringSplitOptions.None);

                List<string> cleanAddressLines = new List<string>();
                foreach (string line in addressParts)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        cleanAddressLines.Add(line.Trim());
                    }
                }

                string finalAddress = "";
                if (cleanAddressLines.Count > 0)
                {
                    finalAddress = string.Join("\n", cleanAddressLines);
                }

                DateTime fromDate = dt_frmdt.Value.Date;
                DateTime toDate = dt_todate.Value.Date;

                // Columns to hide in Excel export
                string[] hiddenColumns = { "vindex", "vno", "finid", "bid", "row" };

                // Identify visible columns list
                List<int> visibleColIndices = new List<int>();
                List<string> visibleColNames = new List<string>();

                for (int c = 0; c < dtstock1.Columns.Count; c++)
                {
                    string colName = dtstock1.Columns[c].ColumnName;
                    bool hide = false;
                    foreach (string hCol in hiddenColumns)
                    {
                        if (string.Equals(colName, hCol, StringComparison.OrdinalIgnoreCase))
                        {
                            hide = true;
                            break;
                        }
                    }

                    if (!hide)
                    {
                        visibleColIndices.Add(c);
                        visibleColNames.Add(colName);
                    }
                }

                int colCount = visibleColNames.Count;
                int lastCol = colCount;
                int headerRow = 6;
                int dataStartRow = headerRow + 1;
                int lastRow = headerRow + dtstock1.Rows.Count;

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.DefaultExt = "xlsx";
                    sfd.AddExtension = true;
                    //sfd.FileName = "SalesInvoiceReport.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK)
                        return;


                    pictureBoxLoading.Visible = true;
                    pictureBoxLoading.BringToFront();
                    this.Cursor = Cursors.WaitCursor;

                    Application.DoEvents();

                    xlapp = new Excel.Application();
                    xlapp.Visible = false;
                    xlapp.DisplayAlerts = false;

                    workbook = xlapp.Workbooks.Add();
                    worksheet = (Excel.Worksheet)workbook.Worksheets[1];

                    // -------------------------------------------------
                    // 1. COMPANY NAME
                    // -------------------------------------------------
                    Excel.Range companyRange = worksheet.Range[
                        worksheet.Cells[1, 1],
                        worksheet.Cells[1, lastCol]];

                    companyRange.Merge();
                    companyRange.Value2 = comname;
                    companyRange.Font.Bold = true;
                    companyRange.Font.Size = 14;
                    companyRange.HorizontalAlignment =
                        Excel.XlHAlign.xlHAlignCenter;
                    companyRange.VerticalAlignment =
                        Excel.XlVAlign.xlVAlignCenter;
                    worksheet.Rows[1].RowHeight = 25;

                    // -------------------------------------------------
                    // 2. COMPANY ADDRESS (Multi-line support)
                    // -------------------------------------------------
                    Excel.Range addressRange = worksheet.Range[
                        worksheet.Cells[2, 1],
                        worksheet.Cells[2, lastCol]];

                    addressRange.Merge();
                    addressRange.Value2 = finalAddress;
                    addressRange.WrapText = true;
                    addressRange.HorizontalAlignment =
                        Excel.XlHAlign.xlHAlignCenter;
                    addressRange.VerticalAlignment =
                        Excel.XlVAlign.xlVAlignCenter;

                    int addressLinesCount = cleanAddressLines.Count > 0 ? cleanAddressLines.Count : 1;
                    worksheet.Rows[2].RowHeight = addressLinesCount * 18;

                    // -------------------------------------------------
                    // 3. MOBILE NUMBER
                    // -------------------------------------------------
                    Excel.Range mobileRange = worksheet.Range[
                        worksheet.Cells[3, 1],
                        worksheet.Cells[3, lastCol]];

                    mobileRange.Merge();
                    mobileRange.Value2 = "Mobile : " + mob;
                    mobileRange.HorizontalAlignment =
                        Excel.XlHAlign.xlHAlignCenter;
                    mobileRange.VerticalAlignment =
                        Excel.XlVAlign.xlVAlignCenter;
                    worksheet.Rows[3].RowHeight = 20;

                    // -------------------------------------------------
                    // 4. REPORT DATE RANGE
                    // -------------------------------------------------
                    Excel.Range dateRange = worksheet.Range[
                        worksheet.Cells[4, 1],
                        worksheet.Cells[4, lastCol]];

                    dateRange.Merge();
                    dateRange.Value2 =
                        "From : " + fromDate.ToString("dd-MM-yyyy") +
                        "    To : " + toDate.ToString("dd-MM-yyyy");

                    dateRange.Font.Bold = true;
                    dateRange.HorizontalAlignment =
                        Excel.XlHAlign.xlHAlignCenter;
                    dateRange.VerticalAlignment =
                        Excel.XlVAlign.xlVAlignCenter;
                    worksheet.Rows[4].RowHeight = 23;

                    // -------------------------------------------------
                    // 5. COLUMN HEADERS
                    // -------------------------------------------------
                    for (int c = 0; c < colCount; c++)
                    {
                        worksheet.Cells[headerRow, c + 1] = visibleColNames[c];
                    }

                    Excel.Range headerRange = worksheet.Range[
                        worksheet.Cells[headerRow, 1],
                        worksheet.Cells[headerRow, lastCol]];

                    headerRange.Font.Bold = true;
                    headerRange.Font.Size = 10;
                    headerRange.HorizontalAlignment =
                        Excel.XlHAlign.xlHAlignCenter;
                    headerRange.VerticalAlignment =
                        Excel.XlVAlign.xlVAlignCenter;
                    headerRange.WrapText = false; // Prevent column header text wrapping onto multiple lines
                    worksheet.Rows[headerRow].RowHeight = 25;

                    // -------------------------------------------------
                    // 6. EXPORT DATATABLE DATA & TRACK BOLD ROWS
                    // -------------------------------------------------
                    object[,] data = new object[dtstock1.Rows.Count, colCount];
                    List<int> boldRowIndices = new List<int>();

                    for (int r = 0; r < dtstock1.Rows.Count; r++)
                    {
                        DataRow dr = dtstock1.Rows[r];

                        // Check if row has sortorder or row matching -1, 0, 2, 3
                        if (dtstock1.Columns.Contains("sortorder") && dr["sortorder"] != DBNull.Value)
                        {
                            int val = Convert.ToInt32(dr["sortorder"]);
                            if (val == -1 || val == 0 || val == 2 || val == 3)
                                boldRowIndices.Add(r + dataStartRow);
                        }
                        else if (dtstock1.Columns.Contains("row") && dr["row"] != DBNull.Value)
                        {
                            int val = Convert.ToInt32(dr["row"]);
                            if (val == -1 || val == 0 || val == 2 || val == 3)
                                boldRowIndices.Add(r + dataStartRow);
                        }

                        for (int c = 0; c < colCount; c++)
                        {
                            int originalColIndex = visibleColIndices[c];
                            object value = dr[originalColIndex];

                            if (value == null || value == DBNull.Value)
                            {
                                data[r, c] = null;
                            }
                            else if (value is DateTime)
                            {
                                data[r, c] = ((DateTime)value).ToOADate();
                            }
                            else if (value is decimal ||
                                     value is double ||
                                     value is float ||
                                     value is int ||
                                     value is long ||
                                     value is short ||
                                     value is byte)
                            {
                                data[r, c] = Convert.ToDouble(value);
                            }
                            else
                            {
                                data[r, c] = Convert.ToString(value);
                            }
                        }
                    }

                    Excel.Range dataRange = worksheet.Range[
                        worksheet.Cells[dataStartRow, 1],
                        worksheet.Cells[lastRow, lastCol]];

                    dataRange.Value2 = data;

                    // Apply bold style to specified rows
                    foreach (int excelRowIdx in boldRowIndices)
                    {
                        Excel.Range rowRange = worksheet.Range[
                            worksheet.Cells[excelRowIdx, 1],
                            worksheet.Cells[excelRowIdx, lastCol]];
                        rowRange.Font.Bold = true;
                    }

                    // -------------------------------------------------
                    // 7. FORMAT NUMERIC AND DATE COLUMNS
                    // -------------------------------------------------
                    for (int c = 0; c < colCount; c++)
                    {
                        string columnName = visibleColNames[c];

                        Excel.Range columnRange = worksheet.Range[
                            worksheet.Cells[dataStartRow, c + 1],
                            worksheet.Cells[lastRow, c + 1]];

                        if (columnName.IndexOf(
                            "Date",
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            columnRange.NumberFormat = "dd-mm-yyyy";
                        }
                        else if (
                            columnName.IndexOf("Value",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Amount",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Gross",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Balance",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Debit",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Credit",
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                            columnName.IndexOf("Roff",
                                StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            columnRange.NumberFormat = "#,##0.00";
                        }
                        else if (columnName.IndexOf(
                            "Quantity",
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            columnRange.NumberFormat = "0.00";
                        }
                    }

                    // -------------------------------------------------
                    // 8. TABLE BORDERS
                    // -------------------------------------------------
                    usedRange = worksheet.Range[
                        worksheet.Cells[headerRow, 1],
                        worksheet.Cells[lastRow, lastCol]];

                    usedRange.Borders.LineStyle =
                        Excel.XlLineStyle.xlContinuous;

                    usedRange.Borders.Weight =
                        Excel.XlBorderWeight.xlThin;

                    // -------------------------------------------------
                    // 9. COLUMN WIDTHS (Autofit to prevent text wrapping/breaking)
                    // -------------------------------------------------
                    for (int c = 1; c <= lastCol; c++)
                    {
                        Excel.Range column = (Excel.Range)worksheet.Columns[c];
                        column.AutoFit();

                        // Ensure minimum padding so headers like "creditamount" don't break characters
                        double currentWidth = Convert.ToDouble(column.ColumnWidth);
                        column.ColumnWidth = currentWidth + 4;

                        Marshal.ReleaseComObject(column);
                    }

                    // Keep header rows visible while scrolling.
                    worksheet.Activate();
                    worksheet.Application.ActiveWindow.SplitRow = headerRow;
                    worksheet.Application.ActiveWindow.FreezePanes = true;

                    // -------------------------------------------------
                    // 10. PRINT SETTINGS
                    // -------------------------------------------------
                    worksheet.PageSetup.Orientation =
                        Excel.XlPageOrientation.xlLandscape;

                    worksheet.PageSetup.Zoom = false;
                    worksheet.PageSetup.FitToPagesWide = 1;
                    worksheet.PageSetup.FitToPagesTall = false;
                    worksheet.PageSetup.CenterHorizontally = true;

                    worksheet.PageSetup.PrintArea =
                        worksheet.Range[
                            worksheet.Cells[1, 1],
                            worksheet.Cells[lastRow, lastCol]
                        ].Address;

                    // -------------------------------------------------
                    // 11. SAVE EXCEL FILE
                    // -------------------------------------------------
                    workbook.SaveAs(
                        sfd.FileName,
                        Excel.XlFileFormat.xlOpenXMLWorkbook);

                    workbook.Close(false);
                    xlapp.Quit();

                    try
                    {
                        pictureBoxLoading.Visible = false;
                        this.Cursor = Cursors.Default;

                        mfrmu1.StartPosition =
                            FormStartPosition.CenterScreen;

                        mfrmu1.ShowDialog();
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
                MessageBox.Show(
                    "Error during Excel export:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
                // Release COM objects to avoid orphaned Excel processes.
                if (workbook != null)
                {
                    try { workbook.Close(false); } catch { }
                }

                if (xlapp != null)
                {
                    try { xlapp.Quit(); } catch { }
                }

                if (usedRange != null)
                    Marshal.ReleaseComObject(usedRange);

                if (worksheet != null)
                    Marshal.ReleaseComObject(worksheet);

                if (workbook != null)
                    Marshal.ReleaseComObject(workbook);

                if (xlapp != null)
                    Marshal.ReleaseComObject(xlapp);

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }

        private void btn_srt_Click(object sender, EventArgs e)
        {
            /*CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = 0;
                LoadPage();
                UpdateButtonStates();
            }*/

            try
            {

                if (dtstock1.Rows.Count == 0)
                {
                    return;
                }

                int totcnt = dtstock1.Rows.Count;

                btn_srt.Enabled = false;
                btn_prev.Enabled = false;

                if (totcnt <= 24)
                {
                    btn_next.Enabled = false;
                    btn_end.Enabled = false;
                }
                else
                {
                    btn_next.Enabled = true;
                    btn_end.Enabled = true;
                }

                dgv_customerledger.Rows.Clear();

                for (int j = 0; j < dtstock1.Rows.Count; j++)
                {

                    //if (fstocktype == 1)
                    //{

                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["Date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerledger.Rows.Add(row);

                    if ((rowid == "-1") || (rowid == "2") || (rowid == "3"))
                    {

                          dgv_customerledger.Rows[j].Selected = false;

                          dgv_customerledger.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "DebitAmount") || (colname == "CreditAmount") || (colname == "Balance"))
                            {

                                if (rowid != "-1")
                                {
                                /*if (date == "Sub Total")
                                {
                                    if ((colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                    {
                                        data = "";
                                    }
                                    else
                                    {
                                        data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }
                                }
                                else
                                {
                                    data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                }*/

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }
                                /*else
                                {
                                    data = "";
                                }*/
                            }


                        dgv_customerledger.Rows[j].Cells["" + colname + ""].Value = data;




                        }


                        //page count
                        if (j == 0)
                        {
                            lbl_totapage.Text = "1";
                        }
                    //}

                    //else if (fstocktype == 2)
                    //{

                    //    var row = new DataGridViewRow();

                    //    dgv_repsetting.Rows.Add(row);


                    //    for (int k = 0; k < dtstock1.Columns.Count; k++)
                    //    {
                    //        String colname = dtstock1.Columns[k].ColumnName;


                    //        String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                    //        if ((colname == "Opening_qty") || (colname == "Opening_value") || (colname == "balance_qty") || (colname == "balance_value") || (colname == "received_qty") || (colname == "received_value") || (colname == "Issued_qty") || (colname == "Issued_value") || (colname == "Avg_rate"))
                    //        {

                    //            data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                    //        }


                    //        dgv_repsetting.Rows[j].Cells["" + colname + ""].Value = data;




                    //    }

                    //}


                    if (j == 23)
                    {

                        startflg = j + 1;

                        prevpage = 0;

                        break;
                    }



                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            /*CalculateTotalPages();
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                LoadPage();
                UpdateButtonStates();
            }*/

            try
            {
                if (dtstock1.Rows.Count == 0)
                {
                    return;

                }
                int i = 0;

                int chk = 0;

                if (endflg == 1 || endflg == 2)
                {
                    int dgvcnt = dgv_customerledger.Rows.Count;

                    dgv_customerledger.Rows.Clear();

                    if (endflg == 2)
                    {
                        chk = startflg - dgvcnt - 24;
                    }
                    else
                    {
                        if (prevpage == 0)
                        {
                            chk = prevpage;
                        }
                        else
                        {
                            chk = prevpage - 24;
                        }

                    }

                    prevpage = chk;

                    endflg = 0;
                }
                else
                {


                    dgv_customerledger.Rows.Clear();


                }



                for (int j = prevpage; j < dtstock1.Rows.Count; j++)
                {
                    //if (fstocktype == 1)
                    //{



                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["Date"].ToString();

                        var row = new DataGridViewRow();

                         dgv_customerledger.Rows.Add(row);

                    if ((rowid == "-1") || (rowid == "2") || (rowid == "3"))
                    {

                        dgv_customerledger.Rows[i].Selected = false;

                        dgv_customerledger.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                        dgv_customerledger.Rows[i].Selected = false;
                        }


                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "DebitAmount") || (colname == "CreditAmount") || (colname == "Balance") )
                            {

                                if (rowid != "-1")
                                {
                                /*if (date == "Sub Total")
                                {
                                    if ((colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                    {
                                        data = "";
                                    }
                                    else
                                    {
                                        data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }
                                }
                                else
                                {
                                    data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                }*/
                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }
                                /*else
                                {
                                    data = "";
                                }*/
                            }


                        dgv_customerledger.Rows[i].Cells["" + colname + ""].Value = data;


                        }

                        //page count
                        if (i == 0)
                        {
                            int pagecount = 0;
                            try
                            {
                                pagecount = int.Parse(lbl_totapage.Text);
                            }
                            catch
                            {
                                pagecount = 0;
                            }

                            if (pagecount > 0)
                            {
                                pagecount = pagecount - 1;

                                lbl_totapage.Text = "";

                                lbl_totapage.Text = pagecount.ToString();
                            }
                        }


                    //}
                    /*else if (fstocktype == 2)
                    {

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);


                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "Opening_qty") || (colname == "Opening_value") || (colname == "balance_qty") || (colname == "balance_value") || (colname == "received_qty") || (colname == "received_value") || (colname == "Issued_qty") || (colname == "Issued_value") || (colname == "Avg_rate"))
                            {

                                data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;




                        }

                    }*/



                    i = i + 1;

                    if (prevpage == 24)
                    {
                        chk = prevpage - i;
                    }
                    else
                    {
                        chk = prevpage - i;
                    }


                    startflg = j + 1;

                    if (i == 24)
                    {
                        btn_next.Enabled = true;

                        btn_end.Enabled = true;

                        if (prevpage == 0)
                        {
                            btn_srt.Enabled = false;

                            btn_prev.Enabled = false;

                            startflg = 23 + 1;
                        }
                        else
                        {
                            prevpage = chk;
                        }

                        break;
                    }



                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            /*CalculateTotalPages();
            if (currentPageIndex < totalPages - 1)
            {
                currentPageIndex++;
                LoadPage();
                UpdateButtonStates();

            }*/


            try
            {
                if ((startflg) < dtstock1.Rows.Count)
                {
                    if (dblclick == false)
                    {
                        dgv_customerledger.Rows.Clear();
                    }

                }
                else
                {
                    btn_next.Enabled = false;

                    btn_end.Enabled = false;
                }

                int i = 0;

                int chk = 0;

                for (int j = startflg; j < dtstock1.Rows.Count; j++)
                {
                    if (i == 0)
                    {
                        prevpage = startflg;
                    }

                    //if (fstocktype == 1)
                    //{

                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["Date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerledger.Rows.Add(row);

                        if ((rowid == "-1") || (rowid == "2") || (rowid == "3"))
                        {

                           dgv_customerledger.Rows[i].Selected = false;

                           dgv_customerledger.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                           dgv_customerledger.Rows[i].Selected = false;
                        }



                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();



                            if ((colname == "DebitAmount") || (colname == "CreditAmount") || (colname == "Balance"))
                            {

                                if (rowid != "-1")
                                {
                                    /*if (date == "Sub Total")
                                    {
                                        if ((colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                        {
                                            data = "";
                                        }
                                        else
                                        {
                                            data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                        }
                                    }
                                    else
                                    {
                                        data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }*/
                                   data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);
                               }
                                /*else
                                {
                                    data = "";
                                }*/
                            }


                        dgv_customerledger.Rows[i].Cells["" + colname + ""].Value = data;


                        }



                        //page count
                        if (i == 0)
                        {
                            if (dblclick == false)
                            {
                                int pagecount = 0;
                                try
                                {
                                    pagecount = int.Parse(lbl_totapage.Text);
                                }
                                catch
                                {
                                    pagecount = 0;
                                }

                                if (pagecount > 0)
                                {
                                    pagecount = pagecount + 1;

                                    lbl_totapage.Text = "";

                                    lbl_totapage.Text = pagecount.ToString();
                                }
                            }
                        }


                    //}
                    /*else if (fstocktype == 2)
                    {

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);


                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "Opening_qty") || (colname == "Opening_value") || (colname == "balance_qty") || (colname == "balance_value") || (colname == "received_qty") || (colname == "received_value") || (colname == "Issued_qty") || (colname == "Issued_value") || (colname == "Avg_rate"))
                            {

                                data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;




                        }

                    }*/


                    i = i + 1;

                    chk = dtstock1.Rows.Count - j;


                    prevpage = prevpage - 1;

                    if (i == 24)
                    {


                        if (chk == 1)
                        {

                            btn_next.Enabled = false;

                            btn_end.Enabled = false;
                        }
                        else
                        {
                            startflg = j + 1;

                        }


                        break;
                    }
                    else
                    {
                        btn_srt.Enabled = true;
                        btn_prev.Enabled = true;



                        if (chk == 1)
                        {
                            startflg = j + 1;

                            endflg = 2;


                            btn_next.Enabled = false;

                            btn_end.Enabled = false;
                        }


                    }


                }



                if (dblclick == true)
                {

                    if (dblclickflg == -2)
                    {


                        if ((dgv_customerledger.Rows.Count) < dbclkindex)
                        {
                            try
                            {
                                dgv_customerledger.Rows[dgv_customerledger.Rows.Count].Selected = true;


                            }
                            catch
                            {

                            }
                        }
                        else if ((dgv_customerledger.Rows.Count) == dbclkindex)
                        {
                            try
                            {
                                dgv_customerledger.Rows[dbclkindex].Selected = true;


                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                dgv_customerledger.Rows[dbclkindex].Selected = true;


                            }
                            catch
                            {

                            }
                        }



                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btn_end_Click(object sender, EventArgs e)
        {
            /*CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = totalPages - 1;
                LoadPage();
                UpdateButtonStates();
            }*/

            try
            {
                if (dtstock1.Rows.Count == 0)
                {
                    return;
                }


                int r = dtstock1.Rows.Count % 24;



                Double qutts = Convert.ToDouble(dtstock1.Rows.Count) / 24;

                int qutt = dtstock1.Rows.Count / 24;

                qutts = qutts - qutt;

                if (qutts > 0)
                {
                    qutt = qutt + 1;
                }



                int i = 0;

                startflg = dtstock1.Rows.Count - r;

                dgv_customerledger.Rows.Clear();

                endflg = 0;

                for (int j = startflg; j < dtstock1.Rows.Count; j++)
                {
                    //if (fstocktype == 1)
                    //{


                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["Date"].ToString();

                        var row = new DataGridViewRow();

                    dgv_customerledger.Rows.Add(row);

                    if ((rowid == "-1") || (rowid == "2") || (rowid == "3"))
                    {

                        dgv_customerledger.Rows[i].Selected = false;

                        dgv_customerledger.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                        dgv_customerledger.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "DebitAmount") || (colname == "CreditAmount") || (colname == "Balance"))
                            {

                                if (rowid != "-1")
                                {
                                /*if (date == "Sub Total")
                                {
                                    if ((colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                    {
                                        data = "";
                                    }
                                    else
                                    {
                                        data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                    }
                                }
                                else
                                {
                                    data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                                }*/
                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }
                                /*else
                                {
                                    data = "";
                                }*/
                            }


                        dgv_customerledger.Rows[i].Cells["" + colname + ""].Value = data;

                        }


                        //page count
                        if (i == 0)
                        {
                            lbl_totapage.Text = qutt.ToString();
                        }

                    //}
                    /*else if (fstocktype == 2)
                    {

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);


                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "Opening_qty") || (colname == "Opening_value") || (colname == "balance_qty") || (colname == "balance_value") || (colname == "received_qty") || (colname == "received_value") || (colname == "Issued_qty") || (colname == "Issued_value") || (colname == "Avg_rate"))
                            {

                                data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;




                        }

                    }*/

                    i = i + 1;

                    if (j == dtstock1.Rows.Count - 1)
                    {
                        btn_next.Enabled = false;

                        btn_prev.Enabled = true;

                        btn_srt.Enabled = true;

                        prevpage = startflg;

                        endflg = 1;
                    }


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void CalculateTotalPages()
        {
            customertable = CusBage.bilwiseageing(dgv_customerledger, date1, date2, customercondition, costcentercondition);
            totalRows = customertable.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRows / rowsPerPage);



        }
        private void UpdateButtonStates()
        {
            // Assuming btn_next is your "Next" button and btn_previous is your "Previous" button
            btn_next.Enabled = currentPageIndex < totalPages - 1;
            btn_prev.Enabled = currentPageIndex > 0;
            btn_srt.Enabled = currentPageIndex > 0;
            btn_end.Enabled = currentPageIndex < totalPages - 1;
        }

        private void LoadPage()
        {


            int totalRows = customertable.Rows.Count;
            int startRow = currentPageIndex * rowsPerPage;
            int endRow = startRow + rowsPerPage;

            // Ensure endRow does not exceed totalRows
            if (endRow > totalRows)
                endRow = totalRows;

            // Ensure startRow is within bounds
            if (startRow >= totalRows)
                startRow = totalRows - rowsPerPage; // Handle case when startRow is beyond available data

            // Create a new DataTable for the current page
            DataTable pageTable = customertable.Clone(); // Clone schema of the customertable

            // Add rows from customertable to pageTable
            for (int i = startRow; i < endRow; i++)
            {
                DataRow dataRow = customertable.Rows[i];
                pageTable.ImportRow(dataRow); // Import the row into pageTable
            }





            // Set the DataTable as the DataSource of the DataGridView
            dgv_customerledger.DataSource = pageTable;


            if (currentPageIndex == totalPages - 1)
            {
                // Assuming the total row is the last row in the DataGridView
                int totalRowIndex = dgv_customerledger.Rows.Count - 1;
               
                    dgv_customerledger.Rows[totalRowIndex].DefaultCellStyle.Font = new Font(dgv_customerledger.Font, FontStyle.Bold);
               
            }



            for (int i = 0; i < dgv_customerledger.Rows.Count; i++)
            {
                //MessageBox.Show(totalindx[i].ToString());
                var cellValue = dgv_customerledger.Rows[i].Cells[0].Value;

                string nme = dgv_customerledger.Rows[i].Cells[4].Value.ToString();
               
                if (cellValue == null || string.IsNullOrEmpty(cellValue.ToString()))
                {
                    dgv_customerledger.Rows[i].DefaultCellStyle.Font = new Font(dgv_customerledger.Font, FontStyle.Bold);
                    dgv_customerledger.Rows[i].DefaultCellStyle.ForeColor = Color.Black;

                    dgv_customerledger.Rows[i].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    
                }


            }


         
        }

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*customercondition = "";
            if (cmb_customer.SelectedIndex != 0)
            {
                

            }
            
            else
            {
                dgv_customerledger.DataSource = null;

                dgv_customerledger.Rows.Clear();
            }*/
        }

        private void cmb_costcenter_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*costcentercondition = "";
            if (cmb_costcenter.SelectedIndex != 0)
            {
                // gridviewload();
            }
            else
            {
                dgv_customerledger.DataSource = null;

                dgv_customerledger.Rows.Clear();
            }*/
        }

        private void dgv_customerledger_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            /*if (e.ColumnIndex == 5 || e.ColumnIndex == 6 ) // Adjust indices as needed
            {
                // Ensure the value is not null and can be converted to a decimal
                if (e.Value != null)
                {
                    // Try to convert the value to a decimal
                    decimal decimalValue;
                    if (decimal.TryParse(e.Value.ToString(), out decimalValue) && decimalValue == 0.00m)
                    {
                        e.Value = string.Empty; // Set the cell value to empty string
                        e.FormattingApplied = true; // Indicate that formatting was applied
                    }
                }
            }*/
        }

        private void dgv_customerledger_DoubleClick(object sender, EventArgs e)
        {

        }

        public void SearchVoucher()
        {
            pageflg = 0;
            btn_sumbit.PerformClick();
            int a = currentPageIndex;

            for (int i = 0; i < dgv_customerledger.Rows.Count; i++)
            {
                if (dgv_customerledger.Rows[i].Cells["vno"].Value.ToString() == vno && dgv_customerledger.Rows[i].Cells["vindex"].Value.ToString() == vindex.ToString())
                {
                    dgv_customerledger.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }

            }
        }


        public void pagefound()
        {
            pageflg = 0;
         

            for (int i = 0; i < dgv_customerledger.Rows.Count; i++)
            {
                if (dgv_customerledger.Rows[i].Cells["vno"].Value.ToString() == vno && dgv_customerledger.Rows[i].Cells["vindex"].Value.ToString() == vindex.ToString())
                {
                    dgv_customerledger.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }



            }

            if (currentPageIndex == totalPages - 1 && pageflg == 0)
            {
                int lastcount = dgv_customerledger.Rows.Count;
                dgv_customerledger.Rows[lastcount - 1].Selected = true;
                pageflg = 1;
                return;

            }
        }
        private void frm_FormClosed(object sender, FormClosedEventArgs e)
        {

           /* SearchVoucher();

            while (pageflg == 0)
            {
                btn_next.PerformClick();
                pagefound();

            }*/



        }

        private void dgv_customerledger_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            /*if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                if (dgv_customerledger.CurrentRow.Cells["vindex"].Value.ToString() != "" && dgv_customerledger.CurrentRow.Cells["vindex"].Value != null)
                {
                    // Retrieve values from the DataGridView's current row
                    vindex = Convert.ToInt32(dgv_customerledger.CurrentRow.Cells["vindex"].Value);
                    vno = dgv_customerledger.CurrentRow.Cells["vno"].Value.ToString();
                    fid = Convert.ToInt32(dgv_customerledger.CurrentRow.Cells["finid"].Value);
                  
                    //frm_salinv frm = new frm_salinv(vindex);
                    //frm.Triggerallowuser(1, vno, fid);

                    frm_salinv frm = new frm_salinv(vindex);

                    frm.continrflg = 2;

                    frm.reportfinid = fid.ToString();

                    frm.reportvno = vno;

                    frm.StartPosition = FormStartPosition.CenterScreen;

                   
                   
                    frm.FormClosed += frm_FormClosed;

                    // Display the form as a modal dialog
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Select Valid Rows");
                    return;

                }

            }*/


            
                try
                {
                    int index = dgv_customerledger.CurrentRow.Index;

                    finid = int.Parse(dgv_customerledger.Rows[index].Cells["finid"].Value.ToString());

                    fvchindex = int.Parse(dgv_customerledger.Rows[index].Cells["vindex"].Value.ToString());

                    fvoucherno = dgv_customerledger.Rows[index].Cells["vno"].Value.ToString();

                    int fbid = int.Parse(dgv_customerledger.Rows[index].Cells["bid"].Value.ToString());

                    drow = 0;
                    prod = 0;
                    warh = 0;
                    dbclkindex = 0;

                    if (finid > 0 && fvchindex > 0)
                    {

                        cmb_customer.SelectedValue = customer_id;

                        cmb_costcenter.SelectedValue = costcenter_id;

                        cmb_dtformat.Text = dateformat;

                        //From Date
                        fromdate = fromdate.Substring(0, 10);

                        String yr = fromdate.Substring(0, 4);
                        String mon = fromdate.Substring(5, 2);
                        String day = fromdate.Substring(8, 2);

                        fromdate = "" + day + "/" + mon + "/" + yr + "";

                        DateTime dtt;
                        dtt = icommon.ConvertManisheeDateFormat(fromdate);

                        dt_frmdt.Value = dtt;

                        fromdate = "" + yr + "-" + mon + "-" + day + "";
                        //


                        //To Date
                        todate = todate.Substring(0, 10);

                        yr = todate.Substring(0, 4);
                        mon = todate.Substring(5, 2);
                        day = todate.Substring(8, 2);

                        todate = "" + day + "/" + mon + "/" + yr + "";

                        dtt = icommon.ConvertManisheeDateFormat(todate);

                        dt_todate.Value = dtt;

                        todate = "" + yr + "-" + mon + "-" + day + "";
                        //

                        frm_salinv frms = new frm_salinv(fvchindex);

                        frms.continrflg = 2;

                        frms.reportfbid = fbid;

                        frms.reportfinid = finid.ToString();

                        frms.reportvno = fvoucherno;

                        frms.StartPosition = FormStartPosition.CenterScreen;

                        frms.ShowDialog();

                        dblclick = true;

                        dbclkindex = index;

                    /*prod = int.Parse(dgv_customerledger.Rows[index].Cells["fprodid"].Value.ToString());

                    warh = int.Parse(dgv_customerledger.Rows[index].Cells["fwarehouse"].Value.ToString());

                    drow = int.Parse(dgv_customerledger.Rows[index].Cells["row"].Value.ToString());*/

                       btn_sumbit.PerformClick();

                        dblclick = false;
                    }
                }
                catch
                {
                    dblclick = false;
                }
            


        }

        private void dgv_customerledger_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            /*dgv_customerledger.AllowUserToResizeColumns = true;

            // Set AutoSizeColumnsMode to None to allow manual control of column width
            dgv_customerledger.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn column in dgv_customerledger.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }*/
        }

        private void frm_customerLedger_Shown(object sender, EventArgs e)
        {
            dgv_customerledger.AllowUserToResizeColumns = true;

            
            dgv_customerledger.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgv_customerledger_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            if (e.StateChanged == DataGridViewElementStates.Selected)
            {

                e.Row.DefaultCellStyle.SelectionBackColor = Color.Yellow;
            }
            else
            {
                e.Row.DefaultCellStyle.SelectionBackColor = Color.White;

            }
        }

        private void chk_hide_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_hide.Checked == true)
            {
                pnl_head.Visible = false;

            }
            else
            {
                pnl_head.Visible = true;

            }
        }

        private void btn_print_export_Click(object sender, EventArgs e)
        {
            PrintStockReport();
        }

        private void PrintStockReport()
        {
            StockPrintSettings settings = null;

            try
            {
                // =========================================================
                // CHECK STOCK DATA
                // =========================================================

                if (dtstock1 == null || dtstock1.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No data available to print.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =========================================================
                // PRINT COLUMNS
                // Only VISIBLE columns from DataGridView
                // =========================================================

                List<string> printColumns =
                    new List<string>();

                List<string> printHeaders =
                    new List<string>();

                List<float> printColumnWidths =
                    new List<float>();

                for (int j = 0;
                     j < dgv_customerledger.Columns.Count;
                     j++)
                {
                    DataGridViewColumn gridColumn =
                        dgv_customerledger.Columns[j];

                    // -----------------------------------------------------
                    // ONLY VISIBLE COLUMNS
                    // -----------------------------------------------------

                    if (!gridColumn.Visible)
                        continue;

                    string columnName =
                        gridColumn.Name;

                    string headerText =
                        gridColumn.HeaderText;

                    // -----------------------------------------------------
                    // INTERNAL COLUMNS - DON'T PRINT
                    // -----------------------------------------------------

                    

                    if (columnName.Equals(
                        "row",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "finid",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "vindex",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "vno",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "bid",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    
                    // -----------------------------------------------------
                    // FIND DATATABLE COLUMN
                    // -----------------------------------------------------

                    int dataIndex = -1;

                    if (dtstock1.Columns.Contains(columnName))
                    {
                        dataIndex =
                            dtstock1.Columns[columnName].Ordinal;
                    }
                    else if (j < dtstock1.Columns.Count)
                    {
                        dataIndex = j;
                    }

                    // -----------------------------------------------------
                    // INVALID COLUMN
                    // -----------------------------------------------------

                    if (dataIndex < 0 ||
                        dataIndex >= dtstock1.Columns.Count)
                    {
                        continue;
                    }

                    // =====================================================
                    // ADD COLUMN
                    // =====================================================

                    printColumns.Add(columnName);

                    // -----------------------------------------------------
                    // FULL HEADER NAME
                    // -----------------------------------------------------

                    if (string.IsNullOrWhiteSpace(headerText))
                    {
                        headerText = columnName;
                    }

                    printHeaders.Add(headerText);

                    // -----------------------------------------------------
                    // DATAGRIDVIEW COLUMN WIDTH
                    // -----------------------------------------------------

                    float columnWidth =
                        gridColumn.Width;

                    if (columnWidth < 20)
                    {
                        columnWidth = 20;
                    }

                    printColumnWidths.Add(columnWidth);
                }

                // =========================================================
                // CHECK PRINT COLUMNS
                // =========================================================

                if (printColumns.Count == 0)
                {
                    MessageBox.Show(
                        "No visible columns available for printing.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }



                string companyName = "";
                string companyAddress = "";
                String mobile = "";

                try
                {
                    DataTable dtCompany =
                        icommon.CompanyReports();

                    if (dtCompany != null &&
                        dtCompany.Rows.Count > 0)
                    {
                        try
                        {
                            companyName =
                                dtCompany.Rows[0]["companyname"]
                                .ToString();
                        }
                        catch
                        {
                            companyName = "";
                        }

                        try
                        {
                            companyAddress =
                                dtCompany.Rows[0]["Address"]
                                .ToString();
                        }
                        catch
                        {
                            companyAddress = "";
                        }

                        try
                        {
                            mobile =
                                dtCompany.Rows[0]["mobile"]
                                .ToString();
                        }
                        catch
                        {
                            mobile = "";
                        }

                        // -------------------------------------------------
                        // MOBILE NOT USED
                        // -------------------------------------------------
                    }
                }
                catch
                {
                    companyName = "";
                    companyAddress = "";
                    mobile = "";
                }

                // =========================================================
                // CREATE PRINT SETTINGS
                // =========================================================

                settings =
                    new StockPrintSettings();

                // =========================================================
                // SET REPORT DATA
                // =========================================================

                settings.SetReportData(
                    dtstock1,


                    printColumns,


                    printHeaders,


                    printColumnWidths,


                    companyName,


                    companyAddress,


                    dt_frmdt.Value,


                    dt_todate.Value,


                    "",


                    "",

                    lbl_customerledger.Text,

                    mobile

                );

                // =========================================================
                // SHOW PAPER / ORIENTATION / MARGIN SETTINGS
                // =========================================================

                if (!settings.ShowPageFormatDialog())
                {
                    settings.Dispose();
                    settings = null;

                    return;
                }

                // =========================================================
                // SHOW PRINT PREVIEW
                // =========================================================

                settings.ShowPreview(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // =========================================================
                // DISPOSE
                // =========================================================

                if (settings != null)
                {
                    settings.Dispose();
                    settings = null;
                }
            }
        }




    }
}
