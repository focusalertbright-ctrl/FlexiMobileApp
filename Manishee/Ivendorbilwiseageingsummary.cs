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


namespace Manishee
{
    interface Ivendorbilwiseageingsummary
    {


        bool LoadCustomermasterSITS(ComboBox cmb);

        bool LoadcostcenterSITS(ComboBox cmb);

        // int bilwiseageing(DataGridView dgv_customerbillwise, string fdate, string tdate);
        DataTable LoadStockLedger(String qry);

        DataTable bilwiseageing(DataGridView dgv_customerbillwise, string fdate, string tdate, string customer, string costcenter);

        string parentcustomername(string customername);

        string parentcostcentername(string costcentername);


        string childget(int customername);


        string costcenterchildget(int costcenter);

        string comdetaile();
    }

    class Vendorbilwisesummary : Ivendorbilwiseageingsummary
    {

        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();



        public bool LoadcostcenterSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("CostcenterSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_costcentermaster order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public int AccountSearch(String StoreProc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + StoreProc + "]";
                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                int result = (int)cmd.Parameters["@status"].Value;


                con.Close();

                return result;
            }


            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }

        public bool LoadCustomermasterSITS(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();



                int srch = AccountSearch("CustomerSearch");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "Name";

                }

                else
                {
                    srrchfld = "Code";

                }

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster where  Type in('Supplier','Customer/Supplier') order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

              

                DataRow newRow = dt.NewRow();
                newRow["" + srrchfld + ""] = "";
                newRow["mid"] = 0;

                // Insert the new row at position 0
                dt.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dt.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb.DataSource = uniqueRows;
                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }



        }


        public DataTable LoadStockLedger(String qry)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.Fill(dt);

                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }


        }

        public DataTable bilwiseageing(DataGridView dgv_customerbillwise, string fdate, string tdate, string customer, string costcenter)
        {
            DataTable dgv_customerbillwisetable = new DataTable();
            dgv_customerbillwise.DataSource = null;
            dgv_customerbillwisetable.Clear();
            try
            {

                DataTable dt = new DataTable();
                dt.Clear();
                List<string> adjustment = new List<string>();

                List<double> totval = new List<double>();

                HashSet<string> uniqueItems = new HashSet<string>(adjustment);

                // Convert back to a List if needed
                List<string> result = uniqueItems.ToList();
                adjustment.Clear();
                uniqueItems.Clear();
                result.Clear();
                totval.Clear();
                con = connget.Getcompanyconnection();
                double tot = 0;
                /*if (customer != "" && costcenter != "")
                {
                    SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid IN (" + costcenter + ")   AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid  where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0)  GROUP BY cm.fname", con);

                   // MessageBox.Show("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid IN (" + costcenter + ")   AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid  where qry1.drcr<0 GROUP BY cm.fname ");





                    da.Fill(dt);
                }
                else if (costcenter != "" && customer == "")
                {
                    SqlDataAdapter da = new SqlDataAdapter("  WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'   and fl_billadjust.fcostid IN (" + costcenter + ") AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,CONVERT(varchar, Abs(SUM(qry1.BillAmount))) AS [Invoice Amount], CONVERT(varchar, CASE WHEN SUM(qry1.AdjAmt) = 0 THEN '' ELSE CONVERT(varchar, SUM(qry1.AdjAmt)) END) AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS Balance,CAST(NULL AS INT) AS TDS, CAST(NULL AS INT) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid  GROUP BY cm.fname", con);
                   


                    da.Fill(dt);
                }

                else if (customer != "" && costcenter == "")
                {
                    SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ")  AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days]  FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0)  GROUP BY cm.fname", con); //  divya
                    // SqlDataAdapter da = new SqlDataAdapter(" WITH qry1 AS (SELECT MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE 432147483648 END) AS fRef,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount,ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype = 3) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt,SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid INNER JOIN fl_customermaster cm ON cm.fmasterid = fl_billadjust.faccid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'   and fl_billadjust.faccid in(" + customer + ")    AND fl_billadjust.freftype <> 2 AND cm.fname LIKE '" + customer + "'GROUP BY fl_billadjust.faccid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE 432147483648 END)HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,CONVERT(varchar, ABS(SUM(qry1.BillAmount))) AS [Invoice Amount], CONVERT(varchar, CASE WHEN SUM(qry1.AdjAmt) = 0 THEN '' ELSE CONVERT(varchar, SUM(qry1.AdjAmt)) END) AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS Balance,CAST(NULL AS INT) AS TDS, CAST(NULL AS INT) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid WHERE cm.fname LIKE '" + customer + "' GROUP BY cm.fname", con);

                    // MessageBox.Show("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ")  AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days]  FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid where qry1.drcr<0  GROUP BY cm.fname");  previous code 221124   
                   
                    
                    
                    
                  




                    da.Fill(dt);
                }

                else if (customer == "" && costcenter == "")
                {
                    
                    SqlDataAdapter da = new SqlDataAdapter("  WITH qry1 AS (SELECT MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE 432147483648 END) AS fRef,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount,ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype = 3) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt,SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid INNER JOIN fl_customermaster cm ON cm.fmasterid = fl_billadjust.faccid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'AND fl_billadjust.freftype <> 2 AND cm.fname LIKE '" + customer + "'GROUP BY fl_billadjust.faccid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE 432147483648 END)HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,CONVERT(varchar, ABS(SUM(qry1.BillAmount))) AS [Invoice Amount], CONVERT(varchar, CASE WHEN SUM(qry1.AdjAmt) = 0 THEN '' ELSE CONVERT(varchar, SUM(qry1.AdjAmt)) END) AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS Balance,CAST(NULL AS INT) AS TDS, CAST(NULL AS INT) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid WHERE cm.fname LIKE '" + customer + "' GROUP BY cm.fname", con);
                 
                    da.Fill(dt);
                }*/


                if (customer != "" && costcenter != "")
                {
                    //SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount ,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid IN (" + costcenter + ")   AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0)  GROUP BY cm.fname", con);

                    SqlDataAdapter da = new SqlDataAdapter(" WITH qry1 AS (SELECT  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.ffinid ELSE 0 END) AS fid,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,  fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) AS fRefId, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,  MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,  ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS BillAmount,SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS BillAmount1, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS Balance, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (4)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS TDS, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (5)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS DebitAmount,  SUM(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fAmount ELSE 0 END) AS drcr  FROM fl_billadjust     INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid  INNER JOIN fl_header ON fl_data.fhid = fl_header.hid  WHERE fl_data.fdate BETWEEN '" + fdate + "' AND '" + tdate + "'  AND fl_billadjust.faccid IN (" + customer + " )  AND fl_billadjust.fcostid IN (" + costcenter + ")   AND fl_billadjust.freftype <> 2  GROUP BY  fl_billadjust.faccid,  fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)  HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0),qry2 AS ( SELECT  (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS CustomerName, qry1.BillAmount1 AS InvoiceAmount, CASE WHEN qry1.AdjAmt = 0 THEN '' ELSE CAST(qry1.AdjAmt AS FLOAT) END AS AdjustAmount, qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS BalanceAmount, CONVERT(VARCHAR, ABS(qry1.TDS)) AS TDS, CONVERT(VARCHAR, ABS(qry1.DebitAmount)) AS DebitAmount, CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE CAST(0 AS DECIMAL(38, 2))   END AS [0-30 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60  AND (qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [31-60 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [61-90 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0  THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [91-120 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180   AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [121-180 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - qry1.AdjAmt AS DECIMAL(38, 2))   ELSE 0   END AS [above 180 days] FROM qry1  WHERE (qry1.BillAmount1 <> 0 OR qry1.AdjAmt <> 0)),qryFinal AS (SELECT * FROM qry2  )SELECT MAX(CustomerName) as CustomerName,SUM(InvoiceAmount) as InvoiceAmount,CAST(SUM(CAST(AdjustAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as AdjustAmount,sum(BalanceAmount) as BalanceAmount,CAST(SUM(CAST(TDS AS DECIMAL(38,2))) AS DECIMAL(38,2))as TDS,CAST(SUM(CAST(DebitAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as DebitAmount,SUM([0-30 days]) as [0-30 days],SUM([31-60 days]) as [31-60 days],SUM([61-90 days]) as [61-90 days],SUM([91-120 days]) as [91-120 days],SUM([121-180 days]) as [121-180 days],SUM([above 180 days]) as [above 180 days] FROM qryFinal  ", con);



                    da.Fill(dt);
                }
                else if (costcenter != "" && customer == "")
                {
                    //SqlDataAdapter da = new SqlDataAdapter("  WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'   and fl_billadjust.fcostid IN (" + costcenter + ") AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,CONVERT(varchar, Abs(SUM(qry1.BillAmount))) AS [Invoice Amount], CONVERT(varchar, CASE WHEN SUM(qry1.AdjAmt) = 0 THEN '' ELSE CONVERT(varchar, SUM(qry1.AdjAmt)) END) AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS Balance,CAST(NULL AS INT) AS TDS, CAST(NULL AS INT) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) <> 0 THEN CONVERT(VARCHAR(50), CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt) AS DECIMAL(38, 2))) ELSE '' END AS [above 180 days] FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid  GROUP BY cm.fname", con);

                    SqlDataAdapter da = new SqlDataAdapter(" WITH qry1 AS (SELECT  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.ffinid ELSE 0 END) AS fid,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,  fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) AS fRefId, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,  MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,  ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS BillAmount,SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS BillAmount1, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS Balance, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (4)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS TDS, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (5)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS DebitAmount,  SUM(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fAmount ELSE 0 END) AS drcr  FROM fl_billadjust     INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid  INNER JOIN fl_header ON fl_data.fhid = fl_header.hid  WHERE fl_data.fdate BETWEEN '" + fdate + "' AND '" + tdate + "'   AND fl_billadjust.fcostid IN (" + costcenter + ")   AND fl_billadjust.freftype <> 2  GROUP BY  fl_billadjust.faccid,  fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)  HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0),qry2 AS ( SELECT  (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS CustomerName, qry1.BillAmount1 AS InvoiceAmount, CASE WHEN qry1.AdjAmt = 0 THEN '' ELSE CAST(qry1.AdjAmt AS FLOAT) END AS AdjustAmount, qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS BalanceAmount, CONVERT(VARCHAR, ABS(qry1.TDS)) AS TDS, CONVERT(VARCHAR, ABS(qry1.DebitAmount)) AS DebitAmount, CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE CAST(0 AS DECIMAL(38, 2))   END AS [0-30 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60  AND (qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [31-60 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [61-90 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0  THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [91-120 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180   AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [121-180 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - qry1.AdjAmt AS DECIMAL(38, 2))   ELSE 0   END AS [above 180 days] FROM qry1  WHERE (qry1.BillAmount1 <> 0 OR qry1.AdjAmt <> 0)),qryFinal AS (SELECT * FROM qry2  )SELECT MAX(CustomerName) as CustomerName,SUM(InvoiceAmount) as InvoiceAmount,CAST(SUM(CAST(AdjustAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as AdjustAmount,sum(BalanceAmount) as BalanceAmount,CAST(SUM(CAST(TDS AS DECIMAL(38,2))) AS DECIMAL(38,2))as TDS,CAST(SUM(CAST(DebitAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as DebitAmount,SUM([0-30 days]) as [0-30 days],SUM([31-60 days]) as [31-60 days],SUM([61-90 days]) as [61-90 days],SUM([91-120 days]) as [91-120 days],SUM([121-180 days]) as [121-180 days],SUM([above 180 days]) as [above 180 days] FROM qryFinal ", con);




                    da.Fill(dt);
                }

                else if (customer != "" && costcenter == "")
                {
                    //SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ")  AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days]  FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0)  GROUP BY cm.fname", con); //  divya

                    //"WITH qry1 AS (SELECT Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex,Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,fl_billadjust.faccid AS faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,Max(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(varchar, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate, Abs(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS BillAmount, Abs(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS decimal(38, 2)) ELSE 0 END) AS PendingAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr  FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid WHERE fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "'  and fl_billadjust.faccid in(" + customer + ")  AND fl_billadjust.freftype <> 2 GROUP BY fl_billadjust.faccid,(CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)HAVING Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0)SELECT cm.fname AS CustomerName,cast(SUM(qry1.BillAmount )as decimal(38,2)) AS [Invoice Amount],  CASE WHEN SUM(qry1.AdjAmt) = 0 THEN cast(0 as decimal(38,2)) ELSE  cast(SUM(qry1.AdjAmt)as decimal(38,2)) END AS Adjustments,SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS Balance,cast(sum(qry1.TDS)as decimal(38,2)) AS TDS, CAST(SUM(qry1.DebitAmount) AS decimal(38,2)) AS DebitAmount,CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 0 AND 30 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [0-30 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 31 AND 60 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 61 AND 90 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [61-90 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 91 AND 120 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [91-120 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) BETWEEN 121 AND 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [121-180 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, MAX(qry1.Date), 103), GETDATE()) > 180 AND SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) <> 0 THEN  CAST(SUM(qry1.BillAmount) - SUM(qry1.AdjAmt)+sum(qry1.DebitAmount)+sum(qry1.TDS) AS DECIMAL(38, 2)) ELSE CAST(0 AS DECIMAL(38, 2)) END AS [above 180 days]  FROM qry1 INNER JOIN fl_customermaster cm ON cm.fmasterid = qry1.faccid where qry1.drcr>0  GROUP BY cm.fname"

                    SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.ffinid ELSE 0 END) AS fid,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,  fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) AS fRefId, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,  MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,  ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS BillAmount,SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS BillAmount1, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS Balance, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (4)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS TDS, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (5)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS DebitAmount,  SUM(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fAmount ELSE 0 END) AS drcr  FROM fl_billadjust     INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid  INNER JOIN fl_header ON fl_data.fhid = fl_header.hid  WHERE fl_data.fdate BETWEEN '" + fdate + "' AND '" + tdate + "'  AND fl_billadjust.faccid IN (" + customer + " )   AND fl_billadjust.freftype <> 2  GROUP BY  fl_billadjust.faccid,  fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)  HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0),qry2 AS ( SELECT  (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS CustomerName, qry1.BillAmount1 AS InvoiceAmount, CASE WHEN qry1.AdjAmt = 0 THEN '' ELSE CAST(qry1.AdjAmt AS FLOAT) END AS AdjustAmount, qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS BalanceAmount, CONVERT(VARCHAR, ABS(qry1.TDS)) AS TDS, CONVERT(VARCHAR, ABS(qry1.DebitAmount)) AS DebitAmount, CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE CAST(0 AS DECIMAL(38, 2))   END AS [0-30 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60  AND (qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [31-60 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [61-90 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0  THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [91-120 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180   AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [121-180 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180  AND qry1.BillAmount1 - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(qry1.BillAmount1 - qry1.AdjAmt AS DECIMAL(38, 2))   ELSE 0   END AS [above 180 days] FROM qry1  WHERE (qry1.BillAmount1 <> 0 OR qry1.AdjAmt <> 0)),qryFinal AS (SELECT * FROM qry2  )SELECT MAX(CustomerName) as CustomerName,SUM(InvoiceAmount) as InvoiceAmount,CAST(SUM(CAST(AdjustAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as AdjustAmount,sum(BalanceAmount) as BalanceAmount,CAST(SUM(CAST(TDS AS DECIMAL(38,2))) AS DECIMAL(38,2))as TDS,CAST(SUM(CAST(DebitAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as DebitAmount,SUM([0-30 days]) as [0-30 days],SUM([31-60 days]) as [31-60 days],SUM([61-90 days]) as [61-90 days],SUM([91-120 days]) as [91-120 days],SUM([121-180 days]) as [121-180 days],SUM([above 180 days]) as [above 180 days] FROM qryFinal   ", con); //  divya

                    //MessageBox.Show("WITH qry1 AS (SELECT  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvoucherno ELSE '' END) AS Voucherno,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.fvchindex ELSE 0 END) AS Vindex, Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_data.ffinid ELSE 0 END) AS fid,  Max(CASE WHEN fl_billadjust.fRef < 0 THEN fl_header.fcustomerorderno ELSE '' END) AS BillNo,  fl_billadjust.faccid AS faccid, fl_billadjust.fcostid AS fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END) AS fRef, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) AS fRefId, MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDate_, 103) ELSE '' END) AS Date,  MAX(CASE WHEN fl_billadjust.fRef < 0 THEN CONVERT(VARCHAR, fl_billadjust.fDueDate, 103) ELSE '' END) AS DueDate,  ABS(SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS BillAmount,SUM(CASE WHEN fl_billadjust.fRef < 0 THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS BillAmount1, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (3)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS AdjAmt, SUM(CASE WHEN (fl_billadjust.fRefId NOT IN (fl_data.fbid)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END) AS Balance, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (4)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS TDS, ABS(SUM(CASE WHEN (fl_billadjust.fRefId IN (fl_data.fbid) AND fl_billadjust.freftype IN (5)) THEN CAST(fl_billadjust.fAmount AS DECIMAL(38, 2)) ELSE 0 END)) AS DebitAmount,  SUM(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fAmount ELSE 0 END) AS drcr  FROM fl_billadjust     INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid  INNER JOIN fl_header ON fl_data.fhid = fl_header.hid  WHERE fl_data.fdate BETWEEN '" + fdate + "' AND '" + tdate + "'  AND fl_billadjust.faccid IN (" + customer + " )   AND fl_billadjust.freftype <> 2  GROUP BY  fl_billadjust.faccid,  fl_billadjust.fcostid, (CASE WHEN fl_billadjust.fRef < 0 THEN (fl_billadjust.fRef + 432147483648) ELSE (fl_billadjust.fRef + 432147483648 - 432147483648) END)  HAVING MAX(CASE WHEN fl_billadjust.fRef < 0 THEN fl_billadjust.fRefId ELSE 0 END) > 0),qry2 AS ( SELECT  (SELECT fname FROM fl_customermaster WHERE fmasterid = qry1.faccid) AS CustomerName, ((-1) *qry1.BillAmount1) AS InvoiceAmount, CASE WHEN qry1.AdjAmt = 0 THEN '' ELSE CAST(qry1.AdjAmt AS FLOAT) END AS AdjustAmount, ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS BalanceAmount, CONVERT(VARCHAR, ABS(qry1.TDS)) AS TDS, CONVERT(VARCHAR, ABS(qry1.DebitAmount)) AS DebitAmount, CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30  AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE CAST(0 AS DECIMAL(38, 2))   END AS [0-30 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60  AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [31-60 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90  AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [61-90 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120  AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0  THEN CAST(((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [91-120 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180   AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) AS DECIMAL(38, 2))   ELSE 0   END AS [121-180 days], CASE   WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180  AND ((-1) *qry1.BillAmount1) - (qry1.AdjAmt + qry1.DebitAmount + qry1.TDS) <> 0   THEN CAST(((-1) *qry1.BillAmount1) - qry1.AdjAmt AS DECIMAL(38, 2))   ELSE 0   END AS [above 180 days] FROM qry1  WHERE (((-1) *qry1.BillAmount1) <> 0 OR qry1.AdjAmt <> 0)),qryFinal AS (SELECT * FROM qry2  )SELECT MAX(CustomerName) as CustomerName,SUM(InvoiceAmount) as InvoiceAmount,CAST(SUM(CAST(AdjustAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as AdjustAmount,sum(BalanceAmount) as BalanceAmount,CAST(SUM(CAST(TDS AS DECIMAL(38,2))) AS DECIMAL(38,2))as TDS,CAST(SUM(CAST(DebitAmount AS DECIMAL(38,2))) AS DECIMAL(38,2)) as DebitAmount,SUM([0-30 days]) as [0-30 days],SUM([31-60 days]) as [31-60 days],SUM([61-90 days]) as [61-90 days],SUM([91-120 days]) as [91-120 days],SUM([121-180 days]) as [121-180 days],SUM([above 180 days]) as [above 180 days] FROM qryFinal");


                    da.Fill(dt);
                }



                int c = dt.Rows.Count;

                if (c != 0)
                {


                    dt.Columns.Add("SNO", typeof(string));
                    dt.Columns["SNO"].SetOrdinal(0);

                    for (int newcolcnt = 0; newcolcnt < dt.Rows.Count; newcolcnt++)
                    {
                        //newcolcnt + 1
                        dt.Rows[newcolcnt]["SNO"] = (newcolcnt + 1);
                        // newcolcnt++;
                        //MessageBox.Show(dt.Rows[newcolcnt]["serialNO"].ToString());
                    }




                    double t5 = 0;
                    double t6 = 0;
                    double t7 = 0;
                    double t8 = 0;
                    double t9 = 0;
                    double t11 = 0;
                    double t12 = 0;
                    double t13 = 0;
                    double t14 = 0;
                    double t15 = 0;
                    double t16 = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row[2] != DBNull.Value)
                            t5 += Convert.ToDouble(row[2]);

                        if (row[3] != DBNull.Value)
                            t6 += Convert.ToDouble(row[3]);

                        if (row[4] != DBNull.Value)
                            t7 += Convert.ToDouble(row[4]);
                        if (row[5] != DBNull.Value)
                            t8 += Convert.ToDouble(row[5]);
                        if (row[6] != DBNull.Value)
                            t9 += Convert.ToDouble(row[6]);
                        if (row[7] != DBNull.Value)
                            t11 += Convert.ToDouble(row[7]);
                        if (row[8] != DBNull.Value)
                            t12 += Convert.ToDouble(row[8]);
                        if (row[9] != DBNull.Value)
                            t13 += Convert.ToDouble(row[9]);
                        if (row[10] != DBNull.Value)
                            t14 += Convert.ToDouble(row[10]);
                        if (row[11] != DBNull.Value)
                            t15 += Convert.ToDouble(row[11]);
                        if (row[12] != DBNull.Value)
                            t16 += Convert.ToDouble(row[12]);
                    }

                    // Create a new row for the totals
                    DataRow totalRow = dt.NewRow();

                    // Optionally set any text in other columns (e.g., column 0 for a label like "Total")
                    totalRow[0] = "Total";
                    totalRow[2] = t5;
                    totalRow[3] = t6;
                    totalRow[4] = t7;
                    totalRow[5] = t8;
                    totalRow[6] = t9;
                    totalRow[7] = t11;
                    totalRow[8] = t12;
                    totalRow[9] = t13;
                    totalRow[10] = t14;
                    totalRow[11] = t15;
                    totalRow[12] = t16;


                    // Add the totals row to the DataTable
                    dt.Rows.Add(totalRow);


                    dgv_customerbillwise.DataSource = dt;


                    for (int j = 0; j < dgv_customerbillwise.Rows.Count; j++)
                    {

                        if (j == dgv_customerbillwise.Rows.Count - 1)
                        {
                            dgv_customerbillwise.Rows[j].DefaultCellStyle.Font = new Font(dgv_customerbillwise.Font, FontStyle.Bold);
                            dgv_customerbillwise.Rows[j].DefaultCellStyle.ForeColor = Color.Black;
                        }


                    }
                    dgv_customerbillwise.Columns[2].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[3].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[4].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[5].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[6].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[7].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[8].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[9].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[10].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[11].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[12].DefaultCellStyle.Format = "N2";

                    for (int j = 0; j < dgv_customerbillwise.Columns.Count; j++)
                    {

                        string customerName = dgv_customerbillwise.Columns[j].Name.ToString();
                        if (j >= 0 && j <= 1)
                        {
                            dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        }

                        else
                        {
                            dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                        }


                    }


                    if (dgv_customerbillwise.DataSource != null && dgv_customerbillwise.DataSource is DataTable)
                    {
                        dgv_customerbillwisetable = (DataTable)dgv_customerbillwise.DataSource;
                        // Now, dt can be used safely.
                    }





                }


                int cc = dgv_customerbillwisetable.Rows.Count;

                con.Close();
                return dgv_customerbillwisetable;
            }
            catch
            {
                con.Close();
                return dgv_customerbillwisetable;
            }
        }



        public string parentcustomername(string customername)
        {
            try
            {
                string cmdquery = "";
                con = connget.Getcompanyconnection();
                cmdquery = "select fIsGrp,fmasterid from fl_customermaster where fname='" + customername + "' ";
            


                SqlCommand cmd = new SqlCommand(cmdquery, con);
                int grp = 0;

                int mid = 0;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        grp = (int)(reader["fIsGrp"]);

                        mid = (int)(reader["fmasterid"]);

                    }
                }

                string grpstring = grp.ToString() + "," + mid.ToString();

                con.Close();
                return grpstring;
            }
            catch
            {
                con.Close();
                return "";
            }
        }

        public string childget(int customername)
        {
            try
            {
                string cmdquery = "";
                con = connget.Getcompanyconnection();
                cmdquery = "select mid from flview_accountmaster where  Grpid=" + customername + "  and GrpChk=0 and Type in('Supplier','Customer/Supplier')";
              


                SqlCommand cmd = new SqlCommand(cmdquery, con);
                int grp = 0;

                string grpstring = "";
                string group = "";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        grp = (int)(reader["mid"]);

                        grpstring += grp.ToString() + ",";

                    }
                }

                group = grpstring;

                con.Close();
                return group;
            }
            catch
            {
                con.Close();
                return "";
            }
        }


        public string parentcostcentername(string costcentername)
        {
            try
            {
                string cmdquery = "";
                con = connget.Getcompanyconnection();
                cmdquery = "select mid,GrpChk   from flview_costcentermaster where Name='" + costcentername + "'";



                SqlCommand cmd = new SqlCommand(cmdquery, con);
                int grp = 0;

                int mid = 0;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        grp = (int)(reader["mid"]);

                        mid = (int)(reader["GrpChk"]);

                    }
                }

                string grpstring = mid.ToString() + "," + grp.ToString();

                con.Close();
                return grpstring;
            }
            catch
            {
                con.Close();
                return "";
            }
        }

      


        public string costcenterchildget(int costcenter)
        {
            try
            {
                string cmdquery = "";
                con = connget.Getcompanyconnection();
                cmdquery = "select fmasterid from fl_costcentermaster where  fgrpid=" + costcenter;



                SqlCommand cmd = new SqlCommand(cmdquery, con);
                int grp = 0;

                string grpstring = "";
                string group = "";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        grp = (int)(reader["fmasterid"]);

                        grpstring += grp.ToString() + ",";

                    }
                }

                group = grpstring;

                con.Close();
                return group;
            }
            catch
            {
                con.Close();
                return "";
            }
        }



        public string comdetaile()
        {
            string comdetail = "";
            string cmdquery = "";
            try
            {
                con = connget.Getcompanyconnection();
                //qry = "select * from fl_report3000 ";
                cmdquery = "select fname,fcompanyaddress,fmobile from fl_companydetails where fmasterid=" + 1 + " ";

                SqlCommand cmd = new SqlCommand(cmdquery, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string name = (string)(reader["fname"]);
                        string add = (string)(reader["fcompanyaddress"]);
                        string mobile = (string)(reader["fmobile"]);
                        comdetail = name + "," + add + "," + mobile;
                    }
                }

                return comdetail;

            }
            catch
            {
                return "";
            }
        }

    }
}
