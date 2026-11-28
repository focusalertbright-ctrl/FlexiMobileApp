using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace Manishee
{
    public partial class frm_Mprintsetting : Form
    {
        Imprintsetting pntsetting = new fl_mprintsetting();
         frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
         Iemailtemplate dlist = new fl_emailtemplate();
        Ireportsetting report = new fl_reportsetting();
        ICommonFunctions icomon = new CommonFunctionClass();
        string overall="";
        int flg = 1;
        public frm_Mprintsetting()
        {
            InitializeComponent();
        }

      

        private void btn_close_Click(object sender, EventArgs e)
        {
           
        }

        private void frm_Mprintsetting_Load(object sender, EventArgs e)
        {
            chk_active.Checked = true;
            chk_setactive.Checked = true;

            //2026//
            /*
            dlist.LoadVoucherType(cmb_vouchertype);
            */
            //2026//

            //2026//
            icomon.LoadVoucherType(cmb_vouchertype);
            //2026//

            try
            {
                gridviewload();
            }
            catch { }
        }

       

        private void btn_choosefiles_Click_2(object sender, EventArgs e)
        {
           
        }

        private void btn_choosefiles_Click(object sender, EventArgs e)
        {
            lbl_mulf.Text = pntsetting.file();
            overall = pntsetting.filecontent();
            //MessageBox.Show(lbl_mulf.Text);
            //MessageBox.Show(lbl_cnt.Text);
        }

        private void btn_close_Click_1(object sender, EventArgs e)
        {
            this.Close();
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
          private void Clear()
        {
          ClearCombobox();
          ClearTextbox();
           lbl_mulf.Text="";
          overall="";
          chk_active.Checked = true;
          chk_setactive.Checked = true;
          txt_name.ReadOnly = false;
          btn_choosefiles.Enabled = true;
          cmb_vouchertype.Enabled = true;
          }

        private void btn_save_Click(object sender, EventArgs e)
        {
           
            int act = 0;
            int setdef = 0;


            int masterid = 0;
            try
            {

                masterid = int.Parse(txt_mid.Text);
            }

            catch
            {
                masterid = 0;

            }

            if(chk_active.Checked==true)
            {
                act = 1;
            }
            else
            {
                act = 0;
            }
            if (chk_setactive.Checked == true)
            {
                setdef = 1;
            }
            else
            {
                setdef = 0;
            }
           // Regex.IsMatch(txt_name.Text, @"^[\w]+$");
            //txt_name.Text = " ^([A-Z][a-z]+)+$";
          //  Regex myRegex = new Regex(txt_name.Text, RegexOptions.IgnoreCase);
            //Regex.IsMatch(txt_name.Text, @"^[\w]+$");
            if(txt_name.Text.ToUpper()=="DEFAULT")
            {
                txt_name.Text = "Default";
                //MessageBox.Show("This name is not allowed", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txt_name.Focus();
                //return;
                flg = 0;
                //txt_flg.Text = "0";
            }
            if(txt_name.Text=="")
            {
                MessageBox.Show("Enter Name", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Focus();
                return;
            }

            if (overall == "")
            {
                lbl_mulf.Text = "";
               // lbl_mulf.Text
                MessageBox.Show("Choose File", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                return;
            }
            if (txt_flg.Text == "2" && txt_name.Text  != "Default")
            {
                flg = 2;
            }

            int vtype = 0;
            try
            {
                vtype = int.Parse(cmb_vouchertype.SelectedValue.ToString());
            }
            catch
            {
                vtype = 0;
            }

            if (vtype <= 0)
            {

                MessageBox.Show("Please select vouchertype", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmb_vouchertype.Focus();

                return;
            }


            String chkdup = pntsetting.CheckDuplicate(txt_name.Text.Trim(), vtype, masterid, "PrintSettingsExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee");

                    return;
                }

         // int  indexquery = report.index(cmb_vouchertype.SelectedValue);
            //m
                //if (cmb_vouchertype.Text == "")
                //{
                //    MessageBox.Show("Select VoucherType", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                //    return;
                //}
            //m
            string voucher=cmb_vouchertype.SelectedValue.ToString();


            int vchr = Convert.ToInt32(voucher);
           
            //if (flg == 1)
            //{

                if (masterid == 0)
                {
                    try
                    {


                        int savchk = pntsetting.InsertPrintSettings(masterid, vchr, txt_name.Text, 0, 0, 0, 1, "", 1, "", "", 0, "", 0, "", "", overall, flg, 0, "", "", setdef, 0, act, lbl_mulf.Text);


                        if (savchk > 0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                            Clear();
                            gridviewload();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Save Failed", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    catch { }


                }
                else if (masterid > 0)
                {
                    try
                    {

                        //using interface to update the data in table
                        bool updflg = false;
                        if (txt_flg.Text != "2")
                        {
                            updflg = pntsetting.UpdatePrintSettings(masterid, vchr, txt_name.Text, 0, 0, 0, 1, "", 1, "", "", 0, "", 0, "", "", overall, flg, 0, "", "", setdef, 0, act, lbl_mulf.Text);
                        }
                        else
                        {
                            updflg = pntsetting.update(masterid, setdef, act);
                        }
                        if (updflg == true)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            Clear();

                            gridviewload();
                            // gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }





                    catch { }

                }
            //}
            
            }

        private void gridviewload()
        {
            overall = "";
            try
            {
                pntsetting.loadprintsetting(dgv_printsetting);
            }
            catch { }
        }

        private void dgv_printsetting_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_printsetting.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_printsetting.Rows[index].Cells["fmasterid"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                //get data from table and load data in the form
                int masid = Convert.ToInt32(txt_mid.Text);
                bool gettaxmaster = pntsetting.getfile(masid,txt_mid, txt_name, chk_active, chk_setactive, overall, lbl_mulf, cmb_vouchertype,txt_flg);
                overall=pntsetting.xmlstring();
                //MessageBox.Show(overall);
                if(overall =="")
                {
                    lbl_mulf.Text = "";
                }
                if (txt_name.Text == "Default"  )
                {
                    txt_name.ReadOnly = true;
                    btn_choosefiles.Enabled = true;
                    cmb_vouchertype.Enabled = false;
                }
                else if(txt_flg.Text == "2")
                {
                    txt_name.ReadOnly = true;
                    btn_choosefiles.Enabled = false;
                    cmb_vouchertype.Enabled = false;
                }
                else
                {
                    txt_name.ReadOnly = false;
                    btn_choosefiles.Enabled = true;
                    cmb_vouchertype.Enabled = true;
                }
            }
            catch { }
        }

        private void frm_Mprintsetting_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {
                this.dgv_printsetting.Columns["fmasterid"].Visible = false;
                //this.dgv_printsetting.Columns["fvoucherindex"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_printsetting.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
            gridviewload();
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                pntsetting.GetfileList(dgv_printsetting, "ffilename", txt_name_search.Text, "fl_printsettings");

            }
            catch { }
        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {

        }
    
    
    }
}
