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
    public partial class frm_salespricebook : Form
    {
        IPriceBookRate ipbr = new PriceBookRateClass();
        ICommonFunctions icomon = new CommonFunctionClass();
        ISalesPriceBook ispb = new SalesPriceBookClass();
        

        int masid = 0;
        int isgrp = 0;
        int status = 0;
        public String user = "";
        String datefrom = "";
        

        Double sellingrate1 = 0;
        Double sellingrate2 = 0;
        Double sellingrate3 = 0;
        Double sellingrate4 = 0;
        Double sellingrate5 = 0;

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        
        public frm_salespricebook()
        {
            InitializeComponent();
        }



        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Sales Price Book", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

        private void frm_pricebookrate_Load(object sender, EventArgs e)
        {
            try
            {
                ipbr.LoadPriceBook(cmb_price_book);
               // ipbr.LoadProduct(cmb_product);
                ispb.LoadWarehouseMaster(cmb_warehouse);
              //  ispb.LoadCustomerMaster(cmb_customer);
                ispb.LoadWarehouseMaster(cmb_product);
                ispb.LoadMaster(cmb_costcenter,"flview_costcentermaster");
                ispb.LoadMaster(cmb_customer, "flview_accountmaster");
            }
            catch { }
           
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            try
            {
                isgrp = 0;
                user = frm_main.instance.usrid;
                status = 1;

                datefrom = "";
                try
                {
                    datefrom = txt_datefrom.Text;
                    string day = "";
                    string mon = "";
                    string yr = "";

                    day = datefrom.Substring(0, 2);
                    mon = datefrom.Substring(3, 2);
                    yr = datefrom.Substring(6, 4);
                    datefrom = "" + yr + "-" + mon + "-" + day + "";

                }
                catch 
                {

                    datefrom = "";
                
                }
                
                
                sellingrate1 = 0;
                try
                {
                    sellingrate1 = Double.Parse(txt_selling_rate1.Text);
                }
                catch
                {
                    sellingrate1 = 0;
                }

                sellingrate2 = 0;
                try
                {
                    sellingrate2 = Double.Parse(txt_selling_rate2.Text);
                }
                catch
                {
                    sellingrate2 = 0;
                }

                sellingrate3 = 0;
                try
                {
                    sellingrate3 = Double.Parse(txt_selling_rate3.Text);
                }
                catch
                {
                    sellingrate3 = 0;
                }

                sellingrate4 = 0;
                try
                {
                    sellingrate4 = Double.Parse(txt_selling_rate4.Text);
                }
                catch
                {
                    sellingrate4 = 0;
                }

                sellingrate5 = 0;
                try
                {
                    sellingrate5 = Double.Parse(txt_selling_rate5.Text);
                }
                catch
                {
                    sellingrate5 = 0;
                }

                //form validation
                //if (datefrom == "  /  /")
                if (datefrom == "")
                {
                    MessageBox.Show("Enter date", "Manishee - Sales Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_datefrom.Focus();
                    return;
                }
                if (cmb_price_book.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Price Book", "Manishee - Sales Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_price_book.Focus();
                    return;
                }
                if (cmb_product.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Product", "Manishee - Sales Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_product.Focus();
                    return;
                }
                if (txt_selling_rate1.Text == "")
                {
                    MessageBox.Show("Enter SellingRate1", "Manishee - Sales Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_selling_rate1.Focus();
                    return;
                }

            }
            catch { }

            try
            {
                int savchk = ispb.InsertSalesPriceBookMaster(cmb_price_book.SelectedValue.ToString(), cmb_product.SelectedValue.ToString(), datefrom, cmb_customer.SelectedValue.ToString(), cmb_warehouse.SelectedValue.ToString(), cmb_costcenter.SelectedValue.ToString(), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
                if (savchk > 0)
                {
                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                    mfrm.ShowDialog();
                    return;
                }
                else
                {
                    bool updflg = false;
                    updflg = ispb.UpdateSalesPriceBookMaster(int.Parse(cmb_price_book.SelectedValue.ToString()), int.Parse(cmb_product.SelectedValue.ToString()), datefrom, int.Parse(cmb_customer.SelectedValue.ToString()), int.Parse(cmb_warehouse.SelectedValue.ToString()), int.Parse(cmb_costcenter.SelectedValue.ToString()), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
                    if (updflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        return;
                    }
                }
            }
            catch { }

               
        }

        private void cmb_price_book_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void getid()
        {
          
        }

        private void txt_selling_rate1_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate1.Text, txt_selling_rate1, 1);
        }

        private void txt_selling_rate2_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate2.Text, txt_selling_rate2, 1);
        }

        private void txt_selling_rate3_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate3.Text, txt_selling_rate3, 1);
        }

        private void txt_selling_rate4_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate4.Text, txt_selling_rate4, 1);
        }

        private void txt_selling_rate5_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate5.Text, txt_selling_rate5, 1);
        }

        private void btn_get_Click(object sender, EventArgs e)
        {
            try
            {
                
                String mid1 = cmb_price_book.SelectedValue.ToString();
                String mid2 = cmb_product.SelectedValue.ToString();
                String datefr = ispb.GetDate(Int32.Parse(mid1), Int32.Parse(mid2), "fl_salespricebook");
                txt_datefrom.Text = datefr;
                bool getdata = ispb.GetSalesPriceBookMasterFields(Int32.Parse(mid1), Int32.Parse(mid2), txt_datefrom, cmb_customer, cmb_warehouse, cmb_costcenter, txt_selling_rate1, txt_selling_rate2, txt_selling_rate3, txt_selling_rate4, txt_selling_rate5);
                if (getdata == false)
                {
                    MessageBox.Show("No Data Found", "Manishee - Sales Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch { }
        }

        private void txt_datefrom_Leave(object sender, EventArgs e)
        {
            icomon.ValidateMaskDate(txt_datefrom);
        }
    }
}
