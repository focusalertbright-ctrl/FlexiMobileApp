using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Manishee
{
    public partial class AccountSearch : Form

    {
        public static AccountSearch instance;
        public System.Windows.Forms.TextBox tb1;
        public String actsrch = "";
        String sview = "";
        String stable = "";

        ISaveFinancialYear isavf = new FinanceMasterClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        ICommonFunctions icomon = new CommonFunctionClass();
        private System.Windows.Forms.ComboBox othercmb;
        private System.Windows.Forms.TextBox strselect;

        String fdebitaccdef = "";
        // frm_accountsearch tabledetail = new frm_accountsearch();
        String active = "";
        
        int voucherfdflg = 0;

        public String cmbid = "";

        public String cmbText = "";

        public AccountSearch(int srchtype, System.Windows.Forms.ComboBox combo, System.Windows.Forms.TextBox move,String view,String table)
        {
            InitializeComponent();
            instance = this;

            othercmb = combo;


            strselect = move;

            sview = view;

            stable = table;
        

            txt_srchtype.Text = srchtype.ToString();


            
            


                if (srchtype == 0)
                {
                    txt_hint.Text = "Select Account To Search";
                }
                else txt_hint.Text = "Select Account to Move";
            
            
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                //frm_financesearch.instance.fnamelaod.Text = txt_name.Text.Trim();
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
            if (sview == "-1")
            {

                TransSearch("fname", txt_name);

               
            }
            else if (sview == "-2")
            {
                TransSearchProduct("fname", txt_name);
            }
            else
            {


                icomon.GetMasterList(dgv_search, "Name", txt_name.Text, actsrch, sview, stable);
                this.dgv_search.Columns["mid"].Visible = false;
                this.dgv_search.Columns["seqid"].Visible = false;
                this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();

            try
            {
                strselect.Text = "";
            }
            catch
            {

            }
        }

        private void frm_Search_Load(object sender, EventArgs e)
        {
            dgv_search.ReadOnly = true;
            rbtn_both.Checked = true;

            if ((sview == "-1") || (sview == "-2"))
            {
                rbtn_active.Checked = true;

                rbtn_inactive.Visible = false;

                rbtn_both.Visible = false;

                txt_hint.Visible = false;
            }


            if (sview == "-1")
            {

                TransSearch("fname", txt_name);

                
            }
            else if(sview == "-2")
            {
                TransSearchProduct("fname", txt_name);
            }
            else
            {
                icomon.GetMasterList(dgv_search, "Name", txt_name.Text, actsrch, sview, stable);
                this.dgv_search.Columns["mid"].Visible = false;
                this.dgv_search.Columns["seqid"].Visible = false;
                this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dgv_search.ClearSelection();
            }
            
        }

        private void frm_Search_Shown(object sender, EventArgs e)
        {
            try
            {


                dgv_search.Focus();

                dgv_search.Rows[0].Selected = true;

                txt_name.Focus();

                this.dgv_search.Columns["mid"].Visible = false;

                this.dgv_search.Columns["seqid"].Visible = false;

                this.dgv_search.Columns["grpid"].Visible = false;

                this.dgv_search.Columns["GrpChk"].Visible = false;

                this.dgv_search.Columns["AccType"].Visible = false;

                this.dgv_search.Columns["DefAcc"].Visible = false;

                this.dgv_search.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                this.dgv_search.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch
            {

            }

            try
            {
                this.dgv_search.Columns["fisgrp"].Visible = false;
            }
            catch
            {

            }

        }

        private void txt_financyrname_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down  )
            {
                dgv_search.Focus();

                int ind = dgv_search.Rows.Count-1;

               //  MessageBox.Show("" + ind);

                if (ind >= 0)
                {
                    dgv_search.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_search.Rows[0].Selected = true;
                }


            }
        }

        private void txt_fincode_TextChanged(object sender, EventArgs e)
        {
            if (sview == "-1")
            {

                TransSearch("fcode", txt_code);

                
            }
            else if (sview == "-2")
            {
                TransSearchProduct("fcode", txt_code);
            }
            else
            {
                icomon.GetMasterList(dgv_search, "Code", txt_code.Text, actsrch, sview, stable);
                this.dgv_search.Columns["mid"].Visible = false;
                this.dgv_search.Columns["seqid"].Visible = false;
                this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
        }

        private void txt_fincode_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                dgv_search.Focus();

                int ind = dgv_search.Rows.Count - 1;

                //MessageBox.Show("" + ind);


               //if( (dgv_finance.Rows[ind].Cells[0].Value == DBNull.Value   ))

               //{
               //    dgv_finance.Rows[0].Selected = true;

               //}



                if (ind >= 0)
                {
                    dgv_search.Rows[0].Selected = true;
                }

                else if (ind == 1)
                {
                    dgv_search.Rows[0].Selected = true;
                }

            }
        }


        private void SelectSearchItem()
        {

            //String s = dgv_finance.CurrentRow.Cells[0].Value.ToString().Trim();





            //String SrchVal = "";
            //SrchVal = dgv_finance.CurrentRow.Cells[0].Value.ToString().Trim();
            //frm_financesearch.instance.SearchDatagridview(0, SrchVal);

            
           

            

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


             //  SelectSearchItem();

               
                
            }

            if (e.KeyCode == Keys.Down)
            {
                int ind = dgv_search.Rows.Count - 1;


                if ((dgv_search.Rows[ind].Cells[0].Value == DBNull.Value))
                {



                    int sind = dgv_search.CurrentRow.Index;

                   // dgv_finance.Rows[sind - 1].Selected = true;

                    dgv_search.CurrentCell = dgv_search.Rows[sind -1].Cells[0];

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
                    int iColumn = dgv_search.CurrentCell.ColumnIndex;
                    int iRow = dgv_search.CurrentCell.RowIndex;

                    try
                    {

                        if (iColumn == dgv_search.Columns.Count - 1)


                            dgv_search.CurrentCell = dgv_search[0, iRow + 1];

                        else
                            //  MessageBox.Show("g");
                            dgv_search.CurrentCell = dgv_search[iColumn + 1, iRow];

                    }

                    catch { }

                    //String mid = dgv_search.Rows[iRow].Cells["mid"].Value.ToString().Trim();

                    //if((mid!="") && (mid!="0") && (mid!="-1"))
                    //{
                    //    this.Close();
                    //    frm_accountsearch.instance.Commid.SelectedValue = mid;
                        
                    //}

                    SelectAccount();
                    

                }
            }
            catch { }
        }

        private void SelectAccount()
        {
            int iRow = dgv_search.CurrentCell.RowIndex;
            String mid = dgv_search.Rows[iRow].Cells["mid"].Value.ToString().Trim();

            if (txt_srchtype.Text == "0")
            {

                if ((mid != "") && (mid != "0") && (mid != "-1"))
                {

                    cmbid = mid;

                    if(txt_hint.Text== "name")
                    {
                        cmbText = dgv_search.Rows[iRow].Cells["Name"].Value.ToString().Trim();
                    }
                    else
                    {
                        cmbText = dgv_search.Rows[iRow].Cells["Code"].Value.ToString().Trim();
                    }
                    

                    othercmb.SelectedValue = mid;
                    
                
                                        
                 //  frm_accountsearch.instance.Commid.SelectedValue = mid;
                   this.Close();

                }
            }

            else
            {

                String chkseqid = "";
                String chkmid = "";
                String selstring = "";
                String name = "";
                String chkAcctype = "";
                String chkgrp = "";
                String grpid = "";
                             
                chkseqid = dgv_search.Rows[iRow].Cells["Seqid"].Value.ToString();
                chkmid = dgv_search.Rows[iRow].Cells["mid"].Value.ToString();
                name = dgv_search.Rows[iRow].Cells["Name"].Value.ToString();
                chkAcctype = dgv_search.Rows[iRow].Cells["AccType"].Value.ToString();
                chkgrp = dgv_search.Rows[iRow].Cells["GrpChk"].Value.ToString();
                grpid = dgv_search.Rows[iRow].Cells["grpid"].Value.ToString();
                selstring = "Seqid=" + chkseqid + ",,Mid=" + chkmid + ",,Type=" + chkAcctype + ",,Grp=" + chkgrp + ",,Grpid=" + grpid + ",,";

                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Move Selected Accounts On " + name + " ?", "Manishee - Financial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {

                   // frm_accountsearch frm = new frm_accountsearch();

                   // frm.selectmoveacc = selstring;
                    this.Close();

                    strselect.Text= selstring;

                   // frm_accountsearch.instance.selectmoveacc = selstring;
                    

                }
                
             
            }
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

            if (actsrch == "Both")
            {
                active = "0,1";
            }
            else if (actsrch == "Active")
            {
                active = "1";
            }
            else
            {
                active = "0";
            }


            txt_code.Text = "";
            txt_name.Text = "";


            if (sview == "-1")
            {

                TransSearch("fname", txt_name);
            }
            else if (sview == "-2")
            {
                TransSearchProduct("fname", txt_name);
            }
            else
            {
                icomon.GetMasterList(dgv_search, "Name", txt_name.Text, actsrch, sview, stable);
                this.dgv_search.Columns["mid"].Visible = false;
                this.dgv_search.Columns["seqid"].Visible = false;
                this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            try
            {

                this.dgv_search.Rows[0].Selected = true;
            }

            catch
            {

            }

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

            if (actsrch == "Both")
            {
                active = "0,1";
            }
            else if (actsrch == "Active")
            {
                active = "1";
            }
            else
            {
                active = "0";
            }

            txt_code.Text = "";
            txt_name.Text = "";


            if (sview == "-1")
            {

                TransSearch("fname", txt_name);
            }
            else if (sview == "-2")
            {
                TransSearchProduct("fname", txt_name);
            }
            else
            {


                icomon.GetMasterList(dgv_search, "Name", txt_name.Text, actsrch, sview, stable);
                this.dgv_search.Columns["mid"].Visible = false;
                this.dgv_search.Columns["seqid"].Visible = false;
                this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
            
            try
            {

                this.dgv_search.Rows[0].Selected = true;
            }

            catch
            {

            }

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


            if (actsrch == "Both")
            {
                active = "0,1";
            }
            else if (actsrch == "Active")
            {
                active = "1";
            }
            else
            {
                active = "0";
            }


            txt_code.Text = "";
            txt_name.Text = "";


            if (sview == "-1")
            {

                TransSearch("fname", txt_name);
            }
            else if (sview == "-2")
            {
                TransSearchProduct("fname", txt_name);
            }
            else
            {
                try
                {
                    icomon.GetMasterList(dgv_search, "Name", txt_name.Text, actsrch, sview, stable);
                    this.dgv_search.Columns["mid"].Visible = false;
                    this.dgv_search.Columns["seqid"].Visible = false;
                    this.dgv_search.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                }
                catch
                {

                }
            }
            try
            {

                this.dgv_search.Rows[0].Selected = true;
            }

            catch
            {

            }

        }

        private void frm_Search_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dgv_finance_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //SelectSearchItem();
        }

        private void dgv_search_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //int iRow = dgv_search.CurrentCell.RowIndex;
            //String mid = dgv_search.Rows[iRow].Cells["mid"].Value.ToString().Trim();

            //if ((mid != "") && (mid != "0") && (mid != "-1"))
            //{
            //    this.Close();
            //    frm_accountsearch.instance.Commid.SelectedValue = mid;

            //}

            SelectAccount();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
                       
           
            SelectAccount();
        }


        public void TransSearch(String Nc, System.Windows.Forms.TextBox txt_box)
        {
            fdebitaccdef = stable;

            int[] numbers = fdebitaccdef.Split(',')
                     .Select(int.Parse)
                     .ToArray();

            voucherfdflg = numbers[0];

            fdebitaccdef = numbers[1].ToString();

            if (voucherfdflg == 19)
            {
                if (fdebitaccdef == "0")
                {
                    icomon.LoadChainGroupFordgvCmbPRPCLike(dgv_search, "flview_accountmaster", "fl_customermaster", Nc, txt_box.Text, active, "CustomerSearch", txt_hint);
                }
            }
            else
            {
                if (fdebitaccdef == "0")
                {
                    icomon.LoadaccountmasterLike(dgv_search, Nc, txt_box.Text, active, "CustomerSearch", txt_hint);
                }
                else
                {
                    icomon.LoadChainGroupLike(dgv_search, fdebitaccdef, "flview_accountmaster", "fl_customermaster", Nc, txt_box.Text, active,"CustomerSearch", txt_hint);
                }
            }
        }


        public void TransSearchProduct(String Nc, System.Windows.Forms.TextBox txt_box)
        {
            icomon.LoadmasterForDgvCmbLike(dgv_search, Nc, txt_box.Text, active, "ProductSearch",txt_hint);
        }

    }
}
