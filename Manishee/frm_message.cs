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
    public partial class frm_message : Form
    {
        public frm_message(String msg)
        {
            InitializeComponent();

            lbl_message.Text = msg;
        }

        private void btn_testconnection_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_message_Load(object sender, EventArgs e)
        {

        }
    }
}
