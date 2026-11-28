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
    public partial class frm_custommaster : Form
    {
        ICommonFunctions icommon = new CommonFunctionClass();
        public frm_custommaster(String colindex,String masterindex,String filedval)
        {
            InitializeComponent();

            lbl_colname.Text = colindex;

            lbl_filedname.Text = filedval;

            lbl_masterindex.Text = masterindex;
        }

       

        private void frm_custommaster_Load(object sender, EventArgs e)
        {
            //for (int i = 0; i <= 14; i++)
            //{

            //    var row = new DataGridViewRow();

            //    dgv_custom.Rows.Add(row);

            //    dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();

            //    dgv_custom.Rows[i].Cells[1].Value = "";

            //    dgv_custom.Rows[i].Cells[2].Value = "Normal";

            //    dgv_custom.Rows[i].Cells[3].Value = "";

            //}

            icommon.Loadcustomcombobox(dgv_custom);

           bool lodflg= icommon.Getcustomcombobox(lbl_colname.Text, lbl_masterindex.Text, dgv_custom);

           if (lodflg == false)
           {
               MessageBox.Show("Cannot be Load", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            
                
            bool svflg= icommon.Insertcustomcombobox(lbl_colname.Text, lbl_masterindex.Text, dgv_custom);

            if (svflg == true )
            {
                
                    MessageBox.Show("Saved", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                
            }

            else
            {
                MessageBox.Show("Not Saved", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
