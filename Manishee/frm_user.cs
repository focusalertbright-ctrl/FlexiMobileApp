using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Linq;


namespace Manishee
{
    public partial class frm_user : Form
    {
       
        ICommonFunctions icomon = new CommonFunctionClass();
        IUser iuser = new UserClass();
        int blockuser = 0;
        int masid = 0;
        Byte[] photo;
        Byte[] signature;

        int costcenter = 0;
        int warehouse = 0;
        int roleid = 0;

        //
        String chkname = "";
        //

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_user()
        {
            InitializeComponent();
        }

        private void tab_main_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                blockuser = 0;
                if (chk_active.Checked == true)
                {
                    blockuser = 1;
                }

                else
                {

                    blockuser = 0;
                }

                //dash Board
                int dashboardview = 0;

                if (chk_dashboard.Checked == true)
                {
                    dashboardview = 1;
                }
                else
                {
                    dashboardview = 0;
                }
                //dash Board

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
                if (masid == 1)
                {
                    return;
                }
                //

                //
                else
                {

                    if (masid > 0)
                    {
                        if (txt_Name.Text.Trim() != "")
                        {
                            if (chkname != txt_Name.Text.Trim())
                            {
                                MessageBox.Show("Name Update is Not Allowed", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txt_Name.Focus();
                                return;
                            }
                        }

                    }


                }
                //


                //form validation
                if (txt_Name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_Name.Focus();
                    return;
                }

                String chkdup = icomon.CheckDuplicate(txt_Name.Text.Trim(), masid, "UserMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - User");

                    return;
                }
                /*if (cmb_empid.SelectedIndex < 1)
                {
                    MessageBox.Show("Select EmpId", "Manishee -User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_empid.Focus();
                    return;
                }*/
                if (txt_password.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Password", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_password.Focus();
                    return;
                }
                if (txt_confirm_password.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Confirm Password", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_confirm_password.Focus();
                    return;
                }
                if (txt_password.Text.Trim() != txt_confirm_password.Text.Trim())
                {
                    MessageBox.Show("Password and Confirm Password Not Match", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_confirm_password.Focus();
                    return;
                }
                if (txt_email.Text != "")
                {
                    bool vemail = icomon.ValidateEmail(txt_email.Text.Trim(), txt_email);

                    if (vemail == false)
                    {
                        MessageBox.Show("Invalid Email", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_email.Focus();
                        return;
                    }
                }

                if (((txt_countrycode.Text.Trim() == "") && (txt_Mobile.Text.Trim() != "")) || ((txt_countrycode.Text.Trim() != "") && (txt_Mobile.Text.Trim() == "")))
                {
                    MessageBox.Show("Please Enter CountryCode And Mobile Number", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_countrycode.Focus();
                    return;

                }

                if (txt_Mobile.Text.Trim() != "")
                {
                    String mobile = txt_Mobile.Text.Trim();
                    if (mobile.Length != 10)
                    {
                        MessageBox.Show("Invalid Mobile Number", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_Mobile.Focus();
                        return;
                    }
                }


                if (((txt_extn.Text.Trim() == "") && (txt_Phone.Text.Trim() != "")) || ((txt_extn.Text.Trim() != "") && (txt_Phone.Text.Trim() == "")))
                {
                    MessageBox.Show("Please Enter Extn and Phone Number ", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_extn.Focus();
                    return;

                }


                costcenter = 0;
                try
                {
                    costcenter = int.Parse(cmb_department_id.SelectedValue.ToString());
                }
                catch
                {
                    costcenter = 0;
                }


                warehouse = 0;
                try
                {
                    warehouse = int.Parse(cmb_warehouse.SelectedValue.ToString());
                }
                catch
                {
                    warehouse = 0;
                }


                roleid = 0;
                try
                {
                    roleid = int.Parse(cmb_role_id.SelectedValue.ToString());
                }
                catch
                {
                    roleid = 0;
                }

                /*if (cmb_department_id.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Department Id", "Manishee -User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_department_id.Focus();
                    return;
                }
                if (cmb_role_id.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Role Id", "Manishee -User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_department_id.Focus();
                    return;
                }*/
                photo = icomon.ConvertImageToBytes(pic_photo.Image);
                signature = icomon.ConvertImageToBytes(pic_signature.Image);

                //}
                //catch
                //{

                //}
                if (masid == 0)
                {
                    try
                    {
                        //using interface to save the data in table
                        int savchk = iuser.Insert(txt_Name.Text.Trim(), "0", txt_password.Text.Trim(), txt_confirm_password.Text.Trim(), txt_email.Text.Trim(), txt_email_password.Text.Trim(), txt_countrycode.Text.Trim(), txt_Mobile.Text.Trim(), txt_extn.Text.Trim(), txt_Phone.Text.Trim(), blockuser, costcenter.ToString(), photo, signature, roleid.ToString(), warehouse);
                        if (savchk > 0)
                        {
                            //Dashboard
                            iuser.InsertUserDashboard(savchk, dashboardview, 0);
                            //Dashboard

                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Save Failed", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                    catch { }


                }

                else if (masid > 0)
                {
                    try
                    {
                        //using interface to update the data in table
                        bool updflg = false;
                        updflg = iuser.Update(masid, txt_Name.Text.Trim(), "0", txt_password.Text.Trim(), txt_confirm_password.Text.Trim(), txt_email.Text.Trim(), txt_email_password.Text.Trim(), txt_countrycode.Text.Trim(), txt_Mobile.Text.Trim(), txt_extn.Text.Trim(), txt_Phone.Text.Trim(), blockuser, costcenter.ToString(), photo, signature, roleid.ToString(), warehouse);
                        if (updflg == true)
                        {
                            //Dashboard
                            iuser.InsertUserDashboard(masid, dashboardview, 0);
                            //Dashboard

                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            Clear();
                            // gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    catch { }

                }
            }
            catch
            {

            }
            
            
        }

        private void pic_photo_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            open.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                // display image in picture box  
                pic_photo.Image = new Bitmap(open.FileName);
                // image file path  

            }  
        }

        private void pic_signature_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            open.Filter = "Image Files(*.png; *.jpg; *.jpeg; *.gif; *.bmp)|*.png; *.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                // display image in picture box  
                pic_signature.Image = new Bitmap(open.FileName);
                // image file path  

            }  
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            
            Clear();

            try
            {

                icomon.LoadcostcenterSITS(cmb_department_id);
            }
            catch
            {

            }

            try
            {

                icomon.LoadWarehouseSITS(cmb_warehouse);
            }
            catch
            {

            }

            try
            {

                icomon.Loadrolname(cmb_role_id);
            }
            catch
            {

            }
        }

        private void Clear()
        {
            try
            {
                //
                chkname = "";
                //

                ClearTextbox();
                ClearCombobox();
                ClearPictureBox();
                ClearCheckbox();
                loaddefault();
                gridviewload();

                
            }
            catch { }
        }

        private void loaddefault()
        {
            txt_Name.Focus();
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
        private void ClearPictureBox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is PictureBox)
                    {
                        (control as PictureBox).Image = Manishee.Properties.Resources.pictures;
                        (control as PictureBox).Tag = 0;
                    }

                    else
                    {
                        func(control.Controls);
                    }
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
        private void ClearCheckbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is CheckBox)
                        (control as CheckBox).Checked = false;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }



        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - User", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

        private void frm_user_Load(object sender, EventArgs e)
        {
            try
            {

                icomon.LoadcostcenterSITS(cmb_department_id);
            }
            catch
            {

            }

            try
            {

                icomon.LoadWarehouseSITS(cmb_warehouse);
            }
            catch
            {

            }

            try
            {

                icomon.Loadrolname(cmb_role_id);
            }
            catch
            {

            }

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
               iuser.LoadUser(dgv_user);
            }
            catch { }
           
        }

        private void frm_user_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_Name.Focus();
            }
            catch { }
            try
            {

                this.dgv_user.Columns["Id"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_user.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void dgv_user_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int index = 0;

            try
            {

                index = dgv_user.CurrentRow.Index;
            }
            catch { }

            String mid = "";

            try
            {

                mid = dgv_user.Rows[index].Cells["Id"].Value.ToString();

                txt_mid.Text = mid;
               
            }
            catch { }
            try
            {
                //interface to load the data in form
                bool loaddata = iuser.GetUserFields(Int32.Parse(mid), txt_mid, txt_Name, cmb_empid, txt_password, txt_confirm_password, txt_email, txt_email_password, txt_countrycode, txt_Mobile, txt_extn, txt_Phone, chk_active, cmb_department_id, pic_photo, pic_signature, cmb_role_id, cmb_warehouse);
                //
                if (loaddata == true)
                {
                    chkname = txt_Name.Text;
                }

                //DashBoard
                if (loaddata == true)
                {
                  iuser.GetUserDashBoardDetails(Int32.Parse(mid), chk_dashboard);
                }
                //DashBoard


                bool getphoto = iuser.GetUserPhoto(pic_photo,Int32.Parse(mid));
                bool getsignature = iuser.GetUserSignature(pic_signature,Int32.Parse(mid));

            }
            catch { }
           
            

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            
            String mid = "";
            String name = "";
            mid = txt_mid.Text;
            name = txt_Name.Text.Trim();
            if (mid != "")
            {
                try
                {

                    //
                    if (mid == "1")
                    {
                        return;
                    }
                    //

                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected User " + name + "?", "Manishee - User", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        //interface to delete the data in table
                        bool delchk = false;
                        delchk = iuser.Delete(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            //Dashboard
                            iuser.DeleteUserDashboard(Int32.Parse(mid));
                            //Dashboard

                            MessageBox.Show("Deleted Sucessfully", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                           // gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        private void btn_remove_photo_Click(object sender, EventArgs e)
        {
            pic_photo.Image = Manishee.Properties.Resources.pictures;
        }

        private void btn_remove_signature_Click(object sender, EventArgs e)
        {
            pic_signature.Image = Manishee.Properties.Resources.pictures;
        }

        private void txt_Mobile_TextChanged(object sender, EventArgs e)
        {
            //icomon.FormatInteger(txt_Mobile);
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_user, "Name", txt_name_search.Text, "flview_usermaster");
                
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_user.Focus();

                int ind = dgv_user.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_user.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_user.Rows[0].Selected = true;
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
    }
}
