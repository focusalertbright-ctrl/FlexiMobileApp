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
    public partial class frm_Description : Form
    {
        public String desctext = "";
        public int descflg = 0;
        String descvalue = "";
        public frm_Description(String fromdesc)
        {
            InitializeComponent();

            descvalue = fromdesc;
        }

        private void frm_Description_Load(object sender, EventArgs e)
        {
            txt_name.Text = descvalue;
        }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            desctext = txt_name.Text.Trim();

            descflg = 1;

            this.Close();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
