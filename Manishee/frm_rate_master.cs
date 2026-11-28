using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Configuration;



namespace Manishee
{
    public partial class frm_rate_master : Form
    {
        //public static frm_account_master instance;
        //public TextBox refname;
       
        IRateMaster iratemas = new RateMasterClass();

        IPriceBookRate ipbr = new PriceBookRateClass();

        ICommonFunctions icomon = new CommonFunctionClass();



        //List<fl_customermastersetting> Setting;


        String date = "";

        int productid = 0;

        int pricebookid = 0;

        int sellflag = 0;
        int buyflag = 0;

        bool sellloadchk = false;

        bool buyloadchk = false;


        int salestax = 0;

        int purchasetax = 0;


        int masterid = 0;


        int account = 0;
        int costcenter = 0;
        Double sellingrate = 0;
        Double rate1 = 0;
        Double rate2 = 0;
        Double rate3 = 0;
        Double rate4 = 0;
        Double rate5 = 0;
        Double rate6 = 0;
        Double rate7 = 0;
        Double rate8 = 0;
        String decimalzero = "";

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        
        public frm_rate_master()
        {
            InitializeComponent();

           // instance = this;

          //  KeyPreview = true;


           // refname = txt_Account_Name;

            
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal
            return base.ProcessCmdKey(ref msg, keyData);
        }
      
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Rate Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

       
      

        private void FormTest_Load(object sender, EventArgs e)
        {

            try
            {
                icomon.GetDGVNamesForRateMaster(dgv_selling_rate, dgv_buying_rate);
            }
            catch
            {

            }

            icomon.LoadProduct(cmb_product);

            iratemas.LoadSalesTaxAndPurchaseTax(cmb_salestax);

            iratemas.LoadSalesTaxAndPurchaseTax(cmb_purchasetax);

            ipbr.LoadPriceBook(cmb_pricebook);

            

            decimalzero =  icomon.GetDecimalDGV(1);



            // Load data from produt master

            try
            {
                cmb_product.SelectedValue = txt_prdid.Text;
            }
            catch
            {

            }

            try
            {
                cmb_pricebook.SelectedValue = txt_pricebookid.Text;
            }
            catch
            {

            }

            try
            {
                cmb_purchasetax.SelectedValue = txt_purtaxid.Text;
            }
            catch
            {

            }

            try
            {
                cmb_salestax.SelectedValue = txt_saletaxid.Text;
            }
            catch
            {

            }


            

            if (txt_accflag.Text == "rbtn_accountwise")
            {
                icomon.LoadDGVAccountMaster(cmb_account);
                icomon.LoadDGVAccountMaster(cmb_buy_account);
                dgv_selling_rate.Columns["cmb_costcenter"].Visible = false;
                dgv_buying_rate.Columns["cmb_buy_costcenter"].Visible = false;
            }
            else if (txt_accflag.Text == "rbtn_costcenterwise")
            {
                icomon.LoadDGVCostCenter(cmb_costcenter);
                icomon.LoadDGVCostCenter(cmb_buy_costcenter);
                dgv_selling_rate.Columns["cmb_account"].Visible = false;
                dgv_buying_rate.Columns["cmb_buy_account"].Visible = false;
            }
            else if (txt_accflag.Text == "rbtn_overall")
            {
                dgv_selling_rate.Columns["cmb_account"].Visible = false;
                dgv_buying_rate.Columns["cmb_buy_account"].Visible = false;
                dgv_selling_rate.Columns["cmb_costcenter"].Visible = false;
                dgv_buying_rate.Columns["cmb_buy_costcenter"].Visible = false;



            }

            txt_date_Leave(sender, e);

            // Load data from produt master


        }

       
       

      

     

       
     

       

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

       

       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

       



        private void frm_account_master_Shown(object sender, EventArgs e)
        {
            
        }

      

     

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
       

        private void tab_main_Click(object sender, EventArgs e)
        {

        }

       

        private void Clear()
        {
            try
            {

                
                ClearCombobox();
               
               
                ClearMaskedDate();


                dgv_selling_rate.Rows.Clear();

                dgv_buying_rate.Rows.Clear();

                txt_date.Focus();
               
            }
            catch { }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {

            
            try
            {
                date = "";
                try
                {
                    date = txt_date.Text;
                    string day = "";
                    string mon = "";
                    string yr = "";

                    day = date.Substring(0, 2);
                    mon = date.Substring(3, 2);
                    yr = date.Substring(6, 4);
                    date = "" + yr + "-" + mon + "-" + day + "";

                }
                catch
                {

                    date = "";

                }






                if (date == "")
                {
                    MessageBox.Show("Enter date", "Manishee - Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_date.Focus();
                    return;
                }


                if (cmb_product.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Product", "Manishee - Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_product.Focus();
                    return;
                }


                if (cmb_pricebook.SelectedIndex < 0)
                {
                    MessageBox.Show("Select PriceBook", "Manishee - Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_pricebook.Focus();
                    return;
                }


                salestax = 0;
                try
                {
                    salestax = int.Parse(cmb_salestax.SelectedValue.ToString());
                }
                catch
                {
                    salestax = 0;
                }

                purchasetax = 0;
                try
                {
                    purchasetax = int.Parse(cmb_purchasetax.SelectedValue.ToString());
                }
                catch
                {
                    purchasetax = 0;
                }


                int savchk = 0;



                if (sellflag == 0)//insert only
                {
                    int cnt = 0;
                    try
                    {
                        cnt = dgv_selling_rate.Rows.Count - 1;
                    }
                    catch
                    {
                        cnt = 0;
                    }

                   

                    for (int i = 0; i < cnt; i++)
                    {
                        account = 0;
                        costcenter = 0;

                        if (txt_accflag.Text == "rbtn_accountwise")
                        {
                            try
                            {
                                account = Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_account"].Value.ToString());
                            }
                            catch
                            {
                                account = 0;
                            }
                            if (account == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_costcenterwise")
                        {
                            try
                            {
                                costcenter = Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_costcenter"].Value.ToString());
                            }
                            catch
                            {
                                costcenter = 0;
                            }
                            if (costcenter == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_overall")
                        {
                            if (i > 0)
                            {
                                break;
                            }
                        }

                        int acctype = 1;
                        try
                        {

                            sellingrate = 0;
                            rate1 = 0;
                            rate2 = 0;
                            rate3 = 0;
                            rate4 = 0;
                            rate5 = 0;
                            rate6 = 0;
                            rate7 = 0;
                            rate8 = 0;


                            try
                            {
                                sellingrate = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_selling_rates"].Value.ToString());
                            }
                            catch
                            {
                                sellingrate = 0;
                            }
                            try
                            {
                                rate1 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate1"].Value.ToString());
                            }
                            catch
                            {
                                rate1 = 0;
                            }

                            try
                            {
                                rate2 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate2"].Value.ToString());
                            }
                            catch
                            {
                                rate2 = 0;
                            }

                            try
                            {
                                rate3 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate3"].Value.ToString());
                            }
                            catch
                            {
                                rate3 = 0;
                            }

                            try
                            {
                                rate4 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate4"].Value.ToString());
                            }
                            catch
                            {
                                rate4 = 0;
                            }

                            try
                            {
                                rate5 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate5"].Value.ToString());
                            }
                            catch
                            {
                                rate5 = 0;
                            }

                            try
                            {
                                rate6 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate6"].Value.ToString());
                            }
                            catch
                            {
                                rate6 = 0;
                            }

                            try
                            {
                                rate7 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate7"].Value.ToString());
                            }
                            catch
                            {
                                rate7 = 0;
                            }

                            try
                            {
                                rate8 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate8"].Value.ToString());
                            }
                            catch
                            {
                                rate8 = 0;
                            }


                            savchk = iratemas.InsertRateMaster(int.Parse(cmb_product.SelectedValue.ToString()), int.Parse(cmb_pricebook.SelectedValue.ToString()), account, acctype, costcenter, date, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax);


                        }
                        catch
                        {

                        }



                    }
                }


                else//update and insert
                {

                    int cnt = 0;
                    try
                    {
                        cnt = dgv_selling_rate.Rows.Count - 1;
                    }
                    catch
                    {
                        cnt = 0;
                    }

                    

                    for (int i = 0; i < cnt; i++)
                    {
                        account = 0;
                        costcenter = 0;

                        if (txt_accflag.Text == "rbtn_accountwise")
                        {
                            try
                            {
                                account = Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_account"].Value.ToString());
                            }
                            catch
                            {
                                account = 0;
                            }

                            if (account == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_costcenterwise")
                        {
                            try
                            {
                                costcenter = Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_costcenter"].Value.ToString());
                            }
                            catch
                            {
                                costcenter = 0;
                            }

                            if (costcenter == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_overall")
                        {
                            if (i > 0)
                            {
                                break;
                            }
                        }

                        try
                        {
                            masterid = 0;

                            sellingrate = 0;
                            rate1 = 0;
                            rate2 = 0;
                            rate3 = 0;
                            rate4 = 0;
                            rate5 = 0;
                            rate6 = 0;
                            rate7 = 0;
                            rate8 = 0;
                            int acctype = 1;
                            try
                            {
                                masterid = Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["txt_masterid"].Value.ToString());
                            }
                            catch
                            {
                                masterid = 0;
                            }



                            try
                            {
                                sellingrate = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_selling_rates"].Value.ToString());
                            }
                            catch
                            {
                                sellingrate = 0;
                            }
                            try
                            {
                                rate1 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate1"].Value.ToString());
                            }
                            catch
                            {
                                rate1 = 0;
                            }

                            try
                            {
                                rate2 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate2"].Value.ToString());
                            }
                            catch
                            {
                                rate2 = 0;
                            }

                            try
                            {
                                rate3 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate3"].Value.ToString());
                            }
                            catch
                            {
                                rate3 = 0;
                            }

                            try
                            {
                                rate4 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate4"].Value.ToString());
                            }
                            catch
                            {
                                rate4 = 0;
                            }

                            try
                            {
                                rate5 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate5"].Value.ToString());
                            }
                            catch
                            {
                                rate5 = 0;
                            }

                            try
                            {
                                rate6 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate6"].Value.ToString());
                            }
                            catch
                            {
                                rate6 = 0;
                            }

                            try
                            {
                                rate7 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate7"].Value.ToString());
                            }
                            catch
                            {
                                rate7 = 0;
                            }

                            try
                            {
                                rate8 = Convert.ToDouble(dgv_selling_rate.Rows[i].Cells["txt_rate8"].Value.ToString());
                            }
                            catch
                            {
                                rate8 = 0;
                            }

                            if (masterid != 0)
                            {
                                savchk = iratemas.UpdateRateMaster(account, costcenter, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax, masterid);
                            }
                            else
                            {
                                savchk = iratemas.InsertRateMaster(int.Parse(cmb_product.SelectedValue.ToString()), int.Parse(cmb_pricebook.SelectedValue.ToString()), account, acctype, costcenter, date, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax);
                            }
                        }
                        catch
                        {

                        }



                    }

                }


                if (buyflag == 0)//insert buying rate
                {

                    int cnt = 0;
                    try
                    {
                        cnt = dgv_buying_rate.Rows.Count - 1;
                    }
                    catch
                    {
                        cnt = 0;
                    }

                    

                    for (int i = 0; i < cnt; i++)
                    {
                        account = 0;
                        costcenter = 0;

                        if (txt_accflag.Text == "rbtn_accountwise")
                        {
                            try
                            {
                                account = Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_account"].Value.ToString());
                            }
                            catch
                            {
                                account = 0;
                            }

                            if (account == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_costcenterwise")
                        {
                            try
                            {
                                costcenter = Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_costcenter"].Value.ToString());
                            }
                            catch
                            {
                                costcenter = 0;
                            }

                            if (costcenter == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_overall")
                        {
                            if (i > 0)
                            {
                                break;
                            }
                        }

                        int acctype = 2;
                        try
                        {

                            sellingrate = 0;
                            rate1 = 0;
                            rate2 = 0;
                            rate3 = 0;
                            rate4 = 0;
                            rate5 = 0;
                            rate6 = 0;
                            rate7 = 0;
                            rate8 = 0;



                            try
                            {
                                sellingrate = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buying_sellingrates"].Value.ToString());
                            }
                            catch
                            {
                                sellingrate = 0;
                            }
                            try
                            {
                                rate1 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate1"].Value.ToString());
                            }
                            catch
                            {
                                rate1 = 0;
                            }

                            try
                            {
                                rate2 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate2"].Value.ToString());
                            }
                            catch
                            {
                                rate2 = 0;
                            }

                            try
                            {
                                rate3 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate3"].Value.ToString());
                            }
                            catch
                            {
                                rate3 = 0;
                            }

                            try
                            {
                                rate4 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate4"].Value.ToString());
                            }
                            catch
                            {
                                rate4 = 0;
                            }

                            try
                            {
                                rate5 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate5"].Value.ToString());
                            }
                            catch
                            {
                                rate5 = 0;
                            }

                            try
                            {
                                rate6 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate6"].Value.ToString());
                            }
                            catch
                            {
                                rate6 = 0;
                            }

                            try
                            {
                                rate7 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate7"].Value.ToString());
                            }
                            catch
                            {
                                rate7 = 0;
                            }

                            try
                            {
                                rate8 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate8"].Value.ToString());
                            }
                            catch
                            {
                                rate8 = 0;
                            }


                            savchk = iratemas.InsertRateMaster(int.Parse(cmb_product.SelectedValue.ToString()), int.Parse(cmb_pricebook.SelectedValue.ToString()), account, acctype, costcenter, date, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax);


                        }
                        catch
                        {

                        }





                    }
                }

                else//update buying rate and insert
                {
                    int cnt = 0;
                    try
                    {
                        cnt = dgv_buying_rate.Rows.Count - 1;
                    }
                    catch
                    {
                        cnt = 0;
                    }

                    

                    for (int i = 0; i < cnt; i++)
                    {
                        account = 0;
                        costcenter = 0;

                        if (txt_accflag.Text == "rbtn_accountwise")
                        {
                            try
                            {
                                account = Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_account"].Value.ToString());
                            }
                            catch
                            {
                                account = 0;
                            }

                            if (account == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_costcenterwise")
                        {
                            try
                            {
                                costcenter = Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_costcenter"].Value.ToString());
                            }
                            catch
                            {
                                costcenter = 0;
                            }
                            if (costcenter == 0)
                            {
                                continue;
                            }
                        }

                        else if (txt_accflag.Text == "rbtn_overall")
                        {
                            if (i > 0)
                            {
                                break;
                            }
                        }

                        try
                        {
                            int acctype = 2;
                            masterid = 0;
                            sellingrate = 0;
                            rate1 = 0;
                            rate2 = 0;
                            rate3 = 0;
                            rate4 = 0;
                            rate5 = 0;
                            rate6 = 0;
                            rate7 = 0;
                            rate8 = 0;
                            try
                            {
                                masterid = Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["txt_buy_masterid"].Value.ToString());
                            }
                            catch
                            {
                                masterid = 0;
                            }


                            try
                            {
                                sellingrate = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buying_sellingrates"].Value.ToString());
                            }
                            catch
                            {
                                sellingrate = 0;
                            }
                            try
                            {
                                rate1 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate1"].Value.ToString());
                            }
                            catch
                            {
                                rate1 = 0;
                            }

                            try
                            {
                                rate2 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate2"].Value.ToString());
                            }
                            catch
                            {
                                rate2 = 0;
                            }

                            try
                            {
                                rate3 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate3"].Value.ToString());
                            }
                            catch
                            {
                                rate3 = 0;
                            }

                            try
                            {
                                rate4 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate4"].Value.ToString());
                            }
                            catch
                            {
                                rate4 = 0;
                            }

                            try
                            {
                                rate5 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate5"].Value.ToString());
                            }
                            catch
                            {
                                rate5 = 0;
                            }

                            try
                            {
                                rate6 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate6"].Value.ToString());
                            }
                            catch
                            {
                                rate6 = 0;
                            }

                            try
                            {
                                rate7 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate7"].Value.ToString());
                            }
                            catch
                            {
                                rate7 = 0;
                            }

                            try
                            {
                                rate8 = Convert.ToDouble(dgv_buying_rate.Rows[i].Cells["txt_buy_rate8"].Value.ToString());
                            }
                            catch
                            {
                                rate8 = 0;
                            }

                            if (masterid != 0)
                            {
                                savchk = iratemas.UpdateRateMaster(account, costcenter, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax, masterid);
                            }
                            else
                            {
                                savchk = iratemas.InsertRateMaster(int.Parse(cmb_product.SelectedValue.ToString()), int.Parse(cmb_pricebook.SelectedValue.ToString()), account, acctype, costcenter, date, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax);
                            }
                        }
                        catch
                        {

                        }


                    }
                }





                if (savchk > 0)
                {
                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                    mfrm.ShowDialog();
                    Clear();
                    this.Close();
                }

            }
            catch { }

        }

     
      
       

      

    
        private void ClearMaskedDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is MaskedTextBox)
                        (control as MaskedTextBox).Text = "";
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearCombobox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is ComboBox)
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }
       
     
      

      

        private void tab_custom_Click(object sender, EventArgs e)
        {

        }

      

      
        private void btn_clear_Click(object sender, EventArgs e)
        {
         


           Clear();

        }

  
      

      

       

        private void frm_account_master_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void txt_date_Leave(object sender, EventArgs e)
        {
            date = "";
            try
            {
                date = txt_date.Text;
                string day = "";
                string mon = "";
                string yr = "";

                day = date.Substring(0, 2);
                mon = date.Substring(3, 2);
                yr = date.Substring(6, 4);
                date = "" + yr + "-" + mon + "-" + day + "";

            }
            catch
            {

                date = "";

            }

            productid = 0;
            try
            {
                productid = int.Parse(cmb_product.SelectedValue.ToString());
            }
            catch
            {
                productid = 0;
            }

            pricebookid = 0;
            try
            {
                pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());
            }
            catch
            {
                pricebookid = 0;
            }

            sellloadchk = iratemas.GetDgvItemsSelling(dgv_selling_rate, date, productid, pricebookid,txt_accflag.Text);

            if (sellloadchk == true)
            {
                sellflag = 1;
            }
            else
            {
                sellflag = 0;
            }

            buyloadchk = iratemas.GetDgvItemsBuying(dgv_buying_rate, date, productid, pricebookid, txt_accflag.Text);

            if (buyloadchk == true)
            {
                buyflag = 1;
            }
            else
            {
                buyflag = 0;
            }

            iratemas.GetTax(date, productid, pricebookid, cmb_salestax, cmb_purchasetax, txt_accflag.Text);

           // MessageBox.Show("dateleave" + sellflag + "" + buyflag);
          
            
        }

        private void cmb_product_Leave(object sender, EventArgs e)
        {
           

           
        }

        private void cmb_pricebook_Leave(object sender, EventArgs e)
        {
            

           
        }

        private void dgv_selling_rate_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            String amount = "";
            String ramt = "";
            String rate1amount = "";
            String rate2amount = "";
            String rate3amount = "";
            String rate4amount = "";
            String rate5amount = "";
            String rate6amount = "";
            String rate7amount = "";
            String rate8amount = "";


            String r1amt = "";
            String r2amt = "";
            String r3amt = "";
            String r4amt = "";
            String r5amt = "";
            String r6amt = "";
            String r7amt = "";
            String r8amt = "";

            try
            {
                index = dgv_selling_rate.CurrentRow.Index;
            }
            catch
            {

            }

            string names = "";
            try
            {
                names = dgv_selling_rate.CurrentCell.OwningColumn.Name;
            }
            catch
            {
                names = "";
            }

            try
            {
                if (txt_accflag.Text == "rbtn_overall")
                {

                    if (index > 0)
                    {

                        dgv_selling_rate.Rows[index].Cells["" + names + ""].Value = "";

                        return;
                    }

                }
            }
            catch
            {

            }

            try
            {


                if ((e.ColumnIndex == 0) || (e.ColumnIndex == 1))
                {


                    for (int i = 0; i < dgv_selling_rate.Rows.Count - 1; i++)
                    {
                        for (int j = i + 1; j < dgv_selling_rate.Rows.Count - 1; j++)
                        {

                            if ((Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_account"].Value) != 0) && (e.ColumnIndex == 0))
                            {
                                if ((Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_account"].Value)) == (Convert.ToInt32(dgv_selling_rate.Rows[j].Cells["cmb_account"].Value)))
                                {

                                    String name = Convert.ToString(dgv_selling_rate.Rows[j].Cells["cmb_account"].FormattedValue);

                                    MessageBox.Show("Already Selected " + name + " Account", "Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    dgv_selling_rate.Rows[index].Cells["cmb_account"].Value = 0;

                                    return;
                                }


                            }

                            if ((Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_costcenter"].Value) != 0) && (e.ColumnIndex == 1))
                            {
                                if ((Convert.ToInt32(dgv_selling_rate.Rows[i].Cells["cmb_costcenter"].Value)) == (Convert.ToInt32(dgv_selling_rate.Rows[j].Cells["cmb_costcenter"].Value)))
                                {

                                    String name = Convert.ToString(dgv_selling_rate.Rows[j].Cells["cmb_costcenter"].FormattedValue);

                                    MessageBox.Show("Already Selected " + name + " CostCenter", "Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    dgv_selling_rate.Rows[index].Cells["cmb_costcenter"].Value = 0;

                                    return;
                                }
                            }


                        }
                    }

                }
            }
            catch
            {

            }


            try
            {
                if ((e.ColumnIndex > 1) && (e.ColumnIndex < 11))
                {


                    amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_selling_rates"].Value);



                    ramt = icomon.LoadDecimalDGV(amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_selling_rates"].Value = ramt;


                    rate1amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate1"].Value);

                    r1amt = icomon.LoadDecimalDGV(rate1amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate1"].Value = r1amt;



                    rate2amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate2"].Value);

                    r2amt = icomon.LoadDecimalDGV(rate2amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate2"].Value = r2amt;


                    rate3amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate3"].Value);

                    r3amt = icomon.LoadDecimalDGV(rate3amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate3"].Value = r3amt;



                    rate4amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate4"].Value);

                    r4amt = icomon.LoadDecimalDGV(rate4amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate4"].Value = r4amt;


                    rate5amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate5"].Value);

                    r5amt = icomon.LoadDecimalDGV(rate5amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate5"].Value = r5amt;


                    rate6amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate6"].Value);

                    r6amt = icomon.LoadDecimalDGV(rate6amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate6"].Value = r6amt;



                    rate7amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate7"].Value);

                    r7amt = icomon.LoadDecimalDGV(rate7amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate7"].Value = r7amt;



                    rate8amount = Convert.ToString(dgv_selling_rate.Rows[index].Cells["txt_rate8"].Value);

                    r8amt = icomon.LoadDecimalDGV(rate8amount, decimalzero);

                    dgv_selling_rate.Rows[index].Cells["txt_rate8"].Value = r8amt;

                }
               
            }
            catch
            {

            }


            if (e.ColumnIndex ==0)
            {
                

            }

        }

        private void dgv_buying_rate_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            String amount = "";
            String ramt = "";
            String rate1amount = "";
            String rate2amount = "";
            String rate3amount = "";
            String rate4amount = "";
            String rate5amount = "";
            String rate6amount = "";
            String rate7amount = "";
            String rate8amount = "";


            String r1amt = "";
            String r2amt = "";
            String r3amt = "";
            String r4amt = "";
            String r5amt = "";
            String r6amt = "";
            String r7amt = "";
            String r8amt = "";


            try
            {
                index = dgv_buying_rate.CurrentRow.Index;
            }
            catch
            {

            }


            string names = "";
            try
            {
                names = dgv_buying_rate.CurrentCell.OwningColumn.Name;
            }
            catch
            {
                names = "";
            }

            try
            {
                if (txt_accflag.Text == "rbtn_overall")
                {
                    if (index > 0)
                    {


                        dgv_buying_rate.Rows[index].Cells["" + names + ""].Value = "";

                        return;
                    }


                }
            }
            catch
            {

            }


            try
            {
                if ((e.ColumnIndex == 0) || (e.ColumnIndex == 1))
                {



                    for (int i = 0; i < dgv_buying_rate.Rows.Count - 1; i++)
                    {
                        for (int j = i + 1; j < dgv_buying_rate.Rows.Count - 1; j++)
                        {

                            if ((Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_account"].Value) != 0) && (e.ColumnIndex == 0))
                            {
                                if ((Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_account"].Value)) == (Convert.ToInt32(dgv_buying_rate.Rows[j].Cells["cmb_buy_account"].Value)))
                                {

                                    String name = Convert.ToString(dgv_buying_rate.Rows[j].Cells["cmb_buy_account"].FormattedValue);

                                    MessageBox.Show("Already Selected " + name + " Account", "Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    dgv_buying_rate.Rows[index].Cells["cmb_buy_account"].Value = 0;

                                    return;
                                }
                            }

                            if ((Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_costcenter"].Value) != 0) && (e.ColumnIndex == 1))
                            {
                                if ((Convert.ToInt32(dgv_buying_rate.Rows[i].Cells["cmb_buy_costcenter"].Value)) == (Convert.ToInt32(dgv_buying_rate.Rows[j].Cells["cmb_buy_costcenter"].Value)))
                                {

                                    String name = Convert.ToString(dgv_buying_rate.Rows[j].Cells["cmb_buy_costcenter"].FormattedValue);

                                    MessageBox.Show("Already Selected " + name + " CostCenter", "Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    dgv_buying_rate.Rows[index].Cells["cmb_buy_costcenter"].Value = 0;

                                    return;
                                }
                            }

                        }
                    }
                }
            }
            catch
            {

            }


            try
            {
                if ((e.ColumnIndex > 1) && (e.ColumnIndex < 11))
                {


                    amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buying_sellingrates"].Value);

                    ramt = icomon.LoadDecimalDGV(amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buying_sellingrates"].Value = ramt;


                    rate1amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate1"].Value);

                    r1amt = icomon.LoadDecimalDGV(rate1amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate1"].Value = r1amt;



                    rate2amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate2"].Value);

                    r2amt = icomon.LoadDecimalDGV(rate2amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate2"].Value = r2amt;


                    rate3amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate3"].Value);

                    r3amt = icomon.LoadDecimalDGV(rate3amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate3"].Value = r3amt;



                    rate4amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate4"].Value);

                    r4amt = icomon.LoadDecimalDGV(rate4amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate4"].Value = r4amt;


                    rate5amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate5"].Value);

                    r5amt = icomon.LoadDecimalDGV(rate5amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate5"].Value = r5amt;


                    rate6amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate6"].Value);

                    r6amt = icomon.LoadDecimalDGV(rate6amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate6"].Value = r6amt;



                    rate7amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate7"].Value);

                    r7amt = icomon.LoadDecimalDGV(rate7amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate7"].Value = r7amt;



                    rate8amount = Convert.ToString(dgv_buying_rate.Rows[index].Cells["txt_buy_rate8"].Value);

                    r8amt = icomon.LoadDecimalDGV(rate8amount, decimalzero);

                    dgv_buying_rate.Rows[index].Cells["txt_buy_rate8"].Value = r8amt;


                }
            }
            catch
            {

            }


        }

        private void cmb_product_SelectedIndexChanged(object sender, EventArgs e)
        {
            //date = "";
            //try
            //{
            //    date = txt_date.Text;
            //    string day = "";
            //    string mon = "";
            //    string yr = "";

            //    day = date.Substring(0, 2);
            //    mon = date.Substring(3, 2);
            //    yr = date.Substring(6, 4);
            //    date = "" + yr + "-" + mon + "-" + day + "";

            //}
            //catch
            //{

            //    date = "";

            //}
            //productid = 0;
            //try
            //{
            //    productid = int.Parse(cmb_product.SelectedValue.ToString());
            //}
            //catch
            //{
            //    productid = 0;
            //}

            //pricebookid = 0;
            //try
            //{
            //    pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());
            //}
            //catch
            //{
            //    pricebookid = 0;
            //}

            //sellloadchk = iratemas.GetDgvItemsSelling(dgv_selling_rate, date, productid, pricebookid);

            //if (sellloadchk == true)
            //{
            //    sellflag = 1;
            //}
            //else
            //{
            //    sellflag = 0;
            //}

            //buyloadchk = iratemas.GetDgvItemsBuying(dgv_buying_rate, date, productid, pricebookid);

            //if (buyloadchk == true)
            //{
            //    buyflag = 1;
            //}
            //else
            //{
            //    buyflag = 0;
            //}

            //iratemas.GetTax(date, productid, pricebookid, cmb_salestax, cmb_purchasetax);
        }

        private void cmb_pricebook_SelectedIndexChanged(object sender, EventArgs e)
        {
            //date = "";
            //try
            //{
            //    date = txt_date.Text;
            //    string day = "";
            //    string mon = "";
            //    string yr = "";

            //    day = date.Substring(0, 2);
            //    mon = date.Substring(3, 2);
            //    yr = date.Substring(6, 4);
            //    date = "" + yr + "-" + mon + "-" + day + "";

            //}
            //catch
            //{

            //    date = "";

            //}

            //productid = 0;
            //try
            //{
            //    productid = int.Parse(cmb_product.SelectedValue.ToString());
            //}
            //catch
            //{
            //    productid = 0;
            //}

            //pricebookid = 0;
            //try
            //{
            //    pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());
            //}
            //catch
            //{
            //    pricebookid = 0;
            //}

            //sellloadchk = iratemas.GetDgvItemsSelling(dgv_selling_rate, date, productid, pricebookid);

            //if (sellloadchk == true)
            //{
            //    sellflag = 1;
            //}
            //else
            //{
            //    sellflag = 0;
            //}

            //buyloadchk = iratemas.GetDgvItemsBuying(dgv_buying_rate, date, productid, pricebookid);

            //if (buyloadchk == true)
            //{
            //    buyflag = 1;
            //}
            //else
            //{
            //    buyflag = 0;
            //}

            //iratemas.GetTax(date, productid, pricebookid, cmb_salestax, cmb_purchasetax);
        }

        private void dgv_selling_rate_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            
            var comboBox = e.Control as DataGridViewComboBoxEditingControl;
            if (comboBox != null)
            {
                //comboBox.DropDownStyle = ComboBoxStyle.DropDown;
                // comboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
                comboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox.FlatStyle = FlatStyle.Standard;
               
               
            }
               
            //}

            
            

        }

        private void cmb_salestax_Leave(object sender, EventArgs e)
        {
            try
            {

                if ((cmb_salestax.SelectedValue.ToString() != "0"))
                {

                    if (cmb_purchasetax.SelectedValue.ToString() == "0")
                    {
                        cmb_purchasetax.SelectedValue = cmb_salestax.SelectedValue.ToString();
                    }





                }
            }
            catch { }
        }


      
       

       



    }



}
