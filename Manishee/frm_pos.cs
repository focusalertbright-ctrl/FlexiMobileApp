using Microsoft.Office.Interop.Excel;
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
    public partial class frm_pos : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";
        public frm_pos()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_units_Click(object sender, EventArgs e)
        {

        }

        private void pnl_customer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lbl_barcode_Click(object sender, EventArgs e)
        {

        }

        private void frm_pos_Load(object sender, EventArgs e)
        {
            frm_salesinvoice_transactionsettings Transset = new frm_salesinvoice_transactionsettings(4101, 1);

            Transset.StartPosition = FormStartPosition.Manual;
            Transset.Left = 100;
            Transset.Top = 70;


            Transset.ShowDialog();

            int r_value = Transset.r_value;
            if (r_value == 0)
            {
                

                this.Close();
            }
            else
            {
                icomon.GetString(transaction_salesinvoicesettings, 4101, "fdgvcount");
            }
        }
    }
}
