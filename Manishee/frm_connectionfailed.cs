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
    public partial class frm_connectionfailed : Form
    {

        String ipaddress = "";
        public frm_connectionfailed(String ip)
        {
            InitializeComponent();

            ipaddress = ip;

            lbl_name.Text = "Unable to connect server with " + ip + " !!!!!!!, pelase contact our technical team";
        }

        private void frm_connectionfailed_Load(object sender, EventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
