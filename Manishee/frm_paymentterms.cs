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
    public partial class frm_paymentterms : Form
    {

        public static frm_paymentterms instance;

        IUser iuser = new UserClass();
        public String user = "";
        int status = 0;
      
        int masid = 0;
        int seqid = 0;
        int grpid = 0;
        Double discount = 0;
        int termtype = 0;
        int lflag = 0;
        public int paymentid = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_paymentterms(int flg)
        {
            InitializeComponent();
            lflag = flg; 
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Payment Terms", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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




        private void frm_paymentterms_Load(object sender, EventArgs e)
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


                        if (strlist[i] == "Payment Terms,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Payment Terms,edit")
                        {
                            editflag = 1;
                        }
                        else if (strlist[i] == "Payment Terms,delete")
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

            if (lflag == 1)
            {
                int paymentidterm = 0;

                try
                {
                    paymentidterm = paymentid;

                }
                catch
                {
                    paymentidterm = 0;
                }



                if (paymentidterm > 0)
                {
                    txt_mid.Text = paymentidterm.ToString();
                    iuser.GetPaymentTermsFields(paymentidterm, txt_mid, txt_name, txt_code, txt_credit_days, chk_active);
                }

                
                grp_srch.Hide();

                dgv_payment_terms.Hide();
            }

            if (lflag == 0)
            {
                try
                {
                    txt_mid.Text = "";
                    gridviewload();
                }
                catch { }
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try 
            {
                user = frm_main.instance.usrid;
                grpid = 0;
                discount = 0;
                termtype = 0;
                seqid = 0;
                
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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //


                //form validation
                if (txt_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }

                String chkdup = iuser.CheckDuplicate(txt_name.Text.Trim(), masid, "PaymentTermsMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Payment Terms");

                    return;
                }

                if (txt_code.Text.Trim() != "")
                {

                    String chkdupcode = iuser.CheckDuplicateCode(txt_code.Text.Trim(), masid, "PaymentTermsmasterExistsCode");

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Payment Terms");

                        return;
                    }

                }



                if (txt_credit_days.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Credit Days", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_credit_days.Focus();
                    return;
                }

            }
            catch { }
            if (masid == 0)
            {
                try
                {
                    int savechk = iuser.InsertPaymentTermsMaster(seqid,txt_name.Text.Trim(),txt_code.Text.Trim(),grpid,int.Parse(txt_credit_days.Text),discount,termtype,int.Parse(user),status);
                    if (savechk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                       // gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }

            else if (masid > 0)
            {
                try
                {
                    bool updateflg = false;
                    updateflg = iuser.UpdatePaymentTermsMaster(masid, seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid,int.Parse(txt_credit_days.Text), int.Parse(user), status);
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
                        MessageBox.Show("Update Failed", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch
                {

                }
            }

        }



        private void gridviewload()
        {
            try
            {
                iuser.LoadPaymentTermsGridView(dgv_payment_terms);
            }
            catch { }
        }

        private void dgv_payment_terms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {

                index = dgv_payment_terms.CurrentRow.Index;
            }
            catch { }

            String mid = "";

            try
            {

                mid = dgv_payment_terms.Rows[index].Cells["Id"].Value.ToString();

                txt_mid.Text = mid;

            }
            catch { }
            try
            {
                bool loadpaymentterms = iuser.GetPaymentTermsFields(Int32.Parse(mid), txt_mid, txt_name, txt_code, txt_credit_days, chk_active);
            }
            catch { }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Payment Terms "+ name +"?", "Manishee - Payment Terms", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = iuser.DeletePaymentTerms(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void frm_paymentterms_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {

                this.dgv_payment_terms.Columns["Id"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_payment_terms.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_payment_terms.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
             try
            {
                iuser.GetMasterList(dgv_payment_terms, "Name", txt_name_search.Text, "flview_paymentterms");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
             try
            {
                iuser.GetMasterList(dgv_payment_terms, "Code",txt_code_search.Text, "flview_paymentterms");
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_payment_terms.Focus();

                int ind = dgv_payment_terms.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_payment_terms.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_payment_terms.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_payment_terms.Focus();

                int ind = dgv_payment_terms.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_payment_terms.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_payment_terms.Rows[0].Selected = true;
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

        private void txt_credit_days_TextChanged(object sender, EventArgs e)
        {
            iuser.FormatInteger(txt_credit_days);
        }

        


    }
}
