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
    public partial class frm_inventorysettings : Form
    {


        Inventorysettings setting = new InventorysettingsClass();
        ICommonFunctions icomon = new CommonFunctionClass();
       // GetFirstCompany getcompany = new GetFirstCompany();
       // GetRegistryValues getreg = new GetRegistryValues();
       // IAccountMaster iaccmas = new AccountMasterClass();
        

        String a= "";
       
        
       
        
        
        public frm_inventorysettings()
        {
            InitializeComponent();
        }


       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuiOSSwitch3_OnValueChange(object sender, EventArgs e)
        {

        }

        private void lbl_enablebatch_Click(object sender, EventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {

            String update = "";
            String   a = "";
            int fdisablestockcheck = 0;
            int fenablewarehousestock = 0;
            int fenableserialno = 0;
            int fenablebatch = 0;
            int fdisablexpirydate = 0;
            int fexipirymmdd = 0;
            int fshowalterunit = 0;





             a  = "";
            try
            {

               a  = txt_decimal.Text.ToString();

            }
            catch
            {
                a  = "";
            }

            if (txt_decimal.Text.Trim() == "")
            {
                MessageBox.Show("Enter Decimal", "Manishee - Inventorysetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_decimal.Focus();
                return;
            }


            //07092023
            int dec = 0;
            try
            {
                dec = int.Parse(txt_decimal.Text);
            }
            catch
            {
                dec = 0;
            }

            if (dec > 6)
            {

                MessageBox.Show("decimal cannot be exceed more than 6");
                return;

            }

            if (dec < 0)
            {

                MessageBox.Show("negative decimal value");
                return;

            }

            int decpoint = 0;
            try
            {
                decpoint = int.Parse(txt_decimal.Text);
            }
            catch
            {
                decpoint = -1;
            }

            if (decpoint == -1)
            {

                MessageBox.Show("Please enter valid decimal");

                return;

            }

            //07092023


          
            if (btn_disablestockcheck.Value == true)
            {
                fdisablestockcheck = 1;

            }
            else
            {
                fdisablestockcheck = 0;
            }


            if (btn_fenablewarehousestock.Value == true)
            {
                fenablewarehousestock = 1;

            }
            else
            {
                fenablewarehousestock = 0;
            }

            if (btn_fenableserialno.Value == true)
            {
                fenableserialno = 1;

            }
            else
            {
                fenableserialno = 0;
            }

            if (btn_fenablebatch.Value == true)
            {
                fenablebatch = 1;

            }
            else
            {
                fenablebatch = 0;
            }

            if (btn_fdisablexpirydate.Value == true)
            {
                fdisablexpirydate = 1;

            }
            else
            {
                fdisablexpirydate = 0;
            }

            if (btn_fexipirymmdd.Value == true)
            {
                fexipirymmdd = 1;

            }
            else
            {
                fexipirymmdd = 0;
            }

            if (btn_fshowalterunit.Value == true)
            {
                fshowalterunit = 1;

            }
            else
            {
                fshowalterunit = 0;
            }


          


            update = "update fl_inventorysettings set fdecimal="+a  +", fdisablestockcheck=" + fdisablestockcheck + " ,fenablewarehousestock=" + fenablewarehousestock + ",fenableserialno=" + fenableserialno + ",fenablebatch=" + fenablebatch + ",fdisablexpirydate=" + fdisablexpirydate + ",fexipirymmdd=" + fexipirymmdd + " ,fshowalterunit=" + fshowalterunit + "  where fmasterid=0";


                 bool updtflg = icomon.UpdateSettings(update);

            if (updtflg == true)
            {
                MessageBox.Show("Updated", "Manishee - InventorySettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //ClearTextbox();//ori07092023
                return;

                
                
            }

           
          

      
        }

        private void lbl_decimal_Click(object sender, EventArgs e)
        {

        }

        private void pnl_hd_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frm_inventorysettings_Load(object sender, EventArgs e)

           
        {


            String a = "";



            a = txt_decimal.Text.ToString();


            int fdisablestockcheck = icomon.Getinventorysetting("fdisablestockcheck");

           if (fdisablestockcheck == 1)
           {
               btn_disablestockcheck.Value = true;

           }

           else
           {
               btn_disablestockcheck.Value = false;
           }



           int fenablewarehousestock = icomon.Getinventorysetting("fenablewarehousestock");

           if (fenablewarehousestock == 1)
           {
               btn_fenablewarehousestock.Value = true;

           }

           else
           {
               btn_fenablewarehousestock.Value = false;
           }

           int fenableserialno = icomon.Getinventorysetting("fenableserialno");

           if (fenableserialno == 1)
           {
               btn_fenableserialno.Value = true;

           }

           else
           {
               btn_fenableserialno.Value = false;
           }

           int fenablebatch = icomon.Getinventorysetting("fenablebatch");

           if (fenablebatch == 1)
           {
               btn_fenablebatch.Value = true;

           }

           else
           {
               btn_fenablebatch.Value = false;
           }

           int fdisablexpirydate = icomon.Getinventorysetting("fdisablexpirydate");

           if (fdisablexpirydate == 1)
           {
               btn_fdisablexpirydate.Value = true;

           }

           else
           {
               btn_fdisablexpirydate.Value = false;
           }

           int fexipirymmdd = icomon.Getinventorysetting("fexipirymmdd");

           if (fexipirymmdd == 1)
           {
               btn_fexipirymmdd.Value = true;

           }

           else
           {
               btn_fexipirymmdd.Value = false;
           }

           int fshowalterunit = icomon.Getinventorysetting("fshowalterunit");

           if (fshowalterunit == 1)
           {
               btn_fshowalterunit.Value = true;

           }

           else
           {
               btn_fshowalterunit.Value = false;
           }


           int fdecimal = icomon.Getinventorysetting("fdecimal");
                   
            txt_decimal.Text = fdecimal.ToString();
           

           
           
           

        }

        private void txt_decimal_Leave(object sender, EventArgs e)
        {
            //07092023
            if (txt_decimal.Text != "")
            {
                int dec = 0;
                try
                {
                    dec = int.Parse(txt_decimal.Text);
                }
                catch
                {
                    dec = 0;
                }

                if (dec > 6)
                {

                    MessageBox.Show("decimal cannot be exceed more than 6");
                    return;

                }

                if (dec < 0)
                {

                    MessageBox.Show("negative decimal value");
                    return;

                }

                int decpoint = 0;
                try
                {
                    decpoint = int.Parse(txt_decimal.Text);
                }
                catch
                {
                    decpoint = -1;
                }

                if (decpoint == -1)
                {

                    MessageBox.Show("Please enter valid decimal");

                    return;

                }
            }
            //07092023



            /*if (Convert.ToInt32(txt_decimal.Text )>6) //07092023
            {

                MessageBox.Show("decimal cannot be exceed more than 6");
                    return;

            }*/

            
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

        private void txt_decimal_TextChanged(object sender, EventArgs e)
        {

        }
       

    }

}
