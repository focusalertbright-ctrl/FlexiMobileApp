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
    public partial class frm_ap_mastersettings : Form
    {
       
       
      

        ICommonFunctions icomon = new CommonFunctionClass();




        String sellingrate1 = "";
        String sellingrate2 = "";
        String sellingrate3 = "";
        String sellingrate4 = "";
        String sellingrate5 = "";
        String sellingrate6 = "";
        String sellingrate7 = "";
        String sellingrate8 = "";
        String sellingrate9 = "";

        String buyingrate1 = "";
        String buyingrate2 = "";
        String buyingrate3 = "";
        String buyingrate4 = "";
        String buyingrate5 = "";
        String buyingrate6 = "";
        String buyingrate7 = "";
        String buyingrate8 = "";
        String buyingrate9 = "";


        int active = 0;

        frm_message mfrm = new frm_message("Saved Sucessfully");
       


        public frm_ap_mastersettings()
        {
            InitializeComponent();

         
            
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
               int enablechk = icomon.LoadProductPageFields(txt_rate1, txt_rate2, txt_rate3, txt_rate4, txt_rate5, txt_rate6, txt_rate7, txt_rate8, txt_rate9, txt_buy_rate1, txt_buy_rate2, txt_buy_rate3, txt_buy_rate4, txt_buy_rate5, txt_buy_rate6, txt_buy_rate7, txt_buy_rate8, txt_buy_rate9);

               if (enablechk == 1)
               {
                   sw_inactive.Value = true;
               }
               else
               {
                   sw_inactive.Value = false;
               }
            }
            catch
            {

            }
          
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
                ClearTextbox();

                sw_inactive.Value = false;
             
            }
            catch { }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                sellingrate1 = "";
                try
                {
                    sellingrate1 = txt_rate1.Text.Trim();
                }
                catch
                {
                    sellingrate1 = "";
                }

                sellingrate2 = "";
                try
                {
                    sellingrate2 = txt_rate2.Text.Trim();
                }
                catch
                {
                    sellingrate2 = "";
                }

                sellingrate3 = "";
                try
                {
                    sellingrate3 = txt_rate3.Text.Trim();
                }
                catch
                {
                    sellingrate3 = "";
                }

                sellingrate4 = "";
                try
                {
                    sellingrate4 = txt_rate4.Text.Trim();
                }
                catch
                {
                    sellingrate4 = "";
                }

                sellingrate5 = "";
                try
                {
                    sellingrate5 = txt_rate5.Text.Trim();
                }
                catch
                {
                    sellingrate5 = "";
                }

                sellingrate6 = "";
                try
                {
                    sellingrate6 = txt_rate6.Text.Trim();
                }
                catch
                {
                    sellingrate6 = "";
                }

                sellingrate7 = "";
                try
                {
                    sellingrate7 = txt_rate7.Text.Trim();
                }
                catch
                {
                    sellingrate7 = "";
                }

                sellingrate8 = "";
                try
                {
                    sellingrate8 = txt_rate8.Text.Trim();
                }
                catch
                {
                    sellingrate8 = "";
                }

                sellingrate9 = "";
                try
                {
                    sellingrate9 = txt_rate9.Text.Trim();
                }
                catch
                {
                    sellingrate9 = "";
                }

                //buyingrate
                buyingrate1 = "";
                try
                {
                    buyingrate1 = txt_buy_rate1.Text.Trim();
                }
                catch
                {
                    buyingrate1 = "";
                }

                buyingrate2 = "";
                try
                {
                    buyingrate2 = txt_buy_rate2.Text.Trim();
                }
                catch
                {
                    buyingrate2 = "";
                }

                buyingrate3 = "";
                try
                {
                    buyingrate3 = txt_buy_rate3.Text.Trim();
                }
                catch
                {
                    buyingrate3 = "";
                }

                buyingrate4 = "";
                try
                {
                    buyingrate4 = txt_buy_rate4.Text.Trim();
                }
                catch
                {
                    buyingrate4 = "";
                }

                buyingrate5 = "";
                try
                {
                    buyingrate5 = txt_buy_rate5.Text.Trim();
                }
                catch
                {
                    buyingrate5 = "";
                }

                buyingrate6 = "";
                try
                {
                    buyingrate6 = txt_buy_rate6.Text.Trim();
                }
                catch
                {
                    buyingrate6 = "";
                }

                buyingrate7 = "";
                try
                {
                    buyingrate7 = txt_buy_rate7.Text.Trim();
                }
                catch
                {
                    buyingrate7 = "";
                }

                buyingrate8 = "";
                try
                {
                    buyingrate8 = txt_buy_rate8.Text.Trim();
                }
                catch
                {
                    buyingrate8 = "";
                }

                buyingrate9 = "";
                try
                {
                    buyingrate9 = txt_buy_rate9.Text.Trim();
                }
                catch
                {
                    buyingrate9 = "";
                }


                active = 0;

                if (sw_inactive.Value == true)
                {
                    active = 1;
                }
                else
                {
                    active = 0;
                }

               // if (active == 1)
               // {
                int updchk = icomon.UpdateAPMasterSettings(sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, sellingrate6, sellingrate7, sellingrate8, sellingrate9, buyingrate1, buyingrate2, buyingrate3, buyingrate4, buyingrate5, buyingrate6, buyingrate7, buyingrate8, buyingrate9, active);

                    if (updchk == 1)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                    }
               // }
               
            }
            catch
            {

            }
           



        }





        private void ClearTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is TextBox)
                        (control as TextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);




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

       

    }



}
