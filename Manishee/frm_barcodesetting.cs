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
    public partial class frm_barcodesetting : Form
    {

        public static frm_barcodesetting instance;
        Ibarcodesetting barsetting = new fl_barcode();
        Ibarcdfilesetting pntsetting = new fl_Xmlfile();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        Iemailtemplate dlist = new fl_emailtemplate();
        Ireportsetting report = new fl_reportsetting();
        ICommonFunctions icomon = new CommonFunctionClass();
        public String transuser = "";

     private bool validationFailed = false;
        string overall = "";
        int flg = 1;
      
        string vchtype = "";
        string clk = "";
        List<int> fd = new List<int>();
        bool svebtnclk = false;

        List<string> Rcontrol = new List<string>();
        int saveflag = 0;
        int editflag = 0;
        int deleteflg = 0;
      
        public frm_barcodesetting()
        {
            /*vchtype = fvtype;
            clk = "1";*/
            InitializeComponent();
            dgv_bar.DataError += dgv_bar_DataError;
            dgv_bar.CellMouseClick += dgv_bar_CellMouseClick;
            dgv_bar.CellValidating += dgv_bar_CellValidating;
            dgv_bar.EditingControlShowing += dgv_bar_EditingControlShowing;
          
        }

        private void frm_barcodesetting_Load(object sender, EventArgs e)
        {
            
            /*try
            {
                if (frm_main.instance.usrid == "1")
                {
                    saveflag = 1;
                    editflag = 1;
                    deleteflg = 1;
                    
                }
                else
                {
                    
                    //foreach (Control c in pnl_top.Controls)
                    //{

                  string bn = "";

                    bn = frm_main.instance.lbl_rights.Text;
                    string[] separators = { ";" };
                    String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int a = strlist.Count();

                    //if (c.GetType() == typeof(Button))
                    //{
                    for (int i = 0; i < a; i++)
                    {
                        //var parts = c.Name.Split('_');
                        //string nme = string.Join("_", parts.Skip(1));
                        //if (nme == "save")
                        //{

                        if (strlist[i] == "BarcodeSetting,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "BarcodeSetting,edit")
                        {
                            editflag = 1;


                        }
                        else if(strlist[i] =="BarcodeSetting,delete")
                        {
                            deleteflg = 1;
                        }
                        //}

                    }
                    //}
                    //}
                }


            }
            catch
            {

            }*/

            //barsetting.LoadmasterForDgvCmb(fvouchertype);


            barsetting.getsetting(dgv_bar);


            //2026//
            /*
            dlist.LoadVoucherType(cmb_vouchertype);
            */
            //2026//

            //2026//
            icomon.LoadVoucherType(cmb_vouchertype);
            //2026//


            cmb_vouchertype.SelectedIndex = 1;

            try
            {
                xmlfilegridviewload();
            }
            catch { }

            Rcontrol=barsetting.rolecontrol();

        }
        private void dgv_bar_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Add breakpoint or logging to identify the specific error details
        }



        private void xmlfilegridviewload()
        {
            overall = "";
            try
            {
                pntsetting.loadbarcode(dgv_barcodefile);
            }
            catch { }
        }

        private void dgv_bar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {

                dgv_bar.ClearSelection();

                dgv_bar.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;

                ContextMenuStrip contextMenu = new ContextMenuStrip();
                //contextMenu.Items.Clear();
                contextMenu.Items.Add("Delete", null, DeleteCell);
                contextMenu.Show(dgv_bar, dgv_bar.PointToClient(Cursor.Position));
            }
        }


        private void DeleteCell(object sender, EventArgs e)
        {
          
                if (dgv_bar.SelectedCells.Count > 0)
                {
                    int rowIndex = dgv_bar.SelectedCells[0].RowIndex;

                    if (HasDataInRow(rowIndex))
                    {
                        DataGridViewRow row = dgv_bar.Rows[rowIndex];

                        if (row.Cells[0].Value != null)
                        {
                            string delrow = row.Cells[0].Value.ToString();
                            DialogResult dialogresult = MessageBox.Show("You want to delete this " + delrow + ".", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (dialogresult == DialogResult.Yes)
                            {

                                dgv_bar.Rows.RemoveAt(rowIndex);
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

           
        }


        private bool HasDataInRow(int rowIndex)
        {
            if (rowIndex < dgv_bar.Rows.Count)
            {
                DataGridViewRow row = dgv_bar.Rows[rowIndex];
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && !string.IsNullOrEmpty(cell.Value.ToString().Trim()))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            svebtnclk = true;


            


            int rowCount = dgv_bar.Rows.Count - 1;
            for (int currentRow = 0; currentRow < rowCount; currentRow++)
            {
                DataGridViewRow rowToCompare = dgv_bar.Rows[currentRow];

                // Validation for Index
                // Check for duplicates in the "Index" column



                //Completed Index


                //Validate for Alias
                // Check for duplicates in the "Alias" column

                if (rowToCompare.Cells[2].Value != null)
                {
                    string aliasToCompare = rowToCompare.Cells[2].Value.ToString().Trim();

                    for (int otherRow = currentRow + 1; otherRow < dgv_bar.Rows.Count; otherRow++)
                    {
                        DataGridViewRow rowToCheckAlias = dgv_bar.Rows[otherRow];

                        if (rowToCheckAlias.Cells[2].Value != null)
                        {
                            string aliasToCheck = rowToCheckAlias.Cells[2].Value.ToString().Trim();

                            // Perform case-insensitive comparison for duplicate aliases
                            if (string.Equals(aliasToCompare, aliasToCheck, StringComparison.OrdinalIgnoreCase))
                            {
                                MessageBox.Show("Duplicate data found in Barlname column: " + aliasToCheck + " already inserted");

                                // Highlight the cell with the duplicate alias
                                dgv_bar.CurrentCell = rowToCheckAlias.Cells[2];
                                dgv_bar.BeginEdit(true);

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

           for(int i=0;i<dgv_bar.Rows.Count-1;i++)
            {
                for(int j=0;j<dgv_bar.Columns.Count;j++)
                {
                    if (j > 2  && j<8)
                    {
                        if (dgv_bar.Rows[i].Cells[1].Value != null && dgv_bar.Rows[i].Cells[2].Value.ToString() != "")
                        {
                        string value = dgv_bar.Rows[i].Cells[j].Value.ToString();

                        if (string.IsNullOrEmpty(value)) // Checking if value is empty
                        {
                            MessageBox.Show("Cell value cannot be empty.");
                            dgv_bar.CurrentCell = dgv_bar.Rows[i].Cells[j]; // Set focus back to the cell
                            dgv_bar.BeginEdit(true);
                            validationFailed = true;
                            return;// Set validation failed flag
                        }
                        else
                        {
                            double doubleNumber;
                            if (!double.TryParse(value, out doubleNumber))
                            {
                                MessageBox.Show("Please enter a valid number.");

                                dgv_bar.CurrentCell = dgv_bar.Rows[i].Cells[j]; // Set focus back to the cell
                                dgv_bar.BeginEdit(true);
                                validationFailed = true; // Set validation failed flag
                                return;

                            }
                        }
                        }
                    }
                   /* if (dgv_bar.Rows[i].Cells[1].Value != null && dgv_bar.Rows[i].Cells[2].Value.ToString() != "")
                    {
                        if (dgv_bar.Rows[i].Cells[8].Value.ToString() == "")
                        {

                            MessageBox.Show("Please select a value for maincolum.");
                            dgv_bar.CurrentCell = dgv_bar.Rows[i].Cells[8];
                            dgv_bar.CurrentCell.Selected = true;
                            dgv_bar.BeginEdit(true);
                            ((ComboBox)dgv_bar.EditingControl).DroppedDown = true;
                            return;
                        }
                        if (dgv_bar.Rows[i].Cells[9].Value.ToString() == "")
                        {

                            MessageBox.Show("Please select a value for customise1.");
                            dgv_bar.CurrentCell = dgv_bar.Rows[i].Cells[9];
                            dgv_bar.CurrentCell.Selected = true;
                            dgv_bar.BeginEdit(true);
                            ((ComboBox)dgv_bar.EditingControl).DroppedDown = true;
                            return;
                        }
                        if (dgv_bar.Rows[i].Cells[10].Value.ToString() == "")
                        {

                            MessageBox.Show("Please select a value for rate.");
                            dgv_bar.CurrentCell = dgv_bar.Rows[i].Cells[10];
                            dgv_bar.CurrentCell.Selected = true;
                            dgv_bar.BeginEdit(true);
                            ((ComboBox)dgv_bar.EditingControl).DroppedDown = true;
                            return;
                        }
                    }*/
                   
                }
            }

         
        




            string fvouchertype = "";
            string fbarlname = "";
            string wid = "";
            string hight = "";
            string leftmargin = "";
            string gap = "";
            string fhorizontal = "";
            string fvertical = "";
            string fcol1 = "";
            string fcol2 = "";
            int datb = 1;
            int r = 0;
            int Upprocess = 0;
            int curdgvcnt = dgv_bar.Rows.Count;
            int dgvcnt = curdgvcnt - 1;
            int mid = barsetting.Tcount();


          

           

                for (int i = 0; i < dgv_bar.Rows.Count; i++)
                {
                    //  int indname = indexorder[j];


                    if (dgv_bar.Rows[i].Cells[1].Value != null && dgv_bar.Rows[i].Cells[2].Value != null)
                    {
                        //int r = Convert.ToInt32(dgv_bar.Rows[i].Cells[0].Value.ToString());
                        fvouchertype = dgv_bar.Rows[i].Cells[1].Value.ToString();

                        //string flbarname = barsetting.barname(Convert.ToInt32(fvouchertype));
                        fbarlname = dgv_bar.Rows[i].Cells[2].Value.ToString();

                        wid = dgv_bar.Rows[i].Cells[3].Value.ToString();
                        hight = dgv_bar.Rows[i].Cells[4].Value.ToString();
                        leftmargin = dgv_bar.Rows[i].Cells[5].Value.ToString();
                        gap = dgv_bar.Rows[i].Cells[6].Value.ToString();
                        fhorizontal = dgv_bar.Rows[i].Cells[7].Value.ToString();
                        fvertical = dgv_bar.Rows[i].Cells[8].Value.ToString();
                        fcol1 = dgv_bar.Rows[i].Cells[9].Value.ToString();
                        fcol2 = dgv_bar.Rows[i].Cells[10].Value.ToString();


                        //MessageBox.Show(dgv_rpt.Rows[i].Cells[8].Value.ToString());



                        //voucherflg = "3000";



                        // MessageBox.Show(reportcolumn + nametext + columntype + flg);

                        // id = i + 1;



                        try
                        {
                           

                                if (dgv_bar.Rows[i].Cells[0].Value == null || dgv_bar.Rows[i].Cells[0].Value.ToString() == "" && fvouchertype != "")
                                {
                                    


                                    datb = 1;
                                    //int savchk = repsetting.Insertreport3000(i, reportcolumn, nametext, columntype, voucherflg);
                                    int savchk = barsetting.Insertfl_barcode(0, fvouchertype, fbarlname, wid, hight, leftmargin, gap, fhorizontal, fvertical, fcol1, fcol2);
                                    //mfrm.StartPosition = FormStartPosition.CenterScreen;
                                    // mfrm.ShowDialog();




                                }
                         

                                else if (dgv_bar.Rows[i].Cells[1].Value != null && fvouchertype != "")
                            {

                               


                                datb = 2;
                                r = Convert.ToInt32(dgv_bar.Rows[i].Cells[0].Value);
                                //  repsetting.Updatefl_report3000(roid, reportcolumn, nametext, columntype, voucherflg);
                                barsetting.Updatefl_barcode(r, fvouchertype, fbarlname, wid, hight, leftmargin, gap, fhorizontal, fvertical, fcol1, fcol2);



                                //MessageBox.Show("updated successfully");


                            }

                      
                       

                            /*else if (dgv_bar.Rows[i].Cells[0].Value != null && dgv_bar.Rows[i].Cells[1].Value == null && dgv_bar.Rows[i].Cells[2].Value == null && dgv_bar.Rows[i].Cells[3].Value == null && dgv_bar.Rows[i].Cells[4].Value == null)
                             {
                                 datb = 3;
                                int roid = Convert.ToInt32(dgv_bar.Rows[i].Cells[0].Value);
                                 //repsetting.Delete(roid, voucherflg);

                                barsetting.reportDelete(roid);
                                // dgv_setting.Rows[i].Cells[10].Value = null;

                                 //dgv_rpt.Rows.RemoveAt(i);
                                // id += i.ToString() + ",";
                                 // dgv_rpt.Rows.RemoveAt(i);
                                 //int cn = dgv_rpt.Rows.Count;


                             }*/



                        }
                        catch
                        {

                        }
}


                

            }
                

            if (fd.Count != 0)
            {
                for (int d = 0; d < fd.Count; d++)
                {

                    barsetting.reportDelete(fd[d]);
                }
                // MessageBox.Show("delete successfully");
            }

            if (datb == 1)
            {
                mfrm.StartPosition = FormStartPosition.CenterScreen;
                mfrm.ShowDialog();
                 barsetting.getsetting(dgv_bar);
                 fd.Clear();
            }
            else if (datb == 2)
            {
                mfrmu.StartPosition = FormStartPosition.CenterScreen;
                mfrmu.ShowDialog();
               barsetting.getsetting(dgv_bar);
               fd.Clear();
            }
            else if (datb == 32)
            {
                MessageBox.Show("delete successfully");
            }

        }

        private void btn_close_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_bar_CellMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void btn_filesve_Click(object sender, EventArgs e)
        {
            int act = 0;
            int setdef = 0;


            int masterid = 0;
            try
            {

                masterid = int.Parse(txt_mid.Text);
            }

            catch
            {
                masterid = 0;

            }

            //
            //if (masterid == 0)
            //{
            //    if (saveflag == 0)
            //    {
            //        MessageBox.Show("You dont have rights to save this Name", "Manishee - Barcode Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //        return;
            //    }
            //}
            //else if (masterid > 0)
            //{
            //    if (editflag == 0)
            //    {
            //        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Barcode Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //        return;
            //    }
            //}
            //

           
            // Regex.IsMatch(txt_name.Text, @"^[\w]+$");
            //txt_name.Text = " ^([A-Z][a-z]+)+$";
            //  Regex myRegex = new Regex(txt_name.Text, RegexOptions.IgnoreCase);
            //Regex.IsMatch(txt_name.Text, @"^[\w]+$");
            if (txt_name.Text.ToUpper() == "DEFAULT")
            {
                MessageBox.Show("This name is not allowed", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Focus();
                return;
            }
            if (txt_name.Text == "")
            {
                MessageBox.Show("Enter Name", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_name.Focus();
                return;
            }

            if (overall == "")
            {
                lbl_mulf.Text = "";
                // lbl_mulf.Text
                MessageBox.Show("Choose File", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }



            String chkdup = pntsetting.CheckDuplicate(txt_name.Text.Trim(), masterid, "barcodefilesExists");

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee");

                return;
            }

            // int  indexquery = report.index(cmb_vouchertype.SelectedValue);
            if (cmb_vouchertype.Text == "")
            {
                MessageBox.Show("Select VoucherType", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            string voucher = cmb_vouchertype.SelectedValue.ToString();


            int vchr = Convert.ToInt32(voucher);

            if (flg == 1)
            {

                if (masterid == 0)
                {

                    
                    try
                    {

                        


                                //roid = i;
                                int savchk = pntsetting.Insertbarcodefile(masterid, vchr, txt_name.Text, overall, "", "", "", lbl_mulf.Text);


                                if (savchk > 0)
                                {
                                    mfrm.StartPosition = FormStartPosition.CenterScreen;
                                    mfrm.ShowDialog();
                                    Clear();
                                    xmlfilegridviewload();
                                    //gridviewload();
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Save Failed", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }

                          
                        

                        
                    }

                    catch { }


                }
                else if (masterid > 0)
                {
                    try
                    {

                       

                                //roid = i;
                                bool updflg = false;

                                updflg = pntsetting.Updatebarcodefile(masterid, vchr, txt_name.Text, overall, "", "", "", lbl_mulf.Text);

                                if (updflg == true)
                                {
                                    mfrmu.StartPosition = FormStartPosition.CenterScreen;
                                    mfrmu.ShowDialog();
                                    Clear();
                                    xmlfilegridviewload();
                                    // gridviewload();
                                    return;
                                }
                                else
                                {
                                    MessageBox.Show("Update Failed", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                } 
                         
                        
                       
                    }





                    catch { }

                }
            }
        }

        private void btn_flieclear_Click(object sender, EventArgs e)
        {
            Clear();
            xmlfilegridviewload();
        }

        private void btn_fileclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_name_search_Click(object sender, EventArgs e)
        {

        }

        private void btn_choosefiles_Click(object sender, EventArgs e)
        {
            lbl_mulf.Text = pntsetting.file();
            overall = pntsetting.filecontent();
        }

        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                pntsetting.GetfileList(dgv_barcodefile, "ffilename", txt_name_search.Text, "fl_barcodefile");

            }
            catch { }
        }



        private void ClearTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is TextBox)
                        (control as TextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);




        }
        private void ClearCombobox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is ComboBox)
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

        }
        private void Clear()
        {
            ClearCombobox();
            ClearTextbox();
            lbl_mulf.Text = "";
            overall = "";
       
        }

        private void dgv_barcodefile_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_barcodefile.CurrentRow.Index;
            }
            catch { }

            String mid = "";
            try
            {
                mid = dgv_barcodefile.Rows[index].Cells["fmasterid"].Value.ToString();
                txt_mid.Text = mid;
            }
            catch { }
            try
            {
                //get data from table and load data in the form
                int masid = Convert.ToInt32(txt_mid.Text);
                bool gettaxmaster = pntsetting.getfile(masid, txt_mid, txt_name, overall, lbl_mulf, cmb_vouchertype);
                overall = pntsetting.xmlstring();
                //MessageBox.Show(overall);
                if (overall == "")
                {
                    lbl_mulf.Text = "";
                }
            }
            catch { }
        }

        private void frm_barcodesetting_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_name.Focus();
            }
            catch { }
            try
            {
                this.dgv_barcodefile.Columns["fmasterid"].Visible = false;
                this.dgv_barcodefile.Columns["fvoucherindex"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_barcodefile.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            catch { }
        }

        private void dgv_bar_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_bar_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dgv_bar_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
            {

               /* if (validationFailed)
                {
                    validationFailed = false;
                    return;
                }

                if (dgv_bar.CurrentCell != null && dgv_bar.CurrentCell.ColumnIndex > 2 && dgv_bar.IsCurrentCellInEditMode)
                {
                    int col = dgv_bar.CurrentCell.ColumnIndex;
                    int row = dgv_bar.CurrentRow.Index;

                    string value = dgv_bar.Rows[row].Cells[col].ToString(); 

                    if (string.IsNullOrEmpty(value)) // Checking if value is empty
                    {
                        MessageBox.Show("Cell value cannot be empty.");
                        dgv_bar.CurrentCell = dgv_bar.Rows[row].Cells[col]; // Set focus back to the cell
                        dgv_bar.BeginEdit(true);
                        validationFailed = true; // Set validation failed flag
                        e.Cancel = true; // Prevent cell from losing focus
                    }
                    else
                    {
                        double doubleNumber;
                        if (!double.TryParse(value, out doubleNumber))
                        {
                            MessageBox.Show("Please enter a valid number.");
                            dgv_bar.BeginEdit(true);
                            dgv_bar.CurrentCell = dgv_bar.Rows[row].Cells[col]; // Set focus back to the cell
                            dgv_bar.Rows[row].Cells[col].Value=null ; // Clear the cell value
                            validationFailed = true; // Set validation failed flag
                            e.Cancel = true; // Prevent cell from losing focus
                        }
                    }
                }*/

}

        private void dgv_bar_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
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

        private void dgv_bar_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void dgv_bar_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
        }

    }

