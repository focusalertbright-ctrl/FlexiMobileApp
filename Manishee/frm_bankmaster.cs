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
    public partial class frm_bankmaster : Form
    {

        public int taxeid = 0;
        int lflag = 0;
        IBankMaster ibank = new BankMasterClass();
        IUser iuser = new UserClass();
        public String user = "";

        int status = 0;
        int masid = 0;
        int grpid = 0;
        int seqid = 0;
       


       
        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        int taxvoucher = 0;
        //
       

        

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_bankmaster()
        {
            InitializeComponent();
             
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Tax Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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





        private void frm_taxmaster_Load(object sender, EventArgs e)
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

                        if (strlist[i] == "Bank Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Bank Master,edit")
                        {
                            editflag = 1;
                        }
                        else if (strlist[i] == "Bank Master,delete")
                        {
                            deleteflag = 1;
                        }


                    }

                }

            }
            catch
            {

            }


            try
            {
                gridviewload();

            }
            catch
            {

            }
            //

            //if (lflag == 1)
            //{
            //    int taxid = 0;

            //    try
            //    {
            //        taxid = taxeid;

            //    }
            //    catch
            //    {
            //        taxid = 0;
            //    }


            //    if (taxid > 0)
            //    {
            //        txt_mid.Text = taxid.ToString();
            //        ibank.GetBankMasterFields(Int32.Parse(mid), txt_comp_name, txt_accno, txt_ifscc, txt_bnkname, txt_bnkbranch, txt_bnkaddress);
            //    }
            //    else if (taxid == 0)
            //    {
            //        try
            //        {
            //            loadcmbtaxtype();
            //        }
            //        catch { }
            //    }

            //    dgv_taxmaster.Hide();
            //    grp_srch.Hide();

            //}

            //if (lflag == 0)
            //{
            //    txt_mid.Text = "";
            //    try
            //    {
            //        gridviewload();
            //    }
            //    catch { }
            //    try
            //    {
            //        loadcmbtaxtype();
            //    }
            //    catch { }
            //}
           
        }
        private void gridviewload()
        {
            try
            {
                ibank.LoadBankMaster(dgv_bankmaster);
            }
            catch { }
        }

        

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                seqid = 0;
                grpid = 0;
                user = frm_main.instance.usrid;
                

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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //

                

                


                //form validation
                if (txt_comp_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_comp_name.Focus();
                    return;
                }
                String chkdup = iuser.CheckDuplicate(txt_comp_name.Text.Trim(), masid, "BankMasterExists");
                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Bank Master");

                    return;
                }

                //if (txt_accno.Text.Trim() != "")
                //{

                    //String chkdupcode = iuser.CheckDuplicateCode(txt_accno.Text.Trim(), masid, "TaxmasterExistsCode");

                    //if (chkdupcode == "Y")
                    //{
                    //    MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Tax Master");

                    //    return;
                    //}

                //}

                if (txt_ifscc.Text.Trim() == "")
                {
                    MessageBox.Show("Enter IFSC Code", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_ifscc.Focus();
                    return;
                }
                if (txt_bnkname.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Bank Name", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_bnkname.Focus();
                    return;
                }
                if (txt_bnkbranch.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Bank Branch", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_bnkbranch.Focus();
                    return;
                }
                
                
                //form validation completed
               
              

            }
            catch { }
            if (masid == 0)
            {
                try
                {
                    //insert the data in taxmaster table
                    int savchk = ibank.InsertBankMaster(txt_comp_name.Text.Trim(), txt_accno.Text.Trim(), txt_ifscc.Text.Trim(), txt_bnkname.Text.Trim(), txt_bnkbranch.Text.Trim(), txt_bnkaddress.Text.Trim(), int.Parse(user));
                    if (savchk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                       // gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }
            else if (masid > 0)
            {
                try
                {
                    //update the data in taxmaster table
                    seqid = masid;
                    bool updflg = false;
                    updflg = ibank.UpdateBankMaster(masid, txt_comp_name.Text.Trim(), txt_accno.Text.Trim(), txt_ifscc.Text.Trim(), txt_bnkname.Text.Trim(), txt_bnkbranch.Text.Trim(), txt_bnkaddress.Text.Trim(), int.Parse(user));
                    if (updflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                       // gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            try
            {
                ClearTextbox();
                ClearCombobox();
                loaddefault();
                gridviewload();
            }
            catch { }
        }

        private void loaddefault()
        {
            txt_comp_name.Focus();
            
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

        private void ClearCombobox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is ComboBox)
                        (control as ComboBox).SelectedIndex = -1;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";
            mid = txt_mid.Text;
            name = txt_comp_name.Text.Trim();
            if (mid != "")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Bank Master " + name + "?", "Manishee - Bank Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        //interface to delete the data in table
                        bool delchk = false;
                        delchk = ibank.DeleteBankMaster(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_bankmaster, "Name", txt_name_search.Text, "flview_bankmaster");

            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void frm_taxmaster_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_comp_name.Focus();
            }
            catch { }
            try
            {
                this.dgv_bankmaster.Columns["Id"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_bankmaster.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_bankmaster.Columns["AccNo"].HeaderText = "Account Number";
            }
            catch { }
            try
            {

                this.dgv_bankmaster.Columns["ifsccode"].HeaderText = "IFSC Code";
            }
            catch { }
            try
            {

                this.dgv_bankmaster.Columns["Bankname"].HeaderText = "Bank name";
            }
            catch { }
            try
            {

                this.dgv_bankmaster.Columns["BankBranch"].HeaderText = "Bank Branch";
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_bankmaster.Focus();

                int ind = dgv_bankmaster.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_bankmaster.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_bankmaster.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_bankmaster.Focus();

                int ind = dgv_bankmaster.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_bankmaster.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_bankmaster.Rows[0].Selected = true;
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

        private void dgv_bankmaster_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_bankmaster.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_bankmaster.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                //get data from table and load data in the form
                bool gettaxmaster = ibank.GetBankMasterFields(Int32.Parse(mid), txt_comp_name, txt_accno, txt_ifscc, txt_bnkname, txt_bnkbranch, txt_bnkaddress);
            }
            catch { }
            
        }

    }
}
