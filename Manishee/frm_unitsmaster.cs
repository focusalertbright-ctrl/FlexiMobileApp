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
    public partial class frm_unitsmaster : Form
    {
        IUser iuser = new UserClass();
        public String user = "";
        int status = 0;
        int masid = 0;
        int seqid = 0;
        Double decimalpoints = 0;
        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //
       
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        public int unitid = 0;//Unit load from other master
        int lflag = 0;//Unit load from other master

        public frm_unitsmaster(int flg)
        {
            InitializeComponent();

            lflag = flg;
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Units Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }


            }

            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal


            return base.ProcessDialogKey(keyData);
        }

        private void frm_unitsmaster_Load(object sender, EventArgs e)
        {
            //
            try
            {
                if (frm_main.instance.usrid == "1")
                {
                    saveflag = 1;
                    editflag = 1;
                    deleteflag = 1;
                }
                else
                {


                    string bn = "";

                    bn = frm_main.instance.lbl_rights.Text;
                    string[] separators = { ";" };
                    String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int a = strlist.Count();

                    for (int i = 0; i < a; i++)
                    {


                        if (strlist[i] == "Unit Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Unit Master,edit")
                        {
                            editflag = 1;


                        }
                        else if (strlist[i] == "Unit Master,delete")
                        {
                            deleteflag = 1;


                        }


                    }

                }

            }
            catch
            {

            }
            //

            if (lflag == 0)
            {
                try
                {
                    gridviewload();
                }
                catch { }
            }
            else
            {
                int untid = 0;

                try
                {
                    untid = unitid;

                }
                catch
                {
                    untid = 0;
                }

                if (untid > 0)
                {
                    txt_mid.Text = untid.ToString();
                    try
                    {
                        bool getdata = iuser.GetUnitsMasterFields(Int32.Parse(txt_mid.Text), txt_mid, txt_name, txt_code, txt_decimal_points, chk_active);
                    }
                    catch { }
                }

                dgv_units.Hide();
                
            }
        }


        private void gridviewload()
        {
            try
            {
                iuser.LoadUnitsMaster(dgv_units);
            }
            catch { }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                seqid = 0;

                decimalpoints = 0;
                try
                {
                    decimalpoints = Double.Parse(txt_decimal_points.Text);
                }
                catch
                {
                    decimalpoints = 0;
                }

                user = frm_main.instance.usrid;

                status = 0;
                if (chk_active.Checked == true)
                {
                    status = 1;
                }
                else
                {
                    status = 0;
                }

                masid = 0;
                try
                {

                    masid = int.Parse(txt_mid.Text);
                }

                catch
                {
                    masid = 0;

                }

                //
                if (masid == 0)
                {
                    if (saveflag == 0)
                    {
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //

                //form validation
                if (txt_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }
                String chkdup = iuser.CheckDuplicate(txt_name.Text.Trim(), masid, "UnitsMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Units Master");
                    return;
                }

                if (txt_code.Text.Trim() != "")
                {

                    String chkdupcode = iuser.CheckDuplicateCode(txt_code.Text.Trim(), masid, "UnitsmasterExistsCode");

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Units Master");
                        return;
                    }
                }

            }
            catch { }

            if (masid == 0)
            {
                try
                {
                    int savechk = iuser.InsertUnitsMaster(seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), decimalpoints, int.Parse(user), status);
                    if (savechk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                        //gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }

            else if (masid > 0)
            {
                try
                {
                    seqid = masid;
                    bool updateflg = false;
                    updateflg = iuser.UpdateUnitsMaster(masid, seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), decimalpoints, int.Parse(user), status);
                    if (updateflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                        //gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch { }
            }


            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_units_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {

                index = dgv_units.CurrentRow.Index;
            }
            catch { }

            String mid = "";

            try
            {

                mid = dgv_units.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                bool getdata = iuser.GetUnitsMasterFields(Int32.Parse(mid), txt_mid, txt_name, txt_code, txt_decimal_points, chk_active);
            }
            catch { }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";

            mid = txt_mid.Text;
            name = txt_name.Text.Trim();

            if (mid != "")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Units Master " + name + "?", "Manishee - Units Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = iuser.DeleteUnitsMaster(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            try
            {
                ClearTextbox();
                loaddefault();
                gridviewload();
            }
            catch { }
        }

        private void loaddefault()
        {
            txt_name.Focus();
            chk_active.Checked = true;
        }

        private void ClearTextbox()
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




        }

        private void frm_unitsmaster_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {

                this.dgv_units.Columns["Id"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_units.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_units.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_units, "Name", txt_name_search.Text, "flview_unitsmaster");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_units, "Code", txt_code_search.Text, "flview_unitsmaster");
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_units.Focus();

                int ind = dgv_units.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_units.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_units.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_units.Focus();

                int ind = dgv_units.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_units.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_units.Rows[0].Selected = true;
                }

            }
        }

        private void txt_name_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_code_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }
        

    }
}
