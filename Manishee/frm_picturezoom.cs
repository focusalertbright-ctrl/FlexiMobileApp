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
    public partial class frm_picturezoom : Form
    {
        public frm_picturezoom(PictureBox pic)
        {
            InitializeComponent();

            pic_zoom.Image = pic.Image;

            pic_zoom.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void frm_picturezoom_Load(object sender, EventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
