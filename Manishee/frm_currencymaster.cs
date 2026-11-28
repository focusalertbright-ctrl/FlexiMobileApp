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
    public partial class frm_currencymaster : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Icurrency icurr = new CurrencyClass();
        int currid = 0;
        Byte[] photo;
        int accdecimal = 0;
        double convrate = 0;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //
       
        public String user = "";
        //int status = 0;
        int masid = 0;
        int seqid = 0;
        //Double decimalpoints = 0;
       
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        public frm_currencymaster()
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



                        if (strlist[i] == "Currency Master,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Currency Master,edit")
                        {
                            editflag = 1;


                        }


                        if (strlist[i] == "Currency Master,delete")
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
               icurr.Loadcurrencymaster(dgv_currency);
            }
            catch { }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                accdecimal = 0;
                try
                {
                    accdecimal = int.Parse(txt_currAccDecimal.Text);

                }
                catch
                {
                    accdecimal = 0;
                }

                convrate = 0;
                try
                {
                    convrate = double.Parse(txt_convrate.Text);
                }
                catch
                {

                    convrate = 0;
                }

                photo = icomon.ConvertImageToBytes(pic_photo.Image);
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
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - currency Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - currency Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //

            }
            catch { }

            ///form validation
            if (txt_currname.Text.Trim() == "")
            {
                MessageBox.Show("Enter Name", "Manishee - currency Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_currname.Focus();
                return;
            }


            String chkdup = icurr.CheckDuplicate(txt_currname.Text.Trim(), masid, "currencyname");

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee -currency Master");
                return;
            }

            if (txt_currcode.Text.Trim() != "")
            {

                String chkdupcode = icurr.CheckDuplicateCode(txt_currcode.Text.Trim(), masid, "currencyCode");

                if (chkdupcode == "Y")
                {
                    MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - currency Master");
                    return;
                }
            }
            if (txt_currAccDecimal.Text.Trim() == "")
            {
                MessageBox.Show("Enter AccDecimal", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_currAccDecimal.Focus();
                return;
            }

           // if (txt_currAccDecimal.Text.Trim() != "")
           //{
           //     String Accdecimal = txt_currAccDecimal.Text.Trim();
           //     if (Accdecimal.Length <2.0)
           //     {
           //         MessageBox.Show("Invalid AccDecimal", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
           //         txt_currAccDecimal.Focus();
           //         return;
           //    }
           // }

            if (txt_convrate.Text.Trim() == "")
            {
                MessageBox.Show("Enter Conversion Rate", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_convrate.Focus();
                return;
            }

             

            if (masid == 0)
            {
                try
                {
                    int savechk = icurr.insert(txt_currname.Text.Trim(), txt_currcode.Text.Trim(), txt_currsymbol.Text.Trim(), txt_currchange.Text.Trim(), accdecimal, convrate, photo); 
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
                        MessageBox.Show("Save Failed", "Manishee - currencymaster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch { }
            }

            else if (masid > 0)
            {
                try
                {
                    //seqid = masid;
                    bool updateflg = false;
                    updateflg = icurr.Update(masid,txt_currname.Text.Trim(), txt_currcode.Text.Trim(), txt_currsymbol.Text.Trim(), txt_currchange.Text.Trim(), accdecimal, convrate,photo ); 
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
                        MessageBox.Show("Update Failed", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            name = txt_currname.Text.Trim();

            if (mid != "")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - currency Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //

                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Currency  Master " + name + "?", "Manishee - Currency Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        bool deletechk = false;
                        deletechk = icurr.Delete(Int32.Parse(mid));
                        if (deletechk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - currencymaster", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - currencymaster", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            int accdecimal = 0;
            try
            {
                accdecimal = int.Parse(txt_currAccDecimal.Text);

            }
            catch
            {
                accdecimal = 0;
            }

            double convrate = 0;
            try
            {
                convrate = double.Parse(txt_convrate.Text);
            }
            catch
            {

                convrate = 0;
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
            int index = 0;

            try
            {

                index = dgv_currency.CurrentRow.Index;
            }
            catch { }

            String mid = "";

            try
            {

                mid = dgv_currency.Rows[index].Cells["Id"].Value.ToString();

                txt_mid.Text = mid;

            }
            catch { }
            try
            {
                bool getchk = icurr.Getcurrency(Int32.Parse(mid), txt_currname, txt_currcode, txt_currsymbol, txt_currchange, txt_currAccDecimal, txt_convrate);
                bool getphoto = icurr.GetcurrencyPhoto(pic_photo, Int32.Parse(mid));



            }
            catch { }

        }

          //  int index = 0;
          //  try
          //  {

          //      index = dgv_currency.CurrentRow.Index;
           // }
           // catch { }
//
          //  String mid = "";

          //  try
          //  {

          //      mid = dgv_currency.Rows[index].Cells["Id"].Value.ToString();
         //       txt_mid.Text = mid;
           // }
        //    catch { }
           // try
           // {
               // bool getdata = iuser.GetUnitsMasterFields(Int32.Parse(mid), txt_mid, txt_currname, txt_currcode, txt_decimal_points, chk_active);
           // }
           // catch { }
      //  }

        
        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            try
            {
                ClearTextbox();
                ClearPictureBox();
                loaddefault();
                gridviewload();
            }
            catch { }
        }

        private void loaddefault()
        {
            txt_currname.Focus();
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

        private void frm_unitsmaster_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_currname.Focus();
            }
            catch { }
            try
            {

                this.dgv_currency.Columns["Id"].Visible = false;
            }
            catch { }

            
            try
            {

                this.dgv_currency.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
            try
            {

                this.dgv_currency.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }

            try
            {

                this.dgv_currency.Columns["Symbol"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_currency.Columns["Change"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_currency.Columns["AccDecimal"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_currency.Columns["Convrate"].Visible = false;
            }
            catch { }


           
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                icurr.Getcurrencymaster(dgv_currency, "Name", txt_name_search.Text, "dbo.flview_currencymaster");
            }
            catch { }
        }

        private void txt_code_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                icurr.Getcurrencymaster(dgv_currency, "Code", txt_code_search.Text, "dbo.flview_currencymaster");
            }
            catch { }
        }

        private void txt_name_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_currency.Focus();

                int ind = dgv_currency.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_currency.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_currency.Rows[0].Selected = true;
                }

            }
        }

        private void txt_code_search_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_currency.Focus();

                int ind = dgv_currency.Rows.Count - 1;
                if (ind >= 0)
                {
                    dgv_currency.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_currency.Rows[0].Selected = true;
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

        private void btn_remove_Click(object sender, EventArgs e)
        {
            pic_photo.Image = Manishee.Properties.Resources.pictures;
        }

        private void dgv_currency_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
     //         int accdecimal = 0;
     //    try
     //    {
     //        accdecimal = int.Parse(txt_currAccDecimal.Text);

     //    }
     //    catch
     //    {
     //        accdecimal = 0;
     //    }

     //    double convrate = 0;
     //    try
     //    {
     //        convrate = double.Parse(txt_convrate.Text);
     //    }
     //    catch
     //    {

     //        convrate = 0;
     //    }

         
     //       currid = 0;
     //       masid = 0;
     //           try
     //           {

     //               masid = int.Parse(txt_mid.Text);
     //           }

     //           catch
     //           {
     //               masid = 0;

     //           }
     //           int index = 0;

     //           try
     //           {

     //               index = dgv_currency.CurrentRow.Index;
     //           }
     //           catch { }

     //           String mid = "";

     //           try
     //           {

     //               mid = dgv_currency.Rows[index].Cells["Id"].Value.ToString();

     //               txt_mid.Text = mid;

     //           }
     //           catch { }
     //    try
     //    {
     //        bool getchk = icurr.Getcurrency(Int32.Parse(mid), txt_currname, txt_currcode, txt_currsymbol, txt_currchange,txt_currAccDecimal, txt_convrate);
     //        bool getphoto = icurr.GetcurrencyPhoto(pic_photo, Int32.Parse(mid));



     //    }
     //    catch { }
         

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

        private void txt_mid_TextChanged(object sender, EventArgs e)
        {

        }

   
        }
        

    }

