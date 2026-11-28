
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Manishee
{
    public partial class frm_stock_reconcilation : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();

        int wflg = 0;

        DataTable dtstock = new DataTable();

        List<string> FndDouble = new List<string>();

        String decimalzero = "00";

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu1 = new frm_message("Export Sucessfully");

        frm_message mfrmu2 = new frm_message("Import Sucessfully");

        string filePath = string.Empty;
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;

        List<StockReconciliation> Stkrecon = new List<StockReconciliation>();

        String product_Name = "";
        String warehouse_Name = "";

        public frm_stock_reconcilation()
        {
            InitializeComponent();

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

        private void frm_stock_reconcilation_Load(object sender, EventArgs e)
        {
            this.Text = lbl_report.Text.Trim();

            icomon.Loadwarehouse(cmb_fwarehouse1);

            icomon.LoadProductMasterSITS(cmb_fprodid1);

            btn_import.Enabled = false;

            btn_save.Enabled = false;

            btn_print.Enabled = false;
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            try
            {
                wflg = 0;

                DataTable productdt = new DataTable();
                DataTable warehousedt = new DataTable();

                if (cmb_fprodid1.SelectedIndex <= 0)
                {

                    MessageBox.Show("Please Select Product", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                String pmid = "";
                try
                {
                    pmid = cmb_fprodid1.SelectedValue.ToString();
                }
                catch
                {

                    MessageBox.Show("Product Selection Error", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                int maintain_warehousewise_stock = 0;

                maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");


                if (maintain_warehousewise_stock == 1)
                {
                    if (cmb_fwarehouse1.SelectedIndex <= 0)
                    {

                        MessageBox.Show("Please Select Warehouse", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    String wmid = "";
                    try
                    {
                        wmid = cmb_fwarehouse1.SelectedValue.ToString();
                    }
                    catch
                    {
                        MessageBox.Show("Warehouse Selection Error", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    wflg = 1;

                    warehousedt = icomon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");//warehouse master
                }
                else
                {
                    if (cmb_fwarehouse1.SelectedIndex > 0)
                    {

                        MessageBox.Show("Please Unselect Warehouse", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }


                productdt = icomon.LoadChainGroupForReport(pmid, "flview_productmaster", "fl_productmaster", "ProductSearch");//product master


                String warehouse = "";
                String product = "";
               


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

                            
                        }
                        else
                        {

                            MessageBox.Show("No Child In Warehouse", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

                       
                    }

                }
                else
                {

                    MessageBox.Show("No Child In Product", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                if (warehouse != "")
                {
                    warehouse = "and (" + warehouse + ")";
                }

                product = "(" + product + ")";

                String fromdt = "";
                try
                {
                    fromdt = dt_frmdt.Value.ToString("yyyy-MM-dd");
                }
                catch
                {

                    MessageBox.Show("From Date Error", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                
                String query = "";

                //query = @"with leger as( select fdate,fvoucherno,fvchindex ,ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by fdate,fprodid,fvchindex asc,fwarehouse asc,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50)) as row,(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,(case when fpostqty<0 then fpostqty else 0 end) as qtyissuebalance,(case when fpostqty>0 then fpostqty else 0 end) as qtyrecbalance,(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue,fprodid,fwarehouse,ffinid,(select fmasterid from fl_productvaluationmethod where fmasterid=(select fvaluationmethod from fl_productmaster where fmasterid=fl_data.fprodid))  as Valuation_Method from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) ),cte as (select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.qtyissue,l1.qtyissuevalue,l1.qtyrec,l1.qtyrecvalue as qtyrecvalue,l1.qtyissue+l1.qtyrec as balance,(case when (l1.qtyissue+l1.qtyrec)>0 then (l1.qtyrecvalue-l1.qtyissuevalue) else 0 end) as qtybalancevalue,case when l1.Valuation_Method=1 then (case when (l1.qtyissue+l1.qtyrec)>0 then (l1.qtyrecvalue-l1.qtyissuevalue)/(l1.qtyissue+l1.qtyrec) else 0 end) when l1.Valuation_Method=2 or  l1.Valuation_Method=3 or l1.Valuation_Method=4  then (case when l1.qtyrec>0 then l1.qtyrecvalue/l1.qtyrec when l1.qtyissue<0 then l1.qtyissuevalue/Abs(l1.qtyissue) else 0 end) else 0 end as Avg_rate,isnull(l1.row,0) as row,l1.fprodid,l1.fwarehouse,l1.ffinid,l1.Valuation_Method from leger l1 where l1.row in(select Min(case when l2.row>0 then 1 else 0 end) from leger l2 where row>=0 and l2.fprodid in(l1.fprodid) and l2.fwarehouse in(l1.fwarehouse)) union all select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.qtyissue,l1.qtyissuevalue,l1.qtyrec,l1.qtyrecvalue,(l1.qtyissue+l3.balance+l1.qtyrec) as balance,case when l1.Valuation_Method=1 then (case when (l3.qtybalancevalue>0) then (case when (l1.qtyissue+l3.balance+l1.qtyrec)>0 then (l1.qtyrecvalue+l3.qtybalancevalue-l1.qtyissuevalue) else 0 end) else (case when l1.qtyrec>0 and (l1.qtyissue+l3.balance+l1.qtyrec)>0 then (l1.qtyrecvalue/l1.qtyrec)*(l1.qtyissue+l3.balance+l1.qtyrec) else 0 end) end) when (l1.Valuation_Method=2 or l1.Valuation_Method=3 or l1.Valuation_Method=4)  then (case when (l1.qtyissue+l3.balance+l1.qtyrec)>0 then (l1.qtyrecvalue+l3.qtybalancevalue-l1.qtyissuevalue) else 0 end ) end as qtybalancevalue,case when l1.Valuation_Method=1 then (case when (l3.qtybalancevalue>0) then (case when (l1.qtyissue+l3.balance+l1.qtyrec)>0 and l1.qtyrec>0 then (l1.qtyrecvalue+l3.qtybalancevalue-l1.qtyissuevalue)/(l1.qtyissue+l3.balance+l1.qtyrec) else (case when l1.qtyissue<0 then Abs(l1.qtyissuevalue/l1.qtyissue) when l1.qtyrec>0 then l1.qtyrecvalue/l1.qtyrec else 0 end) end) else (case when l1.qtyrec>0 then l1.qtyrecvalue/l1.qtyrec else l1.qtyissuevalue/l1.qtyissue end) end) when (l1.Valuation_Method=2 or l1.Valuation_Method=3 or l1.Valuation_Method=4) then (case when (l1.qtyissue+l3.balance+l1.qtyrec)>=0 and l1.qtyissue<0 then l1.qtyissuevalue/l1.qtyissue when (l1.qtyissue<0 and (l1.qtyissue+l3.balance+l1.qtyrec)<0) then (l1.qtyissuevalue/l1.qtyissue) else (case when l3.Avg_rate<0 then l3.Avg_rate else (case when l1.qtyrec>0 then l1.qtyrecvalue/l1.qtyrec when l1.qtyissue<0 then l1.qtyissuevalue/l1.qtyissue else 0 end) end) end ) end as Avg_rate,isnull(l1.row,0),l1.fprodid,l1.fwarehouse,l1.ffinid,l1.Valuation_Method from leger l1 inner join cte l3 on l1.row=l3.row+1 where l1.fprodid=l3.fprodid and l1.fwarehouse=l3.fwarehouse),cte2 as(select ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by cte.fprodid) as cterow,  cte.fdate as fdate,cte.fvchindex as voucher,cte.fvoucherno as voucherno,cte.qtyissue as qtyissue,cte.qtyissuevalue as qtyissuevalue,cte.qtyrec as qtyreceived,cte.qtyrecvalue as qtyrecvalue,cte.balance as balance,cte.qtybalancevalue as balvalue,cte.fprodid as fprodid,cte.row,cte.fwarehouse as fwarehouse,cte.ffinid as ffinid,cte.Valuation_Method,cte.Avg_rate from cte)select ROW_NUMBER() over(order by cte2.fprodid,cte2.fwarehouse) as Sno,(Select fname from fl_productmaster where fmasterid in (cte2.fprodid)) as ProductName,(select fname from fl_unitsmaster where fmasterid in(select funit1 from fl_unitconversion where fproductid in(cte2.fprodid))) as Unit,cte2.balance as Stockinmanishee ,'' as physicalstock,'' as Difference,Abs(cte2.Avg_rate) as Avg_rate from cte2 where row in(Select MAX(row) from cte2 ct where ct.fprodid=cte2.fprodid and ct.fwarehouse=cte2.fwarehouse and ct.fdate<='" + fromdt + "') option (maxrecursion 0);";//recursion slow query


                //query = @"with leger as( select fdate,fvoucherno,fvchindex ,ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by fdate,fprodid asc,fvchindex asc,fwarehouse asc,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50)) as row,(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue,fprodid,fwarehouse,ffinid,(select fmasterid from fl_productvaluationmethod where fmasterid=(select fvaluationmethod from fl_productmaster where fmasterid=fl_data.fprodid))  as Valuation_Method,fl_data.fbid as fbid from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) ),cte as (SELECT SUM(l2.qtyrec+l2.qtyissue) AS balance,CASE WHEN SUM(l2.qtyissue + l2.qtyrec) <= 0 THEN 0 ELSE SUM(l2.qtyrecvalue - l2.qtyissuevalue) END AS balvalue,l1.fbid FROM leger l1 JOIN leger l2 ON l2.row <= l1.row AND l2.fwarehouse = l1.fwarehouse And l2.fprodid=l1.fprodid GROUP BY l1.fprodid,l1.fwarehouse,l1.fbid ),cte2 as (select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.row,l1.ffinid,l1.qtyrec,l1.qtyrecvalue,l1.qtyissue,l1.qtyissuevalue,c.balance,c.balvalue,l1.fbid,case when l1.Valuation_Method=1 then case when l1.qtyrec>0 and c.balance<=0 then l1.qtyrecvalue/l1.qtyrec when l1.qtyrec>0 and c.balance>0 then coalesce(c.balvalue/Nullif(c.balance,0),0) when l1.qtyissue<0 then coalesce(l1.qtyissuevalue/Nullif(l1.qtyissue,0),0) else 0 end else (case when l1.qtyissue<0 then l1.qtyissuevalue/l1.qtyissue else (select coalesce (sum(l3.qtyissuevalue/Nullif(l3.qtyissue,0)),0) from leger l3 where l3.row in(l1.row-1) and l3.fprodid in(l1.fprodid) and l3.fwarehouse in(l1.fwarehouse)) end) end as Avgrate,l1.fprodid,l1.fwarehouse from leger l1 inner join cte c on c.fbid=l1.fbid) select ROW_NUMBER() over(order by cte2.fprodid,cte2.fwarehouse) as Sno,(Select fname from fl_productmaster where fmasterid in (cte2.fprodid)) as ProductName,(select fname from fl_unitsmaster where fmasterid in(select funit1 from fl_unitconversion where fproductid in(cte2.fprodid))) as Unit,cte2.balance as Stockinmanishee ,'' as physicalstock,'' as Difference,Abs(cte2.Avgrate) as Avg_rate from cte2 where row in(Select MAX(ct.row) from cte2 ct where ct.fprodid=cte2.fprodid and ct.fwarehouse=cte2.fwarehouse and ct.fdate<='" + fromdt + "')";

                query = @"Declare @fl_tmptable2 table(id int primary key identity (1,1),fbid int,balance float,balvalue float,fprodid int,fwarehouse int,fvoucherno varchar(100),fvindex int,fdate date,ffinid int,row bigint,qtyrec float,qtyrecvalue float,qtyissue float,qtyissuevalue float,Valuation_Method int);  with leger as( select fdate,fvoucherno,fvchindex ,ROW_NUMBER() over(PARTITION by fprodid,fwarehouse order by fdate,fprodid asc,fvchindex asc,fwarehouse asc,LEFT(fl_data.fvoucherno ,CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(fl_data.fvoucherno, CASE PATINDEX('%[0-9]%',fl_data.fvoucherno) WHEN 0 THEN LEN(fl_data.fvoucherno) ELSE PATINDEX('%[0-9]%',fl_data.fvoucherno) END,LEN(fl_data.fvoucherno)),50)) as row,(case when fpostqty<0 then fpostqty else 0 end) as qtyissue,(case when fpostqty>0 then fpostqty else 0 end) as qtyrec,(case when (fpostqty<0) then fstockvalue else 0 end) as qtyissuevalue,(case when (fpostqty>0) then fstockvalue else 0 end) as qtyrecvalue,fprodid,fwarehouse,ffinid,(select fmasterid from fl_productvaluationmethod where fmasterid=(select fvaluationmethod from fl_productmaster where fmasterid=fl_data.fprodid))  as Valuation_Method,fl_data.fbid as fbid from fl_data where " + product + " " + warehouse + " and fsuspendflg in(0) and (ffirstrowflag in(1) or ffirstrowflag in (0)) and finvupdate in(1) ),cte as (SELECT SUM(l2.qtyrec+l2.qtyissue) AS balance,l1.fbid FROM leger l1 JOIN leger l2 ON l2.row <= l1.row AND l2.fwarehouse = l1.fwarehouse And l2.fprodid=l1.fprodid GROUP BY l1.fprodid,l1.fwarehouse,l1.fbid ),cte2 as (select l1.fdate,l1.fvoucherno,l1.fvchindex,l1.row,l1.ffinid,l1.qtyrec,l1.qtyrecvalue,l1.qtyissue,l1.qtyissuevalue,c.balance,0 as balvalue,l1.fbid,l1.fprodid,l1.fwarehouse,l1.Valuation_Method from leger l1 inner join cte c on c.fbid=l1.fbid)  insert into @fl_tmptable2(fbid,balance,balvalue,fprodid,fwarehouse,fvoucherno,fvindex,fdate,ffinid,row,qtyrec,qtyrecvalue,qtyissue,qtyissuevalue,Valuation_Method) select cte2.fbid,cte2.balance,0,cte2.fprodid,cte2.fwarehouse,cte2.fvoucherno,cte2.fvchindex,cte2.fdate,cte2.ffinid,cte2.row,cte2.qtyrec,cte2.qtyrecvalue,cte2.qtyissue,cte2.qtyissuevalue,cte2.Valuation_Method from cte2 order by fprodid asc,fwarehouse asc,row; Declare @rowsout int=0;Declare @idout int=1;Declare @row bigint=0;Declare @prodid int=0;Declare @warehouse int=0;Declare @balance float=0;Declare @balvalue float=0;select @rowsout=COUNT(*) from @fl_tmptable2; While @rowsout>=@idout begin set @prodid=(select fprodid from @fl_tmptable2 where id in(@idout));set @warehouse=(select fwarehouse from @fl_tmptable2 where id in(@idout));set @row=(select row from @fl_tmptable2 where id in(@idout));set @balance=(select balance from @fl_tmptable2 where id in(@idout));if(@balance>0)begin if(@row=1)begin set @balvalue=(select (qtyrecvalue-qtyissuevalue) from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end else begin set @balvalue=((select isnull(balvalue,0) from @fl_tmptable2 where row in(@row-1) and fprodid in(@prodid) and fwarehouse in(@warehouse)) + (select qtyrecvalue-qtyissuevalue from @fl_tmptable2 where row in(@row) and fprodid in(@prodid) and fwarehouse in(@warehouse)));update @fl_tmptable2 set balvalue=@balvalue where id=@idout;end end set @idout=@idout+1;end;  with cte2 as(select tmp.fdate as fdate,isnull((select fvouchername from fl_vouchertypes where fvouchertype=tmp.fvindex),'') as voucher,tmp.fvoucherno as voucherno,tmp.qtyrec as qtyrec,tmp.qtyrecvalue as qtyrecvalue,tmp.qtyissue as qtyissue,tmp.qtyissuevalue as qtyissuevalue,tmp.balance as balance ,tmp.balvalue as balvalue,tmp.fprodid,(select fname from fl_warehouse where fmasterid=tmp.fwarehouse) as warehouse,tmp.fwarehouse,tmp.row,tmp.ffinid,case when (tmp.Valuation_Method=1) then case when  tmp.qtyrec>0 and tmp.balance<=0 then tmp.qtyrecvalue/tmp.qtyrec when tmp.qtyrec>0 and tmp.balance>0 then coalesce(tmp.balvalue/Nullif(tmp.balance,0),0) when tmp.qtyissue<0 then coalesce(tmp.qtyissuevalue/Nullif(tmp.qtyissue,0),0) else 0 end when  (tmp.Valuation_Method=2 OR tmp.Valuation_Method=3 OR  tmp.Valuation_Method=4) then (case when qtyissue<0 then qtyissuevalue/qtyissue else (select coalesce(SUM(qtyissuevalue/Nullif(qtyissue,0)),0) from @fl_tmptable2 tmp2 where tmp2.fprodid IN(tmp.fprodid) and tmp2.fwarehouse IN(tmp.fwarehouse) and tmp2.row IN(tmp.row-1)) end) end as Avg_rate,tmp.fvindex as fvhrindex,tmp.fbid from @fl_tmptable2 tmp ) select ROW_NUMBER() over(order by cte2.fprodid,cte2.fwarehouse) as Sno,(Select fname from fl_productmaster where fmasterid in (cte2.fprodid)) as ProductName,(select fname from fl_unitsmaster where fmasterid in(select funit1 from fl_unitconversion where fproductid in(cte2.fprodid))) as Unit,cte2.balance as Stockinmanishee ,'' as physicalstock,'' as Difference,Abs(cte2.Avg_rate) as Avg_rate from cte2 where row in(Select MAX(ct.row) from cte2 ct where ct.fprodid=cte2.fprodid and ct.fwarehouse=cte2.fwarehouse and ct.fdate<='" + fromdt + "')";


                dtstock = icomon.LoadStockLedger(query);

                if (dtstock.Rows.Count > 0)
                {

                    dgv_repsetting.DataSource = dtstock;

                    dgv_repsetting.ReadOnly = false;

                    foreach (DataGridViewColumn col in dgv_repsetting.Columns)
                    {
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;

                        if (wflg == 0)
                        {
                            if (col.Name == "Warehousename")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].Visible = false;
                            }
                        }

                        if (col.Name != "physicalstock")
                        {
                            col.ReadOnly = true;

                            string stringAfter = dtstock.Columns["" + col.Name + ""].DataType.ToString().Substring(dtstock.Columns["" + col.Name + ""].DataType.ToString().IndexOf(".") + 1);

                            if (stringAfter == "Double")
                            {
                                FndDouble.Add(col.Name);
                            }
                            

                            if (col.Name == "ProductName")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].HeaderText = "Product Name";

                                dgv_repsetting.Columns["" + col.Name + ""].Width = 200;
                            }
                            else if (col.Name == "Stockinmanishee")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].HeaderText = "Stock In Manishee";

                                dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Format = "N2";

                                dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            else if (col.Name == "Warehousename")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].HeaderText = "Warehouse Name";

                            }
                            else if (col.Name == "Avg_rate")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].HeaderText = "Avg Rate";

                                dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Format = "N2";

                                dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            else if (col.Name == "Difference")
                            {
                                dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                            }
                        }
                        else
                        {
                            dgv_repsetting.Columns["" + col.Name + ""].HeaderText = "Physical Stock";

                            dgv_repsetting.Columns["" + col.Name + ""].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }


                    /*for (int i = 0; i < dgv_repsetting.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgv_repsetting.Columns.Count; j++)
                        {
                            String colname = dgv_repsetting.Columns[j].Name;

                            if (FndDouble.Contains(colname) == true)
                            {
                                String data = "";
                                try
                                {
                                    data = dgv_repsetting.Rows[i].Cells[j].Value.ToString();
                                }
                                catch
                                {

                                }
                                data = icomon.LoadDecimalDGVForStockReport(data, decimalzero);

                                dgv_repsetting.Rows[i].Cells[j].Value = data;
                            }
                           
                        }

                        
                    }*/

                    product_Name = cmb_fprodid1.Text;
                    warehouse_Name = cmb_fwarehouse1.Text;
                    lbl_product_select.Text = "Selected Product Is:" + Environment.NewLine + cmb_fprodid1.Text;

                    if (warehouse_Name != "")
                    {
                        lbl_warehouse_select.Text = "Selected Warehouse Is:" + Environment.NewLine + warehouse_Name;
                    }


                    btn_import.Enabled = true;

                    btn_save.Enabled = true;

                    btn_print.Enabled = true;
                }
                else
                {
                    try
                    {
                        dgv_repsetting.DataSource = null;
                    }
                    catch
                    {

                    }

                    lbl_product_select.Text = "";

                    lbl_warehouse_select.Text = "";

                    btn_import.Enabled = false;

                    btn_save.Enabled = false;

                    btn_print.Enabled = false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void dgv_repsetting_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;

            try
            {
                index = dgv_repsetting.CurrentRow.Index;
            }
            catch
            {
                index = 0;
            }
            Double Stockinmanishee = 0;
            try
            {
                Stockinmanishee = Convert.ToDouble(dgv_repsetting.Rows[index].Cells["Stockinmanishee"].Value.ToString());
            }
            catch
            {
                Stockinmanishee = 0;
            }

            String phystock = "";
            try
            {
                phystock = dgv_repsetting.Rows[index].Cells["physicalstock"].Value.ToString();
            }
            catch
            {
                phystock = "";
            }

            Double physicalstock = 0;
            try
            {
                physicalstock = Convert.ToDouble(dgv_repsetting.Rows[index].Cells["physicalstock"].Value.ToString());
            }
            catch
            {
                physicalstock = 0;
            }

            if (physicalstock == 0)
            {
                phystock = "";

                dgv_repsetting.Rows[index].Cells["physicalstock"].Value = "";
            }
            else
            {
                dgv_repsetting.Rows[index].Cells["physicalstock"].Value = icomon.LoadDecimalDGVForStockReport(physicalstock.ToString(), decimalzero);
            }
            if (phystock != "")
            {
                Double diff = physicalstock - Stockinmanishee;

                dgv_repsetting.Rows[index].Cells["Difference"].Value = icomon.LoadDecimalDGVForStockReport(diff.ToString(), decimalzero);
            }
            else
            {
                dgv_repsetting.Rows[index].Cells["Difference"].Value = "";
            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            
            String date = "";
            try
            {
                date = dt_frmdt.Value.ToString("yyyy-MM-dd");
            }
            catch
            {

                MessageBox.Show("Date Error", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            String yearid = "";
            try
            {

                yearid = frm_main.instance.lbl_finid.Text;

            }
            catch
            {
                yearid = "";
            }

            int finyid = 0;
            try
            {
                finyid = int.Parse(yearid);
            }
            catch
            {

            }

            string msg = "";
            DateTime dt = DateTime.Parse(date);
            msg = icomon.finyear(dt, yearid);
            if (msg != "")
            {

                MessageBox.Show("Date Cannot Be Greater Or Lesser From Financial Year Date", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }


            try
            {
                
                    for (int i = 0; i < dgv_repsetting.Rows.Count; i++)
                    {
                        String prodname = "";
                        int prodidint = 0;
                        String Unit = "";
                        int Unitint = 0;
                        String Whousename = "";
                        String Stkinmanishee = "";
                        String phystock = "";
                        String Diff = "";
                        String Avgrate = "";

                        try
                        {
                            prodname = dgv_repsetting.Rows[i].Cells["ProductName"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            Unit = dgv_repsetting.Rows[i].Cells["Unit"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Whousename = dgv_repsetting.Rows[i].Cells["Warehousename"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Stkinmanishee = dgv_repsetting.Rows[i].Cells["Stockinmanishee"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            phystock = dgv_repsetting.Rows[i].Cells["physicalstock"].Value.ToString();
                        }
                        catch
                        {
                            continue;
                        }

                        try
                        {
                            Diff = dgv_repsetting.Rows[i].Cells["Difference"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Avgrate = dgv_repsetting.Rows[i].Cells["Avg_rate"].Value.ToString();
                        }
                        catch
                        {

                        }
                        
                        

                        //Validation

                        if (prodname == "")
                        {
                            MessageBox.Show("Product Cannot Be Empty", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        try
                        {
                            prodidint = icomon.GetMasterIdUsingName(prodname, "fl_productmaster");
                        }
                        catch { prodidint = 0; }
                        if (prodidint == 0)
                        {
                            MessageBox.Show("Product Not Found", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (Unit == "")
                        {
                            MessageBox.Show("Unit Cannot be Empty", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        try
                        {
                            Unitint = icomon.GetMasterIdUsingName(Unit, "fl_unitsmaster");
                        }
                        catch { Unitint = 0; }
                        if (Unitint == 0)
                        {
                            MessageBox.Show("Unit Not Found", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }



                        //voucher validation
                        int userid = 0;
                        try
                        {
                            userid = int.Parse(frm_main.instance.usrid);
                        }
                        catch
                        {
                            userid = 0;
                        }

                        String vno = "";

                        Double physstock = 0;
                        try
                        {
                            physstock = Double.Parse(phystock);
                        }
                        catch
                        {
                            physstock = 0;
                        }

                        if (physstock == 0)
                        {

                            MessageBox.Show("Please Enter physical stock", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        Double Difff = 0;
                        try
                        {
                            Difff = Double.Parse(Diff);
                        }
                        catch
                        {
                            Difff = 0;
                        }
                        int vouchertype = 0;
                        if (Difff > 0)
                        {
                            vouchertype = 301;

                        }
                        else if (Difff < 0)
                        {
                            vouchertype = 1001;

                        }

                        int costcenterwiseflg = icomon.GetCostCenterVnoDetails(vouchertype, finyid);

                        int costids = 0;

                        int ccid = 0;

                        String accset = icomon.GetTransactionISettings(vouchertype);

                        String costcenterdef = icomon.Settingvalue(accset, "fcostcenterdef=");

                        String costcenterview = icomon.Settingvalue(accset, "fcostcenterview=");

                        int costcenterflag = 0;

                        if (costcenterview == "3")
                        {
                            if (costcenterdef == "0")
                            {
                                costcenterflag = 1;
                            }
                            else
                            {
                                costcenterflag = 1;
                            }
                        }
                        else if (costcenterview == "2")
                        {
                            costcenterflag = 2;
                        }

                        int adminflag = 0;
                        if (userid == 1)
                        {
                            adminflag = 1;
                        }
                        else
                        {
                            adminflag = 0;
                        }

                        int grpchk = 0;

                        if (costcenterflag == 0 || costcenterflag == 2)
                        {
                            if (costcenterwiseflg > 0)
                            {


                                try
                                {
                                    ccid = int.Parse(frm_main.instance.lbl_cost_center.Text);
                                }
                                catch
                                {
                                    ccid = 0;
                                }



                                String vnumber = icomon.LoadVnoCostCenterWise(0, costids, vouchertype, finyid, "");//load vno
                                vno = vnumber;




                                if (adminflag == 0)
                                {
                                    grpchk = icomon.LoadChainGroupCount(ccid.ToString(), "flview_costcentermaster");
                                }
                                else
                                {

                                    grpchk = 2;

                                }

                            }
                            else
                            {


                                String vnumber = icomon.NextGetVno(0, vouchertype, finyid, "");
                                vno = vnumber;



                                grpchk = 2;

                            }
                        }
                        else
                        {

                            String vnumber = icomon.NextGetVno(0, vouchertype, finyid, "");
                            vno = vnumber;



                            grpchk = 2;

                        }



                        if (vno == "")
                        {
                            MessageBox.Show("Voucher No Is Empty,Please Fill Voucher No in Financial Year", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                        //voucher validation


                        //Validation
                    }


                    int saveflg = 0;
                    for (int i = 0; i < dgv_repsetting.Rows.Count; i++)
                    {
                        String prodname = "";
                        int prodidint = 0;
                        String Unit = "";
                        int Unitint = 0;
                        String Whousename = "";
                        String Stkinmanishee = "";
                        String phystock = "";
                        String Diff = "";
                        String Avgrate = "";

                        try
                        {
                            prodname = dgv_repsetting.Rows[i].Cells["ProductName"].Value.ToString();
                            
                        }
                        catch
                        {

                        }

                        try
                        {
                            Unit = dgv_repsetting.Rows[i].Cells["Unit"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Whousename = dgv_repsetting.Rows[i].Cells["Warehousename"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Stkinmanishee = dgv_repsetting.Rows[i].Cells["Stockinmanishee"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            phystock = dgv_repsetting.Rows[i].Cells["physicalstock"].Value.ToString();
                        }
                        catch
                        {
                            continue;
                        }

                        try
                        {
                            Diff = dgv_repsetting.Rows[i].Cells["Difference"].Value.ToString();
                        }
                        catch
                        {

                        }

                        try
                        {
                            Avgrate = dgv_repsetting.Rows[i].Cells["Avg_rate"].Value.ToString();
                        }
                        catch
                        {

                        }
                        
                       

                        //Insert Work

                        try
                        {
                            prodidint = icomon.GetMasterIdUsingName(prodname, "fl_productmaster");
                        }
                        catch { prodidint = 0; }

                        try
                        {
                            Unitint = icomon.GetMasterIdUsingName(Unit, "fl_unitsmaster");
                        }
                        catch { Unitint = 0; }

                        Double stockinmanishee = 0;
                        try
                        {
                            stockinmanishee = Double.Parse(Stkinmanishee);
                        }
                        catch
                        {
                            stockinmanishee = 0;
                        }

                        Double physstock = 0;
                        try
                        {
                            physstock = Double.Parse(phystock);
                        }
                        catch
                        {
                            physstock = 0;
                        }

                        Double Difff = 0;
                        try
                        {
                            Difff = Double.Parse(Diff);
                        }
                        catch
                        {
                            Difff = 0;
                        }
                        String extratables = "";
                        String customtable = "";
                        String sign = "";
                        int vouchertype = 0;
                        if (Difff > 0)
                        {
                            vouchertype = 301;

                            sign = "+";

                            
                        }
                        else if (Difff < 0)
                        {
                            vouchertype = 1001;

                            Difff = Math.Abs(Difff);

                            sign = "-";
                        }

                        customtable = "fl_customheader" + vouchertype + "";
                        extratables = "fl_extrabody" + vouchertype + "";

                        Double Avgratee = 0;
                        try
                        {
                            Avgratee = Double.Parse(Avgrate);
                        }
                        catch
                        {
                            Avgratee = 0;
                        }

                        Double gross = Avgratee * Difff;

                        int userid = 0;
                        try
                        {
                            userid = int.Parse(frm_main.instance.usrid);
                        }
                        catch
                        {
                            userid = 0;
                        }

                        int roleid = 0;
                        try
                        {
                            roleid = int.Parse(frm_main.instance.rolid);
                        }
                        catch
                        {
                            roleid = 0;
                        }

                        String version = "Manishee 1.1";

                        int Nofitems = 0;

                        int fcurrency = 0;
                        
                        int authorflag1 = 0;

                        int authorflag2 = 0;

                        int authorflag3 = 0;

                        int appr0 = 0;

                        int appr1 = 0;

                        int appr2 = 0;

                        int appr3 = 0;

                        int appr4 = 0;

                        int appr5 = 0;

                        int fscreeno = 0;
                        
                        int isprint = 0;
                        
                        int printlayoutno = 0;
                        
                        String computername = "";
                        try
                        {
                            computername = System.Windows.Forms.SystemInformation.ComputerName.ToString();
                        }
                        catch
                        {
                            computername = "";
                        }

                        String customerorderno = "Stock Reconciliation";

                        String customerorderdate = date;

                        String vno = "";


                        int costcenterwiseflg = icomon.GetCostCenterVnoDetails(vouchertype, finyid);

                        int costids = 0;

                        int ccid = 0;

                        String accset = icomon.GetTransactionISettings(vouchertype);

                        String costcenterdef = icomon.Settingvalue(accset, "fcostcenterdef=");

                        String costcenterview = icomon.Settingvalue(accset, "fcostcenterview=");

                        int costcenterflag = 0;

                        if (costcenterview == "3")
                        {
                            if (costcenterdef == "0")
                            {
                               

                                costcenterflag = 1;
                            }
                            else
                            {
                                
                                costcenterflag = 1;
                            }
                        }
                        else if (costcenterview == "2")
                        {
                            costcenterflag = 2;
                        }

                        int adminflag = 0;
                        if (userid == 1)
                        {
                            adminflag = 1;
                        }
                        else
                        {
                            adminflag = 0;
                        }

                        int grpchk = 0;

                        if (costcenterflag == 0 || costcenterflag == 2)
                        {
                            if (costcenterwiseflg > 0)
                            {

                                
                                try
                                {
                                    ccid = int.Parse(frm_main.instance.lbl_cost_center.Text);
                                }
                                catch
                                {
                                    ccid = 0;
                                }

                                

                                String vnumber = icomon.LoadVnoCostCenterWise(0, costids, vouchertype, finyid, "");//load vno
                                vno = vnumber;

                                

                                
                                if (adminflag == 0)
                                {
                                    grpchk = icomon.LoadChainGroupCount(ccid.ToString(), "flview_costcentermaster");
                                }
                                else
                                {
                                    
                                    grpchk = 2;
                                    
                                }
                               
                            }
                            else
                            {
                                

                                String vnumber = icomon.NextGetVno(0, vouchertype, finyid, "");
                                vno = vnumber;

                               
                                
                                grpchk = 2;
                                
                            }
                        }
                        else
                        {
                           
                            String vnumber = icomon.NextGetVno(0, vouchertype, finyid, "");
                            vno = vnumber;

                            
                           
                            grpchk = 2;
                            
                        }


                        
                        if (vno == "")
                        {
                            MessageBox.Show("Save Failed", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        int savechk = icomon.insertheader(version, Nofitems, fcurrency, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertype, vno, appr0, appr1, appr2, appr3, appr4, appr5, 0, 0, 0, fscreeno, isprint, printlayoutno, computername, finyid, customerorderno, customerorderdate);

                        String customcolname = "fcustom1,fcustom2,fcustom3,fcustom4,fcustom5,fcustom6,fcustom7,fcustom8,fcustom9,fcustom10,fcustom11,fcustom12,fcustom13,fcustom14,fcustom15,fcustom16,fcustom17,fcustom18,fcustom19,fcustom20,fcustom21,fcustom22,fcustom23,fcustom24,fcustom25,fcustom26,fcustom27,fcustom28,fcustom29,fcustom30";
                        String customcolvalue = @"'','','','','','','','','','','','','','','','','','','','','','','','','','','','','',''";
                        String upcuscolnwval = "fcustom1='',fcustom2='',fcustom3='',fcustom4='',fcustom5='',fcustom6='',fcustom7='',fcustom8='',fcustom9='',fcustom10='',fcustom11='',fcustom12='',fcustom13='',fcustom14='',fcustom15='',fcustom16='',fcustom17='',fcustom18='',fcustom19='',fcustom20='',fcustom21='',fcustom22='',fcustom23='',fcustom24='',fcustom25='',fcustom26='',fcustom27='',fcustom28='',fcustom29='',fcustom30=''";

                        String insertper = "fscreenper0,fscreenvalue0,fscreenAccpost0,fscreenper1,fscreenvalue1,fscreenAccpost1,fscreenper2,fscreenvalue2,fscreenAccpost2,fscreenper3,fscreenvalue3,fscreenAccpost3,fscreenper4,fscreenvalue4,fscreenAccpost4,fscreenper5,fscreenvalue5,fscreenAccpost5,fscreenper6,fscreenvalue6,fscreenAccpost6,fscreenper7,fscreenvalue7,fscreenAccpost7,fscreenper8,fscreenvalue8,fscreenAccpost8,fscreenper9,fscreenvalue9,fscreenAccpost9,fscreenper10,fscreenvalue10,fscreenAccpost10,fscreenper11,fscreenvalue11,fscreenAccpost11,fscreenper12,fscreenvalue12,fscreenAccpost12,fscreenper13,fscreenvalue13,fscreenAccpost13,fscreenper14,fscreenvalue14,fscreenAccpost14,fscreenper15,fscreenvalue15,fscreenAccpost15,fscreenper16,fscreenvalue16,fscreenAccpost16";
                        String insertvalue = "0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0," + gross + "," + gross + ",0";
                        String upfootperval = "fscreenper0=0,fscreenvalue0=0,fscreenAccpost0=0,fscreenper1=0,fscreenvalue1=0,fscreenAccpost1=0,fscreenper2=0,fscreenvalue2=0,fscreenAccpost2=0,fscreenper3=0,fscreenvalue3=0,fscreenAccpost3=0,fscreenper4=0,fscreenvalue4=0,fscreenAccpost4=0,fscreenper5=0,fscreenvalue5=0,fscreenAccpost5=0,fscreenper6=0,fscreenvalue6=0,fscreenAccpost6=0,fscreenper7=0,fscreenvalue7=0,fscreenAccpost7=0,fscreenper8=0,fscreenvalue8=0,fscreenAccpost8=0,fscreenper9=0,fscreenvalue9=0,fscreenAccpost9=0,fscreenper10=0,fscreenvalue10=0,fscreenAccpost10=0,fscreenper11=0,fscreenvalue11=0,fscreenAccpost11=0,fscreenper12=0,fscreenvalue12=0,fscreenAccpost12=0,fscreenper13=0,fscreenvalue13=0,fscreenAccpost13=0,fscreenper14=0,fscreenvalue14=0,fscreenAccpost14=0,fscreenper15=0,fscreenvalue15=0,fscreenAccpost15=0,fscreenper16=" + gross + ",fscreenvalue16=" + gross + ",fscreenAccpost16=0";


                        String accpostcolname = "fval0accts,fval1accts,fval2accts,fval3accts,fval4accts,fval5accts,fval6accts,fval7accts,fval8accts,fval9accts,fval10accts,fval11accts,fval12accts,fval13accts,fval14accts,fval15accts,fval16accts,fval17accts,fval18accts,fval19accts,fval20accts,fval21accts,fval22accts,fval23accts,fval24accts,fval25accts,fval26accts,fval27accts,fval28accts,fval29accts,fval30accts,fval31accts,fval32accts,fval33accts,fval34accts,fval35accts,fval36accts,fval37accts,fval38accts,fval39accts,fval40accts,fval41accts,fval42accts,fval43accts,fval44accts,fval45accts,fval46accts,fval47accts,fval48accts,fval49accts,fval50accts,fval51accts,fval52accts,fval53accts,fval54accts";
                        String accpostvalue = "0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0";
                        String accpostupdate = "fval0accts=0,fval1accts=0,fval2accts=0,fval3accts=0,fval4accts=0,fval5accts=0,fval6accts=0,fval7accts=0,fval8accts=0,fval9accts=0,fval10accts=0,fval11accts=0,fval12accts=0,fval13accts=0,fval14accts=0,fval15accts=0,fval16accts=0,fval17accts=0,fval18accts=0,fval19accts=0,fval20accts=0,fval21accts=0,fval22accts=0,fval23accts=0,fval24accts=0,fval25accts=0,fval26accts=0,fval27accts=0,fval28accts=0,fval29accts=0,fval30accts=0,fval31accts=0,fval32accts=0,fval33accts=0,fval34accts=0,fval35accts=0,fval36accts=0,fval37accts=0,fval38accts=0,fval39accts=0,fval40accts=0,fval41accts=0,fval42accts=0,fval43accts=0,fval44accts=0,fval45accts=0,fval46accts=0,fval47accts=0,fval48accts=0,fval49accts=0,fval50accts=0,fval51accts=0,fval52accts=0,fval53accts=0,fval54accts=0";


                        byte[] fimag1 = icomon.ImageToStream(pic_logo);


                        if (savechk > 0)
                        {


                            bool chkheaderpost = icomon.InsertAccountPost(savechk, "fl_headerpost", accpostcolname, accpostvalue, accpostupdate);

                            bool chkcustominsert = icomon.insertcustomheader(savechk, customtable, customcolname, customcolvalue, upcuscolnwval);

                            int chkattachinsert = icomon.insertattachheader(savechk, fimag1, fimag1, fimag1, fimag1, fimag1);


                            bool chkscreenfoot = icomon.InsertScreenFooter(savechk, "fl_screenfooter", insertper, insertvalue, upfootperval);

                            int seqid = 0;
                            int compid = 0;

                            String duedate = date;
                            int customer = 0;
                            int account = 0;
                            Double debitamount = 0;
                            Double creditamount = 0;


                            int costcenter = ccid;
                            int warehouse = 0;

                            try
                            {
                                warehouse = int.Parse(cmb_fwarehouse1.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouse = 0;
                            }

                            int shiptoid = 0;
                            int acctype = 0;
                            int taxpayer = 0;
                            int businesstype = 0;
                            int state = 0;

                            Double limit = 0;
                            int creddays = 0;


                            int producttype = 0;
                            int productcategory = 0;
                            int valuationmethd = 0;
                            int pricebooid = 0;

                            int paymtterms = 0;
                            int counter = 0;
                            int brand = 0;
                            int agent = 0;
                            int productloc = 0;
                            int salesman = 0;
                            int medicalcategory = 0;
                            int schedule = 0;
                            int pharmacology = 0;
                            int formulation = 0;
                            int manufacturer = 0;
                            int tag0 = 0;
                            int tag1 = 0;
                            int tag2 = 0;
                            int tag3 = 0;
                            int tag4 = 0;
                            int tag5 = 0;
                            int tag6 = 0;
                            int tag7 = 0;
                            int tag8 = 0;
                            int tag9 = 0;
                            int tag10 = 0;
                            int link = 0;
                            int link1 = 0;
                            int link2 = 0;
                            int link3 = 0;
                            int link4 = 0;
                            int link5 = 0;
                            int link6 = 0;
                            int link7 = 0;
                            int link8 = 0;
                            int link9 = 0;
                            int billoff = 0;
                            int finanupdate = 0;
                            int finanvupdate = 1;
                            int suspendflag = 0;
                            int schemeid = 0;
                            int serialnoid = 0;
                            int reservid = 0;
                            int reservflag = 0;

                            Double exchanggerate = 1;

                            int makereceipt = 1;
                            int addition1 = 0;
                            int addition2 = 0;
                            int addition3 = 0;
                            int addition4 = 0;
                            int addition5 = 0;
                            int addition6 = 0;
                            int addition7 = 0;
                            int addition8 = 0;
                            int addition9 = 0;
                            int addition10 = 0;
                            int addition11 = 0;
                            int addition12 = 0;
                            int addition13 = 0;
                            int addition14 = 0;
                            int addition15 = 0;
                            

                            int firstrowflags = 0;

                            

                            int isinclusivetax = 0;

                            int customid = 0;
                            int screenid = 0;
                            int custombid = 0;
                            int batchid = 0;

                            
                            int bid = 0;
                            int maxbid = 0;
                            int rid = 0;
                            int tax = 0;

                            Double ffrate = Avgratee;
                            Double ffgross = gross;
                            Double stockvalue = gross;
                            Double avgrate = Avgratee;
                            int baseunit = Unitint;

                            Double conv = 1;

                            Double qty = Difff;
                            Double qty2 = 0;
                            Double postqty = 0;
                            Double freeqty = 0;
                            Double mrp = 0;
                            if (sign == "-")
                            {
                                qty2 = ((-1) * (qty));
                            }
                            else if (sign == "+")
                            {
                                qty2 = ((1) * (qty));
                            }

                            postqty = conv * qty2;

                            

                            int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, prodidint, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, Unitint, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, stockvalue, avgrate, bid, maxbid, rid);

                            if (savedata > 0)
                            {

                                icomon.InsertUpdateStock(prodidint, date, warehouse);

                                String perscreendata = "fdisper,fdisval,fdisvalueper,fdisvalueval,fpackingper,fpackingval,ffreightper,ffrieightval,fbeforetaxper0,fbeforetaxval0,fbeforetaxper1,fbeforetaxval1,fbeforetaxper2,fbeforetaxval2,fbeforetaxper3,fbeforetaxval3,fbeforetaxper4,fbeforetaxval4,fbeforetaxper5,fbeforetaxval5,fbeforetaxper6,fbeforetaxval6,fbeforetaxper7,fbeforetaxval7,fbeforetaxper8,fbeforetaxval8,fbeforetaxper9,fbeforetaxval9,fbeforetaxper10,fbeforetaxval10,fbeforetaxper11,fbeforetaxval11,fbeforetaxper12,fbeforetaxval12,fbeforetaxper13,fbeforetaxval13,fbeforetaxper14,fbeforetaxval14,fbeforetaxper15,fbeforetaxval15,fbeforetaxper16,fbeforetaxval16,fbeforetaxper17,fbeforetaxval17,fbeforetaxper18,fbeforetaxval18,fbeforetaxper19,fbeforetaxval19,fbeforetaxper20,fbeforetaxval20,ftaxableper,ftaxableval,fcgstper,fcgstval,fsgstper,fsgstval,figstper,figstval,fcessper,fcessval,ftaxper1,ftaxval1,ftaxper2,ftaxval2,ftaxper3,ftaxval3,ftaxper4,ftaxval4,ftaxper5,ftaxval5,ftaxper6,ftaxval6,ftaxper7,ftaxval7,ftaxper8,ftaxval8,ftaxper9,ftaxval9,ftaxper10,ftaxval10,faftertaxper1,faftertaxval1,faftertaxper2,faftertaxval2,faftertaxper3,faftertaxval3,faftertaxper4,faftertaxval4,faftertaxper5,faftertaxval5,faftertaxper6,faftertaxval6,faftertaxper7,faftertaxval7,faftertaxper8,faftertaxval8,faftertaxper9,faftertaxval9,faftertaxper10,faftertaxval10,faftertaxper11,faftertaxval11,faftertaxper12,faftertaxval12,faftertaxper13,faftertaxval13,faftertaxper14,faftertaxval14,faftertaxper15,faftertaxval15,fnettotalper,fnettotalval";
                                String valscreendata = @"'','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','',''," + ffgross + ",'','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','','',''";
                                bool iscreendata = icomon.InsertScreenData(savedata, "fl_screendata", "fscreenid", perscreendata, valscreendata);//insert screendata
                                if (iscreendata == false)
                                {
                                    
                                }

                                String extracolname = "fextra1,fextra2,fextra3,fextra4,fextra5,fextra6,fextra7,fextra8,fextra9,fextra10,fextra11,fextra12,fextra13,fextra14,fextra15";
                                String extracolvalue = @"'','','','','','','','','','','','','','',''";
                                bool iextra = icomon.insertextra(savedata, extratables, extracolname, extracolvalue);
                                if (iextra == false)
                                {
                                    
                                }

                                 saveflg = 1;
                            }
                        }

                        //Insert Work


                        if (i == dgv_repsetting.Rows.Count-1)
                        {
                            if (saveflg == 1)
                            {
                                
                                mfrm.StartPosition = FormStartPosition.CenterScreen;
                                mfrm.ShowDialog();

                                btn_submit.PerformClick();

                                return;
                            }
                        }
                        
                    }
                
                
            }
            catch
            {

            }
        }

        private void dgv_repsetting_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btn_print_Click(object sender, EventArgs e)
        {
           int  flag = 0;

            try
            {


                if (dt_frmdt != null)
                {
                    DateTime dtime = new DateTime();
                   

                    dtime = dt_frmdt.Value.Date;
                    
                    string date1 = dtime.ToString("yyyy-MM-dd");

                    String day = "";
                    String month = "";
                    String year = "";

                    year = date1.Substring(0, 4);
                    month = date1.Substring(5, 2);
                    day = date1.Substring(8, 2);

                    date1 = "" + day + "/" + month + "/" + year + "";




                    SaveFileDialog sfd = new SaveFileDialog();

                    sfd.InitialDirectory = @"C:\";

                    sfd.Filter = "Excel (.xlsx)|  *.xlsx";

                    

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        if (flag == 0)
                        {
                            try
                            {

                                Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();

                                Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);

                                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                                worksheet = workbook.Sheets["Sheet1"];
                                worksheet = workbook.ActiveSheet;
                                worksheet.Name = "Stock Reconciliation";

                                


                                int count1 = 0 + 1;


                                for (int i = 1; i < dgv_repsetting.Columns.Count + 1; i++)
                                {


                                    string headertext = dgv_repsetting.Columns[i - 1].HeaderText;

                                    worksheet.Cells[count1, i] = headertext;
                                    worksheet.Cells[count1, i].HorizontalAlignment = -4108;
                                    worksheet.Cells[count1, i].Font.NAME = "Calibri";
                                    worksheet.Cells[count1, i].Font.Bold = true;
                                    worksheet.Cells[count1, i].Font.Size = 12;

                                }

                                count1 = count1 + 1;

                                for (int i = 0; i < dgv_repsetting.Rows.Count; i++)
                                {

                                    for (int j = 0; j < dgv_repsetting.Columns.Count; j++)
                                    {
                                        

                                        string headertext = dgv_repsetting.Columns[j].HeaderText;
                                        String value = "";
                                        try
                                        {
                                            value = dgv_repsetting.Rows[i].Cells[j].Value.ToString();
                                        }
                                        catch
                                        {
                                            value = "";
                                        }
                                        worksheet.Cells[i + count1, j + 1] = value;

                                            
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

                        mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu1.ShowDialog();


                    }

                }

            }
            catch
            {

            }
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

        private void btn_import_Click(object sender, EventArgs e)
        {
            string fileExt = string.Empty;


            OpenFileDialog file = new OpenFileDialog(); //open dialog to choose file  
            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK) //if there is a file choosen by the user  
            {
                filePath = file.FileName; //get the path of the file  
                fileExt = Path.GetExtension(filePath); //get the file extension  



                if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
                {
                   
                    LoadData();

                }

                else
                    MessageBox.Show("Invalid Excel File", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }


        private void LoadData()
        {

            Stkrecon.Clear();

            int rCnt;
            int cCnt;
            int rw = 0;
            int cl = 0;

            try
            {

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(filePath, 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

                range = xlWorkSheet.UsedRange;
                rw = range.Rows.Count;
                cl = range.Columns.Count;

                if ((rw == 1) || (rw == 0))
                {
                    MessageBox.Show("No Data Found", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                int prodflag = 0;
                int phystockflag = 0;

                int colprod = 0;
                int colstock = 0;

                for (rCnt = 2; rCnt <= rw; rCnt++)
                {
                    prodflag = 0;
                    phystockflag = 0;

                    for (cCnt = 1; cCnt <= cl; cCnt++)
                    {


                        String columnname = "";
                        try
                        {
                            
                            columnname = (string)(range.Cells[1, cCnt] as Excel.Range).Value2.ToString();

                        }
                        catch { columnname = ""; }


                        if (columnname == "Product Name")
                        {
                            prodflag = 1;

                            colprod = cCnt;
                        }
                        else if (columnname == "Physical Stock")
                        {
                            phystockflag = 1;

                            colstock = cCnt;
                        }

                        if (prodflag == 1 && phystockflag == 1)
                        {
                            String product = "";
                            try
                            {

                                
                                product = (string)(range.Cells[rCnt, colprod] as Excel.Range).Value2.ToString();

                            }
                            catch { }

                            String physicalstock = "";
                            try
                            {


                                physicalstock = (string)(range.Cells[rCnt, colstock] as Excel.Range).Value2.ToString();

                            }
                            catch { }


                            if (product == "")
                            {
                                MessageBox.Show("Product not found", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return;
                            }
                            else
                            {
                                StockReconciliation stklg = Stkrecon.FirstOrDefault(s => s.Product == product);
                                if (stklg == null)
                                {
                                    Stkrecon.Add(new StockReconciliation { Product = product, PhysicalStock = physicalstock });
                                }
                                else
                                {
                                    MessageBox.Show("" + product + " is repeating", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }
                            }

                            prodflag = 0;
                            phystockflag = 0;


                        }
                        
                    }

                }


                for (int i = 0; i < dgv_repsetting.Rows.Count; i++)
                {
                    String prod = dgv_repsetting.Rows[i].Cells["ProductName"].Value.ToString();

                    StockReconciliation stklg = Stkrecon.FirstOrDefault(s => s.Product == prod);
                    if (stklg != null)
                    {

                        dgv_repsetting.Rows[i].Cells["physicalstock"].Value = stklg.PhysicalStock;

                        Double Stockinmanishee = 0;
                        try
                        {
                            Stockinmanishee = Convert.ToDouble(dgv_repsetting.Rows[i].Cells["Stockinmanishee"].Value.ToString());
                        }
                        catch
                        {
                            Stockinmanishee = 0;
                        }

                        String phystock = "";
                        try
                        {
                            phystock = dgv_repsetting.Rows[i].Cells["physicalstock"].Value.ToString();
                        }
                        catch
                        {
                            phystock = "";
                        }

                        Double physicalstock = 0;
                        try
                        {
                            physicalstock = Convert.ToDouble(dgv_repsetting.Rows[i].Cells["physicalstock"].Value.ToString());
                        }
                        catch
                        {
                            physicalstock = 0;
                        }

                        if (physicalstock == 0)
                        {
                            phystock = "";

                            dgv_repsetting.Rows[i].Cells["physicalstock"].Value = "";
                        }
                        else
                        {
                            dgv_repsetting.Rows[i].Cells["physicalstock"].Value = icomon.LoadDecimalDGVForStockReport(physicalstock.ToString(), decimalzero);
                        }

                        if (phystock != "")
                        {
                            Double diff = physicalstock - Stockinmanishee;

                            dgv_repsetting.Rows[i].Cells["Difference"].Value = icomon.LoadDecimalDGVForStockReport(diff.ToString(), decimalzero);
                        }
                        else
                        {
                            dgv_repsetting.Rows[i].Cells["Difference"].Value = "";
                        }
                    }
                }

                xlWorkBook.Close(true, null, null);
                xlApp.Quit();

                ReleaseObject(xlWorkSheet);
                ReleaseObject(xlWorkBook);
                ReleaseObject(xlApp);

                mfrmu2.StartPosition = FormStartPosition.CenterScreen;
                mfrmu2.ShowDialog();
                return;

            }
            catch
            {

                MessageBox.Show("Data Cannot be Loaded", "Manishee - " + lbl_report.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



    }
}
