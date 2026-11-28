using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace Manishee
{
    interface Iserialnotrack
    {

        int InsertAccount(int fserialid, int fproductid, String fserialno, String faliasno, string fvoucherno,DateTime fvoucherdate, string fvoucherinfo, int fwarid, int fcostid, double fquantity, int fstyle, int foth1, int foth2, int foth3, int foth4, int foth5, int vindex);

       
       int issueduplicate(string serialno);

        bool snoavailablecheck(string serialno);

        int loadatagridview(DataGridView serialnotracking, DataGridView dgvmain, int qty, int pid, int wid, String snotfind, String snotfind1);

        List<string> GetSelectedRowsFirstColumnValues(DataGridView dgv, DataGridView dgvserialnotrack);

        int purchasing(string serialno, DataGridView dgv, int qty, int pid, int wid, String snotfind1, String snotfind);

        List<string> chcknamexists(DataGridView DGV, String Search, String SearchText, String view, int pid, int wid, String snotfind, String snotfind1);




        bool DeleteSNOT(String id);

        String CheckSNOTracking(String mid, String Storeproc);

        String CheckDuplicateSNOTrack(String name, String mid, int fstype);


        String CheckDuplicateSNOTrack1(String name, String mid, int fstype, int pid, int wid);


        String Getfserialnoid(String voucherno, int vindex, int finyid);


        int GetCheck(String id);


        int GetSNOTFind(String sid, String sno);

        int GetSNOTFindQTY(String sid);
       
    }

    class fl_serialtrack : Iserialnotrack
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        IData icomm = new fl_dataClass();
        String chkconnstr = "";
       
        List<string> selectedRow = new List<string>();
        public int InsertAccount(int fserialid, int fproductid, String fserialno, String faliasno, string fvoucherno, DateTime fvoucherdate, string fvoucherinfo, int fwarid, int fcostid, double fquantity, int fstyle, int foth1, int foth2, int foth3, int foth4, int foth5, int vindex)
        {
           
            int id = 0;

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertfl_snotracking]";
                cmd.Parameters.AddWithValue("@fserialid", fserialid);
                cmd.Parameters.AddWithValue("@fproductid", fproductid);
                cmd.Parameters.AddWithValue("@fserialno", fserialno);
                cmd.Parameters.AddWithValue("@faliasno", faliasno);
                cmd.Parameters.AddWithValue("@fvoucherno", fvoucherno);
                cmd.Parameters.AddWithValue("@fvoucherdate", fvoucherdate);
                cmd.Parameters.AddWithValue("@fvoucherinfo", fvoucherinfo);
                cmd.Parameters.AddWithValue("@fwarid", fwarid);
                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                cmd.Parameters.AddWithValue("@fquantity", fquantity);
                cmd.Parameters.AddWithValue("@fstype", fstyle);
                cmd.Parameters.AddWithValue("@foth1", foth1);

                cmd.Parameters.AddWithValue("@foth2", foth2);
                cmd.Parameters.AddWithValue("@foth3", foth3);
                cmd.Parameters.AddWithValue("@foth4", foth4);
                cmd.Parameters.AddWithValue("@foth5", foth5);
                cmd.Parameters.AddWithValue("@fvindex", vindex);


                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                id = (int)returnParameter.Value;



                con.Close();

                return id;
            }

            catch (SqlException E)
            {



                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    //MessageBox.Show(E.ToString());
                }


                return 0;

            }



        }


        


        



        



        public int issueduplicate(string serialno)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select *  from fl_snotracking  where fserialno='" + serialno + "'  and fstype=1", con);
                //MessageBox.Show("select *  from fl_snotracking  where fserialno='" + serialno + "'  and fstype=1");
                DataTable dt = new DataTable();
                da.Fill(dt);

                int c = dt.Rows.Count;
                con.Close();

                return c;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }


        public bool snoavailablecheck(string searchString)
        {
            bool found = true;
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select *  from fl_snotracking  where fserialno='"+searchString+"'  and fstype=0", con);
                //MessageBox.Show("select *  from fl_snotracking  where fserialno='"+searchString+"'  and fstype=0");
                DataTable dt = new DataTable();
                da.Fill(dt);





              
                 found = false;

                // Assume dataTable is your DataTable object
                foreach (DataRow row in dt.Rows)
                {
                    // Check if the first column's value matches the search string
                    if (row[0] != null && row[2].ToString() == searchString)
                    {
                        found = true;
                        break; // Exit the loop as we found the string
                    }
                }

               

                int c = dt.Rows.Count;
                con.Close();


                return found;



                return found;
            }
            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        public int loadatagridview(DataGridView serialnotracking, DataGridView dgvmain, int qty, int pid, int wid, String snotfind, String snotfind1)
        {
            try
            {
                serialnotracking.DataSource = null;
                DataTable dt = new DataTable();
                DataTable issueddt = new DataTable();
                dt.Clear();
                issueddt.Clear();
                con = connget.Getcompanyconnection();

                String and = "";
                if (snotfind != "")
                {
                    snotfind = "and fserialno not in(" + snotfind + ")";

                    and = "or";
                }
                else
                {
                    and = "or";
                }
                SqlDataAdapter da = new SqlDataAdapter("select fserialno as 'Serial Number',faliasno as 'Alias Number',fvoucherno as 'Voucher No',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as 'Voucher Info ',fserialid,fproductid,fwarid,fcostid,fquantity,fstype,fvindex from fl_snotracking  where fstype=0 and fproductid=" + pid + " and fwarid=" + wid + "  and fserialno not in(select fserialno from fl_snotracking where fstype=1 " + snotfind + "" + and + " fserialno in(" + snotfind1 + "))", con);

               

                da.Fill(dt);

                


                issueddt = dt.Clone();

                int rowsToCopy = Math.Min(dt.Rows.Count, qty);
                for (int i = 0; i < rowsToCopy; i++)
                {
                    issueddt.ImportRow(dt.Rows[i]);
                }

                serialnotracking.DataSource = dt;

                int a = issueddt.Rows.Count;

                int cc = dgvmain.Rows.Count;
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.Width = 50;
                checkBoxColumn.HeaderText = "";
                serialnotracking.Columns.Insert(0, checkBoxColumn);

                for (int j = 0; j < dgvmain.Rows.Count; j++)
                {

                    if (dgvmain.Rows[j].Cells[0].Value.ToString() != "")
                    {
                        for (int i = 0; i < serialnotracking.Rows.Count; i++)
                        {

                            string seriano = serialnotracking.Rows[i].Cells[1].Value.ToString();
                            if (dgvmain.Rows[j].Cells[0].Value.ToString() == seriano)
                            {
                                serialnotracking.Rows[i].Cells[0].Value = true;

                                break;
                            }



                        }
                    }
                }







                    // Adjust column widths and visibility
                serialnotracking.Columns[1].Width = 200; // Serial Number
                serialnotracking.Columns[2].Width = 200; // Alias Number
                serialnotracking.Columns[3].Width = 200; // Voucher No
                serialnotracking.Columns[4].Width = 200; // Voucher Date


                serialnotracking.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                serialnotracking.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
                serialnotracking.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
                serialnotracking.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
                serialnotracking.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;

                serialnotracking.Columns[1].ReadOnly = true;
                serialnotracking.Columns[2].ReadOnly = true;
                serialnotracking.Columns[3].ReadOnly = true;
                serialnotracking.Columns[4].ReadOnly = true;

                serialnotracking.Columns[5].Visible = false;

                serialnotracking.Columns[6].Visible = false;
                serialnotracking.Columns[7].Visible = false;
                serialnotracking.Columns[8].Visible = false;
                serialnotracking.Columns[9].Visible = false;
                serialnotracking.Columns[10].Visible = false;// Serial ID
                serialnotracking.Columns[11].Visible = false;
                serialnotracking.Columns[12].Visible = false;

                con.Close();
                return 1;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }



        public List<string> GetSelectedRowsFirstColumnValues(DataGridView dgv,DataGridView dgvserialnotrack)
        {

            foreach (DataGridViewRow row in dgvserialnotrack.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    // Check if cell is null (it could happen in some cases)
                    if (cell.Value == null) continue;

                    // Handle different types of cells
                    if (cell.ValueType == typeof(string))
                        cell.Value = string.Empty;
                    else if (cell.ValueType == typeof(int)) // Specifically handle System.Int32
                        cell.Value = 0; // Default value for integer type
                    else if (cell.ValueType == typeof(decimal))
                        cell.Value = 0.0m; // Default value for decimal type
                   
                }
            }

            List<string> selectedRowValues = new List<string>();
            // List to store the values of the first column from selected rows
           
            selectedRowValues.Clear();

            try
            {
                for (int i = 0; i < dgv.Rows.Count; i++)
        {
            DataGridViewRow row = dgv.Rows[i];

            // Check if the row is not a new row and the checkbox is selected
            if (!row.IsNewRow)
            {
               // bool isSelected = Convert.ToBoolean(row.Cells[0].Value);

                bool isSelected =Convert.ToBoolean(dgv.Rows[i].Cells[0].Value);
      


                if (isSelected)
                {
                    // Get the value of the first column
                    string firstColumnValue = dgv.Rows[i].Cells[1].Value.ToString();
                    // Add the value to the list if it's not null
                    if (firstColumnValue != null)
                    {
                        selectedRowValues.Add(firstColumnValue);
                    }
                }
               
            }
        }
                
                /*foreach (string value in selectedRowValues)
                {
                    MessageBox.Show("Selected Row First Column Value: " + value);
                }*/
                string getitems = "";
                foreach (string item in selectedRowValues)
                {
                    getitems += "'" + item + "',";
                }

                //MessageBox.Show(getitems);
                getitems = getitems.TrimEnd(',');

                string selectitemsisu = "(" + getitems + ")";

            












                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select SerialNo,Aliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',serialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype,fvindex from flview_snotracking where SerialNo in" + selectitemsisu + " and fstype=0", con);
               // MessageBox.Show("select SerialNo,Aliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',serialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype from flview_snotracking where SerialNo in" + selectitemsisu + " and fstype=0");
                
                DataTable dt = new DataTable();
                da.Fill(dt);


                int pur = dt.Rows.Count;

                SqlDataAdapter issuedda = new SqlDataAdapter("select SerialNo,Aliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',serialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype,fvindex from flview_snotracking where SerialNo not in" + selectitemsisu + "   and  fstype=1", con);
               // MessageBox.Show("select SerialNo,Aliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',serialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype from flview_snotracking where SerialNo in" + selectitemsisu + "  and  fstype=1");

                DataTable issueddt = new DataTable();
                issuedda.Fill(issueddt);
                int iss = issueddt.Rows.Count;

                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow row1 = dt.Rows[i];
                    object valueToCheck = row1[0];

                    bool isDuplicate = false;
                    foreach (DataRow row2 in issueddt.Rows)
                    {
                        if (valueToCheck.Equals(row2[0]))
                        {
                            isDuplicate = true;
                            break;
                        }
                    }

                    if (isDuplicate)
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }

                int a = dt.Rows.Count;






                int x = dgvserialnotrack.Rows.Count;

                foreach (DataRow dr in dt.Rows)
                {
                    // Check if the specific column (e.g., column index 0) is not null
                    if (dr[0] != DBNull.Value)
                    {
                        bool rowAdded = false;

                        // Get the value to check for duplicates
                        var valueToAdd = dr[0]; // Assuming column index 1 is used to check for duplicates

                        // Iterate through DataGridView rows to find an empty row
                        for (int rowIndex = 0; rowIndex < dgvserialnotrack.Rows.Count; rowIndex++)
                        {
                            DataGridViewRow row = dgvserialnotrack.Rows[rowIndex];

                            // Check if the specific column (e.g., column index 1) in the row is empty
                            if (row.Cells[0].Value == null || string.IsNullOrEmpty(row.Cells[0].Value.ToString()))
                            {
                                // Check for duplicates in column 1
                                bool isDuplicate = false;
                                foreach (DataGridViewRow existingRow in dgvserialnotrack.Rows)
                                {
                                    if (existingRow.Index != row.Index) // Skip comparing with itself
                                    {
                                        if (existingRow.Cells[0].Value != null && existingRow.Cells[0].Value.Equals(valueToAdd))
                                        {
                                            isDuplicate = true;
                                            break;
                                        }
                                    }
                                }

                                // If the row is empty and not a duplicate, update it with values from the DataTable
                                if (!isDuplicate)
                                {
                                    for (int colIndex = 0; colIndex < dgvserialnotrack.Columns.Count; colIndex++)
                                    {
                                        if (colIndex == 5)
                                        {
                                            row.Cells[colIndex].Value = 0;
                                        }
                                        else if (colIndex == 10)
                                        {
                                            row.Cells[colIndex].Value = 1;
                                        }
                                        else
                                        {
                                            row.Cells[colIndex].Value = dr[colIndex];
                                        }
                                    }
                                    rowAdded = true;
                                    break; // Exit the loop after adding data to one row
                                }
                            }
                        }

                        if (!rowAdded)
                        {
                            //MessageBox.Show("No empty rows available in the DataGridView to add more data.");
                        }
                    }
                }





                dgv.Columns[0].Width = 250;
                dgv.Columns[1].Width = 250;
                dgv.Columns[2].Width = 250;
                dgv.Columns[3].Width = 200;
                dgv.Columns[4].Width = 250;
                dgv.Columns[4].Visible = false;
                dgv.Columns[5].Visible = false;
                dgv.Columns[6].Visible = false;
                dgv.Columns[7].Visible = false;
                dgv.Columns[8].Visible = false;
                dgv.Columns[9].Visible = false;
                dgv.Columns[10].Visible = false;


                dgv.Columns[2].ReadOnly = true;
                dgv.Columns[3].ReadOnly = true;
                dgv.Columns[4].ReadOnly = true;

                con.Close();
               

                    // int cou = dt.Rows.Count;

                    con.Close();
                return selectedRowValues;
            }
            catch
            {
                con.Close();
                return selectedRowValues;
            }
        }



        public int purchasing(string serialno, DataGridView dgv, int qty, int pid, int wid, String snotfind1, String snotfind)
        {
            DataTable limitedDt = new DataTable();
            try
            {





                if (snotfind != "")
                {
                    snotfind = "and fserialno in (" + snotfind + " and fserialno<>'" + serialno + "' and fstype=1)";
                }

                String snotfind2 = "";
                if (snotfind1 != "")
                {
                    snotfind2 = snotfind1;

                    snotfind1 = "and fserialno not in (" + snotfind1 + ")";
                    

                }
                if (snotfind2 != "")
                {
                    snotfind2 = "and fserialno not in (" + snotfind2 + ")";
                }

                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fserialno,faliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',fserialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype,fvindex from fl_snotracking where fserialno in('" + serialno + "') " + snotfind2 + " and fstype=0 and fproductid=" + pid + " and fwarid=" + wid + "", con);
               

                DataTable dt = new DataTable();
                da.Fill(dt);
                int cn = dt.Rows.Count;


                int pur = dt.Rows.Count;

                SqlDataAdapter issuedda = new SqlDataAdapter("select fserialno,faliasno,fvoucherno as 'Voucher NO',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as'Voucher info',fserialid,fproductid,fwarid,fcostid,fquantity,fstype as issuetype,fvindex from fl_snotracking where fstype=1 " + snotfind1 + " " + snotfind + " and fproductid=" + pid + " and fwarid=" + wid + "", con);

                

                DataTable issueddt = new DataTable();
                issuedda.Fill(issueddt);
                int iss = issueddt.Rows.Count;

                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow row1 = dt.Rows[i];
                    object valueToCheck = row1[0];

                    bool isDuplicate = false;
                    foreach (DataRow row2 in issueddt.Rows)
                    {
                        if (valueToCheck.Equals(row2[0]))
                        {
                            isDuplicate = true;
                            break;
                        }
                    }

                    if (isDuplicate)
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }

                int a = dt.Rows.Count;

               /* limitedDt = dt.Clone();

                int rowsToCopy = Math.Min(dt.Rows.Count, qty);
                for (int i = 0; i < rowsToCopy; i++)
                {
                    limitedDt.ImportRow(dt.Rows[i]);
                }

                // If fewer rows than `qty`, add empty rows
                while (limitedDt.Rows.Count < qty)
                {
                    DataRow row = limitedDt.NewRow();
                    // Optionally, initialize the row with default values
                    limitedDt.Rows.Add(row);
                }

                dgv.DataSource = null; // Reset the DataSource
                dgv.DataSource = limitedDt;*/

                
                foreach (DataRow dr in dt.Rows)
                {
                    // Check if the specific column (e.g., column index 0) is not null
                    if (dr[0] != DBNull.Value)
                    {
                        bool rowAdded = false;

                        // Get the value to check for duplicates
                        var valueToAdd = dr[0]; // Assuming column index 1 is used to check for duplicates

                        // Iterate through DataGridView rows to find an empty row
                        for (int rowIndex = 0; rowIndex < dgv.Rows.Count; rowIndex++)
                        {
                            DataGridViewRow row = dgv.Rows[rowIndex];

                            // Check if the specific column (e.g., column index 1) in the row is empty
                            if (row.Cells[0].Value == null || string.IsNullOrEmpty(row.Cells[0].Value.ToString()) )
                            {
                                // Check for duplicates in column 1
                                bool isDuplicate = false;
                                foreach (DataGridViewRow existingRow in dgv.Rows)
                                {
                                    if (existingRow.Index != row.Index) // Skip comparing with itself
                                    {
                                        if (existingRow.Cells[0].Value != null && existingRow.Cells[0].Value.Equals(valueToAdd))
                                        {
                                            isDuplicate = true;
                                            break;
                                        }
                                    }
                                }

                                // If the row is empty and not a duplicate, update it with values from the DataTable
                                if (!isDuplicate)
                                {
                                    for (int colIndex = 0; colIndex < dgv.Columns.Count; colIndex++)
                                    {
                                        if (colIndex==5)
                                        {
                                            row.Cells[colIndex].Value= 0;
                                        }
                                        else if (colIndex == 10)
                                        {
                                            row.Cells[colIndex].Value = 1;
                                        }
                                        else
                                        {
                                            row.Cells[colIndex].Value = dr[colIndex];
                                        }
                                    }
                                    rowAdded = true;
                                    break; // Exit the loop after adding data to one row
                                }
                            }
                        }

                        if (!rowAdded)
                        {
                            //MessageBox.Show("No empty rows available in the DataGridView to add more data.");
                        }
                    }
                }





                dgv.Columns[0].Width = 250;
                dgv.Columns[1].Width = 250;
                dgv.Columns[2].Width = 250;
                dgv.Columns[3].Width = 200;
                dgv.Columns[4].Width = 250;
                dgv.Columns[5].Visible = false;
                dgv.Columns[6].Visible = false;
                dgv.Columns[7].Visible = false;
                dgv.Columns[8].Visible = false;
                dgv.Columns[9].Visible = false;
                dgv.Columns[10].Visible = false;
                dgv.Columns[11].Visible = false;

                dgv.Columns[2].ReadOnly = true;
                dgv.Columns[3].ReadOnly = true;
                dgv.Columns[4].ReadOnly = true;

                con.Close();
                return limitedDt.Rows.Count;

                con.Close();
                return 1;
            }
            catch
            {
                con.Close();
                return 0;
            }
        }


        public List<string> chcknamexists(DataGridView DGV, String Search, String SearchText, String view, int pid, int wid, String snotfind, String snotfind1)
        {
            String query = "";
            List<string> listsno = new List<string>();
            try
            {
                for (int i = 0; i < DGV.Rows.Count; i++)
                {
                    bool b = Convert.ToBoolean(DGV.Rows[i].Cells[0].Value);
                    if (b == true)
                    {
                        string no = DGV.Rows[i].Cells[1].Value.ToString();

                        listsno.Add(no);
                    }
                }
                con = connget.Getcompanyconnection();

                String and = "";
                if (snotfind != "")
                {
                    snotfind = "and fserialno not in(" + snotfind + ")";

                    and = "or";
                }
                else
                {
                    and = "or";
                }


                query = "SELECT fserialno as 'Serial Number',faliasno as 'Alias Number',fvoucherno as 'Voucher No',convert(varchar,fvoucherdate,103) as 'Voucher Date',fvoucherinfo as 'Voucher Info ',fserialid as fserialid,fproductid,fwarid,fcostid,fquantity,fstype,fvindex FROM " + view + " WHERE [" + Search + "] LIKE '" + SearchText + "%'  and fproductid=" + pid + " and fwarid=" + wid + " and fstype=0 and fserialno not in(select fserialno from fl_snotracking where fstype=1 " + snotfind + "" + and + " fserialno in(" + snotfind1 + "))";


              
                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();



                da.Fill(dt);
                DGV.DataSource = dt;

                int c = DGV.Rows.Count;

              

               



                return listsno;

                

            }

            catch (Exception E)
            {
                MessageBox.Show("Error" + E);
                con.Close();


                return listsno;
            }

        }



        public bool DeleteSNOT(String id)
        {
            try
            {

                con = connget.Getcompanyconnection();


                SqlCommand cmd = new SqlCommand("Delete from fl_snotracking where fserialid in(" + id + ")", con);


                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }


        public String CheckSNOTracking(String mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }


        }


        public String CheckDuplicateSNOTrack(String name, String mid, int fstype)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("declare @cnt int;declare @status varchar(max); select @cnt=count(*) from fl_snotracking where fserialno in('" + name + "') and fserialid not in(" + mid + ") and fstype=" + fstype + " if(@cnt>0) begin set @status='Y' end else begin set @status='N' end select @status", con);



                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "N";
                    }
                }
            }
            catch
            {
                con.Close();

                return "Y";
            }


        }




        public String CheckDuplicateSNOTrack1(String name, String mid, int fstype, int pid, int wid)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("declare @cnt int;declare @status varchar(max); select @cnt=count(*) from fl_snotracking where fserialno in('" + name + "') and fserialid not in(" + mid + ") and fstype=" + fstype + " and fproductid=" + pid + " and fwarid=" + wid + " if(@cnt>0) begin set @status='Y' end else begin set @status='N' end select @status", con);



                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "N";
                    }
                }
            }
            catch
            {
                con.Close();

                return "Y";
            }


        }




        public String Getfserialnoid(String voucherno, int vindex, int finyid)
        {




            try
            {
                con = connget.Getcompanyconnection();

                String query = "";


                query = @"Select SUBSTRING(( SELECT ',' + convert(varchar,isnull([fserialnoid],0)) AS 'data()' FROM fl_data  where fvoucherno in('" + voucherno + "') and fvchindex in(" + vindex + ") and ffinid in(" + finyid + ") FOR XML PATH('')),2,9999) as fserialnoid;";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }


        public int GetCheck(String id)
        {




            try
            {
                con = connget.Getcompanyconnection();

                String query = "";


                query = @"select COUNT(*) from fl_snotracking where fserialno in(select fserialno from fl_snotracking where fstype=0 and fserialid in(" + id + ")) and fstype=1";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }



            }

            catch (Exception E)
            {
                con.Close();

                return 0;
            }

        }



        public int GetSNOTFind(String sid, String sno)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("Declare @cnt int=0; select @cnt=COUNT(*) from fl_snotracking where fserialno in(" + sno + ") and fstype=1 if(@cnt>0) begin select top 1 fserialid from fl_snotracking where fserialno in(" + sno + ") and fstype in(0) and fserialid in(" + sid + ") end", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public int GetSNOTFindQTY(String sid)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select COUNT(*) from fl_snotracking where fserialno in(select fserialno from fl_snotracking where fserialid in(" + sid + ") and fstype=0) and fstype=1", con);


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


    }
}
