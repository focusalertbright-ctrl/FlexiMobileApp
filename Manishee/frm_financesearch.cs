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
    public partial class frm_financesearch : Form
    {
        public static frm_financesearch instance;
        public TextBox fnamelaod;
        public DataGridView searchgrid;

       ISaveFinancialYear isavf = new FinanceMasterClass();
        public frm_financesearch()
        {
            InitializeComponent();

            instance=this;

            fnamelaod = txt_financyrname;

          //  tb1 = cmbtxt_name;

            KeyPreview = true;

         


           // MessageBox.Show(value);

           // cmbtxt_name.Text = value;
            
            
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Financial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {



                    this.Close();

                    return true;

                }
            }
            return base.ProcessDialogKey(keyData);
        }
      
        

        private void frm_financesearch_Load(object sender, EventArgs e)
        {

            isavf.LoadMaster(dgv_finance);

            dgv_finance.ReadOnly = true;

            bool s =isavf.SaveZero();

           
          //  SearchDatagridview(0, value);
           
           

        }

        private static void EnsureVisibleRow(DataGridView view, int rowToShow)
        {
            if (rowToShow >= 0 && rowToShow < view.RowCount)
            {
                var countVisible = view.DisplayedRowCount(false);
                var firstVisible = view.FirstDisplayedScrollingRowIndex;
                if (rowToShow < firstVisible)
                {
                    view.FirstDisplayedScrollingRowIndex = rowToShow;
                }
                else if (rowToShow >= firstVisible + countVisible)
                {
                    view.FirstDisplayedScrollingRowIndex = rowToShow - countVisible + 1;
                }
            }
        }

        private void dgv_finance_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Down)
            {

                int ind = 0;

                ind = dgv_finance.CurrentRow.Index;

                int cnt = dgv_finance.Rows.Count - 1;



                if (cnt == ind)
                {
                    //dgv_finance.Rows[ind - 1].Selected = true;

                    dgv_finance.CurrentCell = dgv_finance.Rows[ind - 1].Cells[0];
                }

                EnsureVisibleRow(dgv_finance, ind + 1);
                
            }

            if (e.KeyCode == Keys.PageDown)
            {

               int currind = dgv_finance.CurrentRow.Index;

              // MessageBox.Show("" + currind);

               //int mind = (currind * 2);

               //EnsureVisibleRow(dgv_finance, mind);

               //MessageBox.Show("" + mind);

               
              dgv_finance.CurrentCell = dgv_finance.Rows[currind-1].Cells[0];

              dgv_finance.FirstDisplayedScrollingRowIndex = currind-1;

          

         
            }

          



            if (e.KeyCode == Keys.Home )
            {
                //EnsureVisibleRow(dgv_finance, 0);
               // dgv_finance.Rows[0].Selected = true;


                dgv_finance.CurrentCell = dgv_finance.Rows[0].Cells[0];
                EnsureVisibleRow(dgv_finance, 0);

                int x = dgv_finance.CurrentRow.Index;

               // MessageBox.Show("" + x);

            }

            if (e.KeyCode == Keys.End )
            {
                int cnt = dgv_finance.Rows.Count - 1;

                dgv_finance.CurrentCell = dgv_finance.Rows[cnt -1].Cells[0];

                EnsureVisibleRow(dgv_finance, cnt);
                               

            }

          
              
                //int currind = dgv_finance.CurrentRow.Index;

                ////MessageBox.Show("" + currind);

                //String mid = "";
               

                //mid = dgv_finance.Rows[currind].Cells["mid"].Value.ToString();

                

                //frm_financialyear ffrm = new frm_financialyear(mid);

                //ffrm.StartPosition = FormStartPosition.Manual;

                //ffrm.Top = 70;

                //ffrm.Left = 155;

                //ffrm.ShowDialog();

           


        }
            

        private void btn_add_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";
            frm_financialyear sfrm = new frm_financialyear(mid,seqid);
            sfrm.StartPosition = FormStartPosition.Manual;
            sfrm.Left = 155;
            sfrm.Top = 70;
            //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            sfrm.ShowDialog();

            if (txt_financyrname.Text != "")
            {
               // MessageBox.Show(txt_financyrname .Text );
                isavf.LoadMaster(dgv_finance);

                SearchDatagridview(0, txt_financyrname.Text);
            }
            txt_financyrname.Text = "";
            dgv_finance.Focus();
        }

        private void frm_financesearch_Shown(object sender, EventArgs e)
        {
            dgv_finance.Focus();

            dgv_finance.Rows[0].Selected = true;

            this.dgv_finance.Columns["mid"].Visible = false;

            this.dgv_finance.Columns["seqid"].Visible = false;

            txt_financyrname.Focus();

            foreach (DataGridViewColumn column in dgv_finance.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool FindInGrid(string search)
        {
            bool results = false;

            foreach (DataGridViewRow row in dgv_finance.Rows)
            {
                if (row.DataBoundItem != null)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value.ToString().Contains(search))
                        {
                            dgv_finance.CurrentCell = cell;
                            dgv_finance.FirstDisplayedScrollingRowIndex = cell.RowIndex;
                            results = true;
                            break;
                        }

                        if (results == true)
                            break;
                    }
                    if (results == true)
                        break;
                }
            }

            return results;
        }


        public void SearchDatagridview(int cellind,String SearchText)
        {

            try
            {

              

              //  dgv_finance.ClearSelection();
                string strSearch = SearchText ;
                int iIndex = -1;
                int iFirstFoundRow = -1;
                bool bFound = false;

                

                if (strSearch != "")

                {
                    
                    
                    //dgv_finance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    

                    foreach (DataGridViewRow row in dgv_finance.Rows)
                    {

                       // MessageBox.Show(strSearch);

                        try
                        {
                           // MessageBox.Show(row.Cells[cellind].Value.ToString());


                          

                               // if ((row.Cells[cellind].Value.ToString().ToUpper()).IndexOf(strSearch) == 0 )
                                if ((row.Cells[cellind].Value.ToString().ToUpper()).Contains(strSearch.ToUpper()))
                                {

                                    

                                    iIndex = row.Index;

                                    if (iFirstFoundRow == -1)
                                    {
                                        iFirstFoundRow = iIndex;



                                    }


                                    //int h = dgv_finance.Rows.Count - 1;


                                  

                                  //   dgv_finance.Rows[iIndex].Selected = true;
                                    
                                     dgv_finance.FirstDisplayedScrollingRowIndex = iIndex;
                                    dgv_finance.CurrentCell = dgv_finance.Rows[iIndex].Cells[0];
                                    
                                    bFound = true;

                                    

                                    return;

                                }


                            }


                        

                        catch (Exception E)
                        {
                            //MessageBox.Show("sssss" + E);
                        }


                    }

                   

                    if (bFound == false)
                    {
                       // dgv_finance.ClearSelection();
                       MessageBox.Show("Search Not Found", "Manishee - Financial Year");

                      
                    }

                    else
                    {


                        dgv_finance.FirstDisplayedScrollingRowIndex = iFirstFoundRow;

                      MessageBox.Show("Search Not Found", "Manishee - Financial Year");

                        
                    }


                    
                }

                
            }

            catch (Exception E)
            {
                MessageBox.Show("" + E);
            }


            }

        
        private void editform()
        {

            int currind = dgv_finance.CurrentRow.Index;
            String mid = "";
            String seqid = "";
            String fname = "";


            mid = dgv_finance.Rows[currind].Cells["mid"].Value.ToString();

            seqid  = dgv_finance.Rows[currind].Cells["seqid"].Value.ToString();

            fname = dgv_finance.Rows[currind].Cells["FinancialYearName"].Value.ToString();


            int disind = dgv_finance.FirstDisplayedScrollingRowIndex;

            

            frm_financialyear ffrm = new frm_financialyear(mid,seqid);

            ffrm.StartPosition = FormStartPosition.Manual;

            ffrm.Top = 70;

            ffrm.Left = 155;

            ffrm.ShowDialog();

            isavf.LoadMaster(dgv_finance);

            frm_financesearch.instance.SearchDatagridview(0, txt_financyrname .Text);

            txt_financyrname.Text = "";

            dgv_finance.Focus();



        }

        private void btn_edit_Click(object sender, EventArgs e)
        {

          
            editform();

            try
            {
                dgv_finance.FirstDisplayedScrollingRowIndex = 69;
            }
            catch
            {

            }

        }

        private void txt_financyrname_KeyPress(object sender, KeyPressEventArgs e)
        {
           if (e.KeyChar == (char)Keys.Enter)
           {
                if (txt_financyrname.Text != "")
                {
                    txt_fincode.Text = "";

                    SearchDatagridview(0, txt_financyrname.Text);

                 

                    //  txt_fincode.Focus();

                }

            }

           
        }

        private void txt_financyrname_KeyUp(object sender, KeyEventArgs e)
        {
             if (e.KeyCode == Keys.Down  )
            {
            //    dgv_finance.Focus();

            //    int ind = dgv_finance.Rows.Count-1;

            //     //MessageBox.Show("" + ind);

            //    if (ind > 1)
            //    {
            //        dgv_finance.Rows[0].Selected = true;
            //    }

            //    else if (ind == 1)
            //    {
            //        dgv_finance.Rows[0].Selected = true;
            //    }


                dgv_finance.Focus();


           }


               
        }

        private void txt_fincode_KeyUp(object sender, KeyEventArgs e)
        {
             if (e.KeyCode == Keys.Down  )
            {
                //dgv_finance.Focus();

                //int ind = dgv_finance.Rows.Count-1;

                // //MessageBox.Show("" + ind);

                //if (ind > 1)
                //{
                //    dgv_finance.Rows[0].Selected = true;
                //}

                //else if (ind == 1)
                //{
                //    dgv_finance.Rows[0].Selected = true;
                //}

                dgv_finance.Focus();

            }
        }

        private void chk_active_CheckedChanged(object sender, EventArgs e)
        {
            //isavf.GetMasterList(cmb_srchname,"fname");
           
        }

        private void cmb_srchname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public Int32 AutoCompleteMinLength { get; set; }
        private void cmb_srchname_TextChanged(object sender, EventArgs e)
        {
           // MessageBox.Show(cmb_srchname.Text);


          //  isavf.GetMasterList(cmb_srchname, "fname", cmb_srchname.Text);
        }

        private void cmb_srchname_KeyPress(object sender, KeyPressEventArgs e)
        {
           // cmb_srchname.DroppedDown = true;
            //return;

            //cmb_srchname.DroppedDown = false;
        }

        private void txt_financyrname_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void cmb_srchname_KeyDown(object sender, KeyEventArgs e)

        {

           



            //if (e.KeyCode == Keys .Enter ) 
            //{


                
            //    if (cmb_srchname.SelectedIndex == cmb_srchname.Items.Count - 1)


            //    {
            //       MessageBox.Show("in");
                
            //        cmb_srchname.SelectedIndex = 0;
            //        return;
            //    }

            //    if (cmb_srchname.SelectedIndex >= 0 & cmb_srchname.SelectedIndex < cmb_srchname.Items.Count - 1)
            //    {
            //        MessageBox.Show("in1");

            //        cmb_srchname.SelectedIndex = cmb_srchname.SelectedIndex;
            //    }

               

            //    int ind = 0;

            //    ind = cmb_srchname.SelectedIndex;

            //    MessageBox.Show("" + ind);

            //    txt_fincode.Focus();



            //}

           
           


        }

        private void grp_search_Enter(object sender, EventArgs e)
        {

        }

        private void cmb_button_sales_ac_Click(object sender, EventArgs e)
        {
             dgv_finance.Rows[0].Selected = true;


             dgv_finance.FirstDisplayedScrollingRowIndex = 0;

            txt_financyrname.Text = "";

            txt_fincode.Text = "";

            frm_Search sfrm = new frm_Search(0);

            sfrm.StartPosition = FormStartPosition.Manual;
            sfrm.Left = 155;
            sfrm.Top = 70;

            sfrm.ShowDialog();

            dgv_finance.Select();

           
        }

        private void dgv_finance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbtxt_name_Leave(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void chk_detail_Click(object sender, EventArgs e)
        {
          //  MessageBox.Show("s");
        }

        private void txt_fincode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
            if (txt_fincode.Text != "")
            {

                txt_financyrname.Text = "";

                SearchDatagridview(1, txt_fincode.Text);


                //  txt_financyrname.Focus();

            }

        }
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

                    editform();
                }
            }
            catch { }
        }

        private void dgv_finance_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void lbl_code_Click(object sender, EventArgs e)
        {
        
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           


           


        }

        private void dgv_finance_Scroll(object sender, ScrollEventArgs e)
        {
            //int s = dgv_finance.FirstDisplayedScrollingRowIndex;

            //MessageBox.Show("" + s);

           // dgv_finance.CurrentCell = dgv_finance.Rows[s].Cells[0];

          

        }

        private void frm_financesearch_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.Alt && e.KeyCode == Keys.Q)
            //{
            //    txt_financyrname.Focus();

            //}
        }

        private void frm_financesearch_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        private void txt_financyrname_Leave(object sender, EventArgs e)
        {
            
        }

        private void txt_fincode_Leave(object sender, EventArgs e)
        {
            
        }

        private void dgv_finance_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            editform();
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

     
        




 
    }
}
