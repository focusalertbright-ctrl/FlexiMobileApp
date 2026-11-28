using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.SqlServer.Server;
using System.Data.SqlClient;
using System.Threading;

namespace Manishee
{
    public partial class frm_restore : Form
    {
        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        bool getcomp = false;
        String maxcompcode = "";
        IGetNextCompanyCode iget = new GetNextCompCodeClass();
        String getnextcompcode = "";
        ICommonFunctions icomon = new CommonFunctionClass();
        ICompanyTableCreation icompcreation = new CompanyTableCreation();

        ILicensedetails ilcen = new LicensedetailsClass();
        public frm_restore()
        {
            InitializeComponent();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Restore Company", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }
            }
            return base.ProcessDialogKey(keyData);
        }


        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();

           

           // MessageBox.Show(ext);
        }


        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {

    
        
        }

        public void Restore()
        {
            try
            {

                con = connget.Getconnection();

                String sqlqry = "RESTORE DATABASE [" + txt_database.Text + "] FROM DISK='" + txt_path.Text + "' WITH " + BackupFiles.MoveClause(con, txt_path.Text, txt_mdflocation.Text, txt_ldflocation.Text) + ",replace";
                                
                SqlCommand cmd = new SqlCommand(sqlqry , con);
                cmd.ExecuteNonQuery();
               
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
            }
            
        }

        private void frm_restore_Load(object sender, EventArgs e)
        {

            //
            String servertype = getreg.GetRegistryName("ServerType");
            if (servertype == "Server")
            {
                int chkuserdt = 0;

                chkuserdt = ilcen.UserLoginRestrictionChk();

                if (chkuserdt != 0)
                {
                    MessageBox.Show("Some node are working,Please close the node", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    this.Close();

                    return;
                }
            }
            //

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

            String dbdir = getreg.GetRegistryName("DatabaseDirectory");

            txt_mdflocation.Text = "" + dbdir + "" + txt_database.Text + ".mdf";

            txt_ldflocation.Text = "" + dbdir  + "" + txt_database.Text + "_lg.ldf";
        }

        private void btn_restore_Click(object sender, EventArgs e)
        {

            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txt_path.Text=="")
            {

                MessageBox.Show("Select Path", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txt_database.Text == "")
            {

                MessageBox.Show("Next Database cannot be empty", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            if (txt_mdflocation.Text == "")
            {

                MessageBox.Show("MDF Location cannot be empty", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txt_ldflocation.Text == "")
            {

                MessageBox.Show("LDF Location cannot be empty", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txt_company.Text == "")
            {

                MessageBox.Show("Invalid File Name", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            string strcomp = txt_company.Text.Trim ();
            string exdb = strcomp.Substring(0, strcomp.LastIndexOf("-"));

            bool chkdup = getcompany.CheckDuplicateCompanyName(exdb );
            
            if (chkdup ==true )
            {

                MessageBox.Show(" " + txt_company.Text + " Company Aleady Exists cannot be restored", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            String dbdir = getreg.GetRegistryName("DatabaseDirectory");
            bool isdb=false ;
            isdb = icompcreation.DBCreation(dbdir, txt_database.Text.Trim());

            if (isdb ==true )
            {
                bool isrest = false;
                Thread thread = new Thread(() => { isrest = icompcreation.RestoreBackup(txt_database.Text.Trim(), txt_path.Text.Trim(), txt_mdflocation.Text.Trim(), txt_ldflocation.Text.Trim()); });
                thread.Start();
                lbl_process.Text = "Restoring Backup Please Wait......... ";
                thread.Join();

                if (isrest ==true )
                {

                    //TFlxy Database Creation
                    bool dbTflxy = icompcreation.DBCreation(dbdir, "TFlxy");
                    //TFlxy Database Creation

                    //License table creation
                    String licensetable = "CREATE TABLE [dbo].[fl_licensedetails]([flicenseid] [nvarchar](100) NOT NULL,[flicensename] [nvarchar](100) NOT NULL,[fdealer] [nvarchar](100) NOT NULL,[flicensepassword] [varbinary](max) NOT NULL,[fsystemid] [varbinary](max) NOT NULL,[fproductname] [nvarchar](100) NOT NULL,[fversion] [nvarchar](100) NOT NULL,[fusers] [varbinary](max) NOT NULL,[fmodules] [varbinary](max) NOT NULL,[fcautiondt] [varbinary](max) NOT NULL,[fsubscriptiondt] [varbinary](max) NOT NULL) ON [PRIMARY]";
                    ilcen.TableCreation(licensetable);
                    //License table creation completed


                    MessageBox.Show("Restored Sucessfully", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    
                }

                else
                {
                    MessageBox.Show("Restored Failed", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lbl_process.Text = "";
                    return;
                }


            }

            else
            {
                MessageBox.Show("Restored Failed", "Manishee - Restore Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lbl_process.Text = "";
                return;
            }

            
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            open.Filter = "Files(*.bak;)|*.bak;";
            if (open.ShowDialog() == DialogResult.OK)
            {
                string folder = open.FileName;  //selected folder path

                txt_path.Text = folder;

                try
                {
                    
                    txt_company.Text = System.IO.Path.GetFileNameWithoutExtension(open.FileName);
                }

                catch (Exception ex)
                {

                }
                

            }  
        }




    }


}
