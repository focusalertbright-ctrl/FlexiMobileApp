using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;

using System.IO;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.Linq;
using System.Text;

using System.IO.Compression;
//using System.IO.Compression.FileSystem; 
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;




//using System.IO.Compression.FileSystem.dll;
using System.Threading;

//using Ionic.Zip;


namespace Manishee
{
    public partial class Email_Templates : Form
    {
        Iemailtemplate dlist = new fl_emailtemplate();
       
        //IUser iuser = new UserClass();
        byte[] bytes;
        byte emfile;
        byte[] bytesfile;
        string file = "";
        string attach = "";
        string mulf = "";
        string filestring = "";
        public List<byte[]> ZipFiles;
        List<byte[]> bte = new List<byte[]>();
        List<byte[]> bted = new List<byte[]>();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        string mainfile = "";
        IEnumerable<byte> result = Enumerable.Empty<byte>();
        //List<MemoryStream> bte = new List<MemoryStream>();
         string flen = "";
         long a;
         int choosefile = 0;

        ICommonFunctions icomon = new CommonFunctionClass();


        public Email_Templates()
        {
            InitializeComponent();
        }

        private void Email_Templates_Load(object sender, EventArgs e)
        {
           
            try
            {
                cmb_vouchertype.SelectedIndex = 0;

            }
            catch { }

            try
            {
                cmb_emaipntfmt.SelectedIndex = 0;

            }
            catch { }
            try
            {

                int a = 1;
                 
                 if (a == 1)
                     radiobtnonsave.Checked = true;
            
                

            }
            catch { }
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

        private void gridviewload()
        {
            try
            {
                dlist.LoadEmailTemplate(dgv_emailtemplate);
            }
            catch { }

        }




       
        private void btn_choosefiles_Click(object sender, EventArgs e)
        {
            choosefile = 1;
            //string a = lbl_fullpath.Text;
           
            //emfile =Convert.ToByte(lbl_attach.Text);
           
            lbl_attach.Text = dlist.email_attach();
           
            lbl_mulf.Text = dlist.email_addf();
           // lbl_fileslist.Text = dlist.email_attach();
           // emful = Encoding.ASCII.GetBytes(lbl_fullpath.Text);
            bte = dlist.email_attachfull();
            
           
            //emful = Encoding.ASCII.GetBytes(lst_sve.Text);
           // emful = dlist.email_attachfull(lst_sve);
           //dlist.email_attachfull(lst_sve);
          
            //byte[] data = bte.SelectMany(bytes => bytes).ToArray();
           
            foreach (byte[] b in bte)
            {


                //sb.Append(bytes).Append(separator);
                //string filen = "*";
                //byte em =Convert.ToByte(filen);
                string filen = ")(!@#$%^&*((*&^%$#@!";
                byte[] newline = Encoding.ASCII.GetBytes(filen);
                //byte[] newline = Encoding.ASCII.GetBytes(Environment.NewLine);
                //result = result.Concat(b);

                filestring += Encoding.Default.GetString(b) + Encoding.Default.GetString(newline);
               
            }
       
               //emful = result.ToArray();



            bytesfile = Encoding.Default.GetBytes(filestring);

               // emful = result.ToArray();
                //emful = Encoding.ASCII.GetBytes(sb.ToString());
                //emful = Encoding.ASCII.GetBytes(result);
           /* for (int i = 0; i < bte.Count;i++ )
            {

                
                
               // string filen = "&&&&&&&&&&&&&&*&*&*&*&*&**";
               
                //emful = new byte[bte[0].Length + bte[1].Length];
               
               //emful = bte[i];
              
               
               //int length = bte[0].Length +bte[1].Length;
               // emful = new byte[length];
               // byte[] newline = Encoding.ASCII.GetBytes(Environment.NewLine);
               // byte[] data =new byte[]{1,1,1,1};
                IEnumerable<byte> result = Enumerable.Empty<byte>();
                //emful = bte[0].Concat(bte[1]).ToArray();
                foreach (byte[] bytes in bte)
                {
                    result = result.Concat(bytes);
                }
                
                //emful = bte[i] +newline;
                //att += filestringg;
               
               

                
            }*/
            //MessageBox.Show(lbl_fullpath.Text);
           //emful = Encoding.ASCII.GetBytes(lst_sve);
           //int c=lst_sve.Items.Count;
            //lbl_fullpath.Text = dlist.email_attachfull();
           
        }


        
        
        private void lbl_attach_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                string fname = " ";
                try
                {
                    fname = txt_emtmpname.Text;
                }
                catch
                {
                    fname = " ";
                }
               /* String chkdup = dlist.CheckDuplicate(txt_Name.Text.Trim(), masid, "UserMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - User");

                    return;
                }*/
                int masterid = 0;
                try
                {

                    masterid = int.Parse(txt_masterid.Text);
                }

                catch
                {
                    masterid = 0;

                }
                if (txt_emtmpname.Text == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_emtmpname.Focus();
                    return;
                }

                String chkdup = dlist.CheckDuplicate(txt_emtmpname.Text.Trim(), masterid, "EmailTemplateMasterExists");

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - EmailTemplate");

                    return;
                }
                //int  fvouchertype = 0;
                 string voucher = " ";
                try
                {

                    //fvouchertype = int.Parse(cmb_vouchertype.SelectedItem.ToString());
                    voucher = cmb_vouchertype.GetItemText(cmb_vouchertype.SelectedItem);    
                    
                }
                catch
                {
                    voucher = " ";
                }
                if (cmb_vouchertype.Text == "")
                {
                    MessageBox.Show("Select VoucherType", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_tomail.Focus();
                    return;
                }

                string femailsubject = "";
                try
                {
                    femailsubject = txt_emailsubject.Text;
                }
                catch
                {
                    femailsubject = "";
                }
                if (txt_emailsubject.Text == "")
                {
                    MessageBox.Show("Enter Subject", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_emailsubject.Focus();
                    return;
                }
                string femailbody = "";
                try
                {
                    femailbody = txt_emailbody.Text;

                }
                catch
                {
                    femailbody = "";
                }
                string flbl_attach = " ";
                try
                {
                    flbl_attach = lbl_mulf.Text;
                }
                catch
                {
                    flbl_attach = " ";
                }
                string flbl_attachf = " ";

                //byte x = 0;
                // byte x =0 ;
                try
                {
                    //flbl_attachf = lbl_fullpath.Text;
                    if (choosefile == 1)
                    {
                        bytes = bytesfile;
                    }
                    else
                    {

                        bytes = dlist.emailfle(masterid);
                    }
                   
                    
                }

                catch
                {
                    flbl_attachf = "";
                }

                int femaipntfmt = 0;

                try
                {
                    femaipntfmt = int.Parse(cmb_emaipntfmt.SelectedIndex.ToString());
                }
                catch
                {
                    femaipntfmt = 0;
                }

                string ftomail = "";
                try
                {
                    ftomail = txt_tomail.Text;

                }
                catch
                {
                    ftomail = "";
                }
                if (txt_tomail.Text == "")
                {
                    MessageBox.Show("Enter MailId", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_tomail.Focus();
                    return;
                }
                /*if (txt_tomail.Text != "")
                {
                    bool vemail = dlist.ValidateEmail(txt_tomail.Text.Trim(), txt_tomail);

                if (vemail == false)
                    {
                        MessageBox.Show("Invalid Email", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt_tomail.Focus();
                        return;
                    }
                }*/
                int a = 0;
                string aa = " ";

                try
                {
                    foreach (Control c in grp_email.Controls)
                    {
                        if (radiobtnonsave.Checked == true)
                        {

                            a = 0;
                            aa = "OnSave";
                        }
                        else if (radiobtnonupt.Checked == true)
                        {
                            a = 1;
                            aa = "OnUpdate";

                        }
                        else if (radiobtnondte.Checked == true)
                        {
                            a = 2;
                            aa = "OnDelete";
                        }
                        else if (radiobtnonsveonupt.Checked == true)
                        {
                            a = 3;
                            aa = "OnSave/OnUpdate";
                        }
                        else
                        {

                            a = 4;
                            aa = "All";
                        }
                    }
                }

                catch
                {
                    a = 0;
                }
               
                if (masterid == 0)
                {
                    try
                    {


                        int savchk = dlist.Insertfl_emailtemplate(0, fname, voucher, femailsubject, femailbody, flbl_attach, bytes, femaipntfmt, ftomail, aa);

                        if (savchk > 0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                            Clear();
                            choosefile = 0;
                            //gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Save Failed", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        updflg = dlist.Updatefl_emailtemplate(masterid, fname, voucher, femailsubject, femailbody, flbl_attach, bytes, femaipntfmt, ftomail, aa);
                        if (updflg == true)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            Clear();
                            choosefile = 0;
                            // gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }





                    catch { }

                }
            }
            catch { }
        }



        private void btn_send_Click(object sender, EventArgs e)
        {
            string emailsub = txt_emailsubject.Text.Trim();
            string emailbody = txt_emailbody.Text.Trim();

            //string attachfile = lbl_attach.Text.Trim();
            //byte[] bytes = Encoding.ASCII.GetBytes(attachfile);
            string tomail = txt_tomail.Text.Trim();
            string fname = txt_emtmpname.Text.Trim();
            string mailid = txt_masterid.Text.Trim();

            dlist.email_template(mailid,emailsub, emailbody, fname, tomail, lbl_mulf.Text, cmb_vouchertype.Text);
            choosefile = 0;
        }
         

        private void radiobtnonsave_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_get_Click(object sender, EventArgs e)
        {

            
          /* string mid = " ";

            try
            {

                //mid = dgv_emailtemplate.Rows[index].Cells["Id"].Value.ToString();

                txt_masterid.Text = mid;

            }
            catch { }

            try{

            
                    dlist.Getfl_emailtemplate(Int32.Parse(mid), txt_emtmpname, cmb_vouchertype, txt_emailsubject, txt_emailbody, lbl_attach, lbl_fullpath, cmb_emaipntfmt, txt_tomail, radiobtnonsave, radiobtnonupt, radiobtnondte, radiobtnonsveonupt, radiobtnall, dgv_emailtemplate);
                }
            
            catch { }*/
        }

        private void lbl_fullpath_Click(object sender, EventArgs e)
        {
            //lbl_attach.Text = dlist.email_attach();
        }

        private void dgv_emailtemplate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            byte[] bytes1;
            try
            {
                ClearTextbox();
                ClearCombobox();
                lbl_mulf.Text = "No Files ";
                bte.Clear();
                lbl_fullpath.Text = " ";

                filestring = "";
                bytes=new byte[0];
                lbl_attach.Text = "";
                Button x = btn_clear;
                bytesfile = new byte[0];
                 dlist. email_attachfull(x);
                dlist.email_addf(x);
                
                //ClearLable();
                loaddefault();
                gridviewload();
                try
                {

                    int a = 1;

                    if (a == 1)
                        radiobtnonsave.Checked = true;



                }
                catch { }
            }
            catch { }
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
        /*private void ClearLable()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is Label)
                        (control as Label).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);
        } */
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
        private void loaddefault()
        {
            txt_emtmpname.Focus();
        }

        private void dgv_emailtemplate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;

            try
            {

                index = dgv_emailtemplate.CurrentRow.Index;
            }
            catch { }

            string mid = " ";

            try
            {

                mid = dgv_emailtemplate.Rows[index].Cells["Id"].Value.ToString();

                txt_masterid.Text = mid;

            }
            catch { }
            try
            {
                
                //interface to load the data in form
                bool loaddata = dlist.Getfl_emailtemplate(Int32.Parse(mid), txt_emtmpname, cmb_vouchertype, txt_emailsubject, txt_emailbody, lbl_mulf, lbl_fullpath, cmb_emaipntfmt, txt_tomail, radiobtnonsave, radiobtnonupt, radiobtnondte, radiobtnonsveonupt, radiobtnall, dgv_emailtemplate);
                
            }
            catch { }
        }

        private void Email_Templates_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_emtmpname.Focus();
            }
            catch { }
            try
            {

                this.dgv_emailtemplate.Columns["Id"].Visible = false;
            }
            catch { }

            try
            {

                this.dgv_emailtemplate.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";
            mid = txt_masterid.Text;
            name = txt_emtmpname.Text.Trim();
            if (mid != "")
            {
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Email " + name + "?", "Manishee - EmailTemplate", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        //interface to delete the data in table
                        bool delchk = false;
                        delchk = dlist.Delete(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            // gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee -EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        private void lbl_emailtemplate_Click(object sender, EventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbl_mulf_Click(object sender, EventArgs e)
        {

        }

        private void lst_sve_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
