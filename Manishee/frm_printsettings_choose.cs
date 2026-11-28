
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_printsettings_choose : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();

        int chkcnt = 0;

        String custable = "";
        String exttable = "";

        public static frm_printsettings_choose instance;

        string ptoken = "";
        string pphoneid = "";

        string pcc = "";

        string pmobile = "";

        String factive = "";

        int whatstype = 1;
        int emailtype = 1;

        String feactive = "";
        String feusername = "";

        String fepassword = "";

        String toemail = "";


        public String getcc = "";
        public String getmobile = "";
        public String getemail = "";

        public frm_printsettings_choose(int vindex, int finid, String vno, String customtable, String extratables)
        {
            InitializeComponent();
            instance = this;

            txt_vindex.Text =vindex.ToString();
            txt_finid.Text = finid.ToString();
            txt_vno.Text = vno;

            custable = customtable;
            exttable = extratables;
        }

        private void frm_printsettings_choose_Load(object sender, EventArgs e)
        {
            rbtn_printer.Checked = true;

            this.CenterToScreen();

            DataTable dt = icomon.GetWhatsAppDetails(int.Parse(txt_vindex.Text), whatstype);

            DataTable emaildt = icomon.GetEmailPrintSettingsDetails(int.Parse(txt_vindex.Text), emailtype);


            if (dt.Rows.Count > 0)
            {
                ptoken = dt.Rows[0]["ftoken"].ToString();

                pphoneid = dt.Rows[0]["fphonenumberid"].ToString();

                factive = dt.Rows[0]["factive"].ToString();


            }

            if (factive == "1")
            {
                grp_choose.Visible = true;
                lbl_mobile.Visible = true;
                txt_countrycode.Visible = true;
                txt_mobile.Visible = true;
                rbtn_email.Visible = false;
            }

            if (emaildt.Rows.Count > 0)
            {
                feusername = emaildt.Rows[0]["fusername"].ToString();

                fepassword = emaildt.Rows[0]["fpassword"].ToString();

                feactive = emaildt.Rows[0]["factive"].ToString();
            }

            if (feactive == "1")
            {
                if (factive != "1")
                {
                    grp_choose.Visible = true;
                    rbtn_whatsapp.Visible = false;
                    rbtn_email.Location = new Point(rbtn_whatsapp.Location.X, rbtn_whatsapp.Location.Y);
                    lbl_email.Location = new Point(lbl_mobile.Location.X, lbl_mobile.Location.Y);
                    txt_email.Location = new Point(txt_countrycode.Location.X, txt_countrycode.Location.Y);
                }
                rbtn_email.Visible = true;
                lbl_email.Visible = true;
                txt_email.Visible = true;
            }


                chkcnt = icomon.LoadFileName(cmb_filename, int.Parse(txt_vindex.Text));

            if (chkcnt == 0)//-1
            {
                this.Close();

                return;
            }
            else if (chkcnt == 1)
            {
                
               

                if ((factive != "1") && (feactive != "1"))
                {

                    btn_save.PerformClick();
                }


            }

            

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            int filetype = 0;
            try
            {
                filetype = int.Parse(cmb_filename.SelectedValue.ToString());
            }
            catch
            {
                filetype = 0;
            }

            int vtype = 0;
            try
            {
                vtype = int.Parse(txt_vindex.Text);
            }
            catch
            {
                vtype = 0;
           
            }



            pcc = "";
            try
            {
                pcc = txt_countrycode.Text.Trim();
            }
            catch
            {

            }

            pmobile = "";
            try
            {
                pmobile = txt_mobile.Text.Trim();
            }
            catch
            {

            }

            if (rbtn_whatsapp.Checked == true)
            {
                if((pcc== "") || (pmobile == ""))
                {
                    MessageBox.Show("Please Enter Country Code and Mobile No", "Manishee");

                    return;
                }
            }


            
            toemail = "";
            try
            {
                toemail = txt_email.Text.Trim();
            }
            catch
            {

            }

            if (rbtn_email.Checked == true)
            {
                if (toemail == "")
                {
                    MessageBox.Show("Please Enter EmailId", "Manishee");

                    return;
                }
            }


            if (vtype <= 0)
            {
                this.Close();

                return;
            }

            if (filetype <= 0)
            {
                this.Close();

                return;
            }

            int finid = 0;
            try
            {
                finid = int.Parse(txt_finid.Text);
            }
            catch
            {
                finid = 0;
            }
            DataTable chkfilefound = new DataTable();

            chkfilefound = icomon.GetFileFound(vtype, filetype);

            String chkfilename = "";
            try
            {
                chkfilename = chkfilefound.Rows[0]["ffilename"].ToString();
            }
            catch
            {
                chkfilename = "";
            }

            String chkovrfile = "";
            try
            {
                chkovrfile = chkfilefound.Rows[0]["foverall"].ToString();
            }
            catch
            {
                chkovrfile = "";
            }
            

            if (chkovrfile == "")
            {
                this.Close();

                return;
            }
            else
            {
                if (chkfilename == "")
                {
                    this.Close();

                    return;
                }

                Report report = new Report(chkfilename, chkovrfile, vtype, finid, txt_vno.Text.Trim(), custable, exttable);
                this.Hide();

                report.token = ptoken;
                report.phoneid = pphoneid;
                report.cc = pcc;
                report.mobile = pmobile;

                report.FromemailorUsername = feusername;

                report.password = fepassword;

                report.toemail = toemail;

                if (rbtn_whatsapp.Checked == true)
                {
                    report.whatsapporemailbutton = 1;

                    report.btn_send.Visible = true;

                    
                }
                else if (rbtn_email.Checked == true)
                {
                    report.whatsapporemailbutton = 2;

                    report.btn_send.Visible = true;

                    report.btn_send.Text = "Email";
                    
                }

                report.ShowDialog();

                if (report.cntchk == 0)
                {
                    if (chkcnt > 0)
                    {
                        this.Show();
                    }
                    else
                    {
                        this.Close();

                        return;
                    }
                }
                else
                {
                    this.Close();

                    return;         
                    
                }

                
            }
        }

        private void rbtn_printer_Click(object sender, EventArgs e)
        {
            if (rbtn_printer.Checked == true)
            {
                txt_countrycode.Enabled = false;

                txt_email.Enabled = false;

                txt_mobile.Enabled = false;
            }
        }

        private void rbtn_whatsapp_Click(object sender, EventArgs e)
        {
            if (rbtn_whatsapp.Checked == true)
            {
                txt_countrycode.Enabled = true;

                txt_email.Enabled = false;

                txt_mobile.Enabled = true;

                txt_countrycode.Text = getcc;

                txt_mobile.Text = getmobile;
            }
        }

        private void rbtn_email_Click(object sender, EventArgs e)
        {
            if (rbtn_email.Checked == true)
            {
                txt_countrycode.Enabled = false;

                txt_email.Enabled = true;

                txt_mobile.Enabled = false;

                txt_email.Text = getemail;
            }
        }
    }
}
