using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_gstfield : Form
    {
        Igstconfiguration gstvtype = new fl_gstconfiguration();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        string str = "";
        string voucher="";
        string bt="";
        int mid = 0;

        ICommonFunctions icomon = new CommonFunctionClass();

        public frm_gstfield(string btn,string  a,string b,int id)
        {
            InitializeComponent();
            str = btn;

            voucher = a;
            bt = b;
            mid = id;


        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                string fname = " ";
                try
                {
                    fname = cmb_vtype.SelectedItem.ToString();
                }
                catch
                {
                    fname = " ";
                }
                
                
               
                
                int voucher = 0;
                try
                {


                    voucher = int.Parse(cmb_vtype.SelectedValue.ToString());

                }
                catch
                {
                    voucher = 0;
                }

                if (voucher == 0 )
                {
                    MessageBox.Show("Select VoucherType", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_vtype.Focus();
                    return;
                }


                int masterid = 0;
                try
                {
                  
                    masterid = mid;
                }

                catch
                {
                    masterid = 0;

                }
                

                string besinesstype = "";
                try
                {
                    besinesstype = cmb_btype.GetItemText(cmb_btype.SelectedItem);
                }
                catch
                {
                    besinesstype = "";
                }

                if(int.Parse(cmb_btype.SelectedIndex.ToString()) <= 0)
                {
                    MessageBox.Show("Select BusinessType", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_btype.Focus();
                    return;
                }

                int countbtype = gstvtype.Countgetlistview(voucher, besinesstype, masterid);

                if (countbtype > 0)
                {
                    MessageBox.Show("Already This BusinessType Saved", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_btype.Focus();
                    return;
                }


                string natureofdoc = "";
                try
                {
                    natureofdoc = cmb_natureofdoc.GetItemText(cmb_natureofdoc.SelectedItem);

                }
                catch
                {
                    natureofdoc = "";
                }



                if (int.Parse(cmb_natureofdoc.SelectedIndex.ToString()) <= 0)
                {
                    MessageBox.Show("Enter natureofdoc", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmb_natureofdoc.Focus();
                    return;
                }

                if (masterid == 0)
                {
                    try
                    {


                        int savchk = gstvtype.Insertgstvouchertype(masterid,voucher,besinesstype,natureofdoc,0,0,0,0,0,"","","","","",0,0,0,0,0);


                        if (savchk > 0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                            Clear();
                            //gridviewload();
                            this.Close();
                            return;
                            
                           
                        }
                        else
                        {
                            MessageBox.Show("Save Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        updflg = gstvtype.Updategstvouchertype(masterid,voucher,besinesstype,natureofdoc,0,0,0,0,0,"","","","","",0,0,0,0,0);
                        if (updflg == true)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            Clear();
                            // gridviewload();
                            this.Close();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }





                    catch { }

                }
            }
            catch { }
        }

        private void frm_gstfield_Load(object sender, EventArgs e)
        {

            this.MaximizeBox = false;
            //gstvtype.LoadVoucherType(cmb_vtype);

            icomon.LoadVoucherType(cmb_vtype);

            if (str =="save")
            {
                cmb_btype.Enabled = true;
                cmb_natureofdoc.Enabled = true;
                cmb_vtype.Enabled = true;
            }
            else
            {
                //cmb_vtype.SelectedItem = voucher;
                cmb_btype.SelectedItem = bt;

                int cmbvtypes = gstvtype.getlistview(mid, "fvouchertype");

                cmb_vtype.SelectedValue = cmbvtypes;

                cmb_btype.Enabled = false;
                cmb_natureofdoc.Enabled = true;
                cmb_vtype.Enabled = false;

               /* if (!string.IsNullOrEmpty(voucher))
                {
                    // Find the item by value in cmb_vtype and select it
                    int index = cmb_vtype.FindStringExact(voucher);
                    if (index != -1)
                    {
                        cmb_vtype.SelectedIndex = index;
                    }
                    else
                    {
                        // Handle case where voucher is not found
                        MessageBox.Show("Voucher type not found: " + voucher);
                    }
                }*/
            }
           
          
            
        }

        private void Clear()
        {
           
            try
            {

                ClearCombobox();
                cmb_btype.SelectedIndex = 0;
                cmb_natureofdoc.SelectedIndex = 0;
               

                }
                catch { }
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

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
