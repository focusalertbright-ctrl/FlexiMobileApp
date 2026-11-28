using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_logindetails : Form
    {
        ILogindetails ilogin = new LogindetailsClass();

        GetRegistryValues getreg = new GetRegistryValues();

        ICommonFunctions icomon = new CommonFunctionClass();

        public frm_logindetails()
        {
            InitializeComponent();
        }

        private void frm_logindetails_Load(object sender, EventArgs e)
        {
            gridviewload();
        }

        private void gridviewload()
        {
            try
            {
                ilogin.LoadLoginDetails(dgv_logindetails);
            }
            catch { }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Login Details", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            icomon.DeleteLoginDetails("delete from fl_logindetails");

            List<Form> forms = new List<Form>();
            List<Form> forms1 = new List<Form>();
            foreach (Form f in Application.OpenForms)
            {
                if ((f.Name != "frm_login") && (f.Name != "frm_main") && (f.Name != "frm_logindetails"))
                {
                    forms.Add(f);
                }
                else
                {
                    if (f.Name == "frm_main")
                    {
                        forms1.Add(f);
                    }
                    
                }
            }
                
            foreach (Form f in forms)
            {
                //if (f.Name == "frm_main")
                //{
                //    frm_main.instance.lbl_logindetails.Text = "1";

                //    f.Hide();
                //}
                //else
                //{
                //    f.Close();
                //}

                f.Close();
            }
            this.Hide();
            foreach (Form f in forms1)
            {
                f.Hide();
            }

            frm_login mainForm = new frm_login();
           
            mainForm.ShowDialog();

            this.Close();
            

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_logindetails_Shown(object sender, EventArgs e)
        {
            try
            {
                this.dgv_logindetails.Columns["userid"].Visible = false;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["roleid"].Visible = false;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["userid"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["roleid"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["username"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["Rolename"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["systemname"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["fstatus"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["logintime"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["loginmode"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch { }


            try
            {
                this.dgv_logindetails.Columns["username"].HeaderText = "User Name";
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["Rolename"].HeaderText = "Role Name";
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["systemname"].HeaderText = "System Name";
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["fstatus"].HeaderText = "Status";
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["logintime"].HeaderText = "Logintime";
            }
            catch { }

            try
            {
                this.dgv_logindetails.Columns["loginmode"].HeaderText = "Loginmode";
            }
            catch { }
        }
    }
}
