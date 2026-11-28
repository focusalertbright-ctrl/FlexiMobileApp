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
    public partial class frm_sales : Form
    {
        public frm_sales()
        {
            InitializeComponent();
        }

        bool notlastColumn = true;

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
        {


          

            int icolumn = dgv_sales.CurrentCell.ColumnIndex;
            int irow = dgv_sales.CurrentCell.RowIndex;
            int i = irow;
            if (keyData == Keys.Enter)
            {
                if (icolumn == dgv_sales.Columns.Count - 1)
                {
                    //dataGridView1.Rows.Add();
                    if (notlastColumn == true)
                    {

                       


                        dgv_sales.CurrentCell = dgv_sales.Rows[i].Cells[0];
                    }

                    try
                    {

                        dgv_sales.CurrentCell = dgv_sales[0, irow + 1];


                    }

                    catch(Exception e)
                    {

                    }
                }
                else
                {

                        dgv_sales.CurrentCell = dgv_sales[icolumn + 1, irow];

                   
                   
                }
                return true;
            }
            else
                if (keyData == Keys.Escape)
                {
                    this.Close();
                    return true;
                }
            //below is for escape key return
            return base.ProcessCmdKey(ref msg, keyData);
            //below is for enter key return 
          //  return base.ProcessCmdKey(ref msg, keyData);
           
        }


        private void dataGridView1_Click(object sender, EventArgs e)
        {



        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {


              // MessageBox.Show("Test");

            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dgv_sales_Enter(object sender, EventArgs e)
        {

          




        }

        private void dgv_sales_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
           
           

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }


      

        private void dgv_sales_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            
           
        }

        private void dgv_sales_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

           

            if (e.ColumnIndex==1)
            {



                if (dgv_sales.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null)
                {
                    dgv_sales.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "Test Product";
                }
                

            }
        }

        private void frm_sales_Load(object sender, EventArgs e)
        {

            dgv_sales.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_sales.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_sales.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_sales.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_sales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
