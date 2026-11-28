
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using DataTable = System.Data.DataTable;
using Excel = Microsoft.Office.Interop.Excel;



namespace Manishee
{
    public partial class frm_CustomerBillwiseAgeing : Form
    {
     
        //ICommonFunctions icomon = new CommonFunctionClass();
        Icustomerbillwiseaeging CusBage = new CustomerBWaeging();
        ICommonFunctions icommon = new CommonFunctionClass();
        DataTable customertable = new DataTable();
        frm_message mfrmu1 = new frm_message("Export Sucessfully");
        private ContextMenuStrip contextMenuStrip1;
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

        DataTable dtstock1 = new DataTable();
        int startflg = 0;
        int lastpage = 0;
        int endflg = 0;
        int prevpage = 0;
        //List<stockledger> stocklg = new List<stockledger>();
        int dblclickflg = -1;
        bool dblclick = false;
        String decimalzero = "00";
        int dbclkindex = -1;
        int customer_id = 0;

        int finid = 0;

        int fvchindex = 0;

        String fvoucherno = "";

        String fromdate = "";
        String todate = "";
        String dateformat = "";

        int drow = 0;
        int prod = 0;

        String drcr = "";
        String sign = "";
        String sumflag = "";
        String LabelHeading = "";

        ICommonFunctions icomon = new CommonFunctionClass();

        int cuscount = 0;

        public frm_CustomerBillwiseAgeing(System.Windows.Forms.Label findt,string x, string getdrcr,String summaryflag,String HeadingLabel)
        {
            InitializeComponent();
            //btn_srt.Click += new EventHandler(btn_srt_Click);
           // btn_next.Click += new EventHandler(btn_next_Click);
           // btn_prev.Click += new EventHandler(btn_prev_Click);
            //btn_end.Click += new EventHandler(btn_end_Click);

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

            drcr = getdrcr;

            if (drcr == "<")
            {
                sign = "+";
            }
            else
            {
                sign = "-";
            }

            sumflag = summaryflag;

            LabelHeading = HeadingLabel;

            this.WindowState = FormWindowState.Maximized;
        }

        private void CustomerBillwiseAgeing_Load(object sender, EventArgs e)
        {
           


            //this.MaximizeBox = false;


            if (drcr == "<")
            {
                CusBage.LoadCustomermasterSITS(cmb_customer);

                try
                {
                    cmb_customer.SelectedValue = 18;
                }
                catch
                {

                }
            }
            else
            {
                CusBage.LoadVendorCustomermasterSITS(cmb_customer);
                try
                {
                    cmb_customer.SelectedValue = 9;
                }
                catch
                {

                }
            }
            
            CusBage.LoadcostcenterSITS(cmb_costcenter);
            cmb_dtformat.SelectedIndex = 0;


            lbl_customerbill.Text = LabelHeading;

            this.Text = LabelHeading;


            if((drcr== "<") && (sumflag == "1"))
            {
                btn_emailexport.Visible = true;
            }
            else
            {
                chk_hide.Location = new Point(btn_emailexport.Location.X, chk_hide.Location.Y);
            }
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
                            dgv_customerbillwise.DataSource = null;

                            dgv_customerbillwise.Rows.Clear();
                            return;
                        }   
                    }
                    else if (cmb_customer.SelectedIndex > 0)
                    {
                        string wmid = cmb_customer.SelectedValue.ToString();
                        if (wmid != "" && cmb_customer.SelectedIndex>0)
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
                            dgv_customerbillwise.DataSource = null;

                            dgv_customerbillwise.Rows.Clear();
                            return;
                        }
                    }
                    else if (cmb_costcenter.SelectedIndex > 0)
                    {


                        costcentercondition = "";
                       



                        //string wmid = cmb_fcostcenter1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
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

                


            

            CusBage.bilwiseageing(dgv_customerbillwise, date1, date2, customercondition,costcentercondition);
           
           
        }

        private void cmb_dtformat_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void dt_todate_Leave(object sender, EventArgs e)
        {
           
        }

        private void cmb_dtformat_SelectedIndexChanged_1(object sender, EventArgs e)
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

                    dt_frmdt.Value = firstDay;
                    dt_todate.Value = lastDay;


                }

                else if (cmb_dtformat.SelectedItem == "Today" || cmb_dtformat.SelectedItem == "As on date ")
                {
                    if (cmb_dtformat.SelectedItem == "As on date ")
                    {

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


                    }




                }
                else if (cmb_dtformat.SelectedItem == "Previous month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime LastMonthLastDate = DateTime.Today.AddDays(0 - DateTime.Today.Day);
                    DateTime LastMonthFirstDate = LastMonthLastDate.AddDays(1 - LastMonthLastDate.Day);

                    dt_frmdt.Value = LastMonthFirstDate;
                    dt_todate.Value = LastMonthLastDate;


                }
                else if (cmb_dtformat.SelectedItem == "Current week")
                {

                    DateTime today = DateTime.Now.Date;

                    DateTime StartOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime EndOfLastWeek = StartOfWeek.AddDays(+6);
                    dt_frmdt.Value = StartOfWeek;
                    dt_todate.Value = EndOfLastWeek;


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


                }
                else if (cmb_dtformat.SelectedItem == "Current year")
                {

                    int currentyear = DateTime.Now.Year;


                    DateTime startDate = new DateTime(currentyear, 1, 1);
                    DateTime endDate = new DateTime(currentyear, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;


                }
                else if (cmb_dtformat.SelectedItem == "Current Financial Year")
                {

                    DateTime date1 = DateTime.Parse(stringBeforeChar);
                    int currentyear = date1.Year;
                    int previousdt = currentyear + 1;

                    DateTime startDate = new DateTime(currentyear, 4, 1);
                    DateTime endDate = new DateTime(previousdt, 3, 31);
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


                }
                else if (cmb_dtformat.SelectedItem == "Previous Financial Year")
                {

                    DateTime date1 = DateTime.Parse(stringBeforeChar);
                    int currentyear = date1.Year;
                    int previousdt = currentyear - 2;

                    DateTime startDate = new DateTime(currentyear - 1, 4, 1);
                    DateTime endDate = new DateTime(currentyear, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;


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




                }


                if (dt_frmdt != null || dt_todate != null)
                {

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

        private void dt_todate_Leave_1(object sender, EventArgs e)
        {
            /*
            //2026//
            if (dt_frmdt != null || dt_todate != null)
            {
                int a = 0;

              
                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                dtime2 = dt_todate.Value.Date;
               
            }
            
            dgv_customerbillwise.DataSource = null;

            dgv_customerbillwise.Rows.Clear();
          

            btn_sumbit.PerformClick();

            //2026//
            */
        }

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            //2026//
            customercondition = "";
            if (cmb_customer.SelectedIndex != 0)
            {
                
                

            }
           
            else
            {
                dgv_customerbillwise.DataSource = null;

                dgv_customerbillwise.Rows.Clear();
            }

            //2026//
            */

        }

        private void cmb_costcenter_SelectedIndexChanged(object sender, EventArgs e)
         {
            /*
            //2026//
            costcentercondition = "";
              if (cmb_costcenter.SelectedIndex != 0)
              {
                 // gridviewload();
              }
              else
              {
                  dgv_customerbillwise.DataSource = null;

                  dgv_customerbillwise.Rows.Clear();
              }

            //2026//
            */
        }

        private void btn_srt_Click(object sender, EventArgs e)
        {
            /*
            //2026
            CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = 0;
                LoadPage();
                UpdateButtonStates();
            } 
            //2026
            */

            //2026//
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

                dgv_customerbillwise.Rows.Clear();

                for (int j = 0; j < dtstock1.Rows.Count; j++)
                {
                    if (sumflag == "1")
                    {
                        String rowid = dtstock1.Rows[j]["Vindex"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if (rowid == "")
                        {

                            dgv_customerbillwise.Rows[j].Selected = false;


                            dgv_customerbillwise.Rows[j].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);

                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[j].Cells["" + colname + ""].Value = data;


                        }
                    }
                    else
                    {
                        String SNO = dtstock1.Rows[j]["SNO"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if (SNO == "Total")
                        {

                            dgv_customerbillwise.Rows[j].Selected = false;


                            dgv_customerbillwise.Rows[j].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);

                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[j].Cells["" + colname + ""].Value = data;


                        }
                    }

                    //page count
                    if (j == 0)
                    {
                        lbl_totapage.Text = "1";
                    }


                    if (j == 23)
                    {

                        startflg = j + 1;

                        prevpage = 0;

                        break;
                    }

                }
            }
            catch
            {

            }
            //2026//
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            /*
            //2026//
            CalculateTotalPages();
            if (currentPageIndex < totalPages - 1)
            {
                currentPageIndex++;
                LoadPage();
                UpdateButtonStates();
                
            }
            //2026//
            */
            try
            {
                if ((startflg) < dtstock1.Rows.Count)
                {
                    if (dblclick == false)
                    {
                        dgv_customerbillwise.Rows.Clear();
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

                    if (sumflag == "1")
                    {
                        String rowid = dtstock1.Rows[j]["Vindex"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((rowid == ""))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
                    }
                    else
                    {
                        String SNO = dtstock1.Rows[j]["SNO"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((SNO == "Total"))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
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


                        if ((dgv_customerbillwise.Rows.Count) < dbclkindex)
                        {
                            try
                            {
                                dgv_customerbillwise.Rows[dgv_customerbillwise.Rows.Count].Selected = true;


                            }
                            catch
                            {

                            }
                        }
                        else if ((dgv_customerbillwise.Rows.Count) == dbclkindex)
                        {
                            try
                            {
                                dgv_customerbillwise.Rows[dbclkindex].Selected = true;


                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                dgv_customerbillwise.Rows[dbclkindex].Selected = true;


                            }
                            catch
                            {

                            }
                        }



                    }
                }
            }
            catch
            {

            }
           
        }

        private void UpdateButtonStates()
        {
            // Assuming btn_next is your "Next" button and btn_previous is your "Previous" button
            btn_next.Enabled = currentPageIndex < totalPages - 1;
            btn_prev.Enabled = currentPageIndex > 0;
            btn_srt.Enabled = currentPageIndex > 0;
            btn_end.Enabled = currentPageIndex < totalPages - 1;
        }
        private void btn_prev_Click(object sender, EventArgs e)
        {
            /*
            //2026//
            CalculateTotalPages();
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                LoadPage();
                UpdateButtonStates();
            }
            //2026//
            */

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
                    int dgvcnt = dgv_customerbillwise.Rows.Count;

                    dgv_customerbillwise.Rows.Clear();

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


                    dgv_customerbillwise.Rows.Clear();


                }

                for (int j = prevpage; j < dtstock1.Rows.Count; j++)
                {
                    if (sumflag == "1")
                    {

                        String rowid = dtstock1.Rows[j]["Vindex"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((rowid == ""))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
                    }
                    else
                    {
                        String SNO = dtstock1.Rows[j]["SNO"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((SNO == "Total"))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {

                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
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
            catch
            {

            }
        }

        private void btn_end_Click(object sender, EventArgs e)
        {
            /*
            //2026//
            CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = totalPages - 1;
                LoadPage();
                UpdateButtonStates();
            }
            //2026//
            */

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

                dgv_customerbillwise.Rows.Clear();

                endflg = 0;

                for (int j = startflg; j < dtstock1.Rows.Count; j++)
                {
                    if (sumflag == "1")
                    {
                        String rowid = dtstock1.Rows[j]["Vindex"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((rowid == ""))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {


                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
                    }
                    else
                    {
                        String SNO = dtstock1.Rows[j]["SNO"].ToString();

                        var row = new DataGridViewRow();

                        dgv_customerbillwise.Rows.Add(row);

                        if ((SNO == "Total"))
                        {

                            dgv_customerbillwise.Rows[i].Selected = false;

                            dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_customerbillwise.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                            {


                                data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                            }

                            dgv_customerbillwise.Rows[i].Cells["" + colname + ""].Value = data;


                        }
                    }

                    //page count
                    if (i == 0)
                    {
                        lbl_totapage.Text = qutt.ToString();
                    }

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
            catch
            {

            }
        }


        private void CalculateTotalPages()
        {
            customertable = CusBage.bilwiseageing(dgv_customerbillwise, date1, date2, customercondition, costcentercondition);
            totalRows = customertable.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRows / rowsPerPage);


           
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
            dgv_customerbillwise.DataSource = pageTable;


            if (currentPageIndex == totalPages - 1)
            {
                // Assuming the total row is the last row in the DataGridView
                int totalRowIndex = dgv_customerbillwise.Rows.Count - 1;
                dgv_customerbillwise.Rows[totalRowIndex].DefaultCellStyle.Font = new System.Drawing.Font(dgv_customerbillwise.Font, FontStyle.Bold);
            }



            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                //MessageBox.Show(totalindx[i].ToString());

                if (dgv_customerbillwise.Rows[i].Cells[0].Value.ToString() == "Sub Total" || dgv_customerbillwise.Rows[i].Cells[0].Value.ToString() == "Total")

                dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new System.Drawing.Font(dgv_customerbillwise.Font, FontStyle.Bold);
                dgv_customerbillwise.Rows[i].DefaultCellStyle.ForeColor = Color.Black;

               

            }
        }

        private void btn_sumbit_Click(object sender, EventArgs e)
        {

            


            //2026//
            DateTime fdtime = new DateTime();
            DateTime tdtime2 = new DateTime();

            fdtime = dt_frmdt.Value.Date;
            tdtime2 = dt_todate.Value.Date;



            if (tdtime2 < fdtime)
            {
                MessageBox.Show("To date cannot be below from date", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            String fromdt = "";
            try
            {
                fromdt = dt_frmdt.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("From date error", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            String todt = "";
            try
            {
                todt = dt_todate.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("To date error", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            try
            {
                DataTable customerdt = new DataTable();

                if (cmb_customer.SelectedIndex <= 0)
                {

                    MessageBox.Show("Please select "+ lbl_customername.Text+ "", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                String pmid = "";
                try
                {
                    pmid = cmb_customer.SelectedValue.ToString();
                }
                catch
                {

                    MessageBox.Show("Selection Error", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                System.Windows.Forms.Application.DoEvents();

                customerdt = icommon.LoadChainGroupForReport(pmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                String product = "";
                String queryprdwh = ""; //query for sub total product and warehouse


                if (customerdt.Rows.Count > 0)
                {
                    cuscount = 0;

                    for (int j = 0; j < customerdt.Rows.Count; j++)
                    {
                        String pmmid = customerdt.Rows[j]["fMasterId"].ToString();

                        cuscount = pmmid.Split(',').Length;

                        product = " fl_billadjust.faccid in(" + pmmid + ")";
                    }
                }
                else
                {
                    MessageBox.Show("No child in customer", "Manishee-" + lbl_customerbill.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                product = "(" + product + ")";

                String query = "";

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                System.Windows.Forms.Application.DoEvents();

                String tcs = "";
                String debitamoutc = "";
                if (drcr == "<")
                {
                    tcs = " as TCS";
                    debitamoutc = " as CreditAmount";
                }

                try
                {
                    if (sumflag == "1")
                    {
                        query = @"DECLARE @Result TABLE(BillNo varchar(100),BillDate varchar(20),DueDate varchar(20),CustomerName int,InvoiceAmount decimal(38,2),AdjustAmount decimal(38,2),BalanceAmount decimal(38,2),TDS decimal(38,2),DebitAmount decimal(38,2),AgeingDays int,SortNo int,Voucherno varchar(50),Vindex int,fid int,[0-30 days] decimal(38,2),[31-60 days] decimal(38,2),[61-90 days] decimal(38,2), [91-120 days] decimal(38,2), [121-180 days] decimal(38,2),[Above 180 days] decimal(38,2),fcusid int,fbrefid int);WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (0)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (0) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRef in ((case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRef in ((case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)) and fl_billadjust.freftype in (5)) then  cast(fl_billadjust.fAmount as decimal(38,2))  else 0 end)) as DebitAmt,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 and (fl_data.fdate >= '" + fromdt + "' AND fl_data.fdate <= '" + todt + "') and " + product + "  group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0),qry2 AS (select qry1.Voucherno as Voucher,(case when qry1.drcr>0 then qry1.BillNo else qry1.Voucherno end) as BillNo,qry1.faccid as faccid,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,Abs(qry1.BillAmount) as BillAmount,Abs(qry1.PendingAmount) as PendingAmount,(qry1.BillAmount" + sign + "qry1.PendingAmount) as AdjAmt,Abs(Tds) as Tds,Abs(DebitAmt) as DebitAmt,DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())  AS [Ageing Days],qry1.Vindex,qry1.fid,qry1.fRefId from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.drcr" + drcr + "0)Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid)SELECT qry2.BillNo,qry2.Date,qry2.DueDate,qry2.faccid,qry2.BillAmount,qry2.AdjAmt,qry2.PendingAmount,qry2.Tds,qry2.DebitAmt,qry2.[Ageing Days],1,qry2.Voucher,qry2.Vindex,qry2.fid,(case when qry2.[Ageing Days] between 0 and 30 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 31 and 60 then (qry2.PendingAmount) else '0' end ) ,(case when qry2.[Ageing Days] between 61 and 90 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 91 and 120 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 121 and 180 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days]>180 then (qry2.PendingAmount) else '0' end ),qry2.faccid,qry2.fRefId FROM qry2 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry2.faccid where qry2.[Ageing Days]>=0; Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid) SELECT 'Sub Total','','','',sum(InvoiceAmount),sum(AdjustAmount),sum(BalanceAmount),sum(Tds),sum(DebitAmount),-2,2,'','','',sum([0-30 days]),sum([31-60 days]),sum([61-90 days]),sum([91-120 days]),sum([121-180 days]),sum([Above 180 days]),CustomerName,0 FROM @Result GROUP BY CustomerName Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid)SELECT 'Total','','','',sum(InvoiceAmount),sum(AdjustAmount),sum(BalanceAmount),sum(Tds),sum(DebitAmount),-3,3,'','','',sum([0-30 days]),sum([31-60 days]),sum([61-90 days]),sum([91-120 days]),sum([121-180 days]),sum([Above 180 days]),Max(2147483647),0 FROM @Result where SortNo=1 ;WITH CTE AS(SELECT BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,SortNo,AgeingDays,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],Voucherno,Vindex,fid,fcusid,fbrefid,ROW_NUMBER() OVER(ORDER BY fcusid,Vindex,LEFT(Voucherno,CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)-1 END),RIGHT(REPLICATE('0',50) +SUBSTRING(Voucherno,CASE PATINDEX('%[0-9]%',Voucherno)WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)END,LEN(Voucherno)),50)) AS RowNo FROM @Result WHERE SortNo = 1)SELECT CAST(RowNo AS varchar(max)) AS SNO,BillNo,BillDate as Date,DueDate,(select fname from fl_customermaster where fl_customermaster.fmasterid=CustomerName) as CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS "+tcs+",DebitAmount"+debitamoutc+",(case when AgeingDays in(-3,-2) then '' else convert(varchar,AgeingDays) end)AgeingDays,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],Voucherno,(case when Vindex=0 then '' else convert(varchar,Vindex) end) as Vindex,(case when fid=0 then '' else convert(varchar,fid) end) as fid,fcusid,SortNo,convert (varchar(max),fbrefid) as fbrefid FROM CTE UNION ALL SELECT Case when SortNo in(2) then 'Sub Total' else 'Total' end,case when BillNo not in('') then '' end  as BillNo,'','','',InvoiceAmount,AdjustAmount,BalanceAmount,TDS "+tcs+",DebitAmount"+debitamoutc+",(case when AgeingDays in(-3,-2) then '' else convert(varchar,AgeingDays) end)AgeingDays,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],Voucherno,(case when Vindex=0 then '' else convert(varchar,Vindex) end) as Vindex,(case when fid=0 then '' else convert(varchar,fid) end) as fid,fcusid,SortNo,'' FROM @Result WHERE SortNo not in (1) and InvoiceAmount IS NOT NULL ORDER BY fcusid,SortNo,Vindex;";
                    }
                    else
                    {
                        query = @"DECLARE @Result TABLE(BillNo varchar(100),BillDate varchar(20),DueDate varchar(20),CustomerName int,InvoiceAmount decimal(38,2),AdjustAmount decimal(38,2),BalanceAmount decimal(38,2),TDS decimal(38,2),DebitAmount decimal(38,2),AgeingDays int,SortNo int,Voucherno varchar(50),Vindex int,fid int,[0-30 days] decimal(38,2),[31-60 days] decimal(38,2),[61-90 days] decimal(38,2), [91-120 days] decimal(38,2), [121-180 days] decimal(38,2),[Above 180 days] decimal(38,2),fcusid int,fbrefid int);WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Sum(case when (fl_billadjust.fRefId not in (0)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (0) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr,Abs(sum(case when (fl_billadjust.fRef in ((case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as Tds,Abs(sum(case when (fl_billadjust.fRef in ((case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)) and fl_billadjust.freftype in (5)) then  cast(fl_billadjust.fAmount as decimal(38,2))  else 0 end)) as DebitAmt,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_billadjust.freftype<>2 and (fl_data.fdate >= '" + fromdt + "' AND fl_data.fdate <= '" + todt + "') and " + product + "  group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0),qry2 AS (select qry1.Voucherno as Voucher,qry1.BillNo as BillNo,qry1.faccid as faccid,qry1.fRef as fRef,qry1.Date as Date,qry1.DueDate as DueDate,Abs(qry1.BillAmount) as BillAmount,Abs(qry1.PendingAmount) as PendingAmount,(qry1.BillAmount" + sign + "qry1.PendingAmount) as AdjAmt,Abs(Tds) as Tds,Abs(DebitAmt) as DebitAmt,DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())  AS [Ageing Days],qry1.Vindex,qry1.fid,qry1.fRefId from qry1 where (qry1.PendingAmount<>0 or qry1.AdjAmt<>0) and qry1.drcr" + drcr + "0)Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid)SELECT qry2.BillNo,qry2.Date,qry2.DueDate,qry2.faccid,qry2.BillAmount,qry2.AdjAmt,qry2.PendingAmount,qry2.Tds,qry2.DebitAmt,qry2.[Ageing Days],1,qry2.Voucher,qry2.Vindex,qry2.fid,(case when qry2.[Ageing Days] between 0 and 30 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 31 and 60 then (qry2.PendingAmount) else '0' end ) ,(case when qry2.[Ageing Days] between 61 and 90 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 91 and 120 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days] between 121 and 180 then (qry2.PendingAmount) else '0' end ),(case when qry2.[Ageing Days]>180 then (qry2.PendingAmount) else '0' end ),qry2.faccid,qry2.fRefId FROM qry2 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry2.faccid where qry2.[Ageing Days]>=0; Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid) SELECT 'Sub Total','','','',sum(InvoiceAmount),sum(AdjustAmount),sum(BalanceAmount),sum(Tds),sum(DebitAmount),-2,2,'','','',sum([0-30 days]),sum([31-60 days]),sum([61-90 days]),sum([91-120 days]),sum([121-180 days]),sum([Above 180 days]),CustomerName,0 FROM @Result GROUP BY CustomerName Insert into @Result(BillNo,BillDate,DueDate,CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,AgeingDays,SortNo,Voucherno,Vindex,fid,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],fcusid,fbrefid)SELECT 'Total','','','',sum(InvoiceAmount),sum(AdjustAmount),sum(BalanceAmount),sum(Tds),sum(DebitAmount),-3,3,'','','',sum([0-30 days]),sum([31-60 days]),sum([61-90 days]),sum([91-120 days]),sum([121-180 days]),sum([Above 180 days]),Max(2147483647),0 FROM @Result where SortNo=1 ;WITH CTE AS(SELECT isnull((select fname from fl_customermaster where fl_customermaster.fmasterid=fcusid),'') as fcusid,InvoiceAmount,AdjustAmount,BalanceAmount,TDS,DebitAmount,SortNo,[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days],ROW_NUMBER() OVER(ORDER BY fcusid,Vindex,LEFT(Voucherno,CASE PATINDEX('%[0-9]%',Voucherno) WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)-1 END),RIGHT(REPLICATE('0',50) +SUBSTRING(Voucherno,CASE PATINDEX('%[0-9]%',Voucherno)WHEN 0 THEN LEN(Voucherno) ELSE PATINDEX('%[0-9]%',Voucherno)END,LEN(Voucherno)),50)) AS RowNo FROM @Result WHERE SortNo <> 1)select (case when SortNo=3 then 'Total' else CAST(RowNo AS varchar(max)) end) AS SNO,(case when SortNo=3 then '' else  fcusid end) as CustomerName,InvoiceAmount,AdjustAmount,BalanceAmount,TDS "+tcs+",DebitAmount "+debitamoutc+",[0-30 days],[31-60 days],[61-90 days], [91-120 days], [121-180 days],[Above 180 days] from CTE where cte.InvoiceAmount is not null;";
                    }

                   
                   
                    dtstock1 = icommon.LoadStockLedger(query);

                }
                finally
                {
                    pictureBoxLoading.Visible = false;
                    this.Cursor = Cursors.Default;
                }


                

               

                if (dtstock1.Rows.Count > 0)
                {
                    startflg = 0;

                    prevpage = 0;

                    dgv_customerbillwise.Rows.Clear();

                    dgv_customerbillwise.Columns.Clear();

                    //stocklg.Clear();

                    for (int j = 0; j < dtstock1.Columns.Count; j++)
                    {
                        String colname = dtstock1.Columns[j].ColumnName;

                        dgv_customerbillwise.Columns.Add(colname, colname);

                        dgv_customerbillwise.Columns["" + colname + ""].SortMode = DataGridViewColumnSortMode.NotSortable;

                        if (sumflag == "1")
                        {
                            if ((colname == "Voucherno") || (colname == "Vindex") || (colname == "fid") || (colname == "fcusid") || (colname == "SortNo") || (colname == "fbrefid"))
                            {
                                dgv_customerbillwise.Columns["" + colname + ""].Visible = false;
                            }
                        }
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

                        if (sumflag == "1")
                        {
                            String rowid = dtstock1.Rows[j]["Vindex"].ToString();

                            var row = new DataGridViewRow();

                            dgv_customerbillwise.Rows.Add(row);

                            if (rowid == "")
                            {

                                dgv_customerbillwise.Rows[j].Selected = false;


                                dgv_customerbillwise.Rows[j].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);

                            }

                            for (int k = 0; k < dtstock1.Columns.Count; k++)
                            {
                                String colname = dtstock1.Columns[k].ColumnName;


                                String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                                if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                                {


                                    data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                                }

                                dgv_customerbillwise.Rows[j].Cells["" + colname + ""].Value = data;


                            }
                        }
                        else
                        {
                            String SNO = dtstock1.Rows[j]["SNO"].ToString();

                            var row = new DataGridViewRow();

                            dgv_customerbillwise.Rows.Add(row);
                            if (SNO == "Total")
                            {

                                dgv_customerbillwise.Rows[j].Selected = false;


                                dgv_customerbillwise.Rows[j].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);

                            }

                            for (int k = 0; k < dtstock1.Columns.Count; k++)
                            {
                                String colname = dtstock1.Columns[k].ColumnName;


                                String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                                if ((colname == "InvoiceAmount") || (colname == "AdjustAmount") || (colname == "BalanceAmount") || (colname == "TDS") || (colname == "DebitAmount") || (colname == "0-30 days") || (colname == "31-60 days") || (colname == "61-90 days") || (colname == "91-120 days") || (colname == "121-180 days") || (colname == "Above 180 days"))
                                {


                                    data = icommon.LoadDecimalDGVForStockReport(data, decimalzero);

                                }

                                dgv_customerbillwise.Rows[j].Cells["" + colname + ""].Value = data;


                            }
                        }

                        lbl_totapage.Text = "1";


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

                            if ((dgv_customerbillwise.Rows.Count) < dbclkindex)
                            {
                                try
                                {
                                    dgv_customerbillwise.Rows[dgv_customerbillwise.Rows.Count].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else if ((dgv_customerbillwise.Rows.Count) == dbclkindex)
                            {
                                try
                                {
                                    dgv_customerbillwise.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else
                            {
                                try
                                {
                                    dgv_customerbillwise.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }



                        }
                    }

                    customer_id = int.Parse(cmb_customer.SelectedValue.ToString());

                    fromdate = dt_frmdt.Value.ToString("yyyy-MM-dd");
                    todate = dt_todate.Value.ToString("yyyy-MM-dd");
                    dateformat = cmb_dtformat.Text;

                }
                else
                {
                    try
                    {
                        dgv_customerbillwise.Rows.Clear();

                        dgv_customerbillwise.Columns.Clear();
                    }
                    catch
                    {

                    }

                   

                    btn_next.Enabled = false;
                    btn_end.Enabled = false;

                    btn_srt.Enabled = false;
                    btn_prev.Enabled = false;

                }

            }
            catch
            {

            }
            //2026//
        }

        private void btn_print_Click(object sender, EventArgs e)
        {

            //2026//
            /*

            int count1 = 0;

           
         
           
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

                    worksheet.Cells[1, 7] = comname;
                    worksheet.Cells[1, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[1, 7].Font.Bold = true;
                    worksheet.Cells[1, 7].Font.Size = 12;

                    worksheet.Cells[2, 7] = add + "     " + mob;
                    worksheet.Cells[2, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    worksheet.Cells[3, 7] = "Customer Billwise Ageing Report";
                    worksheet.Cells[3, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[3, 7].Font.Bold = true;
                    worksheet.Cells[3, 7].Font.Size = 12;

                    worksheet.Cells[4, 7] = d;
                    worksheet.Cells[4, 7].Font.Bold = true;
                    worksheet.Cells[4, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    // Add column headers (ensure headers are added)
                    for (int i = 1; i <= dt.Columns.Count; i++)
                    {
                        Excel.Range headerCell = worksheet.Cells[6, i]; // Start at row 6 and offset by 4 columns
                        headerCell.Value = dt.Columns[i - 1].ColumnName;
                        headerCell.Font.Bold = true;
                        headerCell.Font.Size = 12;
                        headerCell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    }

                    count1 = 6;  // Start inserting data from row 6




                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        bool isSubTotalRow = false;

                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            string cellValue = dt.Rows[i][j].ToString();

                            worksheet.Cells[i + 7, j + 1] = cellValue;

                            // Check if the cell value is "Sub Total"
                            if (cellValue == "Sub Total" || cellValue == "Total")
                            {
                                isSubTotalRow = true;
                            }
                        }

                        // If the row is a "Sub Total" row, apply bold formatting to the entire row
                        if (isSubTotalRow)
                        {
                            Excel.Range rowRange = worksheet.Rows[i + 7]; // Adjust for correct row index
                            rowRange.Font.Bold = true;
                        }
                    }


                    // Add the rows starting after the empty columns
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            string columnName = dt.Columns[j].ColumnName;
                        
                            if (j < 4)
                            {
                                worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                            }
                            else if (columnName == "Ageing Days")
                            {
                                worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                            }
                            else
                            {
                                worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                            }
                           


                            string value = dt.Rows[i][j].ToString();
                           
                           
                                        //if (redbtn_voucherwise.Checked == true)
                                        //{
                            DateTime dat = new DateTime() ;


                            if (j == 2  || j==3)
                            {
                                if (value == dat.ToString() && value !="")
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1] = dat;
                                }
                                else if (value != dat.ToString() && value !="")
                                {
                                    
                                    
                                    //MyDate = DateTime.Parse(dgv_repsetting.Rows[i].Cells[j].Value.ToString());
                                    DateTime enteredDate = DateTime.Parse(value);
                                    string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                    value = "'" + my_string_date;
                                    
                                }
                            }

                            worksheet.Cells[i + 7, j +1] = value; // Adjusting row and column index
                        }
                            
                        }


                    // Make the Excel application visible to the user

                    worksheet.Columns.AutoFit();

                    // Save the workbook
                    workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                    xlapp.Quit();

                    mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu1.ShowDialog();
                }

                
            } 
            //2026//
            */


            /*
            //2026//
            flag = 0;

            try
            {


                if (dt_frmdt != null || dt_todate != null)
                {
                    DateTime dtime = new DateTime();
                    DateTime dtime2 = new DateTime();

                    dtime = dt_frmdt.Value.Date;
                    dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");

                    String day = "";
                    String month = "";
                    String year = "";

                    year = date1.Substring(0, 4);
                    month = date1.Substring(5, 2);
                    day = date1.Substring(8, 2);

                    date1 = "" + day + "/" + month + "/" + year + "";

                    string date2 = dtime2.ToString("yyyy-MM-dd");

                    year = date2.Substring(0, 4);
                    month = date2.Substring(5, 2);
                    day = date2.Substring(8, 2);

                    date2 = "" + day + "/" + month + "/" + year + "";

                    string d = "" + date1 + " To " + date2;


                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.InitialDirectory = @"C:\";

                    sfd.Filter = "Excel (.xlsx)|  *.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        
                        pictureBoxLoading.Visible = true;
                        pictureBoxLoading.BringToFront();
                        this.Cursor = Cursors.WaitCursor;

                       System.Windows.Forms.Application.DoEvents();
                        

                        try
                        {



                            if (flag == 0)
                            {
                                try
                                {


                                    int a = dtstock1.Rows.Count;
                                    int b = dgv_customerbillwise.Rows.Count;

                                    Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();

                                    Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);

                                    Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                                    worksheet = workbook.Sheets["Sheet1"];
                                    worksheet = workbook.ActiveSheet;
                                    worksheet.Name = LabelHeading;

                                    DataTable dt2 = new DataTable();

                                    dt2 = icommon.CompanyReports();

                                    string comname = "";

                                    try
                                    {
                                        comname = dt2.Rows[0]["companyname"].ToString();
                                    }
                                    catch
                                    {
                                        comname = "";
                                    }
                                    string add = "";
                                    try
                                    {
                                        add = dt2.Rows[0]["Address"].ToString();
                                    }
                                    catch
                                    {
                                        add = "";
                                    }

                                    string mob = "";
                                    try
                                    {
                                        mob = dt2.Rows[0]["mobile"].ToString();
                                    }
                                    catch
                                    {
                                        mob = "";
                                    }

                                    worksheet.Cells[1, 5] = comname;
                                    worksheet.Cells[1, 5].HorizontalAlignment = -4108;
                                    worksheet.Cells[1, 5].Font.Bold = true;
                                    worksheet.Cells[1, 5].Font.Size = 12;

                                    worksheet.Cells[2, 5] = add + "     " + mob;
                                    worksheet.Cells[2, 5].HorizontalAlignment = -4108;

                                    worksheet.Cells[2, 5].Font.Bold = true;
                                    worksheet.Cells[2, 5].Font.Size = 12;

                                    worksheet.Cells[3, 5] = LabelHeading;
                                    worksheet.Cells[3, 5].Font.Bold = true;
                                    worksheet.Cells[3, 5].HorizontalAlignment = -4108;

                                    worksheet.Cells[4, 5] = d;
                                    worksheet.Cells[4, 5].Font.Bold = true;
                                    worksheet.Cells[4, 5].HorizontalAlignment = -4108;


                                    


                                    int count1 = 5 + 2;



                                    int cntv = 1;

                                    for (int i = 1; i < dgv_customerbillwise.Columns.Count + 1; i++)
                                    {


                                        string headertext = dgv_customerbillwise.Columns[i - 1].HeaderText;

                                        
                                            if ((headertext == "Voucherno") || (headertext == "Vindex") || (headertext == "fid") || (headertext == "fcusid") || (headertext == "SortNo") || (headertext == "fbrefid"))
                                            {
                                                continue;
                                            }

                                            
                                        
                                        

                                        worksheet.Cells[count1, cntv] = headertext;
                                        worksheet.Cells[count1, cntv].HorizontalAlignment = -4108;
                                        worksheet.Cells[count1, cntv].Font.NAME = "Calibri";
                                        worksheet.Cells[count1, cntv].Font.Bold = true;
                                        worksheet.Cells[count1, cntv].Font.Size = 12;

                                        cntv = cntv + 1;

                                    }

                                    int subtotalflg = 0;
                                    for (int i = 0; i < dtstock1.Rows.Count; i++)
                                    {
                                        String SNO = "";
                                        
                                        
                                        SNO = dtstock1.Rows[i]["SNO"].ToString();
                                            
                                        subtotalflg = 0;
                                        if ((SNO == "Sub Total")|| (SNO == "Total"))
                                        {
                                            subtotalflg = 1;
                                        }

                                        cntv = 0;
                                        for (int j = 0; j < dtstock1.Columns.Count; j++)
                                        {
                                            String fail = "1";
                                            string stringAfter = dtstock1.Columns[dtstock1.Columns[j].ToString()].DataType.ToString().Substring(dtstock1.Columns[dtstock1.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);

                                            string headertext = dgv_customerbillwise.Columns[j].HeaderText;

                                            if ((headertext == "Voucherno") || (headertext == "Vindex") || (headertext == "fid") || (headertext == "fcusid") || (headertext == "SortNo") || (headertext == "fbrefid"))
                                            {
                                                continue;
                                            }

                                           

                                            if (stringAfter == "Decimal")
                                            {
                                                worksheet.Cells[i + 1 + count1, cntv + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;



                                                fail = "2";

                                            }
                                            else if (stringAfter != "Decimal")
                                            {
                                                worksheet.Cells[i + 1 + count1, cntv + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                                            }


                                            if (fail == "2")
                                            {
                                                if (subtotalflg == 1)
                                                {
                                                    worksheet.Cells[i + 1 + count1, cntv + 1] = icommon.LoadDecimalDGVForStockReport(dtstock1.Rows[i][j].ToString(), decimalzero);

                                                    worksheet.Cells[i + 1 + count1, cntv + 1].NumberFormat = "#,##0.00";
                                                }
                                                else
                                                {
                                                    worksheet.Cells[i + 1 + count1, cntv + 1] = icommon.LoadDecimalDGVForStockReport(dtstock1.Rows[i][j].ToString(), decimalzero);

                                                    worksheet.Cells[i + 1 + count1, cntv + 1].NumberFormat = "#,##0.00";
                                                }

                                            }
                                            else
                                            {

                                                if ((dtstock1.Columns[j].ColumnName == "Date") || (dtstock1.Columns[j].ColumnName == "DueDate"))
                                                {
                                                    if ((subtotalflg != 1))
                                                    {
                                                        string inputString = dtstock1.Rows[i][j].ToString();

                                                        DateTime MyDate;

                                                        if (DateTime.TryParse(dtstock1.Rows[i][j].ToString(), out MyDate))
                                                        {

                                                        }
                                                        DateTime dat = MyDate;

                                                        if (inputString == dat.ToString())
                                                        {
                                                            worksheet.Cells[i + 1 + count1, cntv + 1] = MyDate;
                                                        }
                                                        else if (inputString != dat.ToString())
                                                        {



                                                            DateTime enteredDate = DateTime.Parse(inputString);

                                                            string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                                            string my_fixed_date = "'" + my_string_date;
                                                            worksheet.Cells[i + 1 + count1, cntv + 1] = my_fixed_date;

                                                        }
                                                    }
                                                    else
                                                    {
                                                        worksheet.Cells[i + 1 + count1, cntv + 1] = dtstock1.Rows[i][j].ToString();
                                                    }
                                                }
                                                else
                                                {
                                                    worksheet.Cells[i + 1 + count1, cntv + 1] = dtstock1.Rows[i][j].ToString();
                                                }


                                            }

                                            if (subtotalflg == 1)
                                            {
                                                worksheet.Cells[i + 1 + count1, cntv + 1].Font.NAME = "Calibri";
                                                worksheet.Cells[i + 1 + count1, cntv + 1].Font.Bold = true;
                                                worksheet.Cells[i + 1 + count1, cntv + 1].Font.Size = 11;

                                            }
                                            



                                            cntv = cntv + 1;


                                        }
                                    }



                                    worksheet.Columns.AutoFit();



                                    workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                                    xlapp.Quit();

                                    

                                }
                                catch (Exception ex)
                                {
                                }
                            }

                        }
                        finally
                        {
                            pictureBoxLoading.Visible = false;
                            this.Cursor = Cursors.Default;
                        }
                        mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu1.ShowDialog();


                    }





                }

            }
            catch
            {

            }
            //2026//
            */





            /*flag = 0;

            try
            {
                if (dtstock1 == null || dtstock1.Rows.Count == 0)
                {
                    return;
                }

                // Both dates must be available
                if (dt_frmdt != null && dt_todate != null)
                {
                    DateTime dtime = dt_frmdt.Value.Date;
                    DateTime dtime2 = dt_todate.Value.Date;

                    string date1 = dtime.ToString("dd/MM/yyyy");
                    string date2 = dtime2.ToString("dd/MM/yyyy");

                    string d = date1 + " To " + date2;

                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.InitialDirectory = @"C:\";
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.DefaultExt = "xlsx";
                    sfd.AddExtension = true;

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        pictureBoxLoading.Visible = true;
                        pictureBoxLoading.BringToFront();

                        this.Cursor = Cursors.WaitCursor;

                        Microsoft.Office.Interop.Excel.Application xlapp = null;
                        Microsoft.Office.Interop.Excel.Workbook workbook = null;
                        Microsoft.Office.Interop.Excel.Worksheet worksheet = null;

                        try
                        {
                            if (flag == 0)
                            {
                                // =====================================================
                                // CREATE EXCEL
                                // =====================================================

                                xlapp = new Microsoft.Office.Interop.Excel.Application();

                                // VERY IMPORTANT FOR SPEED
                                xlapp.ScreenUpdating = false;
                                xlapp.DisplayAlerts = false;
                                xlapp.EnableEvents = false;

                              

                                // Create workbook
                                workbook = xlapp.Workbooks.Add(
                                    Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);

                                worksheet =
                                    (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;

                                worksheet.Name = LabelHeading;

                                // =====================================================
                                // COMPANY DETAILS
                                // =====================================================

                                DataTable dt2 = new DataTable();

                                try
                                {
                                    dt2 = icommon.CompanyReports();
                                }
                                catch
                                {
                                    dt2 = null;
                                }

                                string comname = "";
                                string add = "";
                                string mob = "";

                                if (dt2 != null && dt2.Rows.Count > 0)
                                {
                                    try
                                    {
                                        comname = dt2.Rows[0]["companyname"].ToString();
                                    }
                                    catch
                                    {
                                        comname = "";
                                    }

                                    try
                                    {
                                        add = dt2.Rows[0]["Address"].ToString();
                                    }
                                    catch
                                    {
                                        add = "";
                                    }

                                    try
                                    {
                                        mob = dt2.Rows[0]["mobile"].ToString();
                                    }
                                    catch
                                    {
                                        mob = "";
                                    }
                                }

                                // =====================================================
                                // REPORT HEADER
                                // =====================================================

                                worksheet.Cells[1, 5] = comname;
                                worksheet.Cells[1, 5].HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                worksheet.Cells[1, 5].Font.Bold = true;
                                worksheet.Cells[1, 5].Font.Size = 12;

                                worksheet.Cells[2, 5] = add + "     " + mob;
                                worksheet.Cells[2, 5].HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                worksheet.Cells[2, 5].Font.Bold = true;
                                worksheet.Cells[2, 5].Font.Size = 12;

                                worksheet.Cells[3, 5] = LabelHeading;
                                worksheet.Cells[3, 5].HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                worksheet.Cells[3, 5].Font.Bold = true;
                                worksheet.Cells[3, 5].Font.Size = 12;

                                worksheet.Cells[4, 5] = d;
                                worksheet.Cells[4, 5].HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                worksheet.Cells[4, 5].Font.Bold = true;

                                // =====================================================
                                // FIND VISIBLE COLUMNS
                                // =====================================================

                                List<int> visibleColumns = new List<int>();

                                for (int j = 0; j < dtstock1.Columns.Count; j++)
                                {
                                    string columnName =
                                        dtstock1.Columns[j].ColumnName;

                                    if (columnName == "Voucherno" ||
                                        columnName == "Vindex" ||
                                        columnName == "fid" ||
                                        columnName == "fcusid" ||
                                        columnName == "SortNo" ||
                                        columnName == "fbrefid")
                                    {
                                        continue;
                                    }

                                    visibleColumns.Add(j);
                                }

                                int columnCount = visibleColumns.Count;
                                int rowCount = dtstock1.Rows.Count;

                                // Excel data starts from row 7
                                int startRow = 7;

                                // =====================================================
                                // CREATE COMPLETE DATA ARRAY IN MEMORY
                                // =====================================================

                                object[,] excelData =
                                    new object[rowCount + 1, columnCount];

                                // =====================================================
                                // HEADERS
                                // =====================================================

                                for (int c = 0; c < columnCount; c++)
                                {
                                    int sourceColumn = visibleColumns[c];

                                    excelData[0, c] =
                                        dgv_customerbillwise.Columns[sourceColumn].HeaderText;
                                }

                                // =====================================================
                                // DATA
                                // =====================================================

                                for (int r = 0; r < rowCount; r++)
                                {
                                    string sno = "";

                                    try
                                    {
                                        sno = dtstock1.Rows[r]["SNO"].ToString();
                                    }
                                    catch
                                    {
                                        sno = "";
                                    }

                                    bool subtotalRow =
                                        sno == "Sub Total" ||
                                        sno == "Total";

                                    for (int c = 0; c < columnCount; c++)
                                    {
                                        int sourceColumn = visibleColumns[c];

                                        DataColumn dataColumn =
                                            dtstock1.Columns[sourceColumn];

                                        object sourceValue =
                                            dtstock1.Rows[r][sourceColumn];

                                        // =============================================
                                        // NULL
                                        // =============================================

                                        if (sourceValue == null ||
                                            sourceValue == DBNull.Value)
                                        {
                                            excelData[r + 1, c] = "";
                                            continue;
                                        }

                                        string value =
                                            sourceValue.ToString();

                                        // =============================================
                                        // DECIMAL
                                        // =============================================

                                        if (dataColumn.DataType == typeof(decimal))
                                        {
                                            decimal decimalValue;

                                            if (decimal.TryParse(
                                                value,
                                                out decimalValue))
                                            {
                                                excelData[r + 1, c] =
                                                    decimalValue;
                                            }
                                            else
                                            {
                                                excelData[r + 1, c] = 0;
                                            }
                                        }

                                        // =============================================
                                        // DATE
                                        // =============================================

                                        else if (dataColumn.ColumnName == "Date" ||
                                                 dataColumn.ColumnName == "DueDate")
                                        {
                                            if (!subtotalRow)
                                            {
                                                DateTime dateValue;

                                                if (DateTime.TryParse(
                                                    value,
                                                    out dateValue))
                                                {
                                                    excelData[r + 1, c] =
                                                        dateValue;
                                                }
                                                else
                                                {
                                                    excelData[r + 1, c] =
                                                        value;
                                                }
                                            }
                                            else
                                            {
                                                excelData[r + 1, c] =
                                                    value;
                                            }
                                        }

                                        // =============================================
                                        // NORMAL TEXT
                                        // =============================================

                                        else
                                        {
                                            excelData[r + 1, c] =
                                                value;
                                        }
                                    }
                                }

                                // =====================================================
                                // WRITE ALL DATA TO EXCEL IN ONE OPERATION
                                // =====================================================

                                Microsoft.Office.Interop.Excel.Range startCell =
                                    worksheet.Cells[startRow, 1];

                                Microsoft.Office.Interop.Excel.Range endCell =
                                    worksheet.Cells[
                                        startRow + rowCount,
                                        columnCount];

                                Microsoft.Office.Interop.Excel.Range writeRange =
                                    worksheet.Range[startCell, endCell];

                                writeRange.Value2 = excelData;

                                // =====================================================
                                // HEADER FORMATTING
                                // =====================================================

                                Microsoft.Office.Interop.Excel.Range headerRange =
                                    worksheet.Range[
                                        worksheet.Cells[startRow, 1],
                                        worksheet.Cells[
                                            startRow,
                                            columnCount]];

                                headerRange.Font.Name = "Calibri";
                                headerRange.Font.Bold = true;
                                headerRange.Font.Size = 12;

                                headerRange.HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                                // =====================================================
                                // FORMAT COLUMNS
                                // =====================================================

                                for (int c = 0; c < columnCount; c++)
                                {
                                    int sourceColumn =
                                        visibleColumns[c];

                                    DataColumn dc =
                                        dtstock1.Columns[sourceColumn];

                                    // Decimal columns
                                    if (dc.DataType == typeof(decimal))
                                    {
                                        Microsoft.Office.Interop.Excel.Range decimalRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    startRow + 1,
                                                    c + 1],

                                                worksheet.Cells[
                                                    startRow + rowCount,
                                                    c + 1]];

                                        decimalRange.NumberFormat =
                                            "#,##0.00";

                                        decimalRange.HorizontalAlignment =
                                            Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                    }

                                    // Date columns
                                    if (dc.ColumnName == "Date" ||
                                        dc.ColumnName == "DueDate")
                                    {
                                        Microsoft.Office.Interop.Excel.Range dateRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    startRow + 1,
                                                    c + 1],

                                                worksheet.Cells[
                                                    startRow + rowCount,
                                                    c + 1]];

                                        dateRange.NumberFormat =
                                            "dd/mm/yyyy";
                                    }
                                }

                                // =====================================================
                                // FORMAT TOTAL / SUBTOTAL ROWS
                                // =====================================================

                                for (int r = 0; r < rowCount; r++)
                                {
                                    string sno = "";

                                    try
                                    {
                                        sno = dtstock1.Rows[r]["SNO"].ToString();
                                    }
                                    catch
                                    {
                                        sno = "";
                                    }

                                    if (sno == "Sub Total" ||
                                        sno == "Total")
                                    {
                                        Microsoft.Office.Interop.Excel.Range totalRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    startRow + 1 + r,
                                                    1],

                                                worksheet.Cells[
                                                    startRow + 1 + r,
                                                    columnCount]];

                                        totalRange.Font.Name =
                                            "Calibri";

                                        totalRange.Font.Bold =
                                            true;

                                        totalRange.Font.Size =
                                            11;
                                    }
                                }

                                Microsoft.Office.Interop.Excel.Range fullRange =
    worksheet.Range[
        worksheet.Cells[startRow, 1],
        worksheet.Cells[startRow + rowCount, columnCount]
    ];

                                fullRange.Columns.AutoFit();

                                // =====================================================
                                // FREE LARGE ARRAY
                                // =====================================================

                                excelData = null;

                                // =====================================================
                                // SAVE XLSX
                                // =====================================================

                                workbook.SaveAs(
                                    sfd.FileName,
                                    Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook,
                                    Type.Missing,
                                    Type.Missing,
                                    false,
                                    false,
                                    Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                                    Type.Missing,
                                    Type.Missing,
                                    Type.Missing,
                                    Type.Missing,
                                    Type.Missing);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Excel Export Error:\n\n" + ex.Message,
                                "Export Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                        finally
                        {
                            // =========================================================
                            // CLOSE EXCEL
                            // =========================================================

                            try
                            {
                                if (workbook != null)
                                {
                                    workbook.Close(false);
                                }
                            }
                            catch
                            {
                            }

                            try
                            {
                                if (xlapp != null)
                                {
                                    xlapp.Calculation =
                                        Microsoft.Office.Interop.Excel.XlCalculation.xlCalculationAutomatic;

                                    xlapp.ScreenUpdating = true;
                                    xlapp.EnableEvents = true;
                                    xlapp.DisplayAlerts = true;

                                    xlapp.Quit();
                                }
                            }
                            catch
                            {
                            }

                            // =========================================================
                            // RELEASE COM OBJECTS
                            // =========================================================

                            try
                            {
                                if (worksheet != null)
                                {
                                    System.Runtime.InteropServices.Marshal.ReleaseComObject(
                                        worksheet);
                                }
                            }
                            catch
                            {
                            }

                            try
                            {
                                if (workbook != null)
                                {
                                    System.Runtime.InteropServices.Marshal.ReleaseComObject(
                                        workbook);
                                }
                            }
                            catch
                            {
                            }

                            try
                            {
                                if (xlapp != null)
                                {
                                    System.Runtime.InteropServices.Marshal.ReleaseComObject(
                                        xlapp);
                                }
                            }
                            catch
                            {
                            }

                            worksheet = null;
                            workbook = null;
                            xlapp = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                        }

                        // =============================================================
                        // FINISH
                        // =============================================================

                        pictureBoxLoading.Visible = false;
                        this.Cursor = Cursors.Default;

                        mfrmu1.StartPosition =
                            FormStartPosition.CenterScreen;

                        mfrmu1.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                MessageBox.Show(
                    "Export Error:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }*/

            // Export: Excel (.xlsx), PDF or CSV, as in the web version (frm_CustomerBillwiseAgeing.Export.cs). The Office
            // export (ExportExcelFile) is kept below but no longer used: the .xlsx is written without Office.
            ShowExportMenu();

        }


        private void ExportExcelFile()
        {
            flag = 0;

            Microsoft.Office.Interop.Excel.Application xlapp = null;
            Microsoft.Office.Interop.Excel.Workbook workbook = null;
            Microsoft.Office.Interop.Excel.Worksheet worksheet = null;

            try
            {
                // =========================================================
                // CHECK DATA
                // =========================================================

                if (dtstock1 == null || dtstock1.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No data available to export.",
                        "Export",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =========================================================
                // CHECK DATE
                // =========================================================

                if (dt_frmdt == null || dt_todate == null)
                {
                    MessageBox.Show(
                        "Please select From Date and To Date.",
                        "Export",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DateTime dtime = dt_frmdt.Value.Date;
                DateTime dtime2 = dt_todate.Value.Date;

                string date1 = dtime.ToString("dd/MM/yyyy");
                string date2 = dtime2.ToString("dd/MM/yyyy");

                string d = date1 + " To " + date2;

                // =========================================================
                // SAVE FILE DIALOG
                // =========================================================

                SaveFileDialog sfd = new SaveFileDialog();

                sfd.InitialDirectory = @"C:\";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.DefaultExt = "xlsx";
                sfd.AddExtension = true;
                

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // =========================================================
                // LOADING
                // =========================================================

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();

                this.Cursor = Cursors.WaitCursor;

                // =========================================================
                // CREATE EXCEL
                // =========================================================

                xlapp = new Microsoft.Office.Interop.Excel.Application();

                xlapp.ScreenUpdating = false;
                xlapp.DisplayAlerts = false;
                xlapp.EnableEvents = false;

                workbook = xlapp.Workbooks.Add(
                    Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet);

                worksheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)
                    workbook.ActiveSheet;

                // =========================================================
                // SHEET NAME
                // =========================================================

                string sheetName = LabelHeading;

                if (string.IsNullOrWhiteSpace(sheetName))
                {
                    sheetName = "Customer Billwise Ageing";
                }

                if (sheetName.Length > 31)
                {
                    sheetName = sheetName.Substring(0, 31);
                }

                // Remove invalid Excel sheet characters
                sheetName = sheetName.Replace("\\", "")
                                     .Replace("/", "")
                                     .Replace("?", "")
                                     .Replace("*", "")
                                     .Replace("[", "")
                                     .Replace("]", "")
                                     .Replace(":", "");

                if (string.IsNullOrWhiteSpace(sheetName))
                {
                    sheetName = "Report";
                }

                worksheet.Name = sheetName;

                // =========================================================
                // COMPANY DETAILS
                // =========================================================

                DataTable dt2 = new DataTable();

                try
                {
                    dt2 = icommon.CompanyReports();
                }
                catch
                {
                    dt2 = null;
                }

                string comname = "";
                string add = "";
                string mob = "";

                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    // -----------------------------------------------------
                    // COMPANY NAME
                    // -----------------------------------------------------

                    try
                    {
                        comname = dt2.Rows[0]["companyname"].ToString();
                    }
                    catch
                    {
                        comname = "";
                    }

                    // -----------------------------------------------------
                    // ADDRESS
                    // -----------------------------------------------------

                    try
                    {
                        add = dt2.Rows[0]["Address"].ToString();
                    }
                    catch
                    {
                        add = "";
                    }

                    // -----------------------------------------------------
                    // MOBILE
                    // -----------------------------------------------------

                    try
                    {
                        mob = dt2.Rows[0]["mobile"].ToString();
                    }
                    catch
                    {
                        mob = "";
                    }
                }

                

                string addressText = add ?? "";

                
                addressText = addressText.Replace(
                    "\\r\\n",
                    "\r\n");

               
                addressText = addressText.Replace(
                    "/r/n",
                    "\r\n");

               
                addressText = addressText.Replace(
                    "\\n",
                    "\r\n");

                
                addressText = addressText.Replace(
                    "/n",
                    "\r\n");

                // Normalize actual CR/LF
                addressText = addressText.Replace(
                    "\r\n",
                    "\n");

                addressText = addressText.Replace(
                    "\r",
                    "\n");

                // Convert back to Windows newline
                addressText = addressText.Replace(
                    "\n",
                    "\r\n");

                // Remove unnecessary spaces around lines
                string[] addressLines;

                if (string.IsNullOrWhiteSpace(addressText))
                {
                    addressLines = new string[] { "" };
                }
                else
                {
                    string[] tempLines = addressText.Split(
                        new string[] { "\r\n" },
                        StringSplitOptions.None);

                    List<string> cleanLines = new List<string>();

                    foreach (string line in tempLines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            cleanLines.Add(line.Trim());
                        }
                    }

                    if (cleanLines.Count == 0)
                    {
                        addressLines = new string[] { "" };
                    }
                    else
                    {
                        addressLines = cleanLines.ToArray();
                    }
                }

                

                string finalAddress = string.Join(
                    "\r\n",
                    addressLines);

                // =========================================================
                // FIND VISIBLE COLUMNS
                // =========================================================

                List<int> visibleColumns = new List<int>();

                for (int j = 0;
                     j < dtstock1.Columns.Count;
                     j++)
                {
                    string columnName =
                        dtstock1.Columns[j].ColumnName;

                    // -----------------------------------------------------
                    // SKIP INTERNAL COLUMNS
                    // -----------------------------------------------------

                    if (columnName == "Voucherno" ||
                        columnName == "Vindex" ||
                        columnName == "fid" ||
                        columnName == "fcusid" ||
                        columnName == "SortNo" ||
                        columnName == "fbrefid")
                    {
                        continue;
                    }

                    visibleColumns.Add(j);
                }

                int columnCount = visibleColumns.Count;

                int rowCount = dtstock1.Rows.Count;

                

                int companyRow = 1;
                int addressRow = 2;
                int mobileRow = 3;
                int dateRow = 4;
                int blankRow = 5;
                int startRow = 6;
                int firstDataRow = 7;
                int lastDataRow = startRow + rowCount;

                // =========================================================
                // COMPANY NAME
                // =========================================================

                Microsoft.Office.Interop.Excel.Range companyRange = null;

                try
                {
                    companyRange = worksheet.Range[
                        worksheet.Cells[companyRow, 1],
                        worksheet.Cells[companyRow, columnCount]
                    ];

                    companyRange.Merge();

                    companyRange.Value2 = comname;

                    companyRange.Font.Name = "Calibri";
                    companyRange.Font.Size = 14;
                    companyRange.Font.Bold = true;

                    companyRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    companyRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    companyRange.WrapText = false;

                    worksheet.Rows[companyRow].RowHeight = 25;
                }
                finally
                {
                    ReleaseExcelObject(companyRange);
                }

                

                Microsoft.Office.Interop.Excel.Range addressRange = null;

                try
                {
                    addressRange = worksheet.Range[
                        worksheet.Cells[addressRow, 1],
                        worksheet.Cells[addressRow, columnCount]
                    ];

                    addressRange.Merge();

                    // IMPORTANT
                    // This puts \r\n inside ONE Excel cell.
                    addressRange.Value2 = finalAddress;

                    addressRange.Font.Name = "Calibri";
                    addressRange.Font.Size = 11;
                    addressRange.Font.Bold = false;

                    addressRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    addressRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    // IMPORTANT
                    // Must be TRUE to display multiple lines.
                    addressRange.WrapText = true;

                    // -----------------------------------------------------
                    // MANUAL ROW HEIGHT
                    //
                    // DO NOT USE AutoFit()
                    // -----------------------------------------------------

                    int lineCount = addressLines.Length;

                    if (lineCount < 1)
                    {
                        lineCount = 1;
                    }

                    double addressHeight = lineCount * 18;

                    if (addressHeight < 20)
                    {
                        addressHeight = 20;
                    }

                    if (addressHeight > 150)
                    {
                        addressHeight = 150;
                    }

                    worksheet.Rows[addressRow].RowHeight =
                        addressHeight;
                }
                finally
                {
                    ReleaseExcelObject(addressRange);
                }

                // =========================================================
                // MOBILE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range mobileRange = null;

                try
                {
                    mobileRange = worksheet.Range[
                        worksheet.Cells[mobileRow, 1],
                        worksheet.Cells[mobileRow, columnCount]
                    ];

                    mobileRange.Merge();

                    mobileRange.Value2 =
                        "Mobile : " + mob;

                    mobileRange.Font.Name = "Calibri";
                    mobileRange.Font.Size = 11;
                    mobileRange.Font.Bold = false;

                    mobileRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    mobileRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    mobileRange.WrapText = false;

                    worksheet.Rows[mobileRow].RowHeight = 20;
                }
                finally
                {
                    ReleaseExcelObject(mobileRange);
                }

                // =========================================================
                // FROM / TO DATE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range dateRange = null;

                try
                {
                    dateRange = worksheet.Range[
                        worksheet.Cells[dateRow, 1],
                        worksheet.Cells[dateRow, columnCount]
                    ];

                    dateRange.Merge();

                    dateRange.Value2 =
                        "From : " +
                        dtime.ToString("dd-MM-yyyy") +
                        "    To : " +
                        dtime2.ToString("dd-MM-yyyy");

                    dateRange.Font.Name = "Calibri";
                    dateRange.Font.Size = 11;
                    dateRange.Font.Bold = true;

                    dateRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    dateRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    dateRange.WrapText = false;

                    worksheet.Rows[dateRow].RowHeight = 20;
                }
                finally
                {
                    ReleaseExcelObject(dateRange);
                }

                // =========================================================
                // BLANK ROW
                // =========================================================

                worksheet.Rows[blankRow].RowHeight = 8;

                // =========================================================
                // CREATE DATA ARRAY
                // =========================================================

                object[,] excelData =
                    new object[rowCount + 1, columnCount];

                // =========================================================
                // HEADERS
                // =========================================================

                for (int c = 0;
                     c < columnCount;
                     c++)
                {
                    int sourceColumn =
                        visibleColumns[c];

                    string headerText = "";

                    try
                    {
                        headerText =
                            dgv_customerbillwise
                            .Columns[sourceColumn]
                            .HeaderText;
                    }
                    catch
                    {
                        headerText =
                            dtstock1.Columns[sourceColumn]
                            .ColumnName;
                    }

                    excelData[0, c] = headerText;
                }

                // =========================================================
                // DATA
                // =========================================================

                for (int r = 0;
                     r < rowCount;
                     r++)
                {
                    string sno = "";

                    try
                    {
                        sno =
                            dtstock1.Rows[r]["SNO"]
                            .ToString();
                    }
                    catch
                    {
                        sno = "";
                    }

                    bool subtotalRow =
                        sno.Equals(
                            "Sub Total",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        sno.Equals(
                            "Total",
                            StringComparison.OrdinalIgnoreCase);

                    for (int c = 0;
                         c < columnCount;
                         c++)
                    {
                        int sourceColumn =
                            visibleColumns[c];

                        DataColumn dataColumn =
                            dtstock1.Columns[sourceColumn];

                        object sourceValue =
                            dtstock1.Rows[r][sourceColumn];

                        // =================================================
                        // NULL
                        // =================================================

                        if (sourceValue == null ||
                            sourceValue == DBNull.Value)
                        {
                            excelData[r + 1, c] = "";
                            continue;
                        }

                        string value =
                            sourceValue.ToString();

                        // =================================================
                        // DECIMAL
                        // =================================================

                        if (dataColumn.DataType == typeof(decimal))
                        {
                            decimal decimalValue;

                            if (decimal.TryParse(
                                value,
                                out decimalValue))
                            {
                                excelData[r + 1, c] =
                                    Convert.ToDouble(decimalValue);
                            }
                            else
                            {
                                excelData[r + 1, c] = 0;
                            }

                            continue;
                        }

                        // =================================================
                        // DOUBLE
                        // =================================================

                        if (dataColumn.DataType == typeof(double))
                        {
                            double doubleValue;

                            if (double.TryParse(
                                value,
                                out doubleValue))
                            {
                                excelData[r + 1, c] =
                                    doubleValue;
                            }
                            else
                            {
                                excelData[r + 1, c] = 0;
                            }

                            continue;
                        }

                        // =================================================
                        // INTEGER / OTHER NUMBERS
                        // =================================================

                        if (dataColumn.DataType == typeof(int) ||
                            dataColumn.DataType == typeof(long) ||
                            dataColumn.DataType == typeof(short) ||
                            dataColumn.DataType == typeof(byte) ||
                            dataColumn.DataType == typeof(float))
                        {
                            try
                            {
                                excelData[r + 1, c] =
                                    Convert.ToDouble(sourceValue);
                            }
                            catch
                            {
                                excelData[r + 1, c] =
                                    value;
                            }

                            continue;
                        }

                        // =================================================
                        // DATE
                        // =================================================

                        if (dataColumn.ColumnName.Equals(
                                "Date",
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            dataColumn.ColumnName.Equals(
                                "DueDate",
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            dataColumn.ColumnName.Equals(
                                "fduedate",
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            dataColumn.ColumnName.Equals(
                                "Due Date",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            if (!subtotalRow &&
                                !string.IsNullOrWhiteSpace(value))
                            {
                                DateTime dateValue;

                                if (sourceValue is DateTime)
                                {
                                    dateValue =
                                        (DateTime)sourceValue;

                                    excelData[r + 1, c] =
                                        dateValue.ToOADate();
                                }
                                else if (
                                    DateTime.TryParse(
                                        value,
                                        out dateValue))
                                {
                                    excelData[r + 1, c] =
                                        dateValue.ToOADate();
                                }
                                else
                                {
                                    excelData[r + 1, c] =
                                        value;
                                }
                            }
                            else
                            {
                                excelData[r + 1, c] =
                                    value;
                            }

                            continue;
                        }

                        // =================================================
                        // NORMAL TEXT
                        // =================================================

                        if (value.Length > 32767)
                        {
                            value =
                                value.Substring(
                                    0,
                                    32767);
                        }

                        excelData[r + 1, c] =
                            value;
                    }
                }

                // =========================================================
                // WRITE DATA
                // =========================================================

                Microsoft.Office.Interop.Excel.Range writeRange = null;

                try
                {
                    writeRange = worksheet.Range[
                        worksheet.Cells[startRow, 1],
                        worksheet.Cells[
                            startRow + rowCount,
                            columnCount]
                    ];

                    writeRange.Value2 = excelData;
                }
                finally
                {
                    ReleaseExcelObject(writeRange);
                }

                // =========================================================
                // HEADER FORMAT
                // =========================================================

                Microsoft.Office.Interop.Excel.Range headerRange = null;

                try
                {
                    headerRange = worksheet.Range[
                        worksheet.Cells[startRow, 1],
                        worksheet.Cells[startRow, columnCount]
                    ];

                    headerRange.Font.Name = "Calibri";
                    headerRange.Font.Bold = true;
                    headerRange.Font.Size = 12;

                    headerRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    headerRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    headerRange.WrapText = true;

                    worksheet.Rows[startRow].RowHeight = 30;
                }
                finally
                {
                    ReleaseExcelObject(headerRange);
                }

                // =========================================================
                // FORMAT DATA COLUMNS
                // =========================================================

                for (int c = 0;
                     c < columnCount;
                     c++)
                {
                    int sourceColumn =
                        visibleColumns[c];

                    DataColumn dc =
                        dtstock1.Columns[sourceColumn];

                    // =====================================================
                    // DECIMAL / DOUBLE
                    // =====================================================

                    if (dc.DataType == typeof(decimal) ||
                        dc.DataType == typeof(double))
                    {
                        Microsoft.Office.Interop.Excel.Range decimalRange = null;

                        try
                        {
                            decimalRange = worksheet.Range[
                                worksheet.Cells[
                                    firstDataRow,
                                    c + 1],

                                worksheet.Cells[
                                    startRow + rowCount,
                                    c + 1]
                            ];

                            decimalRange.NumberFormat =
                                "#,##0.00";

                            decimalRange.HorizontalAlignment =
                                Microsoft.Office.Interop.Excel
                                .XlHAlign.xlHAlignRight;
                        }
                        finally
                        {
                            ReleaseExcelObject(decimalRange);
                        }
                    }

                    // =====================================================
                    // DATE
                    // =====================================================

                    if (dc.ColumnName.Equals(
                            "Date",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        dc.ColumnName.Equals(
                            "DueDate",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        dc.ColumnName.Equals(
                            "fduedate",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        dc.ColumnName.Equals(
                            "Due Date",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        Microsoft.Office.Interop.Excel.Range excelDateRange = null;

                        try
                        {
                            excelDateRange = worksheet.Range[
                                worksheet.Cells[
                                    firstDataRow,
                                    c + 1],

                                worksheet.Cells[
                                    startRow + rowCount,
                                    c + 1]
                            ];

                            excelDateRange.NumberFormat =
                                "dd-mm-yyyy";

                            excelDateRange.HorizontalAlignment =
                                Microsoft.Office.Interop.Excel
                                .XlHAlign.xlHAlignCenter;
                        }
                        finally
                        {
                            ReleaseExcelObject(excelDateRange);
                        }
                    }
                }

                // =========================================================
                // SUB TOTAL / TOTAL FORMAT
                // =========================================================

                for (int r = 0;
                     r < rowCount;
                     r++)
                {
                    string sno = "";

                    try
                    {
                        sno =
                            dtstock1.Rows[r]["SNO"]
                            .ToString();
                    }
                    catch
                    {
                        sno = "";
                    }

                    if (sno.Equals(
                            "Sub Total",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        sno.Equals(
                            "Total",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        Microsoft.Office.Interop.Excel.Range totalRange = null;

                        try
                        {
                            int excelTotalRow =
                                startRow + 1 + r;

                            totalRange = worksheet.Range[
                                worksheet.Cells[
                                    excelTotalRow,
                                    1],

                                worksheet.Cells[
                                    excelTotalRow,
                                    columnCount]
                            ];

                            totalRange.Font.Name = "Calibri";
                            totalRange.Font.Bold = true;
                            totalRange.Font.Size = 11;

                            totalRange.Borders[
                                Microsoft.Office.Interop.Excel
                                .XlBordersIndex.xlEdgeTop
                            ].LineStyle =
                                Microsoft.Office.Interop.Excel
                                .XlLineStyle.xlContinuous;
                        }
                        finally
                        {
                            ReleaseExcelObject(totalRange);
                        }
                    }
                }

                // =========================================================
                // TABLE BORDERS
                // =========================================================

                Microsoft.Office.Interop.Excel.Range fullTableRange = null;

                try
                {
                    fullTableRange = worksheet.Range[
                        worksheet.Cells[startRow, 1],

                        worksheet.Cells[
                            startRow + rowCount,
                            columnCount]
                    ];

                    fullTableRange.Borders.LineStyle =
                        Microsoft.Office.Interop.Excel
                        .XlLineStyle.xlContinuous;

                    fullTableRange.Borders.Weight =
                        Microsoft.Office.Interop.Excel
                        .XlBorderWeight.xlThin;
                }
                finally
                {
                    ReleaseExcelObject(fullTableRange);
                }

                // =========================================================
                // COLUMN WIDTH
                //
                // NO AutoFit()
                // =========================================================

                for (int c = 0;
                     c < columnCount;
                     c++)
                {
                    Microsoft.Office.Interop.Excel.Range column = null;

                    try
                    {
                        column =
                            worksheet.Columns[c + 1];

                        string header = "";

                        try
                        {
                            header =
                                dgv_customerbillwise
                                .Columns[
                                    visibleColumns[c]]
                                .HeaderText;
                        }
                        catch
                        {
                            header =
                                dtstock1.Columns[
                                    visibleColumns[c]]
                                .ColumnName;
                        }

                        double columnWidth = 12;

                        // =================================================
                        // COLUMN WIDTHS
                        // =================================================

                        if (header.Equals(
                                "SNO",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 7;
                        }
                        else if (header.Equals(
                                "BillNo",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 9;
                        }
                        else if (header.Equals(
                                "Date",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 12;
                        }
                        else if (header.Equals(
                                "DueDate",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 12;
                        }
                        else if (header.Equals(
                                "CustomerName",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 20;
                        }
                        else if (header.Equals(
                                "InvoiceAmount",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 16;
                        }
                        else if (header.Equals(
                                "AdjustAmount",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 16;
                        }
                        else if (header.Equals(
                                "BalanceAmount",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 16;
                        }
                        else if (header.Equals(
                                "TDS",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 10;
                        }
                        else if (header.Equals(
                                "DebitAmount",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 15;
                        }
                        else if (header.Equals(
                                "AgeingDays",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            columnWidth = 12;
                        }
                        else if (header.Contains("0-30"))
                        {
                            columnWidth = 13;
                        }
                        else if (header.Contains("31-60"))
                        {
                            columnWidth = 13;
                        }
                        else if (header.Contains("61-90"))
                        {
                            columnWidth = 13;
                        }
                        else if (header.Contains("91-120"))
                        {
                            columnWidth = 14;
                        }
                        else if (header.Contains("121-180"))
                        {
                            columnWidth = 15;
                        }
                        else if (header.Contains("Above 180"))
                        {
                            columnWidth = 16;
                        }

                        column.ColumnWidth = columnWidth;
                    }
                    finally
                    {
                        ReleaseExcelObject(column);
                    }
                }

                // =========================================================
                // PAGE SETUP
                // =========================================================

                try
                {
                    worksheet.PageSetup.Orientation =
                        Microsoft.Office.Interop.Excel
                        .XlPageOrientation.xlLandscape;

                    worksheet.PageSetup.Zoom = false;

                    worksheet.PageSetup.FitToPagesWide = 1;

                    worksheet.PageSetup.FitToPagesTall = false;

                    worksheet.PageSetup.LeftMargin =
                        xlapp.InchesToPoints(0.25);

                    worksheet.PageSetup.RightMargin =
                        xlapp.InchesToPoints(0.25);

                    worksheet.PageSetup.TopMargin =
                        xlapp.InchesToPoints(0.40);

                    worksheet.PageSetup.BottomMargin =
                        xlapp.InchesToPoints(0.40);

                    worksheet.PageSetup.CenterHorizontally = true;
                }
                catch
                {
                    // Ignore page setup error
                }

                // =========================================================
                // PRINT AREA
                // =========================================================

                try
                {
                    worksheet.PageSetup.PrintArea =
                        worksheet.Range[
                            worksheet.Cells[1, 1],

                            worksheet.Cells[
                                startRow + rowCount,
                                columnCount]
                        ].Address;
                }
                catch
                {
                    // Ignore print area error
                }

                // =========================================================
                // SAVE XLSX
                // =========================================================

                workbook.SaveAs(
                    sfd.FileName,
                    Microsoft.Office.Interop.Excel
                    .XlFileFormat.xlOpenXMLWorkbook);

                excelData = null;

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                mfrmu1.StartPosition =
                    FormStartPosition.CenterScreen;

                mfrmu1.ShowDialog();

            }
            catch (Exception ex)
            {

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                MessageBox.Show(
                    "Excel Export Error:\r\n\r\n" +
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // =========================================================
                // CLOSE WORKBOOK
                // =========================================================

                try
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                    }
                }
                catch
                {
                }

                // =========================================================
                // QUIT EXCEL
                // =========================================================

                try
                {
                    if (xlapp != null)
                    {
                        xlapp.Calculation =
                            Microsoft.Office.Interop.Excel
                            .XlCalculation
                            .xlCalculationAutomatic;

                        xlapp.ScreenUpdating = true;
                        xlapp.EnableEvents = true;
                        xlapp.DisplayAlerts = true;

                        xlapp.Quit();
                    }
                }
                catch
                {
                }

                // =========================================================
                // RELEASE
                // =========================================================

                ReleaseExcelObject(worksheet);
                ReleaseExcelObject(workbook);
                ReleaseExcelObject(xlapp);

                worksheet = null;
                workbook = null;
                xlapp = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();

                GC.Collect();
                GC.WaitForPendingFinalizers();

                // =========================================================
                // LOADING OFF
                // =========================================================

                try
                {
                    pictureBoxLoading.Visible = false;
                    this.Cursor = Cursors.Default;
                }
                catch
                {
                }

                
            }
        }


        private void ReleaseExcelObject(object obj)
        {
            try
            {
                if (obj != null &&
                    System.Runtime.InteropServices.Marshal.IsComObject(obj))
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                }
            }
            catch
            {
            }
        }


        private void dgv_customerbillwise_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            /*
            //2026//
            if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                if (dgv_customerbillwise.CurrentRow.Cells["Vindex"].Value.ToString() != "" && dgv_customerbillwise.CurrentRow.Cells["Vindex"].Value !=null)
                {
                // Retrieve values from the DataGridView's current row
                 vindex = Convert.ToInt32(dgv_customerbillwise.CurrentRow.Cells["Vindex"].Value);
                 vno = dgv_customerbillwise.CurrentRow.Cells["Voucherno"].Value.ToString();
                 fid = Convert.ToInt32(dgv_customerbillwise.CurrentRow.Cells["fid"].Value);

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
               
            }

            //2026//
            */

            if (sumflag == "1")
            {
                try
                {
                    int index = dgv_customerbillwise.CurrentRow.Index;

                    finid = int.Parse(dgv_customerbillwise.Rows[index].Cells["fid"].Value.ToString());

                    fvchindex = int.Parse(dgv_customerbillwise.Rows[index].Cells["Vindex"].Value.ToString());

                    fvoucherno = dgv_customerbillwise.Rows[index].Cells["Voucherno"].Value.ToString();

                    int fbid = int.Parse(dgv_customerbillwise.Rows[index].Cells["fbrefid"].Value.ToString());

                    drow = 0;
                    prod = 0;

                    dbclkindex = 0;

                    if (finid > 0 && fvchindex > 0)
                    {

                        cmb_customer.SelectedValue = customer_id;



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

                        prod = int.Parse(dgv_customerbillwise.Rows[index].Cells["fcusid"].Value.ToString());

                        drow = int.Parse(dgv_customerbillwise.Rows[index].Cells["SNO"].Value.ToString());

                        btn_sumbit.PerformClick();

                        dblclick = false;
                    }
                }
                catch
                {
                    dblclick = false;
                }
            }

        }


        public void SearchVoucher()
        {
            pageflg = 0;
            btn_sumbit.PerformClick();
            int a = currentPageIndex;

            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                if (dgv_customerbillwise.Rows[i].Cells["Voucherno"].Value.ToString() == vno)
                {
                    dgv_customerbillwise.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }

            }
        }


        public void pagefound()
        {
            pageflg = 0;
         
            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                if (dgv_customerbillwise.Rows[i].Cells["Voucherno"].Value.ToString() == vno && dgv_customerbillwise.Rows[i].Cells["Vindex"].Value.ToString() == vindex.ToString())
                {
                    dgv_customerbillwise.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }

                

            }

            if (currentPageIndex == totalPages - 1 && pageflg == 0)
            {
                int lastcount = dgv_customerbillwise.Rows.Count;
                dgv_customerbillwise.Rows[lastcount-1].Selected = true;
                pageflg = 1;
                return;

            }
        }
        private void frm_FormClosed(object sender, FormClosedEventArgs e)
        {

            SearchVoucher(); 

                while (pageflg == 0 )
                {
                    btn_next.PerformClick();
                    pagefound(); 
                    
                }

          
                
        }

        private void dgv_customerbillwise_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
           
        }

        private void dgv_customerbillwise_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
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

        private void btn_print_export_Click(object sender, EventArgs e)
        {
            PrintCustomerBillwise();
        }


        private void PrintCustomerBillwise()
        {
            try
            {
                if (dtstock1 == null ||
                    dtstock1.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No data available to print.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =========================================================
                // COMPANY DETAILS
                // =========================================================

                string companyName = "";
                string address = "";
                string mobile = "";

                try
                {
                    DataTable dt2 =
                        icommon.CompanyReports();

                    if (dt2 != null &&
                        dt2.Rows.Count > 0)
                    {
                        try
                        {
                            companyName =
                                dt2.Rows[0]["companyname"]
                                .ToString();
                        }
                        catch
                        {
                        }

                        try
                        {
                            address =
                                dt2.Rows[0]["Address"]
                                .ToString();
                        }
                        catch
                        {
                        }

                        try
                        {
                            mobile =
                                dt2.Rows[0]["mobile"]
                                .ToString();
                        }
                        catch
                        {
                        }
                    }
                }
                catch
                {
                }


                // =========================================================
                // DATE CHECK
                // =========================================================

                if (dt_frmdt == null ||
                    dt_todate == null)
                {
                    MessageBox.Show(
                        "Please select From Date and To Date.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                


                // =========================================================
                // CREATE PRINT CLASS
                // =========================================================

                CustomerBillwisePrint printer =
                    new CustomerBillwisePrint(
                        dtstock1,
                        dgv_customerbillwise,
                        companyName,
                        address,
                        mobile,
                        dt_frmdt.Value,
                        dt_todate.Value, LabelHeading);


                // =========================================================
                // SHOW PAGE SETUP + PRINT PREVIEW
                // =========================================================

                printer.ShowPrintPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Print Error:\r\n\r\n" +
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_emailexport_Click(object sender, EventArgs e)
        {
            SendOutstandingEmails();
        }



        private void SendOutstandingEmails()
        {
            try
            {
                // ========================================================
                // CHECK DATATABLE
                // ========================================================

                if (dtstock1 == null)
                {
                    MessageBox.Show(
                        "dtstock1 is null.",
                        "Outstanding Email",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                if (dtstock1.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No data available",
                        "Outstanding Email",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                DataTable dt2 = new DataTable();

                try
                {
                    dt2 = icommon.CompanyReports();
                }
                catch
                {
                    dt2 = null;
                }
                String comname = "";
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    try
                    {
                        comname = dt2.Rows[0]["companyname"].ToString();
                    }
                    catch
                    {
                        comname = "";
                    }
                }

                if (cuscount > 1)
                {
                    MessageBox.Show(
                    "Group select is not allowed",
                    "Outstanding Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                    return;
                }


                DataTable emaildt = icomon.GetEmailPrintSettingsDetails(3000, 1);
                String username = "";
                String password = "";
                if (emaildt.Rows.Count > 0)
                {
                    username = emaildt.Rows[0]["fusername"].ToString();

                    password = emaildt.Rows[0]["fpassword"].ToString();

                    
                }


                // ========================================================
                // CUSTOMER ID LIST
                // ========================================================

                List<int> customerIds =
                    new List<int>();


                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                System.Windows.Forms.Application.DoEvents();

                foreach (DataRow row in dtstock1.Rows)
                {
                    // Only actual bill rows
                    // SortNo = 1

                    if (row["SortNo"] == DBNull.Value)
                        continue;


                    int sortNo = 0;

                    int.TryParse(
                        row["SortNo"].ToString(),
                        out sortNo);


                    if (sortNo != 1)
                        continue;


                    int customerId = 0;


                    if (row["fcusid"] != DBNull.Value)
                    {
                        int.TryParse(
                            row["fcusid"].ToString(),
                            out customerId);
                    }


                    if (customerId <= 0)
                        continue;


                    // Avoid duplicate customers

                    if (!customerIds.Contains(customerId))
                    {
                        customerIds.Add(customerId);
                    }
                }


                // ========================================================
                // COUNTERS
                // ========================================================

                int totalCustomer =
                    customerIds.Count;

                int sentCount = 0;

                int failedCount = 0;

                int skippedCount = 0;

                string customerName = "";

                String failedemail = "";
                String sentfemail = "";
                String skippedemail = "";

                // ========================================================
                // PROCESS EACH CUSTOMER
                // ========================================================

                foreach (int customerId in customerIds)
                {
                    try
                    {
                        // =================================================
                        // SEARCH CUSTOMER IN dtstock1
                        // =================================================

                        DataRow[] customerRows =
                            dtstock1.Select(
                                "fcusid = " +
                                customerId.ToString() +
                                " AND SortNo = 1");


                        if (customerRows.Length == 0)
                        {
                            skippedCount++;
                            continue;
                        }


                        // =================================================
                        // CUSTOMER NAME
                        // =================================================

                        customerName =
                            GetString(
                                customerRows[0],
                                "CustomerName");


                        if (string.IsNullOrWhiteSpace(customerName))
                        {
                            skippedCount++;
                            continue;
                        }


                        // =================================================
                        // GET CUSTOMER EMAIL
                        // =================================================

                        DataTable findcustmerdetails =
                            icomon.GetCustomerWiseMobileEmail(
                                customerId);


                        string email = "";


                        if (findcustmerdetails != null &&
                            findcustmerdetails.Rows.Count > 0)
                        {
                            if (findcustmerdetails.Columns.Contains("femail"))
                            {
                                if (findcustmerdetails.Rows[0]["femail"]
                                    != DBNull.Value)
                                {
                                    email =
                                        findcustmerdetails.Rows[0]["femail"]
                                        .ToString()
                                        .Trim();
                                }
                            }
                        }


                        // =================================================
                        // NO EMAIL
                        // =================================================

                        if (string.IsNullOrWhiteSpace(email))
                        {
                            skippedCount++;

                            

                            if (skippedemail == "")
                            {
                                skippedemail = "\n" + "EMAIL NOT FOUND: " + customerName + "";
                            }
                            else
                            {
                                skippedemail = skippedemail + "," + customerName + "";
                            }

                            continue;
                        }


                        // =================================================
                        // CREATE CUSTOMER DATATABLE
                        // =================================================

                        DataTable customerDt =
                            CreateEmailDataTable();


                        // =================================================
                        // TOTAL BALANCE
                        // =================================================

                        decimal totalBalance = 0;


                        // =================================================
                        // ADD CUSTOMER BILL ROWS
                        // =================================================

                        foreach (DataRow row in customerRows)
                        {
                            // ---------------------------------------------
                            // INVOICE AMOUNT
                            // ---------------------------------------------

                            decimal invoiceAmount =
                                GetDecimal(
                                    row,
                                    "InvoiceAmount");


                            // ---------------------------------------------
                            // ADJUST AMOUNT
                            // ---------------------------------------------

                            decimal adjustAmount =
                                GetDecimal(
                                    row,
                                    "AdjustAmount");


                            // ---------------------------------------------
                            // BALANCE AMOUNT
                            // ---------------------------------------------

                            decimal balanceAmount =
                                GetDecimal(
                                    row,
                                    "BalanceAmount");


                            // ---------------------------------------------
                            // AGEING DAYS
                            // ---------------------------------------------

                            int ageingDays =
                                GetInt(
                                    row,
                                    "AgeingDays");


                            // ---------------------------------------------
                            // TOTAL OUTSTANDING
                            // ---------------------------------------------

                            totalBalance +=
                                balanceAmount;


                            // ---------------------------------------------
                            // ADD ROW
                            // ---------------------------------------------

                            DataRow mailRow =
                                customerDt.NewRow();


                            mailRow["BillNo"] =
                                GetString(
                                    row,
                                    "BillNo");


                            mailRow["Date"] =
                                GetString(
                                    row,
                                    "Date");


                            mailRow["DueDate"] =
                                GetString(
                                    row,
                                    "DueDate");


                            mailRow["InvoiceAmount"] =
                                invoiceAmount.ToString(
                                    "0.00");


                            mailRow["AdjustAmount"] =
                                adjustAmount.ToString(
                                    "0.00");


                            mailRow["BalanceAmount"] =
                                balanceAmount.ToString(
                                    "0.00");


                            mailRow["AgeingDays"] =
                                ageingDays.ToString();


                            customerDt.Rows.Add(
                                mailRow);
                        }


                        // =================================================
                        // TOTAL AMOUNT STRING
                        // =================================================

                        string totalAmount =
                            totalBalance.ToString(
                                "0.00");


                        // =================================================
                        // CREATE HTML
                        // =================================================

                        string htmlBody =
                            BuildHtmlTable(
                                customerDt,
                                totalAmount,
                                comname);


                        // =================================================
                        // SEND EMAIL
                        // =================================================

                        bool result =
                            SendEmail(
                                email,
                                customerName,
                                htmlBody, comname,username,password);


                        if (result)
                        {
                            sentCount++;

                            

                            if (sentfemail == "")
                            {
                                sentfemail = "\n" + "MAIL SENT: " + customerName + " - " + email;
                            }
                            else
                            {
                                sentfemail = sentfemail + "," + customerName + " - " + email;
                            }

                        }
                        else
                        {
                            failedCount++;

                            
                            if (failedemail == "")
                            {
                                failedemail = "\n"+ "MAIL FAILED: " + customerName + " - " + email;
                            }
                            else
                            {
                                failedemail = failedemail + "," + customerName + " - " + email;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        failedCount++;

                        Console.WriteLine(
                            "Customer error : " +
                            customerId +
                            " : " +
                            ex.Message);
                    }
                }


                // ========================================================
                // FINAL MESSAGE
                // ========================================================

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;


                MessageBox.Show(
                    "Outstanding Email Process Completed.\n\n" +

                    sentfemail +

                    failedemail +

                    skippedemail,

                    "Outstanding Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                MessageBox.Show(
                    "Error sending outstanding emails.\n\n" +
                    ex.Message,
                    "Email Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }

        }



        private DataTable CreateEmailDataTable()
        {
            DataTable dt =
                new DataTable();


            dt.Columns.Add(
                "BillNo",
                typeof(string));


            dt.Columns.Add(
                "Date",
                typeof(string));


            dt.Columns.Add(
                "DueDate",
                typeof(string));


            dt.Columns.Add(
                "InvoiceAmount",
                typeof(string));


            dt.Columns.Add(
                "AdjustAmount",
                typeof(string));


            dt.Columns.Add(
                "BalanceAmount",
                typeof(string));



            dt.Columns.Add(
                "AgeingDays",
                typeof(string));


            return dt;
        }


        private string GetString(
        DataRow row,
        string columnName)
        {
            try
            {
                if (row == null)
                    return "";


                if (!row.Table.Columns.Contains(
                    columnName))
                    return "";


                if (row[columnName] == DBNull.Value)
                    return "";


                return row[columnName]
                    .ToString()
                    .Trim();
            }
            catch
            {
                return "";
            }
        }


        private decimal GetDecimal(
        DataRow row,
        string columnName)
        {
            try
            {
                if (row == null)
                    return 0;


                if (!row.Table.Columns.Contains(
                    columnName))
                    return 0;


                if (row[columnName] == DBNull.Value)
                    return 0;


                decimal value;


                if (decimal.TryParse(
                    row[columnName].ToString(),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out value))
                {
                    return value;
                }


                if (decimal.TryParse(
                    row[columnName].ToString(),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out value))
                {
                    return value;
                }


                return 0;
            }
            catch
            {
                return 0;
            }
        }


        // ============================================================
        // GET INTEGER
        // ============================================================

        private int GetInt(
            DataRow row,
            string columnName)
        {
            try
            {
                if (row == null)
                    return 0;


                if (!row.Table.Columns.Contains(
                    columnName))
                    return 0;


                if (row[columnName] == DBNull.Value)
                    return 0;


                int value;


                if (int.TryParse(
                    row[columnName].ToString(),
                    out value))
                {
                    return value;
                }


                return 0;
            }
            catch
            {
                return 0;
            }
        }



        private string BuildHtmlTable(
            DataTable dt,
            string totamt,
            string comname)
        {
            StringBuilder sb =
                new StringBuilder();


            // =====================================================
            // INTRODUCTION
            // =====================================================

            sb.Append(
                "<h3 style='font-family:Times New Roman, sans-serif; " +
                "font-size:16px;'>");


            sb.Append(
                "Dear Sir / Madam");


            sb.Append("<br><br>");


            sb.Append(
                "I hope you are doing well. As per our records, " +
                "we would like to bring to your attention the " +
                "following outstanding payment(s) against your account:");


            sb.Append("</h3>");


            // =====================================================
            // TABLE
            // =====================================================

            sb.Append(
                "<table border='1' cellspacing='0' cellpadding='5' " +
                "style='border-collapse:collapse; " +
                "font-family:Times New Roman, sans-serif; " +
                "font-size:14px; width:100%;'>");


            // =====================================================
            // HEADER ROW
            // =====================================================

            sb.Append(
                "<tr style='background-color:#f2f2f2;'>");


            foreach (DataColumn col in dt.Columns)
            {
                sb.Append(
                    "<th style='font-weight:bold; " +
                    "text-align:center;'>");


                sb.Append(
                    WebUtility.HtmlEncode(
                        col.ColumnName));


                sb.Append("</th>");
            }


            sb.Append("</tr>");


            // =====================================================
            // DATA ROWS
            // =====================================================

            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");


                foreach (DataColumn col in dt.Columns)
                {
                    string value = "";


                    if (row[col] != DBNull.Value &&
                        row[col] != null)
                    {
                        value =
                            row[col].ToString();
                    }


                    sb.Append("<td>");


                    sb.Append(
                        WebUtility.HtmlEncode(
                            value));


                    sb.Append("</td>");
                }


                sb.Append("</tr>");
            }


            sb.Append("</table>");


            // =====================================================
            // TOTAL + FOOTER
            // =====================================================

            sb.Append(
                "<h4 style='font-family:Times New Roman, sans-serif; " +
                "font-size:16px; font-weight:bold;'>");


            sb.Append("<strong>");


            sb.Append("<br>");


            sb.Append(
                "Total Outstanding Amount: ₹");


            sb.Append(
                WebUtility.HtmlEncode(
                    totamt));


            sb.Append("<br><br>");


            sb.Append(
                "We kindly request you to settle the above amount " +
                "at the earliest to avoid any late charges or " +
                "interruption of services.");


            sb.Append("<br><br>");


            sb.Append(
                "If you have already cleared this payment, " +
                "please disregard this email. In case of any " +
                "clarification, feel free to reach us.");


            sb.Append("<br><br>");


            sb.Append(
                "We appreciate your prompt attention to this matter.");


            sb.Append("<br>");


            sb.Append("Best regards,");


            sb.Append("<br>");


            sb.Append(
                WebUtility.HtmlEncode(
                    comname));


            sb.Append("</strong>");


            sb.Append("</h4>");


            return sb.ToString();
        }



        private bool SendEmail(
        string email,
        string customerName,
        string htmlBody,String compname,String username,String Password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                    email))
                {
                    return false;
                }


                using (MailMessage mail =
                    new MailMessage())
                {
                    // ------------------------------------------------
                    // FROM
                    // ------------------------------------------------

                    mail.From =
                        new MailAddress(
                            username,
                            compname);


                    // ------------------------------------------------
                    // TO
                    // ------------------------------------------------

                    mail.To.Add(
                        email.Trim());


                    // ------------------------------------------------
                    // SUBJECT
                    // ------------------------------------------------

                    mail.Subject =
                        "Outstanding Bills - " +
                        customerName;


                    // ------------------------------------------------
                    // BODY
                    // ------------------------------------------------

                    mail.Body =
                        htmlBody;


                    // IMPORTANT
                    mail.IsBodyHtml =
                        true;


                    // ------------------------------------------------
                    // SMTP
                    // ------------------------------------------------

                    using (SmtpClient smtp =
                        new SmtpClient(
                            "smtp.gmail.com",
                            587))
                    {
                        smtp.EnableSsl =
                            true;


                        smtp.UseDefaultCredentials =
                            false;


                        // Use Gmail App Password
                        smtp.Credentials =
                            new NetworkCredential(
                                username,
                                Password);


                        smtp.Send(mail);
                    }
                }


                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Mail error: " +
                    email +
                    " : " +
                    ex.Message);

                return false;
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
    }
}
