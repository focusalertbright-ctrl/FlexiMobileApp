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
    public partial class frm_custommastervoucher : Form
    {
        ICommonFunctions icommon = new CommonFunctionClass();

        ISalesInvoiceTransactionSettings isalinvts = new SalesInvoiceTransactionSettingsClass();

        String fl_table_name = "";
        public frm_custommastervoucher(String colindex, String voucherindex, String filedval, String tablename)
        {
            InitializeComponent();

            lbl_colname.Text = colindex;

            lbl_filedname.Text = filedval;

            lbl_voucherindex.Text = voucherindex;

            fl_table_name = tablename;
        }

       

        private void frm_custommaster_Load(object sender, EventArgs e)
        {
           icommon.Loadcustomcombobox(dgv_custom);

           bool lodflg = icommon.GetTransactioncustomcombobox(lbl_colname.Text, lbl_voucherindex.Text, dgv_custom, fl_table_name);

           if (lodflg == false)
           {
               MessageBox.Show("Cannot be Load", "Manishee - Sales Invoice Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
               return;
           }
        }

        private void dgv_custom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {


            bool svflg = icommon.Insertcustomcomboboxvoucher(lbl_colname.Text, lbl_voucherindex.Text, dgv_custom, fl_table_name);

            if (svflg == true )
            {
                
                    MessageBox.Show("Saved", "Manishee - Sales Invoice Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                
            }

            else
            {
                MessageBox.Show("Not Saved", "Manishee - Sales Invoice Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
                
            
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            
        }

        private void dgv_custom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
