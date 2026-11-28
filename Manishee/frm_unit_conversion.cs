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
    public partial class frm_unit_conversion : Form
    {
        public static frm_unit_conversion instance;
        //public TextBox refname;
       
        

        ICommonFunctions icomon = new CommonFunctionClass();

        IProductMaster iprtmas = new ProductMasterClass();

        int baseunit = 0;
        int purchaseunit = 0;
        int saleunit = 0;

        public String query = "";

        //List<fl_customermastersetting> Setting;


      


        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");


        public frm_unit_conversion(String name,int bunit,int punit,int sunit)
        {
            InitializeComponent();

            instance = this;

            txt_productname.Text = name;

            baseunit = bunit;

            purchaseunit = punit;

            saleunit = sunit;

           
        }

      
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Unit Conversion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

           // icomon.LoadProduct(cmb_product);

            if (txt_productname.Text.Trim() != "")
            {
                iprtmas.LoadUnits(cmb_base_unit);
                iprtmas.LoadUnits(cmb_purchase_unit);
                iprtmas.LoadUnits(cmb_sale_unit);
                iprtmas.LoadUnits(cmb_conversion_unit1);
                iprtmas.LoadUnits(cmb_conversion_unit2);
                iprtmas.LoadUnits(cmb_conversion_unit3);


                cmb_base_unit.SelectedValue = baseunit;

                cmb_purchase_unit.SelectedValue = purchaseunit;

                cmb_sale_unit.SelectedValue = saleunit;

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

     
       

      
       

        private void Clear()
        {
            try
            {

                ClearCombobox();

                ClearTextbox();

               

            }
            catch { }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                int converunit1 = 0;
                try
                {
                    converunit1 = int.Parse(cmb_conversion_unit1.SelectedValue.ToString());
                }
                catch
                {
                    converunit1 = 0;
                }


                Double conunitvalue1 = 0;
                try
                {
                    conunitvalue1 = Double.Parse(txt_cu_value1.Text);
                }
                catch
                {
                    conunitvalue1 = 0;
                }


                int converunit2 = 0;
                try
                {
                    converunit2 = int.Parse(cmb_conversion_unit2.SelectedValue.ToString());
                }
                catch
                {
                    converunit2 = 0;
                }


                Double conunitvalue2 = 0;
                try
                {
                    conunitvalue2 = Double.Parse(txt_cu_value2.Text);
                }
                catch
                {
                    conunitvalue2 = 0;
                }

                int converunit3 = 0;
                try
                {
                    converunit3 = int.Parse(cmb_conversion_unit3.SelectedValue.ToString());
                }
                catch
                {
                    converunit3 = 0;
                }

                Double conunitvalue3 = 0;
                try
                {
                    conunitvalue3 = Double.Parse(txt_cu_value3.Text);
                }
                catch
                {
                    conunitvalue3 = 0;
                }


               // frm_product_master productmaster = new frm_product_master();

                this.Hide();

                //productmaster.txt_updatequery.Text = conunitvalue3.ToString();

                int convdecimal=2;

                query = "Update fl_unitconversion set fbaseunit=" + baseunit + ",fpurchaseunit=" + purchaseunit + ",fsalesunit=" + saleunit + ",fconvunit1=" + converunit1 + ",fconvunit1rate=" + conunitvalue1 + ",fconvunit1decimal=" + convdecimal + ",fconvunit2=" + converunit2 + ",fconvunit2rate=" + conunitvalue2 + ",fconvunit2decimal=" + convdecimal + ",fconvunit3=" + converunit3 + ",fconvunit3rate=" + conunitvalue3 + ",fconvunit3decimal=" + convdecimal + "";

                this.Close();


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
       
     
      

      

       
      

      
        private void btn_clear_Click(object sender, EventArgs e)
        {
         


           Clear();

        }

  
      

      

       

        private void frm_account_master_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

       
        private void cmb_product_Leave(object sender, EventArgs e)
        {
           
           
        }

        private void txt_cu_value1_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimalForUnitConversion(txt_cu_value1.Text, txt_cu_value1);
        }

        private void txt_cu_value2_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimalForUnitConversion(txt_cu_value2.Text, txt_cu_value2);
        }

        private void txt_cu_value3_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimalForUnitConversion(txt_cu_value3.Text, txt_cu_value3);
        }

      
       

      
      

       

       



    }



}
