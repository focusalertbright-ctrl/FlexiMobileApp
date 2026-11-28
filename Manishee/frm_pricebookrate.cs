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
    public partial class frm_pricebookrate : Form
    {
        IPriceBookRate ipbr = new PriceBookRateClass();
        ICommonFunctions icomon = new CommonFunctionClass();

        int masid = 0;
        int isgrp = 0;
        int status = 0;
        public String user = "";

        Double sellingrate1 = 0;
        Double sellingrate2 = 0;
        Double sellingrate3 = 0;
        Double sellingrate4 = 0;
        Double sellingrate5 = 0;

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        
        public frm_pricebookrate()
        {
            InitializeComponent();
        }



        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Price Book rate", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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
                ipbr.LoadProduct(cmb_product);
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
                if (cmb_price_book.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Price Book", "Manishee - Price Book Rate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_price_book.Focus();
                    return;
                }
                if (cmb_product.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Product", "Manishee - Price Book Rate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_product.Focus();
                    return;
                }

            }
            catch { }

            try
            {
                int savchk = ipbr.InsertPriceBookRateMaster(cmb_price_book.SelectedValue.ToString(), cmb_product.SelectedValue.ToString(), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
                if (savchk > 0)
                {
                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                    mfrm.ShowDialog();
                    return;
                }
                else
                {
                    bool updflg = false;
                    updflg = ipbr.UpdatePriceBookRateMaster(int.Parse(cmb_price_book.SelectedValue.ToString()), int.Parse(cmb_product.SelectedValue.ToString()), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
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
           /* try
            {
                //String mid = cmb_price_book.SelectedValue.ToString();
              //  int id = ipbr.GetIdList(mid);
              //  txt_mid.Text = mid;

                
            }
            catch { }*/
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
                bool getdata = ipbr.GetPriceBookRateMasterFields(Int32.Parse(mid1),Int32.Parse(mid2),txt_selling_rate1, txt_selling_rate2, txt_selling_rate3, txt_selling_rate4, txt_selling_rate5);
                if (getdata == false)
                {
                    MessageBox.Show("No Data Found", "Manishee - Price Book Rate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch { }
        }
    }
}
