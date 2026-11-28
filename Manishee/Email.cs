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
namespace Manishee
{
    public partial class Email : Form
    {
        Iemailtemplate list = new fl_emailtemplate();

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        int a;
        DateTime now = DateTime.Now;

        ICommonFunctions icomon = new CommonFunctionClass();

        public Email()
        {
            InitializeComponent();
        }

        private void cmb_names_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Email_Load(object sender, EventArgs e)
        {
           
          
            list.Email(cmb_names);

            //2026//
            /*
            list.LoadVoucherType(cmb_vouchertype);
            */
            //2026//

            //2026//
            icomon.LoadVoucherType(cmb_vouchertype);
            //2026//

        }

        private void btn_send_Click(object sender, EventArgs e)
        {
           
           
            list.Emailcombox(cmb_names.Text);
           
           
        }

        private void btn_sve_Click(object sender, EventArgs e)
        {
            try
            {
                int masterid = 0;
                try
                {

                    masterid = int.Parse(txt_mid.Text);
                }
                catch
                {
                    masterid = 0;

                }
                int tmp = 0;
                try
                {
                    int tmplate = int.Parse(cmb_names.SelectedIndex.ToString());
                    txt_temp.Text = tmplate.ToString();
                    tmp = int.Parse(txt_temp.Text.Trim());
                }
                catch
                {
                    tmp = 0;

                }
                DateTime dte= DateTime.Now;;
                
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
                    MessageBox.Show("Select VoucherType", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
               
               /* try
                {
                    a = int.Parse(txt_isfail.Text.ToString());
                }
                catch
                {
                    a = 0;

                }*/

                int isfail =Convert.ToInt32(txt_isfail.Text);

                int savchk = list.Insertfl_emailhistory(0, tmp, dte, voucher,isfail);
                if (savchk > 0)
                {
                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                    mfrm.ShowDialog();
                   
                    //gridviewload();
                    return;
                }
                else
                {
                    MessageBox.Show("Save Failed", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
           
            }


            catch
            {

            }
        }

     
        private void txt_isfail_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

