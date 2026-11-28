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
using System.Security.Cryptography;
using System.IO;


namespace Manishee
{
    public partial class frm_licensedetails : Form
    {

        ILicensedetails ilcen = new LicensedetailsClass();

       

        String keyText = "";

        String systemid = "";

        String Encrpsysid = "";

        public frm_licensedetails()
        {
            InitializeComponent();

        }

        private void frm_licensedetails_Load(object sender, EventArgs e)
        {
            systemid = "";
            var managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BaseBoard");
            foreach (var managementObject in managementObjectSearcher.Get())
            {
                systemid = managementObject["SerialNumber"].ToString();
            }
            //keyText = "Tera33AAJFTerp@!%23478";

            if (string.IsNullOrWhiteSpace(systemid))
            {
                managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BIOS");
                foreach (var managementObject in managementObjectSearcher.Get())
                {
                    systemid = managementObject["SerialNumber"].ToString();
                }
            }

                keyText = ilcen.EncDecKeys();

            

            txt_systemid.Text = systemid;

            Encrpsysid = ilcen.Encryption(keyText, systemid);

          
            String chksystemid = ilcen.CheckSystemID(Encrpsysid);

            if (chksystemid != "")
            {

                LoadDetails(Encrpsysid, 0); //0 means loading flag
                    
               
            }
            else
            {
                btn_update.Enabled = false;

                btn_uninstall.Enabled = false;
            }


            try
            {
               
                txt_licensename.Enabled = false;

                txt_dealer.Enabled = false;

                txt_systemid.Enabled = false;

                dt_caution.Enabled = false;

                dt_subscription.Enabled = false;

            }
            catch
            {

            }

          
        }

        public void LoadDetails(String Ensysid, int loadflg)
        {
            bool loadLD = ilcen.LoadLicenseDetails(Ensysid, txt_licenseid, txt_licensename, txt_dealer, txt_password, dt_caution, dt_subscription, keyText);

            if (loadflg == 0)
            {
                if (loadLD == true)
                {
                    btn_register.Enabled = false;

                    txt_licenseid.Enabled = false;

                    txt_password.Enabled = false;
                }
                else
                {
                    btn_update.Enabled = false;

                    btn_uninstall.Enabled = false;
                }
            }
            
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_register_Click(object sender, EventArgs e)
        {


            String cautiondate = "";
            String subscriptiondate = "";
            int user = 0;
            int modules = 0;
            //String productname = "";
           // String version = "";

            int status = 0;
            if (chk_active.Checked == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }

            try
            {

                if (txt_licenseid.Text.Trim() == "")
                {
                    MessageBox.Show("Enter license no", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_licenseid.Focus();

                    return;
                }

                //if (txt_licensename.Text.Trim() == "")
                //{
                //    MessageBox.Show("Enter licensename");

                //    return;
                //}

                if (txt_password.Text.Trim() == "")
                {
                    MessageBox.Show("Enter password", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_password.Focus();

                    return;
                }

                //server

                DataTable Sdt = new DataTable();

                Sdt = ilcen.FindLicenseDetailsFromServer(txt_licenseid.Text.Trim(), txt_password.Text.Trim());

                String Slicenseid = "";
                try
                {
                    Slicenseid = Sdt.Rows[0][0].ToString();
                }
                catch
                {
                    Slicenseid = "";
                }

                if (Slicenseid == "")
                {
                    MessageBox.Show("Invalid License No", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_licenseid.Focus();

                    return;
                }
                else
                {
                    if (Slicenseid != txt_licenseid.Text.Trim())
                    {
                        MessageBox.Show("Invalid License No", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_licenseid.Focus();

                        return;
                    }
                }

                String Slicensename = "";
                try
                {
                    Slicensename = Sdt.Rows[0][1].ToString();
                }
                catch
                {
                    Slicensename = "";
                }

                String Sdealer = "";
                try
                {
                    Sdealer = Sdt.Rows[0][2].ToString();
                }
                catch
                {
                    Sdealer = "";
                }

                String Slicpassword = "";
                try
                {
                    Slicpassword = Sdt.Rows[0][3].ToString();
                }
                catch
                {
                    Slicpassword = "";
                }

                if (Slicpassword == "")
                {
                    MessageBox.Show("Invalid password", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_password.Focus();

                    return;
                }
                else
                {
                    //Slicpassword = ilcen.Decryption(keyText, Slicpassword);

                    if (Slicpassword != txt_password.Text.Trim())
                    {
                        MessageBox.Show("Invalid password", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_licenseid.Focus();

                        return;
                    }
                }

                String Ssystemid = "";
                try
                {
                    Ssystemid = Sdt.Rows[0][4].ToString();
                }
                catch
                {
                    Ssystemid = "";
                }

                //if (Ssystemid != "")
                //{
                //    Ssystemid = ilcen.Decryption(keyText, Ssystemid);
                //}
                if (status == 0)
                {
                    if (Ssystemid != "")
                    {
                        MessageBox.Show("This license is already register", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_password.Focus();

                        return;
                    }
                }

                String Sprodname = "";
                try
                {
                    Sprodname = Sdt.Rows[0][5].ToString();
                }
                catch
                {
                    Sprodname = "";
                }

                String Sversion = "";
                try
                {
                    Sversion = Sdt.Rows[0][6].ToString();
                }
                catch
                {
                    Sversion = "";
                }

                String Suser = "";
                try
                {
                    Suser = Sdt.Rows[0][7].ToString();
                }
                catch
                {
                    Suser = "";
                }

                try
                {
                    user = int.Parse(Suser);
                }
                catch
                {
                    user = 0;
                }

                String Smodule = "";
                try
                {
                    Smodule = Sdt.Rows[0][8].ToString();
                }
                catch
                {
                    Smodule = "";
                }

                try
                {
                    modules = int.Parse(Smodule);
                }
                catch
                {
                    modules = 0;
                }

                String Scautiondt = "";
                try
                {
                    Scautiondt = Sdt.Rows[0][9].ToString();
                }
                catch
                {
                    Scautiondt = "";
                }

                String Ssubscripdt = "";
                try
                {
                    Ssubscripdt = Sdt.Rows[0][10].ToString();
                }
                catch
                {
                    Ssubscripdt = "";
                }

                String Sextraid = "";
                try
                {
                    Sextraid = Sdt.Rows[0][11].ToString();
                }
                catch
                {
                    Sextraid = "";
                }

                int eextraid = 0;
                try
                {
                    eextraid = int.Parse(Sextraid);
                }
                catch
                {
                    eextraid = 0;
                }

                if (Sextraid != "")
                {

                    bool serverupdate = ilcen.UpdateServerLicenseDetails(systemid, eextraid);

                    if (serverupdate == false)
                    {
                        MessageBox.Show("License registration failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    //Server
                    try
                    {
                        cautiondate = Scautiondt.Substring(0, 10);

                        String day = cautiondate.Substring(0, 2);
                        String mon = cautiondate.Substring(3, 2);
                        String yr = cautiondate.Substring(6, 4);

                        cautiondate = "" + yr + "-" + mon + "-" + day + "";
                    }
                    catch
                    {
                        cautiondate = "";
                    }


                    try
                    {
                        subscriptiondate = Ssubscripdt.Substring(0, 10);

                        String day = subscriptiondate.Substring(0, 2);
                        String mon = subscriptiondate.Substring(3, 2);
                        String yr = subscriptiondate.Substring(6, 4);

                        subscriptiondate = "" + yr + "-" + mon + "-" + day + "";
                    }
                    catch
                    {
                        subscriptiondate = "";
                    }


                    //try
                    //{
                    //    cautiondate = dt_caution.Value.ToString("yyyy-MM-dd");
                    //}
                    //catch
                    //{
                    //    cautiondate = "";
                    //}

                    //try
                    //{
                    //    subscriptiondate = dt_subscription.Value.ToString("yyyy-MM-dd");
                    //}
                    //catch
                    //{
                    //    subscriptiondate = "";
                    //}


                    //Local

                    String password = "";

                    password = txt_password.Text.Trim();

                    String Enppassword = ilcen.Encryption(keyText, password);

                    String Enpcautiondt = ilcen.Encryption(keyText, cautiondate);

                    String Enpsubdate = ilcen.Encryption(keyText, subscriptiondate);

                    Encrpsysid = ilcen.Encryption(keyText, txt_systemid.Text.Trim());


                    Suser = ilcen.Encryption(keyText, user.ToString());

                    Smodule = ilcen.Encryption(keyText, modules.ToString());

                    //String chksystemid = ilcen.CheckSystemID(Encrpsysid);

                    if (status == 1)
                    {
                        String sqlqry = "insert into fl_licensedetails (flicenseid,flicensename,fdealer,flicensepassword,fsystemid,fproductname,fversion,fusers,fmodules,fcautiondt,fsubscriptiondt) values('" + txt_licenseid.Text.Trim() + "','" + Slicensename + "','" + Sdealer + "',convert(varbinary(max),'" + Enppassword + "'),convert(varbinary(max),'" + Encrpsysid + "'),'" + Sprodname + "','" + Sversion + "',convert(varbinary(max),'" + Suser + "'),convert(varbinary(max),'" + Smodule + "'),convert(varbinary(max),'" + Enpcautiondt + "'),convert(varbinary(max),'" + Enpsubdate + "'))";

                        MessageBox.Show(sqlqry, "Manishee");

                        return;
                    }

                    //if (chksystemid == "")
                    //{
                    bool savechk = ilcen.insertlocaldb(txt_licenseid.Text.Trim(), Slicensename, Sdealer, Enppassword, Encrpsysid, Sprodname, Sversion, Suser, Smodule, Enpcautiondt, Enpsubdate);

                    if (savechk == false)
                    {
                        MessageBox.Show("License registration failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    MessageBox.Show("License registration Successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDetails(Encrpsysid, 1);//1 means saving or update flag

                    txt_licenseid.Enabled = false;

                    txt_password.Enabled = false;

                    btn_update.Enabled = true;

                    btn_uninstall.Enabled = true;

                    btn_register.Enabled = false;

                    //return;
                }
                else
                {
                    MessageBox.Show("License registration failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

            }
            catch
            {
                MessageBox.Show("License registration failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            //}
            //else
            //{
            //    String Decrysysid = ilcen.Decryption(keyText, chksystemid);

            //    ilcen.Updatelocaldb(txt_dealer.Text.Trim(), user, modules, Enpcautiondt, Enpsubdate, Encrpsysid);
            //}
            //Loacl
        }

        private void btn_uninstall_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult DialogResult = MessageBox.Show("Are you sure want to uninstall license?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (DialogResult == DialogResult.No)
                {
                    return;
                }


                DataTable Sdt = new DataTable();

                Sdt = ilcen.FindLicenseDetailsFromServer(txt_licenseid.Text.Trim(), txt_password.Text.Trim());

                String Slicenseid = "";
                try
                {
                    Slicenseid = Sdt.Rows[0][0].ToString();
                }
                catch
                {
                    Slicenseid = "";
                }

                if (Slicenseid == "")
                {
                    MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_licenseid.Focus();

                    return;
                }
                else
                {
                    if (Slicenseid != txt_licenseid.Text.Trim())
                    {
                        MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_licenseid.Focus();

                        return;
                    }
                }

                String Slicpassword = "";
                try
                {
                    Slicpassword = Sdt.Rows[0][3].ToString();
                }
                catch
                {
                    Slicpassword = "";
                }

                if (Slicpassword == "")
                {
                    MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_password.Focus();

                    return;
                }
                else
                {
                    //Slicpassword = ilcen.Decryption(keyText, Slicpassword);

                    if (Slicpassword != txt_password.Text.Trim())
                    {
                        MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_licenseid.Focus();

                        return;
                    }
                }

                String Ssystemid = "";
                try
                {
                    Ssystemid = Sdt.Rows[0][4].ToString();
                }
                catch
                {
                    Ssystemid = "";
                }

                //if (Ssystemid != "")
                //{
                //    Ssystemid = ilcen.Decryption(keyText, Ssystemid);
                //}

                if (Ssystemid != systemid)
                {
                    MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                String Sextraid = "";
                try
                {
                    Sextraid = Sdt.Rows[0][11].ToString();
                }
                catch
                {
                    Sextraid = "";
                }

                int eextraid = 0;
                try
                {
                    eextraid = int.Parse(Sextraid);
                }
                catch
                {
                    eextraid = 0;
                }

                if (Sextraid != "")
                {
                    bool serverupdate = ilcen.UpdateServerLicenseDetails("", eextraid);

                    if (serverupdate == false)
                    {
                        MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    bool localupdate = ilcen.DeleteLicenseDetailsLDb(Encrpsysid);

                    if (localupdate == false)
                    {
                        MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    MessageBox.Show("Uninstallation Successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();

                    //return;
                }
                else
                {
                    MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                
            }
            catch
            {
                MessageBox.Show("Uninstallation failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
           
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            String cautiondate = "";
            String subscriptiondate = "";
            int user = 0;
            int modules = 0;
            String productname = "";
            String version = "";
            try
            {
                DialogResult DialogResult = MessageBox.Show("Are you sure want to update license?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (DialogResult == DialogResult.No)
                {
                    return;
                }

                DataTable Sdt = new DataTable();

                Sdt = ilcen.FindLicenseDetailsFromServer(txt_licenseid.Text.Trim(), txt_password.Text.Trim());


                String Slicenseid = "";
                try
                {
                    Slicenseid = Sdt.Rows[0][0].ToString();
                }
                catch
                {
                    Slicenseid = "";
                }

                if (Slicenseid == "")
                {
                    MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                else
                {
                    if (Slicenseid != txt_licenseid.Text.Trim())
                    {
                        MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }

                String Slicpassword = "";
                try
                {
                    Slicpassword = Sdt.Rows[0][3].ToString();
                }
                catch
                {
                    Slicpassword = "";
                }

                if (Slicpassword == "")
                {
                    MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_password.Focus();

                    return;
                }
                else
                {
                    //Slicpassword = ilcen.Decryption(keyText, Slicpassword);

                    if (Slicpassword != txt_password.Text.Trim())
                    {
                        MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_licenseid.Focus();

                        return;
                    }
                }


                String Ssystemid = "";
                try
                {
                    Ssystemid = Sdt.Rows[0][4].ToString();
                }
                catch
                {
                    Ssystemid = "";
                }

                //if (Ssystemid != "")
                //{
                //    Ssystemid = ilcen.Decryption(keyText, Ssystemid);
                //}

                if (Ssystemid != systemid)
                {
                    MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                String Sdealer = "";
                try
                {
                    Sdealer = Sdt.Rows[0][2].ToString();
                }
                catch
                {
                    Sdealer = "";
                }

                String Suser = "";
                try
                {
                    Suser = Sdt.Rows[0][7].ToString();
                }
                catch
                {
                    Suser = "";
                }

                try
                {
                    user = int.Parse(Suser);
                }
                catch
                {
                    user = 0;
                }

                String Smodule = "";
                try
                {
                    Smodule = Sdt.Rows[0][8].ToString();
                }
                catch
                {
                    Smodule = "";
                }
                
                try
                {
                    modules = int.Parse(Smodule);
                }
                catch
                {
                    modules = 0;
                }

                String Scautiondt = "";
                try
                {
                    Scautiondt = Sdt.Rows[0][9].ToString();
                }
                catch
                {
                    Scautiondt = "";
                }

                String Ssubscripdt = "";
                try
                {
                    Ssubscripdt = Sdt.Rows[0][10].ToString();
                }
                catch
                {
                    Ssubscripdt = "";
                }

                

                try
                {
                    cautiondate = Scautiondt.Substring(0, 10);

                    String day = cautiondate.Substring(0, 2);
                    String mon = cautiondate.Substring(3, 2);
                    String yr = cautiondate.Substring(6, 4);

                    cautiondate = "" + yr + "-" + mon + "-" + day + "";
                }
                catch
                {
                    cautiondate = "";
                }


                try
                {
                    subscriptiondate = Ssubscripdt.Substring(0, 10);

                    String day = subscriptiondate.Substring(0, 2);
                    String mon = subscriptiondate.Substring(3, 2);
                    String yr = subscriptiondate.Substring(6, 4);

                    subscriptiondate = "" + yr + "-" + mon + "-" + day + "";
                }
                catch
                {
                    subscriptiondate = "";
                }

                String Enpcautiondt = ilcen.Encryption(keyText, cautiondate);

                String Enpsubdate = ilcen.Encryption(keyText, subscriptiondate);

                Suser = ilcen.Encryption(keyText, user.ToString());

                Smodule = ilcen.Encryption(keyText, modules.ToString());

                bool updateflg = ilcen.Updatelocaldb(txt_dealer.Text.Trim(), Suser, Smodule, Enpcautiondt, Enpsubdate, Encrpsysid);

                if (updateflg == false)
                {
                    MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                MessageBox.Show("Update Successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDetails(Encrpsysid, 1);//1 means saving or update flag

                return;
            }
            catch
            {
                MessageBox.Show("Update failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
        }

        private void chk_active_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_active.Checked == true)
            {
                txt_systemid.Enabled = true;
            }
            else
            {
                txt_systemid.Enabled = false;
            }
        }


        

        


        

        
    }
}
