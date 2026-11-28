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
    public partial class frm_area : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Iarea Aream = new AreaClass();
        IUser iuser = new UserClass();
        String master_mastersettings = "fl_customermastersettings";
        //int currid = 0;
        //Byte[] photo;
        //int accdecimal = 0;
        //double convrate = 0;
       
        public String user = "";
        String addtypechk = "";
        //int status = 0;
        int status = 0;
        int masid = 0;
        int grpid = 0;
        int seqid = 0;
        //Double decimalpoints = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //
       
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_area()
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


                        if (strlist[i] == "Area Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Area Master,edit")
                        {
                            editflag = 1;
                        }

                        if (strlist[i] == "Area Master,delete")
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
                gridviewload();
            }
            catch { }
        }


        private void gridviewload()
        {
            try
            {
               Aream.Loadarea(dgv_area);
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

                //
                if (masid == 0)
                {
                    if (saveflag == 0)
                    {
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Area Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Area Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //
           
            }
            catch { }

            ///form validation
            
            if (txt_name.Text.Trim() == "")
            {
                MessageBox.Show("Enter Name", "Manishee - Area Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Focus();
                return;
            }

            String chkdup = Aream.CheckDuplicate(txt_name.Text.Trim(), masid, "areaname");

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee -Area Master");
                return;
            }

            if (txt_code.Text.Trim() != "")
            {
                String chkdupcode = Aream.CheckDuplicateCode(txt_code.Text.Trim(), masid, "areaCode");

                if (chkdupcode == "Y")
                {
                    MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Area Master");
                   return;
                }

            }

            if (txt_pin.Text.Trim() == "")
            {
                MessageBox.Show("Enter Pin", "Manishee - Area", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_pin.Focus();
                return;
            }
            if (masid == 0)
            {
                try
                {
                    int savechk = Aream.insertarea(seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), txt_printname.Text.Trim(), txt_address.Text.Trim(), grpid, txt_pin.Text.Trim(), int.Parse(user), status);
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
                        MessageBox.Show("Save Failed", "Manishee - areamaster", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                      updateflg = Aream.Updatearea(masid,seqid, txt_name.Text.Trim(), txt_code.Text.Trim(), txt_printname.Text.Trim(), txt_address.Text.Trim(), grpid, txt_pin.Text.Trim(), int.Parse(user), status ); 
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
                        MessageBox.Show("Update Failed", "Manishee - Area Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch { }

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
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Area Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Area Master " + name + "?", "Manishee - Currency Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = Aream.Deletearea(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Area master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - area master", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                index = dgv_area.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_area.Rows[index].Cells["Id"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
                try
                {
                      bool getarea = Aream.Getarea(Int32.Parse(mid),txt_mid , txt_name, txt_code, txt_printname, txt_address, txt_pin, chk_active);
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
                loaddefault();
                gridviewload();
            }
            catch { }
        }

        private void loaddefault()
        {
            //txt_name.Focus();
          // chk_active.Checked = true;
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

                this.dgv_area.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_area.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }

            try
            {

                this.dgv_area.Columns["Printname"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_area.Columns["Address"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_area.Columns["Pin"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_area.Columns["Id"].Visible = false;
            }
            catch { }



           
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
               // Aream.Getarea(dgv_area, "Name", txt_name_search.Text, "flview_area");
                iuser.GetMasterList(dgv_area, "Name", txt_name_search.Text, "flview_area");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
               // Aream.Getarea(dgv_area, "Code", txt_code_search.Text, "flview_area");
                iuser.GetMasterList(dgv_area, "Code", txt_code_search.Text, "flview_area");
            }
            catch { }
        }
        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_area.Focus();

                int ind = dgv_area.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_area.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_area.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_area.Focus();

                int ind = dgv_area.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_area.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_area.Rows[0].Selected = true;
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

   
        }
        

    }

