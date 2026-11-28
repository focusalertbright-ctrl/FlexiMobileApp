using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.Linq;
using System.Text;

using System.IO.Compression;
//using System.IO.Compression.FileSystem; 
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Globalization;
//using DocumentFormat.OpenXml;
//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Office.Interop.Excel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;



namespace Manishee
{
    public partial class frm_gstofflinefilling : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();
        Igstconfiguration gstvtype = new fl_gstconfiguration();
        Igstoffline gstoffline = new fl_gstoffline();

        GetRegistryValues getreg = new GetRegistryValues();
        string fyear = "";
        string stringAfterChar1 = "";
        string stringBeforChar1 = "";
        string stringBeforeChar = "";
        public frm_gstofflinefilling(string finyear)
        {
            InitializeComponent();

            fyear = finyear;

            string todt = fyear.Substring(fyear.IndexOf("-") + 1);
            string todt1 = todt.Substring(todt.IndexOf(" ") + 1);
            stringAfterChar1 = todt1.Substring(todt1.IndexOf("(") + 1);

            stringBeforChar1 = stringAfterChar1.Substring(0, stringAfterChar1.IndexOf(")"));

            string stringAfterChar = fyear.Substring(fyear.IndexOf("(") + 1);


            stringBeforeChar = stringAfterChar.Substring(0, stringAfterChar.IndexOf(")"));
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btn_export_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the base path from the registry
                String basePath = getreg.GetRegistryName("ReportsDirectory");

                // Define the relative path where the files are stored
                string relativePath = "gstexcel";
                string fullPath = Path.Combine(basePath, relativePath);
                string exportfolder = "GstExportFile";
                string exportpath = Path.Combine(basePath, exportfolder);

                // Create the directory if it doesn't exist
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                }
                if (!Directory.Exists(exportpath))
                {
                    Directory.CreateDirectory(exportpath);
                }


                DateTime currentTime = DateTime.Now;
                string formattedTime = currentTime.ToString("yyMMddHHmmss");
                string date = cmb_forthemonth.SelectedItem.ToString();
                string year = date.Substring(date.IndexOf(" ") + 1);
                string month = date.Substring(0, date.IndexOf(" "));
                int monthNumber = MonthNameToNumber(month);
                int Y = Convert.ToInt32(year);

               // System.Data.DataTable dt = gstoffline.exceltable(monthNumber, Y);


                //System.Data.DataTable dt;
                // Define the source and destination file names
                string sourceFileName = "gstexcelreport.xlsx";
                string gstin=gstoffline.gstin();
              
                string destinationFileName = month + "_" + Y + "_" + formattedTime + "_" + gstin + ".xlsx";

               
                
             

                // Combine the directory path with the file names to get full paths
                string sourceFilePath = Path.Combine(fullPath, sourceFileName);
                string destinationFilePath = Path.Combine(exportpath, destinationFileName);

                // Check if the source file exists
                if (File.Exists(sourceFilePath))
                {
                    // Copy the file to the new destination
                    try
                    {

                        if (File.Exists(destinationFilePath))
                        {
                            //File.Delete(fullPath + "\\" + destinationFileName);
                            File.Copy(sourceFilePath, destinationFilePath, true); // 'true' to overwrite if the file already exists
                        }
                        else
                        {
                            File.Copy(sourceFilePath, destinationFilePath, true); // 'true' to overwrite if the file already exists
                           // MessageBox.Show("File copied successfully to: " + destinationFilePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error copying file: " + ex.Message);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Source file does not exist: " + sourceFilePath);
                    return;
                }

                // Open the copied Excel file
                Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbook workbook = xlApp.Workbooks.Open(destinationFilePath);
                Microsoft.Office.Interop.Excel.Worksheet worksheet = null;
                System.Data.DataTable dt = new System.Data.DataTable();
                // Find the worksheet named "b2b,sez,de"
                for (int k = 1; k <= workbook.Sheets.Count; k++)
                {
                    dt.Clear();
                    // Check if the current sheet is the second one
                    if (k == 2)
                    {
                        var sheet = workbook.Sheets[k] as Microsoft.Office.Interop.Excel.Worksheet;
                        dt = gstoffline.exceltable(monthNumber, Y,k);
                            worksheet = sheet;
                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show(" No data in this month");
                                Excel.Range row5 = worksheet.Rows[5];
                                Excel.Range row6 = worksheet.Rows[6];
                                row5.ClearContents();
                                row6.ClearContents();
                                //return;
                            }
                            else if (dt.Rows.Count == 1)
                            {

                                Excel.Range row6 = worksheet.Rows[6];

                                row6.ClearContents();
                            }

                            int rowCount = dt.Rows.Count;
                            if (rowCount > 0)
                            {
                                int columnCount = dt.Columns.Count;
                                object[,] data = new object[rowCount, columnCount];

                                // Fill the array with data from the DataTable
                                for (int i = 0; i < rowCount; i++)
                                {
                                    for (int j = 0; j < columnCount; j++)
                                    {
                                        string stringAfter = dt.Columns[j].DataType.ToString().Substring(dt.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                        DateTime MyDate;
                                        double doub = 0;
                                        int intval = 0;
                                        string colname = dt.Columns[j].ColumnName;
                                        
                                        if (!DateTime.TryParse(dt.Rows[i][j].ToString(), out MyDate))
                                        {
                                            //data[i, j] = dt.Rows[i][j].ToString();
                                            string inputString = dt.Rows[i][j].ToString();
                                            if (j == 6) // Assuming column 7 is index 6 (zero-based index)
                                            {
                                                int intValue;
                                                if (int.TryParse(inputString, out intValue))
                                                {
                                                    if (intValue == 0)
                                                        data[i, j] = "Y";
                                                    else if (intValue == 1)
                                                        data[i, j] = "N";
                                                    else
                                                        data[i, j] = inputString; // Handle other values if necessary
                                                }
                                                else
                                                {
                                                    data[i, j] = inputString; // Not an integer, use the original value
                                                }
                                            }

                                            else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                            {
                                                //data[i, j] = doub;


                                                data[i, j] = Math.Round(doub, 2);
                                            }

                                            else
                                            {
                                                // Handle non-integer values normally

                                                DateTime parsedDate;
                                                bool isValidDate = DateTime.TryParse(inputString, out parsedDate);
                                                if (isValidDate)
                                                {
                                                    string my_string_date = parsedDate.ToString("dd-MMM-yy").Replace("-", "-");
                                                    data[i, j] = "'" + my_string_date;
                                                }
                                                else
                                                {
                                                    data[i, j] = inputString;
                                                }


                                                if (j == 8)
                                                {
                                                    string sez = dt.Rows[i][1].ToString();
                                                    if (inputString == "B2B")
                                                    {
                                                        data[i, j] = "Regular B2B";
                                                    }
                                                    else if (sez == "Test Customer-SEZ")
                                                    {
                                                        data[i, j] = "SEZ supplies without payment";
                                                    }
                                                  
                                                }
                                               
                                                
                                            }


                                        }
                                        else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                        {
                                            //data[i, j] = doub;


                                            data[i, j] = Math.Round(doub, 2);
                                        }

                                        else
                                        {
                                            string inputString = dt.Rows[i][j].ToString();
                                            DateTime dat = MyDate;

                                            if (inputString == dat.ToString())
                                            {

                                            }
                                            else if (inputString != dat.ToString())
                                            {
                                                DateTime enteredDate = DateTime.Parse(inputString);
                                                //string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                                string my_string_date = enteredDate.ToString("dd-MMM-yy").Replace("-", "-");
                                                data[i, j] = "'" + my_string_date;
                                            }
                                        }
                                    }
                                }

                                int startingRowIndex = 5;
                                Microsoft.Office.Interop.Excel.Range startCell = worksheet.Cells[startingRowIndex, 1];
                                Microsoft.Office.Interop.Excel.Range endCell = worksheet.Cells[startingRowIndex + rowCount - 1, columnCount];
                                Microsoft.Office.Interop.Excel.Range writeRange = worksheet.Range[startCell, endCell];


                                // Set the value of the range to the array
                                writeRange.Value2 = data;

                            }
                    }
                    else if(k==4)
                    {
                        var sheet = workbook.Sheets[k] as Microsoft.Office.Interop.Excel.Worksheet;
                        dt = gstoffline.exceltable(monthNumber, Y, k);
                        worksheet = sheet;
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(" No data in this month");
                           
                            //return;
                        }
                       

                        int rowCount = dt.Rows.Count;
                        if (rowCount > 0)
                        {
                            int columnCount = dt.Columns.Count;
                            object[,] data = new object[rowCount, columnCount];

                            // Fill the array with data from the DataTable
                            for (int i = 0; i < rowCount; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    string stringAfter = dt.Columns[j].DataType.ToString().Substring(dt.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                    DateTime MyDate;
                                    double doub = 0;
                                    int intval = 0;
                                    string colname = dt.Columns[j].ColumnName;
                                    if (!DateTime.TryParse(dt.Rows[i][j].ToString(), out MyDate))
                                    {
                                        //data[i, j] = dt.Rows[i][j].ToString();
                                        string inputString = dt.Rows[i][j].ToString();
                                        if (j == 6) // Assuming column 7 is index 6 (zero-based index)
                                        {
                                            int intValue;
                                            if (int.TryParse(inputString, out intValue))
                                            {
                                                if (intValue == 0)
                                                    data[i, j] = "Y";
                                                else if (intValue == 1)
                                                    data[i, j] = "N";
                                                else
                                                    data[i, j] = inputString; // Handle other values if necessary
                                            }
                                            else
                                            {
                                                data[i, j] = inputString; // Not an integer, use the original value
                                            }
                                        }

                                        else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                        {
                                            //data[i, j] = doub;


                                            data[i, j] = Math.Round(doub, 2);
                                        }

                                        else
                                        {
                                            // Handle non-integer values normally

                                            DateTime parsedDate;
                                            bool isValidDate = DateTime.TryParse(inputString, out parsedDate);
                                            if (isValidDate)
                                            {
                                                string my_string_date = parsedDate.ToString("dd-MMM-yy").Replace("-", "-");
                                                data[i, j] = "'" + my_string_date;
                                            }
                                            else
                                            {
                                                data[i, j] = inputString;
                                            }

                                        }


                                    }
                                    else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                    {
                                        //data[i, j] = doub;


                                        data[i, j] = Math.Round(doub, 2);
                                    }

                                    else
                                    {
                                        string inputString = dt.Rows[i][j].ToString();
                                        DateTime dat = MyDate;

                                        if (inputString == dat.ToString())
                                        {

                                        }
                                        else if (inputString != dat.ToString())
                                        {
                                            DateTime enteredDate = DateTime.Parse(inputString);
                                            //string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                            string my_string_date = enteredDate.ToString("dd-MMM-yy").Replace("-", "-");
                                            data[i, j] = "'" + my_string_date;
                                        }
                                    }
                                }
                            }

                            int startingRowIndex = 5;
                            Microsoft.Office.Interop.Excel.Range startCell = worksheet.Cells[startingRowIndex, 1];
                            Microsoft.Office.Interop.Excel.Range endCell = worksheet.Cells[startingRowIndex + rowCount - 1, columnCount];
                            Microsoft.Office.Interop.Excel.Range writeRange = worksheet.Range[startCell, endCell];


                            // Set the value of the range to the array
                            writeRange.Value2 = data;

                        }
                    }

                    else if (k == 6)
                    {
                        var sheet = workbook.Sheets[k] as Microsoft.Office.Interop.Excel.Worksheet;
                        dt = gstoffline.exceltable(monthNumber, Y, k);
                        worksheet = sheet;
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(" No data in this month");
                            Excel.Range row5 = worksheet.Rows[5];
                            Excel.Range row6 = worksheet.Rows[6];
                            row5.ClearContents();
                            row6.ClearContents();
                            //return;
                        }
                        else if(dt.Rows.Count == 1)
                        {
                          
                            Excel.Range row6 = worksheet.Rows[6];
                           
                            row6.ClearContents();
                        }

                        int rowCount = dt.Rows.Count;
                        if (rowCount > 0)
                        {
                            int columnCount = dt.Columns.Count;
                            object[,] data = new object[rowCount, columnCount];

                            // Fill the array with data from the DataTable
                            for (int i = 0; i < rowCount; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    string stringAfter = dt.Columns[j].DataType.ToString().Substring(dt.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                    DateTime MyDate;
                                    double doub = 0;
                                    int intval = 0;
                                    string colname = dt.Columns[j].ColumnName;
                                    if (!DateTime.TryParse(dt.Rows[i][j].ToString(), out MyDate))
                                    {
                                        //data[i, j] = dt.Rows[i][j].ToString();
                                        string inputString = dt.Rows[i][j].ToString();
                                        if (j == 6) // Assuming column 7 is index 6 (zero-based index)
                                        {
                                            int intValue;
                                            if (int.TryParse(inputString, out intValue))
                                            {
                                                if (intValue == 0)
                                                    data[i, j] = "Y";
                                                else if (intValue == 1)
                                                    data[i, j] = "N";
                                                else
                                                    data[i, j] = inputString; // Handle other values if necessary
                                            }
                                            else
                                            {
                                                data[i, j] = inputString; // Not an integer, use the original value
                                            }
                                        }

                                        else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                        {
                                            //data[i, j] = doub;


                                            data[i, j] = Math.Round(doub, 2);
                                        }

                                        else
                                        {
                                            // Handle non-integer values normally

                                            DateTime parsedDate;
                                            bool isValidDate = DateTime.TryParse(inputString, out parsedDate);
                                            if (isValidDate)
                                            {
                                                string my_string_date = parsedDate.ToString("dd-MMM-yy").Replace("-", "-");
                                                data[i, j] = "'" + my_string_date;
                                            }
                                            else
                                            {
                                                data[i, j] = inputString;
                                            }

                                        }


                                    }
                                    else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                    {
                                        //data[i, j] = doub;


                                        data[i, j] = Math.Round(doub, 2);
                                    }

                                    else
                                    {
                                        string inputString = dt.Rows[i][j].ToString();
                                        DateTime dat = MyDate;

                                        if (inputString == dat.ToString())
                                        {

                                        }
                                        else if (inputString != dat.ToString())
                                        {
                                            DateTime enteredDate = DateTime.Parse(inputString);
                                            //string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                            string my_string_date = enteredDate.ToString("dd-MMM-yy").Replace("-", "-");
                                            data[i, j] = "'" + my_string_date;
                                        }
                                    }
                                }
                            }

                            int startingRowIndex = 5;
                            Microsoft.Office.Interop.Excel.Range startCell = worksheet.Cells[startingRowIndex, 1];
                            Microsoft.Office.Interop.Excel.Range endCell = worksheet.Cells[startingRowIndex + rowCount - 1, columnCount];
                            Microsoft.Office.Interop.Excel.Range writeRange = worksheet.Range[startCell, endCell];


                            // Set the value of the range to the array
                            writeRange.Value2 = data;

                        }
                    }
                    else if (k == 19)
                    {
                        var sheet = workbook.Sheets[k] as Microsoft.Office.Interop.Excel.Worksheet;
                        dt = gstoffline.exceltable(monthNumber, Y, k);
                        worksheet = sheet;
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show(" No data in this month");
                            Excel.Range row5 = worksheet.Rows[5];
                            Excel.Range row6 = worksheet.Rows[6];
                            row5.ClearContents();
                            row6.ClearContents();
                            //return;
                        }
                        else if (dt.Rows.Count == 1)
                        {

                            Excel.Range row6 = worksheet.Rows[6];

                            row6.ClearContents();
                        }

                        int rowCount = dt.Rows.Count;
                        if (rowCount > 0)
                        {
                            int columnCount = dt.Columns.Count;
                            object[,] data = new object[rowCount, columnCount];

                            // Fill the array with data from the DataTable
                            for (int i = 0; i < rowCount; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    string stringAfter = dt.Columns[j].DataType.ToString().Substring(dt.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                    DateTime MyDate;
                                    double doub = 0;
                                    int intval = 0;
                                    string colname = dt.Columns[j].ColumnName;
                                    if (!DateTime.TryParse(dt.Rows[i][j].ToString(), out MyDate))
                                    {
                                        //data[i, j] = dt.Rows[i][j].ToString();
                                        string inputString = dt.Rows[i][j].ToString();
                                       
                                          if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                        {
                                            //data[i, j] = doub;


                                            data[i, j] = Math.Round(doub, 2);
                                        }

                                        else
                                        {
                                            // Handle non-integer values normally

                                            DateTime parsedDate;
                                            bool isValidDate = DateTime.TryParse(inputString, out parsedDate);
                                            if (isValidDate)
                                            {
                                                string my_string_date = parsedDate.ToString("dd-MMM-yy").Replace("-", "-");
                                                data[i, j] = "'" + my_string_date;
                                            }
                                            else
                                            {
                                                data[i, j] = inputString;
                                            }

                                        }
                                       


                                    }
                                    else if (double.TryParse(dt.Rows[i][j].ToString(), out doub))
                                    {
                                        //data[i, j] = doub;


                                        data[i, j] = Math.Round(doub, 2);
                                    }

                                    else
                                    {
                                        string inputString = dt.Rows[i][j].ToString();
                                        DateTime dat = MyDate;

                                        if (inputString == dat.ToString())
                                        {

                                        }
                                        else if (inputString != dat.ToString())
                                        {
                                            DateTime enteredDate = DateTime.Parse(inputString);
                                            //string my_string_date = enteredDate.ToString("dd/MM/yyyy").Replace("-", "/");
                                            string my_string_date = enteredDate.ToString("dd-MMM-yy").Replace("-", "-");
                                            data[i, j] = "'" + my_string_date;
                                        }
                                    }
                                }
                            }

                            int startingRowIndex = 5;
                            Microsoft.Office.Interop.Excel.Range startCell = worksheet.Cells[startingRowIndex, 1];
                            Microsoft.Office.Interop.Excel.Range endCell = worksheet.Cells[startingRowIndex + rowCount - 1, columnCount];
                            Microsoft.Office.Interop.Excel.Range writeRange = worksheet.Range[startCell, endCell];


                            // Set the value of the range to the array
                            writeRange.Value2 = data;

                        }
                    }
                   /* if (worksheet == null)
                    {
                        MessageBox.Show("Worksheet 'b2b,sez,de' not found in the workbook.");
                        workbook.Close(false);
                        xlApp.Quit();
                        return;
                    }*/
                }


              
               


                


               
             


              
                
               

                    // Save changes and close workbook
                    workbook.Save();

                
                    workbook.Close();
                    xlApp.Quit();
                    MessageBox.Show("Data exported successfully to worksheet 'b2b,sez,de'.");

                    ProcessStartInfo startInfo = new ProcessStartInfo(destinationFilePath)
                    {
                        UseShellExecute = true
                    };
                    Process.Start(startInfo);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


       

        static int MonthNameToNumber(string monthName)
        {
            DateTime date;
            if (DateTime.TryParseExact(monthName, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date.Month;
            }
            else
            {
                throw new ArgumentException("Invalid month name.");
            }
        }

      

        private void frm_gstofflinefilling_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            LoadFinancialYearMonths();

            chk_cndndelin.Checked = false;

            if (!rd_excel.Checked)
            {
                rd_excel.Checked = true;
            }
        }

        private void LoadFinancialYearMonths()
        {
            DateTime sdate=Convert.ToDateTime(stringBeforeChar);
            DateTime edate = Convert.ToDateTime(stringBeforChar1);
            //DateTime startDate = new DateTime(sdate); // April 1, 2024
           // DateTime endDate = new DateTime(edate); // March 31, 2025

            cmb_forthemonth.Items.Clear();


            DateTime currentMonth = sdate;
            while (currentMonth <= edate)
            {
                cmb_forthemonth.Items.Add(currentMonth.ToString("MMMM yyyy"));
                currentMonth = currentMonth.AddMonths(1);
            }

            if (cmb_forthemonth.Items.Count > 0)
            {
                cmb_forthemonth.SelectedIndex = 0;
            }

            //icomon.LoadFinancialYear(com_ffinid);
        }

    }
}
