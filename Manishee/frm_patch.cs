using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Configuration;
using System.Globalization;
using System.Threading;


namespace Manishee
{
    public partial class frm_patch : Form
    {
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        ICommonFunctions icomon = new CommonFunctionClass();
        AppConfigUpdateDB confdbupdate = new AppConfigUpdateDB();
        Ipatch patch = new patch();
        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        SqlDataReader dr;

        private frm_login login;
        string data = "";
        string dcomdb = "";

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_patch(string cname, string db)//string db
        {


            InitializeComponent();
         
            // LoadDatabaseNames();

            data = cname;

            dcomdb = db;



        }


        private void frm_patch_Load(object sender, EventArgs e)
        {
            txt_Name.ReadOnly = true;
            txt_Name.Enabled = false;
            string Name = txt_Name.Text;

            string Database = cmb_dtb.Text;
            //patch.demo(Database);


            List<string> databaseNames = patch.GetDatabaseNames();

            cmb_dtb.Items.AddRange(databaseNames.ToArray());

            cmb_dtb.Text = dcomdb;
            txt_Name.Text = data.Substring(0, data.IndexOf("-"));

            try
            {
                DateTime lastUpdatedDate = patch.GetLastUpdatedDate(dcomdb);
                //DateTime lastUpdatedDate = (patch != null) ? patch.GetLastUpdatedDate(Database) : DateTime.MinValue;


                if (lastUpdatedDate != DateTime.MinValue)
                {
                    lbl_updateddate.Text = "Last Updated Date: " + lastUpdatedDate.ToString("MMMM dd yyyy h:mmtt");
                }
                else
                {
                    lbl_updateddate.Text = "Last Updated Date: Not Available";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }




        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_dtb_SelectedIndexChanged(object sender, EventArgs e)
        {

            //txt_Name.Text = cmb_dtb.SelectedItem.ToString();
            UpdateCompanyName();

        }

        private void UpdateCompanyName()
        {
            string Database = cmb_dtb.Text;

            if (cmb_dtb.SelectedItem != null)
            {
                string selectedDatabase = cmb_dtb.SelectedItem.ToString();

                string companyName = patch.GetCompanynameFromDatabase(selectedDatabase);


                txt_Name.Text = companyName;

                if (!string.IsNullOrEmpty(companyName))
                {

                    txt_Name.ReadOnly = true;
                    cmb_dtb.Enabled = false;
                }
                else
                {
                    txt_Name.ReadOnly = false;
                    cmb_dtb.Enabled = true;
                }


            }
        }

        //public string connectionString = "Data Source=.;Initial Catalog=Manishee00001;User ID=sa;Password=focus@123";
       
        private void btn_save_Click(object sender, EventArgs e)
        {
            string Name = txt_Name.Text;
            string Database = cmb_dtb.Text;
           
            
            if (string.IsNullOrEmpty(Database))
            {
                MessageBox.Show("Please choose a value for Database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrEmpty(Name))
            {
                MessageBox.Show("Please enter a value for Name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int newRecordID = patch.InsertPatchStatus(1, Database);
                DateTime lastUpdatedDate = patch.GetLastUpdatedDate(Database);

                lbl_updateddate.Text = "Last Updated Date: " + lastUpdatedDate.ToString("MMMM dd yyyy h:mmtt");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


            //ExecuteCombinedQueries();
           create();
        }
        
        
        //both to read and show a last updated date show in database and label
       void ExecuteCombinedQueries()
        {
            //ExecuteQueriesFromFile(@"C:\Users\Lenovo\Desktop\sql\Manisheequeries.xml");
            //ExecuteQueriesAndUpdateLabel(@"C:\Users\Lenovo\Desktop\sql\patchtable.xml");
        }

        private void ExecuteQueriesFromFile(string filePath)
        {
            try
            {
                using (XmlReader reader = XmlReader.Create(filePath))
                {
                    while (reader.Read())
                    {
                        if (reader.IsStartElement())
                        {
                            switch (reader.Name.ToString())
                            {
                                case "item":
                                    string query = reader.ReadString().Trim();
                                    bool queryFailed = false;

                                    Thread queryThread = new Thread(() =>
                                    {
                                        try
                                        {
                                            icompcreation.TableCreation(query);
                                        }
                                        catch (Exception ex)
                                        {
                                            queryFailed = true;
                                            MessageBox.Show("Error executing query: " + query + "\n\n" + ex.Message, "Script Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    });

                                    queryThread.Start();
                                    queryThread.Join();

                                    if (queryFailed)
                                    {
                                        MessageBox.Show("Query failed to execute: " + query, "Query Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }

                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing script: " + ex.Message, "Script Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       /* private void ExecuteQueriesAndUpdateLabel(string filePath)
        {
            Name = "";
            ExecuteQueriesFromFile(filePath);

            try
            {
                int newRecordID = patch.InsertPatchStatus(1);
                DateTime lastUpdatedDate = patch.GetLastUpdatedDate();

                lbl_updateddate.Text = "Last Updated Date: " + lastUpdatedDate.ToString("MMMM dd yyyy h:mmtt");//HH:mm:ss
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            mfrm.StartPosition = FormStartPosition.CenterScreen;
            mfrm.ShowDialog();
        }*/


        void create()
        {
            try
            {

                String Directoryy = getreg.GetRegistryName("InstallDirectory");

                using (XmlReader reader = XmlReader.Create(@"" + Directoryy + "Patch.xml"))
                {
                    while (reader.Read())
                    {
                        if (reader.IsStartElement())
                        {
                            switch (reader.Name.ToString())
                            {
                                case "item":
                                    string query = reader.ReadString().Trim();
                                    bool queryFailed = false;

                                    Thread queryThread = new Thread(() =>
                                    {
                                        try
                                        {
                                            icompcreation.TableCreation(query);
                                        }
                                        catch (Exception ex)
                                        {
                                            queryFailed = true;
                                            MessageBox.Show("Error executing query: " + query + "\n\n" + ex.Message, "Script Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    });

                                    queryThread.Start();
                                    queryThread.Join();

                                    if (queryFailed)
                                    {
                                        MessageBox.Show("Query failed to execute: " + query, "Query Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }

                                    break;
                            }
                        }
                    }
                }

                //MessageBox.Show("Script executed successfully!", "Script Execution Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mfrm.StartPosition = FormStartPosition.CenterScreen;
                mfrm.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing script: " + ex.Message, "Script Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
       
    }
}
