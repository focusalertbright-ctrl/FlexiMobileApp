using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_pending : Form
    {

        public static frm_searchvoucherno instance;
        ICommonFunctions icomon = new CommonFunctionClass();
        Isearchorder searchorder = new search();
        int voucherindex = 0;
        int finid = 0;
        
        String costcenter = "";

        public String searchvoucherno = "";

        public String lblname = "";
        public String DGVlblname = "";
        public String vname = "";
        List<int> selectedRowIndices = new List<int>();

        

        int fflag = 0;

        DataGridView dgv = new DataGridView();
        int ind = 0;

        public int sflag = 0;

        public int lrow = -1;

        int fromvindex = 0;
        int tovindex = 0;

        String flnk = "";
        String flnk1 = "";
        String flnk2 = "";

        int fromvindex1 = 0;
        int tovindex1 = 0;

        int tabflg = 1;

        public DataGridView dgv_linksearch;

        String costcenterr = "";
        String customerr = "";
        String warehousee = "";
        String productt = "";

        String costcenterr1 = "";
        String customerr1 = "";
        String warehousee1 = "";
        String productt1 = "";

        public String LinkStatus = "";

        String linkval = "";
        String linkval1 = "";
        int linkstatusflg = 0;
        String lnkqry = "";

        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";

        String Bid = "";

        public frm_pending(int flag, DataGridView dgv1, int dgvindex, int findex, int toindex, string lnk, string lnk1, string lnk2, int findex1, int toindex1, String fcostcenter, String fcustomer, String fcostcenter1, String fcustomer1, String fwarehouse, String fwarehouse1, String fproduct, String fproduct1, String flinkval, String flinkval1, int flinkstaflg, String linkqry, String gbid)
        {
            InitializeComponent();
            
            fflag = flag;


            dgv = dgv1;

            ind = dgvindex;

            fromvindex = findex;

            tovindex = toindex;


            flnk = lnk;
            flnk1 = lnk1;
            flnk2 = lnk2;

            fromvindex1 = findex1;

            tovindex1 = toindex1;

            costcenterr = fcostcenter;

            customerr = fcustomer;

            warehousee = fwarehouse;

            productt = fproduct;


            costcenterr1 = fcostcenter1;

            customerr1 = fcustomer1;

            warehousee1 = fwarehouse1;

            productt1 = fproduct1;

            linkval = flinkval;
            linkval1 = flinkval1;


            linkstatusflg = flinkstaflg;

            lnkqry = linkqry;

            Bid = gbid;
        }

        private void frm_searchorder_Load(object sender, EventArgs e)
        {
            if (linkstatusflg == 1)
            {
                lbl_invoiceno.Visible = false;
                txt_invoiceno.Visible = false;
                btn_search.Visible = false;
                btn_save.Visible = false;
                btn_Selectall.Visible = false;
            }

            try
            {
                gridviewload("");


                
            }
            catch { }

            
            this.MaximizeBox = false;
            
        }

        private void gridviewload(String vno)
        {

            try
            {
                if (fflag == 1)
                {



                    FuncLink(flnk1, fromvindex, tovindex, dgv_searchorder, vno, customerr, costcenterr, productt, warehousee, linkval);

                    String vn = icomon.GetVoucherName(fromvindex, transaction_salesinvoicesettings);

                    tab_link1.Text = vn;

                    FuncLink(flnk2, fromvindex1, tovindex1, dgv_searchorder1, vno, customerr1, costcenterr1, productt1, warehousee1, linkval1);

                    vn = icomon.GetVoucherName(fromvindex1, transaction_salesinvoicesettings);

                    tab_link2.Text = vn;
                    
                }
                else if (fflag == 2)
                {

                    FuncLink(flnk1, fromvindex, tovindex, dgv_searchorder, vno, customerr, costcenterr, productt, warehousee, linkval);

                    String vn = icomon.GetVoucherName(fromvindex, transaction_salesinvoicesettings);

                    tab_link1.Text = vn;

                    tab_main.TabPages.RemoveByKey("tab_link2");

                    tabflg = 1;
                }
                else
                {
                    flnk = "";

                    FuncLink(flnk, fromvindex, tovindex, dgv_searchorder, vno, customerr, costcenterr, productt, warehousee, linkval);

                    String vn = icomon.GetVoucherName(fromvindex, transaction_salesinvoicesettings);

                    tab_link1.Text = vn;

                    tab_main.TabPages.RemoveByKey("tab_link2");

                    tabflg = 1;
                }

                
                
            }
            catch { }

        }


        public void FuncLink(string lnks, int fromvindex, int tovindex, DataGridView dgv_l, String vno, String cus, String costcenter, String product, String warehouse, String flinkval)
        {
            DataTable gtval = searchorder.GetValue(lnks, fromvindex, tovindex, vno, cus, costcenter, product, warehouse, flinkval, lnkqry, Bid);

            if (linkstatusflg == 0)
            {

                lrow = 0;

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    int prid = 0;
                    try
                    {
                        prid = Convert.ToInt32(dgv.Rows[i].Cells["fprodid"].Value.ToString());
                    }
                    catch
                    {
                        prid = 0;
                    }

                    Double qty = 0;
                    try
                    {
                        qty = Convert.ToDouble(dgv.Rows[i].Cells["" + flinkval + ""].Value.ToString());

                    }
                    catch
                    {
                        qty = 0;
                    }

                    Double faddition1 = 0;
                    try
                    {
                        faddition1 = Convert.ToDouble(dgv.Rows[i].Cells["faddition1"].Value.ToString());

                    }
                    catch
                    {
                        faddition1 = 0;
                    }

                    if (faddition1 != 0)
                    {
                        qty = faddition1;
                    }

                    int fbid = 0;
                    try
                    {
                        fbid = Convert.ToInt32(dgv.Rows[i].Cells["fbid"].Value.ToString());

                    }
                    catch
                    {
                        fbid = 0;
                    }

                    if ((prid > 0) && (qty > 0))
                    {
                        lrow = i + 1;
                    }

                    if (prid > 0)
                    {
                        int link = 0;
                        String col = "";
                        col = "flink" + lnks + "";
                        col = col.Trim();
                        try
                        {
                            link = Convert.ToInt32(dgv.Rows[i].Cells["" + col + ""].Value.ToString());
                        }
                        catch
                        {
                            link = 0;
                        }



                        if (i != ind)
                        {


                            try
                            {
                                DataRow[] foundRows = gtval.Select("" + col + " = " + link + " and fprodid=" + prid + "");


                                foreach (DataRow row in foundRows)
                                {

                                    Double rowvalue = Convert.ToDouble(row.Field<Double>("Quantity").ToString());

                                    if (fbid > 0)
                                    {
                                        qty = 0;
                                    }

                                    Double values = rowvalue - qty;

                                    if (qty != 0)
                                    {
                                        row.SetField("Quantity", (values));
                                    }

                                }
                            }
                            catch
                            {

                            }


                        }
                        else if (fbid > 0 && i == ind)
                        {


                            try
                            {
                                DataRow[] foundRows = gtval.Select("" + col + " = " + link + " and fprodid=" + prid + "");


                                foreach (DataRow row in foundRows)
                                {

                                    Double rowvalue = Convert.ToDouble(row.Field<Double>("Quantity").ToString());

                                    row.SetField("Quantity", (rowvalue + qty));


                                }
                            }
                            catch
                            {

                            }


                        }
                        
                    }



                }



                try
                {
                    gtval.AsEnumerable().Where(r => r.Field<Double>("Quantity") <= 0).ToList().ForEach(row => row.Delete());
                    gtval.AcceptChanges();
                }
                catch
                {

                }


            }

            dgv_l.DataSource = gtval;

            

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            searchvoucherno = "";
            LinkStatus = "";
            this.Close();
        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            
            if (tabflg == 1)
            {
                dgv_linksearch = dgv_searchorder;
            }
            else if (tabflg == 2)
            {
                dgv_linksearch = dgv_searchorder1;
            }

            if (sflag == 1)
            {
                this.Close();
            }

            if (sflag == 2)
            {
                this.Close();
            }

            if (searchvoucherno != "")
            {
                this.Close();
            }

            

           
        }

        private void txt_invoiceno_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void dgv_searchorder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int i = 0;
                try
                {
                    i = dgv_searchorder.CurrentRow.Index;
                }
                catch
                {
                    i = -1;
                }

                if (sflag == 1)
                {
                    sflag = 0;
                }

                

                searchvoucherno = "";
                if (i >= 0)
                {
                    
                    String linkname = "";
                    if ((fflag == 1) || (fflag == 2))
                    {
                        linkname = "flink" + flnk1 + "";
                    }
                    else
                    {
                        linkname = "flink";
                    }

                    try
                    {
                        searchvoucherno = dgv_searchorder.Rows[i].Cells["" + linkname + ""].Value.ToString();

                        LinkStatus = dgv_searchorder.Rows[i].Cells["flinkstatus"].Value.ToString();

                        
                    }
                    catch
                    {

                    }

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }

         
        }

        

        private void frm_searchorder_Shown(object sender, EventArgs e)
        {
            


            Hidedgvcol(dgv_searchorder);

            

            Hidedgvcol(dgv_searchorder1);

            
            
        }


        public void Hidedgvcol(DataGridView dgv)
        {
            try
            {
                dgv.Columns["fbid"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["Vindex"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["ffinid"].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv.Columns["fprodid"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["frate"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fcostcenter"].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv.Columns["Customer"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fdebitacc"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink1"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink2"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink3"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink4"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink5"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink6"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink7"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flink8"].Visible = false;
            }
            catch
            {

            }
            try
            {
                dgv.Columns["flink9"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fwarehouse"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fproduct"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["flinkstatus"].HeaderText = "Link";
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fdisper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fpackingper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["ffreightper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fcgstper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["fsgstper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["figstper"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["ftax"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv.Columns["funit"].Visible = false;
            }
            catch
            {

            }

            


        }

        private void txt_invoiceno_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_searchorder.Focus();

                int ind = dgv_searchorder.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_searchorder.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_searchorder.Rows[0].Selected = true;
                }

            }
        }

        private void txt_invoiceno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void btn_Selectall_Click(object sender, EventArgs e)
        {
            

            if (tabflg == 1)
            {
                foreach (DataGridViewRow row in dgv_searchorder.Rows)
                {
                    row.Selected = true;
                }
                searchvoucherno = "1";
                sflag = 1;
            }
            else if (tabflg == 2)
            {
                foreach (DataGridViewRow row in dgv_searchorder1.Rows)
                {
                    row.Selected = true;
                }

                searchvoucherno = "1";
                sflag = 1;
            }
            
            
        }

        private void dgv_searchorder_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void dgv_searchorder_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void dgv_searchorder_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ModifierKeys == Keys.Control)
            {
                
                DataGridView.HitTestInfo hit = dgv_searchorder.HitTest(e.X, e.Y);
                if (hit.Type == DataGridViewHitTestType.Cell)
                {
                    
                    dgv_searchorder.Rows[hit.RowIndex].Selected = true;

                    sflag = 2;

                    tabflg = 1;
                }
            }
            
            
        }

        private void tab_main_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tab_main.SelectedTab == tab_main.TabPages[0])
            {
                tabflg = 1;

            }
            else
            {
                tabflg = 2;
            }
        }

        private void dgv_searchorder1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ModifierKeys == Keys.Control)
            {

                DataGridView.HitTestInfo hit = dgv_searchorder1.HitTest(e.X, e.Y);
                if (hit.Type == DataGridViewHitTestType.Cell)
                {
                    
                    dgv_searchorder1.Rows[hit.RowIndex].Selected = true;

                    sflag = 2;

                    tabflg = 2;
                }
            }
        }

        private void dgv_searchorder1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int i = 0;
                try
                {
                    i = dgv_searchorder1.CurrentRow.Index;
                }
                catch
                {
                    i = -1;
                }

                if (sflag == 1)
                {
                    sflag = 0;
                }



                searchvoucherno = "";
                if (i >= 0)
                {
                    
                    String linkname = "flink" + flnk2 + "";

                    try
                    {
                        searchvoucherno = dgv_searchorder1.Rows[i].Cells["" + linkname + ""].Value.ToString();

                        LinkStatus = dgv_searchorder1.Rows[i].Cells["flinkstatus"].Value.ToString();
                    }
                    catch
                    {

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex);
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            String invoiceno = "";
            try
            {
                invoiceno = txt_invoiceno.Text.Trim();
            }
            catch
            {
                invoiceno = "";
            }

            if (invoiceno == "")
            {
                invoiceno = "";
            }
            else
            {
                invoiceno = " and MAX(case when cte.base=1 then Voucherno else '' end)=" + invoiceno + "";
            }
            

            if (tabflg == 1)
            {
                gridviewload(invoiceno);
            }
            else if (tabflg == 2)
            {
                gridviewload(invoiceno);
            }
        }

       




    }
}
