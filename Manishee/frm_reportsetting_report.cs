// Initial version Created By : Vijayalakshmi
// Initial version Creattion Date :
// Last version Created By : Vijayalakshmi
// Last version Creattion Date :16-11-2023
//************************Bug detail**********************
//Bug No                    Bug Detail
//0                         //16-11-2023
//1                         //22-12-2023   irportvchcoumn rowcount error







using Microsoft.Reporting.Map.WebForms.BingMaps;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

//using Microsoft.Office.Interop.Excel;




namespace Manishee
{
    public partial class frm_reportsetting_report : Form
    {
        bool next = false;
        bool pre = false;
        Ireportsetting_report repsetting = new fl_reportsettingreport();
        ICommonFunctions icommon = new CommonFunctionClass();
        Ireportchcolumn repvch = new fl_reportvchcolumn();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        frm_message mfrmu1 = new frm_message("Export Sucessfully");
        Connection connget = new Connection();
        public SqlConnection con;
        public static frm_reportsetting_report instancereport;
        Form reportViewer1;
        string findte = "";
        string stringBeforeChar = "";
        string stringAfterChar = "";
        string stringBeforeChar1 = "";
        string stringAfterChar1 = "";
        string col = "";
        string query = "";
        string samquery="";
        string orderby = "";
        int upid = 0;
        //string monthwise = "";
        //string weekwise = "";
        List<RadioButton> rdbtn=new List<RadioButton>();
        List<ComboBox> cmbx = new List<ComboBox>();
        List<int> width = new List<int>();
        List<string> colname = new List<string>();
        List<string> listcol = new List<string>();
        List<string> listcol1 = new List<string>();
        List<string> listsrnfoot = new List<string>();
        List<string> dgvlist = new List<string>();
        List<string> dgvdttype = new List<string>();
        //private Point _Offset = Point.Empty;
        string comb = "";
        int flag = 0;
        int a = 0;
        string rbtn = "";
        string columnName = "";
        string vchwise = "";
        string col2="";
        string col3 = "";
        string col4 = "";
        int flg = 0;
        string voucherflg = "";
        List<string> listcolstr = new List<string>();
        int exportflg = 0;
       int rptflg=0;
       string mquery = "";

       string specificcolumn = "";

       String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";

       string SINO = "";
      
       public int cntchk = 0;

       string clickCount = "0";
       int vtype = 0;
       int finyid = 0;
       String vno = "";
       String filename = "";
       String ovrfile = "";

       String customtable = "";
       String extratables = "";
       string customheaderquery = "";
       string extrabodyquery = "";

       string datewise = "";
       public string setqury = "";
       string settingqury = "";
       string settingquery = "";
       string queryflag = "0";
       string pronetamount = "";
       double roff = 0;
       double netant = 0;
       int bid = 0;
       int bidinx = 0;
       int currentrow = 0;

       int refreshflag = 0;


        GetRegistryValues getreg = new GetRegistryValues();

        private FormScalerForm _scaler;


        public frm_reportsetting_report(Label findt,string x,string mainqury)
        {
            InitializeComponent();
         
           // this.MaximizeBox = false;
           // this.MinimizeBox = false;
          
            voucherflg = x;

            vtype = Convert.ToInt32(voucherflg);
            findte = findt.Text;
            settingqury = mainqury;

            string todt = findte.Substring(findte.IndexOf("-") + 1);
            string todt1 = todt.Substring(todt.IndexOf(" ") + 1);
            stringAfterChar1 = todt1.Substring(todt1.IndexOf("(") + 1);

            stringBeforeChar1 = stringAfterChar1.Substring(0, stringAfterChar1.IndexOf(")"));

            string stringAfterChar = findte.Substring(findte.IndexOf("(") + 1);
           

            stringBeforeChar = stringAfterChar.Substring(0, stringAfterChar.IndexOf(")"));


            //lbl_setting.Click += lbl_setting_Click;

            //this.AutoScaleMode = AutoScaleMode.None;

            // Prevent extremely small Form.
            //this.MinimumSize =
                //new Size(900, 600);

            // Start maximized.
            this.WindowState = FormWindowState.Maximized;

            // Start automatic scaling.
           // _scaler =
               // new FormScalerForm(this);
        }
         
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frm_reportsetting_report_Load(object sender, EventArgs e)
        {

            if (frm_main.instance.lbl_uname.Text == "Administrator")
            {
                String servertype = getreg.GetRegistryName("ServerType");

                if (servertype == "Server")
                {
                    lbl_setting.Visible = true;
                }
            }

                Rectangle bounds = this.Bounds;
            int formWidth = bounds.Width;
            int formHeight = bounds.Height;


            this.MaximumSize = new Size(formWidth, formHeight);
            this.MinimumSize = new Size(formHeight, formHeight);

            /*int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            MessageBox.Show(screenWidth.ToString() + "" + screenHeight.ToString());*/
           

          string  dgvcnt = icommon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");
          string  accst = icommon.GetString(transaction_salesinvoicesettings, vtype, "fdgvsettings");


            if (dgvcnt == "" || accst == "")
            {
               

                MessageBox.Show("Please Select Transaction Setting", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }
            /*string screenWidth = Screen.PrimaryScreen.Bounds.Width.ToString();
            string screenHeight = Screen.PrimaryScreen.Bounds.Height.ToString();
           string msg = ("Resolution: " + screenWidth + "x  " + screenHeight);

           //MessageBox.Show(msg);

          


           this.MaximizeBox = false;*/
            //setqury = frm_setting_reportform.instancereport.maincolqury;
            //MessageBox.Show(setqury);
            try
            {



                if (Convert.ToInt32(voucherflg) >= 3000 && Convert.ToInt32(voucherflg) <= 3100)
                {

                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 1 && Convert.ToInt32(voucherflg) < 101)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 101 && Convert.ToInt32(voucherflg) < 201)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    this.Text = lbl_report.Text;
                }

                else if (Convert.ToInt32(voucherflg) >= 3101 && Convert.ToInt32(voucherflg) < 3201)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    // this.Text = lbl_report.Text;
                }

                else if (Convert.ToInt32(voucherflg) >= 201 && Convert.ToInt32(voucherflg) < 301)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";


                    LocationControl1();

                    

                }

                else if (Convert.ToInt32(voucherflg) >= 301 && Convert.ToInt32(voucherflg) < 401)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    LocationControl1();
                }

                else if (Convert.ToInt32(voucherflg) >= 1001 && Convert.ToInt32(voucherflg) < 1101)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    LocationControl1();
                }

                else if (Convert.ToInt32(voucherflg) >= 3201 && Convert.ToInt32(voucherflg) < 3301)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 3301 && Convert.ToInt32(voucherflg) < 3401)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 3401 && Convert.ToInt32(voucherflg) < 3501)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 3501 && Convert.ToInt32(voucherflg) < 3601)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 4001 && Convert.ToInt32(voucherflg) < 4101)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 501 && Convert.ToInt32(voucherflg) < 601)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 601 && Convert.ToInt32(voucherflg) < 701)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }
                else if (Convert.ToInt32(voucherflg) >= 901 && Convert.ToInt32(voucherflg) < 1001)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";
                    //this.Text = lbl_report.Text;
                }

                else if (Convert.ToInt32(voucherflg) >= 3901 && Convert.ToInt32(voucherflg) < 4001)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    LocationContro2();
                }

                else if (Convert.ToInt32(voucherflg) >= 801 && Convert.ToInt32(voucherflg) < 901)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    LocationContro2();
                }

                else if (Convert.ToInt32(voucherflg) >= 701 && Convert.ToInt32(voucherflg) < 801)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    lbl_account.Text = "Cast/Bank";
                    lbl_Account2.Text = "Account";

                    LocationContro2();
                }


                else if (Convert.ToInt32(voucherflg) >= 3801 && Convert.ToInt32(voucherflg) < 3901)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    lbl_account.Text = "Cast/Bank";
                    lbl_Account2.Text = "Account";

                    LocationContro2();

                    
                }
                else if (Convert.ToInt32(voucherflg) >= 3701 && Convert.ToInt32(voucherflg) < 3801)
                {
                    string formname = repsetting.formname(Convert.ToInt32(voucherflg));
                    lbl_report.Text = formname + " Report";

                    lbl_account.Text = "Cast/Bank";
                    lbl_Account2.Text = "Account";

                    LocationContro2();
                }



                this.Text = lbl_report.Text;
                //repsetting.viewquery(voucherflg);

                //this.MaximizeBox = false;


                



                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                DateTime date1 = DateTime.Parse(stringBeforeChar);
                dtime2 = dt_todate.Value.Date;
                if (date1 >= dtime2)
                {
                    dt_frmdt.Enabled = false;
                    dt_todate.Enabled = false;
                    MessageBox.Show("From date is greater than Todate", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                /*
                //2026//
                if (Convert.ToInt32(voucherflg) == 701 || Convert.ToInt32(voucherflg) == 3701 || Convert.ToInt32(voucherflg) == 3801 || Convert.ToInt32(voucherflg) == 3901 || Convert.ToInt32(voucherflg) == 801)
                {
                    cmb_fprodid1.Hide();
                    cmb_fwarehouse1.Hide();
                    lbl_Productname.Hide();
                    lbl_Warehouse.Hide();
                    cmb_fprodid1.Visible = false;
                    cmb_fwarehouse1.Visible = false;
                    lbl_Productname.Visible = false;
                    lbl_Warehouse.Visible = false;
                    cmb_fcostcenter1.Location = cmb_fprodid1.Location;
                    //cmb_fprodid1.Show();
                    lbl_costcenter.Location = lbl_Productname.Location;
                    //lbl_Productname.Show();
                }
                //2026//
                */


                if (Convert.ToInt32(voucherflg) == 701 || Convert.ToInt32(voucherflg) == 3000 || Convert.ToInt32(voucherflg) == 1 || Convert.ToInt32(voucherflg) == 101 || Convert.ToInt32(voucherflg) == 3101 || Convert.ToInt32(voucherflg) == 301 || Convert.ToInt32(voucherflg) == 1001 || Convert.ToInt32(voucherflg) == 3201 || Convert.ToInt32(voucherflg) == 3301 || Convert.ToInt32(voucherflg) == 3401 || Convert.ToInt32(voucherflg) == 901 || Convert.ToInt32(voucherflg) == 3501 || Convert.ToInt32(voucherflg) == 501 || Convert.ToInt32(voucherflg) == 601 || Convert.ToInt32(voucherflg) == 701 || Convert.ToInt32(voucherflg) == 3701 || Convert.ToInt32(voucherflg) == 3801 || Convert.ToInt32(voucherflg) == 3901 || Convert.ToInt32(voucherflg) == 4001 || Convert.ToInt32(voucherflg) == 801)
                {
                    cmb_dtformat.SelectedIndex = 2;
                }
                else
                {
                    cmb_dtformat.SelectedIndex = 0;
                }


                int count = dgv_rpt.Rows.Count;
                cmb_salpur.Hide();
                int a = 0;
                

                cmb_salpur.SelectedIndex = 1;
                

                repsetting.Accmas(cmb_fdebitacc1, voucherflg);

                repsetting.creditacc(cmb_fcreditacc1, voucherflg);
                repsetting.costcen(cmb_fcostcenter1, voucherflg);
                repsetting.prodnme(cmb_fprodid1, voucherflg);
                repsetting.warhouse(cmb_fwarehouse1, voucherflg);


                redbtn_voucherwise.Checked = true;


                /*
                //2026//
                repsetting.getcolumnname(dgv_rpt, voucherflg);
                //2026//
                */

                //btn_submit.PerformClick();
                /*
                //2026//
                querycrete();
                //2026//
                */


                /*
                //2026//
                dgv_rpt.Columns[0].Visible = false;


                
                dgv_repsetting.Columns[0].Width = 60;

                

                repsetting.dtpe(dgv_rpt);




                

                refreshreport();

                //2026//
                */

                /*
                //2026//
                querycrete();
                //2026//
                */


            }
            catch
            {
               
                MessageBox.Show("catch no.1.error", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


           

           
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            pictureBoxLoading.Visible = true;
            pictureBoxLoading.BringToFront();
            this.Cursor = Cursors.WaitCursor;

            System.Windows.Forms.Application.DoEvents();


            try
            {
                querycrete();
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }

            


         }




        public void querycrete()
           {
            String chksuspend = "";
            if (chk_suspend.Checked == true)
            {
                chksuspend = ",'Approved','transaction import'";
            }
            else
            {
                chksuspend = ",'Suspended','transaction import'";
            }

            settingquery = "";
            string condition = "";
            mquery = "";
            comb = "";
            string stringAfter = "";
            cmbx.Clear();
            // dgv_repsetting.Refresh();
            // this.Refresh();
            // this.Refresh();
            col = "";
            col3 = "";
            col2 = "";
            col4 = "";
            string dunme = "";
            string conme = "";
            string type = "";
            query = "";
            samquery = "";
            customheaderquery = "";
            extrabodyquery = "";
            //start     
            datewise = "";
        string   dgvcnt = icommon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");
        string   accst = icommon.GetString(transaction_salesinvoicesettings, vtype, "fdgvsettings");


           
           
                int cnt = int.Parse(dgvcnt);
            int extraflag = 0;

            int extracount = 0;

            String extraquery = "";

            for (int i = 0; i <= cnt; i++)
            {
                String ffieldname = "";

                String fdbname = "";

                String fieldtypes = "";

                String view = "";

                ffieldname = icommon.Settingvalue(accst, "Fieldname" + (i + 1) + "=");

                fdbname = icommon.Settingvalue(accst, "DBname" + (i + 1) + "=");

                fieldtypes = icommon.Settingvalue(accst, "fieldtypes" + (i + 1) + "=");

                view = icommon.Settingvalue(accst, "view" + (i + 1) + "=");

                String fextra = icommon.SettingValueForFieldType("fextra", fdbname);
                if (fextra != "")
                {
                    extraflag = 1;

                    String comma = ",";
                    //if (fextra == "15")
                    //{
                    //    comma = "";
                    //}
                    //else
                    //{
                    //    comma = ",";
                    //}

                    //if (view != "Hidden")
                    //{

                    if (fieldtypes == "" || fieldtypes == "Text" || fieldtypes == "Multiline Text")
                    {
                        if (extracount == 0)
                        {
                            extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                        }
                        else
                        {
                            extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                        }

                        extracount = extracount + 1;
                    }
                    else if (fieldtypes == "Date" || fieldtypes == "Masked Date")
                    {
                        if (extracount == 0)
                        {
                            extraquery = extraquery + "(case when (Convert(Varchar,fextra" + fextra + ",103)='01/01/1950' or Convert(Varchar,fextra" + fextra + ",103)='01/01/1900') then '' else Convert(Varchar,fextra" + fextra + ",103) end) as fextra" + fextra + "";
                        }
                        else
                        {
                            extraquery = extraquery + "" + comma + "(case when (Convert(Varchar,fextra" + fextra + ",103)='01/01/1950' or Convert(Varchar,fextra" + fextra + ",103)='01/01/1900') then '' else Convert(Varchar,fextra" + fextra + ",103) end) as fextra" + fextra + "";
                        }
                        extracount = extracount + 1;
                    }
                    else if (fieldtypes == "Combobox")
                    {
                        if (extracount == 0)
                        {
                            extraquery = extraquery + "(select fname from fl_customdgvcomboboxvoucher where fmasterid=fextra" + fextra + ") as fextra" + fextra + "";
                        }
                        else
                        {
                            extraquery = extraquery + "" + comma + "(select fname from fl_customdgvcomboboxvoucher where fmasterid=fextra" + fextra + ") as fextra" + fextra + "";
                        }

                        extracount = extracount + 1;
                    }
                    else if (fieldtypes == "Decimal")
                    {
                        if (extracount == 0)
                        {
                            extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                        }
                        else
                        {
                            extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                        }

                        extracount = extracount + 1;
                    }
                    else if (fieldtypes == "Number")
                    {
                        if (extracount == 0)
                        {
                            extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                        }
                        else
                        {
                            extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                        }

                        extracount = extracount + 1;

                    }
                    //}
                }
            }

            //if (extraflag == 1)
            //{
            if (extraquery == "")
            {
                extraquery = "select feid from " + extratables + "";
            }
            else
            {
                extraquery = "select feid," + extraquery + " from " + extratables + "";
            }

            //}

            String cusqry = "";
            String customquery = "";
            for (int i = 0; i <= 29; i++)
            {
                String comma = ",";
                if (i == 29)
                {
                    comma = "";
                }
                cusqry = cusqry + "fcustom" + (i + 1) + "dtype" + comma + "";
            }

            DataTable dtcustom = new DataTable();
            //MessageBox.Show(cusqry);

            dtcustom = icommon.GetPrintSettingCustom(cusqry, vtype, transaction_salesinvoicesettings);

            for (int i = 0; i <= 29; i++)
            {
                String fcusdtype = "";
                try
                {
                    fcusdtype = dtcustom.Rows[0]["fcustom" + (i + 1) + "dtype"].ToString();
                }
                catch
                {
                    fcusdtype = "";
                }

                if (fcusdtype == "")
                {
                    customquery = "";

                    break;
                }
                else
                {
                    String comma = ",";
                    //if (i == 29)
                    //{
                    //    comma = "";
                    //}
                    //customquery = customquery + "fcustom" + (i + 1) + "" + comma + "";

                    if (fcusdtype == "Text" || fcusdtype == "Multiline Text")
                    {
                        if (i == 0)
                        {
                            customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }
                        else
                        {
                            customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }


                    }
                    else if (fcusdtype == "Date" || fcusdtype == "Masked Date")
                    {
                        if (i == 0)
                        {
                            customquery = customquery + "(case when (Convert(Varchar,fcustom" + (i + 1) + ",103)='01/01/1950' or Convert(Varchar,fcustom" + (i + 1) + ",103)='01/01/1900') then '' else Convert(Varchar,fcustom" + (i + 1) + ",103) end) as fcustom" + (i + 1) + "";
                        }
                        else
                        {
                            customquery = customquery + "" + comma + "(case when (Convert(Varchar,fcustom" + (i + 1) + ",103)='01/01/1950' or Convert(Varchar,fcustom" + (i + 1) + ",103)='01/01/1900') then '' else Convert(Varchar,fcustom" + (i + 1) + ",103) end) as fcustom" + (i + 1) + "";
                        }

                    }
                    else if (fcusdtype == "Combobox")
                    {
                        if (i == 0)
                        {
                            customquery = customquery + "(select fname from fl_customcomboboxvoucher where fmasterid=fcustom" + (i + 1) + ") as fcustom" + (i + 1) + "";
                        }
                        else
                        {
                            customquery = customquery + "" + comma + "(select fname from fl_customcomboboxvoucher where fmasterid=fcustom" + (i + 1) + ") as fcustom" + (i + 1) + "";
                        }


                    }
                    else if (fcusdtype == "Decimal")
                    {
                        if (i == 0)
                        {
                            customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }
                        else
                        {
                            customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }


                    }
                    else if (fcusdtype == "Number")
                    {
                        if (i == 0)
                        {
                            customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }
                        else
                        {
                            customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                        }



                    }
                }
            }
            //end


            customheaderquery = "(select fcustomid as fcustomid," + customquery + " from fl_customheader" + vtype + ")";
            //MessageBox.Show(customquery);

            extrabodyquery = "( " + extraquery + " fl_extrabody" + vtype + ")";
            //MessageBox.Show(extraquery);


         
            string netamount = "";
            pronetamount = "";
            for (int i = 0; i <= cnt; i++)
            {
                String ffieldname = "";

                String fdbname = "";

                String fieldtypes = "";

                String view = "";
                string addtonet = "";
                addtonet = icommon.Settingvalue(accst, "addtonet" + (i + 1) + "=");
                if (addtonet == "Yes")
                {
                   // ffieldname = icommon.Settingvalue(accst, "Fieldname" + (i + 1) + "=");

                    fdbname = icommon.Settingvalue(accst, "DBname" + (i + 1) + "=");

                    fieldtypes = icommon.Settingvalue(accst, "fieldtypes" + (i + 1) + "=");
                    //fpackingval,ffrieightval,fbeforetaxval0,fbeforetaxval1,fbeforetaxval2,fbeforetaxval3,fbeforetaxval4,fbeforetaxval5,fbeforetaxval6,fbeforetaxval7,fbeforetaxval8,fbeforetaxval9
                    //fbeforetaxval10,fbeforetaxval11,fbeforetaxval12,fbeforetaxval13,fbeforetaxval14,fbeforetaxval15,fbeforetaxval16,fbeforetaxval17,fbeforetaxval18,fbeforetaxval19,fbeforetaxval20
                    //ftaxableval,fcgstval,fsgstval,figstval,fcessval,ftaxval1,ftaxval2,ftaxval3,ftaxval4,
                   // view = icommon.Settingvalue(accst, "view" + (i + 1) + "=");
                    if (fdbname=="fgross" ||fdbname == "fdisval" || fdbname == "fdisvalueval" || fdbname == "fpackingval" || fdbname == "ffrieightval" || fdbname == "fbeforetaxval0" || fdbname == "fbeforetaxval1" || fdbname == "fbeforetaxval2" || fdbname == "fbeforetaxval3" || fdbname == "fbeforetaxval4" || fdbname == "fbeforetaxval5" || fdbname == "fbeforetaxval6" || fdbname == "fbeforetaxval7" || fdbname == "fbeforetaxval8" || fdbname == "fbeforetaxval9" || fdbname == "fbeforetaxval10" || fdbname == "fbeforetaxval11" || fdbname == "fbeforetaxval12" || fdbname == "fbeforetaxval13" || fdbname == "fbeforetaxval14"
                         || fdbname == "fbeforetaxval15" || fdbname == "fbeforetaxval16" || fdbname == "fbeforetaxval17" || fdbname == "fbeforetaxval18" || fdbname == "fbeforetaxval19" || fdbname == "fbeforetaxval20"  ||  fdbname == "fcgstval" || fdbname == "fsgstval" || fdbname == "figstval" || fdbname == "fcessval" || fdbname == "ftaxval1" || fdbname == "ftaxval2" || fdbname == "ftaxval3" || fdbname == "ftaxval4" || fdbname == "ftaxval5" || fdbname == "ftaxval6" || fdbname == "ftaxval7"
                        || fdbname == "ftaxval8" || fdbname == "ftaxval9" || fdbname == "ftaxval10" || fdbname == "faftertaxval1" || fdbname == "faftertaxval2" || fdbname == "faftertaxval3" || fdbname == "faftertaxval4" || fdbname == "faftertaxval5" || fdbname == "faftertaxval6" || fdbname == "faftertaxval7" || fdbname == "faftertaxval8" || fdbname == "faftertaxval9" || fdbname == "faftertaxval10" || fdbname == "faftertaxval11" || fdbname == "faftertaxval12" || fdbname == "faftertaxval13" || fdbname == "faftertaxval14" || fdbname == "faftertaxval15")
                    {
                      
                        pronetamount += fdbname + "+";
                    }
   
                }

               
            }
            pronetamount = pronetamount.TrimEnd('+');

          
            //MessageBox.Show(pronetamount);
            //save();
            /*if (radbtn_summary.Checked == true)
            {
                cmb_fdebitacc1.SelectedValue = 0;
                cmb_fprodid1.SelectedValue = 0;
                cmb_fcreditacc1.SelectedValue = 0;
                cmb_fcostcenter1.SelectedValue = 0;
                cmb_fwarehouse1.SelectedValue = 0;
            }
            if (redbtn_voucherwise.Checked == true)
            {
                //cmb_fdebitacc1.SelectedValue = 0;
                cmb_fprodid1.SelectedValue = 0;
                cmb_fcreditacc1.SelectedValue = 0;
                cmb_fcostcenter1.SelectedValue = 0;
                cmb_fwarehouse1.SelectedValue = 0;
            }*/
           /* if (radbtn_summary.Checked == true)
            {
                if (cmb_fdebitacc1.SelectedValue.ToString() != "0")
                {
                    // MessageBox.Show(cmb_Dfdebitacc1.SelectedValue.ToString());

                    cmbx.Add(cmb_fdebitacc1);

                }
                if (cmb_fcreditacc1.SelectedValue.ToString() != "0")
                {
                    // MessageBox.Show(cmb_Dfdebitacc1.SelectedValue.ToString());

                    cmbx.Add(cmb_fcreditacc1);

                }

                if (cmb_fcostcenter1.SelectedValue.ToString() != "0")
                {

                    cmbx.Add(cmb_fcostcenter1);
                }

                if (cmb_fprodid1.SelectedValue.ToString() != "0")
                {
                    cmbx.Add(cmb_fprodid1);
                }

                if (cmb_fwarehouse1.SelectedValue.ToString() != "0")
                {
                    cmbx.Add(cmb_fwarehouse1);
                }

                //MessageBox.Show(col);



            }*/

            
                //cmb_salpur.SelectedIndex = 1;
            if (cmb_fdebitacc1.SelectedIndex > 0)
                {

                    stringAfter = "";
                    // if (cmb_filter.SelectedItem == "where"  || cmb_filter.SelectedItem == null || cmb_filter.SelectedItem == "group by" || cmb_filter.SelectedItem == "order by")
                   
                        condition = "";
                        comb = "";
                        string cmb = "cmb_fdebitacc1";
                        stringAfter = cmb.Substring(cmb.IndexOf("_") + 1);



                        //string wmid = cmb_fdebitacc1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                        string wmid = cmb_fdebitacc1.SelectedValue.ToString();
                        if (wmid != "")
                        {
                            DataTable table = new DataTable();




                            table.Clear();

                            table = icommon.LoadChainGroupForReport(wmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                            int co = table.Rows.Count;
                            DataRow row = table.Rows[0];
                            string s = row["fMasterId"].ToString();

                            if (s != "")
                            {
                                string[] separatorss = { "," };
                                String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int fs = strlistt.Count();

                                for (int c = 0; c < fs; c++)
                                {
                                    condition += stringAfter + " = " + strlistt[c].ToString() + " OR ";
                                }

                                condition = condition.Substring(0, condition.LastIndexOf(" OR "));
                                comb = condition;

                            }
                            else if (s == "")
                            {
                                condition = "";
                                comb = condition;
                            }


                        }


                    
                    
                }


            else if (cmb_fcreditacc1.SelectedIndex > 0)
                {
                    //"cmb_fcreditacc1"
                    
                        condition = "";
                        comb = "";
                        string cmb = "cmb_fcreditacc1";
                        stringAfter = cmb.Substring(cmb.IndexOf("_") + 1);



                        //string wmid = cmb_fcreditacc1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                        string wmid = cmb_fcreditacc1.SelectedValue.ToString();
                        if (wmid != "")
                        {
                            DataTable table = new DataTable();




                            table.Clear();

                            table = icommon.LoadChainGroupForReport(wmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                            int co = table.Rows.Count;
                            DataRow row = table.Rows[0];
                            string s = row["fMasterId"].ToString();

                            if (s != "")
                            {
                                string[] separatorss = { "," };
                                String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int fs = strlistt.Count();

                                for (int c = 0; c < fs; c++)
                                {
                                    condition += stringAfter + " = " + strlistt[c].ToString() + " OR ";
                                }

                                condition = condition.Substring(0, condition.LastIndexOf(" OR "));
                                comb = condition;

                            }
                            else if (s == "")
                            {
                                condition = "";
                                comb = condition;
                            }


                        }


                    
                    
                }


            else if (cmb_fprodid1.SelectedIndex > 0)
                {

                   
                        condition = "";
                        comb = "";
                        string cmb = "cmb_fprodid1";
                        stringAfter = cmb.Substring(cmb.IndexOf("_") + 1);



                        //string wmid = cmb_fprodid1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                        string wmid = cmb_fprodid1.SelectedValue.ToString();
                        if (wmid != "")
                        {
                            DataTable table = new DataTable();




                            table.Clear();

                            table = icommon.LoadChainGroupForReport(wmid, "flview_productmaster", "fl_productmaster", "ProductSearch");

                            int co = table.Rows.Count;
                            DataRow row = table.Rows[0];
                            string s = row["fMasterId"].ToString();

                            if (s != "")
                            {
                                string[] separatorss = { "," };
                                String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int fs = strlistt.Count();

                                for (int c = 0; c < fs; c++)
                                {
                                    condition += stringAfter + " = " + strlistt[c].ToString();
                                }


                                //condition = condition.Substring(0, condition.LastIndexOf(" or "));
                                comb = condition;
                            }
                            else if (s == "")
                            {

                                condition = "";
                                comb = condition;
                            }
                        }

                    





                }


            else if (cmb_fcostcenter1.SelectedIndex > 0)
                {


                   
                        condition = "";
                        comb = "";
                        string cmb = "cmb_fcostcenter1";
                        stringAfter = cmb.Substring(cmb.IndexOf("_") + 1);



                        //string wmid = cmb_fcostcenter1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                        string wmid = cmb_fcostcenter1.SelectedValue.ToString();
                        if (wmid != "")
                        {
                            DataTable table = new DataTable();




                            table.Clear();

                            table = icommon.LoadChainGroupForReport(wmid, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");

                            int co = table.Rows.Count;
                            DataRow row = table.Rows[0];
                            string s = row["fMasterId"].ToString();

                            if (s != "")
                            {
                                string[] separatorss = { "," };
                                String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int fs = strlistt.Count();

                                for (int c = 0; c < fs; c++)
                                {
                                    condition += stringAfter + " = " + strlistt[c].ToString() + " or ";
                                }

                                condition = condition.Substring(0, condition.LastIndexOf(" or "));
                                comb = condition;
                            }

                            else if (s == "")
                            {
                                condition = "";
                                comb = condition;
                            }
                        }
                    
                    


                }
            else if (cmb_fwarehouse1.SelectedIndex > 0)
                {




                    
                        condition = "";
                        comb = "";
                        string cmb = "cmb_fwarehouse1";
                        stringAfter = cmb.Substring(cmb.IndexOf("_") + 1);



                        //string wmid = cmb_fwarehouse1.SelectedIndex.ToString();
                        //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                        string wmid = cmb_fwarehouse1.SelectedValue.ToString();
                        if (wmid != "")
                        {
                            DataTable table = new DataTable();




                            table.Clear();

                            table = icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");

                            int co = table.Rows.Count;
                            DataRow row = table.Rows[0];
                            string s = row["fMasterId"].ToString();

                            if (s != "")
                            {
                                string[] separatorss = { "," };
                                String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int fs = strlistt.Count();

                                for (int c = 0; c < fs; c++)
                                {
                                    condition += stringAfter + " = " + strlistt[c].ToString() + " or ";
                                }
                                condition = condition.Substring(0, condition.LastIndexOf(" or "));
                                comb = condition;
                            }
                            else if (s == "")
                            {
                                condition = "";
                                comb = condition;

                            }


                        
                    }
                    



                }


            
           // MessageBox.Show(comb);
           
            //dgv_rpt.Rows.Clear();
          
              
                    //dgv_rpt.Rows[0].Cells[0].Value = (i + 1).ToString();

                    if (radbtn_summary.Checked == true)
                    {
                        settingquery = "";
                        if (cmb_salpur.SelectedIndex == 0)
                        {
                            specificcolumn = "detail";
                            queryflag = "0";
                            settingquery = repvch.columnaggregationcodedetail(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);
                           // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);
                            
                           // repvch.netamount();
                        }


                        else if (cmb_salpur.SelectedIndex == 1)
                        {
                            specificcolumn = "monthwise";
                            queryflag = "1";


                            settingquery = repvch.columnaggregationcodemonth(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                               // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);
                           



                           

                        }
                        else if (cmb_salpur.SelectedIndex == 2)
                        {
                            specificcolumn = "weekwise";
                            queryflag = "1";


                            settingquery = repvch.columnaggregationcodeweek(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                        else if (cmb_salpur.SelectedIndex == 3)
                        {
                            specificcolumn = "annualwise";
                            queryflag = "1";


                            settingquery = repvch.columnaggregationcodeannual(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                        else if (cmb_salpur.SelectedIndex == 4)
                        {
                            specificcolumn = "account1";
                            queryflag = "1";
                            stringAfter = "fdebitacc1";

                            settingquery = repvch.columnaggregationcodedebit(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                        else if (cmb_salpur.SelectedIndex == 5)
                        {
                            specificcolumn = "account2";
                            queryflag = "1";
                            stringAfter = "fcreditacc1";

                            settingquery = repvch.columnaggregationcodecredit(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                        else if (cmb_salpur.SelectedIndex == 6)
                        {
                            if (voucherflg != "701" && voucherflg != "801" && voucherflg != "3701" && voucherflg != "3801" && voucherflg != "3901")
                            {

                                specificcolumn = "product";
                                queryflag = "1";
                                stringAfter = "fprodid1";

                                settingquery = repvch.columnaggregationcodeproduct(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);

                            }
                            else if (voucherflg == "701" || voucherflg == "801" || voucherflg == "3701" || voucherflg == "3801" || voucherflg == "3901")
                            {
                                specificcolumn = "costcenter";
                                queryflag = "1";
                                stringAfter = "fcostcenter1";

                                settingquery = repvch.columnaggregationcodecostcenter(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);

                            }




                        }
                        else if (cmb_salpur.SelectedIndex == 7)
                        {
                            specificcolumn = "costcenter";
                            queryflag = "1";
                            stringAfter = "fcostcenter1";

                            settingquery = repvch.columnaggregationcodecostcenter(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                        else if (cmb_salpur.SelectedIndex == 8)
                        {
                            specificcolumn = "warehouse";
                            queryflag = "1";
                            stringAfter = "fwarehouse1";

                            settingquery = repvch.columnaggregationcodewarehouse(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);


                            // settingquery = repvch.columncode(customheaderquery, extrabodyquery, voucherflg);






                        }
                    }



                   



                
               
            
            else if (redbtn_voucherwise.Checked == true)
            {
                specificcolumn = "voucherwise";
                settingquery = "";

                queryflag = "1";


                settingquery = repvch.columnaggregationcodevwise(customheaderquery, extrabodyquery, voucherflg, queryflag,specificcolumn);
               // MessageBox.Show(settingquery);
            }
            if (dt_frmdt != null || dt_todate != null)
            {
               // settingquery = "";
                col = col.TrimEnd(',');
                col2 = col2.TrimEnd(',');
                col3 = col3.TrimEnd(',');
                col4 = col4.TrimEnd(',');
               
                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                dtime2 = dt_todate.Value.Date;
                string date1 = dtime.ToString("yyyy-MM-dd");
                string date2 = dtime2.ToString("yyyy-MM-dd");
                if (dtime <= dtime2)
                {

                    //settingquery
                    if (redbtn_voucherwise.Checked == true)
                    {
                        // MessageBox.Show(query);


                       // settingquery = "";
                        query = "";
                        samquery = "";
                        orderby = "";


                        if (cmb_fdebitacc1.SelectedIndex == 0 || cmb_fcreditacc1.SelectedIndex == 0 || cmb_fprodid1.SelectedIndex == 0 || cmb_fcostcenter1.SelectedIndex == 0 || cmb_fwarehouse1.SelectedIndex == 0)
                        {

                            samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  group by InvoiceNo order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                            query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' group by InvoiceNo order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                            //MessageBox.Show(query);
                            mquery = repvch.filter(query, voucherflg, specificcolumn);
                        }
                       

                    }
                    else if (radbtn_summary.Checked == true)
                    {
                     
                       
                        if (cmb_salpur.SelectedIndex == 0)
                        {
                            //settingquery = "";
                            query = "";
                            samquery = "";
                            orderby = "";
                            string modifiedQuery = "";
                            string detailquery = "";
                            if (cmb_fdebitacc1.SelectedIndex == 0 || cmb_fcreditacc1.SelectedIndex == 0 || cmb_fprodid1.SelectedIndex == 0 || cmb_fcostcenter1.SelectedIndex == 0 || cmb_fwarehouse1.SelectedIndex == 0)
                            {
                                samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                                //query = "with cte as(select *from flview_datareport),cte2 as " + customheaderquery + " ,cte3 as " + extrabodyquery + " ,cte4 as(select *from cte inner join cte2 on cte.fhid=cte2.fcustomid inner join cte3 on cte.fbid=cte3.feid) select " + settingquery + " from cte4 where   fvchindex=" + voucherflg + " and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  order by CAST(SUBSTRING(InvoiceNo + '0', PATINDEX('%[0-9]%', InvoiceNo + '0'), LEN(InvoiceNo + '0')) AS varchar)" + comb ;


                               // MessageBox.Show(settingquery);




                                query = settingquery + "fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";


                                if (query.Contains("fscreenvalue16)"))     //this is changed for only netamount 28/112024 
                                {
                                    // Replace "fscreenvalue15" with "apple"
                                    query = query.Replace("fscreenvalue16)", "fscreenvalue16)+max(fscreenvalue15)");
                                    // MessageBox.Show(modifiedQuery);

                                }
                                    if (query.Contains("fscreenvalue16"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16", pronetamount);
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    if (query.Contains("fscreenvalue0 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue0 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue0   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue1 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue1 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue1   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue2 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue2 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue2   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue3 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue3 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue3   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue4 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue4 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue4   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue5 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue5 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue5   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue6 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue6 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue6   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }

                                    if (query.Contains("fscreenvalue7 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue7 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue7   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue8 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue8 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue8   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue9 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue9 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue9   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue10 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue10 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue610   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue11 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue11 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue11   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue12 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue12 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue12   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue13 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue13 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue13   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue14 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue14 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue14   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue15 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue15 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue15   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }

                                    mquery = repvch.filter(query, voucherflg, specificcolumn); 
                                //MessageBox.Show(mquery);
                            }
                        }
                        else if (cmb_salpur.SelectedIndex > 0 && cmb_salpur.SelectedIndex <= 3)
                        {
                            if (cmb_fdebitacc1.SelectedIndex == 0 || cmb_fcreditacc1.SelectedIndex == 0 || cmb_fprodid1.SelectedIndex == 0 || cmb_fcostcenter1.SelectedIndex == 0 || cmb_fwarehouse1.SelectedIndex == 0)
                            {
                                if (cmb_salpur.SelectedIndex == 1)
                                {
                                    // settingquery = "";
                                    query = "";
                                    samquery = "";
                                    orderby = "";

                                    settingquery = settingquery.Replace("(Date) as", "(datename(MONTH,convert(date,Date,103)) + '-' + datename(year,convert(date,Date,103))) as");


                                    orderby = " group by Year(convert(datetime,Date,103)), month(convert(datetime,Date,103)) order by Year(convert(datetime,Date,103)), month(convert(datetime,Date,103))";


                                    samquery = " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  " + orderby;


                                    query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  " + orderby;


                                  
                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                if (cmb_salpur.SelectedIndex == 3)
                                {
                                    //settingquery = "";
                                    query = "";
                                    samquery = "";
                                    orderby = "";

                                    settingquery = settingquery.Replace("(Date) as", " (CASE  WHEN month(CONVERT(DATE, Date, 103))>=4 THEN CAST(YEAR(CONVERT(DATE, Date, 103)) AS NVARCHAR) + '-' + CAST(YEAR(CONVERT(DATE, Date, 103)) + 1 AS NVARCHAR)  ELSE CAST(YEAR(CONVERT(DATE, Date, 103)) - 1 AS NVARCHAR) + '-' + CAST(YEAR(CONVERT(DATE, Date, 103)) AS NVARCHAR)  END) AS ");


                                    orderby = " group by CASE WHEN MONTH(convert(date,Date,103)) >= 4 THEN YEAR(convert(date,Date,103)) ELSE YEAR(convert(date,Date,103)) - 1  END order by  CASE WHEN MONTH(CONVERT(DATE, Date, 103)) >= 4 THEN YEAR(CONVERT(DATE, Date, 103)) ELSE YEAR(CONVERT(DATE, Date, 103)) - 1 END";



                                    samquery = "  fvchindex=" + voucherflg + "  "  + orderby;

                                    query = settingquery + " fvchindex=" + voucherflg + "  "  + orderby;

                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }


                                    mquery = repvch.filter(query, voucherflg, specificcolumn);

                                }
                                if (cmb_salpur.SelectedIndex == 2)
                                {

                                    //settingquery = "";
                                    query = "";
                                    samquery = "";
                                    orderby = "";

                                    settingquery = settingquery.Replace("(Date) as", "(CAST(YEAR(convert(date,Date,103)) AS VARCHAR) + '-' + DATENAME(MONTH, convert(date,Date,103)) + '(' + CAST(DATEPART(WEEK, convert(date,Date,103)) AS VARCHAR) + 'week)') as");




                                    orderby = " group by YEAR(convert(date,Date,103)),month(convert(date,Date,103)), DATEPART(WEEK, convert(date,Date,103))  order by YEAR(convert(date,Date,103)),month(convert(date,Date,103)), DATEPART(WEEK, convert(date,Date,103))";




                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  " + orderby;

                                    query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  " + orderby;

                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    
                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }


                            }
                        }
                        else
                        {
                            if (cmb_fdebitacc1.SelectedIndex == 0 || cmb_fcreditacc1.SelectedIndex == 0 || cmb_fprodid1.SelectedIndex == 0 || cmb_fcostcenter1.SelectedIndex == 0 || cmb_fwarehouse1.SelectedIndex == 0)
                            {
                                // settingquery = "";
                                query = "";
                                samquery = "";

                                //if (comb != "")
                                //{
                                samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  group by " + stringAfter + " order by " + stringAfter;

                                query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'   group by " + stringAfter + " order by " + stringAfter;



                                if (cmb_salpur.SelectedItem == "Product")
                                {
                                    if (query.Contains("fscreenvalue16)"))     //this is changed for only netamount 28/112024 
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "fscreenvalue16)+max(s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    if (query.Contains("fscreenvalue16"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16", pronetamount);
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    if (query.Contains("fscreenvalue0 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue0 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue0   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue1 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue1 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue1   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue2 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue2 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue2   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue3 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue3 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue3   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue4 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue4 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue4   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue5 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue5 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue5   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue6 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue6 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue6   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }

                                    if (query.Contains("fscreenvalue7 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue7 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue7   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue8 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue8 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue8   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue9 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue9 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue9   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue10 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue10 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue610   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue11 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue11 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue11   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue12 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue12 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue12   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue13 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue13 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue13   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue14 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue14 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue14   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }
                                    if (query.Contains("fscreenvalue15 as"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue15 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue15   ELSE 0  END) as");
                                        // MessageBox.Show(detailquery);

                                    }

                                }
                                else
                                {
                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                }
                                

                               



                                mquery = repvch.filter(query, voucherflg, specificcolumn);
                            }
                           





                        }

                        
                        

                    }
                   
                    if(cmb_fdebitacc1.SelectedIndex !=0 || cmb_fcreditacc1.SelectedIndex !=0 || cmb_fprodid1.SelectedIndex !=0 || cmb_fcostcenter1.SelectedIndex !=0 || cmb_fwarehouse1.SelectedIndex !=0)
                    {
                        settingquery = "";
                        query = "";
                        samquery = "";
                       
                        if (comb != "")
                        {
                            if (redbtn_voucherwise.Checked == true)
                            {
                                query = "";
                                samquery = "";
                                orderby = "";
                                //queryflag = "1";
                                settingquery = "";

                                settingquery = repvch.columnaggregationcodevwise(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + "group by InvoiceNo order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                                query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + "group by InvoiceNo order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                                //MessageBox.Show(query);
                                mquery = repvch.filter(query, voucherflg, specificcolumn);
                            }
                            else if (radbtn_summary.Checked == true)
                            {
                                if (cmb_salpur.SelectedIndex == 0)
                                {
                                    //specificcolumn = "detail";
                                    settingquery = "";
                                    query = "";
                                    samquery = "";
                                    orderby = "";
                                    specificcolumn = "detail";
                                    queryflag = "0";
                                    string modifiedQuery = "";
                                    string detailquery = "";
                                    settingquery = repvch.columnaggregationcodedetail(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);

                                   // settingquery = settingquery + " , " + pronetamount + " as netamount , fprodid1,InvoiceNo ";
                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and  " + comb + " order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";




                                    query = settingquery + "fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  order by LEFT(InvoiceNo ,CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo)-1 END),RIGHT(REPLICATE('0',50) + SUBSTRING(InvoiceNo, CASE PATINDEX('%[0-9]%',InvoiceNo) WHEN 0 THEN LEN(InvoiceNo) ELSE PATINDEX('%[0-9]%',InvoiceNo) END,LEN(InvoiceNo)),50) ";

                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                  
                                    //query = "with cte as(select *from flview_datareport),cte2 as " + customheaderquery + " ,cte3 as " + extrabodyquery + " ,cte4 as(select *from cte inner join cte2 on cte.fhid=cte2.fcustomid inner join cte3 on cte.fbid=cte3.feid) select " + settingquery + " from cte4 where   fvchindex=" + voucherflg + " and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  order by CAST(SUBSTRING(InvoiceNo + '0', PATINDEX('%[0-9]%', InvoiceNo + '0'), LEN(InvoiceNo + '0')) AS varchar)" + comb ;


                                    //query = detailquery + "fvchindex=" + voucherflg + " and  convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  order by CAST(SUBSTRING(InvoiceNo + '0', PATINDEX('%[0-9]%', InvoiceNo + '0'), LEN(InvoiceNo + '0')) AS varchar)";
                                   // MessageBox.Show(query);
                                        mquery = repvch.filter(query, voucherflg, specificcolumn); 

                                    /*List<double> productnetvalue = new List<double>();


                                    productnetvalue = repvch.netamount(dgv_repsetting, pronetamount, voucherflg, samquery, dgv_tot, mquery);

                                    for (int i = 0; i < productnetvalue.Count; i++)
                                    {
                                        if (i == 0)
                                        {
                                            netant = productnetvalue[i];
                                        }
                                        if (i == 1)
                                        {
                                            roff = productnetvalue[i];
                                        }
                                    }*/
                                    
                                }
                                else if (cmb_salpur.SelectedIndex == 1)
                                {
                                  //  query = "";
                                   // samquery = "";
                                    //orderby = "";

                                    specificcolumn = "monthwise";
                                    queryflag = "1";


                                    settingquery = repvch.columnaggregationcodemonth(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);

                                    settingquery = settingquery.Replace("(Date) as", "(datename(MONTH,convert(date,Date,103)) + '-' + datename(year,convert(date,Date,103))) as");


                                    orderby = " group by Year(convert(datetime,Date,103)), month(convert(datetime,Date,103)) order by Year(convert(datetime,Date,103)), month(convert(datetime,Date,103))";


                                    samquery = " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + orderby;


                                    query = settingquery + " fvchindex=" + voucherflg + "and suspendflg not in('2' "+ chksuspend + ")  and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + orderby;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }


                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 2)
                                {
                                   // query = "";
                                    //samquery = "";
                                   // orderby = "";
                                    specificcolumn = "weekwise";
                                    queryflag = "1";


                                    settingquery = repvch.columnaggregationcodeweek(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);

                                    settingquery = settingquery.Replace("(Date) as", "(CAST(YEAR(convert(date,Date,103)) AS VARCHAR) + '-' + DATENAME(MONTH, convert(date,Date,103)) + '(' + CAST(DATEPART(WEEK, convert(date,Date,103)) AS VARCHAR) + 'week)') as");




                                    orderby = " group by YEAR(convert(date,Date,103)),month(convert(date,Date,103)), DATEPART(WEEK, convert(date,Date,103))  order by YEAR(convert(date,Date,103)),month(convert(date,Date,103)), DATEPART(WEEK, convert(date,Date,103))";




                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + orderby;

                                    query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + orderby;

                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    
                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 3)
                                {
                                    //query = "";
                                    //samquery = "";
                                   // orderby = "";

                                    specificcolumn = "annualwise";
                                    queryflag = "1";


                                    settingquery = repvch.columnaggregationcodeannual(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                    settingquery = settingquery.Replace("(Date) as", " (CASE  WHEN month(CONVERT(DATE, Date, 103))>=4 THEN CAST(YEAR(CONVERT(DATE, Date, 103)) AS NVARCHAR) + '-' + CAST(YEAR(CONVERT(DATE, Date, 103)) + 1 AS NVARCHAR)  ELSE CAST(YEAR(CONVERT(DATE, Date, 103)) - 1 AS NVARCHAR) + '-' + CAST(YEAR(CONVERT(DATE, Date, 103)) AS NVARCHAR)  END) AS ");


                                    orderby = " group by CASE WHEN MONTH(convert(date,Date,103)) >= 4 THEN YEAR(convert(date,Date,103)) ELSE YEAR(convert(date,Date,103)) - 1  END order by  CASE WHEN MONTH(CONVERT(DATE, Date, 103)) >= 4 THEN YEAR(CONVERT(DATE, Date, 103)) ELSE YEAR(CONVERT(DATE, Date, 103)) - 1 END";



                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "'  and " + comb + orderby;

                                    query = settingquery + " fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + orderby;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }
                                    
                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 4)
                                {
                                   // query = "";
                                   // samquery = "";

                                    //if (comb != "")
                                    //{

                                    specificcolumn = "account1";
                                    queryflag = "1";
                                    stringAfter = "fdebitacc1";

                                    settingquery = repvch.columnaggregationcodedebit(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);

                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 5)
                                {
                                    // query = "";
                                    // samquery = "";

                                    //if (comb != "")
                                    //{

                                    specificcolumn = "account2";
                                    queryflag = "1";
                                    stringAfter = "fcreditacc1";

                                    settingquery = repvch.columnaggregationcodecredit(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 6)
                                {
                                   
                                    if(voucherflg != "701" && voucherflg != "801" && voucherflg != "3701" && voucherflg != "3801" && voucherflg != "3901")
                                    {
                                        specificcolumn = "product";
                                        queryflag = "1";
                                        stringAfter = "fprodid1";

                                        settingquery = repvch.columnaggregationcodeproduct(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                        samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                        query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                        if (query.Contains("fscreenvalue16)"))     //this is changed for only netamount 28/112024 
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue16)", "fscreenvalue16)+max(s15)");
                                            // MessageBox.Show(modifiedQuery);

                                        }
                                       
                                        if (query.Contains("fscreenvalue16"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue16", pronetamount);
                                            // MessageBox.Show(modifiedQuery);

                                        }
                                        if (query.Contains("fscreenvalue0 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue0 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue0   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue1 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue1 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue1   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue2 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue2 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue2   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue3 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue3 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue3   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue4 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue4 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue4   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue5 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue5 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue5   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue6 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue6 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue6   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }

                                        if (query.Contains("fscreenvalue7 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue7 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue7   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue8 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue8 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue8   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue9 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue9 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue9   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue10 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue10 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue610   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue11 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue11 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue11   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue12 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue12 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue12   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue13 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue13 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue13   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue14 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue14 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue14   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }
                                        if (query.Contains("fscreenvalue15 as"))
                                        {
                                            // Replace "fscreenvalue15" with "apple"
                                            query = query.Replace("fscreenvalue15 as", "(SELECT CASE WHEN firstrowflg = 0 THEN  fscreenvalue15   ELSE 0  END) as");
                                            // MessageBox.Show(detailquery);

                                        }



                                        mquery = repvch.filter(query, voucherflg, specificcolumn);
                                    }
                                    else if (voucherflg == "701" || voucherflg == "801" || voucherflg == "3701" || voucherflg == "3801" || voucherflg == "3901")
                                    {
                                          specificcolumn = "costcenter";
                                    queryflag = "1";
                                    stringAfter = "fcostcenter1";

                                    settingquery = repvch.columnaggregationcodecostcenter(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                    }
                                    
                                   
                                }
                                else if (cmb_salpur.SelectedIndex == 7)
                                {
                                    // query = "";
                                    // samquery = "";

                                    //if (comb != "")
                                    //{
                                    specificcolumn = "costcenter";
                                    queryflag = "1";
                                    stringAfter = "fcostcenter1";

                                    settingquery = repvch.columnaggregationcodecostcenter(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                                else if (cmb_salpur.SelectedIndex == 8)
                                {
                                    // query = "";
                                    // samquery = "";

                                    //if (comb != "")
                                    //{
                                    specificcolumn = "warehouse";
                                    queryflag = "1";
                                    stringAfter = "fwarehouse1";

                                    settingquery = repvch.columnaggregationcodewarehouse(customheaderquery, extrabodyquery, voucherflg, queryflag, specificcolumn);


                                    samquery = "  fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;

                                    query = settingquery + "   fvchindex=" + voucherflg + " and suspendflg not in('2' "+ chksuspend + ") and convert(date,Date,103)>='" + date1 + "' and convert(date,Date,103)<='" + date2 + "' and " + comb + "  group by " + stringAfter + " order by " + stringAfter;


                                    if (query.Contains("fscreenvalue16)"))
                                    {
                                        // Replace "fscreenvalue15" with "apple"
                                        query = query.Replace("fscreenvalue16)", "s15)");
                                        // MessageBox.Show(modifiedQuery);

                                    }



                                    mquery = repvch.filter(query, voucherflg, specificcolumn);
                                }
                               
                              
                            }
                            }
                            else
                            {
                                //MessageBox.Show("No data");
                                while (dgv_repsetting.Rows.Count > 0)
                                {
                                    dgv_repsetting.Rows.Remove(dgv_repsetting.Rows[0]);

                                }
                                if (dgv_tot.Rows.Count == 1)
                                {
                                    for (int c = 0; c < dgv_tot.Columns.Count; c++)
                                    {

                                        dgv_tot.Rows[0].Cells[c].Style.SelectionForeColor = Color.Yellow;
                                        //dgv_tot.Rows[1].Cells[c].Style.ForeColor = Color.White;
                                    }
                                }
                                else if (dgv_tot.Rows.Count == 2)
                                {
                                    for (int c = 0; c < dgv_tot.Columns.Count; c++)
                                    {

                                        dgv_tot.Rows[0].Cells[c].Style.SelectionForeColor = Color.Yellow;
                                        dgv_tot.Rows[1].Cells[c].Style.ForeColor = Color.White;
                                    }
                                }
                               // MessageBox.Show("There is no data for selected item");
                                return;
                            }
                        
                    }
                    
                        //}
                    // MessageBox.Show(settingquery);
                    // MessageBox.Show(col);

                     // MessageBox.Show(query);

                    //save();
                     // MessageBox.Show(mquery);
                   
                       

                      


                    gridviewload();


                    repvch.dtfmt(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, mquery, flag, lbl_totapage, dgv_tot);
                    //List<double> productnetvalue = new List<double>();
                   
                    List<string> tot = new List<string>();
                    int cc = dgv_repsetting.Columns.Count;

                    dgvdttype = repsetting.dtpe(dgv_rpt);


                    int co = 0;

                  /*  if (radbtn_summary.Checked == true)
                    {
                        settingquery = "";
                        if (cmb_salpur.SelectedIndex == 0)
                        {
                            

                            productnetvalue=repvch.netamount(dgv_repsetting, pronetamount, voucherflg, samquery, dgv_tot,mquery);

                            for(int i=0;i<productnetvalue.Count;i++)
                            {
                                if(i==0)
                                {
                                    netant = productnetvalue[i];
                                }
                                if (i == 1)
                                {
                                    roff = productnetvalue[i];
                                }
                            }

                        }

                    }*/

                    int macount = dgv_repsetting.Columns.Count;
                    int tott = dgv_tot.Rows.Count;

                    if (dgv_repsetting.Rows.Count == 0 && macount !=0)
                    {

                        while (dgv_repsetting.Rows.Count > 0)
                        {
                            dgv_repsetting.Rows.Remove(dgv_repsetting.Rows[0]);
                        }
                        //for (int c = 0; c < dgv_tot.Columns.Count; c++)
                        for (int c = 0; c < dgv_tot.Rows.Count; c++)
                        {
                            //dgv_tot.Rows[0].Cells[c].Style.SelectionForeColor = Color.Yellow;
                            //dgv_tot.Rows[1].Cells[c].Style.ForeColor = Color.White;
                            if (dgv_tot.Rows[c].Selected == true)
                            {
                                dgv_tot.Rows[c].DefaultCellStyle.SelectionForeColor = Color.Yellow;
                            }
                            else
                            {
                                dgv_tot.Rows[c].DefaultCellStyle.ForeColor = Color.White;
                            }
                        }

                        return;
                    }
                    
                    else
                    {
                        repvch.coldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn);
                        //repvch.detailcoldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn, netant, roff, radbtn_summary, cmb_salpur);

                        /* if (radbtn_summary.Checked == true)
                         {
                             settingquery = "";
                             if (cmb_salpur.SelectedIndex == 0)
                             {
                                 //repvch.netamount(dgv_repsetting, pronetamount, voucherflg, samquery, dgv_tot);
                                 repvch.detailcoldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn, productnetvalue, radbtn_summary, cmb_salpur);
                          repvch.detailcoldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn, netant, roff, radbtn_summary, cmb_salpur);
                             }

                         }*/

                    }

                }
                else
                {
                    
                    MessageBox.Show("From date is greater than Todate", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
        }


        public void save()
        {
            string reportcolumn = "";
            string nametext = "";
            string columntype = "";
            string flg = "";
            string  id = "";
         

            int roid=0;

            for (int i = 0; i < dgv_rpt.Rows.Count; i++)
            {
                // string x = "delete from fl_report3000";
                //string dgid = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                //int id = Convert.ToInt32(dgid);




                if (dgv_rpt.Rows[i].Cells[1].Value != null && dgv_rpt.Rows[i].Cells[3].Value != null)
                {
                    reportcolumn = dgv_rpt.Rows[i].Cells[1].Value.ToString();
                    nametext = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                    /*if (dgv_rpt.Rows[i].Cells[3].Value==null)
                    {
                        columntype = null;
                        columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                    }
                    else if (dgv_rpt.Rows[i].Cells[3].Value != null)
                    {
                        columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                    }*/
                    columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                    //MessageBox.Show(dgv_rpt.Rows[i].Cells[8].Value.ToString());

                    

                    //voucherflg = "3000";



                    // MessageBox.Show(reportcolumn + nametext + columntype + flg);

                   // id = i + 1;



                             
                        try
                       {
                           if (dgv_rpt.Rows[i].Cells[8].Value == null || dgv_rpt.Rows[i].Cells[8].Value.ToString() == "" && nametext != "")
                           {
                               //roid = i;
                            
                               int savchk = repsetting.Insertreport3000(i, reportcolumn, nametext, columntype, voucherflg);

                           }

                           else if (dgv_rpt.Rows[i].Cells[1].Value != null && nametext != "")
                           {
                               roid = Convert.ToInt32(dgv_rpt.Rows[i].Cells[8].Value);
                               repsetting.Updatefl_report3000(roid, reportcolumn, nametext, columntype, voucherflg);
                              
                           }

                           else if (dgv_rpt.Rows[i].Cells[1].Value != null && nametext == "")
                           {
                               roid = Convert.ToInt32(dgv_rpt.Rows[i].Cells[8].Value);
                               repsetting.Delete(roid, voucherflg);
                              dgv_rpt.Rows[i].Cells[2].Value=null ;
                              
                               //dgv_rpt.Rows.RemoveAt(i);
                              id += i.ToString() + ",";
                              // dgv_rpt.Rows.RemoveAt(i);
                               //int cn = dgv_rpt.Rows.Count;

                           }  

                          

                           

                   
                }
                catch
                {

                }
                    
                
            
                 
                



                   
                            
                    



        }

                  
                
            }
                    int cou = dgv_rpt.Rows.Count;
           // dgv_rpt.Rows.Clear();
            repsetting.getcolumnname(dgv_rpt, voucherflg);

            int couu = dgv_rpt.Rows.Count;
           
           
            dgv_rpt.Columns[0].Visible = false;
           
           /* string[] separatorss = { "," };
            String[] strlistt = id.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            //string[] filesp = s.Split(new string[] { "??????????!!!!!!!!!" }, StringSplitOptions.None);
            int fs = strlistt.Count();
            for (int k = 0; k < dgv_rpt.Rows.Count;k++ )
            {
                for (int j = 0; j < fs; j++)
                {
                    int num = 0;
                    num = Convert.ToInt32(strlistt[j]);
                  
                    if (k == num)
                    {
                        //nametext = dgv_rpt.Rows[k].Cells[2].Value.ToString();
                        MessageBox.Show(num.ToString());
                        dgv_rpt.Rows[k].Selected = true;
                        dgv_rpt.Rows.RemoveAt(k);
                    }
                }
            }*/
           // repsetting.getcolumnname(dgv_rpt);
            
            //repsetting.dtpe(dgv_rpt);
            //mfrm.StartPosition = FormStartPosition.CenterScreen;
            //mfrm.ShowDialog();
            
        }

        public void update()
        {
             string reportcolumn = "";
            string nametext = "";
            string columntype = "";
            string flg = "";
            int id = 0;
            int savchk=0;
            try
            {
              for (int i = 0; i < dgv_rpt.Rows.Count; i++)
            {
                
                //string dgid = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                //int id = Convert.ToInt32(dgid);
                if (dgv_rpt.Rows[i].Cells[0].Value != null && dgv_rpt.Rows[i].Cells[1].Value != null && dgv_rpt.Rows[i].Cells[2].Value != null && dgv_rpt.Rows[i].Cells[3].Value != null)
                {
                    reportcolumn = dgv_rpt.Rows[i].Cells[1].Value.ToString();
                    nametext = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                    columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                    flg = dgv_rpt.Rows[i].Cells[5].Value.ToString();



                    // MessageBox.Show(reportcolumn + nametext + columntype + flg);

                    id = i + 1;




                   
                        repsetting.Updatefl_report3000(id, reportcolumn, nametext, columntype, flg);



                    

                   
                }
              

             

                //lst_sve.Items.Clear();
                //lst_ristrict.Items.Clear();
                }
             // mfrmu.StartPosition = FormStartPosition.CenterScreen;
              //mfrmu.ShowDialog();

            }
            catch
            {

            }
        
        }
        private void cmb_dtformat_Leave(object sender, EventArgs e)
        {
           
         
            

        }

        private void pnl_head_Click(object sender, EventArgs e)
        {
            
        }
       

     
        private void cmb_dtformat_SelectedIndexChanged(object sender, EventArgs e)
        {
            flag = 1;
        
            if (cmb_dtformat.SelectedItem != "Date range")
            {
                dt_frmdt.Enabled = false;
                dt_todate.Enabled = false;
              
                if (cmb_dtformat.SelectedItem == "Current month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime firstDay = today.AddDays(-today.Day + 1);
                    DateTime lastDay = today.AddDays(-today.Day + 1).AddMonths(1).AddDays(-1);
                   
                    dt_frmdt.Value = firstDay;
                    dt_todate.Value = lastDay;
                    

                }

                else if (cmb_dtformat.SelectedItem == "Today" || cmb_dtformat.SelectedItem == "As on date ")
                {
                    if (cmb_dtformat.SelectedItem == "As on date ")
                    {
                       // Form frm = new frm_Financialyearmaster(String mid,String seqid);
                        DateTime finyear =Convert.ToDateTime(stringBeforeChar) ;
                        var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);
                        dt_todate.Value = today;
                    }
                    else
                    {
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = today;
                        dt_todate.Value = today;
                        //return;

                    }
                 
                   
                    

                }
                else if (cmb_dtformat.SelectedItem == "Previous month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime LastMonthLastDate = DateTime.Today.AddDays(0 - DateTime.Today.Day);
                    DateTime LastMonthFirstDate = LastMonthLastDate.AddDays(1 - LastMonthLastDate.Day);
                    // string lastmonfirstdy = LastMonthFirstDate.ToString("dd/MM/yyyy");
                    // string lastmonlastdy = LastMonthLastDate.ToString("dd/MM/yyyy");
                    dt_frmdt.Value = LastMonthFirstDate;
                    dt_todate.Value = LastMonthLastDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current week")
                {

                    DateTime today = DateTime.Now.Date;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime StartOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime EndOfLastWeek = StartOfWeek.AddDays(+6);
                    dt_frmdt.Value = StartOfWeek;
                    dt_todate.Value = EndOfLastWeek;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous week")
                {

                    DayOfWeek currentDay = DateTime.Now.DayOfWeek;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));


                    //DateTime previousWeekStart = today.AddDays(-7);
                    // DateTime previousWeekEnd = today.AddDays(-1);
                    DayOfWeek weekStart = DayOfWeek.Sunday; // or Sunday, or whenever
                    DateTime startingDate = DateTime.Today;

                    while (startingDate.DayOfWeek != weekStart)
                        startingDate = startingDate.AddDays(-1);

                    DateTime previousWeekStart = startingDate.AddDays(-7);
                    DateTime previousWeekEnd = startingDate.AddDays(-1);
                    dt_frmdt.Value = previousWeekStart;
                    dt_todate.Value = previousWeekEnd;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Current year")
                {

                    int currentyear = DateTime.Now.Year;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));

                    DateTime startDate = new DateTime(currentyear, 1, 1);
                    DateTime endDate = new DateTime(currentyear, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current Financial Year")
                {

                    DateTime date1 = DateTime.Parse(stringBeforeChar);
                    int currentyear = date1.Year;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    // int previousdt = currentyear - 1;


                    int previousdt = currentyear + 1;


                    DateTime startDate = new DateTime(currentyear, 4, 1);
                    DateTime endDate = new DateTime(previousdt, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous year")
                {

                    int currentyear = DateTime.Now.Year;
                    int previousdt = currentyear - 1;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime startDate = new DateTime(previousdt, 1, 1);
                    DateTime endDate = new DateTime(previousdt, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Financial Year")
                {

                    DateTime date1 = DateTime.Parse(stringBeforeChar);
                    int currentyear = date1.Year;
                    int previousdt = currentyear - 2;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime startDate = new DateTime(currentyear - 1, 4, 1);
                    DateTime endDate = new DateTime(currentyear, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }

                else if (cmb_dtformat.SelectedItem == "Current Quarter")
                {

                    DateTime today = DateTime.Now.Date;
                    
                   /* var month = new DateTime(today.Year, today.Month, 1);

                   
                    var first = month.AddMonths(-1);
                    //var last = month.AddDays(-1);
                    var nextMonth = month.AddMonths(1);
                    DateTime endOfMonth = new DateTime(nextMonth.Year, nextMonth.Month, 1).AddMonths(1).AddDays(-1);*/
                    //DateTime date;
                    int quarterNumber = (today.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(today.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);

                    dt_frmdt.Value = firstDayOfQuarter;
                    dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Quarter")
                {
                     DateTime today = DateTime.Now.Date;


                     //DateTime date = DateTime.Now;
                     DateTime firstDayOfQuarter;
                     DateTime lastDayOfQuarter;
                     int quarterNumber = (DateTime.Now.Month - 1) / 3 + 1;
                     if (quarterNumber == 1)
                     {
                         quarterNumber = 4;
                         firstDayOfQuarter = new DateTime(DateTime.Now.Year - 1, (quarterNumber - 1) * 3 + 1, 1);
                     }
                     else
                     {
                         quarterNumber--;
                         firstDayOfQuarter = new DateTime(DateTime.Now.Year, (quarterNumber - 1) * 3 + 1, 1);
                     }
                     lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                     firstDayOfQuarter = firstDayOfQuarter.AddMonths(3 - 2).AddDays(-1);
                     var firstDayOfMonth = new DateTime(firstDayOfQuarter.Year, firstDayOfQuarter.Month, 1);
                // firstDayOfPrevQuarter = New DateTime(dt.Year, Convert.ToInt32(Math.Ceiling(dt.Month/3)*3-2), 1);
                // lastDayOfPrevQuarter = firstDayOfPrevQuarter.AddMonths(3).AddDays(-1);

                     dt_frmdt.Value = firstDayOfMonth;
                     dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Yesterday")
                {

                    DateTime dtYesterday = DateTime.Now.Date.AddDays(-1);



                    dt_frmdt.Value = dtYesterday;
                    dt_todate.Value = dtYesterday;
                    //return;

                 

                }


                if (dt_frmdt != null || dt_todate != null)
                {
                    //int a = 0;
                    DateTime dtime = new DateTime();
                    DateTime dtime2 = new DateTime();

                    dtime = dt_frmdt.Value.Date;
                    dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");
                    string date2 = dtime2.ToString("yyyy-MM-dd");
                    
                    /*
                    //2026//
                    querycrete();
                    //2026//
                    */




                }


            }
            else if (cmb_dtformat.SelectedItem == "Date range")
            {
                dt_frmdt.Enabled = true;
                dt_todate.Enabled = true;

               // MessageBox.Show(stringBeforeChar);
               // MessageBox.Show(stringBeforeChar1);
                DateTime finyear = Convert.ToDateTime(stringBeforeChar);
                var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);
                //DateTime.ParseExact(stringBeforeChar1, "dd/MM/yyyy", CultureInfo.InvariantCulture);

               
               /* DateTime finyear1 = DateTime.ParseExact(stringBeforeChar1, "dd/MM/yyyy", null);
                var dateAsMmDdYyyy1 = finyear1.ToString("MM/dd/yyyy");
                dt_todate.Value = Convert.ToDateTime(dateAsMmDdYyyy1);*/ 
                


               
            }
           

        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            try
            {

                //repsetting.prev(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot,voucherflg);
                repvch.prev(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot, voucherflg, specificcolumn);
            }
            catch { }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            try
            {

                //repsetting.next(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot,voucherflg);
                repvch.next(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot, voucherflg, specificcolumn);
            }
            catch { }
        }

        

       

        private void btn_print_Click(object sender, EventArgs e)
        {
            /*
            //2026//
            flag = 0;
           
            try
            {
                DataTable dtfull = repvch.dtfull();

              

                if (dt_frmdt != null || dt_todate != null)
                {
                    DateTime dtime = new DateTime();
                    DateTime dtime2 = new DateTime();

                    dtime = dt_frmdt.Value.Date;
                    dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");
                    string date2 = dtime2.ToString("yyyy-MM-dd");

                    string d = "From "+date1 + "   To " + date2;
                    

                    

                    SaveFileDialog sfd = new SaveFileDialog();

                sfd.InitialDirectory = @"C:\";

                sfd.Filter = "Excel (.xlsx)|  *.xlsx";
               
                bool fileError = false;

                if (sfd.ShowDialog() == DialogResult.OK)
                {


                   
                       


                        if (flag == 0)
                        {
                             try
                              {


                                pictureBoxLoading.Visible = true;
                                pictureBoxLoading.BringToFront();
                                this.Cursor = Cursors.WaitCursor;

                                Application.DoEvents();


                                List<string> colfull = repsetting.fullcol();
                            

                            
                            int a = dtfull.Rows.Count;
                            int b = dgv_repsetting.Rows.Count;

                        

                            Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();

                            Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);

                            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                            //workbook.Application.Workbooks.Add(Type.Missing);
                            worksheet = workbook.Sheets["Sheet1"];
                            worksheet = workbook.ActiveSheet;
                            worksheet.Name = "SalesReport";

                           string comdet= repsetting.comdetaile();
                           string[] separators = { "<>" };
                           // String[] strlist = femail.Split(';');
                           String[] strlist = comdet.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                           int c = strlist.Count();
                           string comname = "";
                           string add = "";
                           string mob = "";
                                
                                     comname = strlist[0].ToString();
                                     add = strlist[1].ToString();
                                     mob = strlist[2].ToString();
                                     worksheet.Cells[1, 7] = comname;
                                     worksheet.Cells[1, 7].HorizontalAlignment = -4108;
                                     worksheet.Cells[1, 7].Font.Bold = true;
                                     worksheet.Cells[1, 7].Font.Size = 12;

                                     worksheet.Cells[2, 7] = add + "     " + mob;
                                     worksheet.Cells[2, 7].HorizontalAlignment = -4108;
                                     //worksheet.Cells[3, 4] = Report;
                                     worksheet.Cells[3, 7].Font.Bold = true;
                                     worksheet.Cells[3, 7].Font.Size = 12;

                                     worksheet.Cells[4, 7] = d;
                                     worksheet.Cells[4, 7].Font.Bold = true;
                                     worksheet.Cells[4, 7].HorizontalAlignment = -4108;
                           
                                int      count1 = 4 + 2;

                            string condt = "";

                            List<string> dbcol = new List<string>();
                           
                            List<string> basecolum = new List<string>();
                            basecolum=repvch.exactcolum(voucherflg, specificcolumn);
                            int cn = basecolum.Count;
                            
                                
                           
                               

                            for (int i = 1; i < dtfull.Columns.Count + 1; i++)
                            {


                                string headertext=dgv_repsetting.Columns[i - 1].HeaderText;
                                if (headertext != "fbid" && headertext != "InvNoCodingTera" && headertext != "fvchindex" && headertext != "ffinid")
                                {
                                    worksheet.Cells[count1, i] = headertext;
                                    worksheet.Cells[count1, i].HorizontalAlignment = -4108;
                                    worksheet.Cells[count1, i].Font.NAME = "Calibri";
                                    worksheet.Cells[count1, i].Font.Bold = true;
                                    // worksheet.Cells[count1, i] = ExcelHorizontalAlignment.Center;
                                    //worksheet.Cells[count1, i].Interior.Color = Color.White;
                                    // worksheet.Cells[1, i].Font.Size = 12;//temp code
                                    worksheet.Cells[count1, i].Font.Size = 12;
                                }


                            }
                            


                           
                            for (int i = 0; i < dtfull.Rows.Count; i++)
                            {
                                for (int j = 0; j < dtfull.Columns.Count; j++)
                                {
                                    string stringAfter = dtfull.Columns[dtfull.Columns[j].ToString()].DataType.ToString().Substring(dtfull.Columns[dtfull.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                                    
                                    string headertext = dtfull.Columns[j].ColumnName;
                                    if (headertext != "fbid" && headertext != "InvNoCodingTera" && headertext != "fvchindex" && headertext != "ffinid")
                                    {
                                    int cc = basecolum.Count;


                                    string colName = basecolum[j];
                                    string basecoldtype = "";
                                    if (j != 0)
                                    {
                                        basecoldtype = repvch.basecolumn(voucherflg, colName);
                                    }
                                    if (stringAfter == "Double")
                                    {
                                        worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                        
                                    }
                                    else if (stringAfter != "Double")
                                    {
                                        worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                                    }
                                    DateTime MyDate;
                                    double doub = 0;

                                    if (!DateTime.TryParse(dtfull.Rows[i][j].ToString(), out MyDate) || basecoldtype != "DateTime" && colName != "Date" && colName != "fduedate" && stringAfter !="Double")
                                    {
                                        if (DateTime.TryParse(dtfull.Rows[i][j].ToString(), out MyDate))
                                        {
                                            string val = dtfull.Rows[i][j].ToString();
                                            worksheet.Cells[i + 1 + count1, j + 1] = "'" + val;
                                        }
                                        else
                                        {
                                            worksheet.Cells[i + 1 + count1, j + 1] = dtfull.Rows[i][j].ToString();
                                        }
                                    }
                                    else if (double.TryParse(dtfull.Rows[i][j].ToString(), out doub))
                                    {
                                        worksheet.Cells[i + 1 + count1, j + 1] = dtfull.Rows[i][j].ToString();
                                    }
                                    else
                                    {
                                        
                                        string inputString = dtfull.Rows[i][j].ToString();
                                        
                                        DateTime dat = MyDate;



                                        if (inputString == dat.ToString())
                                        {
                                            worksheet.Cells[i + 1 + count1, j + 1] = MyDate;
                                        }
                                        else if (inputString != dat.ToString())
                                        {


                                            
                                            DateTime enteredDate = DateTime.Parse(inputString);
                                            
                                            string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                            string my_fixed_date = "'" + my_string_date;
                                            xlapp.Cells[i + 1 + count1, j + 1] = my_fixed_date;

                                        }

                                    }
                                   

                                        
                                   
                                }
                            }
                            }




                            
                                int total = dtfull.Rows.Count;

                            decimal sum = 0;
                            int toti = 1;
                            List<string> totamount = new List<string>();
                            totamount = repvch.totamountdgv();
                            int toc = totamount.Count;
                            int mtot = dgv_tot.Rows.Count;
                            dgv_tot.DataSource = null;
                            DataTable dt = new DataTable();
                            DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                            DataTable dataTable2 = dtfull.Copy();

                            // insert in the desired place
                            dataTable2.Clear();
                            dataTable2.Columns.Remove("SNO");
                            dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                            DataRow row2 = dataTable2.NewRow();
                            
                            dataTable2.Rows.Add(row2);
                            
                            int nc = dataTable2.Columns.Count;


                            int totrw = dataTable2.Rows.Count;

                            dgv_tot.DataSource = dataTable2;



                            exportflg = 1;
                            repvch.coldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn);


                           
                            

                              
                            dgv_repsetting.Columns[0].Width = 40;
                            dgv_tot.Columns[0].Width = 40;


                            for (int x = 0; x < dgv_repsetting.Columns.Count; x++)
                            {
                               
                                string headertext = dgv_repsetting.Columns[x].HeaderText;
                                if (headertext != "fbid" && headertext != "InvNoCodingTera" && headertext != "fvchindex" && headertext != "ffinid")
                                {
                                    worksheet.Cells[total + 1 + 1 + count1, x + 1] = dgv_tot.Rows[0].Cells[x].Value.ToString();
                                    worksheet.Cells[total + 1 + 1 + count1, x + 1].Font.Bold = true;
                                }
                                
                            }

                           

                                worksheet.Columns.AutoFit();
                            

                            workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                            xlapp.Quit();

                            
                        }
                            finally
                            {
                                pictureBoxLoading.Visible = false;
                                this.Cursor = Cursors.Default;
                            }
                        }



                        mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu1.ShowDialog();

                     
                    }

                
                    exportflg = 0;
                repvch.coldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn);

                    



                }

            }
            catch
            {

            }

            //2026//
            */


            try
            {
                // Export: Excel (.xlsx), PDF or CSV, as in the web version (frm_reportsetting_report.Export.cs). The Office
                // export (ExportExcelAsync) is kept below but no longer used: the .xlsx is written without Office.
                ShowExportMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }


        }

        private void ExportExcelAsync()
        {
            DataTable dtfull = repvch.dtfull();

            if (dtfull == null || dtfull.Rows.Count == 0)
                return;

            SaveFileDialog sfd = new SaveFileDialog
            {
                InitialDirectory =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),

                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            pictureBoxLoading.Visible = true;
            pictureBoxLoading.BringToFront();
            pictureBoxLoading.Refresh();

            this.Cursor = Cursors.WaitCursor;

            string fileName = sfd.FileName;

            // =====================================================
            // UI THREAD
            // Prepare total DataGridView
            // =====================================================

            dgv_tot.DataSource = null;

            DataTable dataTable2 = dtfull.Copy();
            dataTable2.Clear();

            if (dataTable2.Columns.Contains("SNO"))
                dataTable2.Columns.Remove("SNO");

            if (!dataTable2.Columns.Contains("Tot"))
            {
                dataTable2.Columns
                    .Add("Tot", typeof(string))
                    .SetOrdinal(0);
            }

            DataRow totalDataRow = dataTable2.NewRow();
            dataTable2.Rows.Add(totalDataRow);

            dgv_tot.DataSource = dataTable2;

            exportflg = 1;

            repvch.coldesignstring(
                dgv_repsetting,
                dgv_tot,
                voucherflg,
                exportflg,
                specificcolumn);

            // =====================================================
            // COPY GRID INFORMATION TO NORMAL C# ARRAYS
            // =====================================================

            List<string> headers = new List<string>();

            List<int> exportColumns = new List<int>();

            for (int j = 0;
                 j < dtfull.Columns.Count &&
                 j < dgv_repsetting.Columns.Count;
                 j++)
            {
                string header =
                    dgv_repsetting.Columns[j].HeaderText;

                if (header != "fbid" &&
                    header != "InvNoCodingTera" &&
                    header != "fvchindex" &&
                    header != "ffinid")
                {
                    exportColumns.Add(j);
                    headers.Add(header);
                }
            }

            int rowCount = dtfull.Rows.Count;
            int colCount = exportColumns.Count;

            // Copy total values NOW while we are on UI thread
            object[] totalValues = new object[colCount];

            for (int c = 0; c < colCount; c++)
            {
                string headerText = headers[c];

                int totalColumn = -1;

                for (int x = 0; x < dgv_tot.Columns.Count; x++)
                {
                    if (dgv_tot.Columns[x].HeaderText == headerText)
                    {
                        totalColumn = x;
                        break;
                    }
                }

                if (totalColumn >= 0 &&
                    dgv_tot.Rows.Count > 0)
                {
                    totalValues[c] =
                        dgv_tot.Rows[0]
                            .Cells[totalColumn]
                            .Value;
                }
                else
                {
                    totalValues[c] = "";
                }
            }

            // =====================================================
            // COPY COMPANY INFORMATION
            // =====================================================

            string comdet = repsetting.comdetaile();

            string[] strlist =
                comdet.Split(
                    new string[] { "<>" },
                    StringSplitOptions.RemoveEmptyEntries);

            string comname =
                strlist.Length > 0 ? strlist[0] : "";

            string address =
                strlist.Length > 1 ? strlist[1] : "";

            string mobile =
                strlist.Length > 2 ? strlist[2] : "";

            string date1 =
                dt_frmdt.Value.ToString("dd-MM-yyyy");

            string date2 =
                dt_todate.Value.ToString("dd-MM-yyyy");

            string reportDate =
                "From : " + date1 + "   To : " + date2;

            string sheetName = lbl_report.Text;

            // =====================================================
            // BACKGROUND THREAD
            // Excel work
            // =====================================================

            
                ExportExcelFile(
                    dtfull,
                    fileName,
                    headers,
                    exportColumns,
                    totalValues,
                    comname,
                    address,
                    mobile,
                    reportDate,
                    sheetName);
            

            // =====================================================
            // BACK TO UI THREAD
            // =====================================================

            exportflg = 0;

            try
            {
                repvch.coldesignstring(
                    dgv_repsetting,
                    dgv_tot,
                    voucherflg,
                    exportflg,
                    specificcolumn);
            }
            catch
            {
            }

            
        }


        /*private void ExportExcelFile(
    DataTable dtfull,
    string fileName,
    List<string> headers,
    List<int> exportColumns,
    object[] totalValues,
    string comname,
    string address,
    string mobile,
    string reportDate,
    string sheetName)
        {
            Microsoft.Office.Interop.Excel.Application xlapp = null;
            Microsoft.Office.Interop.Excel.Workbook workbook = null;
            Microsoft.Office.Interop.Excel.Worksheet worksheet = null;

            try
            {
                xlapp =
                    new Microsoft.Office.Interop.Excel.Application();

                //xlapp.Visible = false;
                xlapp.ScreenUpdating = false;
                xlapp.DisplayAlerts = false;
                xlapp.EnableEvents = false;

                workbook =
                    xlapp.Workbooks.Add();

                worksheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)
                    workbook.Worksheets[1];

                // Excel sheet name max = 31 characters
                if (string.IsNullOrWhiteSpace(sheetName))
                    sheetName = "Report";

                if (sheetName.Length > 31)
                    sheetName = sheetName.Substring(0, 31);

                worksheet.Name = sheetName;

                // =================================================
                // COMPANY HEADER
                // =================================================

                worksheet.Cells[1, 7] = comname;
                worksheet.Cells[2, 7] =
                    address + "     " + mobile;
                worksheet.Cells[4, 7] = reportDate;

                worksheet.Cells[1, 7].Font.Bold = true;
                worksheet.Cells[1, 7].Font.Size = 12;

                worksheet.Cells[4, 7].Font.Bold = true;

                // =================================================
                // POSITIONS
                // =================================================

                int headerRow = 6;

                int rowCount = dtfull.Rows.Count;
                int colCount = exportColumns.Count;

                int firstDataRow = headerRow + 1;
                int lastDataRow = firstDataRow + rowCount - 1;
                int totalRow = lastDataRow + 1;

                // =================================================
                // CREATE ARRAY
                // =================================================

                object[,] excelData =
                    new object[rowCount + 2, colCount];

                // =================================================
                // HEADERS
                // =================================================

                for (int c = 0; c < colCount; c++)
                {
                    excelData[0, c] = headers[c];
                }

                // =================================================
                // DATA
                // =================================================

                for (int r = 0; r < rowCount; r++)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        int sourceColumn =
                            exportColumns[c];

                        object value =
                            dtfull.Rows[r][sourceColumn];

                        if (value == null ||
                            value == DBNull.Value)
                        {
                            excelData[r + 1, c] = "";
                            continue;
                        }

                        if (value is DateTime)
                        {
                            excelData[r + 1, c] =
                                ((DateTime)value).ToOADate();

                            continue;
                        }

                        Type sourceType =
                            dtfull.Columns[sourceColumn].DataType;

                        // =========================================
                        // DECIMAL / DOUBLE
                        // =========================================

                        if (sourceType == typeof(decimal) ||
                            sourceType == typeof(double))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }

                        // =========================================
                        // OTHER NUMBERS
                        // =========================================

                        if (sourceType == typeof(float) ||
                            sourceType == typeof(int) ||
                            sourceType == typeof(long) ||
                            sourceType == typeof(short) ||
                            sourceType == typeof(byte))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }

                        // =========================================
                        // STRING
                        // =========================================

                        string text = value.ToString();

                        if (text.Length > 32767)
                            text = text.Substring(0, 32767);

                        excelData[r + 1, c] = text;
                    }
                }

                // =================================================
                // TOTAL ROW
                // =================================================

                for (int c = 0; c < colCount; c++)
                {
                    object value = totalValues[c];

                    if (value == null ||
                        value == DBNull.Value)
                    {
                        excelData[rowCount + 1, c] = "";
                    }
                    else
                    {
                        Type sourceType =
                            dtfull.Columns[
                                exportColumns[c]].DataType;

                        // IMPORTANT:
                        // Keep decimal/double as NUMBER
                        // so Excel NumberFormat 0.00 works.
                        if (sourceType == typeof(decimal) ||
                            sourceType == typeof(double))
                        {
                            decimal number;

                            if (decimal.TryParse(
                                value.ToString(),
                                out number))
                            {
                                excelData[rowCount + 1, c] =
                                    Convert.ToDouble(number);
                            }
                            else
                            {
                                excelData[rowCount + 1, c] = "";
                            }
                        }
                        else
                        {
                            string text = value.ToString();

                            if (text.Length > 32767)
                                text = text.Substring(0, 32767);

                            excelData[rowCount + 1, c] =
                                text;
                        }
                    }
                }

                // =================================================
                // WRITE ALL DATA - ONE COM OPERATION
                // =================================================

                Microsoft.Office.Interop.Excel.Range writeRange = null;

                try
                {
                    writeRange =
                        worksheet.Range[
                            worksheet.Cells[
                                headerRow, 1],

                            worksheet.Cells[
                                totalRow,
                                colCount]
                        ];

                    writeRange.Value2 = excelData;
                }
                finally
                {
                    if (writeRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(writeRange);
                    }
                }

                // =================================================
                // HEADER FORMAT
                // =================================================

                Microsoft.Office.Interop.Excel.Range headerRange = null;

                try
                {
                    headerRange =
                        worksheet.Range[
                            worksheet.Cells[
                                headerRow, 1],

                            worksheet.Cells[
                                headerRow,
                                colCount]
                        ];

                    headerRange.Font.Name = "Calibri";
                    headerRange.Font.Bold = true;
                    headerRange.Font.Size = 12;

                    headerRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel
                        .XlHAlign.xlHAlignCenter;
                }
                finally
                {
                    if (headerRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(headerRange);
                    }
                }

                // =================================================
                // DECIMAL / DOUBLE DATA = 0.00
                // =================================================

                for (int c = 0; c < colCount; c++)
                {
                    Type dataType =
                        dtfull.Columns[
                            exportColumns[c]].DataType;

                    if (dataType == typeof(decimal) ||
                        dataType == typeof(double))
                    {
                        Microsoft.Office.Interop.Excel.Range range = null;

                        try
                        {
                            range =
                                worksheet.Range[
                                    worksheet.Cells[
                                        firstDataRow,
                                        c + 1],

                                    worksheet.Cells[
                                        lastDataRow,
                                        c + 1]
                                ];

                            range.NumberFormat = "0.00";

                            range.HorizontalAlignment =
                                Microsoft.Office.Interop.Excel
                                .XlHAlign.xlHAlignRight;
                        }
                        finally
                        {
                            if (range != null)
                            {
                                System.Runtime.InteropServices
                                    .Marshal.ReleaseComObject(range);
                            }
                        }
                    }
                }

                // =================================================
                // TOTAL DECIMAL / DOUBLE = 0.00
                // =================================================

                for (int c = 0; c < colCount; c++)
                {
                    Type dataType =
                        dtfull.Columns[
                            exportColumns[c]].DataType;

                    if (dataType == typeof(decimal) ||
                        dataType == typeof(double))
                    {
                        Microsoft.Office.Interop.Excel.Range range = null;

                        try
                        {
                            range =
                                worksheet.Cells[
                                    totalRow,
                                    c + 1];

                            range.NumberFormat = "0.00";

                            range.HorizontalAlignment =
                                Microsoft.Office.Interop.Excel
                                .XlHAlign.xlHAlignRight;
                        }
                        finally
                        {
                            if (range != null)
                            {
                                System.Runtime.InteropServices
                                    .Marshal.ReleaseComObject(range);
                            }
                        }
                    }
                }

                // =================================================
                // TOTAL ROW FORMAT
                // =================================================

                Microsoft.Office.Interop.Excel.Range totalRange = null;

                try
                {
                    totalRange =
                        worksheet.Range[
                            worksheet.Cells[
                                totalRow, 1],

                            worksheet.Cells[
                                totalRow,
                                colCount]
                        ];

                    totalRange.Font.Bold = true;

                    totalRange.Borders[
                        Microsoft.Office.Interop.Excel
                        .XlBordersIndex.xlEdgeTop
                    ].LineStyle =
                        Microsoft.Office.Interop.Excel
                        .XlLineStyle.xlContinuous;
                }
                finally
                {
                    if (totalRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(totalRange);
                    }
                }

                // =================================================
                // DATE FORMAT
                // =================================================

                for (int c = 0; c < colCount; c++)
                {
                    int sourceColumn =
                        exportColumns[c];

                    Type dataType =
                        dtfull.Columns[sourceColumn].DataType;

                    string columnName =
                        dtfull.Columns[sourceColumn].ColumnName;

                    if (dataType == typeof(DateTime) ||
                        columnName == "Date" ||
                        columnName == "fduedate")
                    {
                        Microsoft.Office.Interop.Excel.Range dateRange = null;

                        try
                        {
                            dateRange =
                                worksheet.Range[
                                    worksheet.Cells[
                                        firstDataRow,
                                        c + 1],

                                    worksheet.Cells[
                                        lastDataRow,
                                        c + 1]
                                ];

                            // dateRange.NumberFormat = "dd-mm-yyyy";
                            dateRange.NumberFormatLocal = "dd-mm-yyyy";
                        }
                        finally
                        {
                            if (dateRange != null)
                            {
                                System.Runtime.InteropServices.Marshal
                                    .ReleaseComObject(dateRange);
                            }
                        }
                    }
                }

                // =================================================
                // COLUMN WIDTH
                // =================================================
                //
                // AutoFit is slow.
                // Set a reasonable width instead.
                // =================================================

                for (int c = 1; c <= colCount; c++)
                {
                    Microsoft.Office.Interop.Excel.Range column = null;

                    try
                    {
                        column =
                            worksheet.Columns[c];

                        column.ColumnWidth = 15;
                    }
                    finally
                    {
                        if (column != null)
                        {
                            System.Runtime.InteropServices.Marshal
                                .ReleaseComObject(column);
                        }
                    }
                }

                // =================================================
                // SAVE
                // =================================================

                workbook.SaveAs(
                    fileName,
                    Microsoft.Office.Interop.Excel
                        .XlFileFormat.xlOpenXMLWorkbook);
            }
            finally
            {
                // =================================================
                // CLOSE EXCEL
                // =================================================

                try
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                    }
                }
                catch
                {
                }

                try
                {
                    if (xlapp != null)
                    {
                        xlapp.Quit();
                    }
                }
                catch
                {
                }

                // =================================================
                // RELEASE COM
                // =================================================

                try
                {
                    if (worksheet != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(worksheet);

                        worksheet = null;
                    }
                }
                catch
                {
                }

                try
                {
                    if (workbook != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(workbook);

                        workbook = null;
                    }
                }
                catch
                {
                }

                try
                {
                    if (xlapp != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(xlapp);

                        xlapp = null;
                    }
                }
                catch
                {
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }*/


        private void ExportExcelFile(
    DataTable dtfull,
    string fileName,
    List<string> headers,
    List<int> exportColumns,
    object[] totalValues,
    string comname,
    string address,
    string mobile,
    string reportDate,
    string sheetName)
        {
            Microsoft.Office.Interop.Excel.Application xlapp = null;
            Microsoft.Office.Interop.Excel.Workbook workbook = null;
            Microsoft.Office.Interop.Excel.Worksheet worksheet = null;

            try
            {
                // =========================================================
                // CREATE EXCEL APPLICATION
                // =========================================================

                xlapp = new Microsoft.Office.Interop.Excel.Application();

                xlapp.ScreenUpdating = false;
                xlapp.DisplayAlerts = false;
                xlapp.EnableEvents = false;


                // =========================================================
                // CREATE WORKBOOK
                // =========================================================

                workbook = xlapp.Workbooks.Add();


                // =========================================================
                // GET WORKSHEET
                // =========================================================

                worksheet =
                    (Microsoft.Office.Interop.Excel.Worksheet)
                    workbook.Worksheets[1];


                // =========================================================
                // SHEET NAME
                // =========================================================

                if (string.IsNullOrWhiteSpace(sheetName))
                {
                    sheetName = "SalesInvoice Report";
                }

                if (sheetName.Length > 31)
                {
                    sheetName = sheetName.Substring(0, 31);
                }

                worksheet.Name = sheetName;


                // =========================================================
                // BASIC INFORMATION
                // =========================================================

                int headerRow = 6;

                int rowCount = dtfull.Rows.Count;

                int colCount = exportColumns.Count;

                int firstDataRow = headerRow + 1;

                int lastDataRow;

                if (rowCount > 0)
                {
                    lastDataRow =
                        firstDataRow + rowCount - 1;
                }
                else
                {
                    lastDataRow =
                        headerRow;
                }

                int totalRow =
                    firstDataRow + rowCount;


                // =========================================================
                // ROW 1
                // COMPANY NAME
                // =========================================================

                Microsoft.Office.Interop.Excel.Range companyRange = null;

                try
                {
                    companyRange =
                        worksheet.Range[
                            worksheet.Cells[1, 1],
                            worksheet.Cells[1, colCount]
                        ];

                    companyRange.Merge();

                    companyRange.Value2 =
                        comname ?? "";

                    companyRange.Font.Name =
                        "Calibri";

                    companyRange.Font.Bold =
                        true;

                    companyRange.Font.Size =
                        14;

                    companyRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    companyRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;

                    companyRange.WrapText =
                        false;

                    worksheet.Rows[1].RowHeight =
                        24;
                }
                finally
                {
                    if (companyRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(companyRange);

                        companyRange = null;
                    }
                }


                // =========================================================
                // ROW 2
                // ADDRESS
                // =========================================================

                Microsoft.Office.Interop.Excel.Range addressRange = null;

                try
                {
                    addressRange =
                        worksheet.Range[
                            worksheet.Cells[2, 1],
                            worksheet.Cells[2, colCount]
                        ];

                    addressRange.Merge();


                    // =====================================================
                    // GET ADDRESS
                    // =====================================================

                    string addressText =
                        address ?? "";


                   

                    addressText =
                        addressText.Replace("\\r\\n", "\r\n");


                    // =====================================================
                    // Convert literal /r/n
                    // =====================================================

                    addressText =
                        addressText.Replace("/r/n", "\r\n");


                    // =====================================================
                    // Convert literal \n
                    // =====================================================

                    addressText =
                        addressText.Replace("\\n", "\r\n");


                    // =====================================================
                    // Convert Unix newline
                    // =====================================================

                    addressText =
                        addressText.Replace("\r\n", "\n");


                    // =====================================================
                    // Normalize all line breaks
                    // =====================================================

                    addressText =
                        addressText.Replace("\r", "\n");


                    // =====================================================
                    // WRITE ADDRESS
                    // =====================================================

                    addressRange.Value2 =
                        addressText;


                    // =====================================================
                    // FONT
                    // =====================================================

                    addressRange.Font.Name =
                        "Calibri";

                    addressRange.Font.Size =
                        11;


                    // =====================================================
                    // ALIGNMENT
                    // =====================================================

                    addressRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    addressRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                    // =====================================================
                    // IMPORTANT
                    //
                    // ENABLE WRAP TEXT
                    // =====================================================

                    addressRange.WrapText =
                        true;


                    // =====================================================
                    // FIND NUMBER OF LINES
                    // =====================================================

                    int addressLines = 1;


                    if (!string.IsNullOrWhiteSpace(addressText))
                    {
                        addressLines =
                            addressText.Split(
                                new string[] { "\n" },
                                StringSplitOptions.None
                            ).Length;
                    }


                    // =====================================================
                    // CALCULATE ROW HEIGHT
                    // =====================================================

                    double addressHeight =
                        addressLines * 18;


                    // Minimum height
                    if (addressHeight < 20)
                    {
                        addressHeight = 20;
                    }


                    // Maximum height
                    if (addressHeight > 120)
                    {
                        addressHeight = 120;
                    }


                    worksheet.Rows[2].RowHeight =
                        addressHeight;
                }
                finally
                {
                    if (addressRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(addressRange);

                        addressRange = null;
                    }
                }


                // =========================================================
                // ROW 3
                // MOBILE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range mobileRange = null;

                try
                {
                    mobileRange =
                        worksheet.Range[
                            worksheet.Cells[3, 1],
                            worksheet.Cells[3, colCount]
                        ];

                    mobileRange.Merge();

                    mobileRange.Value2 =
                        "Mobile : " + (mobile ?? "");


                    mobileRange.Font.Name =
                        "Calibri";

                    mobileRange.Font.Size =
                        11;


                    mobileRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    mobileRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                    mobileRange.WrapText =
                        false;


                    worksheet.Rows[3].RowHeight =
                        20;
                }
                finally
                {
                    if (mobileRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(mobileRange);

                        mobileRange = null;
                    }
                }


                // =========================================================
                // ROW 4
                // FROM DATE / TO DATE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range dateRange = null;

                try
                {
                    dateRange =
                        worksheet.Range[
                            worksheet.Cells[4, 1],
                            worksheet.Cells[4, colCount]
                        ];

                    dateRange.Merge();

                    dateRange.Value2 =
                        reportDate ?? "";


                    dateRange.Font.Name =
                        "Calibri";

                    dateRange.Font.Bold =
                        true;

                    dateRange.Font.Size =
                        11;


                    dateRange.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                    dateRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                    dateRange.WrapText =
                        false;


                    worksheet.Rows[4].RowHeight =
                        20;
                }
                finally
                {
                    if (dateRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(dateRange);

                        dateRange = null;
                    }
                }


                // =========================================================
                // ROW 5
                // SPACE
                // =========================================================

                worksheet.Rows[5].RowHeight =
                    8;


                // =========================================================
                // CREATE DATA ARRAY
                // =========================================================

                object[,] excelData =
                    new object[rowCount + 2, colCount];


                // =========================================================
                // COLUMN HEADERS
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    excelData[0, c] =
                        headers[c];
                }


                // =========================================================
                // DATA
                // =========================================================

                for (int r = 0; r < rowCount; r++)
                {
                    for (int c = 0; c < colCount; c++)
                    {
                        int sourceColumn =
                            exportColumns[c];


                        object value =
                            dtfull.Rows[r][sourceColumn];


                        // =================================================
                        // NULL
                        // =================================================

                        if (value == null ||
                            value == DBNull.Value)
                        {
                            excelData[r + 1, c] =
                                "";

                            continue;
                        }


                        Type sourceType =
                            dtfull.Columns[
                                sourceColumn].DataType;


                        string columnName =
                            dtfull.Columns[
                                sourceColumn].ColumnName;


                        // =================================================
                        // CHECK DATE
                        // =================================================

                        bool isDateColumn =
                            sourceType == typeof(DateTime) ||

                            columnName.Equals(
                                "Date",
                                StringComparison.OrdinalIgnoreCase) ||

                            columnName.Equals(
                                "fdate",
                                StringComparison.OrdinalIgnoreCase) ||

                            columnName.Equals(
                                "fduedate",
                                StringComparison.OrdinalIgnoreCase) ||

                            columnName.Equals(
                                "Due Date",
                                StringComparison.OrdinalIgnoreCase);


                        // =================================================
                        // DATE
                        // =================================================

                        if (isDateColumn)
                        {
                            DateTime dateValue;

                            bool parsed =
                                false;


                            // ------------------------------------------------
                            // ALREADY DATETIME
                            // ------------------------------------------------

                            if (value is DateTime)
                            {
                                dateValue =
                                    (DateTime)value;

                                parsed =
                                    true;
                            }
                            else
                            {
                                string dateText =
                                    value.ToString().Trim();

                                dateValue =
                                    DateTime.MinValue;


                                // yyyy-MM-dd
                                parsed =
                                    DateTime.TryParseExact(
                                        dateText,
                                        "yyyy-MM-dd",
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.None,
                                        out dateValue);


                                // yyyy-MM-dd HH:mm:ss
                                if (!parsed)
                                {
                                    parsed =
                                        DateTime.TryParseExact(
                                            dateText,
                                            "yyyy-MM-dd HH:mm:ss",
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out dateValue);
                                }


                                // dd-MM-yyyy
                                if (!parsed)
                                {
                                    parsed =
                                        DateTime.TryParseExact(
                                            dateText,
                                            "dd-MM-yyyy",
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out dateValue);
                                }


                                // dd/MM/yyyy
                                if (!parsed)
                                {
                                    parsed =
                                        DateTime.TryParseExact(
                                            dateText,
                                            "dd/MM/yyyy",
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out dateValue);
                                }


                                // yyyy/MM/dd
                                if (!parsed)
                                {
                                    parsed =
                                        DateTime.TryParseExact(
                                            dateText,
                                            "yyyy/MM/dd",
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out dateValue);
                                }


                                // Last option
                                if (!parsed)
                                {
                                    parsed =
                                        DateTime.TryParse(
                                            dateText,
                                            out dateValue);
                                }
                            }


                            // =================================================
                            // WRITE DATE
                            // =================================================

                            if (parsed)
                            {
                                excelData[r + 1, c] =
                                    dateValue.ToOADate();
                            }
                            else
                            {
                                excelData[r + 1, c] =
                                    "";
                            }

                            continue;
                        }


                        // =================================================
                        // DECIMAL
                        // =================================================

                        if (sourceType == typeof(decimal))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }


                        // =================================================
                        // DOUBLE
                        // =================================================

                        if (sourceType == typeof(double))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }


                        // =================================================
                        // FLOAT
                        // =================================================

                        if (sourceType == typeof(float))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }


                        // =================================================
                        // INTEGER
                        // =================================================

                        if (sourceType == typeof(int) ||
                            sourceType == typeof(long) ||
                            sourceType == typeof(short) ||
                            sourceType == typeof(byte))
                        {
                            excelData[r + 1, c] =
                                Convert.ToDouble(value);

                            continue;
                        }


                        // =================================================
                        // STRING
                        // =================================================

                        string text =
                            value.ToString();


                        if (text.Length > 32767)
                        {
                            text =
                                text.Substring(
                                    0,
                                    32767);
                        }


                        excelData[r + 1, c] =
                            text;
                    }
                }


                // =========================================================
                // TOTAL ROW
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    object value =
                        totalValues[c];


                    if (value == null ||
                        value == DBNull.Value)
                    {
                        excelData[rowCount + 1, c] =
                            "";

                        continue;
                    }


                    Type sourceType =
                        dtfull.Columns[
                            exportColumns[c]].DataType;


                    // =====================================================
                    // DECIMAL / DOUBLE TOTAL
                    // =====================================================

                    if (sourceType == typeof(decimal) ||
                        sourceType == typeof(double))
                    {
                        decimal number;


                        if (decimal.TryParse(
                            value.ToString(),
                            out number))
                        {
                            excelData[rowCount + 1, c] =
                                Convert.ToDouble(number);
                        }
                        else
                        {
                            excelData[rowCount + 1, c] =
                                "";
                        }
                    }
                    else
                    {
                        string totalText =
                            value.ToString();


                        if (totalText.Length > 32767)
                        {
                            totalText =
                                totalText.Substring(
                                    0,
                                    32767);
                        }


                        excelData[rowCount + 1, c] =
                            totalText;
                    }
                }


                // =========================================================
                // WRITE DATA TO EXCEL AT ONCE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range writeRange = null;

                try
                {
                    writeRange =
                        worksheet.Range[
                            worksheet.Cells[
                                headerRow,
                                1],

                            worksheet.Cells[
                                totalRow,
                                colCount]
                        ];


                    writeRange.Value2 =
                        excelData;
                }
                finally
                {
                    if (writeRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(writeRange);

                        writeRange = null;
                    }
                }


                // =========================================================
                // HEADER FORMAT
                // =========================================================

                Microsoft.Office.Interop.Excel.Range excelHeader = null;

                try
                {
                    excelHeader =
                        worksheet.Range[
                            worksheet.Cells[
                                headerRow,
                                1],

                            worksheet.Cells[
                                headerRow,
                                colCount]
                        ];


                    excelHeader.Font.Name =
                        "Calibri";

                    excelHeader.Font.Bold =
                        true;

                    excelHeader.Font.Size =
                        11;


                    excelHeader.HorizontalAlignment =
                        Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;


                    excelHeader.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;


                    excelHeader.WrapText =
                        true;


                    worksheet.Rows[headerRow].RowHeight =
                        25;
                }
                finally
                {
                    if (excelHeader != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(excelHeader);

                        excelHeader = null;
                    }
                }


                // =========================================================
                // DATA ALIGNMENT
                // =========================================================

                Microsoft.Office.Interop.Excel.Range allDataRange = null;

                try
                {
                    if (rowCount > 0)
                    {
                        allDataRange =
                            worksheet.Range[
                                worksheet.Cells[
                                    firstDataRow,
                                    1],

                                worksheet.Cells[
                                    lastDataRow,
                                    colCount]
                            ];


                        allDataRange.VerticalAlignment =
                            Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;
                    }
                }
                finally
                {
                    if (allDataRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(allDataRange);

                        allDataRange = null;
                    }
                }


                // =========================================================
                // DATE FORMAT
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    int sourceColumn =
                        exportColumns[c];


                    Type dataType =
                        dtfull.Columns[
                            sourceColumn].DataType;


                    string columnName =
                        dtfull.Columns[
                            sourceColumn].ColumnName;


                    bool isDateColumn =
                        dataType == typeof(DateTime) ||

                        columnName.Equals(
                            "Date",
                            StringComparison.OrdinalIgnoreCase) ||

                        columnName.Equals(
                            "fdate",
                            StringComparison.OrdinalIgnoreCase) ||

                        columnName.Equals(
                            "fduedate",
                            StringComparison.OrdinalIgnoreCase) ||

                        columnName.Equals(
                            "Due Date",
                            StringComparison.OrdinalIgnoreCase);


                    if (isDateColumn)
                    {
                        Microsoft.Office.Interop.Excel.Range dateColumnRange = null;

                        try
                        {
                            if (rowCount > 0)
                            {
                                dateColumnRange =
                                    worksheet.Range[
                                        worksheet.Cells[
                                            firstDataRow,
                                            c + 1],

                                        worksheet.Cells[
                                            lastDataRow,
                                            c + 1]
                                    ];


                                dateColumnRange.NumberFormat =
                                    "dd-mm-yyyy";


                                dateColumnRange.HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                            }
                        }
                        finally
                        {
                            if (dateColumnRange != null)
                            {
                                System.Runtime.InteropServices.Marshal
                                    .ReleaseComObject(dateColumnRange);

                                dateColumnRange = null;
                            }
                        }
                    }
                }


                // =========================================================
                // DECIMAL FORMAT
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    Type dataType =
                        dtfull.Columns[
                            exportColumns[c]].DataType;


                    if (dataType == typeof(decimal) ||
                        dataType == typeof(double) ||
                        dataType == typeof(float))
                    {
                        Microsoft.Office.Interop.Excel.Range numberRange = null;

                        try
                        {
                            if (rowCount > 0)
                            {
                                numberRange =
                                    worksheet.Range[
                                        worksheet.Cells[
                                            firstDataRow,
                                            c + 1],

                                        worksheet.Cells[
                                            lastDataRow,
                                            c + 1]
                                    ];


                                numberRange.NumberFormat =
                                    "0.00";


                                numberRange.HorizontalAlignment =
                                    Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                            }
                        }
                        finally
                        {
                            if (numberRange != null)
                            {
                                System.Runtime.InteropServices.Marshal
                                    .ReleaseComObject(numberRange);

                                numberRange = null;
                            }
                        }
                    }
                }


                // =========================================================
                // TOTAL ROW FORMAT
                // =========================================================

                Microsoft.Office.Interop.Excel.Range totalRange = null;

                try
                {
                    totalRange =
                        worksheet.Range[
                            worksheet.Cells[
                                totalRow,
                                1],

                            worksheet.Cells[
                                totalRow,
                                colCount]
                        ];


                    totalRange.Font.Bold =
                        true;


                    totalRange.Borders[
                        Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop
                    ].LineStyle =
                        Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;


                    totalRange.VerticalAlignment =
                        Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignCenter;
                }
                finally
                {
                    if (totalRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(totalRange);

                        totalRange = null;
                    }
                }


                // =========================================================
                // TOTAL NUMBER FORMAT
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    Type dataType =
                        dtfull.Columns[
                            exportColumns[c]].DataType;


                    if (dataType == typeof(decimal) ||
                        dataType == typeof(double) ||
                        dataType == typeof(float))
                    {
                        Microsoft.Office.Interop.Excel.Range totalNumberRange = null;

                        try
                        {
                            totalNumberRange =
                                worksheet.Cells[
                                    totalRow,
                                    c + 1];


                            totalNumberRange.NumberFormat =
                                "0.00";


                            totalNumberRange.HorizontalAlignment =
                                Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                        }
                        finally
                        {
                            if (totalNumberRange != null)
                            {
                                System.Runtime.InteropServices.Marshal
                                    .ReleaseComObject(totalNumberRange);

                                totalNumberRange = null;
                            }
                        }
                    }
                }


                // =========================================================
                // SAFE COLUMN WIDTH
                // =========================================================
                //
                // IMPORTANT:
                //
                // NO AutoFit()
                //
                // This avoids:
                //
                // "AutoFit method of Range class failed"
                //
                // =========================================================

                for (int c = 0; c < colCount; c++)
                {
                    int maxLength = 0;


                    // =====================================================
                    // HEADER LENGTH
                    // =====================================================

                    if (headers != null &&
                        c < headers.Count &&
                        headers[c] != null)
                    {
                        string headerText =
                            headers[c].ToString();


                        if (headerText.Length > maxLength)
                        {
                            maxLength =
                                headerText.Length;
                        }
                    }


                    // =====================================================
                    // DATA LENGTH
                    // =====================================================

                    for (int r = 0; r < rowCount; r++)
                    {
                        object value =
                            dtfull.Rows[r][
                                exportColumns[c]];


                        if (value == null ||
                            value == DBNull.Value)
                        {
                            continue;
                        }


                        string text;


                        if (value is DateTime)
                        {
                            text =
                                ((DateTime)value)
                                .ToString("dd-MM-yyyy");
                        }
                        else
                        {
                            text =
                                value.ToString();
                        }


                        // Do not allow very long text
                        if (text.Length > 25)
                        {
                            text =
                                text.Substring(
                                    0,
                                    25);
                        }


                        if (text.Length > maxLength)
                        {
                            maxLength =
                                text.Length;
                        }
                    }


                    // =====================================================
                    // TOTAL LENGTH
                    // =====================================================

                    if (totalValues != null &&
                        c < totalValues.Length &&
                        totalValues[c] != null &&
                        totalValues[c] != DBNull.Value)
                    {
                        string totalText =
                            totalValues[c].ToString();


                        if (totalText.Length > 25)
                        {
                            totalText =
                                totalText.Substring(
                                    0,
                                    25);
                        }


                        if (totalText.Length > maxLength)
                        {
                            maxLength =
                                totalText.Length;
                        }
                    }


                    // =====================================================
                    // CALCULATE WIDTH
                    // =====================================================

                    double width =
                        maxLength + 2;


                    // Minimum
                    if (width < 10)
                    {
                        width = 10;
                    }


                    // Maximum
                    if (width > 22)
                    {
                        width = 22;
                    }


                    // =====================================================
                    // SET WIDTH
                    // =====================================================

                    Microsoft.Office.Interop.Excel.Range columnRange = null;

                    try
                    {
                        columnRange =
                            worksheet.Columns[c + 1];


                        columnRange.ColumnWidth =
                            width;
                    }
                    finally
                    {
                        if (columnRange != null)
                        {
                            System.Runtime.InteropServices.Marshal
                                .ReleaseComObject(columnRange);

                            columnRange = null;
                        }
                    }
                }


                // =========================================================
                // BORDERS FOR REPORT TABLE
                // =========================================================

                Microsoft.Office.Interop.Excel.Range tableRange = null;

                try
                {
                    tableRange =
                        worksheet.Range[
                            worksheet.Cells[
                                headerRow,
                                1],

                            worksheet.Cells[
                                totalRow,
                                colCount]
                        ];


                    tableRange.Borders.LineStyle =
                        Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;


                    tableRange.Borders.Weight =
                        Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;
                }
                finally
                {
                    if (tableRange != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(tableRange);

                        tableRange = null;
                    }
                }


                // =========================================================
                // FREEZE HEADER ROW
                // =========================================================

                try
                {
                    Microsoft.Office.Interop.Excel.Range freezeRange = null;

                    try
                    {
                        freezeRange =
                            worksheet.Cells[
                                firstDataRow,
                                1];

                        freezeRange.Select();

                        xlapp.ActiveWindow.FreezePanes =
                            true;
                    }
                    finally
                    {
                        if (freezeRange != null)
                        {
                            System.Runtime.InteropServices.Marshal
                                .ReleaseComObject(freezeRange);

                            freezeRange = null;
                        }
                    }
                }
                catch
                {
                    // Ignore freeze pane error
                }


                // =========================================================
                // PAGE SETUP
                // =========================================================

                try
                {
                    worksheet.PageSetup.Orientation =
                        Microsoft.Office.Interop.Excel.XlPageOrientation.xlLandscape;


                    worksheet.PageSetup.Zoom =
                        false;


                    worksheet.PageSetup.FitToPagesWide =
                        1;


                    worksheet.PageSetup.FitToPagesTall =
                        false;


                    worksheet.PageSetup.LeftMargin =
                        xlapp.InchesToPoints(0.25);


                    worksheet.PageSetup.RightMargin =
                        xlapp.InchesToPoints(0.25);


                    worksheet.PageSetup.TopMargin =
                        xlapp.InchesToPoints(0.40);


                    worksheet.PageSetup.BottomMargin =
                        xlapp.InchesToPoints(0.40);


                    worksheet.PageSetup.CenterHorizontally =
                        true;
                }
                catch
                {
                    // Ignore page setup errors
                }


                // =========================================================
                // SAVE EXCEL FILE
                // =========================================================

                workbook.SaveAs(
                    fileName,
                    Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);


                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;


                mfrmu1.StartPosition =
                FormStartPosition.CenterScreen;

                mfrmu1.ShowDialog();
            }
            catch (Exception ex)
            {

                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;

                MessageBox.Show(
                    "Excel Export Error\r\n\r\n" +
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // =========================================================
                // CLOSE WORKBOOK
                // =========================================================

                try
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                    }
                }
                catch
                {
                }


                // =========================================================
                // QUIT EXCEL
                // =========================================================

                try
                {
                    if (xlapp != null)
                    {
                        xlapp.Quit();
                    }
                }
                catch
                {
                }


                // =========================================================
                // RELEASE WORKSHEET
                // =========================================================

                try
                {
                    if (worksheet != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(worksheet);

                        worksheet = null;
                    }
                }
                catch
                {
                }


                // =========================================================
                // RELEASE WORKBOOK
                // =========================================================

                try
                {
                    if (workbook != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(workbook);

                        workbook = null;
                    }
                }
                catch
                {
                }


                // =========================================================
                // RELEASE EXCEL
                // =========================================================

                try
                {
                    if (xlapp != null)
                    {
                        System.Runtime.InteropServices.Marshal
                            .ReleaseComObject(xlapp);

                        xlapp = null;
                    }
                }
                catch
                {
                }


                // =========================================================
                // CLEAN COM
                // =========================================================

                GC.Collect();
                GC.WaitForPendingFinalizers();

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }




        private void btn_add_Click(object sender, EventArgs e)
        {
            /*dgv_rpt.Rows.Add();
            for(int i=0;i<dgv_rpt.Rows.Count;i++)
            {

            }*/
        }

        private void dgv_rpt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dgv_rpt_CellLeave(object sender, DataGridViewCellEventArgs e)
        {

          
           /* for (int i = 0; i < dgv_rpt.Rows.Count; i++)
            {
                if (dgv_rpt.Rows[i].Cells[0].Value != null && dgv_rpt.Rows[i].Cells[1].Value != null)
                {
                    repsetting.getcolumnnameall(dgv_rpt);
                }
            }*/
            //dgv_rpt.Rows.Add();
          /* for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                {
                if (dgv_rpt.Rows[i].Cells[0].Value !=null && dgv_rpt.Rows[i].Cells[1].Value != null)
                {
                    //dgv_rpt.Rows[i].Cells[0] = dgv_rpt.Rows[0].Cells[0];
                    
                    gridviewload();

                    if (dt_frmdt != null || dt_todate != null)
                            {
                        repsetting.dtfmt(dgv_repsetting, dt_frmdt, dt_todate, btn_next, btn_prev, i,dgv_rpt);
                        // return;
                    }

                    repsetting.getcolumnnameall(dgv_rpt);
                }
               

            }*/



        }

        private void dgv_rpt_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
             //dgv_repsetting.Refresh();

           
             // repsetting.getcolumnnameall(dgv_rpt);
            //repsetting.getcolumnname(dgv_rpt);
            
           
               // }
            //}

          
        }

        private void dgv_rpt_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
           // repsetting.getcolumnnameall(dgv_rpt);
        }
        private void gridviewload()
        {
            string dunme = "";
            string conme = "";
            string type = "";
            string emcolum="";
            string emptycol = "";
            string group="";
          
          

            try
            {

                /*for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                {
                    //dgv_rpt.Rows[0].Cells[0].Value = (i + 1).ToString();

              
                            if (dgv_rpt.Rows[i].Cells[1].Value != null && dgv_rpt.Rows[i].Cells[2].Value != null && dgv_rpt.Rows[i].Cells[3].Value != null)
                            {

                                conme = dgv_rpt.Rows[i].Cells[1].Value.ToString();

                                dunme = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                                type = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                                //string sid = dgv_rpt.Rows[0].Cells[0].Value.ToString();
                                //dgv_rpt.Rows[i].Cells[0] = dgv_rpt.Rows[0].Cells[0];
                                //conme = dgv_rpt.Rows[i].Cells[0].Value.ToString().Substring(0, dgv_rpt.Rows[i].Cells[0].Value.ToString().IndexOf("("));

                                //conme = dgv_rpt.Rows[i].Cells[0].Value.ToString();

                                //dunme = dgv_rpt.Rows[i].Cells[1].Value.ToString();
                               // emptycol += conme + " as '" + dunme + "',";
                                emptycol += conme +",";
                               
                                


                            }
                        }

                emptycol = emptycol.TrimEnd(',');
               // group = group.TrimEnd(',');
               // group = "group by " + group;
                emcolum = "select " + emptycol + samquery;
              

                MessageBox.Show(emcolum);*/
                
                 emcolum =mquery;
                //emcolum = col;
                //MessageBox.Show(emcolum);
                //repsetting.emptycolumn(query, flg);
                /*string[] separatorss = { "," };
               String[] strlistt = emcolum.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                //string[] filesp = s.Split(new string[] { "??????????!!!!!!!!!" }, StringSplitOptions.None);
                int fs = strlistt.Count();

                if (radbtn_summary.Checked == false)
                {
                    
                    for (int i = 0; i < fs; i++)
                    {
                        string bfcolum = strlistt[i].Substring(0, strlistt[i].IndexOf("as"));


                        string colnaf = bfcolum.Substring(bfcolum.IndexOf("(") + 1);

                        string colnbef = colnaf.Substring(0, colnaf.IndexOf(")"));



                        group += bfcolum + " as " + colnbef + ",";
                    }
                    group = group.TrimEnd(',');
                    emptycol = "with cte as(select *from flview_datareport),cte2 as " + customheaderquery + " ,cte3 as " + extrabodyquery + " ,cte4 as(select *from cte inner join cte2 on cte.fhid=cte2.fcustomid inner join cte3 on cte.fbid=cte3.feid) select  " + group + samquery;

                }
                else if (radbtn_summary.Checked == true)
                {
                    if (cmb_salpur.SelectedIndex == 0)
                    {
                        for (int i = 0; i < fs; i++)
                        {
                            string bfcolum = strlistt[i].Substring(0, strlistt[i].IndexOf("as"));


                            //string colnaf = bfcolum.Substring(bfcolum.IndexOf("(") + 1);

                            //string colnbef = colnaf.Substring(0, colnaf.IndexOf(")"));



                            group += bfcolum + " as " + bfcolum + ",";
                        }
                    }

                    else if (cmb_salpur.SelectedIndex >3  )
                    {
                        if (cmb_filter.SelectedItem == "where" || cmb_filter.SelectedItem == "like" || cmb_filter.SelectedItem == null)
                        {
                            for (int i = 0; i < fs; i++)
                            {
                                string bfcolum = strlistt[i].Substring(0, strlistt[i].IndexOf("as"));


                                //string colnaf = bfcolum.Substring(bfcolum.IndexOf("(") + 1);

                                //string colnbef = colnaf.Substring(0, colnaf.IndexOf(")"));



                                group += bfcolum + " as " + bfcolum + ",";
                            }
                        }
                        else
                        {
                            for (int i = 0; i < fs; i++)
                            {
                                string bfcolum = strlistt[i].Substring(0, strlistt[i].IndexOf("as"));


                                string colnaf = bfcolum.Substring(bfcolum.IndexOf("(") + 1);

                                string colnbef = colnaf.Substring(0, colnaf.IndexOf(")"));



                                group += bfcolum + " as " + colnbef + ",";
                            }
                        }
                    }

                    else 
                    {
                        emcolum = "";
                        emcolum = datewise;
                        string[] sep = { ";" };
                       // MessageBox.Show(emcolum);
                        String[] strlit = emcolum.Split(sep, StringSplitOptions.RemoveEmptyEntries);
                        //string[] filesp = s.Split(new string[] { "??????????!!!!!!!!!" }, StringSplitOptions.None);
                        int fss = strlit.Count();
                        for (int i = 0; i < fss; i++)
                        {
                            //MessageBox.Show(strlit[i]);
                            string bfcolum = strlit[i].Substring(0, strlit[i].IndexOf("as"));


                            string colnaf = bfcolum.Substring(bfcolum.IndexOf("(") + 1);

                            string colnbef = colnaf.Substring(0, colnaf.IndexOf(")"));



                            group += bfcolum + " as " + colnbef + ",";
                        }
                    }
                    group = group.TrimEnd(',');
                    emptycol = "with cte as(select *from flview_datareport),cte2 as " + customheaderquery + " ,cte3 as " + extrabodyquery + " ,cte4 as(select *from cte inner join cte2 on cte.fhid=cte2.fcustomid inner join cte3 on cte.fbid=cte3.feid) select  " + group + samquery;
                    
                }

                //MessageBox.Show(group);
                MessageBox.Show(emptycol);
                repsetting.emptycolumn(emptycol, flg);*/
                //repsetting.Loadrole(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, query, flg, lbl_totapage,  dgv_rpt, dgv_tot);
                 repvch.Loadrole(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, emcolum, flg, lbl_totapage, dgv_rpt, dgv_tot, voucherflg, specificcolumn);

            
            }
            catch { }

        }
      

        private void dt_todate_Leave(object sender, EventArgs e)
        {
            if (dt_frmdt != null || dt_todate != null)
            {
                int a = 0;

                    
                btn_submit.PerformClick();
                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                dtime2 = dt_todate.Value.Date;
              

               
            }
            /*
            //2026//
            querycrete();
            //2026//
            */

        }

        private void redbtn_voucherwise_CheckedChanged(object sender, EventArgs e)
        {
            foreach (Control rd in grp_rpt.Controls)
            {

                if (rd.GetType() == typeof(RadioButton))
                {
                    rbtn = rd.Text;
                    if (((RadioButton)rd).Text == "Voucher Wise")
                    {
                        RadioButton c = rd as RadioButton;
                        if (c.Checked == true)
                        {
                            cmb_salpur.Hide();
                            /*
                            //2026//
                            querycrete();
                            //2026//
                            */

        }
                        else
                        {
                            cmb_salpur.Show();
                            /*
                            //2026//
                            querycrete();
                            //2026//
                            */
                        }

                    }

                }
            }
        }


        private void rdbtnreport()
        {
            foreach (Control rd in grp_rpt.Controls)
            {

                if (rd.GetType() == typeof(RadioButton))
                {
                    if (((RadioButton)rd).Text == "Voucher Wise")
                    {
                        RadioButton c = rd as RadioButton;
                        if (c.Checked == true)
                        {
                            cmb_salpur.Show();
                        }
                        else
                        {
                            cmb_salpur.Hide();
                        }

                    }

                }

            }
        }
        private void grp_rpt_Enter(object sender, EventArgs e)
        {
          

            /*foreach (Control rd in grp_rpt.Controls)
            {

                if (rd.GetType() == typeof(RadioButton))
                {
                    if (((RadioButton)rd).Text == "Voucher Wise")
                    {
                        RadioButton c = rd as RadioButton;
                        if (c.Checked==true)
                        {
                        cmb_salpur.Show();
                         }
                            else 
                    {
                        cmb_salpur.Hide();
                    }

                    }
                    
                }



            }*/
        }

        private void radbtn_summary_CheckedChanged(object sender, EventArgs e)
        {





            cmb_salpur.SelectedIndex = 1;
            foreach (Control rd in grp_rpt.Controls)
            {

                if (rd.GetType() == typeof(RadioButton))
                {
                    rbtn = rd.Text;
                    if (((RadioButton)rd).Text == "Summary")
                    {
                        RadioButton c = rd as RadioButton;
                        if (c.Checked == true)
                        {
                            cmb_salpur.Show();
                            /*
                            //2026//
                            querycrete();
                            //2026//
                            */
                        }

                    }
                    

                }
            }
        }

        private void cmb_salpur_Leave(object sender, EventArgs e)

        {
           /* if(cmb_salpur.Items.ToString()=="Account")
            {
                cmb_Dfdebitacc1.Show();
                lbl_account.Show();
            }
            else
            {
                cmb_Dfdebitacc1.Hide();
                lbl_account.Hide();
            }
            if(cmb_salpur.Items.ToString()=="Product")
            {
                cmb_Dfprodid1.Show();
                lbl_Productname.Show();
            }
            else
            {
                cmb_Dfprodid1.Hide();
                lbl_Productname.Hide();
            }
            if(cmb_salpur.Items.ToString()=="Costcenter")
            {
                cmb_Dfcostcenter1.Show();
                lbl_costcenter.Show();
            }
            else
            {
                cmb_Dfcostcenter1.Hide();
                lbl_costcenter.Hide();
            }
            if(cmb_salpur.Items.ToString()=="Warehouse")
            {
                cmb_Dfwarehouse1.Show();
                lbl_Warehouse.Show();
            }
            else
            {
                cmb_Dfwarehouse1.Hide();
                lbl_Warehouse.Hide();
            }*/
        }

        private void cmb_salpur_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            //2026//
            if (radbtn_summary.Checked == true)
            {
               

                if (cmb_salpur.SelectedIndex == 0)
                {
                    
                    querycrete();
                }


                else if (cmb_salpur.SelectedIndex == 1)
                {
                    
                    querycrete();



                }
                else if (cmb_salpur.SelectedItem == "Weekly")
                {
                    
                    querycrete();
                }
                else if (cmb_salpur.SelectedItem == "Annually")
                {
                    
                    querycrete();
                }
                else if (cmb_salpur.SelectedItem == "Detail")
                {
                  
                    querycrete();
                }
                else if (cmb_salpur.SelectedItem == "Account1")
                {
                    
                    querycrete();
                }
                else if (cmb_salpur.SelectedItem == "Account2")
                {
                   
                    querycrete();
                }
                else if (cmb_salpur.SelectedItem == "Product")
                {
                    
                    querycrete();
                }
                 else if (cmb_salpur.SelectedItem == "Costcenter")
                {
                    querycrete();
                }
                 else if (cmb_salpur.SelectedItem == "Warehouse")
                {
                    querycrete();
                }
                

            }
            //2026//
            */

        }

        private void btn_srt_Click(object sender, EventArgs e)
        {
            try
            {

                //repsetting.start(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, query, lbl_totapage,dgv_tot);
                repvch.start(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, query, lbl_totapage, dgv_tot, voucherflg, specificcolumn);
            }
            catch { }
        }

        private void btn_end_Click(object sender, EventArgs e)
        {
            try
            {

                //repsetting.end(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot);
                repvch.end(dgv_repsetting, btn_next, btn_prev, btn_srt, btn_end, lbl_totapage, dgv_tot, voucherflg, specificcolumn);
                //repvch
            }
            catch { }
        }

        private void dgv_rpt_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
           /* using (SolidBrush b = new SolidBrush(((DataGridView)sender).RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }*/
        }

        private void dgv_repsetting_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            /*using (SolidBrush b = new SolidBrush(((DataGridView)sender).RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }*/
        }

        private void dgv_repsetting_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            /*if (redbtn_voucherwise.Checked == false)
            {
                foreach (DataGridViewRow row in dgv_repsetting.Rows)
                {
                    dgv_repsetting.Rows[row.Index].HeaderCell.Value = string.Format("{0}  ", row.Index + 1).ToString();
                    row.Height = 25;
                }
            }*/
        }

        private void frm_reportsetting_report_Shown(object sender, EventArgs e)
        {
            try
            {
                dgv_repsetting.Columns["fbid"].Visible = false;
                

            }
            catch
            {

            }

            try
            {
                dgv_repsetting.Columns["InvNoCodingTera"].Visible = false;


            }
            catch
            {

            }
            try
            {
                dgv_repsetting.Columns["fvchindex"].Visible = false;


            }
            catch
            {

            }
            try
            {
                dgv_repsetting.Columns["ffinid"].Visible = false;


            }
            catch
            {

            }




            try
            {
                dgv_tot.Columns["fbid"].Visible = false;


            }
            catch
            {

            }

            try
            {
                dgv_tot.Columns["InvNoCodingTera"].Visible = false;


            }
            catch
            {

            }
            try
            {
                dgv_tot.Columns["fvchindex"].Visible = false;


            }
            catch
            {

            }
            try
            {
                dgv_tot.Columns["ffinid"].Visible = false;


            }
            catch
            {

            }

           
        }

        private void dgv_rpt_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void dt_frmdt_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lbl_fromdte_Click(object sender, EventArgs e)
        {

        }

        private void pnl_tot_MouseUp(object sender, MouseEventArgs e)
        {
           // _Offset = Point.Empty;
        }

        private void pnl_tot_MouseDown(object sender, MouseEventArgs e)
        {
           /* if (e.Button == MouseButtons.Left)
            {
                _Offset = new Point(e.X, e.Y);
            }*/
        }

        private void pnl_tot_MouseMove(object sender, MouseEventArgs e)
        {
           /* if (_Offset != Point.Empty)
            {
                Point newlocation = pnl_tot.Location;
                newlocation.X += e.X - _Offset.X;
                newlocation.Y += e.Y - _Offset.Y;
                pnl_tot.Location = newlocation;
            }*/
        }

        private void dgv_tot_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void dgv_tot_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_tot_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void dgv_repsetting_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll && dgv_repsetting.Rows.Count > 0 && dgv_tot.Rows.Count >= 0)
            {
                dgv_tot.HorizontalScrollingOffset = dgv_repsetting.HorizontalScrollingOffset;
            }
            //dgv_tot.AllowUserToOrderColumns = true;
           // dgv_tot.AllowUserToResizeColumns = true;
        }

        private void dgv_tot_Scroll_1(object sender, ScrollEventArgs e)
        {
            
        }

        private void dgv_tot_Scroll_2(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll && dgv_tot.Rows.Count > 0 && dgv_repsetting.Rows.Count >= 0)
            {
                dgv_repsetting.HorizontalScrollingOffset = dgv_tot.HorizontalScrollingOffset;
            }
            
        }

        private void test_Click(object sender, EventArgs e)
        {
           /* try
            {
                this.dgv_tot.Columns[3].DefaultCellStyle.Format = "N2";
            }
            catch
            {

            }*/
        }

        private void frm_reportsetting_report_MaximumSizeChanged(object sender, EventArgs e)
        {

        }

        private void dgv_rpt_MouseDown(object sender, MouseEventArgs e)
        {
            /*if (e.Button == MouseButtons.Right)
            {
                var hti = dgv_rpt.HitTest(e.X, e.Y);
                dgv_rpt.ClearSelection();
                dgv_rpt.Rows[hti.RowIndex].Selected = true;
            }*/
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
           
        }

        private void dgv_repsetting_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           /* int columnIndex = dgv_repsetting.CurrentCell.ColumnIndex;
            string columnName = dgv_repsetting.Columns[columnIndex].Name;

            if(columnName=="Invoice No")
            {
                Form frm = new frm_salinv();
                frm.Show();

            }*/
            int bidbase = 0;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (radbtn_summary.Checked == true)
                {
                    if (cmb_salpur.SelectedIndex == 0)
                    {
                        DataTable dtfull = repvch.dtfull();
                        int rowcount = dtfull.Rows.Count;
                        bid = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["fbid"].Value.ToString());
                        SINO = dgv_repsetting.CurrentRow.Cells["InvNoCodingTera"].Value.ToString();
                        currentrow = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["SNO"].Value.ToString());

                        int fvchindex = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["fvchindex"].Value.ToString());
                        int ffinid = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["ffinid"].Value.ToString());
                       


                       




                            bidinx = repvch.bid(SINO, voucherflg, bid);
                        //Form frm = new frm_salinv();
                        //frm.FormClosed += frm_FormClosed;
                        //frm.ShowDialog();

                            frm_salinv frms = new frm_salinv(fvchindex);

                            frms.continrflg = 2;

                            frms.reportfbid = bid;

                            frms.reportfinid = ffinid.ToString();

                            frms.reportvno = SINO;

                            frms.StartPosition = FormStartPosition.CenterScreen;

                            frms.FormClosed += frm_FormClosed;

                            frms.ShowDialog();

                            
                    }
                }
                else if (redbtn_voucherwise.Checked == true)
                {
                    DataTable dtfull = repvch.dtfull();
                    int rowcount = dtfull.Rows.Count;
                    bid = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["fbid"].Value.ToString());
                    SINO = dgv_repsetting.CurrentRow.Cells["InvNoCodingTera"].Value.ToString();
                    currentrow = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["SNO"].Value.ToString());

                    int fvchindex = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["fvchindex"].Value.ToString());
                    int ffinid = Convert.ToInt32(dgv_repsetting.CurrentRow.Cells["ffinid"].Value.ToString());

                    bidinx = repvch.bid(SINO, voucherflg, bid);

                    frm_salinv frms = new frm_salinv(fvchindex);

                    frms.continrflg = 2;

                    frms.reportfbid = bid;

                    frms.reportfinid = ffinid.ToString();

                    frms.reportvno = SINO;

                    frms.StartPosition = FormStartPosition.CenterScreen;

                    frms.FormClosed += frm_FormClosed;

                    frms.ShowDialog();

                    
                    //Form frm = new frm_salinv();
                    //frm.FormClosed += frm_FormClosed;
                    //frm.ShowDialog();
                }
            }
        }


        private void frm_FormClosed(object sender, FormClosedEventArgs e)
            {
            // This method is called when Form2 is closed
            // Show Form1 again
            // MessageBox.Show("hello");

            // btn_submit.PerformClick();
          
            //dgv_repsetting.CurrentCell = dgv_repsetting.Rows[bid].Cells["fbid"];
            //dgv_repsetting.CurrentCell.Selected = true;
            querycrete();
            //int inx = bid - 1;
            int pagecount=0;
           int  o = bid;
           int rowcount = 0;
            DataTable dtfull = repvch.dtfull();
            rowcount = dtfull.Rows.Count;
           
            bool conditionMet = false;
            int dcount = dgv_repsetting.Rows.Count;
            int totalpages = 0;
            int remainder = rowcount % 26;

            int quotient = rowcount / 26;

            if (remainder != 0)
            {
                totalpages = quotient + 1;
            }
            else
            {
                totalpages = quotient;
            }

            int a = 0;
           
                
                for (int i = 0; i < totalpages;i++ )
                {
                    if(i>0)
                    {
                    a = i;
                    btn_next.PerformClick();
                    int dcunt = dgv_repsetting.Rows.Count;
                    for (int j = 0; j < dgv_repsetting.Rows.Count; j++)
                    {
                        /*int v = Convert.ToInt32(dgv_repsetting.Rows[j].Cells["SNO"].Value.ToString());
                        if( v == currentrow)
                        {
                           
                                dgv_repsetting.Rows[j].Selected = true;
                                conditionMet = true;
                                break;
                            
                        }
                        else if (currentrow > rowcount && a == totalpages - 1 )
                        {

                            dgv_repsetting.Rows[dgv_repsetting.Rows.Count-1].Selected = true;
                            conditionMet = true;
                            break;
                        }*/
                       



                        int v = Convert.ToInt32(dgv_repsetting.Rows[j].Cells["fbid"].Value.ToString());
                        string invoice = dgv_repsetting.Rows[j].Cells["InvNoCodingTera"].Value.ToString();
                        int rebid = repvch.refbid(SINO, voucherflg, bidinx);


                       


                        if (invoice == SINO)
                        {
                            if (redbtn_voucherwise.Checked == true)
                            {
                                if (invoice == SINO)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;

                                }
                                else if (v != rebid && a == totalpages - 1)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                            }
                            else
                            {
                                for (int m = 0; m < dgv_repsetting.Rows.Count; m++)
                                {
                                    int v1 = Convert.ToInt32(dgv_repsetting.Rows[m].Cells["fbid"].Value.ToString());
                                    if (v1 == rebid)
                                    {
                                        v = v1;
                                        j = m;
                                        break;
                                    }
                                }
                                if (v == rebid)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;

                                }
                                else if (v != rebid && a == totalpages - 1)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                            }
                            
                        }

                        else
                        {
                            
                                int sno = 0;
                                bool inv = true;
                                for (int m = 0; m < dgv_repsetting.Rows.Count; m++)
                                {
                                    int v1 = Convert.ToInt32(dgv_repsetting.Rows[m].Cells["SNO"].Value.ToString());
                                    string invoice1 = dgv_repsetting.Rows[m].Cells["InvNoCodingTera"].Value.ToString();
                                    if (v1 == currentrow && invoice1 !=SINO)
                                    {
                                        sno = v1;
                                        j = m;
                                        inv = false;
                                        //break;
                                    }
                                    if(invoice1 ==SINO)
                                    {
                                        inv = true;
                                        break;
                                    }
                                }
                                if (sno == currentrow && inv == false)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                                else if (sno != currentrow && a == totalpages - 1 && inv == false)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                            
                        }
                            



                           
                          
                        
                    }


                    

                }
                    else if(i==0)
                {
                    int dcunt = dgv_repsetting.Rows.Count;
                     for (int j = 0; j < dgv_repsetting.Rows.Count; j++)
                    {
                        /*int v = Convert.ToInt32(dgv_repsetting.Rows[j].Cells["SNO"].Value.ToString());
                        if (dgv_repsetting.Rows.Count >= currentrow)
                        {
                            if (v == currentrow)
                            {
                                dgv_repsetting.Rows[j].Selected = true;
                                conditionMet = true;
                                break;
                            }
                            
                        }
                        else if (currentrow > dgv_repsetting.Rows.Count && a == totalpages - 1)
                        {
                            dgv_repsetting.Rows[dgv_repsetting.Rows.Count-1].Selected = true;
                            conditionMet = true;
                            break;
                        }
                        else if(dgv_repsetting.Rows.Count < currentrow && currentrow<=26)
                        {
                            dgv_repsetting.Rows[dgv_repsetting.Rows.Count].Selected = true;
                            conditionMet = true;
                            break;
                        }*/
                        int v = Convert.ToInt32(dgv_repsetting.Rows[j].Cells["fbid"].Value.ToString());
                        string invoice = dgv_repsetting.Rows[j].Cells["InvNoCodingTera"].Value.ToString();
                        int rebid = repvch.refbid(SINO, voucherflg, bidinx);
                        if (invoice == SINO)
                        {
                            if (redbtn_voucherwise.Checked == true)
                            {
                                if (invoice == SINO)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;

                                }
                                else if (v != rebid && a == totalpages - 1)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                            }
                            else
                            {
                                for (int m = 0; m < dgv_repsetting.Rows.Count; m++)
                                {
                                    int v1 = Convert.ToInt32(dgv_repsetting.Rows[m].Cells["fbid"].Value.ToString());
                                    if (v1 == rebid)
                                    {
                                        v = v1;
                                        j = m;
                                        break;
                                    }
                                }
                                if (v == rebid)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;

                                }
                                else if (v != rebid && a == totalpages - 1)
                                {
                                    dgv_repsetting.Rows[j].Selected = true;
                                    conditionMet = true;
                                    break;
                                }
                            }

                        }

                        else
                        {

                            int sno = 0;
                            bool inv = true;
                            for (int m = 0; m < dgv_repsetting.Rows.Count; m++)
                            {
                                int v1 = Convert.ToInt32(dgv_repsetting.Rows[m].Cells["SNO"].Value.ToString());
                                string invoice1 = dgv_repsetting.Rows[m].Cells["InvNoCodingTera"].Value.ToString();
                                if (v1 == currentrow && invoice1 != SINO)
                                {
                                    sno = v1;
                                    j = m;
                                    inv = false;
                                    //break;
                                }
                                if (invoice1 == SINO)
                                {
                                    inv = true;
                                    break;
                                }
                            }
                            if (sno == currentrow && inv == false)
                            {
                                dgv_repsetting.Rows[j].Selected = true;
                                conditionMet = true;
                                break;
                            }
                            else if (sno != currentrow && a == totalpages - 1 && inv == false)
                            {
                                dgv_repsetting.Rows[j].Selected = true;
                                conditionMet = true;
                                break;
                            }
                            
                        }
                       
                        
                    }
                }
                    if (conditionMet) // Check the flag
                    {
                        break; // Break out of the outer loop if condition is met
                    }
                }
                

                
            

          
            
            
        }

        private void lbl_setting_Click(object sender, EventArgs e)
            {
               
                //clickCount++;
                Form setting = new frm_setting_reportform(voucherflg, clickCount,specificcolumn);
                setting.FormClosed += setting_FormClosed;
                setting.ShowDialog(); 







                      


       
     

        }

        private void setting_FormClosed(object sender, FormClosedEventArgs e)
        {
            // This method is called when Form2 is closed
            // Show Form1 again
            // MessageBox.Show("hello");

            // btn_submit.PerformClick();

            if (frm_setting_reportform.instancereport.settingsavecheck == 1)
            {
                querycrete();
            }
          
        }

        private void cmb_fdebitacc1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                if (cmb_fdebitacc1.SelectedIndex != 0)
                {
                   
                cmb_fwarehouse1.SelectedValue = 0;
                cmb_fcostcenter1.SelectedValue = 0;
                cmb_fcreditacc1.SelectedValue = 0;
                cmb_fprodid1.SelectedValue = 0;
                   
                }

            /*
        //2026//
        querycrete();
            //2026//
            */




    }

    private void cmb_fcreditacc1_SelectedIndexChanged(object sender, EventArgs e)
    {
        
            if (cmb_fcreditacc1.SelectedIndex != 0)
            {
                
            cmb_fwarehouse1.SelectedValue = 0;
                    cmb_fcostcenter1.SelectedValue = 0;
                    cmb_fdebitacc1.SelectedValue = 0;
                    cmb_fprodid1.SelectedValue = 0;
                   
                }
            /*
            //2026//
            querycrete();
            //2026//
            */
                
                
        }

        private void cmb_fprodid1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
                if (cmb_fprodid1.SelectedIndex != 0)
                {
                    
            cmb_fwarehouse1.SelectedValue = 0;
                    cmb_fcostcenter1.SelectedValue = 0;
                    cmb_fdebitacc1.SelectedValue = 0;
                    cmb_fcreditacc1.SelectedValue = 0;

                    
                }

            /*
        //2026//
        querycrete();
            //2026//
            */


    }

    private void cmb_fwarehouse1_SelectedIndexChanged(object sender, EventArgs e)
    {
      
            if (cmb_fwarehouse1.SelectedIndex != 0)
            {
               
            cmb_fprodid1.SelectedValue = 0;
                    cmb_fcostcenter1.SelectedValue = 0;
                    cmb_fdebitacc1.SelectedValue = 0;
                    cmb_fcreditacc1.SelectedValue = 0;
                /*
                //2026//
                querycrete();
                //2026//
                */
                }
            /*
            //2026//
            querycrete();
            //2026//
            */
                   
                
               

        }

        private void cmb_fcostcenter1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                if (cmb_fcostcenter1.SelectedIndex != 0)
                {
                    
                    cmb_fprodid1.SelectedValue = 0;
                    cmb_fwarehouse1.SelectedValue = 0;
                    cmb_fdebitacc1.SelectedValue = 0;
                    cmb_fcreditacc1.SelectedValue = 0;

                    
                }

            /*
        //2026//
        querycrete();
            //2026//
            */


    }

    private void dgv_repsetting_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private void dgv_repsetting_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
    {
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
    }

    private void dgv_tot_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
    {
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
    }



   public void refreshreport()
   {

       List<string> typewise = new List<string>();

       typewise.Add("voucherwise");
       typewise.Add("monthwise");
       typewise.Add("weekwise");
       typewise.Add("annualwise");
       typewise.Add("account1");
       typewise.Add("account2");

       typewise.Add("costcenter");
       if (voucherflg != "701" && voucherflg != "801" && voucherflg != "3701" && voucherflg != "3801" && voucherflg != "3901")
       {
           typewise.Add("product");
           typewise.Add("warehouse");
       }
       typewise.Add("detail");

       foreach (string twise in typewise)
       {
           frm_setting_reportform settingload = new frm_setting_reportform(voucherflg, clickCount, twise);
           settingload.Size = new Size(0,0);
           settingload.StartPosition = FormStartPosition.CenterScreen;
           settingload.TopMost = false;
           settingload.Show();
           this.Show();
           this.Activate();
           this.WindowState = FormWindowState.Normal;  // Ensures it's not minimized


           settingload.TriggerSaveAction();

           settingload.Close();



       }

      /* frm_setting_reportform settingload = new frm_setting_reportform(voucherflg, clickCount, "voucherwise");
       settingload.Show();

       settingload.TriggerSaveAction();

       settingload.Close();
          querycrete();  */

/*
//2026//
     querycrete();
//2026//
*/

}

        private void chk_hide_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_hide.Checked == true)
            {
                pnl_head.Visible = false;
                dgv_tot1.Visible = false;
            }
            else
            {
                pnl_head.Visible = true;
                dgv_tot1.Visible = true;
            }
            
        }

        public void LocationControl1()
        {
            lbl_account.Hide();
            cmb_fdebitacc1.Visible = false;

            lbl_Account2.Hide();
            cmb_fcreditacc1.Visible = false;

            lbl_costcenter.Hide();
            cmb_fcostcenter1.Visible = false;

            lbl_Productname.Location = new System.Drawing.Point(lbl_account.Location.X, lbl_account.Location.Y);
            lbl_Warehouse.Location = new System.Drawing.Point(lbl_Account2.Location.X, lbl_Account2.Location.Y);

            cmb_fprodid1.Location = new System.Drawing.Point(cmb_fdebitacc1.Location.X, cmb_fdebitacc1.Location.Y);
            cmb_fwarehouse1.Location = new System.Drawing.Point(cmb_fcreditacc1.Location.X, cmb_fcreditacc1.Location.Y);

            

            cmb_salpur.Items.Remove("Account1");
            cmb_salpur.Items.Remove("Account2");
            cmb_salpur.Items.Remove("Costcenter");

        }

        public void LocationContro2()
        {

            cmb_fprodid1.Hide();
            cmb_fwarehouse1.Hide();
            lbl_Productname.Hide();
            lbl_Warehouse.Hide();
            cmb_fprodid1.Visible = false;
            cmb_fwarehouse1.Visible = false;
            lbl_Productname.Visible = false;
            lbl_Warehouse.Visible = false;
            cmb_fcostcenter1.Location = new System.Drawing.Point(cmb_fprodid1.Location.X, cmb_fprodid1.Location.Y);
            
            lbl_costcenter.Location = new System.Drawing.Point(lbl_Productname.Location.X, lbl_Productname.Location.Y);

            cmb_salpur.Items.Remove("Product");
            cmb_salpur.Items.Remove("Warehouse");

        }

        private void btn_print_export_Click(object sender, EventArgs e)
        {
            

            try
            {
                PrintReport();
            }
            catch (Exception ex)
            {
               
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }
        }

        private void PrintReport()
        {
            DataTable dtfull = null;

            try
            {
                // =====================================================
                // LOAD REPORT DATA
                // =====================================================

                dtfull = repvch.dtfull();

                if (dtfull == null || dtfull.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No records available for printing.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =====================================================
                // SHOW LOADING
                // =====================================================

                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                pictureBoxLoading.Refresh();

                Cursor = Cursors.WaitCursor;


                // =====================================================
                // PREPARE TOTAL DATATABLE
                // =====================================================

                dgv_tot.DataSource = null;

                DataTable dataTable2 = dtfull.Copy();

                dataTable2.Clear();

                // Remove SNO
                if (dataTable2.Columns.Contains("SNO"))
                {
                    dataTable2.Columns.Remove("SNO");
                }

                // Add total column
                if (!dataTable2.Columns.Contains("Tot"))
                {
                    dataTable2.Columns
                        .Add("Tot", typeof(string))
                        .SetOrdinal(0);
                }

                // Add empty total row
                DataRow totalDataRow =
                    dataTable2.NewRow();

                dataTable2.Rows.Add(totalDataRow);

                dgv_tot.DataSource = dataTable2;


                // =====================================================
                // PREPARE COLUMN DESIGN
                // =====================================================

                exportflg = 1;

                repvch.coldesignstring(
                    dgv_repsetting,
                    dgv_tot,
                    voucherflg,
                    exportflg,
                    specificcolumn);


                // =====================================================
                // GET HEADERS AND EXPORT COLUMNS
                // =====================================================

                List<string> headers =
                    new List<string>();

                List<int> exportColumns =
                    new List<int>();


                for (int j = 0;
                     j < dtfull.Columns.Count &&
                     j < dgv_repsetting.Columns.Count;
                     j++)
                {
                    string header =
                        dgv_repsetting
                        .Columns[j]
                        .HeaderText;


                    // Ignore internal columns
                    if (header != "fbid" &&
                        header != "InvNoCodingTera" &&
                        header != "fvchindex" &&
                        header != "ffinid")
                    {
                        exportColumns.Add(j);

                        headers.Add(header);
                    }
                }


                // =====================================================
                // GET TOTAL VALUES
                // =====================================================

                int colCount =
                    exportColumns.Count;

                object[] totalValues =
                    new object[colCount];


                for (int c = 0;
                     c < colCount;
                     c++)
                {
                    string headerText =
                        headers[c];

                    int totalColumn = -1;


                    // Find matching total column
                    for (int x = 0;
                         x < dgv_tot.Columns.Count;
                         x++)
                    {
                        if (dgv_tot.Columns[x]
                            .HeaderText == headerText)
                        {
                            totalColumn = x;

                            break;
                        }
                    }


                    if (totalColumn >= 0 &&
                        dgv_tot.Rows.Count > 0)
                    {
                        totalValues[c] =
                            dgv_tot
                            .Rows[0]
                            .Cells[totalColumn]
                            .Value;
                    }
                    else
                    {
                        totalValues[c] = "";
                    }
                }


                // =====================================================
                // COMPANY DETAILS
                // =====================================================

                string comdet =
                    repsetting.comdetaile();


                string[] strlist =
                    comdet.Split(
                        new string[] { "<>" },
                        StringSplitOptions.RemoveEmptyEntries);


                string comname =
                    strlist.Length > 0
                        ? strlist[0]
                        : "";


                string address =
                    strlist.Length > 1
                        ? strlist[1]
                        : "";


                string mobile =
                    strlist.Length > 2
                        ? strlist[2]
                        : "";


                // =====================================================
                // REPORT DATE
                // =====================================================

                string date1 =
                    dt_frmdt.Value
                    .ToString("dd-MM-yyyy");


                string date2 =
                    dt_todate.Value
                    .ToString("dd-MM-yyyy");


                string reportDate =
                    "From : " +
                    date1 +
                    "   To : " +
                    date2;


                // =====================================================
                // REPORT NAME
                // =====================================================

                string reportName =
                    lbl_report.Text;


                // =====================================================
                // RESET UI BEFORE PRINT
                // =====================================================

                exportflg = 0;

                try
                {
                    repvch.coldesignstring(
                        dgv_repsetting,
                        dgv_tot,
                        voucherflg,
                        exportflg,
                        specificcolumn);
                }
                catch
                {
                }


                // =====================================================
                // HIDE LOADING
                // =====================================================

                pictureBoxLoading.Visible = false;

                Cursor = Cursors.Default;


                // =====================================================
                // PRINT SETTINGS
                // =====================================================

                PaperKind paperKind =
                    PaperKind.A4;

                bool landscape = true;


                // =====================================================
                // CREATE FAST PRINT OBJECT
                // =====================================================

                FastDataTablePrinter printer =
                    new FastDataTablePrinter(
                        dtfull,
                        reportName,
                        headers,
                        exportColumns,
                        totalValues,
                        comname,
                        address,
                        mobile,
                        reportDate,
                        paperKind,
                        landscape);


                // =====================================================
                // SHOW PRINT PREVIEW
                // =====================================================

                // printer.ShowPreview();
                printer.ShowPreviewWithPageSetup();
            }
            catch (Exception ex)
            {
                // =====================================================
                // RESET UI
                // =====================================================

                exportflg = 0;

                pictureBoxLoading.Visible = false;

                Cursor = Cursors.Default;


                // =====================================================
                // RESTORE COLUMN DESIGN
                // =====================================================

                try
                {
                    repvch.coldesignstring(
                        dgv_repsetting,
                        dgv_tot,
                        voucherflg,
                        exportflg,
                        specificcolumn);
                }
                catch
                {
                }


                // =====================================================
                // ERROR
                // =====================================================

                MessageBox.Show(
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }





    }
}
