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
    public partial class frm_choose_voucher : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();

        public frm_choose_voucher()
        {
            InitializeComponent();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            int vouchertype = 0;
            try
            {
                vouchertype = int.Parse(cmb_vouchertype.SelectedValue.ToString());
            }
            catch
            {
                vouchertype = 0;
            }

            if (vouchertype > 0)
            {

                int menuposition = icomon.GetMenuPosition(vouchertype);

                this.Hide();

                frm_salinv formnew = new frm_salinv(vouchertype);

                formnew.continrflg = 1;

                formnew.ShowDialog();

                this.Close();
            }
        }

        private void frm_choose_voucher_Load(object sender, EventArgs e)
        {
            icomon.LoadVoucherType(cmb_vouchertype);
        }
    }
}
