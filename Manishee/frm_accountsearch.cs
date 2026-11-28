using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading;
using System.Globalization;

namespace Manishee
{
    public partial class frm_accountsearch : Form
    {
        public static frm_accountsearch instance;
        public TextBox fnamelaod;
        public ComboBox  Commid;
        public String selectmoveacc = "";
        public DataGridView searchgrid;
        int lastseq = 0;
        int totselectcnt = 0;
        int ssmid = 0;
        int ssseqid = 0;
        int sstype = 0;
        int ssgrpid = -1;
        int getgrpchk = 0;
        int getmid = 0;
        int getseqid = 0;
        int gettype = 0;
        public String Midnotequal = "";
        public String Midequal = "";
        public String transmid = "";
        public String transseqid = "";
        public String transgrpid = "";
        public String transuser = "";
        public String transaddtype = "";
        public String transDefaultacc = "";
        public String transfrmtree = "";
        public String transacctype = "";
        public int acctype = 0;

       


        public TreeNode previousSelectedNode = null;
       ISaveFinancialYear isavf = new FinanceMasterClass();
       ICommonFunctions icomon = new CommonFunctionClass();
       IAccountMaster iaccmas = new AccountMasterClass();
       Connection connget = new Connection();
       public SqlConnection con;
       DataTable _acountsTb = new DataTable();
       public SqlCommand cmd;
       SolidBrush greenBrush = new SolidBrush(Color.Yellow );

       public String master_table = "";
       public String master_tableheader = "";
       public String master_tablecustom = "";
       public String master_tableattach = "";
       public String master_view = "";
       public String master_viewchain = "";
       
       public String master_storeprocexistname = "";
       public String master_storeprocexistcode = "";
       public String master_mastersettings = "";
       public String master_masterproperty = "";
       public String master_search = "";
       public String master_groupview = "";

       private Form addform;

       //
       public String lbl_chk = "";
       //string nme = "";
       int flgdte = 0;
       int flgaddgrp = 0;
       int flgdtegrp = 0;
       int flgmove = 0;
       //string dtewd = "";
       int flgdsrch = 0;
       int flgadfld = 0;
       //

       GetRegistryValues getreg = new GetRegistryValues();
       ILicensedetails ilcen = new LicensedetailsClass();

       String rate_mastertable = "fl_ratemaster";
       String unit_convtable = "fl_unitconversion";

        public String cmbvarflg = "";
    
       public frm_accountsearch(String masterindex,Form form)
        {
            InitializeComponent();

            instance=this;

            KeyPreview = true;

            txt_masterindex.Text = masterindex;

          //  fnamelaod = txt_name;

          //  tb1 = cmbtxt_name;

            addform = form;

            Commid = cmb_name;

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

            //
            if (frm_main.instance.usrid == "1")
            {
                flgdte = 1;
                flgaddgrp = 1;
                flgdtegrp = 1;
                flgmove = 1;
                flgadfld = 1;
            }
            else
            {


                //foreach (Control c in grp_action.Controls)
                //{


                string bn = "";

                string rights = "";
                rights = lbl_chk;

                string[] separators = { "," };
                String[] strlist = rights.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                int a = strlist.Count();


                //if (c.GetType() == typeof(Button))
                //{
                for (int i = 0; i < a; i++)
                {
                    //var parts = c.Name.Split('_');
                    //nme = string.Join("_", parts.Skip(1));


                    //if (nme == "delete")
                    //{
                    if (strlist[i] == "delete")
                    {
                        flgdte = 1;
                    }
                    //}
                    //if (nme == "addgrp")
                    //{
                    if (strlist[i] == "addgrp")
                    {
                        flgaddgrp = 1;

                    }


                    //}
                    //if (nme == "delgrp")
                    //{
                    //dtewd = nme;
                    if (strlist[i] == "delgrp")
                    {
                        flgdtegrp = 1;
                    }

                    //}
                    //if (nme == "move")
                    //{
                    if (strlist[i] == "move")
                    {
                        flgmove = 1;

                    }

                    //}

                    if (strlist[i] == "customize")
                    {
                        flgadfld = 1;

                    }


                }

                //}


                //}
            }

            try
            {

              String  user = frm_main.instance.usrid;

                if (user =="1")
                {
                    btn_customize.Visible = true;


                }
                else btn_customize.Enabled = false ;
            }
            catch { }
           

                icomon.LoadmasterByName(cmb_name,master_view);
      
                icomon.LoadmasterByCode(cmb_code,master_view);

                try
                {

                    tree_accounts.DrawMode = TreeViewDrawMode.OwnerDrawText;

                }
                catch { }

                icomon.LoadMaster(dgv_tree, master_view, master_table);
            

          //  dgv_tree.ReadOnly = true;

           

            bool s =iaccmas.SaveZero();

            icomon.LoadTree(tree_accounts,"" + master_table +"");

            icomon.SetDGVGroupBold(dgv_tree);

            tree_accounts.CollapseAll();

            int fset1 = 0;

            fset1 = icomon.GetMasterCustomFieldInteger("fset1", master_mastersettings);

            if (fset1 !=0)
            {

                try
                {

                    tree_accounts.SelectedNode = tree_accounts.Nodes.Find(fset1.ToString(), true)[0];
                }
                catch { }

            }


            //try
            //{

            //    foreach (DataGridViewRow row in dgv_tree.Rows)
            //    {
            //        String currrow = "";
            //        currrow = row.Cells["GrpChk"].Value.ToString();

            //        if (currrow == "1")
            //        {

            //            row.DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            //        }

            //        //More code here
            //    }


            //}

            //catch (Exception E)
            //{
            //}

            //try
            //{

            //    con = connget.Getcompanyconnection();

            //    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

            //    SqlDataAdapter da = new SqlDataAdapter("select * from fl_customermaster order by fseqid asc", con);

            //    da.Fill(_acountsTb);

            //    con.Close();
                

            //}

            //catch (Exception E)
            //{
            //    con.Close();
                                

            //}

            //PopulateTreeView(-1, null);

            //tree_accounts.ExpandAll();

          //  SearchDatagridview(0, value);


           
           

        }

        private void PopulateTreeView(int parentId, TreeNode parentNode)
        {

            TreeNode childNode;
            String  isgrp = "";

            foreach (DataRow dr in _acountsTb.Select("fgrpid=" + parentId))
            {
                TreeNode t = new TreeNode();
                t.Text = dr["fname"].ToString();
                t.Name = dr["fmasterid"].ToString();
                t.Tag = _acountsTb.Rows.IndexOf(dr);
                isgrp = dr["fIsGrp"].ToString();
                if (parentNode == null)
                {
                    tree_accounts.Nodes.Add(t);
                    childNode = t;

                    if(isgrp =="1")
                    {
                        t.ImageIndex = 0;
                        t.SelectedImageIndex = 0;
                    }
                                      
                }
                else
                {
                    parentNode.Nodes.Add(t);
                    childNode = t;
                    if (isgrp == "1")
                    {
                        t.ImageIndex = 0;
                        t.SelectedImageIndex = 0;
                    }
                  
                }
                PopulateTreeView(Convert.ToInt32(dr["fmasterid"].ToString()), childNode);
            }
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

                ind = dgv_tree.CurrentRow.Index;

                int cnt = dgv_tree.Rows.Count - 1;



                if (cnt == ind)
                {
                    //dgv_finance.Rows[ind - 1].Selected = true;

                    try
                    {

                        dgv_tree.CurrentCell = dgv_tree.Rows[ind - 1].Cells[0];
                    }

                    catch (Exception E)
                    {
                    }
                }

                EnsureVisibleRow(dgv_tree, ind + 1);
                
            }

            if (e.KeyCode == Keys.PageDown)
            {

               int currind = dgv_tree.CurrentRow.Index;

              // MessageBox.Show("" + currind);

               //int mind = (currind * 2);

               //EnsureVisibleRow(dgv_finance, mind);

               //MessageBox.Show("" + mind);

               
              dgv_tree.CurrentCell = dgv_tree.Rows[currind-1].Cells[0];

              dgv_tree.FirstDisplayedScrollingRowIndex = currind-1;

          

         
            }

          



            if (e.KeyCode == Keys.Home )
            {
                //EnsureVisibleRow(dgv_finance, 0);
               // dgv_finance.Rows[0].Selected = true;


                dgv_tree.CurrentCell = dgv_tree.Rows[0].Cells[0];
                EnsureVisibleRow(dgv_tree, 0);

                int x = dgv_tree.CurrentRow.Index;

               // MessageBox.Show("" + x);

            }

            if (e.KeyCode == Keys.End )
            {
                int cnt = dgv_tree.Rows.Count - 1;

                dgv_tree.CurrentCell = dgv_tree.Rows[cnt -1].Cells[0];

                EnsureVisibleRow(dgv_tree, cnt);
                               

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

                 
            
            transmid = "";
            transseqid = "";
            transgrpid = "";
            transuser = frm_main.instance.usrid;
            transaddtype="1";
            transDefaultacc ="0";
            transfrmtree = "1";
            transacctype ="";
            acctype = 0;


            try
            {
                transgrpid = tree_accounts.SelectedNode.Name;
            }
            catch (Exception E)
            {
                transgrpid = "";
            }

            

            try
            {

                acctype = icomon.GetAccountTypeUsingID(transgrpid,master_table);
                transacctype = acctype .ToString ();
            }
            catch { }




            // frm_account_master sfrm = new frm_account_master(mid, seqid, grpid, acctype.ToString(), "1", "0", "1", user);
            //   sfrm.ShowDialog();




            //2026
            Type formType = addform.GetType();

            addform = (Form)Activator.CreateInstance(formType);
            //2026


            addform.ShowDialog();

                
                
            

            //sfrm.StartPosition = FormStartPosition.Manual;
            //sfrm.Left = 170;
            //sfrm.Top = 70;
            //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
           

            //if (txt_name.Text != "")
            //{
            //   // MessageBox.Show(txt_financyrname .Text );
            //    isavf.LoadMaster(dgv_tree);

            //    SearchDatagridview(0, txt_name.Text);
            //}
            //txt_name.Text = "";
            //dgv_tree.Focus();



            int loadchk = icomon.LoadMasterGroup(dgv_tree, transgrpid,master_view, master_table);
            icomon.SetDGVGroupBold(dgv_tree);

            if (loadchk == 1)
            {
                dgv_tree.Rows[0].Selected = true;

            }

             icomon.LoadmasterByName(cmb_name,master_view);
             icomon.LoadmasterByCode(cmb_code,master_view);

            //try
            //{

            //    string val = cmb_code.SelectedValue.ToString();
            //}
            //catch { }
            

          // iaccmas.LoadTree(tree_accounts);

         //  iaccmas.LoadMaster(dgv_tree);

        //   icomon.SetDGVGroupBold(dgv_tree);

           


        }

        private void frm_financesearch_Shown(object sender, EventArgs e)
        {
            try
            {

                dgv_tree.Focus();

                try
                {

                    dgv_tree.Rows[0].Selected = true;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["mid"].Visible = false;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["seqid"].Visible = false;

                }
                catch { }

                try
                {
                    this.dgv_tree.Columns["grpid"].Visible = false;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["GrpChk"].Visible = false;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["AccType"].Visible = false;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["DefAcc"].Visible = false;
                }
                catch { }

                try
                {

                  
                    this.dgv_tree.Columns["Sel"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                catch { }

                try
                {
                    this.dgv_tree.Columns["Sel"].ReadOnly = false;

                    this.dgv_tree.Columns["Sel"].DisplayIndex = 0;
                }

                catch { }

                try
                {

                    this.dgv_tree.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                catch { }

                try
                {

                    this.dgv_tree.Columns["Code"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                catch { }
                // this.dgv_tree.Columns["Name"].Width = 200;

                cmb_name.Focus();

              //  tree_accounts.Visible = false;

                foreach (DataGridViewColumn column in dgv_tree.Columns)
                {
                    try
                    {

                        column.SortMode = DataGridViewColumnSortMode.NotSortable;
                        if (column.Name == "Sel")
                        {
                            column.ReadOnly = false;
                        }

                        else column.ReadOnly = true;
                    }
                    catch { }
                }

            }
            catch { }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool FindInGrid(string search)
        {
            bool results = false;

            foreach (DataGridViewRow row in dgv_tree.Rows)
            {
                if (row.DataBoundItem != null)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value.ToString().Contains(search))
                        {
                            dgv_tree.CurrentCell = cell;
                            dgv_tree.FirstDisplayedScrollingRowIndex = cell.RowIndex;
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

            String cellname = "";

            try
            {
                if (cellind ==0)
                {
                    cellname = "Name";
                }

                else
                {
                    cellname = "Code";
                }
              

              //  dgv_finance.ClearSelection();
                string strSearch = SearchText ;
                int iIndex = -1;
                int iFirstFoundRow = -1;
                bool bFound = false;

                

                if (strSearch != "")

                {
                    
                    
                    //dgv_finance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    

                    foreach (DataGridViewRow row in dgv_tree.Rows)
                    {

                       // MessageBox.Show(strSearch);

                        try
                        {
                           // MessageBox.Show(row.Cells[cellind].Value.ToString());


                          

                               // if ((row.Cells[cellind].Value.ToString().ToUpper()).IndexOf(strSearch) == 0 )
                                if ((row.Cells[cellname].Value.ToString().ToUpper()).Equals(strSearch.ToUpper()))
                                {

                                    

                                    iIndex = row.Index;

                                    if (iFirstFoundRow == -1)
                                    {
                                        iFirstFoundRow = iIndex;



                                    }


                                    //int h = dgv_finance.Rows.Count - 1;


                                  

                                  //   dgv_finance.Rows[iIndex].Selected = true;
                                    
                                     dgv_tree.FirstDisplayedScrollingRowIndex = iIndex;
                                    dgv_tree.CurrentCell = dgv_tree.Rows[iIndex].Cells[0];
                                    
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
                    //  MessageBox.Show("Search Not Found", "Manishee - Financial Year");

                      
                    }

                    else
                    {


                        dgv_tree.FirstDisplayedScrollingRowIndex = iFirstFoundRow;

                    //  MessageBox.Show("Search Not Found", "Manishee - Financial Year");

                        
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
            int currind = 0;
            try
            {

                currind = dgv_tree.CurrentRow.Index;
            }

            catch (Exception E)
            {
                MessageBox.Show("Select Account");
                return;
            }
           
            
            transmid = "";
            transseqid = "";
            String Grpchk = "";
            String grpflg = "";
            transgrpid = "";
            transacctype = "";
            transDefaultacc = "";
            transuser = "";
            transfrmtree = "1";
            transaddtype = "";

            


            try
            {

                transmid = dgv_tree.Rows[currind].Cells["mid"].Value.ToString();
            }
            catch { }

            try
            {

                transseqid = dgv_tree.Rows[currind].Cells["seqid"].Value.ToString();
            }
            catch { }

            try
            {

                Grpchk = dgv_tree.Rows[currind].Cells["GrpChk"].Value.ToString();

            }
            catch { }

            try
            {

                transgrpid = dgv_tree.Rows[currind].Cells["Grpid"].Value.ToString();
            }
            catch { }

            try
            {

                transacctype = dgv_tree.Rows[currind].Cells["AccType"].Value.ToString();
            }
            catch { }

            try
            {

                transDefaultacc = dgv_tree.Rows[currind].Cells["DefAcc"].Value.ToString();

            }
            catch { }

            

           if (Grpchk =="0")
           {
               transaddtype = "1";

           }

           else
           {
               transaddtype = "0";

           }

           try
           {

               transuser = frm_main.instance.usrid;
           }
           catch { }


            //int disind = dgv_tree.FirstDisplayedScrollingRowIndex;

           try
           {





                //  frm_account_master ffrm = new frm_account_master();

                //2026
                Type formType = addform.GetType();

                addform = (Form)Activator.CreateInstance(formType);
                //2026

                addform.StartPosition = FormStartPosition.Manual;

               addform.Top = 70;

               addform.Left = 155;

               addform.ShowDialog();

               

           }
           catch { }

            //isavf.LoadMaster(dgv_tree);

            //frm_financesearch.instance.SearchDatagridview(0, cmb_name .Text);

            //cmb_name.Text = "";

            //dgv_tree.Focus();

            ////icomon.LoadaccountmasterByName(cmb_name);
            ////icomon.LoadaccountmasterByCode(cmb_code);

            ////try
            ////{

            ////    cmb_name.SelectedValue = mid;

            ////}
            ////catch { }

           int indd = dgv_tree.FirstDisplayedScrollingRowIndex;

           int iddx = dgv_tree.CurrentRow.Index;

           treeafterselect();

           dgv_tree.FirstDisplayedScrollingRowIndex = indd;

           dgv_tree.CurrentCell = dgv_tree.Rows[iddx].Cells[0];


        }

        private void btn_edit_Click(object sender, EventArgs e)
        {


            try
            {

                editform();

            }
            catch { }

            //dgv_tree.FirstDisplayedScrollingRowIndex = 69;

        }

        private void txt_financyrname_KeyPress(object sender, KeyPressEventArgs e)
        {
           if (e.KeyChar == (char)Keys.Enter)
           {
                if (cmb_name.Text != "")
                {
                    cmb_code.Text = "";

                    try
                    {

                        SearchDatagridview(0, cmb_name.Text);

                    }
                    catch { }

                 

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


                dgv_tree.Focus();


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

                dgv_tree.Focus();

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
            try
            {

                dgv_tree.Rows[0].Selected = true;
            }
            catch { }

            try
            {
                dgv_tree.FirstDisplayedScrollingRowIndex = 0;
            }
            catch { }

            cmb_name.Text = "";

            cmb_code.Text = "";

            try
            {

                

                AccountSearch sfrm = new AccountSearch(0,cmb_name,txt_movesearch,master_view,master_table);

                sfrm.StartPosition = FormStartPosition.Manual;
                sfrm.Left = 155;
                sfrm.Top = 70;

                sfrm.ShowDialog();

                dgv_tree.Select();
            }
            catch { }

           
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
            if (cmb_code.Text != "")
            {

                cmb_name.Text = "";

                try
                {

                    SearchDatagridview(1, cmb_code.Text);

                }
                catch { }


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
                    int iColumn = dgv_tree.CurrentCell.ColumnIndex;
                    int iRow = dgv_tree.CurrentCell.RowIndex;

                   

                    if (iColumn == dgv_tree.Columns.Count - 1)


                        dgv_tree.CurrentCell = dgv_tree[0, iRow + 1];

                    else
                        //  MessageBox.Show("g");
                        dgv_tree.CurrentCell = dgv_tree[iColumn + 1, iRow];



                    GetGroup();


                   // editform();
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


            //editform();
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            int currind = 0;
            String mid = "";
            String prevmid = "";

            String grpid = "";
            String name = "";
            String grpchk = "";
            String defacc = "";

            //
            if (flgdte == 0)
            {

                MessageBox.Show("You dont have rights to delete this Name", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            //

         try
         {
             currind = dgv_tree.CurrentRow.Index;
         }
         catch { }

         try
         {
             name = dgv_tree.Rows[currind].Cells["Name"].Value.ToString();
         }
         catch { }
         

         try
         {
             mid = dgv_tree.Rows[currind].Cells["mid"].Value.ToString();
         }
         catch { }

         try
         {
             prevmid  = dgv_tree.Rows[currind-1].Cells["mid"].Value.ToString();
         }
         catch { }

            


         try
         {
             grpid = dgv_tree.Rows[currind].Cells["grpid"].Value.ToString();
         }
         catch { }

         try
         {
             grpchk = dgv_tree.Rows[currind].Cells["GrpChk"].Value.ToString();
         }
         catch { }

         try
         {
             defacc = dgv_tree.Rows[currind].Cells["DefAcc"].Value.ToString();
         }
         catch { }

        

        if (grpchk =="1")
        {
            MessageBox.Show("Group Cannot be Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (defacc == "1")
        {
            MessageBox.Show("Default Account Cannot be Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }


         if (mid != "")
         {
             DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Delete Selected Account " + name + " ?", "Manishee - Financial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

             if (dialogResult == DialogResult.Yes)
             {

                 bool delchk = false;

                 delchk = icomon.DeleteAccount(Int32.Parse(mid),master_table ,master_tablecustom ,master_tableheader ,master_tableattach);

                 if (delchk == true)
                 {
                     if (txt_masterindex.Text.Trim() == "3")
                     {
                         icomon.DeleteRateMaster(Int32.Parse(mid), rate_mastertable, unit_convtable);
                     }

                     icomon.UpdateAccountsSequenceZero(master_table);
                     MessageBox.Show("Deleted Sucessfully", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                     try
                     {

                         int loadchk = icomon.LoadMasterGroup(dgv_tree, grpid, master_view, master_table);
                     }
                     catch { }

                     try
                     {
                         if (prevmid != "")
                         {
                             //cmb_name.SelectedValue = 0;

                             //cmb_name.SelectedValue = prevmid;

                             dgv_tree.CurrentCell = dgv_tree.Rows[currind-1].Cells[0];

                         }

                         else { dgv_tree.Rows[0].Selected = true; }

                         
                     }
                     catch (Exception E) { }

                     icomon.SetDGVGroupBold(dgv_tree);

                     return;
                 }

                 else
                 {
                     MessageBox.Show("Unable To Delete, There are some transactions tagged in", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  
                     return;
                 }



                


             }

         }


        }

        

        private void tree_accounts_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {

            try
            {

                if (e.Node.IsSelected)
                {
                    if (tree_accounts.Focused)
                    {
                        e.Graphics.FillRectangle(greenBrush, e.Bounds);
                    }

                    else
                    {
                        e.Graphics.FillRectangle(greenBrush, e.Bounds);
                    }

                }
                else
                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);

                TextRenderer.DrawText(e.Graphics, e.Node.Text, e.Node.TreeView.Font, e.Node.Bounds, e.Node.ForeColor);
            }
            catch { }
        }

        private void treeafterselect()
        {

            string nodeText = "";

            try
            {

                nodeText = tree_accounts.SelectedNode.Text;
            }
            catch { }

            //lbl_group.Text = nodeText;

            String mid = "";

            try
            {

                mid = tree_accounts.SelectedNode.Name;

            }
            catch { }

            int loadchk=0;


            loadchk = icomon.LoadMasterGroup(dgv_tree, mid, master_view, master_table);

            

            icomon.SetDGVGroupBold(dgv_tree);

            if (loadchk == 1)
            {

                try
                {
                    dgv_tree.Rows[0].Selected = true;
                }
                catch { }

            }

            try
            {

                String path = tree_accounts.SelectedNode.FullPath;
                lbl_group.Text = path;
            }
            catch { }


            chk_selectall.Checked = false;

                                   


        }

       

        private  void tree_accounts_AfterSelect(object sender, TreeViewEventArgs e)
        {
            
   
        treeafterselect();
                     
            
                  
        }

        private void tree_accounts_Leave(object sender, EventArgs e)
        {
           
        }

        private void dgv_tree_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            
           
            
        }

        private void dgv_tree_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void GetGroup()
        {
            try
            {

                int currind = dgv_tree.CurrentRow.Index;
                String grpchk = "";
                String mid = "";
                String grpid = "";

                grpchk = dgv_tree.Rows[currind].Cells["GrpChk"].Value.ToString();
                mid = dgv_tree.Rows[currind].Cells["mid"].Value.ToString();
                grpid = dgv_tree.Rows[currind].Cells["Grpid"].Value.ToString();



                if ((grpchk == "1") && (mid != ""))
                {

                    int loadchk = icomon.LoadMasterGroup(dgv_tree, mid, master_view, master_table);
                    icomon.SetDGVGroupBold(dgv_tree);
                    tree_accounts.SelectedNode = tree_accounts.Nodes.Find(mid, true)[0];



                    if (loadchk == 1)
                    {
                        try
                        {

                            dgv_tree.Rows[0].Selected = true;
                        }
                        catch { }

                    }

                }

                else
                {

                }

            }
            catch { }
        }

        private void dgv_tree_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {


            GetGroup(); 

        }

        private void btn_addgrp_Click(object sender, EventArgs e)
        {
            transmid = "";
            transseqid = "";
            transgrpid = "";
            transuser = frm_main.instance.usrid;
            transaddtype = "0";
            transDefaultacc = "0";
            transfrmtree = "1";
            transacctype = "";
            acctype = 0;


            //
            if (flgaddgrp == 0)
            {

                MessageBox.Show("You dont have rights to addgroup", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            //

            try
            {
                transgrpid = tree_accounts.SelectedNode.Name;
            }
            catch (Exception E)
            {
                transgrpid = "";
            }

            try
            {

                acctype = icomon.GetAccountTypeUsingID(transgrpid,master_table);
                transacctype = acctype.ToString();
            }
            catch { }

            try
            {

                transuser = frm_main.instance.usrid;

            }
            catch { }

            try
            {



                // frm_account_master sfrm = new frm_account_master();
                //sfrm.StartPosition = FormStartPosition.Manual;
                //sfrm.Left = 170;
                //sfrm.Top = 70;
                //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
                //  sfrm.ShowDialog();

                //2026
                Type formType = addform.GetType();

                addform = (Form)Activator.CreateInstance(formType);
                //2026

                addform.ShowDialog();
                
            }
            catch { }

            icomon.LoadTree(tree_accounts, "" + master_table + "");

            try
            {

                tree_accounts.SelectedNode = tree_accounts.Nodes.Find(transgrpid, true)[0];
            }
            catch { }

            icomon.LoadmasterByName(cmb_name,master_view);
            icomon.LoadmasterByCode(cmb_code,master_view);
            
            
        }

        private void chk_active_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chk_treeview .Checked == true )
            {

                tree_accounts.ExpandAll();

            }

            else
            {
                tree_accounts.CollapseAll();

            }
        }

        private void tree_accounts_Validating(object sender, CancelEventArgs e)
        {
           

             
        }

        private void dgv_tree_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void cmb_name_Leave(object sender, EventArgs e)
        {
            

            //MessageBox.Show(mid);

            //if ((mid != "") && (mid != "0"))
            //{
            //    MessageBox.Show("s");
            //}


        }

        private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            //bool chkselect = false;

            //chkselect = icomon.GetDGVIsSelect(dgv_tree);

            //if (chkselect == true)
            //{

            //    DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Financial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (dialogResult == DialogResult.Yes)
            //    {



            //    }

            //}



            try
            {

                GetSearch(0, cmb_name.Text, cmb_name);
            }
            catch { }

            


        }

     
        
        private void GetSearch(int srch,String field,ComboBox cmb)
        {
            int mid = 0;

            try
            {

                mid = int.Parse(cmb.SelectedValue.ToString());
            }

            catch (Exception E)
            {
                mid = 0;
            }

           

            if ((mid != 0) && (mid != -1))
            {
                int grpid = 0;

                grpid = icomon.GetGroupIDUsingMid(mid.ToString(),master_table);

                if ((grpid != -1) && (grpid != 0))
                {
                    int loadchk = icomon.LoadMasterGroup(dgv_tree, grpid.ToString(), master_view, master_table);
                    icomon.SetDGVGroupBold(dgv_tree);

                    try
                    {

                        tree_accounts.SelectedNode = tree_accounts.Nodes.Find(grpid.ToString(), true)[0];

                    }
                    catch { }



                    try
                    {

                        SearchDatagridview(srch, field);
                    }
                    catch { }

                    

                }

                else if (grpid == -1)
                {
                    int loadchk = icomon.LoadMasterGroup(dgv_tree, mid.ToString(), master_view, master_table);
                    icomon.SetDGVGroupBold(dgv_tree);

                    try
                    {

                        tree_accounts.SelectedNode = tree_accounts.Nodes.Find(mid.ToString(), true)[0];
                    }
                    catch { }

                    SearchDatagridview(0, cmb_name.Text);

                   

                }

            }

        }

        private void cmb_code_SelectedIndexChanged(object sender, EventArgs e)
        {

            String s = cmb_code.SelectedValue.ToString();
            
            try
            {

                GetSearch(1, cmb_code.Text, cmb_code);

            }
            catch { }
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            try
            {

                String par = tree_accounts.SelectedNode.Parent.Name.ToString();

                tree_accounts.SelectedNode = tree_accounts.Nodes.Find(par, true)[0];

            }

            catch (Exception E)
            {
            }
        }

        private void chk_selectall_CheckedChanged(object sender, EventArgs e)
        {

           
            try
            {
                int first = dgv_tree.FirstDisplayedScrollingRowIndex;
                int visible = dgv_tree.DisplayedRowCount(true);
                if (first >= 0)
                {
                    int last = first + visible - 1;

                    if (chk_selectall.Checked == true)
                    {

                        icomon.SetDGVSelectAll(dgv_tree, 1, last, first);
                    }

                    else icomon.SetDGVSelectAll(dgv_tree, 0, last, first);
                }
            }
            catch
            {

            }
           

        }

        private void btn_move_Click(object sender, EventArgs e)
        {
            //
            if (flgmove == 0)
            {

                MessageBox.Show("You dont have rights to Move", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            //

            try
            {

                bool chkselect = false;

                chkselect = icomon.GetDGVIsSelect(dgv_tree);

                if (chkselect == true)
                {

                    bool grpnodechk = false;

                    grpnodechk = icomon.GetDGVIsSelectGroupOrNode(dgv_tree);

                    if (grpnodechk == false)
                    {

                        //String selnode = "";

                        //selnode = icomon.GetDGVIsSelectedItem(dgv_tree);

                        //MessageBox.Show(selnode);

                        int grpselcnt = 0;

                        grpselcnt = icomon.GetMultiGroupSelectDGV(dgv_tree);

                        if (grpselcnt > 2)
                        {
                            MessageBox.Show("Cannot Move Multiple Groups At the Same Time", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                       

                        AccountSearch sfrm = new AccountSearch(1,cmb_name,txt_movesearch,master_view,master_table);

                        sfrm.StartPosition = FormStartPosition.Manual;
                        sfrm.Left = 155;
                        sfrm.Top = 70;

                        sfrm.ShowDialog();

                        selectmoveacc = txt_movesearch.Text;


                        if ((selectmoveacc != ""))
                        {

                            //   MessageBox.Show(selectmoveacc);

                            Midnotequal = "";
                            Midequal = "";
                            String condit = "";
                            String conditor = "";
                            String smid = "";
                            String sseqid = "";
                            String stype = "";
                            String sgrp = "";
                            String sgrpid = "";
                            ssmid = 0;
                            ssseqid = 0;
                            sstype = 0;

                            smid = icomon.SettingvalueDouble(selectmoveacc, "Mid=");
                            sseqid = icomon.SettingvalueDouble(selectmoveacc, "Seqid=");
                            stype = icomon.SettingvalueDouble(selectmoveacc, "Type=");
                            sgrp = icomon.SettingvalueDouble(selectmoveacc, "Grp=");
                            sgrpid = icomon.SettingvalueDouble(selectmoveacc, "Grpid=");


                            try
                            {
                                ssmid = int.Parse(smid);
                            }
                            catch { }
                            try
                            {
                                ssseqid = int.Parse(sseqid);
                            }
                            catch { }
                            try
                            {
                                sstype = int.Parse(stype);
                            }

                            catch { }

                            try
                            {
                                ssgrpid = int.Parse(sgrpid);
                            }

                            catch { }

                            foreach (DataGridViewRow row in dgv_tree.Rows)
                            {
                                if (Convert.ToBoolean(row.Cells["Sel"].Value))
                                {
                                    //  MessageBox.Show("s");

                                    getmid = 0;
                                    getseqid = 0;
                                    gettype = 0;
                                    getgrpchk = 0;


                                    getmid = int.Parse(row.Cells["mid"].Value.ToString());
                                    getseqid = int.Parse(row.Cells["Seqid"].Value.ToString());
                                    gettype = int.Parse(row.Cells["AccType"].Value.ToString());
                                    getgrpchk = int.Parse(row.Cells["GrpChk"].Value.ToString());

                                    if (ssseqid == getseqid)
                                    {
                                        MessageBox.Show("Selecting Same Account for Moving", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    if ((sstype != 0) && (gettype != 0))
                                    {


                                        if ((sstype < 13) && (gettype > 12))
                                        {
                                            MessageBox.Show("Group Type Mismatch Cannot be Added", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }

                                        else if ((sstype > 12) && (gettype < 13))
                                        {
                                            MessageBox.Show("Group Type Mismatch Cannot be Added", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;

                                        }


                                        Midnotequal = "" + Midnotequal + "" + condit + "fmasterid<>" + getmid + "";
                                        Midequal = "" + Midequal + "" + conditor + "fmasterid=" + getmid + "";
                                        condit = " and ";
                                        conditor = " or ";



                                    }

                                }


                            }



                            if (getgrpchk == 0)
                            {


                                movechild();

                            }

                            else
                            {

                                movegroup();
                            }




                        }



                    }

                    else
                    {
                        MessageBox.Show("Cannot Move Group and Child at Same Time", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                }

                else
                {
                    MessageBox.Show("Select Account to Move", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

            }
            catch { }
        }

        private void dgv_tree_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void movegroup()
        {

            try
            {

                int totitemcnt = 0;

                String grpequalto = "";
                String grpnotequalto = "";

                grpequalto = icomon.GetGroupItemlistMasterIdEqualTO(getmid.ToString(), master_viewchain);

                grpnotequalto = icomon.GetGroupItemlistMasterIdNotEqualTO(getmid.ToString(), master_viewchain);


                totitemcnt = icomon.GetGroupItemCount(getmid.ToString(),frm_accountsearch.instance.master_table);

                totitemcnt = totitemcnt + 1;

                bool sequpd1 = icomon.UpdateAccountsSequenceForMoveSequenceGroup(ssseqid - 1, grpnotequalto, grpequalto, totitemcnt, ssgrpid, getmid, master_table);
                if (sequpd1 == true)
                {
                    MessageBox.Show("Selected Account Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    icomon.LoadTree(tree_accounts, "" + master_table + "");
                    cmb_name.SelectedValue = getmid.ToString();
                    GetSearch(0, cmb_name.Text, cmb_name);
                    icomon.LoadmasterByName(cmb_name,master_view);
                    icomon.LoadmasterByCode(cmb_code,master_view);
                    return;
                }

                else
                {

                    MessageBox.Show("Selected Account Not Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch { }
        }

        private void movechild()
        {
            try
            {

                lastseq = 0;

                totselectcnt = 0;

                GetLastDGVSeqID();

                //  MessageBox.Show("" + totselectcnt);


                if (ssseqid < lastseq)
                {

                    bool sequpd1 = icomon.UpdateAccountsSequenceForMoveSequence(ssseqid, Midnotequal, Midequal, lastseq, ssgrpid, master_table);
                    if (sequpd1 == true)
                    {
                        MessageBox.Show("Selected Account Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_name.SelectedValue = ssmid.ToString();
                        GetSearch(0, cmb_name.Text, cmb_name);
                        icomon.LoadmasterByName(cmb_name,master_view);
                        icomon.LoadmasterByCode(cmb_code,master_view);
                        return;
                    }

                    else
                    {

                        MessageBox.Show("Selected Account Not Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                else if (ssseqid > lastseq)
                {
                    bool sequpd1 = icomon.UpdateAccountsSequenceForMoveSequenceBelow(ssseqid, Midnotequal, Midequal, lastseq, ssgrpid, totselectcnt, master_table);
                    if (sequpd1 == true)
                    {
                        MessageBox.Show("Selected Account Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_name.SelectedValue = ssmid.ToString();
                        GetSearch(0, cmb_name.Text, cmb_name);
                        icomon.LoadmasterByName(cmb_name,master_view);
                        icomon.LoadmasterByCode(cmb_code,master_view);
                        return;
                    }

                    else
                    {

                        MessageBox.Show("Selected Account Not Moved ", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }


            }
            catch { }
        }


        private void GetLastDGVSeqID()
        {
            try
            {

                foreach (DataGridViewRow row in dgv_tree.Rows)
                {

                    if (Convert.ToBoolean(row.Cells["Sel"].Value))
                    {


                        try
                        {

                            lastseq = int.Parse(row.Cells["Seqid"].Value.ToString());
                            totselectcnt = totselectcnt + 1;
                        }
                        catch { };
                    }
                }

            }
            catch { }
        }

        private void btn_delgrp_Click(object sender, EventArgs e)
        {
            //
            if (flgdtegrp == 0)
            {

                MessageBox.Show("You dont have rights to deletegroup", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            //
            try
            {

                bool chkselect = false;

                chkselect = icomon.GetDGVIsSelect(dgv_tree);

                if (chkselect == true)
                {

                    bool grpnodechk = false;

                    grpnodechk = icomon.GetDGVIsSelectGroupOrNode(dgv_tree);

                    if (grpnodechk == false)
                    {

                        //String selnode = "";

                        //selnode = icomon.GetDGVIsSelectedItem(dgv_tree);

                        //MessageBox.Show(selnode);





                        int grpselcnt = 0;

                        grpselcnt = icomon.GetMultiGroupSelectDGV(dgv_tree);

                        if (grpselcnt > 2)
                        {
                            MessageBox.Show("Cannot Delete Multiple Groups At the Same Time", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int currind = 0;
                        String mid = "";
                        String grpid = "";
                        String prevmid = "";
                        String name = "";
                        String grpchk = "";
                        String defacc = "";

                        try
                        {
                            currind = dgv_tree.CurrentRow.Index;
                        }
                        catch { }

                        try
                        {
                            mid = dgv_tree.Rows[currind].Cells["mid"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            prevmid = dgv_tree.Rows[currind - 1].Cells["mid"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            grpid = dgv_tree.Rows[currind].Cells["grpid"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            name = dgv_tree.Rows[currind].Cells["Name"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            defacc = dgv_tree.Rows[currind].Cells["DefAcc"].Value.ToString();
                        }
                        catch { }

                        try
                        {
                            grpchk = dgv_tree.Rows[currind].Cells["GrpChk"].Value.ToString();
                        }
                        catch { }


                        if (grpchk == "0")
                        {
                            MessageBox.Show("Only group can be Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        if (defacc == "1")
                        {
                            MessageBox.Show("Default Account Cannot be Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }


                        String grpequalto = "";

                        grpequalto = icomon.GetGroupItemlistMasterUsingComma(mid, master_viewchain);

                        // MessageBox.Show(grpequalto);

                        if (grpequalto != "0")
                        {
                            bool delgrp = false;
                            DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Delete Selected Group " + name + " ?", "Manishee - Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (dialogResult == DialogResult.Yes)
                            {
                                delgrp = icomon.DeleteAccountGroup(grpequalto,master_table ,master_tablecustom ,master_tableheader ,master_tableattach);
                                if (delgrp == true)
                                {

                                    if (txt_masterindex.Text.Trim() == "3")//product master
                                    {
                                        icomon.DeleteRateMasterGroup(grpequalto, rate_mastertable, unit_convtable);
                                    }

                                    icomon.UpdateAccountsSequenceZero(master_table);
                                    MessageBox.Show("Deleted Sucessfully", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    icomon.LoadTree(tree_accounts, "" + master_table + "");
                                    //  icomon.SetDGVGroupBold(dgv_tree);

                                    try
                                    {

                                        tree_accounts.SelectedNode = tree_accounts.Nodes.Find(grpid, true)[0];
                                    }
                                    catch { }
                                    try
                                    {

                                        int loadchk = icomon.LoadMasterGroup(dgv_tree, grpid, master_view, master_table);
                                        icomon.SetDGVGroupBold(dgv_tree);
                                    }
                                    catch { }

                                    try
                                    {
                                        if (prevmid != "")
                                        {
                                           // cmb_name.SelectedValue = 0;

                                           // cmb_name.SelectedValue = prevmid;

                                            dgv_tree.CurrentCell = dgv_tree.Rows[currind - 1].Cells[0];

                                        }

                                        else { dgv_tree.Rows[0].Selected = true; }


                                    }
                                    catch { }

                                    return;
                                }

                                else
                                {
                                    MessageBox.Show("Unable To Delete, There are some transactions tagged in", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }
                            }



                        }




                    }
                }

                else
                {
                    MessageBox.Show("Select Group to Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                }
            }
            catch { }
        }

        private void btn_set_Click(object sender, EventArgs e)
        {

            try
            {
                int currind = 0;
                try
                {

                    currind = dgv_tree.CurrentRow.Index;
                }

                catch (Exception E)
                {
                    MessageBox.Show("Select Account", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                String mid = "";
                String name = "";
                String seqid = "";
                String Grpchk = "";
                String grpflg = "";
                String grpid = "";
                String acctype = "";
                String defacc = "";
                String user = "";

                mid = dgv_tree.Rows[currind].Cells["mid"].Value.ToString();

                seqid = dgv_tree.Rows[currind].Cells["seqid"].Value.ToString();

                Grpchk = dgv_tree.Rows[currind].Cells["GrpChk"].Value.ToString();

                grpid = dgv_tree.Rows[currind].Cells["Grpid"].Value.ToString();

                acctype = dgv_tree.Rows[currind].Cells["AccType"].Value.ToString();

                defacc = dgv_tree.Rows[currind].Cells["DefAcc"].Value.ToString();

                name = dgv_tree.Rows[currind].Cells["Name"].Value.ToString();

                frm_accountproperties frm = new frm_accountproperties();

                if (mid != "")
                {
                    if (Grpchk == "0")
                    {
                        frm.cmb_sort.Enabled = false;
                        frm.txt_grpchk.Text = "0";
                    }

                    else
                    {
                        frm.cmb_sort.Enabled = true;
                        frm.txt_grpchk.Text = "1";
                    }


                    frm.txt_mid.Text = mid;
                    frm.txt_masterindex.Text = txt_masterindex.Text;

                    frm.ShowDialog();
                }

              

            }

            catch { }
            
        }

        private void tree_accounts_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            
            
         //   string s = cmb_code.SelectedValue.ToString();
            

               // MessageBox.Show("s");

          //  lbl_loading.Visible = true;

        }

        private void btn_customize_Click(object sender, EventArgs e)
        {
            //
            if (flgadfld == 0)
            {
                MessageBox.Show("AddFields Is Not Allowed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            
            String servertype = getreg.GetRegistryName("ServerType");
            if (servertype == "Server")
            {
                int chkuserdt = 0;

                chkuserdt = ilcen.UserLoginRestrictionChk();

                if (chkuserdt != 0)
                {
                    MessageBox.Show("Some node are working,Please close the node", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }

            //
            frm_mastersettings newMDIChild = new frm_mastersettings();  


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
         //   this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.barcodeenable = txt_masterindex.Text;

            newMDIChild.ShowDialog();
        }

 
    }
}
