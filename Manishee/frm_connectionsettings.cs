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


namespace Manishee
{
    public partial class frm_connectionsettings : Form
    {

        GetFirstCompany getcompany = new GetFirstCompany();
        bool compexist = false;
        public frm_connectionsettings()
        {
            InitializeComponent();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmb_installtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cmb_installtype .SelectedIndex == 2) 
            {
                lbl_connectiontype.Visible = true;
                cmb_connectiontype.Visible = true;
                lbl_server.Text = "IP Address";
                

            }

            else
            {
                lbl_connectiontype.Visible = false;
                cmb_connectiontype.Visible = false;
                lbl_server.Text = "SQL Server Name";
                lbl_port.Visible = false ;

            }
          


        }

        private void btn_testconnection_Click(object sender, EventArgs e)
        {

            if ((cmb_installtype .SelectedIndex == 0) || (cmb_installtype .SelectedIndex == -1))
            {
                MessageBox.Show("Select Installation Type", "Connection-Manishee");
                cmb_installtype.Focus();
                return;

            }



            if ((cmb_installtype .SelectedIndex == 2) && ((cmb_connectiontype .SelectedIndex == 0) || (cmb_connectiontype .SelectedIndex == -1)) )

            {
                MessageBox.Show("Select Connection Type", "Connection-Manishee");
                cmb_installtype.Focus();
                return;
                
            }


            if (txt_ServerName.Text=="")
            {

                MessageBox.Show("Enter " + lbl_server .Text , "Connection-Manishee");
                txt_ServerName.Focus();
                return;

            }

            if ((txt_username.Text == "") )
            {

                MessageBox.Show("Enter User Name", "Connection-Manishee");
                txt_username.Focus();
                return;

            }


            if ((txt_password.Text == ""))
            {

                MessageBox.Show("Enter Password", "Connection-Manishee");
                txt_password.Focus();
                return;

            }

            bool connecstring = false;

            connecstring= GetConnectionString();

            if (connecstring ==false )
            {
             
                MessageBox.Show("Registry Not Updated","Connection - Manishee");

                return;
            }

            else
            {
              
                
            }



        }

        private void cmb_installtype_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void frm_connectionsettings_Load(object sender, EventArgs e)
        {
            KeyPreview = true;
        }

        private void but_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }

        public void updateConfigFile(string con)
        {
            //updating config file
            XmlDocument XmlDoc = new XmlDocument();
            //Loading the Config file
            XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            foreach (XmlElement xElement in XmlDoc.DocumentElement)
            {
                if (xElement.Name == "connectionStrings")
                {
                    //setting the coonection string



                    xElement.FirstChild.Attributes[1].Value = con;

                    //  xElement.Attributes[1].Value = con;

                }
            }
            //writing the connection string in config file
            XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);


            //var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //var connectionStringsSection = (ConnectionStringsSection)config.GetSection("connectionStrings");
            //connectionStringsSection.ConnectionStrings["ClientCN"].ConnectionString = "server=localhost;user=root;port=3306;password=abc";
            //config.Save();
           ConfigurationManager.RefreshSection("connectionStrings");



            //System.Configuration.Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            //config.AppSettings.Settings["UserId"].Value = "test";

            

            //config.Save(ConfigurationSaveMode.Modified);

            //ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name); 


        }

       

        public bool GetConnectionString()

        {

            try
            {
                //Constructing connection string from the inputs
                StringBuilder Con = new StringBuilder("Data Source=");
                Con.Append(txt_ServerName.Text);
                Con.Append(";Initial Catalog=");
                Con.Append("master");
                Con.Append(";User Id=");
                Con.Append(txt_username.Text);
                Con.Append(";Password=");
                Con.Append(txt_password.Text);
                
               

                string strCon = Con.ToString();

                lbl_connectionstring.Text = strCon;

                //hide label connection
                lbl_connectionstring.Visible = false;
                //hide label connection

                updateConfigFile(strCon);

                string cs = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

                GetRegistryValues getreg = new GetRegistryValues();
                Connection cls = new Connection();
                bool constatus = false;
                bool regisstat = false;

                constatus=cls.Checkconnection();

                if (constatus ==true)
                {

                    MessageBox.Show("Connection Sucessfull !!!", "Connection - Manishee");

                    lbl_connectionresult.Text = "Connection Sucessfull !!!";
                    lbl_connectionresult.ForeColor = Color.Green;

                    regisstat= getreg.SetServer(cmb_installtype .Text ,txt_ServerName .Text ,txt_username .Text ,txt_password .Text );

                    if (regisstat==true )
                    {

                        Form company = new frm_companydetails("1");
                        Form login = new frm_login();


                       compexist= getcompany.IsCompanyExists();


                       if (compexist == false)
                       {
                           this.Hide();

                           
                           company.ShowDialog();

                           this.Close();
                       }
                        
                        else if (compexist ==true )
                        {
                            this.Hide();

                            login.ShowDialog();

                            this.Close();

                        }


                        

                       return true;
                    }

                    else
                    {

                        return false;
                    }


                   
                }

                else
                {
                    MessageBox.Show("Connection failed !!!!!", "Connection - Manishee");

                    lbl_connectionresult.Text = "Connection failed !!!!!";

                    lbl_connectionresult.ForeColor = Color.Red;

                    return false;

                }

               // ConfigurationManager.RefreshSection("connectionStrings");
                

                
            }

            catch (Exception E)
            {
                MessageBox.Show("Error :" + E);
                return false;
            }


        }

        private void cmb_connectiontype_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmb_connectiontype .SelectedIndex ==2)
            {
                lbl_port.Visible = true;

                            }

            else
            {
                lbl_port.Visible = false;
            }


        }

        private void txt_ServerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == Convert.ToChar(Keys.Enter))
            //{



            //    this.BeginInvoke(new MethodInvoker(() =>
            //    {

            //        SendKeys.Send("{Tab}");


            //    }));

            //}

            if (cmb_installtype.SelectedIndex == 2)
            {
                if (!char.IsControl(e.KeyChar)
            && !char.IsDigit(e.KeyChar)
            && e.KeyChar != '.')
                {
                    e.Handled = true;
                }

                // only allow one decimal point
                if (e.KeyChar == '.'
                    && (sender as TextBox).Text.IndexOf('.') > 4)
                {
                    e.Handled = true;
                }
            }
        }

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

        private void chk_usrpass_CheckedChanged(object sender, EventArgs e)
        {
            //if (chk_usrpass .Checked ==true )
            //{
            //    txt_username.Enabled = true;
            //    txt_password.Enabled = true ;

            //}

            //else
            //{
            //    txt_username.Enabled = false ;
            //    txt_password.Enabled = false ;
            //}



        }


    }
}
