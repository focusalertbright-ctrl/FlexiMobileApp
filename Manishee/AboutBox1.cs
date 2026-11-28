using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    partial class AboutBox1 : Form
    {
        GetRegistryValues getreg = new GetRegistryValues();
        public AboutBox1()
        {
            InitializeComponent();
            //this.Text = String.Format("About {0}", AssemblyTitle);
            //this.lbl_productname.Text = AssemblyProduct;
            //this.lbl_version.Text = String.Format("Version {0}", AssemblyVersion);
            //this.lbl_copyright.Text = AssemblyCopyright;
            //this.lbl_companyname.Text = AssemblyCompany;
            //this.txt_description.Text = AssemblyDescription; //ori
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_license_Click(object sender, EventArgs e)
        {

            

            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {
                MessageBox.Show("You dont have rights to Register License", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }


            this.Hide();

            Form licensedetails = new frm_licensedetails();


            //newMDIChild.StartPosition = FormStartPosition.Manual;
            //newMDIChild.Left = 90;
            //newMDIChild.Top = 50;
            //this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            licensedetails.ShowDialog();

            this.Close();
        }

        private void AboutBox1_Load(object sender, EventArgs e)
        {
            //lbl_productname.Text = "Manishee";

            //lbl_version.Text = "Version 1.1";

            //lbl_copyright.Text = "Copyright © 2023 Tera ERP Solutions";

            //txt_description.Text = "Warning:- This computer program is protected by copyright laws and international treaties, unauthorized reproduction or distribution of this program or any portion of it may result in severe civil and criminal penalities and will be prosecuted to the maximum extent possible.";

            /*String releasedate = "";
            try
            {
                DateTime buildDate = new FileInfo(Assembly.GetExecutingAssembly().Location).LastWriteTime;

                releasedate = buildDate.Date.ToString("dd-MM-yyyy");

                releasedate = Regex.Replace(releasedate, @"-", @"/");
            }
            catch
            {

            }

            lbl_releasedate.Text = releasedate;*/

            //2026//

            String pathdetails = getreg.GetRegistryName("InstallDirectory");

            string exePath = Path.Combine(pathdetails, "Manishee.exe");

            DateTime created = File.GetCreationTime(exePath);

            lbl_version.Text = "Version " + frm_main.instance.lbl_versioncontrol.Text;

            lbl_releasedate.Text = created.ToString("dd-MM-yyyy");

            //2026//
        }

    }
}
