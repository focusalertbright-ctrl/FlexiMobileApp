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
    public partial class frm_Search : Form

    {
        public static frm_Search instance;
        public TextBox tb1;
        public String actsrch = "";
        ISaveFinancialYear isavf = new FinanceMasterClass();
        public frm_Search(int srchtype)
        {
            InitializeComponent();
            instance = this;

            txt_srchtype.Text = srchtype.ToString();
            
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                frm_financesearch.instance.fnamelaod.Text = txt_financyrname.Text.Trim();
                this.Close();

                return true;
            }
            return base.ProcessDialogKey(keyData);
        }


      
        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_financyrname_Enter(object sender, EventArgs e)
        {
            //isavf.GetMasterList(dgv_finance, "Fname", txt_financyrname.Text);
        }

        private void txt_financyrname_TextChanged(object sender, EventArgs e)
        {
            isavf.GetMasterList(dgv_finance, "FinancialYearName", txt_financyrname.Text,actsrch );
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_Search_Load(object sender, EventArgs e)
        {
            dgv_finance.ReadOnly = true;
            rbtn_both.Checked = true;
            isavf.GetMasterList(dgv_finance, "FinancialYearName", txt_financyrname.Text,actsrch );
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dgv_finance.ClearSelection();
        }

        private void frm_Search_Shown(object sender, EventArgs e)
        {

        }

        private void txt_financyrname_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down  )
            {
                dgv_finance.Focus();

                int ind = dgv_finance.Rows.Count-1;

                 //MessageBox.Show("" + ind);

                if (ind > 1)
                {
                    dgv_finance.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_finance.Rows[0].Selected = true;
                }


            }
        }

        private void txt_fincode_TextChanged(object sender, EventArgs e)
        {
            isavf.GetMasterList(dgv_finance, "FinancialYear", txt_fincode.Text,actsrch );
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
        }

        private void txt_fincode_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_finance.Focus();

                int ind = dgv_finance.Rows.Count - 1;

                //MessageBox.Show("" + ind);


               //if( (dgv_finance.Rows[ind].Cells[0].Value == DBNull.Value   ))

               //{
               //    dgv_finance.Rows[0].Selected = true;

               //}



                if (ind > 1)
                {
                    dgv_finance.Rows[1].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_finance.Rows[0].Selected = true;
                }

            }
        }


        private void SelectSearchItem()
        {

            String s = dgv_finance.CurrentRow.Cells[0].Value.ToString().Trim();
            

          


            String SrchVal = "";
            SrchVal = dgv_finance.CurrentRow.Cells[0].Value.ToString().Trim();
            frm_financesearch.instance.SearchDatagridview(0, SrchVal);

            
           

            

            this.Close();
        }

        private void dgv_finance_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode ==Keys .Enter )

           {

               //int i = dgv_finance.CurrentRow.Index;

               //MessageBox.Show("" + i);

                //int ind = dgv_finance.Rows.Count - 1;
                //if ((dgv_finance.Rows[ind].Cells[0].Value == DBNull.Value))
                //{
                //    dgv_finance.Rows[0].Selected = true;

                //}


               SelectSearchItem();

               
                
            }

            if (e.KeyCode == Keys.Down)
            {
                int ind = dgv_finance.Rows.Count - 1;


                if ((dgv_finance.Rows[ind].Cells[0].Value == DBNull.Value))
                {



                    int sind = dgv_finance.CurrentRow.Index;

                   // dgv_finance.Rows[sind - 1].Selected = true;

                    dgv_finance.CurrentCell = dgv_finance.Rows[sind -1].Cells[0];

                }

            }



        }

        private void dgv_finance_KeyPress(object sender, KeyPressEventArgs e)
        {
            


        }

        private void dgv_finance_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    int iColumn = dgv_finance.CurrentCell.ColumnIndex;
                    int iRow = dgv_finance.CurrentCell.RowIndex;

                  //  MessageBox.Show("" + iRow);

                    if (iColumn == dgv_finance.Columns.Count - 1)


                        dgv_finance.CurrentCell = dgv_finance[0, iRow + 1];

                    else
                        //  MessageBox.Show("g");
                        dgv_finance.CurrentCell = dgv_finance[iColumn + 1, iRow];
                }
            }
            catch { }
        }

        private void txt_financyrname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_fincode_KeyPress(object sender, KeyPressEventArgs e)
        {

            

            //int cnt = dgv_finance.Rows.Count - 1;

            //dgv_finance.Rows[0].Selected = true;

            
        }

        private void txt_fincode_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void rbtn_active_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_active .Checked ==true )
            {
                actsrch = "Active";
            }

            else if (rbtn_inactive .Checked ==true )
            {
                actsrch = "Inactive";
            }

            else if (rbtn_both.Checked == true)
            {
                actsrch = "Both";
            }


            txt_fincode.Text = "";
            txt_financyrname.Text = "";

            isavf.GetMasterList(dgv_finance, "FinancialYear", txt_financyrname.Text, actsrch);
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
           

        }

        private void rbtn_inactive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_active.Checked == true)
            {
                actsrch = "Active";
            }

            else if (rbtn_inactive.Checked == true)
            {
                actsrch = "Inactive";
            }

            else if (rbtn_both.Checked == true)
            {
                actsrch = "Both";
            }

            txt_fincode.Text = "";
            txt_financyrname.Text = "";

            isavf.GetMasterList(dgv_finance, "FinancialYear", txt_financyrname.Text, actsrch);
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

        }

        private void rbtn_both_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_active.Checked == true)
            {
                actsrch = "Active";
            }

            else if (rbtn_inactive.Checked == true)
            {
                actsrch = "Inactive";
            }

            else if (rbtn_both.Checked == true)
            {
                actsrch = "Both";
            }


            txt_fincode.Text = "";
            txt_financyrname.Text = "";

            isavf.GetMasterList(dgv_finance, "FinancialYear", txt_financyrname.Text, actsrch);
            this.dgv_finance.Columns["mid"].Visible = false;
            this.dgv_finance.Columns["seqid"].Visible = false;
            this.dgv_finance.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;

        }

        private void frm_Search_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dgv_finance_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectSearchItem();
        }
    }
}
