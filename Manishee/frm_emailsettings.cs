using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
namespace Manishee
{
    public partial class frm_emailsettings : Form
    {
         Iemailsettings dlist = new fl_emailsetting();
         Iemailtemplate dlisttem = new fl_emailtemplate();
        IUser iuser = new UserClass();
        public String user = "";

        public static string usernmepass="";
        frm_message mfrm = new frm_message("Saved Sucessfully");
        public frm_emailsettings()
        {
            InitializeComponent();
        }

        private void txt__TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_femaildpt_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_sendtestmail_Click(object sender, EventArgs e)
        {
           
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frm_emailsettings_Load(object sender, EventArgs e)
        {
            
                try
            {
                cmb_femaildpt.SelectedIndex = 0;

            }
            catch { }

                try
                {
                    cmb_fservertype.SelectedIndex = 0;

                }
                catch { }

        }

        private void cmb_fservertype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            
            
        }

        private void btn_get_Click(object sender, EventArgs e)
        {

           
            }
        public void clear()
        {
            ClearCombobox();
            ClearTextbox();
            ClearmaskedTextbox();
            
           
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

        private void ClearmaskedTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is MaskedTextBox)
                        (control as MaskedTextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);




        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            int femaildpt = 0;
            try
            {
                femaildpt = int.Parse(cmb_femaildpt.SelectedItem.ToString());
            }
            catch
            {
                femaildpt = 0; ;
            }

            int fservertype = 0;
            try
            {
                fservertype = int.Parse(cmb_fservertype.SelectedIndex.ToString());
            }
            catch
            {
                fservertype = 0;
            }
            string fincomingaddress = "";
            try
            {
                fincomingaddress = txt_fincomingads.Text;

            }
            catch
            {
                fincomingaddress = "";
            }

            string fincomingportno = " ";

            try
            {
                fincomingportno = txt_fincomingportno.Text;
            }
            catch
            {
                fincomingportno = "";
            }

            string foutgoingaddress = "";

            try
            {
                foutgoingaddress = txt_foutgoingaddress.Text;
            }
            catch
            {
                foutgoingaddress = "";
            }

            string foutgoingportno = "";
            try
            {
                foutgoingportno = txt_foutgoingportno.Text;

            }
            catch
            {
                foutgoingportno = "";
            }

            string fusername = "";

            try
            {
                fusername = txt_username.Text;
            }
            catch
            {
                fusername = "";
            }

            string fpassword = "";

            try
            {

               
                fpassword = txt_password.Text;
            }
            catch
            {
                fpassword = "";
            }
            user = frm_main.instance.usrid;
            int fmasterid = 0;
            if (fmasterid >= 0)
            {
                try
                {


                    int savclk = dlist.Insertfl_emailsettings(0, femaildpt, fservertype, fincomingaddress, fincomingportno, foutgoingaddress, foutgoingportno, fusername, fpassword);

                    if (savclk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        clear();
                        // gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee -Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }

        }

        private void btn_get_Click_1(object sender, EventArgs e)
        {
            int masterid = 0;
            try
            {
                masterid = int.Parse(txt_masterid.Text.ToString());
                if (masterid >= 0)
                {



                    dlist.Getfl_emailsettings(masterid, cmb_femaildpt, cmb_fservertype, txt_fincomingads, txt_fincomingportno, txt_foutgoingaddress, txt_foutgoingportno, txt_username, txt_password);
                }
            }
            catch { }
            
        }

        private void btn_sendtstmail_Click(object sender, EventArgs e)
        {
           string incomingads = txt_fincomingads.Text.Trim();
           string outgoingads = txt_foutgoingaddress.Text.Trim();
           string outgoingpono = txt_foutgoingportno.Text.Trim();
           string username = txt_username.Text.Trim();
           string password = txt_password.Text.Trim();

          

          usernmepass= dlist.email_settings(incomingads, outgoingads, outgoingpono, username, password);

           clear();

          // MessageBox.Show(usernmepass);
        }

        
        
        }
    }

