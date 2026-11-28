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
    public partial class frm_searchvoucherno : Form
    {
        //IUser iuser = new UserClass();
        public static frm_searchvoucherno instance;
        ICommonFunctions icomon = new CommonFunctionClass();
        int voucherindex = 0;
        int finid = 0;

        String costcenter = "";

        public String searchvoucherno = "";

        public String lblname = "";
        public String DGVlblname = "";
        public String vname = "";
        
        public frm_searchvoucherno(int vindex,int ffinid)
        {
            InitializeComponent();

            voucherindex = vindex;

            finid = ffinid;
        }
       
       

        private void frm_custommaster_Load(object sender, EventArgs e)
        {
            try
            {
                lbl_customer.Text = lblname;

                lbl_invoiceno.Text = vname;
            }
            catch
            {

            }

            try
            {
                costcenter = txt_costcenter.Text;
                if (costcenter == "")
                {
                    costcenter = "";
                }
                else
                {
                    costcenter = "and fcostcenterid=" + costcenter + "";
                }
            }
            catch
            {
                costcenter = "";
            }
            
            try
            {
                gridviewload();
            }
            catch { }

            try
            {
                icomon.Loadaccountmaster(cmb_customer);
            }
            catch { }

            try
            {
                txt_costcenter.Visible = false;
            }
            catch
            {

            }

            int dgvcnt = dgv_vouchersearch.Columns.Count;
            //
            //foreach (DataGridViewColumn col in dgv_vouchersearch.Columns)
            //{
            //    MessageBox.Show(col.HeaderText + "," + col.Name);
            //}

            //

            foreach (DataGridViewColumn col in dgv_vouchersearch.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            this.MaximizeBox = false;
            
        }



        private void gridviewload()
        {
           
            try
            {
                //
                icomon.searchdata(dgv_vouchersearch, finid, voucherindex, costcenter, lblname, DGVlblname,vname);
                //
            }
            catch { }

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            searchvoucherno = "";
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            
            if (searchvoucherno != "")
            {
                this.Close();
            }
            
        }

       
       

       
        private void txt_invoiceno_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cmb_customer.SelectedValue = 0;
            }
            catch { }
            //try
            //{
            //    icomon.GetvoucherListtransaction(dgv_vouchersearch, "Voucherno", txt_invoiceno.Text, "flview_voucherno", finid, voucherindex,"%");

               
            //}
            //catch { }

            try
            {
                if (txt_invoiceno.Text == "")
                {
                    gridviewload();
                }
                else
                {
                    try
                    {
                        icomon.GetvoucherListtransaction(dgv_vouchersearch, "Voucherno", txt_invoiceno.Text, "flview_voucherno", finid, voucherindex, "%", costcenter, lblname, DGVlblname, vname);


                    }
                    catch { }
                }
            }
            catch { }
        }

       

        private void txt_invoiceno_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_vouchersearch.Focus();

                int ind = dgv_vouchersearch.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_vouchersearch.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_vouchersearch.Rows[0].Selected = true;
                }

            }
        }

        private void frm_searchvoucherno_Shown(object sender, EventArgs e)
        {
           

            try
            {
                
                //this.dgv_vouchersearch.Columns["Voucherno"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;//original
                this.dgv_vouchersearch.Columns["" + vname + ""].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                
            }
            catch { }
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

        private void dgv_vouchersearch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int i = 0;
                try
                {
                    i = dgv_vouchersearch.CurrentRow.Index;
                }
                catch
                {
                    i = -1;
                }

                searchvoucherno = "";
                if (i >= 0)
                {
                    searchvoucherno = dgv_vouchersearch.Rows[i].Cells["Voucherno"].Value.ToString();

                }
            }
            catch
            {

            }
        }

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = 0;
            try
            {
                id = int.Parse(cmb_customer.SelectedValue.ToString());
            }
            catch
            {
                id = 0;
            }
            if (id != 0)
            {
                

                txt_invoiceno.Text = "";

                try
                {


                    icomon.GetvoucherListtransactionBYId(dgv_vouchersearch, "customerid", id.ToString(), "flview_voucherno", finid, voucherindex, costcenter, lblname, DGVlblname, vname);
                }
                catch { }
            }
            else if (id == 0)
            {
                gridviewload();
            }
        }
    }
}
