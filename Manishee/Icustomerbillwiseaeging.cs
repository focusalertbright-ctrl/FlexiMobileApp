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
    interface Icustomerbillwiseaeging
    {

        bool LoadCustomermasterSITS(ComboBox cmb);

        bool LoadcostcenterSITS(ComboBox cmb);

        DataTable bilwiseageing(DataGridView dgv_customerbillwise, string fdate, string tdate, string customer, string costcenter);

        DataTable LoadChainGroupForReport(String mid, String view, String table, String storedprocedure);//load chain group for product and warehouse master in stock ledger report

       

        string parentcustomername(string customername);

        string childget(int customername);

        string costcenterchildget(int costcenter);

        string parentcostcentername(string costcentername);

        string comdetaile();

        int bid(string inv, string vchind, int bid);


        int refbid(string inv, string vchind, int bid);


        bool LoadVendorCustomermasterSITS(ComboBox cmb);



    }


    class CustomerBWaeging : Icustomerbillwiseaeging
    {

        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        string vouno = "";
      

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

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster where  Type in('Customer','Customer/Supplier') order by " + srrchfld + "", con);


                //MessageBox.Show("select " + srrchfld + ",mid from flview_accountmaster where  Type in('Customer','Customer/Supplier') order by " + srrchfld + "");
                DataTable dt = new DataTable();

                da.Fill(dt);

                /*cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";*/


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




        public DataTable bilwiseageing(DataGridView dgv_customerbillwise, string fdate, string tdate, string customer, string costcenter)
        {
            DataTable dgv_customerbillwisetable = new DataTable() ;
            dgv_customerbillwise.DataSource = null;
            dgv_customerbillwisetable.Clear();
            dgv_customerbillwise.Rows.Clear();
            try
            {
                DataTable dt = new DataTable();

             
                List<string> adjustment = new List<string>();
                dt.Clear();
                List<double> totval = new List<double>();

                List<int> delrows = new List<int>();

                HashSet<string> uniqueItems = new HashSet<string>(adjustment);

                // Convert back to a List if needed
                List<string> result = uniqueItems.ToList();
                adjustment.Clear();
                uniqueItems.Clear();
                result.Clear();
                totval.Clear();
                con = connget.Getcompanyconnection();
                 double tot=0;

                /* if (customer != "" && costcenter !="")
                 {
                     // SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and  fl_billadjust.freftype<>2 group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,qry1.BillNo,qry1.Date,qry1.DueDate,CONVERT(varchar,Abs(qry1.BillAmount)) as BillAmt,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjAmt,BillAmount-(AdjAmt+DebitAmount+TDS) as 'Balance' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())  AS [Ageing Days],CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 0 AND 30 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE '' END AS [0-30 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 31 AND 60 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50), CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 61 AND 90 AND qry1.BillAmount - qry1.AdjAmt <> 0 THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE ''  END AS [61-90 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 91 AND 120 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE ''  END AS [91-120 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 121 AND 180 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [121-180 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) > 180 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [above 180 days] from qry1 order by qry1.faccid", con);

                     SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount ,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid in(" + costcenter + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,CONVERT(varchar,Abs(qry1.BillAmount)) as InvoiceAmount,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0) order by qry1.faccid", con);

                    // MessageBox.Show("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid,Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount ,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid in(" + costcenter + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,CONVERT(varchar,Abs(qry1.BillAmount)) as InvoiceAmount,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where qry1.drcr>0 order by qry1.faccid");


                     da.Fill(dt);
                 }

              

                 else if (customer != "" && costcenter == "")
                 {
                     
                    // SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,CONVERT(varchar,Abs(qry1.BillAmount)) as InvoiceAmount,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE '' END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50), CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))) ELSE ''  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE ''  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE ''  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))) ELSE ''  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [above 180 days] from qry1 order by qry1.faccid", con);
                     SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,Abs(qry1.BillAmount) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0) order by qry1.faccid", con);

                    // MessageBox.Show("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,Abs(qry1.BillAmount) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where qry1.drcr>0 order by qry1.faccid");
                     //"WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,Abs(qry1.BillAmount) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where qry1.drcr>0 order by qry1.faccid"   privious query

                     da.Fill(dt);
                 }*/


                 if (customer != "" && costcenter != "")
                 {
                     // SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and  fl_billadjust.freftype<>2 group by fl_billadjust.faccid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,qry1.BillNo,qry1.Date,qry1.DueDate,CONVERT(varchar,Abs(qry1.BillAmount)) as BillAmt,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjAmt,BillAmount-(AdjAmt+DebitAmount+TDS) as 'Balance' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())  AS [Ageing Days],CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 0 AND 30 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE '' END AS [0-30 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 31 AND 60 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50), CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [31-60 days], CASE WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 61 AND 90 AND qry1.BillAmount - qry1.AdjAmt <> 0 THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE ''  END AS [61-90 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 91 AND 120 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)))  ELSE ''  END AS [91-120 days], CASE  WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) BETWEEN 121 AND 180 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [121-180 days],CASE WHEN DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()) > 180 AND qry1.BillAmount - qry1.AdjAmt <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [above 180 days] from qry1 order by qry1.faccid", con);

                     SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Billamount1,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + " ) and fl_billadjust.fcostid in(" + costcenter + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,((-1) *qry1.BillAmount1) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,((-1) *qry1.Billamount1)-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0) order by qry1.faccid", con);

                    // MessageBox.Show("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid,Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount ,SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ") and fl_billadjust.fcostid in(" + costcenter + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,CONVERT(varchar,Abs(qry1.BillAmount)) as InvoiceAmount,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where qry1.drcr>0 order by qry1.faccid");

                    

                     da.Fill(dt);
                 }



                 else if (customer != "" && costcenter == "")
                 {

                     // SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,CONVERT(varchar,Abs(qry1.BillAmount)) as InvoiceAmount,CONVERT(varchar,case when qry1.AdjAmt=0 then '' else convert(varchar,qry1.AdjAmt) end) as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE '' END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50), CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))) ELSE ''  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE ''  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)))  ELSE ''  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))) ELSE ''  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CONVERT(VARCHAR(50),CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2))) ELSE ''  END AS [above 180 days] from qry1 order by qry1.faccid", con);
                     SqlDataAdapter da = new SqlDataAdapter("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Billamount1,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + " )  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,((-1) *qry1.BillAmount1) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,((-1) *qry1.Billamount1)-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0) order by qry1.faccid", con);

                    // MessageBox.Show("WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Billamount1,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + " )  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,((-1) *qry1.BillAmount1) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,((-1) *qry1.Billamount1)-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND ((-1) *qry1.Billamount1) - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(((-1) *qry1.Billamount1) - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where  (qry1.BillAmount<>0 or qry1.AdjAmt<>0) order by qry1.faccid");
                    //"WITH qry1 AS (SELECT Max(case when fl_billadjust.fRef<0 then fl_data.fvoucherno else '' end) as Voucherno, Max(case when fl_billadjust.fRef<0 then fl_data.fvchindex else 0 end) as Vindex,Max(case when fl_billadjust.fRef<0 then fl_data.ffinid else 0 end) as fid, Max(case when fl_billadjust.fRef<0 then fl_header.fcustomerorderno else '' end) as BillNo, fl_billadjust.faccid as faccid,fl_billadjust.fcostid AS fcostid,(case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end) as fRef,max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end) as fRefId,MAX(case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDate_,103) else '' end) as Date, Max( case when fl_billadjust.fRef<0 then convert(varchar,fl_billadjust.fDueDate,103) else '' end) as DueDate,Abs(SUM( case when fl_billadjust.fRef<0 then  cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as BillAmount,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (3)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as AdjAmt,Sum(case when (fl_billadjust.fRefId not in (fl_data.fbid)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end) as Balance,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (4)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as TDS,Abs(sum(case when (fl_billadjust.fRefId in (fl_data.fbid) and fl_billadjust.freftype in (5)) then cast(fl_billadjust.fAmount as decimal(38,2)) else 0 end)) as DebitAmount , SUM( case when fl_billadjust.fRef<0 then  fl_billadjust.fAmount else 0 end) as drcr FROM fl_billadjust    INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid INNER JOIN fl_header ON fl_data.fhid = fl_header.hid where fl_data.fdate >= '" + fdate + "' AND fl_data.fdate <= '" + tdate + "' and fl_billadjust.faccid in(" + customer + ")  and fl_billadjust.freftype<>2 group by fl_billadjust.faccid, fl_billadjust.fcostid, (case when fl_billadjust.fRef<0 then (fl_billadjust.fRef+432147483648) else (fl_billadjust.fRef+432147483648-432147483648) end)having Max(case when fl_billadjust.fRef<0 then fl_billadjust.fRefId else 0 end)>0) select  qry1.BillNo,qry1.Date,qry1.DueDate,(select fname from fl_customermaster where fmasterid=qry1.faccid) as CustomerName,Abs(qry1.BillAmount) as InvoiceAmount,case when qry1.AdjAmt=0 then '' else cast(qry1.AdjAmt as float) end as AdjustAmount,qry1.BillAmount-(qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) as 'BalanceAmount' , CONVERT(varchar,Abs(qry1.TDS)) AS TDS,CONVERT(varchar,Abs(qry1.DebitAmount)) AS DebitAmount, ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE()))  AS [Ageing Days],CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 0 AND 30 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE  CAST(0 AS DECIMAL(38, 2))  END AS [0-30 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 31 AND 60 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN  CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [31-60 days], CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 61 AND 90 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0 THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [61-90 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 91 AND 120 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2))  ELSE 0  END AS [91-120 days], CASE  WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) BETWEEN 121 AND 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) AS DECIMAL(38, 2)) ELSE 0  END AS [121-180 days],CASE WHEN ABS(DATEDIFF(DAY, CONVERT(DATE, qry1.Date, 103), GETDATE())) > 180 AND qry1.BillAmount - (qry1.AdjAmt+qry1.DebitAmount+qry1.TDS) <> 0  THEN CAST(qry1.BillAmount - qry1.AdjAmt AS DECIMAL(38, 2)) ELSE 0  END AS [above 180 days],Voucherno,Vindex,fid from qry1 where qry1.drcr>0 order by qry1.faccid"   privious query

                    


                    da.Fill(dt);
                 }

               


                 int c = dt.Rows.Count;


              
                if( c!=0)
                {
                     dgv_customerbillwise.DataSource = dt;

                   List<string> columnValues = dt.AsEnumerable().Select(row => row.Field<string>(0)).ToList();
                   List<string> listWithoutDuplicates = columnValues.Distinct().ToList();
                   List<double> totalindx = new List<double>();
                   List<double> totalval = new List<double>();

                   List<double> adjustval = new List<double>();
                   List<double> balval = new List<double>();

                   List<double> TDS = new List<double>();

                   List<double> DEBIT = new List<double>();

                   List<double> One = new List<double>();
                   List<double> Two = new List<double>();
                   List<double> Three = new List<double>();
                   List<double> Four = new List<double>();
                   List<double> Five = new List<double>();
                   List<double> Six = new List<double>();
                 

                   totalval.Clear();
                   totalindx.Clear();
                   adjustval.Clear();
                   balval.Clear();

                   TDS.Clear();
                   DEBIT.Clear();
                   One.Clear();
                   Two.Clear();
                   Three.Clear();
                   Four.Clear();
                   Five.Clear();
                   Six.Clear();


                Dictionary<string, int> lastOccurrenceIndices = new Dictionary<string, int>();
                DataTable dataTable = (DataTable)dgv_customerbillwise.DataSource;

                dataTable.Columns.Add("SNO", typeof(string));
                dataTable.Columns["SNO"].SetOrdinal(0);

                for (int newcolcnt = 0; newcolcnt < dataTable.Rows.Count; newcolcnt++)
                {
                    //newcolcnt + 1
                    dataTable.Rows[newcolcnt]["SNO"] = (newcolcnt + 1);
                    // newcolcnt++;
                    //MessageBox.Show(dt.Rows[newcolcnt]["serialNO"].ToString());
                }

             /*   double t5 = 0;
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
                foreach (DataRow row in dataTable.Rows)
                {
                    if (row[5] != DBNull.Value)
                        t5 += Convert.ToDouble(row[5]);

                    if (row[6] != DBNull.Value)
                        t6 += Convert.ToDouble(row[6]);

                    if (row[7] != DBNull.Value)
                        t7 += Convert.ToDouble(row[7]);
                    if (row[8] != DBNull.Value)
                        t8 += Convert.ToDouble(row[8]);
                    if (row[9] != DBNull.Value)
                        t9 += Convert.ToDouble(row[10]);
                    if (row[11] != DBNull.Value)
                        t11 += Convert.ToDouble(row[11]);
                    if (row[12] != DBNull.Value)
                        t12 += Convert.ToDouble(row[12]);
                    if (row[13] != DBNull.Value)
                        t13 += Convert.ToDouble(row[13]);
                    if (row[14] != DBNull.Value)
                        t14 += Convert.ToDouble(row[14]);
                    if (row[15] != DBNull.Value)
                        t15 += Convert.ToDouble(row[15]);
                    if (row[16] != DBNull.Value)
                        t16 += Convert.ToDouble(row[16]);
                }

                // Create a new row for the totals
                DataRow totalRow = dataTable.NewRow();

                // Optionally set any text in other columns (e.g., column 0 for a label like "Total")
                totalRow[0] = "Total";
                totalRow[5] = t5;
                totalRow[6] = t6;
                totalRow[7] = t7;
                totalRow[8] = t8;
                totalRow[9] = t9;
                totalRow[11] = t11;
                totalRow[12] = t12;
                totalRow[13] = t13;
                totalRow[14] = t14;
                totalRow[15] = t15;
                totalRow[16] = t16;


                // Add the totals row to the DataTable
                dataTable.Rows.Add(totalRow);*/




                // Step 1: Identify the last occurrence indices
                for (int rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
                {
                    // Get the customer name from the first column
                    string customerName = dataTable.Rows[rowIndex][4].ToString();

                    // Update the index for the customer name

                    lastOccurrenceIndices[customerName] = rowIndex;
                }

                // Step 2: Insert new rows after the last occurrence of each customer
                int offset = 0; // Keep track of the offset due to inserted rows
                foreach (var entry in lastOccurrenceIndices)
                {
                    int insertIndex = entry.Value + 1 + offset; // Insert after the last occurrence, adjusted by the offset


                    // Create a new row
                    DataRow newRow = dataTable.NewRow();


                    //newRow[0] = entry.Key + "Sub Total"; // Label this row as a total for the customer
                    newRow[0] ="Sub Total"; // Label this row as a total for the customer
                  
                    dataTable.Rows.InsertAt(newRow, insertIndex);
                    totalindx.Add(insertIndex);


 offset++;
                }




             
             

             



                  dgv_customerbillwise.DataSource=null;
                  dgv_customerbillwise.DataSource = dataTable;



                  




                double billamount = 0;
                double adjustamount = 0;
                double balanceamt = 0;

                double tds = 0;
                double debitamount = 0;
                double thritybelow = 0;
                double two = 0;
                double three = 0;
                double four = 0;
                double five = 0;
                double six = 0;

               /* for (int i = 0; i < listWithoutDuplicates.Count; i++)
                {
                    billamount = 0;
                    adjustamount = 0;
                     balanceamt = 0;

                    for (int j = 0; j < dgv_customerbillwise.Rows.Count-1; j++)
                    {

                        if (dgv_customerbillwise.Rows[j].Cells[4].Value.ToString() != "" )
                        {
                            if (dgv_customerbillwise.Rows[j].Cells[0].Value.ToString() == listWithoutDuplicates[i])
                            {
                                if(dgv_customerbillwise.Rows[j].Cells[4].Value.ToString() !="")
                                {
                                billamount += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[4].Value.ToString());
                                }

                                if (dgv_customerbillwise.Rows[j].Cells[5].Value.ToString() != "")
                                {
                                    adjustamount += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[5].Value.ToString());
                                }

                                if (dgv_customerbillwise.Rows[j].Cells[6].Value.ToString() != "")
                                {
                                    balanceamt += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[6].Value.ToString());
                                }
                            }
                        }
                       
                    }

                    totalval.Add(billamount);
                    adjustval.Add(adjustamount);
                    balval.Add(balanceamt);
                }*/


                for (int j = 0; j <= dgv_customerbillwise.Rows.Count-1 ; j++)
                {
                    if(dgv_customerbillwise.Rows[j].Cells[0].Value != null)
                    {
                    if (dgv_customerbillwise.Rows[j].Cells[0].Value.ToString() == "Sub Total" )
                    {

                        totalval.Add(billamount);
                        adjustval.Add(adjustamount);
                        balval.Add(balanceamt);


                        TDS.Add(tds);
                        DEBIT.Add(debitamount);
                        One.Add(thritybelow);
                        Two.Add(two);
                        Three.Add(three);
                        Four.Add(four);
                        Five.Add(five);
                        Six.Add(six);

                        billamount = 0;
                        adjustamount = 0;
                        balanceamt = 0;

                        tds = 0;
                         debitamount = 0;
                         thritybelow = 0;
                         two = 0;
                         three = 0;
                         four = 0;
                         five = 0;
                         six = 0;

                        continue;
                    }
                    if (dgv_customerbillwise.Rows[j].Cells[5].Value.ToString() != "")
                    {
                        //if (dgv_customerbillwise.Rows[j].Cells[0].Value.ToString() == listWithoutDuplicates[i])
                        //{
                            if (dgv_customerbillwise.Rows[j].Cells[5].Value.ToString() != "")
                            {

                                billamount += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[5].Value.ToString());
                            }

                            if (dgv_customerbillwise.Rows[j].Cells[6].Value.ToString() != "")
                            {
                                adjustamount += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[6].Value.ToString());
                            }

                            if (dgv_customerbillwise.Rows[j].Cells[7].Value.ToString() != "")
                            {
                                balanceamt += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[7].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[8].Value.ToString() != "")
                            {
                                tds += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[8].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[9].Value.ToString() != "")
                            {
                                debitamount += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[9].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[11].Value.ToString() != "")
                            {
                                thritybelow += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[11].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[12].Value.ToString() != "")
                            {
                                two += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[12].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[13].Value.ToString() != "")
                            {
                                three += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[13].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[14].Value.ToString() != "")
                            {
                                four += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[14].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[15].Value.ToString() != "")
                            {
                                five += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[15].Value.ToString());
                            }
                            if (dgv_customerbillwise.Rows[j].Cells[16].Value.ToString() != "")
                            {
                                six += Convert.ToDouble(dgv_customerbillwise.Rows[j].Cells[16].Value.ToString());
                            }
                        //}
                    }
                }

                }


               

                for (int i = 0; i < totalindx.Count;i++ )
                {
                   // MessageBox.Show(totalindx[i].ToString());
                 
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].DefaultCellStyle.Font = new Font(dgv_customerbillwise.Font, FontStyle.Bold);
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].DefaultCellStyle.ForeColor = Color.Black;

                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[5].Value = totalval[i];
                  

                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[6].Value = adjustval[i];

                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[7].Value = balval[i];

                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[8].Value = TDS[i];

                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[9].Value = DEBIT[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[11].Value = One[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[12].Value = Two[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[13].Value = Three[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[14].Value = Four[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[15].Value = Five[i];
                    dgv_customerbillwise.Rows[Convert.ToInt32(totalindx[i])].Cells[16].Value = Six[i];




                    dgv_customerbillwise.Columns[5].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[6].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[7].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[8].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[9].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[11].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[12].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[13].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[14].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[15].DefaultCellStyle.Format = "N2";
                    dgv_customerbillwise.Columns[16].DefaultCellStyle.Format = "N2";
                   
                             
                }




                DataTable newtable = (DataTable)dgv_customerbillwise.DataSource;

                // Create a new row
                DataRow totalRow = dt.NewRow();

            

            
                totalRow[0] = "Total";
                totalRow[5] = totalval.Sum();
                totalRow[6] = adjustval.Sum() ;
                totalRow[7] = balval.Sum();
                totalRow[8] = TDS.Sum();
                totalRow[9] = DEBIT.Sum();
                totalRow[11] = One.Sum();
                totalRow[12] = Two.Sum();
                totalRow[13] = Three.Sum();
                totalRow[14] = Four.Sum();
                totalRow[15] = Five.Sum();
                totalRow[16] = Six.Sum(); ;


                // Add the totals row to the DataTable
                dataTable.Rows.Add(totalRow);
                dgv_customerbillwise.DataSource = newtable;
              

                if (dgv_customerbillwise.DataSource != null && dgv_customerbillwise.DataSource is DataTable)
                {


                  
                  
                    dgv_customerbillwisetable = (DataTable)dgv_customerbillwise.DataSource;




                    // Now, dt can be used safely.
                }

               


                for (int j = 0; j < dgv_customerbillwise.Columns.Count; j++)
                {

                    string customerName = dgv_customerbillwise.Columns[j].Name.ToString();
                    if(j<5)
                    {
                        dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    }
                    else if (customerName == "Ageing Days")
                    {
                        dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    else 
                    {


                      
                        dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;

                        
                    }
                }


                dgv_customerbillwise.Columns[17].Visible = false;
                dgv_customerbillwise.Columns[18].Visible = false;

                dgv_customerbillwise.Columns[19].Visible = false;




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
                cmdquery = "select mid from flview_accountmaster where  Grpid=" + customername + "  and GrpChk=0 and Type in('Customer','Customer/Supplier')";
            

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

               // MessageBox.Show(cmdquery);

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




        public DataTable LoadChainGroupForReport(String mid, String view, String table, String storedprocedure)
        {
            DataTable dt2 = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();



                int idchk = LoadChainGroupCount(mid, view);


                if (idchk == 0)
                {
                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    SqlDataAdapter da = new SqlDataAdapter("select fmasterid as fMasterId," + srrchfld + " from " + table + " where fmasterid=" + mid + "", con);

                   // MessageBox.Show("select fmasterid as fMasterId," + srrchfld + " from " + table + " where fmasterid=" + mid + "");


                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    con.Close();

                    return dt;
                }
                else
                {


                    int srch = AccountSearch("" + storedprocedure + "");

                    String srrchfld = "";

                    if (srch == 0)
                    {
                        srrchfld = "fname";

                    }

                    else
                    {
                        srrchfld = "fcode";

                    }



                    //SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "] FROM cte where [fIsGrp]=0", con);//with loop query

                    SqlDataAdapter da = new SqlDataAdapter("WITH cte AS(SELECT [fMasterId] , [fgrpid],[fIsGrp],[" + srrchfld + "],CAST(0 AS varbinary(max)) AS Level FROM [dbo].[" + table + "] WHERE [fgrpid] =" + mid + " or [fMasterId]=0 UNION ALL SELECT i.[fMasterId], i.[fgrpid],i.[fIsGrp],i.[" + srrchfld + "],Level + CAST(i.[fMasterId]  AS varbinary(max)) AS Level FROM [dbo].[" + table + "]  i INNER JOIN cte c ON c.[fMasterId]  = i.[fgrpid])Select SUBSTRING(( SELECT ',' + convert(varchar,[fMasterId]) AS 'data()' FROM cte  where [fIsGrp]=0 and [fMasterId]>0 FOR XML PATH('')),2,9999) as fMasterId", con);//without loop query

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    con.Close();

                    return dt;
                }





            }

            catch (Exception E)
            {
                con.Close();

                return dt2;

            }


        }

        public int LoadChainGroupCount(String mid, String view)
        {


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select GrpChk from " + view + " where mid=" + mid + "", con);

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


        public int bid(string inv, string vchind, int bid)
        {
            int BID = 0;
            try
            {
                SqlDataAdapter netdgv = new SqlDataAdapter("select fbid from flview_datareport where fvchindex=" + vchind + " and InvoiceNo='" + inv + "' and ffinid=1", con);
                // MessageBox.Show("select fbid from flview_datareport where fvchindex=" + vchind + " and InvoiceNo='" + inv + "' and ffinid=1");
                DataTable netdt = new DataTable();
                netdgv.Fill(netdt);


                for (int i = 0; i <= netdt.Rows.Count; i++)
                {

                    object column = netdt.Rows[i][0];
                    int cname = Convert.ToInt32(column);
                    if (bid == cname)
                    {
                        BID = i;
                        break;
                    }
                }


                return BID;
            }
            catch
            {
                return 0;
            }
        }



        public int refbid(string inv, string vchind, int bid)
        {
            int BID = 0;
            try
            {
                SqlDataAdapter netdgv = new SqlDataAdapter("select fbid from flview_datareport where fvchindex=" + vchind + " and InvoiceNo='" + inv + "' and ffinid=1", con);
                //MessageBox.Show("select fbid from flview_datareport where fvchindex=" + vchind + " and InvoiceNo='" + inv + "' and ffinid=1");
                DataTable netdt = new DataTable();
                netdgv.Fill(netdt);


                for (int i = 0; i < netdt.Rows.Count; i++)
                {

                    object column = netdt.Rows[i][0];
                    int cname = Convert.ToInt32(column);
                    if (bid == i)
                    {
                        BID = cname;
                    }
                }


                return BID;
            }
            catch
            {
                return 0;
            }
        }


        public bool LoadVendorCustomermasterSITS(ComboBox cmb)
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
                //MessageBox.Show("select " + srrchfld + ",mid from flview_accountmaster where  Type in('Supplier','Customer/Supplier') order by " + srrchfld + "");
                DataTable dt = new DataTable();

                da.Fill(dt);

                /*cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";*/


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


    }
}
