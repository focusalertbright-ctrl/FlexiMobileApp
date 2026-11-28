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
    public partial class frm_city : Form
    {
        IUser iuser = new UserClass();
        ICommonFunctions icomon = new CommonFunctionClass();
        public String user = "";
        int status = 0;
        int masid = 0;
        int seqid = 0;
        int grpid = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        public int cityid = 0;//city load from other master
        int lflag = 0;//city load from other master
        public frm_city(int flg)
        {
            InitializeComponent();

            lflag = flg;
        }




        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - City", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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


        private void frm_city_Load(object sender, EventArgs e)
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


                        if (strlist[i] == "City Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "City Master,edit")
                        {
                            editflag = 1;

                        }
                        else if (strlist[i] == "City Master,delete")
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
                //iuser.LoadState(cmb_state);//ori 31102023
                //iuser.LoadCountry(cmb_country);//ori 31102023

                icomon.LoadState(cmb_state);
                icomon.LoadCountry(cmb_country);
            }
            catch { }

            if (lflag == 0)
            {
                try
                {
                    gridviewload();
                }
                catch
                {

                }
            }
            else
            {
                int ctyid = 0;

                try
                {
                    ctyid = cityid;

                }
                catch
                {
                    ctyid = 0;
                }

                if (ctyid > 0)
                {
                    txt_mid.Text = ctyid.ToString();
                    try
                    {
                        bool loadcity = iuser.GetCityFields(Int32.Parse(txt_mid.Text), txt_mid, txt_city_name, txt_city_code, cmb_state, cmb_country, chk_active);
                    }
                    catch { }
                }

                dgv_city.Hide();
            }

        }

       

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                grpid = 0;
                seqid=0;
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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //


                //form validation
                if (txt_city_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter City Name", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_city_name.Focus();
                    return;
                }
                String chkdup = iuser.CheckDuplicate(txt_city_name.Text.Trim(), masid, "CityMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - City");

                    return;
                }

                if (txt_city_code.Text.Trim() != "")
                {

                    String chkdupcode = iuser.CheckDuplicateCode(txt_city_code.Text.Trim(), masid, "CitymasterExistsCode");

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - City");

                        return;
                    }

                }


                if (cmb_state.SelectedIndex < 1)
                {
                    MessageBox.Show("Select State", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_state.Focus();
                    return;
                }
                if (cmb_country.SelectedIndex < 1)
                {
                    MessageBox.Show("Select Country", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_country.Focus();
                    return;
                }

            }
            catch { }
            if (masid == 0)
            {
                try
                {
                    int savechk = iuser.InsertCityMaster(seqid, txt_city_name.Text.Trim(), txt_city_code.Text.Trim(), grpid, cmb_state.SelectedValue.ToString(), cmb_country.SelectedValue.ToString(), int.Parse(user), status);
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
                        MessageBox.Show("Save Failed", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch
                {

                }
            }
            else if (masid > 0)
            {
                try
                {
                    bool updateflg = false;
                    updateflg = iuser.UpdateCityMaster(masid, seqid, txt_city_name.Text.Trim(), txt_city_code.Text.Trim(), grpid, int.Parse(cmb_state.SelectedValue.ToString()), int.Parse(cmb_country.SelectedValue.ToString()),int.Parse(user), status);
                    if (updateflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                       // gridviewload();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                iuser.LoadCityGridView(dgv_city);
            }
            catch { }

        }

        private void dgv_city_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {

                index = dgv_city.CurrentRow.Index;
            }
            catch { }

            String mid = "";

            try
            {

                mid = dgv_city.Rows[index].Cells["Id"].Value.ToString();

                txt_mid.Text = mid;

            }
            catch { }
            try
            {
                bool loadcity = iuser.GetCityFields(Int32.Parse(mid),txt_mid,txt_city_name,txt_city_code,cmb_state,cmb_country,chk_active);
            }
            catch { }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

            String mid = "";
            String name = "";

            mid = txt_mid.Text;
            name = txt_city_name.Text.Trim();

            if (mid != "")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //

                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected City " + name + "?", "Manishee - City", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = iuser.DeleteCity(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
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
            txt_city_name.Focus();
            chk_active.Checked = true;
            cmb_country.SelectedValue = "1";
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
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }

        private void frm_city_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_city_name.Focus();
            }
            catch { }
            try
            {

                this.dgv_city.Columns["Id"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_city.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_city.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void txt_cityname_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
               iuser.GetMasterList(dgv_city, "Name",txt_cityname_search.Text, "flview_citymastersearch");
               
            }
            catch { }
        }

        private void txt_citycode_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                iuser.GetMasterList(dgv_city, "Code",txt_citycode_search.Text, "flview_citymastersearch");
            }
            catch { }
        }

        private void txt_cityname_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_city.Focus();

                int ind = dgv_city.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_city.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_city.Rows[0].Selected = true;
                }

            }
        }

        private void txt_citycode_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_city.Focus();

                int ind = dgv_city.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_city.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_city.Rows[0].Selected = true;
                }

            }
        }

        private void txt_cityname_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_citycode_search_KeyPress(object sender, KeyPressEventArgs e)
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
