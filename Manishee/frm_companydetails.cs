using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Xml;
using System.Configuration;
using System.Globalization;
using System.Threading;

using System.IO;

namespace Manishee
{
    public partial class frm_companydetails : Form
    {
       
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        bool getcomp = false;
        String maxcompcode = "";
        IGetNextCompanyCode iget = new GetNextCompCodeClass();
        String getnextcompcode = "";
        ICommonFunctions icomon = new CommonFunctionClass();
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        ISaveFinancialYear isavf = new FinanceMasterClass();
        AppConfigUpdateDB confdbupdate = new AppConfigUpdateDB();
        String chkconnstr = "";
        DateTime currdt = DateTime.Now;
        frm_message message = new frm_message("Created Sucessfully");
        frm_message messageupdate = new frm_message("Updated Sucessfully");
        int stat = 0;


        ILicensedetails ilcen = new LicensedetailsClass();

        public frm_companydetails(String compflg)
        {
            InitializeComponent();
                                    
            KeyPreview = true;

            

           

            txt_compflg.Text = compflg;

            if (txt_compflg.Text == "1")
           {

               txt_gstin.Visible = false;

               lbl_gstin.Visible = false;

               txt_pan.Visible = false;

               lbl_pan.Visible = false;

               cmb_businesstype.Visible = false;

               lbl_businesstype.Visible = false;

               cmb_taxpayer.Visible = false;

               lbl_taxpayer.Visible = false;

               cmb_city.Visible = false;

               lbl_city.Visible = false;

               cmb_state.Visible = false;

               lbl_state.Visible = false;

               cmb_country.Visible = false;

               lbl_country.Visible = false;

               txt_password.Visible = false;

               lbl_password.Visible = false;

               txt_confirmpass.Visible = false;

               lbl_confirmpass.Visible = false;

               txt_email.Visible = false;

               lbl_email.Visible = false;

               txt_phone.Visible = false;

               lbl_phone.Visible = false;

               txt_website.Visible = false;

               lbl_website.Visible = false;

               txt_pin.Visible = false;

               lbl_pin.Visible = false;

               txt_mobile.Visible = false;

               lbl_mobile.Visible = false;

               chk_active.Visible = false;

               pic_logo.Visible = false;

               btn_removelogo.Visible = false;

               btn_logo.Visible = false;

               lbl_gstindt.Visible = false;

               dt_gstregistr.Visible = false;

               lbl_turnover.Visible = false;

               txt_turnover.Visible = false;

               lbl_financialyear.Visible = false;

               cmb_fintag.Visible = false;

               txt_extn.Visible = false;

               txt_countrycode.Visible = false;
               

           }





        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Company Details", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }
            }
            return base.ProcessDialogKey(keyData);
        }



        private void label5_Click(object sender, EventArgs e)
        {

        }

        private bool GenerateScript(String Directory)
        {
            try
            {

                using (XmlReader reader = XmlReader.Create(@"" + Directory + "TableScript.xml"))
                {
                    while (reader.Read())
                    {
                        if (reader.IsStartElement())
                        {
                            //return only when you have START tag  
                            switch (reader.Name.ToString())
                            {
                                case "item":
                                    // Console.WriteLine("Name of the Element is : " + reader.ReadString());

                                    string qry = reader.ReadString().ToString();

                                    bool test = icompcreation.TableCreation(qry);

                                    Thread.Sleep(100);
                                                                        
                                    break;

                                    
                            }

                            
                        }

                       
                    }

                }


                return true;
            }

            catch (Exception E)
            {
                MessageBox.Show("" + E);
                return false ;
            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            

            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            
            
            if (chk_active.Checked == true)
            {
                stat = 1;
            }
                                 

            if (txt_compflg.Text == "1")

            {
                lbl_process.Visible = true;

               

                bool chkdup = getcompany.CheckDuplicateCompanyName(txt_companyname.Text.Trim());

                

                if (chkdup ==true )
                {
                    MessageBox.Show("Duplicate Company Found", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    lbl_process.Text = "Creation Falied";

                    return;

                }


                if (txt_companyname .Text.Trim () =="")
                {
                    MessageBox.Show("Enter Company Name", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_companyname.Focus();
                    return;
                }

                if (txt_database .Text.Trim ()  == "")
                {
                    MessageBox.Show("Database Name Cannot be Empty", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_database.Focus();
                    return;
                }

                if (txt_address.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Address", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_address.Focus();
                    return;
                }


                String dir = getreg.GetRegistryName("InstallDirectory");
                String dbdir = getreg.GetRegistryName("DatabaseDirectory");

                bool dbcheck = icompcreation.DBCreation(dbdir, txt_database.Text.Trim());

                //TFlxy Database Creation
                bool dbTflxy = icompcreation.DBCreation(dbdir, "TFlxy");
                //TFlxy Database Creation



               //bool dbcheck = true;   //cloud db creation

                bool regresult = getreg.GetServer();


                if (dbcheck == true)
                {
                    if (regresult == true)
                    {

                        String connecstr = "Data Source=" + getreg.server + ";Initial Catalog=" + txt_database.Text.Trim() + ";User Id=" + getreg.uname + ";Password=" + getreg.pass + "";
                     // clouddb create   String connecstr = "Data Source=103.87.104.126;Initial Catalog=ManisheeTest;User Id=sa;Password=focus@123";
                        confdbupdate.updateConfigFileDB(connecstr);

                        chkconnstr = "";

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

                        bool isscript = false;
                        Thread thread = new Thread(() => { isscript = GenerateScript(dir); });

                        thread.Start();
                        lbl_process.Text = "Creating Company Please Wait......... ";
                        thread.Join();


                        
                        bool checkcomp = false;

                        if (isscript ==true )
                        {
                            //License table creation
                            String licensetable = "CREATE TABLE [dbo].[fl_licensedetails]([flicenseid] [nvarchar](100) NOT NULL,[flicensename] [nvarchar](100) NOT NULL,[fdealer] [nvarchar](100) NOT NULL,[flicensepassword] [varbinary](max) NOT NULL,[fsystemid] [varbinary](max) NOT NULL,[fproductname] [nvarchar](100) NOT NULL,[fversion] [nvarchar](100) NOT NULL,[fusers] [varbinary](max) NOT NULL,[fmodules] [varbinary](max) NOT NULL,[fcautiondt] [varbinary](max) NOT NULL,[fsubscriptiondt] [varbinary](max) NOT NULL) ON [PRIMARY]";
                            ilcen.TableCreation(licensetable);
                            //License table creation completed


                            Byte[] img = icomon.ConvertImageToBytes(pic_logo.Image);
                            

                           checkcomp = icompcreation.InsertCompany(txt_companyname.Text.Trim(), txt_address.Text.Trim(), dt_frmdt.Value, dt_todt.Value,img,stat );
                        }

                        else
                        {
                            MessageBox.Show("Script Not Run", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            lbl_process.Text = "";
                            return;
                        }

                        //moosa
                        chkxmlreport(dir);
                        //moosa

                        if (checkcomp ==true)
                        {
                            int savefin = 0;
                            savefin = isavf.SaveFinancialYear(txt_finname.Text.Trim(), txt_fincode.Text.Trim(), 1, dt_frmdt.Value, dt_todt.Value, 1, 1, 1, currdt, currdt, currdt, currdt);

                            if (savefin >0)
                            {


                                message.ShowDialog();

                                Clear();

                                frm_login login = new frm_login();

                                this.Hide();

                                login.ShowDialog();

                                this.Close();
                               
                            }

                        }

                        else
                        {
                            MessageBox.Show("Unable to Create Company", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            lbl_process.Text = "";

                        }




                    }
                    // bool tbcheck=  icompcreation.TableCreation();
                }

              


            }

            else
            {

               


                if (txt_companyname.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Company Name", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_companyname.Focus();
                    return;
                }

                if (txt_database.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Company Code", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_database.Focus();
                    return;
                }

                if (txt_address.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Address", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_address.Focus();
                    return;
                }

                if (cmb_fintag.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Finance Tag", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    return;
                }

                if (cmb_city.SelectedIndex <1)
                {
                    MessageBox.Show("Select City", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_city.Focus();
                    return;
                }

                if (txt_pin .Text.Trim () =="")
                {
                    MessageBox.Show("Enter Pin", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_pin.Focus();
                    return;
                }

                String pin = txt_pin.Text.Trim();

                if (pin.Length != 6)
                {
                    MessageBox.Show("Invalid Pin", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_pin.Focus();
                    return;
                }


                if (cmb_state.SelectedIndex < 1)
                {
                    MessageBox.Show("Selelct State", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_state.Focus();
                    return;
                }

                if (cmb_country.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Country", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_country.Focus();
                    return;
                }

                if ((txt_gstin.Text.Trim() == "") && (cmb_taxpayer.SelectedValue.ToString () != "10"))
                {
                    MessageBox.Show("Enter GSTIN", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_gstin.Focus();
                    return;
                }

                String gstin = txt_gstin.Text.Trim();

                if ((gstin.Length != 15) && (cmb_taxpayer.SelectedValue.ToString () != "10"))
                {
                    MessageBox.Show("Invalid GSTIN", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_gstin.Focus();
                    return;
                }

                try
                {
                    if (Convert.ToDouble(txt_turnover.Text) == 0)
                    {
                        MessageBox.Show("Enter Previous Financial Year Turn Over", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_turnover.Focus();
                        return;

                    }
                }

                catch (Exception E)
                {
                    MessageBox.Show("Enter Previous Financial Year Turn Over", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_turnover.Focus();
                    return;
                }
                
                

                

                if (txt_pan.Text.Trim () == "")
                {
                    MessageBox.Show("Enter PAN", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_pan.Focus();
                    return;
                }

                String pan = txt_pan.Text.Trim();

                if (pan.Length != 10)
                {
                    MessageBox.Show("Invalid PAN", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_pan.Focus();
                    return;
                }



                if (cmb_taxpayer.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Taxpayer Type", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_taxpayer.Focus();
                    return;
                }

                if (cmb_businesstype.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Business Type", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_businesstype.Focus();
                    return;
                }


                if (txt_password.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Password", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_password.Focus();
                    return;
                }


                if (txt_confirmpass.Text.Trim () == "")
                {
                    MessageBox.Show("Enter Confirm Password", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_confirmpass.Focus();
                    return;
                }

                if(txt_password .Text.Trim()!=txt_confirmpass .Text.Trim()  )
                {
                    MessageBox.Show("Confirm Password Doesn't Match With Password", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_confirmpass.Focus();
                    return;

                }

                if (txt_email.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Company Email", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_email.Focus();
                    return;
                }

               bool vemail= icomon.ValidateEmail(txt_email.Text.Trim(),txt_email );

                if (vemail ==false )
                {
                    MessageBox.Show("Invalid Email", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_email.Focus();
                    return;

                }

                if (txt_countrycode.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Country Code", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_countrycode.Focus();
                    return;
                }

                if (txt_mobile.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Mobile No", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_mobile.Focus();
                    return;
                }

                String mob = txt_mobile.Text.Trim();

                if (mob.Length!= 10)
                {
                    MessageBox.Show("Invalid Mobile No", "Manishee - Edit Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_mobile.Focus();
                    return;
                }


                int fintag = int.Parse(cmb_fintag.SelectedValue.ToString());
                int country = int.Parse(cmb_country.SelectedValue.ToString());
                int state = int.Parse(cmb_state.SelectedValue.ToString());
                int city = int.Parse(cmb_city.SelectedValue.ToString());
                int taxpayer = int.Parse(cmb_taxpayer.SelectedValue.ToString());
                int businesstype = int.Parse(cmb_businesstype.SelectedValue.ToString());
                Double turnover = Double.Parse(txt_turnover.Text);

                Byte[] img = icomon.ConvertImageToBytes(pic_logo.Image);

               bool updflg= icompcreation.UpdateCompanyDetails(1, txt_companyname.Text.Trim(), txt_database.Text.Trim(), txt_address.Text.Trim(), fintag, city, txt_pin.Text.Trim(), state, country, txt_gstin.Text.Trim(), dt_gstregistr.Value, turnover, txt_pan.Text.Trim(), taxpayer, businesstype, txt_password.Text.Trim(), txt_confirmpass.Text.Trim(), txt_email.Text.Trim(),txt_extn .Text .Trim (), txt_phone.Text.Trim(),txt_countrycode .Text .Trim (), txt_mobile.Text.Trim(), txt_website.Text.Trim(), stat,img);

                if (updflg ==true )
                {
                    
                    icomon.UpdateSettings("update fl_user set pass='" + txt_password.Text.Trim() + "',confirm_password='" + txt_confirmpass.Text.Trim() + "' where fmasterid=1");//update Administrator password
                   

                    messageupdate.ShowDialog();
                                      
                   
                }

                else
                {

                    MessageBox.Show("Update Failed", "Manishee - Edit Company");
                }

            }
        




        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            
           // String getlist="";

           //getlist= getcompany.Getcompanylist();

           //MessageBox.Show("" + getlist);

          //  pic_logo.Image.Save(@"c:\selvamani\testm.jpeg");

          this.Close();

            //String test = txt_companyname.Text;

            //string newString = Regex.Replace(Convert.ToString(test), "[^.0-9]", "");
            //int b = Convert.ToInt32(newString);

            //string p = test;
            //for (int i = b+1; i <= b+1; i++)
            //{
            //    string p1 = p + i;
            //    string i2 = i.ToString();
            //    int h = i2.Length;
            //    int u = p.Length - h;
            //    string y = p1.Substring(0, u);
            //    p1 = y + i;

            //    MessageBox.Show(p1);

            //}



        }

        private void SetFinancialYear()
        {

            String fromdt = dt_frmdt.Text;

            String getmonth = fromdt.Substring(3, 2);

            int mon = int.Parse(getmonth);

            String getyr = fromdt.Substring(6, 4);

            int yr = int.Parse(getyr);



            int arrivyr = 0;

            if (mon > 3)
            {
                arrivyr = yr;

            }

            else if (mon < 4)
            {

                arrivyr = yr - 1;
            }


            String strarrvyr = arrivyr.ToString();

            String arrivfrmdate = "01/04/" + strarrvyr + "";



            DateTime ct = icomon.ConvertManisheeDateFormat(arrivfrmdate);

            dt_frmdt.Value = ct;

            DateTime future = ct.AddMonths(12).AddDays(-1);

            dt_todt.Value = future;

            String finname = "(" + dt_frmdt.Text + ") - (" + dt_todt.Text + ")";


            txt_finname .Text  = finname;

            txt_fincode.Text = strarrvyr;//getyr



        }

        private void Clear()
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

            lbl_process.Visible = false;
        }
        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadCompanyDetails()
        {

            getcomp = getcompany.IsCompanyExists();

           

            if (getcomp == false)
            {

                txt_database.Text = "Manishee00001";
            }

            else if (getcomp == true)
            {

                getnextcompcode = iget.GetNextCode();

                txt_database.Text = getnextcompcode;

            }

            SetFinancialYear();

            pic_logo.SizeMode = PictureBoxSizeMode.AutoSize;
        }


        private void frm_companydetails_Load(object sender, EventArgs e)

        {

            if (txt_compflg.Text == "1")
            {

                LoadCompanyDetails();

                //btn create
                btn_save.Text = "       &Create";
                //btn create
            }

            else
            {
                

                icomon.LoadCity(cmb_city);
                icomon.LoadState(cmb_state);
                icomon.LoadCountry(cmb_country);
                icomon.Loadbusinesstype(cmb_businesstype);
                icomon.Loadtaxpayer(cmb_taxpayer);
                icomon.LoadFinancialYear(cmb_fintag);

                

                dt_frmdt.Enabled = false;

                dt_todt.Enabled = false;


                icompcreation.GetCompanyFields(1, txt_companyname, txt_database, txt_address, cmb_city, txt_pin, cmb_state, cmb_country, txt_gstin, dt_gstregistr, txt_turnover, txt_pan, cmb_taxpayer, cmb_businesstype, txt_password, txt_confirmpass, txt_email,txt_extn, txt_phone, txt_countrycode , txt_mobile, txt_website,pic_logo );

               bool getlogo= icompcreation.GetCompanyLogo(pic_logo);

               


                String finyr = cmb_fintag.SelectedValue.ToString();
                int finyrr = int.Parse(finyr);

               

                icompcreation.GetAccountingDate(finyrr, dt_frmdt, dt_todt);

                if (cmb_country .SelectedIndex <1)
                {

                    cmb_country.SelectedValue = 1;
                }

                if (cmb_taxpayer.SelectedIndex < 1)
                {

                    cmb_taxpayer.SelectedValue = 1;
                }

                if (cmb_businesstype.SelectedIndex < 1)
                {

                    cmb_businesstype.SelectedValue = 1;
                }


            }

        }

        private void cmb_city_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            
           
        }

        private void cmb_city_SelectedIndexChanged(object sender, EventArgs e)
        {
            String city = cmb_city.SelectedValue.ToString();

           

            int stat = icomon.GetStateUsingCity(city);

            

            cmb_state.SelectedValue = stat;
           
        }

        private void cmb_city_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }


        }

        private void cmb_city_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_state_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_country_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_taxpayer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_businesstype_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void frm_companydetails_Shown(object sender, EventArgs e)
        {

            if (txt_compflg .Text =="1")
            {

                txt_companyname.Focus();

            }

            else
            {
                cmb_city.Select();
            }

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {

        }

        private void txt_companyname_Validating(object sender, CancelEventArgs e)
        {
           

        }

        private void btn_logo_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            open.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                // display image in picture box  
                pic_logo.Image = new Bitmap(open.FileName);
                // image file path  
               
            }  
        }

        private void btn_removelogo_Click(object sender, EventArgs e)
        {
            pic_logo.Image = Manishee.Properties.Resources.Logo;
        }

        private void ValidateEmail(String emailinput)
        {
            string email = emailinput;
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            Match match = regex.Match(email);
            if (match.Success)
            {

            }

            else
            {
                MessageBox.Show("Invalid Email");
            }

        }

        private void txt_email_Leave(object sender, EventArgs e)
        {
            //ValidateEmail(txt_email.Text);
        }

        private void txt_turnover_Leave(object sender, EventArgs e)
        {

            icomon.GetDecimal(txt_turnover.Text, txt_turnover, 1);

        }

        private void txt_turnover_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void txt_companyname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_fintag_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_state_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_country_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_gstin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void dt_gstregistr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_turnover_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_businesstype_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_password_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_confirmpass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_extn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_countrycode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_mobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_website_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_address_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_taxpayer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_taxpayer.SelectedValue .ToString () == "10")
            {

                cmb_businesstype.SelectedValue = "2";
            }

            if (cmb_taxpayer.SelectedValue.ToString() != "10")
            {

                cmb_businesstype.SelectedValue = "1";
            }

            if (cmb_taxpayer.SelectedValue.ToString() == "11")
            {

                cmb_businesstype.SelectedValue = "0";
            }


        }

        private void btn_next_Click(object sender, EventArgs e)
        {
           
        }

        //moosa

        public bool chkxmlreport(String dir)
        {
            //String dir = getreg.GetRegistryName("InstallDirectory");
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(@"" + dir + "Report.xml");

                //XmlNodeList nodes = doc.DocumentElement.SelectNodes("/items/item");

                //foreach (XmlNode node in nodes)
                //{
                    //string id = node.SelectSingleNode("VoucherType").InnerText;
                    //string name = node.SelectSingleNode("FileName").InnerText;
                    //string department = node.SelectSingleNode("Setting").InnerText;
                    //string salary = node.SelectSingleNode("OverAll").InnerText;

                //}
                String createreport = "";
                foreach (XmlComment comment in doc.SelectNodes("//comment()"))
                {
                    createreport = comment.Value.ToString();

                    //MessageBox.Show(m.Length.ToString());

                    bool test = icompcreation.TableCreation(createreport);
                }

                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("" + ex);

                return false;
            }


        }

        private void txt_gstin_Leave(object sender, EventArgs e)
        {
            String gst = "";
            try
            {
                gst = txt_gstin.Text.Trim();
            }
            catch
            {
                gst = "";
            }

            if (gst != "")
            {
                if (gst.Length == 15)
                {
                    txt_pan.Text = gst.Substring(2, 10);
                }
            }
            else
            {
                txt_pan.Text = "";
            }
        }

        //moosa
       

    }
}
