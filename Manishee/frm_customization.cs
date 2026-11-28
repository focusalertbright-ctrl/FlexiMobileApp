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
    public partial class frm_customization : Form
    {
        IUser iuser = new UserClass();
        public frm_customization()
        {
            InitializeComponent();
        }

        private void frm_customization_Load(object sender, EventArgs e)
        {
            try
            {
                String cvisiblechk = iuser.GetCustomization(tab_custom1);
                if (cvisiblechk == "Yes")
                {

                    tab_custom1.Text= "Custom";
                }

                else
                {
                    tab_custom1.Text = "";

                }

                String visiblchk = iuser.GetAttachmentCustomization(tab_attachments);
                if (visiblchk == "Yes")
                {
                    tab_attachments.Text = "Attachments";
                }
                else
                {
                    tab_attachments.Text = "";
                }

            }
            catch { }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
