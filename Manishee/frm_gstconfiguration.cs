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
using System.Collections.Specialized;
using System.Windows.Forms.VisualStyles;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;

namespace Manishee
{
    public partial class frm_gstconfiguration : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Igstconfiguration gstvtype = new fl_gstconfiguration();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        int nexM = 0;
        private const int WM_KEYDOWN = 0x0100;
        private const int VK_UP = 0x26;
        string data = "";

       
        int valid = 0;

        int voucher = 0;
        int accmas = 0;
        int cndndelin = 0;
        int invoice = 0;
        int lod = 0;
        int qr = 0;
        int itmbas = 0;
        float aggtumover;
        int masid = 0;
        int datechange = 0;
        int status = 0;
        string fyear = "";
        string fiyear = "";
        Button btnIncrementMonth;
        Button btnDecrementMonth;
        int ste = 0;
        int taxp = 0;
        public frm_gstconfiguration(string cname,string finyear)
        {
            InitializeComponent();
            data = cname;
            fyear = finyear;

            string year = fyear.Substring(fyear.LastIndexOf("-") + 1);
            string pattern = @"\((\d{2}/\d{2}/(\d{4}))\)";

            // Create a Regex object
            Regex regex = new Regex(pattern);

            // Match the input string against the pattern
            Match match = regex.Match(year);

            if (match.Success)
            {
               
                 fiyear = match.Groups[2].Value;
            }


            dtpic_miscel.Enter += dtpic_miscel_Enter;
           // dtpic_miscel.MouseDown += dtpic_miscel_MouseDown;

          
        }

        private void lbl_gstregis_Click(object sender, EventArgs e)
        {

        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            string save="save";
            Form setting = new frm_gstfield(save,"","",0);
            setting.FormClosed += setting_FormClosed;
            //setting.Show(); --oricode
            setting.ShowDialog();
        }

        private void setting_FormClosed(object sender, FormClosedEventArgs e)
        {

            lstview_gst.Items.Clear();
            listview();
            btn_edit.Enabled = false;
            btn_delete.Enabled = false;
        }

        private void frm_gstconfiguration_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
           
            dtpic_miscel.Format = DateTimePickerFormat.Custom;

            // Set the custom format string
            dtpic_miscel.CustomFormat = "MMMM yyyy";

            // Show up-down buttons
            dtpic_miscel.ShowUpDown = true;


            this.BeginInvoke((MethodInvoker)delegate
            {
                DateTime currentDate = DateTime.Now;
                dtpic_miscel.Value = new DateTime(currentDate.Year, currentDate.Month, 1);
            });


          

            lstview_gst.Items.Clear();
            listview();

            btn_edit.Enabled = false;
            btn_delete.Enabled = false;

            txt_name.ReadOnly = true;
            txt_name.Enabled = false;
            string Name = txt_name.Text;

            txt_name.ReadOnly = true;
            txt_gstin.ReadOnly = true;
            dt_gst_date.Enabled = false;
            cmb_state.Enabled = false;
            txt_pin.ReadOnly = true;
            txt_aggtumover.ReadOnly = true;
            txt_pan.ReadOnly = true;
            cmb_taxpayer.Enabled = false;
            txt_sigpan.ReadOnly = true;
            string currentcom = data.Substring(0, data.IndexOf("-"));
            string cname = gstvtype.getconfigname(currentcom);

            if (cname == "")
            {
                List<string> databaseNames = gstvtype.GetDatabaseNames();


                txt_name.Text = data.Substring(0, data.IndexOf("-"));
                txt_legalname.Text = data.Substring(0, data.IndexOf("-"));

                UpdateCompanyName();





                //(TextBox fname, TextBox fgstin, DateTimePicker fgstindate, TextBox fstate, TextBox fpin, TextBox fTurnover, TextBox fpan, TextBox ftaxpayertype)





                gstvtype.Getloadd(txt_name, txt_gstin, dt_gst_date, txt_pin, txt_aggtumover, txt_pan);
                ste= gstvtype.stateload( cmb_state);

                taxp=gstvtype.taxpayerload(cmb_taxpayer);

                txt_sigpan.Text = txt_pan.Text;
                lod = 1;
                btn_save.PerformClick();
                lod = 0;
                HideColumn(lstview_gst, 5);

            }
            else
            {
                gstvtype.Getloaddgstconfig(cname, txt_comid, txt_name, txt_legalname, txt_gstin, dt_gst_date, cmb_state, txt_pin, txt_aggtumover, txt_pan, cmb_taxpayer, txt_bankname, txt_branch, txt_accno, txt_branchifsc, txt_sigpan, txt_city, txt_cperson, txt_district, txt_email, txt_legalname, txt_accno, txt_address1, txt_address2, txt_pno, txt_mno, txt_sigpan, chk_validinvoice, chk_vouchervalid, chk_accmas, chk_cndndelin, chk_einvoice, chk_qr, dtpic_miscel, ste, taxp, chk_ewaybill_active, chk_einvoice_active, txt_eway_username, txt_eway_password, txt_einvoice_username, txt_einvoice_password);
                 //bool Getloaddgstconfig(name,mid,txt_name,txt_gstin,dt_gst_date,cmb_state,txt_pin,txt_aggtumover,txt_pan, cmb_taxpayer,txt_bankname,txt_branch,txt_branchifsc,txt_city,txt_cperson,txt_district,txt_email,txt_legalname,txt_accno,txt_address1,txt_address2,txt_pno,mobileno,txt_sigpan,txt_tin)

            }
           
        }


        private void UpdateCompanyName()
        {

            if (txt_name != null)
            {


                string companyName = gstvtype.GetCompanynameFromDatabase();


                txt_name.Text = companyName;

                if (!string.IsNullOrEmpty(companyName))
                {

                    txt_name.ReadOnly = true;

                }
                else
                {
                    txt_name.ReadOnly = false;

                }


            }
        }
      
        private void listview()
        {
            /*lstview_gst.GridLines = true;
            lstview_gst.View = View.Details;

            lstview_gst.Columns.Add("",40);
            lstview_gst.Columns.Add("Select", 60);
            lstview_gst.Columns.Add("VoucherType", 200);
            lstview_gst.Columns.Add("BusinessType", 200);
            lstview_gst.Columns.Add("Nature OF Document", 200);*/
           
           
            try
            {
                gstvtype.loadlistview(lstview_gst);
            }
            catch
            {

            }
        }

        private void lstview_gst_ItemChecked(object sender, ItemCheckedEventArgs e)
        {

           

            if (e.Item.Checked)
            {
                
                btn_edit.Enabled = true;
                btn_delete.Enabled = true;
            }
            else
            {
                // Check if any other items are still checked
                bool anyChecked = false;
                foreach (ListViewItem item in lstview_gst.Items)
                {
                    if (item.Checked)
                    {
                        anyChecked = true;
                        break;
                    }
                }

                if (!anyChecked)
                {
                    btn_edit.Enabled = false;
                    btn_delete.Enabled = false;
                }
            }
        }

        private void lstview_gst_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void lstview_gst_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            try
            {


                foreach (ListViewItem item in lstview_gst.Items)
                {
                    if (item.Checked)
                    {
                        
                        //item.Checked = false;
                        btn_edit.Enabled = false;
                        btn_delete.Enabled = false;
                    }

                }
            }
            catch
            {

            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            string edit="edit";

            for (int i = 0; i < lstview_gst.SelectedItems.Count; i++)
            {
                if (lstview_gst.SelectedItems.Count == 1 )
                {
                    // Get the first selected item
                    ListViewItem selectedItem = lstview_gst.SelectedItems[i];
                  
                    string vtype = selectedItem.SubItems[2].Text;
                    string btype = selectedItem.SubItems[3].Text;
                   
                    String mid= selectedItem.SubItems[5].Text;
                    //int mid = gstvtype.getlistview(vtype);


                    Form setting = new frm_gstfield(edit,vtype,btype,int.Parse(mid));
                    
                    setting.FormClosed += setting_FormClosed;
                    
                    
                    setting.ShowDialog();
                   
                }
            }

           
          
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstview_gst.SelectedItems.Count; i++)
            {
                if (lstview_gst.SelectedItems.Count >= 0)
                {
                    // Get the first selected item
                     ListViewItem selectedItem = lstview_gst.SelectedItems[i];
                    // if (selectedItem.Checked == true)
                     //{
                         // Get the value of the specific column (e.g., second column)
                         //string columnValue = selectedItem.SubItems[2].Text;

                    String mid = selectedItem.SubItems[5].Text;

                    // Perform the delete operation
                    gstvtype.Delete(mid);

                         // Optionally, remove the item from the ListView
                         lstview_gst.Items.Remove(selectedItem);
                         btn_delete.Enabled = false;
                         break;
                     //}
                     //else
                     //{
                     ///    MessageBox.Show("select row");
                    // }

                }
                else
                {
                    MessageBox.Show("Please select an item to delete.");
                }
            }

        }



        private void lstview_gst_DrawColumnHeader_1(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush backBrush = new SolidBrush(Color.LightBlue))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            // Draw the text
            TextRenderer.DrawText(e.Graphics, e.Header.Text, e.Font, e.Bounds, Color.Black, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

        }

        private void lstview_gst_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_state.SelectedValue == null)
            {
                //MessageBox.Show("Select State");

                // return;
            }


            try
            {


            }
            catch { }


        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string name = txt_name.Text;
            string flegalname = txt_legalname.Text;

            string gstin = txt_gstin.Text;
            DateTime date = dt_gst_date.Value;
            //string ftin = txt_tin.Text;
            int state;
            if (int.TryParse(cmb_state.Text, out state))
            {
                if (string.IsNullOrWhiteSpace(cmb_state.Text))
                {
                    MessageBox.Show("Enter State", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_state.Focus();
                    return;
                }
            }
            string pin = txt_pin.Text;

            string pan = txt_pan.Text;
            string taxpayer = cmb_taxpayer.Text;
            string bank = txt_bankname.Text;
            string branch = txt_branch.Text;
            string accno = txt_accno.Text;


            string bankifsc = txt_branchifsc.Text;
            string sign = txt_sigpan.Text;
            string contact = txt_cperson.Text;
            string mobile = txt_mno.Text;
            string phone = txt_pno.Text;
            string add1 = txt_address1.Text;
            string add2 = txt_address2.Text;
            string city = txt_city.Text;
            string district = txt_district.Text;
            string email = txt_email.Text;
            DateTime datemis = dtpic_miscel.Value;
            int fcol1 = 0;
            int fcol2 = 0;
            int fcol3 = 0;
            int fcol4 = 0;
            int fcol5 = 0;
            int fcol6 = 0;
            int fcol7 = 0;
            int fcol8 = 0;
            int fcol9 = 0;
            int fcol10 = 0;
            string fcol11 = "";
            string fcol12 = "";
            string fcol13 = "";
            string fcol14 = "";
            string fcol15 = "";
            string fcol16 = "";
            string fcol17 = "";
            string fcol18 = "";
            string fcol19 = "";
            string fcol20 = "";
            float fcol21 = 0;
            float fcol22 = 0;
            float fcol23 = 0;
            float fcol24 = 0;
            float fcol25 = 0;
            float fcol26 = 0;

            float fcol27 = 0;
            float fcol28 = 0;
            float fcol29 = 0;

            float fcol30 = 0;
            //  int taxp = 0;



            // validation();//to check all textbox filled
            if (lod == 0)
            {
                //datemis
                if (txt_name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }

                if (txt_legalname.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Legalname", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_name.Focus();
                    return;
                }

                if ((txt_gstin.Text.Trim() == "") && (cmb_taxpayer.SelectedValue.ToString() != "10"))
                {
                    MessageBox.Show("Enter GSTIN", "Manishee -Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_gstin.Focus();
                    return;
                }

                if ((gstin.Length != 15) && (cmb_taxpayer.SelectedValue.ToString() != "10"))
                {
                    MessageBox.Show("Invalid GSTIN", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_gstin.Focus();
                    return;
                }
                if (pin.Length != 6 && (string.IsNullOrWhiteSpace(txt_pin.Text)))
                {
                    MessageBox.Show("Invalid Pin", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_pin.Focus();
                    return;
                }


                if (txt_bankname.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Bank Name", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_bankname.Focus();
                    return;
                }

                if (txt_branch.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Branch", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_branch.Focus();
                    return;
                }

                if (txt_accno.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Account Number", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_accno.Focus();
                    return;
                }

                if (accno.Length >= 16 || accno.Length <= 10)
                {
                    MessageBox.Show("Invalid Account No", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_accno.Focus();
                    return;
                }

                /*if (txt_branchifsc.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Branch IFSC", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_branchifsc.Focus();
                    return;
                }*/


                if (bankifsc.Length >= 1)
                {
                    if (bankifsc.Length != 11)
                    {
                        MessageBox.Show("Invalid Bank IFSC", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_branchifsc.Focus();
                        return;
                    }
                }

                if (txt_aggtumover.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Turn Over", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_aggtumover.Focus();
                    return;
                }



                if (txt_pan.Text.Trim() == "")
                {
                    MessageBox.Show("Enter PAN", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_pan.Focus();
                    return;
                }



                if (pan.Length != 10)
                {
                    MessageBox.Show("Invalid PAN", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_pan.Focus();
                    return;
                }

                if (cmb_taxpayer.SelectedIndex != 0)
                {
                    MessageBox.Show("Select Taxpayer Type", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_taxpayer.Focus();
                    return;
                }

                if (txt_mno.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Mobile No", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_mno.Focus();
                    return;
                }

                String mob = txt_mno.Text.Trim();

                if (mob.Length != 10)
                {
                    MessageBox.Show("Invalid Mobile No", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_mno.Focus();
                    return;
                }
                if (phone.Length >= 1)
                {
                    if (phone.Length != 10)
                    {
                        MessageBox.Show("Invalid Phone Number", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_pno.Focus();
                        return;
                    }

                }

                if (txt_city.Text.Trim() == "")
                {
                    MessageBox.Show("Enter City", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_city.Focus();
                    return;
                }

                if (txt_email.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Email", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_email.Focus();
                    return;
                }

                bool vemail = icomon.ValidateEmail(txt_email.Text.Trim(), txt_email);

                if (vemail == false)
                {
                    MessageBox.Show("Invalid Email", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_email.Focus();
                    return;

                }


            }
            if (float.TryParse(txt_aggtumover.Text, out aggtumover))
            {

            }

            if (chk_validinvoice.Checked == true)
            {
                valid = 1;
            }
            else
            {
                valid = 0;
            }

            if (chk_vouchervalid.Checked == true)
            {
                voucher = 1;
            }
            else
            {
                voucher = 0;
            }



            if (chk_accmas.Checked == true)
            {
                accmas = 1;
            }
            else
            {
                accmas = 0;
            }

            if (chk_cndndelin.Checked == true)
            {
                cndndelin = 1;
            }
            else
            {
                cndndelin = 0;
            }
            if (chk_einvoice.Checked == true)
            {
                invoice = 1;
            }
            else
            {
                invoice = 0;
            }

            if (chk_qr.Checked == true)
            {
                qr = 1;
            }
            else
            {
                qr = 0;
            }
            
            //int taxp = gstvtype.taxpaper(taxpayer);

            ste = gstvtype.stateload(cmb_state);

            taxp = gstvtype.taxpayerload(cmb_taxpayer);
            // String statee = cmb_state.SelectedValue.ToString();

            //int stat = icomon.GetStateUsingCity(statee);
            //cmb_state.SelectedValue = stat;


            //( DateTime fdateapplyfrom, int feinvoicehsn, int fqrcode, String fcontactperson, String fmobileno, String fphoneno, String faddress1, String faddress2, String fcity, String fdistrict, String femail, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, int fcol6, int fcol7, int fcol8, int fcol9, int fcol10, String fcol11, String fcol12, String fcol13, String fcol14, String fcol15, String fcol16, String fcol17, String fcol18, String fcol19, String fcol20, float fcol21, float fcol22, float fcol23, float fcol24, float fcol25, float fcol26, float fcol27, float fcol28, float fcol29, float fcol30)

            //  gstconfig.InsertAccount(name, flegalname, gstin, date, ftin, state, pin, aggtumover, pan, taxpayer, bank, branch, accno, branch, valid, voucher, accmas, datemis, invoice, qr, contact, mobile, phone, add1, add2, city, district, email, fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15, fcol16, fcol17, fcol18, fcol19, fcol20, fcol21, fcol22, fcol23, fcol24, fcol25, fcol26, fcol27, fcol28, fcol29, fcol30);
            //int comid=gstconfig.id(name);


            //2026
            if (chk_ewaybill_active.Checked == true)
            {
                if(txt_eway_username.Text.Trim() == "")
                {
                    MessageBox.Show("Invalid E_way Username", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txt_eway_username.Focus();

                    return;
                }

                if (txt_eway_password.Text.Trim() == "")
                {
                    MessageBox.Show("Invalid E_way Password", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txt_eway_password.Focus();

                    return;
                }

                fcol2 = 1;

                fcol11 = txt_eway_username.Text.Trim();

                fcol12 = txt_eway_password.Text.Trim();
            }

            if (chk_einvoice_active.Checked == true)
            {
                if (txt_einvoice_username.Text.Trim() == "")
                {
                    MessageBox.Show("Invalid E-Invoice Username", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txt_einvoice_username.Focus();

                    return;
                }

                if (txt_einvoice_password.Text.Trim() == "")
                {
                    MessageBox.Show("Invalid E-Invoice Password", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txt_einvoice_password.Focus();

                    return;
                }

                fcol3 = 1;

                fcol13 = txt_einvoice_username.Text.Trim();

                fcol14 = txt_einvoice_password.Text.Trim();
            }

            //2026

            try
            {
                int comid = gstvtype.id(name);
                masid = 0;

                try
                {

                    masid = comid;
                }
                catch
                {
                    masid = 0;
                }

                if (masid == 0)
                {
                    int insertchk = gstvtype.InsertAccount(masid, name, flegalname, gstin, date, "", ste, pin, aggtumover, pan, taxp, bank, branch, accno, bankifsc, valid, voucher, accmas, datemis, invoice, qr, contact, mobile, phone, add1, add2, city, district, email, cndndelin, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15, fcol16, fcol17, fcol18, fcol19, fcol20, fcol21, fcol22, fcol23, fcol24, fcol25, fcol26, fcol27, fcol28, fcol29, fcol30);
                    if (insertchk > 0)
                    {
                        if (lod == 0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                        }
                        return;
                    }
                    else
                    {
                        if (lod == 0)
                        {
                            MessageBox.Show("Save Failed", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                else if (masid > 0)
                {

                    bool updflg = false;
                    updflg = gstvtype.Updatedata(masid, name, flegalname, gstin, date, "", ste, pin, aggtumover, pan, taxp, bank, branch, accno, bankifsc, valid, voucher, accmas, datemis, invoice, qr, contact, mobile, phone, add1, add2, city, district, email, cndndelin, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fcol11, fcol12, fcol13, fcol14, fcol15, fcol16, fcol17, fcol18, fcol19, fcol20, fcol21, fcol22, fcol23, fcol24, fcol25, fcol26, fcol27, fcol28, fcol29, fcol30, status);
                    if (updflg == true)
                    {
                        if (lod == 0)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                        }
                        return;
                    }
                    else
                    {
                        if (lod == 0)
                        {
                            MessageBox.Show("Update Failed", "Manishee - Gst", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
            catch
            {

            }



        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_accno_TextChanged(object sender, EventArgs e)
        {
            int caretPosition = txt_accno.SelectionStart;

            string filteredText = new string(txt_accno.Text.Where(char.IsDigit).ToArray());

            if (txt_accno.Text != filteredText)
            {
                txt_accno.Text = filteredText;

                txt_accno.SelectionStart = caretPosition;
            }
        }

        private void txt_mno_TextChanged(object sender, EventArgs e)
        {
            int caretPosition = txt_mno.SelectionStart;

            string filteredText = new string(txt_mno.Text.Where(char.IsDigit).ToArray());

            if (txt_mno.Text != filteredText)
            {
                txt_mno.Text = filteredText;

                txt_mno.SelectionStart = caretPosition;
            }
        }


        private void HideColumn(ListView listView, int columnIndex)
        {
            if (columnIndex >= 0 && columnIndex < listView.Columns.Count)
            {
                listView.Columns[columnIndex].Width = 0;
            }

        }

        private void dtpic_miscel_ValueChanged(object sender, EventArgs e)
        {

            
        }

        private void dtpic_miscel_MouseDown(object sender, MouseEventArgs e)
        {

          
          string selectedDateTimeText = dtpic_miscel.Text;

          DateTimePicker dtp = sender as DateTimePicker;
           
          string selectedPartText="";
            


            if (dtp != null)
            {


                 



                DateTime currentDate = dtp.Value;
                DateTime nextMonthDate = currentDate.AddMonths(1);

                if (e.Location.X <= dtp.Width / 3)
                {
                    // Clicked on the left third of the control (likely month)
                     selectedPartText = dtp.Value.ToString("MMMM"); // Get full month name
                   // MessageBox.Show("Selected Part: {selectedPartText}");
                }
                else if (e.Location.X > dtp.Width / 3 && e.Location.X <= 2 * dtp.Width / 3)
                {
                    // Clicked on the middle third of the control (likely day)
                    string selectedPartText1 = dtp.Value.ToString("dd"); // Get day of month
                    //MessageBox.Show("Selected Part: {selectedPartText}");
                }
                else
                {
                    // Clicked on the right third of the control (likely year)
                    string selectedPartText2 = dtp.Value.ToString("yyyy"); // Get year
                   // MessageBox.Show("Selected Part: {selectedPartText}");
                }


                string monthName = dtpic_miscel.Value.ToString("MMMM");
                if (selectedPartText == monthName)
                {
                    dtpic_miscel.Value = nextMonthDate;

                }
                else
                {
                    DateTime ct = dtp.Value;
                    DateTime nextMonthyear = ct.AddYears(1);
                    dtpic_miscel.Value = nextMonthyear;
                }
                




                int nextMonth = nextMonthDate.Month;

               /* if (nextMonth == 1) // Check if the next month is January
                {
                    DateTime nextYear = currentDate.AddYears(1);
                    dtpic_miscel.Value = nextYear; // Set the DateTimePicker to the next year
                }*/

                //string monthName = nextMonthDate.ToString("MMMM");
                // MessageBox.Show("Next Month: {monthName}");
            }
                
          
        }

        private void dtpic_miscel_Enter(object sender, EventArgs e)
        {
           
        }

        private void dtpic_miscel_MouseEnter(object sender, EventArgs e)
        {
           
        }


        private void ClearCheckbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is CheckBox)
                        (control as CheckBox).CheckState = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }

        private void txt_address2_TextChanged(object sender, EventArgs e)
        {

        }
       
    }
}
