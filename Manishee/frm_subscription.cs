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
    public partial class frm_subscription : Form
    {
        String value = "";
        public frm_subscription(String text)
        {
            InitializeComponent();

            value = text;
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_subscription_Load(object sender, EventArgs e)
        {
            lbl_message.Text = "Your Subscription / Amc going to expired on " + value + "" + Environment.NewLine + "kindly contact manishee team for renewal" + Environment.NewLine + "Expired Date:" + value + "";
        }
    }
}
