using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Linq;
using System.Collections.Specialized;
using System.Windows.Forms.VisualStyles;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;

namespace Manishee
{
    public partial class frm_vendorbisswiseageing : Form
    {

        //ICommonFunctions icomon = new CommonFunctionClass();
        Ivendorbillwiseageing CusBage = new VendorBWaeging();
        ICommonFunctions icommon = new CommonFunctionClass();
        DataTable customertable = new DataTable();
        frm_message mfrmu1 = new frm_message("Export Sucessfully");
        int flag = 0;
        private int currentPageIndex = 0;
        private int rowsPerPage = 22;
        private int totalRows = 0;
        private int totalPages = 0;

        string voucherflg = "";
        string findte = "";
        string stringBeforeChar = "";
        string stringAfterChar = "";
        string stringBeforeChar1 = "";
        string stringAfterChar1 = "";
        int vtype = 0;
        int finyid = 0;
        string date1 = "";
        string date2 = "";
        string customercondition = "";
        string costcentercondition = "";

        int vindex = 0;
        string vno = "";
        int fid = 0;
        int pageflg = 0;
      
        public frm_vendorbisswiseageing(Label findt, string x)
        {
            InitializeComponent();

            voucherflg = x;

            vtype = Convert.ToInt32(voucherflg);
            findte = findt.Text;
            // settingqury = mainqury;

            string todt = findte.Substring(findte.IndexOf("-") + 1);
            string todt1 = todt.Substring(todt.IndexOf(" ") + 1);
            stringAfterChar1 = todt1.Substring(todt1.IndexOf("(") + 1);

            stringBeforeChar1 = stringAfterChar1.Substring(0, stringAfterChar1.IndexOf(")"));

            string stringAfterChar = findte.Substring(findte.IndexOf("(") + 1);


            stringBeforeChar = stringAfterChar.Substring(0, stringAfterChar.IndexOf(")"));
        }

        private void frm_vendorbisswiseageing_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;


            
            CusBage.LoadCustomermasterSITS(cmb_customer);
            CusBage.LoadcostcenterSITS(cmb_costcenter);
            cmb_dtformat.SelectedIndex = 0;
        }

        private void gridviewload()
        {

            DateTime dtime = new DateTime();
            DateTime dtime2 = new DateTime();
            costcentercondition = "";
            customercondition = "";
            int costcenternameparentid = 0;
            int costcenternamegrouid = 0;
            dtime = dt_frmdt.Value.Date;
            dtime2 = dt_todate.Value.Date;
            date1 = dtime.ToString("yyyy-MM-dd");
            date2 = dtime2.ToString("yyyy-MM-dd");
            int parentid = 0;
            int grouid = 0;




            if (cmb_customer.SelectedIndex != 0)
            {
                string wmid = cmb_customer.SelectedValue.ToString();
                if (wmid != "")
                {





                    // table.Clear();

                    var cname = cmb_customer.SelectedItem;
                    DataRowView selectedRow = cmb_customer.SelectedItem as DataRowView;

                    if (selectedRow != null)
                    {

                        cname = selectedRow["Name"];
                    }

                    string group = CusBage.parentcustomername(cname.ToString());

                    string[] parts = group.Split(',');
                    int cn = parts.Count();
                    for (int i = 0; i < cn; i++)
                    {
                        if (i == 0)
                        {
                            grouid = Convert.ToInt32(parts[i].ToString());


                        }
                        else
                        {
                            parentid = Convert.ToInt32(parts[i].ToString());
                        }

                    }


                }
            }

            if (cmb_costcenter.SelectedIndex != 0)
            {

                var costcentername = cmb_costcenter.SelectedItem;
                DataRowView costcenternameselectedRow = cmb_costcenter.SelectedItem as DataRowView;

                if (costcenternameselectedRow != null)
                {

                    costcentername = costcenternameselectedRow["Name"];
                }

                string costcenternamegroup = CusBage.parentcostcentername(costcentername.ToString());

                string[] costcenternameparts = costcenternamegroup.Split(',');
                int costcenternamecn = costcenternameparts.Count();
                for (int i = 0; i < costcenternamecn; i++)
                {
                    if (i == 0)
                    {
                        costcenternamegrouid = Convert.ToInt32(costcenternameparts[i].ToString());


                    }
                    else
                    {
                        costcenternameparentid = Convert.ToInt32(costcenternameparts[i].ToString());
                    }

                }

            }


            if (grouid == 1)
            {
                customercondition = CusBage.childget(parentid);

                if (customercondition != "")
                {
                    customercondition = customercondition.Substring(0, customercondition.LastIndexOf(","));
                }
                else if (customercondition == "")
                {
                    dgv_customerbillwise.DataSource = null;

                    dgv_customerbillwise.Rows.Clear();
                    return;
                }
            }
            else if (cmb_customer.SelectedIndex > 0)
            {
                string wmid = cmb_customer.SelectedValue.ToString();
                if (wmid != "" && cmb_customer.SelectedIndex > 0)
                {
                    DataTable table = new DataTable();
                    table = icommon.LoadChainGroupForReport(wmid, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                    int co = table.Rows.Count;
                    DataRow row = table.Rows[0];
                    string s = row["fMasterId"].ToString();

                    if (s != "")
                    {
                        string[] separatorss = { "," };
                        String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int fs = strlistt.Count();

                        for (int c = 0; c < fs; c++)
                        {
                            customercondition += strlistt[c].ToString() + " ,";
                        }

                        customercondition = customercondition.Substring(0, customercondition.LastIndexOf(","));
                        // comb = condition;

                    }
                    else if (s == "")
                    {
                        customercondition = "";
                        //comb = condition;
                    }
                }
            }


            if (costcenternamegrouid == 1)
            {
                costcentercondition = CusBage.costcenterchildget(costcenternameparentid);
                if (costcentercondition != "")
                {
                    costcentercondition = costcentercondition.Substring(0, costcentercondition.LastIndexOf(","));
                }
                else if (costcentercondition == "")
                {
                    dgv_customerbillwise.DataSource = null;

                    dgv_customerbillwise.Rows.Clear();
                    return;
                }
            }
            else if (cmb_costcenter.SelectedIndex > 0)
            {


                costcentercondition = "";




                //string wmid = cmb_fcostcenter1.SelectedIndex.ToString();
                //icommon.LoadChainGroupForReport(wmid, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");
                string wmid1 = cmb_costcenter.SelectedValue.ToString();
                if (wmid1 != "")
                {
                    DataTable table1 = new DataTable();




                    table1.Clear();

                    table1 = icommon.LoadChainGroupForReport(wmid1, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");

                    int co = table1.Rows.Count;
                    DataRow row = table1.Rows[0];
                    string s = row["fMasterId"].ToString();

                    if (s != "")
                    {
                        string[] separatorss = { "," };
                        String[] strlistt = s.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int fs = strlistt.Count();

                        for (int c = 0; c < fs; c++)
                        {
                            costcentercondition += strlistt[c].ToString() + ",";
                        }

                        costcentercondition = costcentercondition.Substring(0, costcentercondition.LastIndexOf(","));
                        // comb = costcentercondition;
                    }

                    else if (s == "")
                    {
                        costcentercondition = "";
                        // comb = condition;
                    }
                }




            }






            CusBage.bilwiseageing(dgv_customerbillwise, date1, date2, customercondition, costcentercondition);


        }

      


        private void btn_srt_Click(object sender, EventArgs e)
        {
            CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = 0;
                LoadPage();
                UpdateButtonStates();
            }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            CalculateTotalPages();
            if (currentPageIndex < totalPages - 1)
            {
                currentPageIndex++;
                LoadPage();
                UpdateButtonStates();

            }
        }

        private void UpdateButtonStates()
        {
            // Assuming btn_next is your "Next" button and btn_previous is your "Previous" button
            btn_next.Enabled = currentPageIndex < totalPages - 1;
            btn_prev.Enabled = currentPageIndex > 0;
            btn_srt.Enabled = currentPageIndex > 0;
            btn_end.Enabled = currentPageIndex < totalPages - 1;
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            CalculateTotalPages();
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                LoadPage();
                UpdateButtonStates();
            }
        }

        private void btn_end_Click(object sender, EventArgs e)
        {
            CalculateTotalPages();
            if (totalPages > 0)
            {
                currentPageIndex = totalPages - 1;
                LoadPage();
                UpdateButtonStates();
            }
        }

        private void CalculateTotalPages()
        {
            customertable = CusBage.bilwiseageing(dgv_customerbillwise, date1, date2, customercondition, costcentercondition);
            totalRows = customertable.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRows / rowsPerPage);
        }


        private void LoadPage()
        {

            int totalRows = customertable.Rows.Count;
            int startRow = currentPageIndex * rowsPerPage;
            int endRow = startRow + rowsPerPage;

            // Ensure endRow does not exceed totalRows
            if (endRow > totalRows)
                endRow = totalRows;

            // Ensure startRow is within bounds
            if (startRow >= totalRows)
                startRow = totalRows - rowsPerPage; // Handle case when startRow is beyond available data

            // Create a new DataTable for the current page
            DataTable pageTable = customertable.Clone(); // Clone schema of the customertable

            // Add rows from customertable to pageTable
            for (int i = startRow; i < endRow; i++)
            {
                DataRow dataRow = customertable.Rows[i];
                pageTable.ImportRow(dataRow); // Import the row into pageTable
            }





            // Set the DataTable as the DataSource of the DataGridView
            dgv_customerbillwise.DataSource = pageTable;


            if (currentPageIndex == totalPages - 1)
            {
                // Assuming the total row is the last row in the DataGridView
                int totalRowIndex = dgv_customerbillwise.Rows.Count - 1;
                dgv_customerbillwise.Rows[totalRowIndex].DefaultCellStyle.Font = new Font(dgv_customerbillwise.Font, FontStyle.Bold);
            }



            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                //MessageBox.Show(totalindx[i].ToString());

                if (dgv_customerbillwise.Rows[i].Cells[0].Value.ToString() == "Sub Total" || dgv_customerbillwise.Rows[i].Cells[0].Value.ToString() == "Total")

                    dgv_customerbillwise.Rows[i].DefaultCellStyle.Font = new Font(dgv_customerbillwise.Font, FontStyle.Bold);
                dgv_customerbillwise.Rows[i].DefaultCellStyle.ForeColor = Color.Black;



            }
        }

      

        private void btn_print_Click(object sender, EventArgs e)
        {
            int count1 = 0;

            
            try
            {



                dgv.DataSource = null;
                dgv.Rows.Clear();
                if (dt_frmdt != null && dt_todate != null)
                {
                    DateTime dtime = dt_frmdt.Value.Date;
                    DateTime dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");
                    string date2 = dtime2.ToString("yyyy-MM-dd");
                    string d = "From " + date1 + "   To " + date2;
                    DataTable dt = CusBage.bilwiseageing(dgv, date1, date2, customercondition, costcentercondition);
                    int dgvcount = dgv.Rows.Count;
                    Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel._Workbook workbook = xlapp.Workbooks.Add(Type.Missing);
                    Microsoft.Office.Interop.Excel._Worksheet worksheet = workbook.ActiveSheet;
                    worksheet.Name = "CustomerBilwiseAgeing";
                    SaveFileDialog sfd = new SaveFileDialog
                    {
                        InitialDirectory = @"C:\",
                        Filter = "Excel (.xlsx)|*.xlsx"
                    };

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {

                        //2026//
                        pictureBoxLoading.Visible = true;
                        pictureBoxLoading.BringToFront();
                        this.Cursor = Cursors.WaitCursor;

                        Application.DoEvents();
                        //2026//

                        // Company details
                        string comdet = CusBage.comdetaile();
                        string[] separators = { "," };
                        String[] strlist = comdet.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        string comname = strlist.Length > 0 ? strlist[0] : "";
                        string add = strlist.Length > 1 ? strlist[1] : "";
                        string mob = strlist.Length > 2 ? strlist[2] : "";

                        worksheet.Cells[1, 7] = comname;
                        worksheet.Cells[1, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                        worksheet.Cells[1, 7].Font.Bold = true;
                        worksheet.Cells[1, 7].Font.Size = 12;

                        worksheet.Cells[2, 7] = add + "     " + mob;
                        worksheet.Cells[2, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                        worksheet.Cells[3, 7] = "Customer Billwise Ageing Report";
                        worksheet.Cells[3, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                        worksheet.Cells[3, 7].Font.Bold = true;
                        worksheet.Cells[3, 7].Font.Size = 12;

                        worksheet.Cells[4, 7] = d;
                        worksheet.Cells[4, 7].Font.Bold = true;
                        worksheet.Cells[4, 7].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                        // Add column headers (ensure headers are added)
                        for (int i = 1; i <= dt.Columns.Count; i++)
                        {
                            Excel.Range headerCell = worksheet.Cells[6, i]; // Start at row 6 and offset by 4 columns
                            headerCell.Value = dt.Columns[i - 1].ColumnName;
                            headerCell.Font.Bold = true;
                            headerCell.Font.Size = 12;
                            headerCell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                        }

                        count1 = 6;  // Start inserting data from row 6




                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            bool isSubTotalRow = false;

                            for (int j = 0; j < dt.Columns.Count; j++)
                            {
                                string cellValue = dt.Rows[i][j].ToString();

                                worksheet.Cells[i + 7, j + 1] = cellValue;

                                // Check if the cell value is "Sub Total"
                                if (cellValue == "Sub Total" || cellValue == "Total")
                                {
                                    isSubTotalRow = true;
                                }
                            }

                            // If the row is a "Sub Total" row, apply bold formatting to the entire row
                            if (isSubTotalRow)
                            {
                                Excel.Range rowRange = worksheet.Rows[i + 7]; // Adjust for correct row index
                                rowRange.Font.Bold = true;
                            }
                        }


                        // Add the rows starting after the empty columns
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            for (int j = 0; j < dt.Columns.Count; j++)
                            {
                                string columnName = dt.Columns[j].ColumnName;

                                if (j < 4)
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                                }
                                else if (columnName == "Ageing Days")
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                                }
                                else
                                {
                                    worksheet.Cells[i + 1 + count1, j + 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;
                                }



                                string value = dt.Rows[i][j].ToString();


                                //if (redbtn_voucherwise.Checked == true)
                                //{
                                DateTime dat = new DateTime();


                                if (j == 2 || j == 3)
                                {
                                    if (value == dat.ToString() && value != "")
                                    {
                                        worksheet.Cells[i + 1 + count1, j + 1] = dat;
                                    }
                                    else if (value != dat.ToString() && value != "")
                                    {


                                        //MyDate = DateTime.Parse(dgv_repsetting.Rows[i].Cells[j].Value.ToString());
                                        DateTime enteredDate = DateTime.Parse(value);
                                        string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                        value = "'" + my_string_date;

                                    }
                                }

                                worksheet.Cells[i + 7, j + 1] = value; // Adjusting row and column index
                            }

                        }


                        // Make the Excel application visible to the user

                        worksheet.Columns.AutoFit();

                        // Save the workbook
                        workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                        xlapp.Quit();

                        pictureBoxLoading.Visible = false;
                        this.Cursor = Cursors.Default;

                        mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu1.ShowDialog();
                    }


                }
            }
            finally
            {
                pictureBoxLoading.Visible = false;
                this.Cursor = Cursors.Default;
            }
        }



        public void SearchVoucher()
        {
            pageflg = 0;
            btn_sumbit.PerformClick();
            int a = currentPageIndex;

            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                if (dgv_customerbillwise.Rows[i].Cells["Voucherno"].Value.ToString() == vno)
                {
                    dgv_customerbillwise.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }

            }
        }


        public void pagefound()
        {
            pageflg = 0;
            //  btn_sumbit.PerformClick();
            // int a = currentPageIndex;

            for (int i = 0; i < dgv_customerbillwise.Rows.Count; i++)
            {
                if (dgv_customerbillwise.Rows[i].Cells["Voucherno"].Value.ToString() == vno && dgv_customerbillwise.Rows[i].Cells["Vindex"].Value.ToString() == vindex.ToString())
                {
                    dgv_customerbillwise.Rows[i].Selected = true;
                    pageflg = 1;
                    return;
                }



            }

            if (currentPageIndex == totalPages - 1 && pageflg == 0)
            {
                int lastcount = dgv_customerbillwise.Rows.Count;
                dgv_customerbillwise.Rows[lastcount - 1].Selected = true;
                pageflg = 1;
                return;

            }
        }


        private void frm_FormClosed(object sender, FormClosedEventArgs e)
        {

            SearchVoucher();

            while (pageflg == 0)
            {
                btn_next.PerformClick();
                pagefound();

            }



        }


     


       

        private void btn_sumbit_Click_1(object sender, EventArgs e)
        {
            if (cmb_customer.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select Customer");

                return;
            }

            String pmid = "";
            try
            {
                pmid = cmb_customer.SelectedValue.ToString();
            }
            catch
            {
                MessageBox.Show("Customer Selection Error");

                return;
            }

            
            gridviewload();
            


            if (dgv_customerbillwise.Rows.Count < 22)
            {
                //gridviewload();
                CalculateTotalPages();
                if (totalPages > 0)
                {
                    currentPageIndex = 0;
                    LoadPage();
                    UpdateButtonStates();
                }
                btn_srt.Enabled = false;
                btn_next.Enabled = false;
                btn_end.Enabled = false;
                btn_prev.Enabled = false;

            }
            else
            {

                btn_srt.Enabled = true;
                btn_next.Enabled = true;
                btn_end.Enabled = true;
                btn_prev.Enabled = true;

            }
            btn_srt.PerformClick();
        }

        private void cmb_dtformat_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            flag = 1;

            if (cmb_dtformat.SelectedItem != "Date range")
            {
                dt_frmdt.Enabled = false;
                dt_todate.Enabled = false;

                if (cmb_dtformat.SelectedItem == "Current month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime firstDay = today.AddDays(-today.Day + 1);
                    DateTime lastDay = today.AddDays(-today.Day + 1).AddMonths(1).AddDays(-1);

                    dt_frmdt.Value = firstDay;
                    dt_todate.Value = lastDay;
                    //return;

                }

                else if (cmb_dtformat.SelectedItem == "Today" || cmb_dtformat.SelectedItem == "As on date ")
                {
                    if (cmb_dtformat.SelectedItem == "As on date ")
                    {
                        // Form frm = new frm_Financialyearmaster(String mid,String seqid);
                        DateTime finyear = Convert.ToDateTime(stringBeforeChar);
                        var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);
                        dt_todate.Value = today;
                    }
                    else
                    {
                        DateTime today = DateTime.Now.Date;

                        dt_frmdt.Value = today;
                        dt_todate.Value = today;
                        //return;

                    }




                }
                else if (cmb_dtformat.SelectedItem == "Previous month")
                {

                    DateTime today = DateTime.Now.Date;
                    DateTime LastMonthLastDate = DateTime.Today.AddDays(0 - DateTime.Today.Day);
                    DateTime LastMonthFirstDate = LastMonthLastDate.AddDays(1 - LastMonthLastDate.Day);

                    dt_frmdt.Value = LastMonthFirstDate;
                    dt_todate.Value = LastMonthLastDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current week")
                {

                    DateTime today = DateTime.Now.Date;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime StartOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    DateTime EndOfLastWeek = StartOfWeek.AddDays(+6);
                    dt_frmdt.Value = StartOfWeek;
                    dt_todate.Value = EndOfLastWeek;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous week")
                {

                    DayOfWeek currentDay = DateTime.Now.DayOfWeek;

                    DayOfWeek weekStart = DayOfWeek.Sunday; // or Sunday, or whenever
                    DateTime startingDate = DateTime.Today;

                    while (startingDate.DayOfWeek != weekStart)
                        startingDate = startingDate.AddDays(-1);

                    DateTime previousWeekStart = startingDate.AddDays(-7);
                    DateTime previousWeekEnd = startingDate.AddDays(-1);
                    dt_frmdt.Value = previousWeekStart;
                    dt_todate.Value = previousWeekEnd;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Current year")
                {

                    int currentyear = DateTime.Now.Year;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));

                    DateTime startDate = new DateTime(currentyear, 1, 1);
                    DateTime endDate = new DateTime(currentyear, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }
                else if (cmb_dtformat.SelectedItem == "Current Financial Year")
                {

                    int currentyear = DateTime.Now.Year;

                    int previousdt = currentyear - 1;


                    DateTime startDate = new DateTime(previousdt, 4, 1);
                    DateTime endDate = new DateTime(previousdt + 1, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous year")
                {

                    int currentyear = DateTime.Now.Year;
                    int previousdt = currentyear - 1;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime startDate = new DateTime(previousdt, 1, 1);
                    DateTime endDate = new DateTime(previousdt, 12, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    //return;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Financial Year")
                {

                    int currentyear = DateTime.Now.Year;
                    int previousdt = currentyear - 2;
                    // DateTime startOfWeek = DateTime.Today.AddDays(-1 * (int)(DateTime.Today.DayOfWeek));
                    DateTime startDate = new DateTime(previousdt, 4, 1);
                    DateTime endDate = new DateTime(previousdt + 1, 3, 31);
                    dt_frmdt.Value = startDate;
                    dt_todate.Value = endDate;
                    // return;

                }

                else if (cmb_dtformat.SelectedItem == "Current Quarter")
                {

                    DateTime today = DateTime.Now.Date;

                    int quarterNumber = (today.Month - 1) / 3 + 1;
                    DateTime firstDayOfQuarter = new DateTime(today.Year, (quarterNumber - 1) * 3 + 1, 1);
                    DateTime lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);

                    dt_frmdt.Value = firstDayOfQuarter;
                    dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Previous Quarter")
                {
                    DateTime today = DateTime.Now.Date;


                    //DateTime date = DateTime.Now;
                    DateTime firstDayOfQuarter;
                    DateTime lastDayOfQuarter;
                    int quarterNumber = (DateTime.Now.Month - 1) / 3 + 1;
                    if (quarterNumber == 1)
                    {
                        quarterNumber = 4;
                        firstDayOfQuarter = new DateTime(DateTime.Now.Year - 1, (quarterNumber - 1) * 3 + 1, 1);
                    }
                    else
                    {
                        quarterNumber--;
                        firstDayOfQuarter = new DateTime(DateTime.Now.Year, (quarterNumber - 1) * 3 + 1, 1);
                    }
                    lastDayOfQuarter = firstDayOfQuarter.AddMonths(3).AddDays(-1);
                    firstDayOfQuarter = firstDayOfQuarter.AddMonths(3 - 2).AddDays(-1);
                    var firstDayOfMonth = new DateTime(firstDayOfQuarter.Year, firstDayOfQuarter.Month, 1);
                    // firstDayOfPrevQuarter = New DateTime(dt.Year, Convert.ToInt32(Math.Ceiling(dt.Month/3)*3-2), 1);
                    // lastDayOfPrevQuarter = firstDayOfPrevQuarter.AddMonths(3).AddDays(-1);

                    dt_frmdt.Value = firstDayOfMonth;
                    dt_todate.Value = lastDayOfQuarter;

                }
                else if (cmb_dtformat.SelectedItem == "Yesterday")
                {

                    DateTime dtYesterday = DateTime.Now.Date.AddDays(-1);



                    dt_frmdt.Value = dtYesterday;
                    dt_todate.Value = dtYesterday;
                    //return;



                }


                if (dt_frmdt != null || dt_todate != null)
                {
                    //int a = 0;
                    DateTime dtime = new DateTime();
                    DateTime dtime2 = new DateTime();

                    dtime = dt_frmdt.Value.Date;
                    dtime2 = dt_todate.Value.Date;
                    string date1 = dtime.ToString("yyyy-MM-dd");
                    string date2 = dtime2.ToString("yyyy-MM-dd");

                }


            }
            else if (cmb_dtformat.SelectedItem == "Date range")
            {
                dt_frmdt.Enabled = true;
                dt_todate.Enabled = true;

                // MessageBox.Show(stringBeforeChar);
                // MessageBox.Show(stringBeforeChar1);
                DateTime finyear = Convert.ToDateTime(stringBeforeChar);
                var dateAsMmDdYyyy = finyear.ToString("dd/MM/yyyy");
                dt_frmdt.Value = Convert.ToDateTime(dateAsMmDdYyyy);




            }
        }

        private void dt_todate_Leave_1(object sender, EventArgs e)
        {
            if (dt_frmdt != null || dt_todate != null)
            {
                int a = 0;


                DateTime dtime = new DateTime();
                DateTime dtime2 = new DateTime();

                dtime = dt_frmdt.Value.Date;
                dtime2 = dt_todate.Value.Date;

            }
            //dgv_customerbillwise.Refresh();
            dgv_customerbillwise.DataSource = null;

            dgv_customerbillwise.Rows.Clear();


            btn_sumbit.PerformClick();
        }

        private void cmb_costcenter_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            costcentercondition = "";
            if (cmb_costcenter.SelectedIndex != 0)
            {
                // gridviewload();
            }
            else
            {
                dgv_customerbillwise.DataSource = null;

                dgv_customerbillwise.Rows.Clear();
            }
        }

        private void cmb_customer_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            customercondition = "";
            if (cmb_customer.SelectedIndex != 0)
            {


            }

            else
            {
                dgv_customerbillwise.DataSource = null;

                dgv_customerbillwise.Rows.Clear();
            }
        }

        private void dgv_customerbillwise_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                // Retrieve values from the DataGridView's current row
                vindex = Convert.ToInt32(dgv_customerbillwise.CurrentRow.Cells["Vindex"].Value);
                vno = dgv_customerbillwise.CurrentRow.Cells["Voucherno"].Value.ToString();
                fid = Convert.ToInt32(dgv_customerbillwise.CurrentRow.Cells["fid"].Value);
                //CusBage.TriggerTextInvoiceLeave(1, vno, fid);
                // Instantiate frm_salinv with the necessary constructor parameter
                if (dgv_customerbillwise.CurrentRow.Cells["Vindex"].Value.ToString() != "")
                {
                    frm_salinv frm = new frm_salinv(vindex);

                    frm.continrflg = 2;

                    frm.reportfinid = fid.ToString();

                    frm.reportvno = vno;

                    frm.StartPosition = FormStartPosition.CenterScreen;

                    frm.FormClosed += frm_FormClosed;

                    // Display the form as a modal dialog
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Select Valid Ros");
                    return;

                }

            }
        }

        private void dgv_customerbillwise_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgv_customerbillwise.AllowUserToResizeColumns = true;

            // Set AutoSizeColumnsMode to None to allow manual control of column width
            dgv_customerbillwise.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn column in dgv_customerbillwise.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        
    }
}
