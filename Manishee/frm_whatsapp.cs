
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_whatsapp : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();

        int masid = 0;

        int fvind = 0;

        frm_message mfrm = new frm_message("Saved Sucessfully");
        public frm_whatsapp()
        {
            InitializeComponent();

            
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            int active = 0;
            try
            {
                if (chk_active.Checked == true)
                {
                    active = 1;
                }
            }
            catch
            {
                active = 0;
            }

            if (txt_name.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Token", "Manishee");

                return;
            }
            if (txt_code.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Phone Id", "Manishee");

                return;
            }

            int whatsapptype = 1;

            bool savup = icomon.WhatsAppTableExistsorNot(txt_name.Text.Trim(), txt_code.Text.Trim(), com_vind.SelectedValue.ToString(), active, whatsapptype);

            if (savup == true)
            {
                mfrm.StartPosition = FormStartPosition.CenterScreen;
                mfrm.ShowDialog();

                Clear();
            }
            else
            {
                MessageBox.Show("Save Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void Clear()
        {
            try
            {
                ClearTextbox();
                ClearCombobox();
            }
            catch { }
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


        private void frm_whatsapp_Load(object sender, EventArgs e)
        {
            icomon.LoadVoucherType(com_vind);
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void LoadingMethod()
        {
            

            fvind = 0;
            try
            {

                fvind = int.Parse(com_vind.SelectedValue.ToString());
            }

            catch
            {
                fvind = 0;

            }

            int whatstype = 1;
            String loadtoken = "";
            String loadphoneid = "";
            try
            {

                DataTable dttokenid = icomon.GetWhatsAppDetailsAllToken(fvind, whatstype);

                if (dttokenid.Rows.Count > 0)
                {
                    loadtoken = dttokenid.Rows[0]["ftoken"].ToString();

                    loadphoneid = dttokenid.Rows[0]["fphonenumberid"].ToString();
                }
               
                DataTable dt = icomon.GetWhatsAppDetails(fvind, whatstype);

                if (dt.Rows.Count > 0)
                {

                    
                    
                        txt_name.Text = dt.Rows[0]["ftoken"].ToString();
                    

                   
                        txt_code.Text = dt.Rows[0]["fphonenumberid"].ToString();
                    


                    String factive = dt.Rows[0]["factive"].ToString();
                    if (factive == "1")
                    {
                        chk_active.Checked = true;
                    }
                    else
                    {
                        chk_active.Checked = false;
                    }
                }
                else
                {
                    txt_mid.Text = "";

                    txt_name.Text = loadtoken;

                    txt_code.Text = loadphoneid;

                    chk_active.Checked = true;
                }




            }
            catch { }

        }

        private void com_vind_Leave(object sender, EventArgs e)
        {
            LoadingMethod();
        }
    }
}
