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
    public partial class frm_salesman : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Isalesman salesm = new salesClass();
        IUser iuser = new UserClass();
        Iarea Aream = new AreaClass();
        IAccountMaster iaccmas = new AccountMasterClass();
       
        //String master_mastersettings = "fl_customermastersettings";
        //int currid = 0;
        //Byte[] photo;
        //int accdecimal = 0;
        //double convrate = 0;
       
        public String user = "";
        //String addtypechk = "";
        //int status = 0;
        //int status = 0;
        int masid = 0;
        int grpid = 0;
        int seqid = 0;
        int area = 0;
        int city = 0;
        int state = 0;
        int country = 0;
        //Double decimalpoints = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //
       
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_salesman()
        {
            InitializeComponent();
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

                        if (strlist[i] == "Sales Man Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Sales Man Master,edit")
                        {
                            editflag = 1;
                        }

                        if (strlist[i] == "Sales Man Master,delete")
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

            try
            {
                salesm.LoadArea(com_area);
                icomon.LoadCity(com_city);
                icomon.LoadState(com_state);
                icomon.LoadCountry(cmb_country);
               
                //salesm.LoadState(com_state);
                //salesm.LoadCountry(cmb_country);
            }
            catch { }
            try
            {
                gridviewload();
            }
            catch { }
        }


        private void gridviewload()
        {
            try
            {
                salesm.Loadarea(dgv_salesman);
            }
            catch { }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                seqid = 0;
                grpid = 0;
                //area = 0;
                //city = 0;
                //state = 0;
                //country = 0;
                //user = frm_main.instance.usrid;
                //status = 0;
                //if (chk_active.Checked == true)
                //{
                //    status = 1;
                //}
                //else
                //{
                //    status = 0;
                //}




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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //


              area  = 0;
                try
                {

                    area = int.Parse(com_area.SelectedValue .ToString());
                }

                catch
                {
                    area  = 0;

                }

                city  = 0;
                try
                {

                    city = int.Parse(com_city.SelectedValue .ToString());
                }

                catch
                {
                   city  = 0;

                }
                state = 0;
                try
                {

                    state = int.Parse(com_state.SelectedValue.ToString());
                }

                catch
                {
                    state  = 0;

                }
               country  = 0;
                try
                {

                    country = int.Parse(cmb_country.SelectedValue.ToString());
                }

                catch
                {
                   country  = 0;

                }

            }
            catch { }

            ///form validation

            if (txt_name.Text.Trim() == "")
            {
                MessageBox.Show("Enter Name", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Focus();
                return;
            }

            String chkdup = salesm.CheckDuplicate(txt_name.Text.Trim(), masid, "salesdupname");

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee -Sales Man");
                return;
            }


            if (txt_code.Text.Trim() != "")

            {

                String chkdupcode = salesm.CheckDuplicateCode(txt_code.Text.Trim(), masid, "salesdupcode");

                if (chkdupcode == "Y")
                {
                    MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Sales Man");
                    return;
                }

                //if (com_area.SelectedIndex < 1)
                //{
                //    MessageBox.Show("Select Area", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    com_area.Focus();
                //    return;
                //}

                //if (com_city.SelectedIndex < 1)
                //{
                //    MessageBox.Show("Select City", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    com_city.Focus();
                //    return;
                //}

                //if (com_state.SelectedIndex < 1)
                //{
                //    MessageBox.Show("Select State", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    com_state.Focus();
                //    return;
                //}

                //if (cmb_country.SelectedIndex < 1)
                //{
                //    MessageBox.Show("Select Country", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    cmb_country.Focus();
                //    return;
                //}





                
                if (masid == 0)
                {
                    try
                    {
                        int savechk = salesm.insertsales(seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_printname.Text.Trim(), txt_countercode.Text.Trim(), txt_mobile.Text.Trim(), txt_extn.Text.Trim(), txt_alterphone.Text.Trim(), txt_mail.Text.Trim(), txt_address.Text.Trim(), area, txt_pincode.Text.Trim(), city, state, country);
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
                            MessageBox.Show("Save Failed", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        updateflg = salesm.updatesales(masid, seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), grpid, txt_printname.Text.Trim(), txt_countercode.Text.Trim(), txt_mobile.Text.Trim(), txt_extn.Text.Trim(), txt_alterphone.Text.Trim(), txt_mail.Text.Trim(), txt_address.Text.Trim(), area, txt_pincode.Text.Trim(), city, state, country);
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
                            MessageBox.Show("Update Failed", "Manishee - Sales Man", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    catch { }

                }
            }
        }


            
                

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";

            mid = txt_mid.Text;
            //name = txt_sqid.Text.Trim();

            if (mid != "")
            {

                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - sales man", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //

                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Salea Man " + name + "?", "Manishee - Sales Man", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = salesm.Deletearea(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - sales man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - sales man", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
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
                index = dgv_salesman.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_salesman.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
                try
                {
                    bool getsales = salesm.Getsales(Int32.Parse(mid), txt_mid, txt_name, txt_code, txt_printname, txt_countercode, txt_mobile, txt_extn, txt_alterphone, txt_mail, txt_address, com_area, txt_pincode, com_city, com_state, cmb_country);
                    //bool getphoto = icurr.GetcurrencyPhoto(pic_photo, Int32.Parse(mid));
                    


                }
                catch { }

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
               // ClearPictureBox();
                ClearCombobox();
                loaddefault();
                gridviewload();
            }
            catch { }
        }

        private void loaddefault()
        {
            
            //com_city_name.Focus();
            //chk_active.Checked = true;
          //cmb_country.SelectedValue = "1";
        }

            //txt_name.Focus();
          // chk_active.Checked = true;
        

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
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }
       


        //private void ClearPictureBox()
        //{
        //    Action<Control.ControlCollection> func = null;

        //    func = (controls) =>
        //    {
        //        foreach (Control control in controls)
        //            if (control is PictureBox)
        //            {
        //                (control as PictureBox).Image = Manishee.Properties.Resources.pictures;
        //                (control as PictureBox).Tag = 0;
        //            }

        //            else
        //            {
        //                func(control.Controls);
        //            }
        //    };

        //    func(Controls);




        //}

        private void frm_unitsmaster_Shown(object sender, EventArgs e)
        {

            //try
            //{
            //   // txt_name.Focus();
            //}
            //catch { }


            try
            {

                this.dgv_salesman.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }

            try
            {

                this.dgv_salesman.Columns["Printname"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["CounterCode"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Mobile"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Extn"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["AlterPhone"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Mail"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Address"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Area"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["PinCode"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_salesman.Columns["City"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["State"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_salesman.Columns["Country"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_salesman.Columns["Id"].Visible = false;
            }
            catch { }



           
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
               // Aream.Getarea(dgv_area, "Name", txt_name_search.Text, "flview_area");
                iuser.GetMasterList(dgv_salesman, "Name", txt_name_search.Text, "flview_salesman");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
               // Aream.Getarea(dgv_area, "Code", txt_code_search.Text, "flview_area");
                iuser.GetMasterList(dgv_salesman, "Code", txt_code_search.Text, "flview_salesman");
            }
            catch { }
        }
        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_salesman.Focus();

                int ind = dgv_salesman.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_salesman.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_salesman.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_salesman.Focus();

                int ind = dgv_salesman.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_salesman.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_salesman.Rows[0].Selected = true;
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

      

        private void btn_remove_Click(object sender, EventArgs e)
        {
          //  pic_photo.Image = Manishee.Properties.Resources.pictures;
        }

        private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
    
     }

        private void tab_main_Click(object sender, EventArgs e)
        {

        }

        private void grp_currency_Enter(object sender, EventArgs e)
        {

        }

        private void txt_currAccDecimal_TextChanged(object sender, EventArgs e)
        {
            //if(!.Char.ISDigit(e.KeyChar)&&!Char.IsControl (e.KeyChar)&&e.KeyChar!='.')
            //e.Handled=true; 
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txt_name_Leave(object sender, EventArgs e)
        {

            //if (addtypechk == "0")
            //{

            //    String nm = txt_name.Text.Trim().ToUpper();

            //    txt_name.Text = nm;

            //}

            //int desc = 0;

            //desc = icomon.Dontrefreshprintname(master_mastersettings);

            //if (desc == 0)
            //{
            //    txt_printname.Text = txt_name.Text.Trim();

            //}


            txt_printname.Text = txt_name.Text.Trim();
        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_address_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void lbl_printname_Click(object sender, EventArgs e)
        {

        }

        private void com_area_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (com_area.SelectedValue == null)
            //{
            //    MessageBox.Show("Select Area");

            //    return;
            //}


            //try
            //{

            //    String area = com_area.SelectedValue.ToString();

            //    int state = icomon.GetStateUsingCity(city);
            //    com_state.SelectedValue = state;
            //}
            //catch { }
        }

        private void com_city_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

   
        }
        

    }

