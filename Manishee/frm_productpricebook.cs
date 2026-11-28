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
    public partial class frm_productpricebook : Form
    {
        IUser iuser = new UserClass();
        public String user = "";
        int status = 0;
        int masid = 0;
        int grpid = 0;
        int seqid = 0;
        int isgrp = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //

        Double sellingrate1 = 0;
        Double sellingrate2 = 0;
        Double sellingrate3 = 0;
        Double sellingrate4 = 0;
        Double sellingrate5 = 0;

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");


        public frm_productpricebook()
        {
            InitializeComponent();
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Product Price Book", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

        private void gridviewload()
        {
            try
            {
                iuser.LoadProductPriceBook(dgv_productpricebook);
            }
            catch { }
        }
        private void frm_productpricebook_Load(object sender, EventArgs e)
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


                        if (strlist[i] == "Product Price Book,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Product Price Book,edit")
                        {
                            editflag = 1;


                        }


                        if (strlist[i] == "Product Price Book,delete")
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

            gridviewload();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                seqid = 0;
                grpid = 0;
                isgrp = 0;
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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //

                sellingrate1 = 0;
                try
                {
                    sellingrate1 = Double.Parse(txt_selling_rate1.Text);
                }
                catch
                {
                    sellingrate1 = 0;
                }

                sellingrate2 = 0;
                try
                {
                    sellingrate2 = Double.Parse(txt_selling_rate2.Text);
                }
                catch
                {
                    sellingrate2 = 0;
                }

                sellingrate3 = 0;
                try
                {
                    sellingrate3 = Double.Parse(txt_selling_rate3.Text);
                }
                catch
                {
                    sellingrate3 = 0;
                }

                sellingrate4 = 0;
                try
                {
                    sellingrate4 = Double.Parse(txt_selling_rate4.Text);
                }
                catch
                {
                    sellingrate4 = 0;
                }

                sellingrate5 = 0;
                try
                {
                    sellingrate5 = Double.Parse(txt_selling_rate5.Text);
                }
                catch
                {
                    sellingrate5 = 0;
                }


                //form validation

                if (txt_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }
                String chkdup = iuser.CheckDuplicate(txt_name.Text.Trim(), masid, "ProductPriceBookExists");
                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Product Price Book");

                    return;
                }
                if (txt_code.Text.Trim() != "")
                {

                    String chkdupcode = iuser.CheckDuplicateCode(txt_code.Text.Trim(), masid, "ProductPriceBookExistsCode");

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Product Price Book");

                        return;
                    }

                }
                if (txt_Print_Discription.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Print Description", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_Print_Discription.Focus();
                    return;
                }
                //form validation completed
            }
            catch { }
            if (masid == 0)
            {
                try
                {
                    int savchk = iuser.InsertProductPriceBookMaster(seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_Print_Discription.Text.Trim(), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
                    if (savchk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }

            else if (masid > 0)
            {
                try
                {
                    //update the data 
                    seqid = masid;
                    bool updflg = false;
                    updflg = iuser.UpdateProductPriceBookMaster(masid, seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_Print_Discription.Text.Trim(), sellingrate1, sellingrate2, sellingrate3, sellingrate4, sellingrate5, isgrp, int.Parse(user), status);
                    if (updflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch { }
            }
        }

        private void dgv_productpricebook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_productpricebook.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_productpricebook.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                //get data from table and load data in the form
                bool getproductpricebook = iuser.GetProductPriceBookMasterFields(Int32.Parse(mid), txt_mid, txt_name, txt_code, txt_Print_Discription, txt_selling_rate1, txt_selling_rate2, txt_selling_rate3, txt_selling_rate4, txt_selling_rate5, chk_active);
            }
            catch { }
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

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";
            mid = txt_mid.Text;
            name = txt_name.Text.Trim();
            if (mid == "1")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //

                MessageBox.Show("Is Default Price Book You Cannot Be Deleted", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (mid != "")
            {

                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                
                try
                {

                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Product Price Book " + name + "?", "Manishee - Product Price Book", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        //interface to delete the data in table
                        bool delchk = false;
                        delchk = iuser.DeleteProductPriceBookMaster(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                iuser.GetMasterList(dgv_productpricebook, "Name", txt_name_search.Text, "flview_productpricebook");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_productpricebook, "Code", txt_code_search.Text, "flview_productpricebook");
            }
            catch { }
        }

        private void frm_productpricebook_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {
                this.dgv_productpricebook.Columns["Id"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_productpricebook.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_productpricebook.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_productpricebook.Focus();

                int ind = dgv_productpricebook.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_productpricebook.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_productpricebook.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_productpricebook.Focus();

                int ind = dgv_productpricebook.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_productpricebook.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_productpricebook.Rows[0].Selected = true;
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
