
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_backup : Form
    {

        Connection connget = new Connection();
        public SqlConnection con;
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        GetRegistryValues getreg = new GetRegistryValues ();

        ICommonFunctions icomon = new CommonFunctionClass();

        public SqlCommand cmd;


        ILicensedetails ilcen = new LicensedetailsClass();
        public frm_backup(String backupflg)
        {
            InitializeComponent();

            txt_backupflg.Text = backupflg;

            if (txt_backupflg .Text =="1")
            {
                btn_close.Enabled = false;

            }

        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }
            }
            return base.ProcessDialogKey(keyData);
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog diag = new FolderBrowserDialog();
            if (diag.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string folder = diag.SelectedPath;  //selected folder path

                txt_path.Text = folder;

                LoadDetails();
                
              
               


            } 
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_backup_Click(object sender, EventArgs e)
        {
            if(txt_path.Text =="")
            {
                MessageBox.Show("Select path", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;

            }

            if (txt_filename.Text == "")
            {
                MessageBox.Show("Filename must be entered", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;

            }

            if (txt_database.Text == "")
            {
                MessageBox.Show("Filename must be entered", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;

            }


            bool isbackup = false;

            //if ("Server" == "Server") //30092023
            //{
            //    Thread thread = new Thread(() => { isbackup = icompcreation.BackupDatabase(txt_database.Text, txt_filename.Text, txt_path.Text); });
            //    thread.Start();
            //    lbl_process.Text = "Backup Being Process Please Wait......... ";
            //    thread.Join();
            //}
            //else
            //{
            //    Thread thread1 = new Thread(() => { isbackup = icompcreation.BackupDatabase(txt_database.Text, txt_filename.Text, txt_path.Text); });
            //    thread1.Start();
            //    lbl_process.Text = "Backup Being Process Please Wait......... ";
            //    thread1.Join();
            //}

            Thread thread = new Thread(() => { isbackup = icompcreation.BackupDatabase(txt_database.Text, txt_filename.Text, txt_path.Text); });
            thread.Start();
            lbl_process.Text = "Backup being process please wait......... ";
            thread.Join();


          if (isbackup ==true)
          {
              //TFlxy Backup
              String filname = txt_filename.Text + "TFlxy";
              ilcen.BackupDatabase("TFlxy", filname, txt_path.Text);
              //TFlxy Backup

              MessageBox.Show("Backup successful", "Manishee - Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
              lbl_process.Text = "";

              if (txt_backupflg .Text =="1")
              {

                  this.Close();
              }
          }

          else
          {
              MessageBox.Show("Backup not successful", "Manishee - Backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
              lbl_process.Text = "";

              if (txt_backupflg.Text == "1")
              {

                  this.Close();
              }
          }
        }


       
       

        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadDetails()
        {
            txt_filename.Text = frm_main.instance.parentcompay;

            txt_database.Text = frm_main.instance.parentdb;
        }

        private void frm_backup_Load(object sender, EventArgs e)
        {
            txt_path.Text = getreg.GetRegistryName("BackupDirectory");

            LoadDetails();
        }

        private void btn_googledrive_Click(object sender, EventArgs e)
        {
            string folderId = "";

            int fvind = 3000;

            int emailtype = 1;

            DataTable dt = icomon.GetEmailPrintSettingsDetails(fvind, emailtype);
            if (dt.Rows.Count > 0)
            {
                folderId = dt.Rows[0]["fcol6"].ToString();
            }

                SendFileGoogleDrive(folderId);
        }



        public async void SendFileGoogleDrive(String googledrivefolderid)
        {
            try
            {
                // ============================================
                // BACKUP FILE
                // ============================================


                string backupFolder = getreg.GetRegistryName("BackupDirectory");


                backupFolder = backupFolder.Trim('\\');

                // Latest normal BAK file (excluding TFlxy)
                FileInfo latestNormalBak = new DirectoryInfo(backupFolder)
                    .GetFiles("*.BAK")
                    .Where(f => f.Name.IndexOf("TFlxy", StringComparison.OrdinalIgnoreCase) < 0)
                    .OrderByDescending(f => f.LastWriteTime)
                    .FirstOrDefault();

                if (latestNormalBak != null)
                {
                    backupFolder = backupFolder + "\\"+ latestNormalBak.Name;
                }
                else
                {
                    MessageBox.Show(
                        "Backup file not found:\r\n\r\n" +
                        backupFolder,
                        "Backup",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
                

                string backupFile = backupFolder;


                String pathdetails = getreg.GetRegistryName("InstallDirectory");


                // ============================================
                // GOOGLE CREDENTIALS
                // ============================================

                string credentialsFile =
                    Path.Combine(
                        pathdetails,
                        "credentials.json");

                


                // ============================================
                // GOOGLE DRIVE FOLDER ID
                // ============================================

                string folderId = googledrivefolderid;
                    


                // ============================================
                // CHECK BACKUP FILE
                // ============================================

                if (!File.Exists(backupFile))
                {
                    MessageBox.Show(
                        "Backup file not found:\r\n\r\n" +
                        backupFile,
                        "Backup",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                // ============================================
                // CHECK CREDENTIALS
                // ============================================

                if (!File.Exists(credentialsFile))
                {
                    MessageBox.Show(
                        "Google credentials file not found:\r\n\r\n" +
                        credentialsFile,
                        "Google Drive",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }


                // ============================================
                // DISABLE BUTTON
                // ============================================


                lbl_process.Text = "Uploading...";



                // ============================================
                // GOOGLE DRIVE OBJECT
                // ============================================

                GoogleDriveOAuth drive =
                    new GoogleDriveOAuth(
                        credentialsFile,
                        folderId);


                // ============================================
                // UPLOAD
                // ============================================

                string result =
                    await drive.UploadFileAsync(
                        backupFile);


                // ============================================
                // SUCCESS
                // ============================================

                lbl_process.Text = "";

                MessageBox.Show(
                    result,
                    "Google Drive Backup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // ============================================
                // ERROR
                // ============================================

                lbl_process.Text = "";

                MessageBox.Show(
                    ex.ToString(),
                    "Google Drive Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                lbl_process.Text = "";
            }
        }







    }
}
