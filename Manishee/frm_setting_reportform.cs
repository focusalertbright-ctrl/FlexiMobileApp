// Initial version Created By : Vijayalakshmi
// Initial version Creattion Date :
// Last version Created By : Vijayalakshmi
// Last version Creattion Date :20-12-2023
//************************Bug detail**********************
//Bug No                    Bug Detail
//0                         //16-11-2023
//1                         //20/12/2023   dgv_setting column founding error







using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Data.Linq;


namespace Manishee
{
    public partial class frm_setting_reportform : Form
    {
        Ireportchcolumn repsetting = new fl_reportvchcolumn();
        ICommonFunctions icommon = new CommonFunctionClass();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        // Initially set to true.
        
        string voucherflg = "";
        private int selectedRowIndex = -1;
        int deleteindex = 0;
        int rowcount = 0;
        public DataGridView dgv_settreport;
        string conme = "";
        string dunme = "";
        string type = "";
        public static frm_setting_reportform instancereport; 
         public  string maincolqury = "";
        string datewise = "";
        List<int> fd = new List<int>();
        int opt = 0;
        Label finansialyear;
        string clickcount = "1";
        string specialqry = "";
        string where = "";
        string group = "";
        string order = "";
        int rowindex;
        DataTable table = new DataTable();
        private readonly BindingSource _bindingSource = new BindingSource();
        DataGridViewRow BeginingRow = new DataGridViewRow();
        int BeginingRowIndex;

        RadioButton vouwise;
        RadioButton summary;
        ComboBox salp;
        string scolumn = "";
        public bool isFormLoading = true;

        public int settingsavecheck = 0;

        //2026
        public String QueryColumn = "";
        //2026

        public frm_setting_reportform(string x, string flagg, string specificcolumn)
        {
           
            InitializeComponent();
            instancereport = this;

            dgv_setting.CellMouseClick += dgv_setting_CellMouseClick;
            dgv_setting.EditingControlShowing += dgv_setting_EditingControlShowing;
         
            flagg = "1";
            voucherflg = x;

            scolumn = specificcolumn;
            //finansialyear = findt;

            /*dgv_setting.CellMouseDown += dgv_setting_CellMouseDown;

            // Create context menu strip
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            ToolStripMenuItem deleteMenuItem = new ToolStripMenuItem("Delete");
            deleteMenuItem.Click += dgv_setting_Click;
            contextMenu.Items.Add(deleteMenuItem);

            // Assign context menu strip to the DataGridView
            dgv_setting.ContextMenuStrip = contextMenu;*/


        }

       // Isettingreportform ireport = new reportsetting();
      
        private void btn_save_Click(object sender, EventArgs e)
        {
            
            try
            {
                settingsavecheck = 0;


                    if (dgv_setting.Rows.Count <= 1)
                    {

                        MessageBox.Show("Please enter data before saving.");
                        return;
                    }
                

                //Decimal point to check 4 digits
                foreach (DataGridViewRow row in dgv_setting.Rows)
                {
                    if (row.Cells[5].Value != null)
                    {
                        string decimalValue = row.Cells[5].Value.ToString();

                        if (decimalValue == "" || System.Text.RegularExpressions.Regex.IsMatch(decimalValue, "^[0-4]$"))
                        {
                            // Uncomment the following lines if you want to format the "Decimal" column
                            // dgv_setting.Columns["Decimal"].DefaultCellStyle.Format = "0.0000";
                            // dgv_setting.Columns["Decimal"].ValueType = typeof(double);
                            // MessageBox.Show("Inserted a value");
                        }
                        else
                        {
                            MessageBox.Show("Invalid data in Decimal column: " + decimalValue + " is not a number between 1 and 4");

                            dgv_setting.CurrentCell = row.Cells[5];
                            dgv_setting.BeginEdit(true);
                            return;
                        }
                    }


                    if (row.Cells[6].Value != null)
                    {
                        string widthValue = row.Cells[6].Value.ToString();

                        if (widthValue == "" || System.Text.RegularExpressions.Regex.IsMatch(widthValue, "^[0-9]+$"))
                        {
                            // dgv_setting.Columns["Width"].ValueType = typeof(int);
                            // MessageBox.Show("Inserted a value");
                        }
                        else
                        {
                            MessageBox.Show("Invalid data in Width column: " + widthValue + " is not a valid number");

                            dgv_setting.CurrentCell = row.Cells[6];
                            dgv_setting.BeginEdit(true);
                            return;
                        }
                    }

                    //  if (decimalValue == "" || System.Text.RegularExpressions.Regex.IsMatch(decimalValue, "^[0-4](\\.\\d+)?$")) 
                    // if (System.Text.RegularExpressions.Regex.IsMatch(decimalValue, "^[0-4]$"))
                    //used to allow a empty space also


                }

                //Completed decimal point check

                int rowCount = dgv_setting.Rows.Count - 1;

                for (int currentRow = 0; currentRow < rowCount; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_setting.Rows[currentRow];

                    // Validation for Index
                    // Check for duplicates in the "Index" column


                    if (rowToCompare.Cells[7].Value != null)
                    {
                        int currentIndex = 0;

                        // Check for non-zero value
                        if (!int.TryParse(rowToCompare.Cells[7].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter a non-zero numeric value in the Index column at row " + (currentRow + 1));
                            dgv_setting.CurrentCell = rowToCompare.Cells[7];
                            dgv_setting.BeginEdit(true);
                            return;
                        }

                        // Check for numeric value
                        if (currentIndex < 1 || currentIndex > rowCount)
                        {
                            MessageBox.Show("Please enter a numeric value within the range of 1 to " + rowCount + " in the Index column at row " + (currentRow + 1));
                            dgv_setting.CurrentCell = rowToCompare.Cells[7];
                            dgv_setting.BeginEdit(true);
                            return;
                        }

                        for (int otherRow = currentRow + 1; otherRow < dgv_setting.Rows.Count; otherRow++)
                        {
                            DataGridViewRow rowToCheckIndex = dgv_setting.Rows[otherRow];

                            if (rowToCheckIndex.Cells[7].Value != null)
                            {
                                int otherIndex = 0;

                                // Check if the value is numeric
                                if (!int.TryParse(rowToCheckIndex.Cells[7].Value.ToString(), out otherIndex) || otherIndex == 0)
                                {
                                    MessageBox.Show("Please enter a non-zero numeric value in the Index column at row " + (otherRow + 1));
                                    dgv_setting.CurrentCell = rowToCheckIndex.Cells[7];
                                    dgv_setting.BeginEdit(true);
                                    return;
                                }

                                // Check for duplicate values
                                if (currentIndex == otherIndex)
                                {
                                    MessageBox.Show("Duplicate data found in Index column: " + rowToCheckIndex.Cells[7].Value.ToString() + " at row " + (otherRow + 1) + " already inserted");
                                    dgv_setting.CurrentCell = rowToCheckIndex.Cells[7];
                                    dgv_setting.BeginEdit(true);
                                    return;
                                }
                            }
                        }
                    }


                    //Completed Index


                    //Validate for Alias
                    // Check for duplicates in the "Alias" column

                    if (rowToCompare.Cells[10].Value != null)
                    {
                        string aliasToCompare = rowToCompare.Cells[10].Value.ToString().Trim();

                        for (int otherRow = currentRow + 1; otherRow < dgv_setting.Rows.Count; otherRow++)
                        {
                            DataGridViewRow rowToCheckAlias = dgv_setting.Rows[otherRow];

                            if (rowToCheckAlias.Cells[10].Value != null)
                            {
                                string aliasToCheck = rowToCheckAlias.Cells[10].Value.ToString().Trim();

                                // Perform case-insensitive comparison for duplicate aliases
                                if (string.Equals(aliasToCompare, aliasToCheck, StringComparison.OrdinalIgnoreCase))
                                {
                                    MessageBox.Show("Duplicate data found in Alias column: " + aliasToCheck + " already inserted");

                                    // Highlight the cell with the duplicate alias
                                    dgv_setting.CurrentCell = rowToCheckAlias.Cells[10];
                                    dgv_setting.BeginEdit(true);

                                    return;
                                }
                            }
                        }
                    }

                    /* if (dgv_setting.Rows[currentRow].Cells[0].Value == null)
                     {
                         dgv_setting.Rows.RemoveAt(currentRow);
                     }*/

                }



                // Validation for Columns to stored a data 

                int[] requiredColumns = { 15, 7, 10,16 };
                int[] nonRequiredColumns = { 17, 4, 5, 6, 18, 19 };
                bool anyNonRequiredColumnEntered = false;
                string missingColumn = string.Empty;
                int rowIndexWithConditionMet = -1;

                for (int i = 0; i < dgv_setting.Rows.Count - 1; i++)
                {
                    DataGridViewRow row = dgv_setting.Rows[i];



                    int filledNonRequiredColumnsCount = 0;

                    foreach (int columnName in nonRequiredColumns)
                    {
                        if (dgv_setting.Rows[i].Cells[columnName].Value != null && !string.IsNullOrWhiteSpace(dgv_setting.Rows[i].Cells[columnName].Value.ToString()))
                        {
                            filledNonRequiredColumnsCount++;
                        }
                    }

                    if (filledNonRequiredColumnsCount >= 1 && filledNonRequiredColumnsCount < 1)
                    {
                        anyNonRequiredColumnEntered = true;
                        rowIndexWithConditionMet = i;
                        break;
                    }
                    else
                    {
                        bool requiredColumnMissing = false;

                        foreach (int reqColumnName in requiredColumns)
                        {
                            if (dgv_setting.Rows[i].Cells[reqColumnName].Value == null || string.IsNullOrWhiteSpace(dgv_setting.Rows[i].Cells[reqColumnName].Value.ToString()))
                            {
                                missingColumn = dgv_setting.Columns[reqColumnName].Name;
                                requiredColumnMissing = true;
                                break;
                            }
                        }

                        if (requiredColumnMissing)
                        {
                            MessageBox.Show("Please enter a value for '" + missingColumn + "' in row " + (i + 1));
                            int idx=dgv_setting.Rows[i].Cells[missingColumn].ColumnIndex;
                            dgv_setting.CurrentCell = dgv_setting.Rows[i].Cells[idx];
                            dgv_setting.BeginEdit(true);
                            return;
                        }
                    }
                }

                if (anyNonRequiredColumnEntered)
                {

                    //dgv_setting.Rows[rowIndexWithConditionMet].Cells["Conversion"].Value = null;
                    // You can clear other columns or perform additional actions as needed

                    MessageBox.Show("Please enter values for fColumnName or any other column " + (rowIndexWithConditionMet + 1));


                }
                else
                {
                    for (int i = 0; i < dgv_setting.Rows.Count - 1; i++)
                    {
                        object dataTypeObj = dgv_setting.Rows[i].Cells[21].Value;
                        if (dataTypeObj != null)
                        {
                            string dataType = dataTypeObj.ToString();


                            object aggregationObj = dgv_setting.Rows[i].Cells[16].Value;
                            if (aggregationObj != null)
                            {
                                string aggregation = aggregationObj.ToString();

                                if (dataType != "Double" && aggregation == "sum")
                                {
                                    //if (aggregation != "sum")
                                    //{
                                        //showMessage = false;
                                        MessageBox.Show("Please select a valid Aggregation value.");
                                        dgv_setting.CurrentCell = dgv_setting.Rows[i].Cells[16];
                                        dgv_setting.CurrentCell.Selected = true;
                                        dgv_setting.BeginEdit(true);
                                        ((ComboBox)dgv_setting.EditingControl).DroppedDown = true;
                                        return;
                                    //}
                                }
                            }

                        }
                    }

                }

                int qryflg = repsetting.queryrun(dgv_setting);
                if (qryflg == 1)
                {
                    return;
                }

             


                
            
            }
            catch
            {
               
            }
           
                try
                {

                    //using interface to update the data in table
                    /*if (txt_where.Text != "")
                    {
                        txt_where.Text = "where " + txt_where.Text;
                    }
                    if (txt_groupby.Text != "")
                    {
                        txt_groupby.Text = "group by " + txt_groupby.Text;
                    }

                    if(txt_orderby.Text !="")
                    {
                        txt_orderby.Text = "order by " + txt_orderby.Text;
                    }*/
                    bool updflg = false;
                    if (scolumn=="detail")
                    {
                        if(txt_groupby.Text !="")
                        {
                           
                            MessageBox.Show("Its not accept group", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_groupby.Focus();
                            txt_groupby.SelectAll();
                            return;
                        }
                    }
                        //int fid = Convert.ToInt32(txt_fid.Text);
                        updflg = repsetting.Updatefl_reportconditionsetting(voucherflg, txt_where.Text, txt_groupby.Text, txt_orderby.Text, scolumn);
                        if (updflg == true)
                        {
                            //mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            //mfrmu.ShowDialog();
                            //Clear();
                            // gridviewload();

                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee - reportconditionsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    
                   
                    
                }





                catch { }

            


            maincolqury = "";
            datewise = "";
            int rowin = 0;
           // save();
            //opt = 1;
            //string intlise = "";
           // List<int>  indexorder=new List<int>();
           // indexorder.Clear();

           /* for (int i = 0; i < dgv_setting.Rows.Count; i++)
            {
                if (dgv_setting.Rows[i].Cells[7].Value != null)
                {
                    string inde = dgv_setting.Rows[i].Cells[7].Value.ToString();
                    int indx = Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value);
                    indexorder.Add(indx);
                    //intlise += indx.ToString();

                }
            }
            //MessageBox.Show(intlise);
            indexorder.Sort();

            //for (int j = 0; j <indexorder.Count; j++)
            //{

                for (int i = 0; i < dgv_setting.Rows.Count; i++)
                {
                    

                        if (opt == 1)
                        {

                            //MessageBox.Show(indexorder[j].ToString());
                            //int indname=indexorder[j];
                           // if (Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value) == indname)
                            //{
                                //rowin = Convert.ToInt32(indexorder[j].ToString());
                                if (dgv_setting.Rows[i].Cells[15].Value != null && dgv_setting.Rows[i].Cells[16].Value != null && dgv_setting.Rows[i].Cells[10].Value != null && dgv_setting.Rows[i].Cells[7].Value != null && dgv_setting.Rows[i].Cells[21].Value != null)
                                {

                                    conme = dgv_setting.Rows[i].Cells[15].Value.ToString();

                                    type = dgv_setting.Rows[i].Cells[16].Value.ToString();
                                    dunme = dgv_setting.Rows[i].Cells[10].Value.ToString();
                                    //string sid = dgv_rpt.Rows[0].Cells[0].Value.ToString();
                                    //dgv_rpt.Rows[i].Cells[0] = dgv_rpt.Rows[0].Cells[0];
                                    //conme = dgv_rpt.Rows[i].Cells[0].Value.ToString().Substring(0, dgv_rpt.Rows[i].Cells[0].Value.ToString().IndexOf("("));

                                    //conme = dgv_rpt.Rows[i].Cells[0].Value.ToString();

                                    //dunme = dgv_rpt.Rows[i].Cells[1].Value.ToString();


                                    maincolqury += conme + " as '" + dunme + "',";




                                }
                           // }


                            }
                            else if (opt == 0)
                            {

                                //if (Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value) == indexorder[j])
                               // {
                                    //rowin = Convert.ToInt32(indexorder[j].ToString());
                                    if (dgv_setting.Rows[i].Cells[1].Value != null && dgv_setting.Rows[i].Cells[15].Value != null && dgv_setting.Rows[i].Cells[16].Value != null && dgv_setting.Rows[i].Cells[21].Value != null && dgv_setting.Rows[i].Cells[7].Value != null)
                                    {
                                        conme = dgv_setting.Rows[i].Cells[15].Value.ToString();

                                        type = dgv_setting.Rows[i].Cells[16].Value.ToString();

                                        dunme = dgv_setting.Rows[i].Cells[10].Value.ToString();

                                        if (dgv_setting.Rows[i].Cells[21].Value.ToString() == "Double")
                                        {



                                            maincolqury += type + "(" + conme + ")" + " as '" + dunme + "',";

                                            // listcolstr.Add(str);
                                            datewise += type + "(" + conme + ")" + " as '" + dunme + "';";



                                        }
                                        else if (dgv_setting.Rows[i].Cells[21].Value.ToString() != "Double")
                                        {
                                            if (type != "sum")
                                            {
                                                maincolqury += type + "(" + conme + ")" + " as '" + dunme + "',";

                                                datewise += type + "(" + conme + ")" + " as '" + dunme + "';";
                                            }
                                            else
                                            {
                                                MessageBox.Show("Please select valid ColumnType");
                                                dgv_setting.CurrentCell = dgv_setting.Rows[i].Cells[10];
                                                dgv_setting.CurrentCell.Selected = true;
                                                dgv_setting.BeginEdit(true);
                                                ((ComboBox)dgv_setting.EditingControl).DroppedDown = true;

                                                return;
                                            }
                                        }



                                    //}
                                }
                            
                        }

                }
           // }
            MessageBox.Show(maincolqury);*/

            //frm_reportsetting_report report = new frm_reportsetting_report(finansialyear, voucherflg, maincolqury);
           // report.Show();

          
            




            string reportcolumn = "";
            string nametext = "";
            string columntype = "";
            string flg = "";
            string id = "";
            string qury = "";
            string deci = "";
            string wid = "";
            string ind = "";
            string total = "";
            string vis = "";
            string alies = "";
            string convertion = "";
            int datb = 0;
            int roid = 0;
            string colquery = "";
            string fcol1 = "";
            string fcol2 = "";
            List<int> indexorder = new List<int>();
            indexorder.Clear();
            rowcount = dgv_setting.Rows.Count;
            string coldatatype = "";
            string intlise = "";
            List<string> datatype=new List<string>();
            datatype=repsetting.getcolumnype(dgv_setting, voucherflg);
         
            for (int i = 0; i < dgv_setting.Rows.Count; i++)
            {
                if (dgv_setting.Rows[i].Cells[7].Value != null)
                {
                    string inde = dgv_setting.Rows[i].Cells[7].Value.ToString();
                    int indx = Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value);
                    indexorder.Add(indx);
                    intlise += indx.ToString();

                }
            }

          
            
            indexorder.Sort();
           // MessageBox.Show(intlise);
           // for (int j = 0; j < indexorder.Count; j++)
           // {

                for (int i = 0; i < dgv_setting.Rows.Count; i++)
                {
                    //int indname = indexorder[j];
                    //if (Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value) == indname)
                    //{




                    if (dgv_setting.Rows[i].Cells[15].Value != null && dgv_setting.Rows[i].Cells[16].Value != null && dgv_setting.Rows[i].Cells[17].Value != null && dgv_setting.Rows[i].Cells[18].Value != null && dgv_setting.Rows[i].Cells[19].Value != null && dgv_setting.Rows[i].Cells[21].Value !=null)
                        {
                            //int r = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                            reportcolumn = dgv_setting.Rows[i].Cells[15].Value.ToString();
                            nametext = dgv_setting.Rows[i].Cells[10].Value.ToString();

                           
                                columntype = dgv_setting.Rows[i].Cells[16].Value.ToString();
                            
                            convertion = dgv_setting.Rows[i].Cells[17].Value.ToString();

                            qury = dgv_setting.Rows[i].Cells[4].Value.ToString();
                            deci = dgv_setting.Rows[i].Cells[5].Value.ToString();
                            wid = dgv_setting.Rows[i].Cells[6].Value.ToString();
                           // ind = dgv_setting.Rows[i].Cells[7].Value.ToString();
                            ind = (i+1).ToString();
                            colquery = dgv_setting.Rows[i].Cells[20].Value.ToString();
                            
                            fcol1 = dgv_setting.Rows[i].Cells[21].Value.ToString();
                            fcol2 = scolumn;

                            total = dgv_setting.Rows[i].Cells[18].Value.ToString();
                            vis = dgv_setting.Rows[i].Cells[19].Value.ToString();
                            alies = dgv_setting.Rows[i].Cells[10].Value.ToString();
                           




                            try
                            {
                                if (dgv_setting.Rows[i].Cells[0].Value == null || dgv_setting.Rows[i].Cells[0].Value.ToString() == "" && nametext != "")
                                {
                                    //roid = i;
                                    datb = 1;
                                    //int savchk = repsetting.Insertreport3000(i, reportcolumn, nametext, columntype, voucherflg);
                                    int savchk = repsetting.Insertfl_reportvchcolumn(0, reportcolumn, columntype, convertion, qury, deci, wid, ind, total, vis, nametext, voucherflg, colquery, fcol1, fcol2);
                                   // MessageBox.Show("saved successfully");

                                }

                                else if (dgv_setting.Rows[i].Cells[1].Value != null && nametext != "")
                                {
                                    datb = 2;
                                    roid = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                                    //  repsetting.Updatefl_report3000(roid, reportcolumn, nametext, columntype, voucherflg);
                                    repsetting.Updatefl_reportvchcolumn(roid, reportcolumn, columntype, convertion, qury, deci, wid, ind, total, vis, nametext, voucherflg, colquery, fcol1, fcol2);
                                    //MessageBox.Show("updated successfully");


                                }

                               /* else if (dgv_setting.Rows[i].Cells[15].Value != null && nametext == "")
                                {
                                    datb = 3;
                                    roid = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                                    //repsetting.Delete(roid, voucherflg);

                                    repsetting.reportDelete1(roid, voucherflg, scolumn);
                                    dgv_setting.Rows[i].Cells[10].Value = null;

                                    //dgv_rpt.Rows.RemoveAt(i);
                                    id += i.ToString() + ",";
                                    // dgv_rpt.Rows.RemoveAt(i);
                                    //int cn = dgv_rpt.Rows.Count;


                                }*/



                            }
                            catch
                            {

                            }














                        }
                   // }

                }
           // }

                if (fd.Count != 0)
                {
                    for (int d = 0; d < fd.Count; d++)
                    {
                        datb = 2;
                        repsetting.reportDelete(fd[d]);
                    }
                    // MessageBox.Show("delete successfully");
                }
            if (datb == 1)
            {
               
                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                    mfrm.ShowDialog();
                
                repsetting.getcolumnname1(dgv_setting, voucherflg, txt_where, txt_groupby, txt_orderby, scolumn, txt_fid);
                fd.Clear();
            }
            else if (datb == 2)
            {
                if (isFormLoading == true)
                {
                    mfrmu.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu.ShowDialog();
                }
                repsetting.getcolumnname1(dgv_setting, voucherflg, txt_where, txt_groupby, txt_orderby, scolumn, txt_fid);
                fd.Clear();
            }
            else if (datb == 3)
            {
               
                MessageBox.Show("Delete successfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fd.Clear();
            }

            settingsavecheck = 1;

        }


       
        public void save()
        {
            

            string reportcolumn = "";
            string nametext = "";
            string columntype = "";
            string flg = "";
            string id = "";
            string qury="";
             string deci="";
            string wid="";
            string ind="";
            string total="";
              string vis="";
              string alies="";
              string convertion = "";
              int datb = 0;
            int roid = 0;
            string colquery = "";
            string fcol1 = "";
            string fcol2 = "";
              List<int>  indexorder=new List<int>();
            indexorder.Clear();
            rowcount = dgv_setting.Rows.Count;
            

            for (int i = 0; i < dgv_setting.Rows.Count; i++)
            {
                if (dgv_setting.Rows[i].Cells[7].Value != null)
                {
                    string inde = dgv_setting.Rows[i].Cells[7].Value.ToString();
                    int indx = Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value);
                    indexorder.Add(indx);
                    //intlise += indx.ToString();

                }
            }

             indexorder.Sort();

             for (int j = 0; j < indexorder.Count; j++)
             {

                 for (int i = 0; i < dgv_setting.Rows.Count; i++)
                 {
                      int indname=indexorder[j];
                      if (Convert.ToInt32(dgv_setting.Rows[i].Cells[7].Value) == indname)
                      {




                          if (dgv_setting.Rows[i].Cells[15].Value != null && dgv_setting.Rows[i].Cells[16].Value != null && dgv_setting.Rows[i].Cells[17].Value != null && dgv_setting.Rows[i].Cells[18].Value != null && dgv_setting.Rows[i].Cells[19].Value != null)
                          {
                              int r = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                              reportcolumn = dgv_setting.Rows[i].Cells[15].Value.ToString();
                              nametext = dgv_setting.Rows[i].Cells[10].Value.ToString();
                              /*if (dgv_rpt.Rows[i].Cells[3].Value==null)
                              {
                                  columntype = null;
                                  columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                              }
                              else if (dgv_rpt.Rows[i].Cells[3].Value != null)
                              {
                                  columntype = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                              }*/
                              columntype = dgv_setting.Rows[i].Cells[16].Value.ToString();
                              convertion = dgv_setting.Rows[i].Cells[17].Value.ToString();
                              qury = dgv_setting.Rows[i].Cells[4].Value.ToString();
                              deci = dgv_setting.Rows[i].Cells[5].Value.ToString();
                              wid = dgv_setting.Rows[i].Cells[6].Value.ToString();
                              ind = dgv_setting.Rows[i].Cells[7].Value.ToString();
                              colquery = dgv_setting.Rows[i].Cells[20].Value.ToString();
                              fcol1 = dgv_setting.Rows[i].Cells[21].Value.ToString();
                              fcol2 = scolumn;

                              total = dgv_setting.Rows[i].Cells[18].Value.ToString();
                              vis = dgv_setting.Rows[i].Cells[19].Value.ToString();
                              alies = dgv_setting.Rows[i].Cells[10].Value.ToString();


                              //MessageBox.Show(dgv_rpt.Rows[i].Cells[8].Value.ToString());



                              //voucherflg = "3000";



                              // MessageBox.Show(reportcolumn + nametext + columntype + flg);

                              // id = i + 1;




                              try
                              {
                                  if (dgv_setting.Rows[i].Cells[0].Value == null || dgv_setting.Rows[i].Cells[0].Value.ToString() == "" && nametext != "")
                                  {
                                      //roid = i;
                                      datb = 1;
                                      //int savchk = repsetting.Insertreport3000(i, reportcolumn, nametext, columntype, voucherflg);
                                      int savchk = repsetting.Insertfl_reportvchcolumn(i, reportcolumn, columntype, convertion, qury, deci, wid, ind, total, vis, nametext, voucherflg, colquery, fcol1, fcol2);
                                      MessageBox.Show("saved successfully");

                                  }

                                  else if (dgv_setting.Rows[i].Cells[1].Value != null && nametext != "")
                                  {
                                      datb = 2;
                                      roid = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                                      //  repsetting.Updatefl_report3000(roid, reportcolumn, nametext, columntype, voucherflg);
                                      repsetting.Updatefl_reportvchcolumn(roid, reportcolumn, columntype, convertion, qury, deci, wid, ind, total, vis, nametext, voucherflg, colquery, fcol1, fcol2);
                                      //MessageBox.Show("updated successfully");


                                  }

                                 /* else if (dgv_setting.Rows[i].Cells[15].Value != null && nametext == "")
                                  {
                                      datb = 3;
                                      roid = Convert.ToInt32(dgv_setting.Rows[i].Cells[0].Value);
                                      //repsetting.Delete(roid, voucherflg);

                                      repsetting.reportDelete(roid, voucherflg);
                                      dgv_setting.Rows[i].Cells[10].Value = null;

                                      //dgv_rpt.Rows.RemoveAt(i);
                                      id += i.ToString() + ",";
                                      // dgv_rpt.Rows.RemoveAt(i);
                                      //int cn = dgv_rpt.Rows.Count;


                                  }*/



                              }
                              catch
                              {

                              }














                          }
                      }

                 }
             }

           
            if (datb == 1)
            {
                MessageBox.Show("updated successfully");
            }
            else if (datb == 2)
            {
                MessageBox.Show("updated successfully");
            }
            else if (datb == 32)
            {
                MessageBox.Show("delete successfully");
            }
           /* int cou = dgv_setting.Rows.Count;
            // dgv_rpt.Rows.Clear();
            repsetting.getcolumnname1(dgv_setting, voucherflg);

            int couu = dgv_setting.Rows.Count;*/


            //dgv_setting.Columns[0].Visible = false;

           
            

           

        
        }
        private bool IsNumeric(string value)
        {
            double result;
            return double.TryParse(value, out result);
        }


        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }


      

       
        private void frm_setting_reportform_Load(object sender, EventArgs e)
        {

            QueryColumn = "where cte.fbid in(-1)";

            repsetting.getcolumnname1(dgv_setting, voucherflg, txt_where, txt_groupby, txt_orderby, scolumn,txt_fid);
           
            //dgv_setting.Columns[0].Visible = false;
          // btn_save.PerformClick();
            //dgv_repsetting.Columns[0].Width = 40;
           // saveperform();
            //repsetting.dtpe(dgv_setting);
           
           repsetting.settingdtpe(dgv_setting);
          

            //dgv_setting.DataSource = table;
           
             //_bindingSource.DataSource = table;
       // dgv_setting.DataSource = _bindingSource;
            
        }


       
        public void TriggerSaveAction()
        {


           
                isFormLoading = false;
                btn_save.PerformClick(); // Simulate the Save button click.
                



                isFormLoading = true;

            

               
        }

        private void dgv_setting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           /* if (e.ColumnIndex == dgv_setting.Columns["Index"].Index)
            {

                object selectedValue = dgv_setting.Rows[e.RowIndex].Cells["ColumnName"].Value;


                if (selectedValue == null || string.IsNullOrEmpty(selectedValue.ToString()))
                {
                    MessageBox.Show("Please select a value in the ComboBox first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }*/

            

        }
      //  private bool comboBoxSelected = false;
        private void dgv_setting_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.ColumnIndex == dgv_setting.Columns["ColumnName"].Index)
            //{
            //    MessageBox.Show("ComboBox column clicked");
            //}
            //else if (e.ColumnIndex == dgv_setting.Columns["Index"].Index)
            //{

            //    object selectedValue = dgv_setting.Rows[e.RowIndex].Cells["ColumnName"].Value;

            //    if (selectedValue == null || string.IsNullOrEmpty(selectedValue.ToString()))
            //    {
            //        MessageBox.Show("Please select a value in the ComboBox first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        dgv_setting.Rows[e.RowIndex].Cells["Index"].Value = DBNull.Value;
            //    }
            //    else
            //    {

            //        MessageBox.Show("Index column clicked");
            //    }
            //}


           /* if (e.ColumnIndex == dgv_setting.Columns["Index"].Index)
            {
                int currentRow = dgv_setting.CurrentCell.RowIndex;
                string selectedValue = dgv_setting.Rows[currentRow].Cells["ColumnName"].Value.ToString();
               // string val = selectedValue.ToString();

                if (selectedValue == null || selectedValue != "")
                {
                    MessageBox.Show("Please select a value in the ComboBox first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                    dgv_setting.Rows[e.RowIndex].Cells["Index"].Value = null;

                    return;
                }
            }*/

            /*if (e.ColumnIndex == dgv_setting.Columns["Index"].Index)
            {
                int currentRow = dgv_setting.CurrentCell.RowIndex;

                // Check if the cell value is null before attempting to convert it to a string
                object cellValue = dgv_setting.Rows[currentRow].Cells["ColumnName"].Value;

                if (cellValue == null || cellValue == DBNull.Value)
                {
                    MessageBox.Show("Please select a value in the ComboBox first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    dgv_setting.Rows[e.RowIndex].Cells["Index"].Value = null;

                    return;
                }

                string selectedValue = cellValue.ToString();
                // Rest of your code
            }*/



            //if (e.ColumnIndex == dgv_setting.Columns["Index"].Index)
            //{
            //    object selectedValue = dgv_setting.Rows[e.RowIndex].Cells["ColumnName"].Value;

            //    if (selectedValue == null || string.IsNullOrEmpty(selectedValue.ToString()))
            //    {
            //        MessageBox.Show("Please select a value in the ComboBox first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //        // Clear the index value
            //        dgv_setting.Rows[e.RowIndex].Cells["Index"].Value = null; 

            //        // Reset the flag when ComboBox is not selected
            //        comboBoxSelected = false;

            //        return;
            //    }
            //    else
            //    {
                  
            //        dgv_setting.Rows[e.RowIndex].Cells["Index"].Value = GetIndexValueBasedOnColumnName(selectedValue.ToString());

                   
            //        comboBoxSelected = true;
            //    }
            //}

        }


        private int GetIndexValueBasedOnColumnName(string columnName)
        {
           
            if (columnName == "Column1")
            {
                return 1;
            }
            else if (columnName == "Column2")
            {
                return 2;
            }

           
            return 0;
        }


        private void dgv_setting_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
           /* if (dgv_setting.Columns[e.ColumnIndex].Name == "ColumnName")
            {

                if (string.IsNullOrEmpty(e.FormattedValue.ToString()))
                {
                    MessageBox.Show("Items in ColumnName cannot be empty. Please select a valid item.");
                    e.Cancel = true;
                }
            }
            else if (dgv_setting.Columns[e.ColumnIndex].Name == "Index")
            {

                var columnNameIndex = dgv_setting.Columns["ColumnName"].Index;
                var columnNameCell = dgv_setting.Rows[e.RowIndex].Cells[columnNameIndex];

                if (columnNameCell.Value == null || string.IsNullOrEmpty(columnNameCell.Value.ToString()))
                {
                    MessageBox.Show("Please select a value in ColumnName before entering a value in Index.");
                    e.Cancel = true;
                    return;
                }
                else
                {
                    var indexValue = e.FormattedValue.ToString();
                }
            }*/
        }


        private bool IsDataValid()
        {
            List<string> validColumnNames = new List<string> { "Aggregation", "Query", "Width", "Index", "Total", "Visible", "Alias" };

            foreach (DataGridViewRow row in dgv_setting.Rows)
            {
                bool comboColumnSelected = false;
                string suggest = null;

                foreach (DataGridViewColumn column in dgv_setting.Columns)
                {
                    if (column.Name == "ColumName")
                    {
                        object comboCellValue = row.Cells[column.Index].Value;
                        if (comboCellValue != null && !string.IsNullOrWhiteSpace(comboCellValue.ToString()))
                        {
                            comboColumnSelected = true;
                        }
                    }
                    else if (validColumnNames.Contains(column.HeaderText))
                    {
                        object cellValue = row.Cells[column.Index].Value;

                        if (comboColumnSelected && (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString())))
                        {
                            suggest = column.HeaderText;
                            break;
                        }
                    }
                }

                if (suggest != null)
                {
                  

                    MessageBox.Show("Please enter a value in the '" + suggest + "' column.", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            return true;
        }

        private void dgv_setting_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            /*int row = dgv_setting.CurrentCell.RowIndex;
           
            if (dgv_setting.Rows[row].Cells[4].Value.ToString() != "")
            {
                repsetting.queryrun(dgv_setting.Rows[row].Cells[4].ToString());
                dgv_setting.CurrentCell = dgv_setting.Rows[row].Cells[4];
                dgv_setting.BeginEdit(true);
            }*/
        }

        private void dgv_setting_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_setting_Click(object sender, EventArgs e)
        {
            /* if (selectedRowIndex >= 0)
             {
                 // Delete the selected row
                 dgv_setting.Rows.RemoveAt(selectedRowIndex);
                 selectedRowIndex = -1; // Reset the selected row index

                 int a = deleteindex;
                 //repsetting.getcolumnname1(dgv_setting, voucherflg);


                 repsetting.reportDelete(a, voucherflg);
                
             }*/
           

        }

        private void dgv_setting_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
           
        }

        private void frm_setting_reportform_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void dgv_setting_MouseClick(object sender, MouseEventArgs e)
        {
           
        }

        private void dgv_setting_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {

                dgv_setting.ClearSelection();

                dgv_setting.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;

                ContextMenuStrip contextMenu = new ContextMenuStrip();
                //contextMenu.Items.Clear();
                contextMenu.Items.Add("Delete", null, DeleteCell);
                contextMenu.Show(dgv_setting, dgv_setting.PointToClient(Cursor.Position));
            }
        }


        private void DeleteCell(object sender, EventArgs e)
        {
            if (dgv_setting.SelectedCells.Count > 0)
            {
                int rowIndex = dgv_setting.SelectedCells[0].RowIndex;

                if (HasDataInRow(rowIndex))
                {
                    DataGridViewRow row = dgv_setting.Rows[rowIndex];

                    if (row.Cells[0].Value != null)
                    {
                        string delrow = row.Cells[0].Value.ToString();
                        DialogResult dialogresult = MessageBox.Show("You want to delete this " + delrow + ".", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialogresult == DialogResult.Yes)
                        {

                            dgv_setting.Rows.RemoveAt(rowIndex);
                            //MessageBox.Show("deleted successfully");
                            if (!string.IsNullOrEmpty(delrow))
                            {
                                int id = Convert.ToInt32(delrow);
                                fd.Add(id);
                                //barsetting.reportDelete(id);
                            }
                            
                        }
                        else
                        {
                            return;
                        }
                    }
                }
            }
           // MessageBox.Show("Deleted successfully");

           
        }

        private bool HasDataInRow(int rowIndex)
        {
            if (rowIndex < dgv_setting.Rows.Count)
         {
        DataGridViewRow row = dgv_setting.Rows[rowIndex];
        foreach (DataGridViewCell cell in row.Cells)
        {
            if (cell.Value != null && !string.IsNullOrEmpty(cell.Value.ToString().Trim()) || string.IsNullOrEmpty(cell.Value.ToString().Trim()))
            {
                return true;
            }
        }
    }
    return false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //DataGridView dgv = dgv_setting;
            try
            {
                if (dgv_setting.SelectedRows.Count > 0)
                {
                    int index = dgv_setting.SelectedRows[0].Index;
                   
                    if (index < dgv_setting.Rows.Count - 2) // Check if it's not the last row
                    {
                        DataGridViewRow rowToMove = dgv_setting.Rows[index];
                        DataGridViewRow rowBelow = dgv_setting.Rows[index + 1];

                        // Swap the cells' values of the two rows
                        for (int i = 0; i < rowToMove.Cells.Count; i++)
                        {
                            if (i != 0)
                            {
                                object tempValue = rowToMove.Cells[i].Value;
                                rowToMove.Cells[i].Value = rowBelow.Cells[i].Value;
                                rowBelow.Cells[i].Value = tempValue;
                            }
                        }

                        // Optionally, you can also update the underlying data source if you are using one.

                        // Adjust the selection and scroll to the moved row
                       
                            dgv_setting.ClearSelection();
                            dgv_setting.Rows[index + 1].Selected = true;
                            dgv_setting.FirstDisplayedScrollingRowIndex = index + 1;
                        
                       
                    }
                    else
                    {
                       
                        MessageBox.Show("last row can't movedown ", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;

                    }
                    
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Error: ", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }




        private void btn_up_Click(object sender, EventArgs e)
        {
           /* DataTable dtTemp = dgv_setting.DataSource as DataTable;
             DataRow drLocal = null;
            
                drLocal = dtTemp.NewRow();
              dtTemp.Rows.Add(drLocal);
            
            
            int c = dgv_setting.Rows.Count;
            int cc = dtTemp.Rows.Count;
            rowindex = dgv_setting.SelectedCells[0].OwningRow.Index;
              dtTemp.Rows.RemoveAt(rowindex);
              dtTemp.Rows.InsertAt(dtTemp.Rows[0], rowindex - 1);

            dgv_setting.Rows[rowindex - 1].Selected = true;*/
            /*DataTable dtTemp = dgv_setting.DataSource as DataTable;

            // Check if there are rows in the DataTable
            if (dtTemp != null && dtTemp.Rows.Count > 0)
            {
                // Get the selected row index
                int rowindex = dgv_setting.SelectedCells[0].OwningRow.Index;

                // Check if rowindex is greater than 0 and less than the number of rows
                if (rowindex >= 0 && rowindex < dtTemp.Rows.Count)
                {
                    // Store the selected row data
                    DataRow selectedRow = dtTemp.Rows[rowindex];

                    // Create a new row and copy values from the selected row
                    DataRow newRow = dtTemp.NewRow();
                    newRow.ItemArray = selectedRow.ItemArray;

                    // Remove the selected row
                    dtTemp.Rows.RemoveAt(rowindex);

                    // Insert the new row back at rowindex - 1 to move it up
                    dtTemp.Rows.InsertAt(newRow, Math.Max(0, rowindex - 1));

                    // Select the row at the new position
                    dgv_setting.Rows[Math.Max(0, rowindex - 1)].Selected = true;
                }
            }*/
           
    // Get the selected row index
            try
            {
                
                    if (dgv_setting.SelectedRows.Count > 0)
                    {
                        int index = dgv_setting.SelectedRows[0].Index;

                        if (index > 0  && index<dgv_setting.Rows.Count-1)
                        {
                            DataGridViewRow rowToMove = dgv_setting.Rows[index];
                            DataGridViewRow rowAbove = dgv_setting.Rows[index - 1];

                            // Swap the cells' values of the two rows
                            for (int i = 0; i < rowToMove.Cells.Count; i++)
                            {
                                if (i != 0)
                                {
                                    object tempValue = rowToMove.Cells[i].Value;
                                    rowToMove.Cells[i].Value = rowAbove.Cells[i].Value;
                                    rowAbove.Cells[i].Value = tempValue;
                                }
                            }

                            // Optionally, you can also update the underlying data source if you are using one.

                            // Adjust the selection and scroll to the moved row
                            dgv_setting.ClearSelection();
                            dgv_setting.Rows[index - 1].Selected = true;
                            dgv_setting.FirstDisplayedScrollingRowIndex = index - 1;
                        }
                        else
                        {
                            
                            MessageBox.Show("empty column", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                

            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Error: ", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
             //_bindingSource.MoveRowUp();
         
           // DataGridView dgv = dgv_setting;
            
            /*int totalRows = dgv_setting.Rows.Count;
            rowindex = dgv_setting.SelectedCells[0].OwningRow.Index;
            DataRow drLocal = null;
            
                drLocal = table.NewRow();
                drLocal[0] = dgv_setting.Rows[rowindex].Cells[0].Value;
                drLocal[1] = dgv_setting.Rows[rowindex].Cells[1].Value;
                drLocal[2] = dgv_setting.Rows[rowindex].Cells[2].Value;
                drLocal[3] = dgv_setting.Rows[rowindex].Cells[3].Value;
                drLocal[4] = dgv_setting.Rows[rowindex].Cells[4].Value;
                drLocal[5] = dgv_setting.Rows[rowindex].Cells[5].Value;
                drLocal[6] = dgv_setting.Rows[rowindex].Cells[6].Value;
                drLocal[7] = dgv_setting.Rows[rowindex].Cells[7].Value;
                drLocal[8] = dgv_setting.Rows[rowindex].Cells[8].Value;
                drLocal[9] = dgv_setting.Rows[rowindex].Cells[9].Value;
                drLocal[10] = dgv_setting.Rows[rowindex].Cells[10].Value;
                drLocal[11] = dgv_setting.Rows[rowindex].Cells[11].Value;
                drLocal[12] = dgv_setting.Rows[rowindex].Cells[12].Value;

                drLocal[13] = dgv_setting.Rows[rowindex].Cells[13].Value;
                drLocal[14] = dgv_setting.Rows[rowindex].Cells[14].Value;
                drLocal[15] = dgv_setting.Rows[rowindex].Cells[15].Value;
                drLocal[16] = dgv_setting.Rows[rowindex].Cells[16].Value;
                drLocal[17] = dgv_setting.Rows[rowindex].Cells[17].Value;
                drLocal[18] = dgv_setting.Rows[rowindex].Cells[18].Value;
                drLocal[19] = dgv_setting.Rows[rowindex].Cells[19].Value;

                drLocal[20] = dgv_setting.Rows[rowindex].Cells[20].Value;
                drLocal[21] = dgv_setting.Rows[rowindex].Cells[21].Value;
                //drLocal[22] = dr.Cells[22].Value;
                table.Rows.Add(drLocal);
            

          
            table.Rows.RemoveAt(rowindex);
            table.Rows.InsertAt(drLocal, rowindex - 1);

            dgv_setting.Rows[rowindex - 1].Selected = true;*/
        }
        private DataRow CloneDataRowWithNullCheck(DataRow sourceRow)
        {
            if (sourceRow == null)
            {
                return null;
            }

            // Create a new row with the same structure
            DataRow newRow = sourceRow.Table.NewRow();

            // Copy values from the source row to the new row
            for (int i = 0; i < sourceRow.ItemArray.Length; i++)
            {
                newRow[i] = sourceRow[i];
            }

            return newRow;
        }
        private bool IsRowEmpty(DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {

                if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString()))
                {
                    return false;
                }
            }
            return true;
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgv_setting_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void dgv_setting_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is System.Data.ConstraintException &&
       e.ColumnIndex == 0)
            {
                // Handle the error, you can display a custom error message
               
                MessageBox.Show("Cannot set 'freportid' to be null. Please use DBNull instead.", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Optionally, you can cancel the DataGridView's default error handling
                e.ThrowException = false;
            }
        }

        private void dgv_setting_EditModeChanged(object sender, EventArgs e)
        {

        }

        private void dgv_setting_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            // Check if the editing control is ComboBox
            if (e.Control is ComboBox)
            {
                ComboBox comboBox = e.Control as ComboBox;

                // Remove previous event handler if exists
                comboBox.KeyDown -= ComboBox_KeyDown;

                // Attach KeyDown event handler
                comboBox.KeyDown += ComboBox_KeyDown;
                comboBox.DropDownStyle = ComboBoxStyle.DropDown; // Allow typing
                comboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend; // Enable auto-complete
                comboBox.AutoCompleteSource = AutoCompleteSource.ListItems; // Auto-complete from list items
            }
        }

        private void ComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if user pressed a printable character
            ComboBox comboBox = sender as ComboBox;
        }
        private void ComboBox_TextChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                // Get the DataGridViewRow containing the ComboBox
                DataGridViewRow row = dgv_setting.CurrentRow;

                // Get the entered text
                string searchText = comboBox.Text;

                // Get the index of the column associated with the ComboBox
                int columnIndex = dgv_setting.Columns[comboBox.Name].Index;

                // Filter the items in the ComboBox based on the entire DataGridView's data source
                comboBox.DroppedDown = true; // Ensure dropdown is open
                comboBox.Items.Clear();
                foreach (DataGridViewRow dgvRow in dgv_setting.Rows)
                {
                    object item = dgvRow.Cells[columnIndex].Value;
                    if (item != null)
                    {
                        string itemName = item.ToString();
                        if (itemName.ToLower().Contains(searchText.ToLower()))
                        {
                            comboBox.Items.Add(itemName);
                        }
                    }
                }
            }
        }

        private void tab_control_setting_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tab_control_setting.SelectedIndex==0)
            {
                btn_up.Visible = true;
                btn_down.Visible = true;
            }
            else
            {
                btn_up.Visible = false;
                btn_down.Visible = false;
            }
        }

        private void dgv_setting_ControlAdded(object sender, ControlEventArgs e)
        {
         
        }

        private void dgv_setting_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void frm_setting_reportform_Shown(object sender, EventArgs e)
        {
            try
            {
                dgv_setting.Columns[15].HeaderText = "Column name";
            }
            catch
            {

            }
            try
            {
                dgv_setting.Columns[16].HeaderText = "Aggregate";
            }
            catch
            {

            }
            try
            {
                dgv_setting.Columns[17].HeaderText = "Conversion";
            }
            catch
            {

            }
            try
            {
                dgv_setting.Columns[4].HeaderText = "Query";
            }
            catch
            {

            }


            try
            {
                dgv_setting.Columns[5].HeaderText = "Decimal";
            }
            catch
            {

            }

            try
            {
                dgv_setting.Columns[6].HeaderText = "Width";
            }
            catch
            {

            }

            try
            {
                dgv_setting.Columns[7].HeaderText = "Index";
            }
            catch
            {

            }

            try
            {
                dgv_setting.Columns[10].HeaderText = "Alias";
            }
            catch
            {

            }


        }
    }
}
