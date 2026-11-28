
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_stockledger_report : Form
    {
        int flag = 0;
        string stringBeforeChar = "";
        string findte = "";

        string stringBeforeChar1 = "";
        string stringAfterChar1 = "";

        ICommonFunctions icomon = new CommonFunctionClass();


        List<stockledger> stocklg = new List<stockledger>();

        int startflg = 0;
        int lastpage = 0;
        int endflg = 0;
        int prevpage = 0;

        //DataTable dtstock = new DataTable();

        DataTable dtstock1 = new DataTable();

        frm_message mfrmu1 = new frm_message("Export Sucessfully");

        List<Stocklegerpage> pageno = new List<Stocklegerpage>();


        int wflg = 0;

        String decimalzero = "00";


        int fstocktype = 0;

        String product_Name = "";
        String warehouse_Name = "";

        int finid = 0;

        int fvchindex = 0;

        String fvoucherno = "";

        bool dblclick = false;

        int drow = 0;
        int prod = 0;
        int warh = 0;

        int dblclickflg = -1;

        int colorflg = -1;
        int dbclkindex = -1;

        int product_id = 0;
        int warehouse_id = 0;

        String fromdate = "";
        String todate = "";
        String dateformat = "";

        public frm_stockledger_report(Label findt,int fsflg, String txt)
        {
            InitializeComponent();

            findte = findt.Text;

            string todt = findte.Substring(findte.IndexOf("-") + 1);
            string todt1 = todt.Substring(todt.IndexOf(" ") + 1);
            stringAfterChar1 = todt1.Substring(todt1.IndexOf("(") + 1);

            stringBeforeChar1 = stringAfterChar1.Substring(0, stringAfterChar1.IndexOf(")"));

            string stringAfterChar = findte.Substring(findte.IndexOf("(") + 1);


            stringBeforeChar = stringAfterChar.Substring(0, stringAfterChar.IndexOf(")"));

            
            fstocktype = fsflg;

            lbl_report.Text = txt;


            this.WindowState = FormWindowState.Maximized;

            

        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee -" + lbl_report.Text + "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }


            }

            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal


            return base.ProcessDialogKey(keyData);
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

        private void frm_stockledger_report_Load(object sender, EventArgs e)
        {

            btn_next.Enabled = false;
            btn_end.Enabled = false;
            
            btn_srt.Enabled = false;
            btn_prev.Enabled = false;


            icomon.LoadWarehouseSITS(cmb_fwarehouse1);

            icomon.LoadProductMasterSITS(cmb_fprodid1);



            cmb_dtformat.SelectedIndex = 0;

            this.Text = lbl_report.Text;

            if (fstocktype == 2)
            {
                try
                {
                    //cmb_fprodid1.SelectedIndex = 1;
                    cmb_fprodid1.SelectedValue = 1;

                    int maintain_warehousewise_stock = 0;

                    maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");

                    if (maintain_warehousewise_stock == 1)
                    {
                        cmb_fwarehouse1.SelectedIndex = 1;
                    }

                    lbl_product_select.Text = "Selected Product is:" + Environment.NewLine + cmb_fprodid1.Text;

                    if (cmb_fwarehouse1.Text != "")
                    {
                        lbl_warehouse_select.Text = "Selected Warehouse is:" + Environment.NewLine + cmb_fwarehouse1.Text;
                    }
                    

                    btn_submit.PerformClick();
                }
                catch
                {

                }
                
            }
            else
            {
                cmb_fprodid1.SelectedValue = 1;
            }
            
        }

        

        private void btn_submit_Click(object sender, EventArgs e)
        {

            DateTime fdtime = new DateTime();
            DateTime tdtime2 = new DateTime();

            fdtime = dt_frmdt.Value.Date;
            tdtime2 = dt_todate.Value.Date;

            

            if (tdtime2 < fdtime)
            {
                MessageBox.Show("To Date Cannot Be Below From Date", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            String fromdt = "";
            try
            {
                fromdt = dt_frmdt.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("From Date Error", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            String todt = "";
            try
            {
                todt = dt_todate.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("To Date Error", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }


            try
            {
                wflg = 0;

                DataTable productdt = new DataTable();
                DataTable warehousedt = new DataTable();

                if (cmb_fprodid1.SelectedIndex <= 0)
                {
                    
                    MessageBox.Show("Please Select Product", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                String pmid = "";
                try
                {
                    pmid = cmb_fprodid1.SelectedValue.ToString();
                }
                catch
                {
                    
                    MessageBox.Show("Product Selection Error", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                int maintain_warehousewise_stock = 0;

                maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");


                if (maintain_warehousewise_stock == 1)
                {
                    if (cmb_fwarehouse1.SelectedIndex <= 0)
                    {

                        MessageBox.Show("Please Select Warehouse", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    String wmid = "";
                    try
                    {
                        wmid = cmb_fwarehouse1.SelectedValue.ToString();
                    }
                    catch
                    {

                        MessageBox.Show("Warehouse Selection Error", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    wflg = 1;

                    warehousedt = icomon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");//warehouse master
                }
                else
                {
                    if (cmb_fwarehouse1.SelectedIndex > 0)
                    {

                        MessageBox.Show("Please Unselect Warehouse", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }


                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                Application.DoEvents();

                productdt = icomon.LoadChainGroupForReport(pmid, "flview_productmaster", "fl_productmaster", "ProductSearch");//product master


                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                String warehouse = "";
                String product = "";
                String queryprdwh = ""; //query for sub total product and warehouse
                

                if (productdt.Rows.Count > 0)
                {

                    if (wflg == 1)
                    {

                        if (warehousedt.Rows.Count > 0)
                        {

                            for (int i = 0; i < warehousedt.Rows.Count; i++)
                            {
                                String whmid = warehousedt.Rows[i]["fMasterId"].ToString();

                                warehouse = "fwarehouse in(" + whmid + ")";
                            }

                            for (int j = 0; j < productdt.Rows.Count; j++)
                            {
                                String pmmid = "";
                               
                                pmmid = productdt.Rows[j]["fMasterId"].ToString();

                                product = " fprodid in(" + pmmid + ")";
                                
                            }

                            if (fstocktype == 1)
                            {
                                //queryprdwh = " union all select 'Sub Total' as date,'' as voucher,'' as voucherno,SUM(case when cte2.row>0 then cte2.qtyreceived else 0 end) as qtyreceived,SUM(case when cte2.row>0 then cte2.qtyrecvalue else 0 end) as qtyrecvalue,SUM(case when cte2.row>0 then cte2.qtyissue else 0 end) as qtyissue,SUM(case when cte2.row>0 then cte2.qtyissuevalue else 0 end) as qtyissuevalue,0 as balance,0 as balvalue,MAX(cte2.fprodid) as fprodid,'' as warehouse,MAX(fwarehouse) as fwarehouse,Max(cte2.row)+1 as row,0 as ffinid,0 as Avg_rate,0 as fvhrindex,0 as fbid from cte2 where fdate<='" + todt + "' and fdate>='" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse having Max(ISNULL(cte2.row,0))>0 order by cte2.fprodid asc,cte2.fwarehouse asc,cte2.row";//recursion

                                queryprdwh = " union all select 'Sub Total' as date,'' as voucher,'' as voucherno,SUM(case when cte2.row>0 then cte2.qtyrec else 0 end) as qtyreceived,SUM(case when cte2.row>0 then cte2.qtyrecvalue else 0 end) as qtyrecvalue,SUM(case when cte2.row>0 then cte2.qtyissue else 0 end) as qtyissue,SUM(case when cte2.row>0 then cte2.qtyissuevalue else 0 end) as qtyissuevalue,0 as balance,0 as balvalue,MAX(cte2.fprodid) as fprodid,'' as warehouse,MAX(fwarehouse) as fwarehouse,Max(cte2.row)+1 as row,0 as ffinid,0 as Avg_rate,0 as fvhrindex,0 as fbid,'' as fserialnoid from cte2 where fdate<='" + todt + "' and fdate>='" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse having Max(ISNULL(cte2.row,0))>0 order by cte2.fprodid asc,cte2.fwarehouse asc,cte2.row";//sub total query
                            }
                        }
                        else
                        {

                            MessageBox.Show("No Child In Warehouse", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                    else
                    {
                        

                        for (int j = 0; j < productdt.Rows.Count; j++)
                        {
                            String pmmid = productdt.Rows[j]["fMasterId"].ToString();

                            product = " fprodid in(" + pmmid + ")";
                        }

                        if (fstocktype == 1)
                        {
                            //queryprdwh = " union all select 'Sub Total' as date,'' as voucher,'' as voucherno,SUM(case when cte2.row>0 then cte2.qtyreceived else 0 end) as qtyreceived,SUM(case when cte2.row>0 then cte2.qtyrecvalue else 0 end) as qtyrecvalue,SUM(case when cte2.row>0 then cte2.qtyissue else 0 end) as qtyissue,SUM(case when cte2.row>0 then cte2.qtyissuevalue else 0 end) as qtyissuevalue,0 as balance,0 as balvalue,MAX(cte2.fprodid) as fprodid,'' as warehouse,MAX(fwarehouse) as fwarehouse,Max(cte2.row)+1 as row,0 as ffinid,0 as Avg_rate,0 as fvhrindex,0 as fbid from cte2 where fdate<='" + todt + "' and fdate>='" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse having Max(ISNULL(cte2.row,0))>0 order by cte2.fprodid asc,cte2.fwarehouse asc,cte2.row";//sub total query //recursion

                            queryprdwh = " union all select 'Sub Total' as date,'' as voucher,'' as voucherno,SUM(case when cte2.row>0 then cte2.qtyrec else 0 end) as qtyreceived,SUM(case when cte2.row>0 then cte2.qtyrecvalue else 0 end) as qtyrecvalue,SUM(case when cte2.row>0 then cte2.qtyissue else 0 end) as qtyissue,SUM(case when cte2.row>0 then cte2.qtyissuevalue else 0 end) as qtyissuevalue,0 as balance,0 as balvalue,MAX(cte2.fprodid) as fprodid,'' as warehouse,MAX(fwarehouse) as fwarehouse,Max(cte2.row)+1 as row,0 as ffinid,0 as Avg_rate,0 as fvhrindex,0 as fbid,'' as fserialnoid from cte2 where fdate<='" + todt + "' and fdate>='" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse having Max(ISNULL(cte2.row,0))>0 order by cte2.fprodid asc,cte2.fwarehouse asc,cte2.row";//sub total query
                        }
                    }

                }
                else
                {

                    MessageBox.Show("No Child In Product", "Manishee-" + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                if (warehouse != "")
                {
                    warehouse = "and (" + warehouse + ")";
                }

                product = "(" + product + ")";

                String query = "";

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                this.Cursor = Cursors.WaitCursor;

                Application.DoEvents();

                try
                {
                    if (fstocktype == 1)//Stock Ledger
                    {

                        query = @" Declare @fl_tmptable2 table(id int primary key identity (1,1),fbid int,balance float,balvalue float,fprodid int,fwarehouse int,fvoucherno varchar(100),fvindex int,fdate date,ffinid int,row bigint,qtyrec float,qtyrecvalue float,qtyissue float,qtyissuevalue float,Valuation_Method int,fserialid int);  with leger as( select fdate,fvoucherno,fvchindex ,ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by fdate,fprodid asc,fvchindex asc,fwarehouse asc,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50)) as row,(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue,fprodid,fwarehouse,ffinid,(select fmasterid from fl_productvaluationmethod where fmasterid=(select fvaluationmethod from fl_productmaster where fmasterid=fl_data.fprodid))  as Valuation_Method,fl_data.fbid as fbid,isnull(fl_data.fserialnoid,0) as fserialnoid from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) ),cte as (SELECT SUM(l2.qtyrec+l2.qtyissue) AS balance,l1.fbid FROM leger l1 JOIN leger l2 ON l2.row <= l1.row AND l2.fwarehouse = l1.fwarehouse And l2.fprodid=l1.fprodid GROUP BY l1.fprodid,l1.fwarehouse,l1.fbid ),cte2 as (select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.row,l1.ffinid,l1.qtyrec,l1.qtyrecvalue,l1.qtyissue,l1.qtyissuevalue,c.balance,0 as balvalue,l1.fbid,l1.fprodid,l1.fwarehouse,l1.Valuation_Method,l1.fserialnoid from leger l1 inner join cte c on c.fbid=l1.fbid)  insert into @fl_tmptable2(fbid,balance,balvalue,fprodid,fwarehouse,fvoucherno,fvindex,fdate,ffinid,row,qtyrec,qtyrecvalue,qtyissue,qtyissuevalue,Valuation_Method,fserialid) select cte2.fbid,cte2.balance,0,cte2.fprodid,cte2.fwarehouse,cte2.fvoucherno,cte2.fvchindex,cte2.fdate,cte2.ffinid,cte2.row,cte2.qtyrec,cte2.qtyrecvalue,cte2.qtyissue,cte2.qtyissuevalue,cte2.Valuation_Method,cte2.fserialnoid from cte2 order by fprodid asc,fwarehouse asc,row; Declare @rowsout int=0;Declare @idout int=1;Declare @row bigint=0;Declare @prodid int=0;Declare @warehouse int=0;Declare @balance float=0;Declare @balvalue float=0;select @rowsout=COUNT(*) from @fl_tmptable2; While @rowsout>=@idout begin set @prodid=(select fprodid from @fl_tmptable2 where id in(@idout));set @warehouse=(select fwarehouse from @fl_tmptable2 where id in(@idout));set @row=(select row from @fl_tmptable2 where id in(@idout));set @balance=(select balance from @fl_tmptable2 where id in(@idout));if(@balance>0)begin if(@row=1)begin set @balvalue=(select (qtyrecvalue-qtyissuevalue) from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end else begin set @balvalue=((select isnull(balvalue,0) from @fl_tmptable2 where row in(@row-1) and fprodid in(@prodid) and fwarehouse in(@warehouse)) + (select qtyrecvalue-qtyissuevalue from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse)));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end end set @idout=@idout+1;end;  with cte2 as(select tmp.fdate as fdate,isnull((select fvouchername from fl_vouchertypes where fvouchertype=tmp.fvindex),'') as voucher,tmp.fvoucherno as voucherno,tmp.qtyrec as qtyrec,tmp.qtyrecvalue as qtyrecvalue,tmp.qtyissue as qtyissue,tmp.qtyissuevalue as qtyissuevalue,tmp.balance as balance ,tmp.balvalue as balvalue,tmp.fprodid,(select fname from fl_warehouse where fmasterid=tmp.fwarehouse) as warehouse,tmp.fwarehouse,tmp.row,tmp.ffinid,case when (tmp.Valuation_Method=1) then case when  tmp.qtyrec>0 and tmp.balance<=0 then tmp.qtyrecvalue/tmp.qtyrec when tmp.qtyrec>0 and tmp.balance>0 then coalesce(tmp.balvalue/Nullif(tmp.balance,0),0) when tmp.qtyissue<0 then coalesce(tmp.qtyissuevalue/Nullif(tmp.qtyissue,0),0) else 0 end when  (tmp.Valuation_Method=2 OR tmp.Valuation_Method=3 OR  tmp.Valuation_Method=4) then (case when qtyissue<0 then qtyissuevalue/qtyissue else (select coalesce(SUM(qtyissuevalue/Nullif(qtyissue,0)),0) from @fl_tmptable2 tmp2 where tmp2.fprodid IN(tmp.fprodid) and tmp2.fwarehouse IN(tmp.fwarehouse) and tmp2.row IN(tmp.row-1)) end) end as Avg_rate,tmp.fvindex as fvhrindex,tmp.fbid,tmp.fserialid from @fl_tmptable2 tmp )select (case when convert(varchar(100),cte2.fdate,103)='01/01/1900' then '' else convert(varchar(100),cte2.fdate,103)end) as date,cte2.voucher,cte2.voucherno,cte2.qtyrec as qtyreceived,cte2.qtyrecvalue as qtyrecvalue,cte2.qtyissue as qtyissue,cte2.qtyissuevalue as qtyissuevalue,cte2.balance as balance,cte2.balvalue as balvalue,cte2.fprodid,cte2.warehouse,cte2.fwarehouse,cte2.row,cte2.ffinid,Abs(cte2.Avg_rate) as Avg_rate,cte2.fvhrindex,cte2.fbid,isnull((Select SUBSTRING(( SELECT ',' + convert(varchar,[fserialno]) AS 'data()' FROM fl_snotracking where fl_snotracking.fserialid in (cte2.fserialid) FOR XML PATH('')),2,9999)),'') as fserialnoid from cte2 where cte2.fdate<='" + todt + "' and cte2.fdate>='" + fromdt + "' union all select ''  as date,(select fname from fl_productmaster where fmasterid=cte2.fprodid) as voucher,(select fcode from fl_productmaster where fmasterid=cte2.fprodid) as voucherno,0 as qtyreceived,0 as qtyrecvalue,0 as qtyissue,0 as qtyissuevalue,0 as balance ,0 as balvalue,cte2.fprodid,(select fname from fl_warehouse where fmasterid=cte2.fwarehouse) as warehouse,cte2.fwarehouse,-3 as row,0 as ffinid,0 as Avg_rate,0 as fvhrindex,0 as fbid,'' as fserialnoid from cte2 where cte2.fdate<='" + todt + "' and cte2.fdate>='" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse union all select ''  as date,'Opening Balance' as voucher,'' as voucherno,0 as qtyreceived,0 as qtyrecvalue,0 as qtyissue,0 as qtyissuevalue,SUM(cte2.qtyrec+cte2.qtyissue) as balance ,(Select Max(ct.balvalue) from cte2 ct where ct.fprodid in(cte2.fprodid) and ct.fwarehouse in(cte2.fwarehouse) and ct.row in(MAX(cte2.row))) as balvalue,cte2.fprodid,'' as warehouse,cte2.fwarehouse,0 as row,0 as ffinid ,0 as Avg_rate,0 as fvhrindex,0 as fbid,'' as fserialnoid from cte2 where row<>-3 and fdate<'" + fromdt + "' group by cte2.fprodid,cte2.fwarehouse " + queryprdwh + "";


                    }
                    else if (fstocktype == 2)//Stock Summary
                    {

                        query = @"with leger as( select 0 as opening_qty, 0 as opening_value,sum(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,sum(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue, sum(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,sum(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,fprodid,fwarehouse from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<='" + todt + "' and fdate>='" + fromdt + "' group by fprodid,fwarehouse union all select isnull(sum(fpostqty),0) as opening_qty, isnull(SUM((case when (fpostqty>0) then fstockvalue else 0 end)-(case when (fpostqty<0) then fstockvalue else 0 end)),0) as opening_value,0 as qtyrec,0 as qtyrecvalue,0 as qtyissue,0 as qtyissuevalue,fprodid,fwarehouse from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) and fdate<'" + fromdt + "' group by fprodid,fwarehouse),cte as(select ROW_NUMBER() over(order by fprodid,fwarehouse) as Sno,(Select fname from fl_warehouse where fmasterid in (leger.fwarehouse)) as Warehousename,(Select fname from fl_productmaster where fmasterid in (leger.fprodid)) as ProductName,(Select fcode from fl_productmaster where fmasterid in(leger.fprodid)) as Productcode,(select fname from fl_unitsmaster where fmasterid in(select funit1 from fl_unitconversion where fproductid in(leger.fprodid))) as Unit,(select fname from fl_productmaster where fmasterid in(select fgrpid from fl_productmaster where fmasterid in(leger.fprodid)))as Groupname, sum(opening_qty) as Opening_qty,sum(opening_value) as Opening_value,SUM(qtyrec) as received_qty,SUM(qtyrecvalue) as received_value,SUM(qtyissue) as Issued_qty,SUM(qtyissuevalue) as Issued_value,SUM(opening_qty+qtyrec+qtyissue) as balance_qty,(case when SUM(opening_qty+qtyrec+qtyissue)>0 and SUM(opening_value+qtyrecvalue-qtyissuevalue)>0 then SUM(opening_value+qtyrecvalue-qtyissuevalue) else 0 end) as balance_value,(case when SUM(opening_qty+qtyrec+qtyissue)>0 and SUM(opening_value+qtyrecvalue-qtyissuevalue)>0 then SUM(opening_value+qtyrecvalue-qtyissuevalue)/SUM(opening_qty+qtyrec+qtyissue) else 0 end) as Avg_rate,fprodid,fwarehouse from leger group by fprodid,fwarehouse)select Sno,Warehousename,ProductName,Productcode,Unit,Groupname,Opening_qty,Opening_value,received_qty,received_value,Issued_qty,Issued_value,balance_qty,balance_value,Avg_rate,isnull((Select SUBSTRING(( SELECT ',' + convert(varchar,[fserialno]) AS 'data()' FROM fl_snotracking inner join fl_data on fl_data.fserialnoid=fl_snotracking.fserialid where fl_snotracking.fproductid in (cte.fprodid) and fl_snotracking.fwarid in(cte.fwarehouse) and fl_data.fdate<='" + todt + "' and fl_snotracking.fserialno not in(select fserialno from fl_snotracking inner join fl_data on fl_data.fserialnoid=fl_snotracking.fserialid where fl_snotracking.fstype=1 and fl_data.fdate<='" + todt + "') FOR XML PATH('')),2,9999)),'') as fserialnoid from cte";

                    }
                }
                finally
                {
                    pictureBoxLoading.Visible = false;
                    this.Cursor = Cursors.Default;
                }



                dtstock1 = icomon.LoadStockLedger(query);

                int snotrack = 0;

                snotrack = icomon.Getinventorysetting("fenableserialno");

                if (snotrack == 0)
                {
                    dtstock1.Columns.Remove("fserialnoid");
                }

                if (dtstock1.Rows.Count > 0)
                {
                    startflg = 0;

                    prevpage = 0;

                    dgv_repsetting.Rows.Clear();

                    dgv_repsetting.Columns.Clear();

                    stocklg.Clear();

                    for (int j = 0; j < dtstock1.Columns.Count; j++)
                    {

                        String colname = dtstock1.Columns[j].ColumnName;

                            dgv_repsetting.Columns.Add(colname, colname);

                            dgv_repsetting.Columns["" + colname + ""].SortMode = DataGridViewColumnSortMode.NotSortable;


                            if (fstocktype == 1)
                            {

                                if ((colname == "fwarehouse") || (colname == "row") || (colname == "fprodid") || (colname == "ffinid") || (colname == "fvhrindex") || (colname == "fbid"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].Visible = false;
                                }

                                if (wflg == 0)
                                {
                                    if ((colname == "warehouse"))
                                    {
                                        dgv_repsetting.Columns["" + colname + ""].Visible = false;
                                    }
                                }

                                if (colname == "date")
                                {
                                    dgv_repsetting.Columns["" + colname + ""].HeaderText = "Date";

                                    dgv_repsetting.Columns["" + colname + ""].Width = 100;
                                }

                                if ((colname == "qtyissue"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].HeaderText = "Issued Qty";

                                    

                                    dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


                                }
                                if ((colname == "qtyissuevalue"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].HeaderText = "Issued Value";

                                    

                                    dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                }
                                if ((colname == "qtyreceived"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].HeaderText = "Received Qty";

                                    

                                    dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                                }
                                if ((colname == "qtyrecvalue"))
                                {
                                    dgv_repsetting.Columns["" + colname + ""].HeaderText = "Received Value";

                                    

                                    dgv_repsetting.Columns["" + colname + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                }
                                if ((colname == "balance"))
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

                                }
                            }
                            else if (fstocktype == 2)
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

                        if (fstocktype == 1)
                        {

                            

                            String rowid = dtstock1.Rows[j]["row"].ToString();

                            String date = dtstock1.Rows[j]["date"].ToString();

                            var row = new DataGridViewRow();

                            dgv_repsetting.Rows.Add(row);

                            if (rowid == "-3")
                            {

                                dgv_repsetting.Rows[j].Selected = false;


                                dgv_repsetting.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            }

                            if (date == "Sub Total")
                            {

                                dgv_repsetting.Rows[j].Selected = false;

                                

                                dgv_repsetting.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            }

                            
                            

                            for (int k = 0; k < dtstock1.Columns.Count; k++)
                            {
                                String colname = dtstock1.Columns[k].ColumnName;


                                String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                                if ((colname == "qtyissue") || (colname == "qtyissuevalue") || (colname == "qtyreceived") || (colname == "qtyrecvalue") || (colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                                {

                                    if (rowid != "-3")
                                    {
                                        if (date == "Sub Total")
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
                                        }
                                    }
                                    else
                                    {
                                        data = "";
                                    }
                                }


                                dgv_repsetting.Rows[j].Cells["" + colname + ""].Value = data;




                            }

                            
                            lbl_totapage.Text = "1";
                            

                        }


                        else if (fstocktype == 2)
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

                        }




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

                            if ((dgv_repsetting.Rows.Count) < dbclkindex)
                            {
                                try
                                {
                                    dgv_repsetting.Rows[dgv_repsetting.Rows.Count].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else if ((dgv_repsetting.Rows.Count) == dbclkindex)
                            {
                                try
                                {
                                    dgv_repsetting.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                            else
                            {
                                try
                                {
                                    dgv_repsetting.Rows[dbclkindex].Selected = true;

                                }
                                catch
                                {

                                }
                            }
                                
                           

                        }
                    }
                    

                    product_Name = cmb_fprodid1.Text;
                    warehouse_Name = cmb_fwarehouse1.Text;

                    product_id = int.Parse(cmb_fprodid1.SelectedValue.ToString());
                    
                    lbl_product_select.Text = "Selected Product Is:" + Environment.NewLine + cmb_fprodid1.Text;

                    if (warehouse_Name != "")
                    {
                        lbl_warehouse_select.Text = "Selected Warehouse Is:" + Environment.NewLine + warehouse_Name;

                        warehouse_id = int.Parse(cmb_fwarehouse1.SelectedValue.ToString());
                    }

                    fromdate = dt_frmdt.Value.ToString("yyyy-MM-dd");
                    todate = dt_todate.Value.ToString("yyyy-MM-dd");
                    dateformat = cmb_dtformat.Text;

                }
                else
                {
                    try
                    {
                        dgv_repsetting.Rows.Clear();

                        dgv_repsetting.Columns.Clear();
                    }
                    catch
                    {

                    }

                    lbl_product_select.Text = "";
                    lbl_warehouse_select.Text = "";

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
            
            
        }

        private void btn_next_Click(object sender, EventArgs e)
        {

            try
            {
                if ((startflg) < dtstock1.Rows.Count)
                {
                    if (dblclick == false)
                    {
                        dgv_repsetting.Rows.Clear();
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

                    if (fstocktype == 1)
                    {

                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);

                        if ((rowid == "-3") || (date == "Sub Total"))
                        {

                            dgv_repsetting.Rows[i].Selected = false;

                            dgv_repsetting.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_repsetting.Rows[i].Selected = false;
                        }
                        


                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();

                            

                            if ((colname == "qtyissue") || (colname == "qtyissuevalue") || (colname == "qtyreceived") || (colname == "qtyrecvalue") || (colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                            {

                                if (rowid != "-3")
                                {
                                    if (date == "Sub Total")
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
                                    }
                                }
                                else
                                {
                                    data = "";
                                }
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;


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
                        

                    }
                    else if (fstocktype == 2)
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


                        if ((dgv_repsetting.Rows.Count) < dbclkindex)
                        {
                            try
                            {
                                dgv_repsetting.Rows[dgv_repsetting.Rows.Count].Selected = true;

                                
                            }
                            catch
                            {

                            }
                        }
                        else if ((dgv_repsetting.Rows.Count) == dbclkindex)
                        {
                            try
                            {
                                dgv_repsetting.Rows[dbclkindex].Selected = true;

                               
                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                dgv_repsetting.Rows[dbclkindex].Selected = true;

                                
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

        private void btn_prev_Click(object sender, EventArgs e)
        {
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
                    int dgvcnt = dgv_repsetting.Rows.Count;

                    dgv_repsetting.Rows.Clear();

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


                    dgv_repsetting.Rows.Clear();


                }



                for (int j = prevpage; j < dtstock1.Rows.Count; j++)
                {
                    if (fstocktype == 1)
                    {



                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);

                        if ((rowid == "-3") || (date == "Sub Total"))
                        {

                            dgv_repsetting.Rows[i].Selected = false;

                            dgv_repsetting.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_repsetting.Rows[i].Selected = false;
                        }
                        

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "qtyissue") || (colname == "qtyissuevalue") || (colname == "qtyreceived") || (colname == "qtyrecvalue") || (colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                            {

                                if (rowid != "-3")
                                {
                                    if (date == "Sub Total")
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
                                    }
                                }
                                else
                                {
                                    data = "";
                                }
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;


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
                        
                        
                    }
                    else if (fstocktype == 2)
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
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }

        private void btn_print_Click(object sender, EventArgs e)
        {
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
                        //2026//
                        pictureBoxLoading.Visible = true;
                        pictureBoxLoading.BringToFront();
                        this.Cursor = Cursors.WaitCursor;

                        Application.DoEvents();
                        //2026//

                        try
                        {



                            if (flag == 0)
                            {
                                try
                                {


                                    int a = dtstock1.Rows.Count;
                                    int b = dgv_repsetting.Rows.Count;

                                    Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();

                                    Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);

                                    Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                                    worksheet = workbook.Sheets["Sheet1"];
                                    worksheet = workbook.ActiveSheet;
                                    worksheet.Name = "Stock Ledger";

                                    DataTable dt2 = new DataTable();

                                    dt2 = icomon.CompanyReports();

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

                                    worksheet.Cells[3, 5].Font.Bold = true;
                                    worksheet.Cells[3, 5].Font.Size = 12;

                                    worksheet.Cells[4, 5] = d;
                                    worksheet.Cells[4, 5].Font.Bold = true;
                                    worksheet.Cells[4, 5].HorizontalAlignment = -4108;


                                    worksheet.Cells[5, 5] = product_Name + "   " + warehouse_Name;
                                    worksheet.Cells[5, 5].Font.Bold = true;
                                    worksheet.Cells[5, 5].HorizontalAlignment = -4108;


                                    int count1 = 5 + 2;



                                    int cntv = 1;

                                    for (int i = 1; i < dgv_repsetting.Columns.Count + 1; i++)
                                    {


                                        string headertext = dgv_repsetting.Columns[i - 1].HeaderText;

                                        if (fstocktype == 1)
                                        {
                                            if ((headertext == "fwarehouse") || (headertext == "row") || (headertext == "fprodid") || (headertext == "ffinid") || (headertext == "fvhrindex") || (headertext == "fbid"))
                                            {
                                                continue;
                                            }

                                            if ((headertext == "Warehouse"))
                                            {
                                                if (wflg == 0)
                                                {
                                                    continue;
                                                }
                                            }
                                        }
                                        else if (fstocktype == 2)
                                        {
                                            if ((headertext == "Warehouse"))
                                            {
                                                if (wflg == 0)
                                                {
                                                    continue;
                                                }
                                            }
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
                                        String date = "";
                                        String row = "";
                                        if (fstocktype == 1)
                                        {
                                            date = dtstock1.Rows[i]["date"].ToString();
                                            row = dtstock1.Rows[i]["row"].ToString();
                                        }
                                        subtotalflg = 0;
                                        if (date == "Sub Total")
                                        {
                                            subtotalflg = 1;
                                        }

                                        cntv = 0;
                                        for (int j = 0; j < dtstock1.Columns.Count; j++)
                                        {
                                            String fail = "1";
                                            string stringAfter = dtstock1.Columns[dtstock1.Columns[j].ToString()].DataType.ToString().Substring(dtstock1.Columns[dtstock1.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);

                                            string headertext = dgv_repsetting.Columns[j].HeaderText;

                                            if ((headertext == "fwarehouse") || (headertext == "row") || (headertext == "fprodid") || (headertext == "ffinid") || (headertext == "fvhrindex") || (headertext == "fbid"))
                                            {
                                                continue;
                                            }

                                            if ((headertext == "Warehouse"))
                                            {
                                                if (wflg == 0)
                                                {
                                                    continue;
                                                }
                                            }

                                            if (stringAfter == "Double")
                                            {
                                                worksheet.Cells[i + 1 + count1, cntv + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;



                                                fail = "2";

                                            }
                                            else if (stringAfter != "Double")
                                            {
                                                worksheet.Cells[i + 1 + count1, cntv + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                                            }


                                            if (fail == "2")
                                            {
                                                if (row == "-3")
                                                {
                                                    worksheet.Cells[i + 1 + count1, cntv + 1] = "";

                                                }
                                                else
                                                {
                                                    if (subtotalflg == 1)
                                                    {
                                                        if (dtstock1.Rows[i][j].ToString() == "0")
                                                        {
                                                            worksheet.Cells[i + 1 + count1, cntv + 1] = "";
                                                        }
                                                        else
                                                        {
                                                            worksheet.Cells[i + 1 + count1, cntv + 1] = icomon.LoadDecimalDGVForStockReport(dtstock1.Rows[i][j].ToString(), decimalzero);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        worksheet.Cells[i + 1 + count1, cntv + 1] = icomon.LoadDecimalDGVForStockReport(dtstock1.Rows[i][j].ToString(), decimalzero);
                                                    }
                                                }

                                            }
                                            else
                                            {

                                                if (dtstock1.Columns[j].ColumnName == "date")
                                                {
                                                    if ((row != "-3") && (subtotalflg != 1))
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
                                            if (row == "-3")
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

                                    ReleaseObject(worksheet);
                                    ReleaseObject(workbook);
                                    ReleaseObject(xlapp);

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
                    

                // Both dates are required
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

                        Application.DoEvents();

                        try
                        {
                            if (flag == 0)
                            {
                                Microsoft.Office.Interop.Excel.Application xlapp = null;
                                Microsoft.Office.Interop.Excel.Workbook workbook = null;
                                Microsoft.Office.Interop.Excel.Worksheet worksheet = null;

                                try
                                {
                                    // =========================================================
                                    // CREATE EXCEL
                                    // =========================================================

                                    xlapp = new Microsoft.Office.Interop.Excel.Application();

                                    // VERY IMPORTANT FOR SPEED
                                    xlapp.ScreenUpdating = false;
                                    xlapp.EnableEvents = false;
                                    xlapp.DisplayAlerts = false;
                                    //xlapp.Visible = false;

                                    workbook = xlapp.Workbooks.Add(
                                        Microsoft.Office.Interop.Excel.XlWBATemplate.xlWBATWorksheet
                                    );

                                    worksheet =
                                        (Microsoft.Office.Interop.Excel.Worksheet)workbook.Worksheets[1];

                                    worksheet.Name = "Stock Ledger";


                                    // =========================================================
                                    // COMPANY INFORMATION
                                    // =========================================================

                                    DataTable dtCompany = icomon.CompanyReports();

                                    string comname = "";
                                    string add = "";
                                    string mob = "";

                                    if (dtCompany != null && dtCompany.Rows.Count > 0)
                                    {
                                        try
                                        {
                                            comname =
                                                dtCompany.Rows[0]["companyname"].ToString();
                                        }
                                        catch
                                        {
                                            comname = "";
                                        }

                                        try
                                        {
                                            add =
                                                dtCompany.Rows[0]["Address"].ToString();
                                        }
                                        catch
                                        {
                                            add = "";
                                        }

                                        try
                                        {
                                            mob =
                                                dtCompany.Rows[0]["mobile"].ToString();
                                        }
                                        catch
                                        {
                                            mob = "";
                                        }
                                    }


                                    // =========================================================
                                    // COMPANY HEADER
                                    // =========================================================

                                    worksheet.Cells[1, 5] = comname;
                                    worksheet.Cells[2, 5] = add + "     " + mob;
                                    worksheet.Cells[4, 5] = d;
                                    worksheet.Cells[5, 5] =
                                        product_Name + "   " + warehouse_Name;

                                    Microsoft.Office.Interop.Excel.Range companyNameRange =
                                        worksheet.Cells[1, 5];

                                    companyNameRange.HorizontalAlignment =
                                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                                    companyNameRange.Font.Bold = true;
                                    companyNameRange.Font.Size = 12;

                                    Microsoft.Office.Interop.Excel.Range addressRange =
                                        worksheet.Cells[2, 5];

                                    addressRange.HorizontalAlignment =
                                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                                    Microsoft.Office.Interop.Excel.Range dateRange =
                                        worksheet.Cells[4, 5];

                                    dateRange.HorizontalAlignment =
                                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                                    dateRange.Font.Bold = true;
                                    dateRange.Font.Size = 12;

                                    Microsoft.Office.Interop.Excel.Range productRange =
                                        worksheet.Cells[5, 5];

                                    productRange.HorizontalAlignment =
                                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                                    productRange.Font.Bold = true;
                                    productRange.Font.Size = 12;


                                    // =========================================================
                                    // FIND COLUMNS TO EXPORT
                                    // =========================================================

                                    List<int> exportColumns = new List<int>();

                                    for (int j = 0;
                                         j < dgv_repsetting.Columns.Count;
                                         j++)
                                    {
                                        string headertext =
                                            dgv_repsetting.Columns[j].HeaderText;

                                        // Internal columns - don't export
                                        if (headertext == "fwarehouse" ||
                                            headertext == "row" ||
                                            headertext == "fprodid" ||
                                            headertext == "ffinid" ||
                                            headertext == "fvhrindex" ||
                                            headertext == "fbid")
                                        {
                                            continue;
                                        }

                                        // Warehouse column
                                        if (headertext == "Warehouse" && wflg == 0)
                                        {
                                            continue;
                                        }

                                        // Make sure corresponding DataTable column exists
                                        if (j < dtstock1.Columns.Count)
                                        {
                                            exportColumns.Add(j);
                                        }
                                    }


                                    int exportColumnCount = exportColumns.Count;
                                    int dataRowCount = dtstock1.Rows.Count;

                                    // Header starts at row 7
                                    int headerRow = 7;


                                    // =========================================================
                                    // WRITE HEADER IN ONE OPERATION
                                    // =========================================================

                                    if (exportColumnCount > 0)
                                    {
                                        object[,] headerArray =
                                            new object[1, exportColumnCount];

                                        for (int c = 0;
                                             c < exportColumnCount;
                                             c++)
                                        {
                                            int originalColumn =
                                                exportColumns[c];

                                            headerArray[0, c] =
                                                dgv_repsetting.Columns[
                                                    originalColumn
                                                ].HeaderText;
                                        }

                                        Microsoft.Office.Interop.Excel.Range headerRange =
                                            worksheet.Range[
                                                worksheet.Cells[headerRow, 1],
                                                worksheet.Cells[
                                                    headerRow,
                                                    exportColumnCount
                                                ]
                                            ];

                                        headerRange.Value2 = headerArray;

                                        headerRange.Font.Name = "Calibri";
                                        headerRange.Font.Bold = true;
                                        headerRange.Font.Size = 12;

                                        headerRange.HorizontalAlignment =
                                            Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                    }


                                    // =========================================================
                                    // CREATE COMPLETE DATA ARRAY
                                    // =========================================================

                                    object[,] dataArray =
                                        new object[dataRowCount, exportColumnCount];

                                    // Keep track of subtotal rows and special rows
                                    List<int> subtotalRows = new List<int>();
                                    List<int> specialRows = new List<int>();


                                    // =========================================================
                                    // LOAD DATA INTO MEMORY
                                    // =========================================================

                                    for (int i = 0; i < dataRowCount; i++)
                                    {
                                        string rowValue = "";

                                        if (dtstock1.Columns.Contains("row"))
                                        {
                                            rowValue =
                                                dtstock1.Rows[i]["row"].ToString();
                                        }

                                        string dateValue = "";

                                        if (dtstock1.Columns.Contains("date"))
                                        {
                                            dateValue =
                                                dtstock1.Rows[i]["date"].ToString();
                                        }

                                        bool subtotalFlg =
                                            dateValue == "Sub Total";

                                        if (subtotalFlg)
                                        {
                                            subtotalRows.Add(i);
                                        }

                                        if (rowValue == "-3")
                                        {
                                            specialRows.Add(i);
                                        }


                                        // =====================================================
                                        // EACH EXPORT COLUMN
                                        // =====================================================

                                        for (int c = 0;
                                             c < exportColumnCount;
                                             c++)
                                        {
                                            int j = exportColumns[c];

                                            if (j >= dtstock1.Columns.Count)
                                            {
                                                dataArray[i, c] = "";
                                                continue;
                                            }

                                            DataColumn dataColumn =
                                                dtstock1.Columns[j];

                                            object rawObject =
                                                dtstock1.Rows[i][j];

                                            if (rawObject == DBNull.Value ||
                                                rawObject == null)
                                            {
                                                dataArray[i, c] = "";
                                                continue;
                                            }

                                            string value =
                                                rawObject.ToString();


                                            // =================================================
                                            // DOUBLE / DECIMAL
                                            // =================================================

                                            if (dataColumn.DataType == typeof(double) ||
                                                dataColumn.DataType == typeof(decimal))
                                            {
                                                if (rowValue == "-3")
                                                {
                                                    dataArray[i, c] = "";
                                                }
                                                else
                                                {
                                                    if (subtotalFlg &&
                                                        value == "0")
                                                    {
                                                        dataArray[i, c] = "";
                                                    }
                                                    else
                                                    {
                                                        object decimalValue =
                                                            icomon.LoadDecimalDGVForStockReport(
                                                                value,
                                                                decimalzero
                                                            );

                                                        dataArray[i, c] =
                                                            decimalValue;
                                                    }
                                                }
                                            }

                                            // =================================================
                                            // DATE
                                            // =================================================

                                            else if (dataColumn.ColumnName == "date")
                                            {
                                                if (rowValue != "-3" &&
                                                    !subtotalFlg)
                                                {
                                                    DateTime parsedDate;

                                                    if (DateTime.TryParse(
                                                            value,
                                                            out parsedDate))
                                                    {
                                                        // Excel receives actual DateTime
                                                        dataArray[i, c] =
                                                            parsedDate;
                                                    }
                                                    else
                                                    {
                                                        dataArray[i, c] =
                                                            value;
                                                    }
                                                }
                                                else
                                                {
                                                    dataArray[i, c] =
                                                        value;
                                                }
                                            }

                                            // =================================================
                                            // OTHER DATA
                                            // =================================================

                                            else
                                            {
                                                dataArray[i, c] =
                                                    value;
                                            }
                                        }
                                    }


                                    // =========================================================
                                    // WRITE ALL DATA TO EXCEL AT ONCE
                                    // =========================================================

                                    if (dataRowCount > 0 &&
                                        exportColumnCount > 0)
                                    {
                                        Microsoft.Office.Interop.Excel.Range dataRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    headerRow + 1,
                                                    1
                                                ],
                                                worksheet.Cells[
                                                    headerRow + dataRowCount,
                                                    exportColumnCount
                                                ]
                                            ];

                                        // THE MOST IMPORTANT LINE FOR SPEED
                                        dataRange.Value2 = dataArray;

                                        dataRange.Font.Name = "Calibri";
                                        dataRange.Font.Size = 11;
                                    }


                                    // =========================================================
                                    // FORMAT DOUBLE / DECIMAL COLUMNS
                                    // SHOW EXACTLY 2 DECIMAL PLACES
                                    // =========================================================

                                    for (int c = 0;
                                         c < exportColumnCount;
                                         c++)
                                    {
                                        int originalColumn =
                                            exportColumns[c];

                                        if (originalColumn >= dtstock1.Columns.Count)
                                            continue;

                                        DataColumn dataColumn =
                                            dtstock1.Columns[originalColumn];

                                        // DOUBLE
                                        if (dataColumn.DataType == typeof(double))
                                        {
                                            if (dataRowCount > 0)
                                            {
                                                Microsoft.Office.Interop.Excel.Range numberRange =
                                                    worksheet.Range[
                                                        worksheet.Cells[
                                                            headerRow + 1,
                                                            c + 1
                                                        ],
                                                        worksheet.Cells[
                                                            headerRow + dataRowCount,
                                                            c + 1
                                                        ]
                                                    ];

                                                // SHOW 2 DECIMAL PLACES
                                                numberRange.NumberFormat = "0.00";

                                                numberRange.HorizontalAlignment =
                                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                            }
                                        }

                                        // DECIMAL
                                        else if (dataColumn.DataType == typeof(decimal))
                                        {
                                            if (dataRowCount > 0)
                                            {
                                                Microsoft.Office.Interop.Excel.Range numberRange =
                                                    worksheet.Range[
                                                        worksheet.Cells[
                                                            headerRow + 1,
                                                            c + 1
                                                        ],
                                                        worksheet.Cells[
                                                            headerRow + dataRowCount,
                                                            c + 1
                                                        ]
                                                    ];

                                                // SHOW 2 DECIMAL PLACES
                                                numberRange.NumberFormat = "0.00";

                                                numberRange.HorizontalAlignment =
                                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                            }
                                        }
                                    }


                                    // =========================================================
                                    // FORMAT SUBTOTAL ROWS
                                    // =========================================================

                                    foreach (int rowIndex in subtotalRows)
                                    {
                                        Microsoft.Office.Interop.Excel.Range subtotalRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    headerRow + 1 + rowIndex,
                                                    1
                                                ],
                                                worksheet.Cells[
                                                    headerRow + 1 + rowIndex,
                                                    exportColumnCount
                                                ]
                                            ];

                                        subtotalRange.Font.Name = "Calibri";
                                        subtotalRange.Font.Bold = true;
                                        subtotalRange.Font.Size = 11;
                                    }


                                    // =========================================================
                                    // FORMAT SPECIAL ROWS
                                    // =========================================================

                                    foreach (int rowIndex in specialRows)
                                    {
                                        Microsoft.Office.Interop.Excel.Range specialRange =
                                            worksheet.Range[
                                                worksheet.Cells[
                                                    headerRow + 1 + rowIndex,
                                                    1
                                                ],
                                                worksheet.Cells[
                                                    headerRow + 1 + rowIndex,
                                                    exportColumnCount
                                                ]
                                            ];

                                        specialRange.Font.Name = "Calibri";
                                        specialRange.Font.Bold = true;
                                        specialRange.Font.Size = 11;
                                    }


                                    // =========================================================
                                    // FORMAT DATE COLUMN
                                    // =========================================================

                                    for (int c = 0;
                                         c < exportColumnCount;
                                         c++)
                                    {
                                        int originalColumn =
                                            exportColumns[c];

                                        if (originalColumn >= dtstock1.Columns.Count)
                                            continue;

                                        if (dtstock1.Columns[
                                                originalColumn
                                            ].ColumnName == "date")
                                        {
                                            if (dataRowCount > 0)
                                            {
                                                Microsoft.Office.Interop.Excel.Range dateColumnRange =
                                                    worksheet.Range[
                                                        worksheet.Cells[
                                                            headerRow + 1,
                                                            c + 1
                                                        ],
                                                        worksheet.Cells[
                                                            headerRow + dataRowCount,
                                                            c + 1
                                                        ]
                                                    ];

                                                dateColumnRange.NumberFormat =
                                                    "dd/mm/yyyy";
                                            }
                                        }
                                    }


                                    // =========================================================
                                    // AUTOFIT
                                    // =========================================================

                                    worksheet.Columns.AutoFit();


                                    // =========================================================
                                    // OPTIONAL: LIMIT VERY WIDE COLUMNS
                                    // =========================================================

                                    // Uncomment if some columns become extremely wide
                                    //
                                    // worksheet.Columns.ColumnWidth = 15;


                                    // =========================================================
                                    // SAVE XLSX
                                    // =========================================================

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
                                        Type.Missing
                                    );


                                    // =========================================================
                                    // CLOSE EXCEL
                                    // =========================================================

                                    workbook.Close(false);
                                    xlapp.Quit();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(
                                        "Excel Export Error:\n\n" +
                                        ex.Message +
                                        "\n\n" +
                                        ex.StackTrace,
                                        "Export Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error
                                    );
                                }
                                finally
                                {
                                    // =========================================================
                                    // RELEASE COM OBJECTS
                                    // =========================================================

                                    if (worksheet != null)
                                    {
                                        ReleaseObject(worksheet);
                                        worksheet = null;
                                    }

                                    if (workbook != null)
                                    {
                                        ReleaseObject(workbook);
                                        workbook = null;
                                    }

                                    if (xlapp != null)
                                    {
                                        ReleaseObject(xlapp);
                                        xlapp = null;
                                    }

                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();

                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                }
                            }
                        }
                        finally
                        {
                            pictureBoxLoading.Visible = false;
                            this.Cursor = Cursors.Default;
                        }


                        // =============================================================
                        // SHOW YOUR EXISTING FORM
                        // =============================================================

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
                    "Export Error:\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }*/

            ExportExcelFile();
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
                // CHECK DATES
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

                string dateText =
                    dtime.ToString("dd/MM/yyyy") +
                    " To " +
                    dtime2.ToString("dd/MM/yyyy");

                // =========================================================
                // SAVE FILE
                // =========================================================

                SaveFileDialog sfd = new SaveFileDialog();

                sfd.InitialDirectory = @"C:\";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.DefaultExt = "xlsx";
                sfd.AddExtension = true;
                //sfd.FileName = "Stock Ledger.xlsx";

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

                Application.DoEvents();

                // =========================================================
                // CREATE EXCEL
                // =========================================================

                xlapp = new Microsoft.Office.Interop.Excel.Application();

                ExcelRetry(delegate
                {
                    xlapp.ScreenUpdating = false;
                    xlapp.EnableEvents = false;
                    xlapp.DisplayAlerts = false;
                    //xlapp.Visible = false;
                    xlapp.UserControl = false;
                });

                // =========================================================
                // CREATE WORKBOOK
                // =========================================================

                ExcelRetry(delegate
                {
                    workbook = xlapp.Workbooks.Add(
                        Microsoft.Office.Interop.Excel.XlWBATemplate
                        .xlWBATWorksheet);
                });

                ExcelRetry(delegate
                {
                    worksheet =
                        (Microsoft.Office.Interop.Excel.Worksheet)
                        workbook.Worksheets[1];
                });

                ExcelRetry(delegate
                {
                    worksheet.Name = lbl_report.Text;
                });

                // =========================================================
                // COMPANY INFORMATION
                // =========================================================

                DataTable dtCompany = null;

                try
                {
                    dtCompany = icomon.CompanyReports();
                }
                catch
                {
                    dtCompany = null;
                }

                string comname = "";
                string add = "";

                if (dtCompany != null &&
                    dtCompany.Rows.Count > 0)
                {
                    try
                    {
                        if (dtCompany.Columns.Contains("companyname"))
                        {
                            comname =
                                dtCompany.Rows[0]["companyname"]
                                .ToString();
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
                            add =
                                dtCompany.Rows[0]["Address"]
                                .ToString();
                        }
                    }
                    catch
                    {
                        add = "";
                    }
                }

                

                string addressText = add ?? "";

                // Literal \r\n
                addressText = addressText.Replace(
                    "\\r\\n",
                    "\n");

                // Literal /r/n
                addressText = addressText.Replace(
                    "/r/n",
                    "\n");

                // Literal \n
                addressText = addressText.Replace(
                    "\\n",
                    "\n");

                // Windows CRLF
                addressText = addressText.Replace(
                    "\r\n",
                    "\n");

                // CR
                addressText = addressText.Replace(
                    "\r",
                    "\n");

                // =========================================================
                // CLEAN ADDRESS LINES
                // =========================================================

                string[] addressParts =
                    addressText.Split(
                        new string[] { "\n" },
                        StringSplitOptions.None);

                List<string> cleanAddressLines =
                    new List<string>();

                foreach (string line in addressParts)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        cleanAddressLines.Add(
                            line.Trim());
                    }
                }

               

                string finalAddress = "";

                if (cleanAddressLines.Count > 0)
                {
                    finalAddress =
                        string.Join(
                            "\n",
                            cleanAddressLines);
                }

                // =========================================================
                // FIND EXPORT COLUMNS
                // =========================================================

                List<int> exportColumns =
                    new List<int>();

                for (int j = 0;
                     j < dgv_repsetting.Columns.Count;
                     j++)
                {
                    string headerText =
                        dgv_repsetting.Columns[j].HeaderText;

                    // Internal columns
                    if (headerText.Equals(
                            "fwarehouse",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        headerText.Equals(
                            "row",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        headerText.Equals(
                            "fprodid",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        headerText.Equals(
                            "ffinid",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        headerText.Equals(
                            "fvhrindex",
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        headerText.Equals(
                            "fbid",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Warehouse
                    if (headerText.Equals(
                            "Warehouse",
                            StringComparison.OrdinalIgnoreCase)
                        &&
                        wflg == 0)
                    {
                        continue;
                    }

                    if (j < dtstock1.Columns.Count)
                    {
                        exportColumns.Add(j);
                    }
                }

                int exportColumnCount =
                    exportColumns.Count;

                int dataRowCount =
                    dtstock1.Rows.Count;

                if (exportColumnCount == 0)
                {
                    MessageBox.Show(
                        "No columns available for export.",
                        "Export",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                

                int companyRow = 1;
                int addressRow = 2;
                int blankRow1 = 3;
                int dateRow = 4;
                int productRow = 5;
                int blankRow2 = 6;
                int headerRow = 7;

                // =========================================================
                // COMPANY NAME
                // =========================================================

                Microsoft.Office.Interop.Excel.Range companyRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        companyRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    companyRow,
                                    1],
                                worksheet.Cells[
                                    companyRow,
                                    exportColumnCount]];

                        companyRange.Merge();

                        companyRange.Value2 =
                            comname;

                        companyRange.Font.Name =
                            "Calibri";

                        companyRange.Font.Size =
                            14;

                        companyRange.Font.Bold =
                            true;

                        companyRange.HorizontalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlHAlign.xlHAlignCenter;

                        companyRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlVAlign.xlVAlignCenter;

                        companyRange.WrapText =
                            false;

                        worksheet.Rows[
                            companyRow].RowHeight = 25;
                    });
                }
                finally
                {
                    ReleaseObject(companyRange);
                }

                

                Microsoft.Office.Interop.Excel.Range addressRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        addressRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    addressRow,
                                    1],
                                worksheet.Cells[
                                    addressRow,
                                    exportColumnCount]];

                        // Merge entire row
                        addressRange.Merge();

                        // Put address into ONE cell
                        addressRange.Value2 =
                            finalAddress;

                        addressRange.Font.Name =
                            "Calibri";

                        addressRange.Font.Size =
                            11;

                        addressRange.Font.Bold =
                            false;

                        addressRange.HorizontalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlHAlign.xlHAlignCenter;

                        addressRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlVAlign.xlVAlignCenter;

                        // REQUIRED
                        // Show each line separately
                        addressRange.WrapText = true;

                        // =================================================
                        // ROW HEIGHT
                        // =================================================

                        int lineCount =
                            cleanAddressLines.Count;

                        if (lineCount <= 0)
                        {
                            lineCount = 1;
                        }

                        double rowHeight =
                            lineCount * 16;

                        if (rowHeight < 20)
                        {
                            rowHeight = 20;
                        }

                        // Prevent excessive height
                        if (rowHeight > 120)
                        {
                            rowHeight = 120;
                        }

                        worksheet.Rows[
                            addressRow].RowHeight =
                            rowHeight;
                    });
                }
                finally
                {
                    ReleaseObject(addressRange);
                }

                // =========================================================
                // BLANK ROW
                // =========================================================

                ExcelRetry(delegate
                {
                    worksheet.Rows[
                        blankRow1].RowHeight = 8;
                });

                // =========================================================
                // DATE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range dateRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        dateRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    dateRow,
                                    1],
                                worksheet.Cells[
                                    dateRow,
                                    exportColumnCount]];

                        dateRange.Merge();

                        dateRange.Value2 =
                            "From : " +
                            dtime.ToString("dd-MM-yyyy") +
                            "    To : " +
                            dtime2.ToString("dd-MM-yyyy");

                        dateRange.Font.Name =
                            "Calibri";

                        dateRange.Font.Size =
                            11;

                        dateRange.Font.Bold =
                            true;

                        dateRange.HorizontalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlHAlign.xlHAlignCenter;

                        dateRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlVAlign.xlVAlignCenter;

                        dateRange.WrapText =
                            false;

                        worksheet.Rows[
                            dateRow].RowHeight = 20;
                    });
                }
                finally
                {
                    ReleaseObject(dateRange);
                }

                // =========================================================
                // PRODUCT / WAREHOUSE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range productRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        productRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    productRow,
                                    1],
                                worksheet.Cells[
                                    productRow,
                                    exportColumnCount]];

                        productRange.Merge();

                        string productText = "";

                        if (!string.IsNullOrWhiteSpace(product_Name))
                        {
                            productText =
                                product_Name;
                        }

                        if (!string.IsNullOrWhiteSpace(warehouse_Name))
                        {
                            if (!string.IsNullOrWhiteSpace(productText))
                            {
                                productText += "    ";
                            }

                            productText +=
                                warehouse_Name;
                        }

                        productRange.Value2 =
                            productText;

                        productRange.Font.Name =
                            "Calibri";

                        productRange.Font.Size =
                            11;

                        productRange.Font.Bold =
                            true;

                        productRange.HorizontalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlHAlign.xlHAlignCenter;

                        productRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlVAlign.xlVAlignCenter;

                        productRange.WrapText =
                            false;

                        worksheet.Rows[
                            productRow].RowHeight = 20;
                    });
                }
                finally
                {
                    ReleaseObject(productRange);
                }

                // =========================================================
                // BLANK ROW
                // =========================================================

                ExcelRetry(delegate
                {
                    worksheet.Rows[
                        blankRow2].RowHeight = 8;
                });

                // =========================================================
                // HEADER ARRAY
                // =========================================================

                object[,] headerArray =
                    new object[
                        1,
                        exportColumnCount];

                for (int c = 0;
                     c < exportColumnCount;
                     c++)
                {
                    int originalColumn =
                        exportColumns[c];

                    headerArray[0, c] =
                        dgv_repsetting
                        .Columns[
                            originalColumn]
                        .HeaderText;
                }

                // =========================================================
                // WRITE HEADER
                // =========================================================

                Microsoft.Office.Interop.Excel.Range headerRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        headerRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    headerRow,
                                    1],
                                worksheet.Cells[
                                    headerRow,
                                    exportColumnCount]];

                        headerRange.Value2 =
                            headerArray;

                        headerRange.Font.Name =
                            "Calibri";

                        headerRange.Font.Bold =
                            true;

                        headerRange.Font.Size =
                            11;

                        headerRange.HorizontalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlHAlign.xlHAlignCenter;

                        headerRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel
                            .XlVAlign.xlVAlignCenter;

                        headerRange.WrapText =
                            true;

                        headerRange.Borders.LineStyle =
                            Microsoft.Office.Interop.Excel
                            .XlLineStyle.xlContinuous;

                        headerRange.Borders.Weight =
                            Microsoft.Office.Interop.Excel
                            .XlBorderWeight.xlThin;

                        worksheet.Rows[
                            headerRow].RowHeight = 30;
                    });
                }
                finally
                {
                    ReleaseObject(headerRange);
                }

                // =========================================================
                // DATA ARRAY
                // =========================================================

                object[,] dataArray =
                    new object[
                        dataRowCount,
                        exportColumnCount];

                List<int> subtotalRows =
                    new List<int>();

                List<int> specialRows =
                    new List<int>();

                // =========================================================
                // LOAD DATA INTO ARRAY
                // =========================================================

                for (int i = 0;
                     i < dataRowCount;
                     i++)
                {
                    string rowValue = "";

                    if (dtstock1.Columns.Contains("row"))
                    {
                        rowValue =
                            dtstock1.Rows[i]["row"]
                            .ToString();
                    }

                    string dateValue = "";

                    if (dtstock1.Columns.Contains("date"))
                    {
                        dateValue =
                            dtstock1.Rows[i]["date"]
                            .ToString();
                    }

                    bool subtotalFlg =
                        dateValue.Equals(
                            "Sub Total",
                            StringComparison
                            .OrdinalIgnoreCase);

                    if (subtotalFlg)
                    {
                        subtotalRows.Add(i);
                    }

                    if (rowValue == "-3")
                    {
                        specialRows.Add(i);
                    }

                    // =====================================================
                    // COLUMNS
                    // =====================================================

                    for (int c = 0;
                         c < exportColumnCount;
                         c++)
                    {
                        int j =
                            exportColumns[c];

                        if (j >= dtstock1.Columns.Count)
                        {
                            dataArray[i, c] = "";
                            continue;
                        }

                        DataColumn dataColumn =
                            dtstock1.Columns[j];

                        object rawObject =
                            dtstock1.Rows[i][j];

                        // NULL
                        if (rawObject == null ||
                            rawObject == DBNull.Value)
                        {
                            dataArray[i, c] = "";
                            continue;
                        }

                        string value =
                            rawObject.ToString();

                        // =================================================
                        // DOUBLE / DECIMAL
                        // =================================================

                        if (dataColumn.DataType ==
                                typeof(double)
                            ||
                            dataColumn.DataType ==
                                typeof(decimal))
                        {
                            if (rowValue == "-3")
                            {
                                dataArray[i, c] = "";
                            }
                            else
                            {
                                if (subtotalFlg &&
                                    value == "0")
                                {
                                    dataArray[i, c] = "";
                                }
                                else
                                {
                                    object decimalValue =
                                        icomon
                                        .LoadDecimalDGVForStockReport(
                                            value,
                                            decimalzero);

                                    dataArray[i, c] =
                                        decimalValue;
                                }
                            }

                            continue;
                        }

                        // =================================================
                        // DATE
                        // =================================================

                        if (dataColumn.ColumnName.Equals(
                                "date",
                                StringComparison
                                .OrdinalIgnoreCase))
                        {
                            if (rowValue != "-3" &&
                                !subtotalFlg)
                            {
                                DateTime parsedDate;

                                if (DateTime.TryParse(
                                    value,
                                    out parsedDate))
                                {
                                    dataArray[i, c] =
                                        parsedDate;
                                }
                                else
                                {
                                    dataArray[i, c] =
                                        value;
                                }
                            }
                            else
                            {
                                dataArray[i, c] =
                                    value;
                            }

                            continue;
                        }

                        // =================================================
                        // OTHER DATA
                        // =================================================

                        if (value.Length > 32767)
                        {
                            value =
                                value.Substring(
                                    0,
                                    32767);
                        }

                        dataArray[i, c] =
                            value;
                    }
                }

                // =========================================================
                // WRITE ALL DATA AT ONCE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range dataRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        if (dataRowCount > 0 &&
                            exportColumnCount > 0)
                        {
                            dataRange =
                                worksheet.Range[
                                    worksheet.Cells[
                                        headerRow + 1,
                                        1],
                                    worksheet.Cells[
                                        headerRow +
                                        dataRowCount,
                                        exportColumnCount]];

                            dataRange.Value2 =
                                dataArray;

                            dataRange.Font.Name =
                                "Calibri";

                            dataRange.Font.Size =
                                10;

                            dataRange.Borders.LineStyle =
                                Microsoft.Office.Interop.Excel
                                .XlLineStyle.xlContinuous;

                            dataRange.Borders.Weight =
                                Microsoft.Office.Interop.Excel
                                .XlBorderWeight.xlThin;
                        }
                    });
                }
                finally
                {
                    ReleaseObject(dataRange);
                }

                // =========================================================
                // NUMBER FORMAT
                // =========================================================

                for (int c = 0;
                     c < exportColumnCount;
                     c++)
                {
                    int originalColumn =
                        exportColumns[c];

                    if (originalColumn >=
                        dtstock1.Columns.Count)
                    {
                        continue;
                    }

                    DataColumn dataColumn =
                        dtstock1.Columns[
                            originalColumn];

                    if (dataColumn.DataType ==
                            typeof(double)
                        ||
                        dataColumn.DataType ==
                            typeof(decimal))
                    {
                        Microsoft.Office.Interop.Excel.Range numberRange = null;

                        try
                        {
                            ExcelRetry(delegate
                            {
                                numberRange =
                                    worksheet.Range[
                                        worksheet.Cells[
                                            headerRow + 1,
                                            c + 1],
                                        worksheet.Cells[
                                            headerRow +
                                            dataRowCount,
                                            c + 1]];

                                numberRange.NumberFormat =
                                    "#,##0.00";

                                numberRange.HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel
                                    .XlHAlign.xlHAlignRight;
                            });
                        }
                        finally
                        {
                            ReleaseObject(numberRange);
                        }
                    }
                }

                // =========================================================
                // DATE FORMAT
                // =========================================================

                for (int c = 0;
                     c < exportColumnCount;
                     c++)
                {
                    int originalColumn =
                        exportColumns[c];

                    if (originalColumn >=
                        dtstock1.Columns.Count)
                    {
                        continue;
                    }

                    if (dtstock1.Columns[
                            originalColumn]
                        .ColumnName.Equals(
                            "date",
                            StringComparison
                            .OrdinalIgnoreCase))
                    {
                        Microsoft.Office.Interop.Excel.Range dateColumnRange = null;

                        try
                        {
                            ExcelRetry(delegate
                            {
                                if (dataRowCount > 0)
                                {
                                    dateColumnRange =
                                        worksheet.Range[
                                            worksheet.Cells[
                                                headerRow + 1,
                                                c + 1],
                                            worksheet.Cells[
                                                headerRow +
                                                dataRowCount,
                                                c + 1]];

                                    dateColumnRange.NumberFormat =
                                        "dd-mm-yyyy";

                                    dateColumnRange.HorizontalAlignment =
                                        Microsoft.Office.Interop.Excel
                                        .XlHAlign.xlHAlignCenter;
                                }
                            });
                        }
                        finally
                        {
                            ReleaseObject(dateColumnRange);
                        }
                    }
                }

                // =========================================================
                // SUBTOTAL FORMAT
                // =========================================================

                foreach (int rowIndex in subtotalRows)
                {
                    Microsoft.Office.Interop.Excel.Range subtotalRange = null;

                    try
                    {
                        ExcelRetry(delegate
                        {
                            int excelRow =
                                headerRow +
                                1 +
                                rowIndex;

                            subtotalRange =
                                worksheet.Range[
                                    worksheet.Cells[
                                        excelRow,
                                        1],
                                    worksheet.Cells[
                                        excelRow,
                                        exportColumnCount]];

                            subtotalRange.Font.Name =
                                "Calibri";

                            subtotalRange.Font.Bold =
                                true;

                            subtotalRange.Font.Size =
                                11;

                            subtotalRange.Borders[
                                Microsoft.Office.Interop.Excel
                                .XlBordersIndex.xlEdgeTop]
                                .LineStyle =
                                Microsoft.Office.Interop.Excel
                                .XlLineStyle.xlContinuous;
                        });
                    }
                    finally
                    {
                        ReleaseObject(subtotalRange);
                    }
                }

                // =========================================================
                // SPECIAL ROW FORMAT
                // =========================================================

                foreach (int rowIndex in specialRows)
                {
                    Microsoft.Office.Interop.Excel.Range specialRange = null;

                    try
                    {
                        ExcelRetry(delegate
                        {
                            int excelRow =
                                headerRow +
                                1 +
                                rowIndex;

                            specialRange =
                                worksheet.Range[
                                    worksheet.Cells[
                                        excelRow,
                                        1],
                                    worksheet.Cells[
                                        excelRow,
                                        exportColumnCount]];

                            specialRange.Font.Name =
                                "Calibri";

                            specialRange.Font.Bold =
                                true;

                            specialRange.Font.Size =
                                11;
                        });
                    }
                    finally
                    {
                        ReleaseObject(specialRange);
                    }
                }

                // =========================================================
                // COLUMN WIDTH
                // =========================================================

                for (int c = 0;
                     c < exportColumnCount;
                     c++)
                {
                    Microsoft.Office.Interop.Excel.Range columnRange = null;

                    try
                    {
                        ExcelRetry(delegate
                        {
                            int excelColumn =
                                c + 1;

                            columnRange =
                                worksheet.Range[
                                    ExcelColumnName(excelColumn) +
                                    ":" +
                                    ExcelColumnName(excelColumn)];

                            string header = "";

                            try
                            {
                                header =
                                    dgv_repsetting
                                    .Columns[
                                        exportColumns[c]]
                                    .HeaderText;
                            }
                            catch
                            {
                                header =
                                    dtstock1.Columns[
                                        exportColumns[c]]
                                    .ColumnName;
                            }

                            double columnWidth = 12;

                            if (header.Equals(
                                "Date",
                                StringComparison
                                .OrdinalIgnoreCase))
                            {
                                columnWidth = 12;
                            }
                            else if (header.Equals(
                                "Voucher",
                                StringComparison
                                .OrdinalIgnoreCase))
                            {
                                columnWidth = 18;
                            }
                            else if (header.Equals(
                                "Voucher No",
                                StringComparison
                                .OrdinalIgnoreCase))
                            {
                                columnWidth = 14;
                            }
                            else if (header.IndexOf(
                                "Qty",
                                StringComparison
                                .OrdinalIgnoreCase) >= 0)
                            {
                                columnWidth = 13;
                            }
                            else if (header.IndexOf(
                                "Value",
                                StringComparison
                                .OrdinalIgnoreCase) >= 0)
                            {
                                columnWidth = 15;
                            }
                            else if (header.IndexOf(
                                "Rate",
                                StringComparison
                                .OrdinalIgnoreCase) >= 0)
                            {
                                columnWidth = 12;
                            }

                            columnRange.ColumnWidth =
                                columnWidth;
                        });
                    }
                    finally
                    {
                        ReleaseObject(columnRange);
                    }
                }

                // =========================================================
                // PAGE SETUP
                // =========================================================

                ExcelRetry(delegate
                {
                    worksheet.PageSetup.Orientation =
                        Microsoft.Office.Interop.Excel
                        .XlPageOrientation.xlLandscape;

                    worksheet.PageSetup.Zoom =
                        false;

                    worksheet.PageSetup.FitToPagesWide =
                        1;

                    worksheet.PageSetup.FitToPagesTall =
                        false;

                    worksheet.PageSetup.LeftMargin =
                        xlapp.InchesToPoints(0.25);

                    worksheet.PageSetup.RightMargin =
                        xlapp.InchesToPoints(0.25);

                    worksheet.PageSetup.TopMargin =
                        xlapp.InchesToPoints(0.40);

                    worksheet.PageSetup.BottomMargin =
                        xlapp.InchesToPoints(0.40);

                    worksheet.PageSetup.CenterHorizontally =
                        true;
                });

                // =========================================================
                // PRINT AREA
                // =========================================================

                Microsoft.Office.Interop.Excel.Range printRange = null;

                try
                {
                    ExcelRetry(delegate
                    {
                        printRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    1,
                                    1],
                                worksheet.Cells[
                                    headerRow +
                                    dataRowCount,
                                    exportColumnCount]];

                        worksheet.PageSetup.PrintArea =
                            printRange.Address;
                    });
                }
                finally
                {
                    ReleaseObject(printRange);
                }

                // =========================================================
                // SAVE
                // =========================================================

                ExcelRetry(delegate
                {
                    workbook.SaveAs(
                        sfd.FileName,
                        Microsoft.Office.Interop.Excel
                        .XlFileFormat.xlOpenXMLWorkbook,
                        Type.Missing,
                        Type.Missing,
                        false,
                        false,
                        Microsoft.Office.Interop.Excel
                        .XlSaveAsAccessMode.xlExclusive,
                        Type.Missing,
                        Type.Missing,
                        Type.Missing,
                        Type.Missing,
                        Type.Missing);
                }, 15, 300);

                // =========================================================
                // CLOSE WORKBOOK
                // =========================================================

                ExcelRetry(delegate
                {
                    workbook.Close(false);
                });

                // =========================================================
                // QUIT EXCEL
                // =========================================================

                ExcelRetry(delegate
                {
                    xlapp.Quit();
                });

                // =========================================================
                // SUCCESS
                // =========================================================

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                // =========================================================
                // OPEN YOUR EXISTING FORM
                // =========================================================

                try
                {
                    mfrmu1.StartPosition =
                        FormStartPosition.CenterScreen;

                    mfrmu1.ShowDialog();
                }
                catch
                {
                }
            }
            catch (Exception ex)
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                MessageBox.Show(
                    "Excel Export Error:\r\n\r\n" +
                    ex.Message +
                    "\r\n\r\n" +
                    ex.StackTrace,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // =========================================================
                // RELEASE WORKSHEET
                // =========================================================

                if (worksheet != null)
                {
                    ReleaseObject(worksheet);
                    worksheet = null;
                }

                // =========================================================
                // RELEASE WORKBOOK
                // =========================================================

                if (workbook != null)
                {
                    try
                    {
                        workbook.Close(false);
                    }
                    catch
                    {
                    }

                    ReleaseObject(workbook);
                    workbook = null;
                }

                // =========================================================
                // RELEASE EXCEL
                // =========================================================

                if (xlapp != null)
                {
                    try
                    {
                        xlapp.DisplayAlerts = true;
                        xlapp.EnableEvents = true;
                        xlapp.ScreenUpdating = true;
                    }
                    catch
                    {
                    }

                    try
                    {
                        xlapp.Quit();
                    }
                    catch
                    {
                    }

                    ReleaseObject(xlapp);
                    xlapp = null;
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                GC.Collect();
                GC.WaitForPendingFinalizers();

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }
        }


        private void ExcelRetry(
    Action action,
    int maxRetry = 10,
    int delayMilliseconds = 200)
        {
            int retry = 0;

            while (true)
            {
                try
                {
                    action();
                    return;
                }
                catch (System.Runtime.InteropServices.COMException ex)
                {
                    // RPC_E_CALL_REJECTED
                    // 0x80010001
                    if ((uint)ex.ErrorCode != 0x80010001)
                    {
                        throw;
                    }

                    retry++;

                    if (retry >= maxRetry)
                    {
                        throw;
                    }

                    System.Threading.Thread.Sleep(
                        delayMilliseconds);
                }
            }
        }


        private string ExcelColumnName(int columnNumber)
        {
            string columnName = "";

            while (columnNumber > 0)
            {
                int modulo =
                    (columnNumber - 1) % 26;

                columnName =
                    Convert.ToChar(
                        'A' + modulo) +
                    columnName;

                columnNumber =
                    (columnNumber - modulo) / 26;
            }

            return columnName;
        }

        private void ReleaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.Message, "Error");
            }
            finally
            {
                GC.Collect();
            }
        }


        private void btn_end_Click(object sender, EventArgs e)
        {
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

                dgv_repsetting.Rows.Clear();

                endflg = 0;

                for (int j = startflg; j < dtstock1.Rows.Count; j++)
                {
                    if (fstocktype == 1)
                    {


                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);

                        if ((rowid == "-3") || (date == "Sub Total"))
                        {

                            dgv_repsetting.Rows[i].Selected = false;

                            dgv_repsetting.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                        else
                        {
                            dgv_repsetting.Rows[i].Selected = false;
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "qtyissue") || (colname == "qtyissuevalue") || (colname == "qtyreceived") || (colname == "qtyrecvalue") || (colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                            {

                                if (rowid != "-3")
                                {
                                    if (date == "Sub Total")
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
                                    }
                                }
                                else
                                {
                                    data = "";
                                }
                            }


                            dgv_repsetting.Rows[i].Cells["" + colname + ""].Value = data;

                        }


                        //page count
                        if (i == 0)
                        {
                            lbl_totapage.Text = qutt.ToString();
                        }

                    }
                    else if (fstocktype == 2)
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void btn_srt_Click(object sender, EventArgs e)
        {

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
                
                dgv_repsetting.Rows.Clear();

                for (int j = 0; j < dtstock1.Rows.Count; j++)
                {

                    if (fstocktype == 1)
                    {

                        String rowid = dtstock1.Rows[j]["row"].ToString();

                        String date = dtstock1.Rows[j]["date"].ToString();

                        var row = new DataGridViewRow();

                        dgv_repsetting.Rows.Add(row);

                        if ((rowid == "-3") || (date == "Sub Total"))
                        {

                            dgv_repsetting.Rows[j].Selected = false;

                            dgv_repsetting.Rows[j].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }

                        for (int k = 0; k < dtstock1.Columns.Count; k++)
                        {
                            String colname = dtstock1.Columns[k].ColumnName;


                            String data = dtstock1.Rows[j]["" + colname + ""].ToString();


                            if ((colname == "qtyissue") || (colname == "qtyissuevalue") || (colname == "qtyreceived") || (colname == "qtyrecvalue") || (colname == "balance") || (colname == "balvalue") || (colname == "Avg_rate"))
                            {

                                if (rowid != "-3")
                                {
                                    if (date == "Sub Total")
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
                                    }
                                }
                                else
                                {
                                    data = "";
                                }
                            }


                            dgv_repsetting.Rows[j].Cells["" + colname + ""].Value = data;




                        }


                        //page count
                        if (j == 0)
                        {
                            lbl_totapage.Text = "1";
                        }
                    }

                    else if (fstocktype == 2)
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

                    }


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

        private void dgv_repsetting_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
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

        private void dgv_repsetting_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_repsetting_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_repsetting_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (fstocktype == 1)//Stock Ledger
            {

                try
                {
                    int index = dgv_repsetting.CurrentRow.Index;

                    finid = int.Parse(dgv_repsetting.Rows[index].Cells["ffinid"].Value.ToString());

                    fvchindex = int.Parse(dgv_repsetting.Rows[index].Cells["fvhrindex"].Value.ToString());

                    fvoucherno = dgv_repsetting.Rows[index].Cells["voucherno"].Value.ToString();

                    int fbid = int.Parse(dgv_repsetting.Rows[index].Cells["fbid"].Value.ToString());

                    drow = 0;
                    prod=0;
                    warh=0;
                    dbclkindex = 0;

                    if (finid > 0 && fvchindex > 0)
                    {
                        
                        cmb_fprodid1.SelectedValue = product_id;

                        cmb_fwarehouse1.SelectedValue = warehouse_id;

                        cmb_dtformat.Text = dateformat;

                        //From Date
                        fromdate = fromdate.Substring(0, 10);

                        String yr = fromdate.Substring(0, 4);
                        String mon = fromdate.Substring(5, 2);
                        String day = fromdate.Substring(8, 2);

                        fromdate = "" + day + "/" + mon + "/" + yr + "";

                        DateTime dtt;
                        dtt = icomon.ConvertManisheeDateFormat(fromdate);

                        dt_frmdt.Value = dtt;

                        fromdate = "" + yr + "-" + mon + "-" + day + "";
                        //
                        

                        //To Date
                        todate = todate.Substring(0, 10);

                        yr = todate.Substring(0, 4);
                        mon = todate.Substring(5, 2);
                        day = todate.Substring(8, 2);

                        todate = "" + day + "/" + mon + "/" + yr + "";

                        dtt = icomon.ConvertManisheeDateFormat(todate);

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

                        prod=int.Parse(dgv_repsetting.Rows[index].Cells["fprodid"].Value.ToString());

                        warh=int.Parse(dgv_repsetting.Rows[index].Cells["fwarehouse"].Value.ToString());

                        drow = int.Parse(dgv_repsetting.Rows[index].Cells["row"].Value.ToString());

                        btn_submit.PerformClick();

                        dblclick = false;
                    }
                }
                catch
                {
                    dblclick = false;
                }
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
                     j < dgv_repsetting.Columns.Count;
                     j++)
                {
                    DataGridViewColumn gridColumn =
                        dgv_repsetting.Columns[j];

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
                        "fwarehouse",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "row",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "fprodid",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "ffinid",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "fvhrindex",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (columnName.Equals(
                        "fbid",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // -----------------------------------------------------
                    // WAREHOUSE
                    // -----------------------------------------------------

                    if (wflg == 0 &&
                        headerText.Equals(
                            "Warehouse",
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

                try
                {
                    DataTable dtCompany =
                        icomon.CompanyReports();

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

                        // -------------------------------------------------
                        // MOBILE NOT USED
                        // -------------------------------------------------
                    }
                }
                catch
                {
                    companyName = "";
                    companyAddress = "";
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

                    
                    product_Name,

                    
                    warehouse_Name,

                    lbl_report.Text,

                    ""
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

        private void chk_hide_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_hide.Checked == true)
            {
                pnl_cen_right.Visible = false;
                
            }
            else
            {
                pnl_cen_right.Visible = true;
               
            }
        }
    }
}
