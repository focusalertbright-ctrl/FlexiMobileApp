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
    public partial class frm_taxmaster : Form
    {

        public int taxeid = 0;
        int lflag = 0;
        IUser iuser = new UserClass();
        public String user = "";

        int status = 0;
        int masid = 0;
        int grpid = 0;
        int seqid = 0;
        Double cgst = 0;
        Double sgst = 0;
        Double igst = 0;
        Double cess = 0;
       
        Double tax1 = 0;
        Double tax2 = 0;
        Double tax3 = 0;
        Double tax4 = 0;
        Double tax5 = 0;
        Double tax6 = 0;
        Double tax7 = 0;
        Double tax8 = 0;
        Double tax9 = 0;
        Double tax10 = 0;


       
        
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        int taxvoucher = 0;
        
       

        

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_taxmaster(int flg)
        {
            InitializeComponent();
            lflag = flg; 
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
            


            return base.ProcessDialogKey(keyData);
        }





        private void frm_taxmaster_Load(object sender, EventArgs e)
        {

            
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

                        if (strlist[i] == "Tax Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Tax Master,edit")
                        {
                            editflag = 1;
                        }
                        else if (strlist[i] == "Tax Master,delete")
                        {
                            deleteflag = 1;
                        }


                    }

                }


            }
            catch
            {

            }
            

            if (lflag == 1)
            {
                int taxid = 0;

                try
                {
                    taxid = taxeid;

                }
                catch
                {
                    taxid = 0;
                }


                if (taxid > 0)
                {
                    txt_mid.Text = taxid.ToString();
                    iuser.GetTaxMasterFields(taxid, txt_mid, txt_name, txt_code, txt_Print_Discription, txt_tamilname, cmb_tax_type, txt_cgst, txt_sgst, txt_igst, txt_cess, txt_tax1, txt_tax2, txt_tax3, txt_tax4, txt_tax5, txt_tax6, txt_tax7, txt_tax8, txt_tax9, txt_tax10, cmb_tax_voucher, chk_active);
                }
                else if (taxid == 0)
                {
                    try
                    {
                        loadcmbtaxtype();
                    }
                    catch { }
                }

                dgv_taxmaster.Hide();
                grp_srch.Hide();

            }

            if (lflag == 0)
            {
                txt_mid.Text = "";
                try
                {
                    gridviewload();
                }
                catch { }
                try
                {
                    loadcmbtaxtype();
                }
                catch { }
            }
           
        }
        private void gridviewload()
        {
            try
            {
                iuser.LoadTaxMaster(dgv_taxmaster);
            }
            catch { }
        }

        private void loadcmbtaxtype()
        {
            try
            {
                cmb_tax_type.SelectedIndex = 0;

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


                
                if (masid == 0)
                {
                    if (saveflag == 0)
                    {
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                

                cgst = 0;
                try
                {
                    cgst = Math.Abs(Double.Parse(txt_cgst.Text));
                    
                }
                catch 
                {
                    cgst = 0;
                }
                
                sgst = 0;
                try
                {
                    sgst = Math.Abs(Double.Parse(txt_sgst.Text));
                }
                catch
                {
                    sgst = 0;
                }

                igst = 0;
                try
                {
                    igst = Math.Abs(Double.Parse(txt_igst.Text));
                }
                catch
                {
                    igst = 0;
                }

                
                String taxtype = "";
                try
                {
                    taxtype = cmb_tax_type.SelectedItem.ToString();
                }
                catch
                {
                    taxtype = "";
                }
                if ((taxtype == "Taxable") || (taxtype == "RCM"))
                {

                    if (cgst == 0)
                    {
                        MessageBox.Show("Please enter cgst", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_cgst.Focus();
                        return;
                    }

                    if (sgst == 0)
                    {
                        MessageBox.Show("Please enter sgst", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_sgst.Focus();
                        return;
                    }

                    if (igst == 0)
                    {
                        MessageBox.Show("Please enter igst", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_igst.Focus();
                        return;
                    }

                    
                }
                

                

                cess = 0;
                try
                {
                    cess = Math.Abs(Double.Parse(txt_cess.Text));
                }
                catch
                {
                    cess = 0;
                }




                tax1 = 0;
                try
                {
                    tax1 = Math.Abs(Double.Parse(txt_tax1.Text));
                }
                catch
                {
                    tax1 = 0;
                }

                tax2 = 0;
                try
                {
                    tax2 = Math.Abs(Double.Parse(txt_tax2.Text));
                }
                catch
                {
                    tax2 = 0;
                }


                tax3 = 0;
                try
                {
                    tax3 = Math.Abs(Double.Parse(txt_tax3.Text));
                }
                catch
                {
                    tax3 = 0;
                }


                tax4 = 0;
                try
                {
                    tax4 = Math.Abs(Double.Parse(txt_tax4.Text));
                }
                catch
                {
                    tax4 = 0;
                }


                tax5 = 0;
                try
                {
                    tax5 = Math.Abs(Double.Parse(txt_tax5.Text));
                }
                catch
                {
                    tax5 = 0;
                }


                tax6 = 0;
                try
                {
                    tax6 = Math.Abs(Double.Parse(txt_tax6.Text));
                }
                catch
                {
                    tax6 = 0;
                }


                tax7 = 0;
                try
                {
                    tax7 = Math.Abs(Double.Parse(txt_tax7.Text));
                }
                catch
                {
                    tax7 = 0;
                }


                tax8 = 0;
                try
                {
                    tax8 = Math.Abs(Double.Parse(txt_tax8.Text));
                }
                catch
                {
                    tax8 = 0;
                }


                tax9 = 0;
                try
                {
                    tax9 = Math.Abs(Double.Parse(txt_tax9.Text));
                }
                catch
                {
                    tax9 = 0;
                }


                tax10 = 0;
                try
                {
                    tax10 = Math.Abs(Double.Parse(txt_tax10.Text));
                }
                catch
                {
                    tax10 = 0;
                }

                taxvoucher = 0;
                try
                {
                    taxvoucher = int.Parse(cmb_tax_voucher.SelectedIndex.ToString());
                }
                catch
                {
                    taxvoucher = 0;
                }


                
                if (txt_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }
                String chkdup = iuser.CheckDuplicate(txt_name.Text.Trim(), masid, "TaxMasterExists");
                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Tax Master");

                    return;
                }

                if (txt_code.Text.Trim() != "")
                {

                    String chkdupcode = iuser.CheckDuplicateCode(txt_code.Text.Trim(), masid, "TaxmasterExistsCode");

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Tax Master");

                        return;
                    }

                }

                if (txt_Print_Discription.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Print Description", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_Print_Discription.Focus();
                    return;
                }
                if (cmb_tax_type.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Tax Type", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_tax_type.Focus();
                    return;
                }
                
                
                
               
              

            }
            catch { }
            if (masid == 0)
            {
                try
                {
                    
                    int savchk = iuser.InsertTaxMaster(seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_Print_Discription.Text.Trim(), txt_tamilname.Text.Trim(), int.Parse(cmb_tax_type.SelectedIndex.ToString()), cgst, sgst, igst, cess, tax1, tax2, tax3, tax4, tax5, tax6, tax7, tax8, tax9, tax10, taxvoucher, int.Parse(user), status);
                    if (savchk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                       
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    bool updflg = false;
                    updflg = iuser.UpdateTaxMaster(masid, seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_Print_Discription.Text.Trim(), txt_tamilname.Text.Trim(), int.Parse(cmb_tax_type.SelectedIndex.ToString()), cgst, sgst, igst, cess, tax1, tax2, tax3, tax4, tax5, tax6, tax7, tax8, tax9, tax10, taxvoucher, int.Parse(user), status);
                    if (updflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                       
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch { }
            }


        }

        private void dgv_taxmaster_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_taxmaster.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_taxmaster.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                
                bool gettaxmaster = iuser.GetTaxMasterFields(Int32.Parse(mid), txt_mid, txt_name, txt_code, txt_Print_Discription, txt_tamilname, cmb_tax_type, txt_cgst, txt_sgst, txt_igst, txt_cess, txt_tax1, txt_tax2, txt_tax3, txt_tax4, txt_tax5, txt_tax6, txt_tax7, txt_tax8, txt_tax9, txt_tax10, cmb_tax_voucher, chk_active);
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
                ClearCombobox();
                loadcmbtaxtype();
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
            name = txt_name.Text.Trim();
            if (mid != "")
            {
                
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Tax Master " + name + "?", "Manishee - Tax Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                       
                        bool delchk = false;
                        delchk = iuser.DeleteTaxMaster(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                iuser.GetMasterList(dgv_taxmaster, "Name", txt_name_search.Text, "flview_taxmaster");

            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_taxmaster, "Code", txt_code_search.Text, "flview_taxmaster");

            }
            catch { }
        }

        private void frm_taxmaster_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {
                this.dgv_taxmaster.Columns["Id"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_taxmaster.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_taxmaster.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_taxmaster.Focus();

                int ind = dgv_taxmaster.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_taxmaster.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_taxmaster.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_taxmaster.Focus();

                int ind = dgv_taxmaster.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_taxmaster.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_taxmaster.Rows[0].Selected = true;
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

        private void txt_name_Leave(object sender, EventArgs e)
        {
            try
            {
                txt_Print_Discription.Text = txt_name.Text.Trim();
            }
            catch
            {

            }
            
        }

        private void cmb_tax_type_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

    }
}
