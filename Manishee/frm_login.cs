using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Data.OleDb;
using System.Threading;
using System.Management;
using System.IO;

namespace Manishee
{
    public partial class frm_login : Form
    {

        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        bool regresult = false;
        AppConfigUpdateDB confdbupdate = new AppConfigUpdateDB();
        WaitFormFunc waitForm = new WaitFormFunc();
        Thread loadthread;

        ICommonFunctions icomon = new CommonFunctionClass();
        
        //
        ILicensedetails ilcen = new LicensedetailsClass();
        //

        public frm_login()
        {
            InitializeComponent();
        }

        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    if ((keyData == Keys.Enter))
        //    {
        //        SendKeys.Send("{Tab}");
        //        return true;
        //    }
        //    //for the rest of the keys, proceed as normal
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}
        private void txt_username_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void frm_login_Load(object sender, EventArgs e)
        {
            KeyPreview = true;
                       

            Loadcompany();



            String login = getreg.GetRegistryName("Login");

            if (login != "")
            {
                txt_username.Text = login;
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

        private void cmb_comp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {

            
               

                          
            
            if (txt_username.Text == "")
            {

               
                
                MessageBox.Show("Enter User Name", "Manishee - Login",MessageBoxButtons.OK,MessageBoxIcon.Information);
              
                return;
            }

            if (txt_password.Text == "")
            {
               
                MessageBox.Show("Enter Password", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmb_comp.SelectedIndex==-1)
            {
                
                MessageBox.Show("Select Company Name", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

         
            

            String db = "";
            String connecstr = "";

            db = cmb_compcode.Text;

            int logid = 1;
            

            String ipaddrss = "";

            String keyText = ilcen.EncDecKeys();

            DataTable dt = new DataTable();

            dt = ilcen.FindLicenseDetails();

            String systemid = "";
            try
            {
                systemid = dt.Rows[0]["fsystemid"].ToString();
            }
            catch
            {
                systemid = "";
            }

            String AllowedUsers = "";
            try
            {
                AllowedUsers = dt.Rows[0]["fusers"].ToString();
            }
            catch
            {
                AllowedUsers = "";
            }

            
            AllowedUsers = ilcen.Decryption(keyText, AllowedUsers);

            

            int AllowUsercnt = 0;
            try
            {
                AllowUsercnt = int.Parse(AllowedUsers);
            }
            catch
            {
                AllowUsercnt = 0;
            }


            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {
                
                String licenseid = "";

                try
                {
                    licenseid = dt.Rows[0]["flicenseid"].ToString();
                }
                catch
                {
                    licenseid = "";
                }

                String licensepassword = "";

                try
                {
                    licensepassword = dt.Rows[0]["flicensepassword"].ToString();
                }
                catch
                {
                    licensepassword = "";
                }

                

                if (licensepassword != "")
                {
                    licensepassword = ilcen.Decryption(keyText, licensepassword);
                }
                

                String subscriptiondt = "";

                try
                {
                    subscriptiondt = dt.Rows[0]["fsubscriptiondt"].ToString();
                }
                catch
                {
                    subscriptiondt = "";
                }

                if (subscriptiondt != "")
                {
                    subscriptiondt = ilcen.Decryption(keyText, subscriptiondt);

                    try
                    {
                        subscriptiondt = Convert.ToDateTime(subscriptiondt).ToString("dd-MM-yyyy");

                        subscriptiondt = subscriptiondt.Substring(0, 10);

                        String day = subscriptiondt.Substring(0, 2);
                        String mon = subscriptiondt.Substring(3, 2);
                        String yr = subscriptiondt.Substring(6, 4);

                        subscriptiondt = "" + day + "/" + mon + "/" + yr + "";

                        
                    }
                    catch
                    {
                        subscriptiondt = "";
                    }

                    
                }

                if (licenseid == "")
                {
                    MessageBox.Show("License not register", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (licensepassword == "")
                {
                    MessageBox.Show("License not register", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (subscriptiondt == "")
                {
                    MessageBox.Show("License not register", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (AllowUsercnt <= 0)
                {
                    MessageBox.Show("License not register", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                ipaddrss = getreg.server;


            }
            else
            {
                if (systemid != "")
                {
                    systemid = ilcen.Decryption(keyText, systemid);

                    String orisysid = "";
                    var managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BaseBoard");
                    foreach (var managementObject in managementObjectSearcher.Get())
                    {
                        orisysid = managementObject["SerialNumber"].ToString();
                    }

                    if (string.IsNullOrWhiteSpace(orisysid))
                    {
                        managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BIOS");
                        foreach (var managementObject in managementObjectSearcher.Get())
                        {
                            orisysid = managementObject["SerialNumber"].ToString();
                        }
                    }

                        if (systemid != orisysid)
                    {
                        MessageBox.Show("License not Match", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                }
            }


            //User Restriction
            if (servertype != "Server")
            {
                

                int chkuserdt = 0;
                
                chkuserdt = ilcen.UserLoginRestrictionChk();
                

                if (chkuserdt < 0)
                {
                    MessageBox.Show("Oops! Something went wrong", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (chkuserdt > AllowUsercnt)
                {
                    MessageBox.Show("User login exceeded more than the license purchased", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

            }
            //User Restriction


            //2026//

            String pathdetails = getreg.GetRegistryName("InstallDirectory");

            if (pathdetails != "")
            {
                string releasePath = @""+pathdetails+ "Releases.xml";
                if (!File.Exists(releasePath))
                {
                    string xml =
        "<Releases>\r\n" +
        "    <Release>\r\n" +
        "        <Versionid>1.1</Versionid>\r\n" +
        "        <ReleaseDate>01-01-2026</ReleaseDate>\r\n" +
        "        <InstallDate>"+ DateTime.Now.ToString("dd-MM-yyyy") + "</InstallDate>\r\n" +
        "    </Release>\r\n" +
        "</Releases>";

                    File.WriteAllText(releasePath, xml);
                }
            }
            //2026//


            if (logid > 0)
               {

                 
                
                regresult = getreg.GetServer();

               

                   if (regresult == true)
                   {

                       connecstr = "Data Source=" + getreg.server + ";Initial Catalog=" + db + ";User Id=" + getreg.uname + ";Password=" + getreg.pass + "";
                       confdbupdate.updateConfigFileDB(connecstr);

                       String chkconnstr = "";

                       chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

                      
                       int finassigned = icompcreation.GetFinanceIDForCompany();


                       
                       string name = txt_username.Text;

                       String pw = txt_password.Text;

                       

                       logid = 0;
                       int blockkuser = 0;

                       String loginchk = icomon.userlogincheck(name, pw, "userlogincheck");

                       String mid = icomon.Settingvalue(loginchk, "masid=");


                       

                       logid = 0;
                       try
                       {
                           logid = int.Parse(mid);
                       }
                       catch
                       {
                           logid = 0;
                       }


                       String blkuser = icomon.Settingvalue(loginchk, "block_user=");

                       blockkuser = 0;
                       try
                       {
                           blockkuser = int.Parse(blkuser);
                       }
                       catch
                       {
                           blockkuser = 0;
                       }

                       if (logid > 0)
                       {
                           if (blockkuser == 1)
                           {
                               MessageBox.Show("This user has blocked,please contact Administrator", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                               return;
                           }
                       }
                       
                       if (logid == 0)
                       {
                           MessageBox.Show("Invalid Username or Password", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                           return;
                       }
                       

                       

                      

                       if (finassigned > 0)
                       {

                          String finaname= icompcreation.GetAccountingNameUsingID(finassigned);

                          


                          frm_main mainForm = new frm_main(cmb_comp.Text, finaname, finassigned, db, logid);
                          
                           

                           int namepass = 0;

                           namepass = icomon.lgn(name, pw, mainForm.lbl_uname, mainForm.lbl_urole,mainForm.lbl_cost_center,mainForm.lbl_warehouse_master);

                           int roleid = 0;
                           try
                           {
                               roleid = int.Parse(mainForm.lbl_urole.Text);
                           }
                           catch
                           {
                               roleid = 0;
                           }

                           mainForm.rolid = roleid.ToString();

                           icomon.RoleInfo(roleid, mainForm.lbl_urole, mainForm.lbl_rights, mainForm.lbl_ristrict);

                           //insert login details
                           String systname = "";
                           try
                           {
                               systname = System.Windows.Forms.SystemInformation.ComputerName.ToString();
                           }
                           catch
                           {
                               systname = "";
                           }
                           bool chklogdetails = icomon.InsertLoginDetails(logid, mainForm.lbl_uname.Text, roleid, systname, "Active", "Desktop", db, ipaddrss);

                           if (chklogdetails == false)
                           {
                               MessageBox.Show("login failed", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                              

                               return;
                           }
                           //insert login details


                           if (chk_remember.Checked == true)
                           {
                               getreg.SetLogin("Login", name);
                               
                           }


                           this.Hide();
                           

                           mainForm.ShowDialog();
                          
                           
                           this.Close();

                          




                       }

                       else
                       {


                          

                           frm_companydetails comp = new frm_companydetails("");

                           

                           this.Hide();

                           

                           comp.ShowDialog();
                           this.Close();

                           frm_login login = new frm_login();

                           login.ShowDialog();
                           

                       }
                      

                   }
                
                else
                   {
                       
                       MessageBox.Show("Connection Failed", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);

                   }
                
            }

            else
            {
                
                MessageBox.Show("Invalid Username or Password", "Manishee - Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void Loadcompany()
        {
            getcompany.Getcompanylist(cmb_comp,cmb_compcode  );

          

            if (cmb_comp.Items.Count > 0)
            {

                cmb_comp.SelectedIndex = 0;

                cmb_compcode.SelectedIndex = 0;
            }


           
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_comp_SelectedIndexChanged(object sender, EventArgs e)
        {

            cmb_compcode.SelectedIndex = cmb_comp.SelectedIndex;

        }

        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {





        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmb_compcode_SelectedIndexChanged(object sender, EventArgs e)
        {

            lbl_compcode.Text = cmb_compcode.Text;
           
        }
    }
}
