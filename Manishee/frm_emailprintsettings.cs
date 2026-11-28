
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Manishee
{
    public partial class frm_emailprintsettings : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();

        frm_message mfrm = new frm_message("Saved Sucessfully");

        int fvind = 0;

        public frm_emailprintsettings()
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
                MessageBox.Show("Please Enter Username", "Manishee");

                return;
            }
            if (txt_code.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Password", "Manishee");

                return;
            }

            int emailapptype = 1;

            bool savup = icomon.EmailPrintSettTableExistsorNot(txt_name.Text.Trim(), txt_code.Text.Trim(), com_vind.SelectedValue.ToString(), active, emailapptype, txt_googledrive.Text.Trim());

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

        private void frm_emailprintsettings_Load(object sender, EventArgs e)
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

            int emailtype = 1;

            String loadfusername = "";
            String loadfpassword = "";
            String loadgoogledrive = "";

            try
            {

                DataTable dttokenid = icomon.GetEmailPrintDetails(fvind, emailtype);

                if (dttokenid.Rows.Count > 0)
                {
                    loadfusername = dttokenid.Rows[0]["fusername"].ToString();

                    loadfpassword = dttokenid.Rows[0]["fpassword"].ToString();

                    loadgoogledrive= dttokenid.Rows[0]["fcol6"].ToString();
                }
               
                DataTable dt = icomon.GetEmailPrintSettingsDetails(fvind, emailtype);

                if (dt.Rows.Count > 0)
                {

                    txt_name.Text = dt.Rows[0]["fusername"].ToString();

                    txt_code.Text = dt.Rows[0]["fpassword"].ToString();


                    String factive = dt.Rows[0]["factive"].ToString();
                    if (factive == "1")
                    {
                        chk_active.Checked = true;
                    }
                    else
                    {
                        chk_active.Checked = false;
                    }

                    txt_googledrive.Text = dt.Rows[0]["fcol6"].ToString();

                }
                else
                {
                    txt_mid.Text = "";

                    txt_name.Text = loadfusername;

                    txt_code.Text = loadfpassword;

                    txt_googledrive.Text = loadgoogledrive;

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
