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
    interface IcustomerLedger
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
    }


    class customerledger : IcustomerLedger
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

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from flview_accountmaster  order by " + srrchfld + "", con);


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
            DataTable dgv_customerbillwisetable = new DataTable();
            dgv_customerbillwise.DataSource = null;
            dgv_customerbillwisetable.Reset();
            dgv_customerbillwisetable.Clear();
            dgv_customerbillwise.Rows.Clear();
            List<int> rowcolor = new List<int>();
            rowcolor.Clear();
            try
            {
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();
                DataTable dataTable = new DataTable();
                DataTable updatedTable = new DataTable();
                DataTable findt = new DataTable();

                List<string> adjustment = new List<string>();
                dt.Clear();
                dt1.Clear();
                dt2.Clear();
                dataTable.Clear();
                updatedTable.Clear();
                    findt.Clear();
                    findt.Reset();
                    updatedTable.Reset();
                    dataTable.Reset();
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
                double tot = 0;

                if (customer != "" && costcenter != "")
                {
                    string text = customer;
                    string[] fruits = text.Split(',');

                    int cusid = fruits.Count();

                    string ccenter = costcenter;
                    string[] costcen = ccenter.Split(',');

                    int cosid = costcen.Count();




                    for (int i = 0; i < cusid; i++)
                    {
                        int cus = Convert.ToInt32(fruits[i]);


                        for (int j = 0; j < cosid; j++)
                        {

                            int cos = Convert.ToInt32(costcen[j]);
                          /*  SqlDataAdapter da = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,    (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE WHEN fdebitacc=" + cus + "    and rt.fcostcenter in(" + cos + ")  and fdebitamount<0 AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fdebitamount when fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount<0 and rt.fvchindex != 3901  AND rt.fvchindex != 801 then fcreditamount else 0 END) AS DebitAmount,  SUM(CASE WHEN fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount>0  AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fcreditamount ELSE 0 END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) )   and rt.fcostcenter in(" + cos + ") AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate     HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END     SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; SELECT * FROM #FinalResults1; DROP TABLE #FinalResults1; ", con); withou update query */

                         //2026//SqlDataAdapter d = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,    (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE WHEN fdebitacc=" + cus + "    and rt.fcostcenter in(" + cos + ")  and fdebitamount<0 AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fdebitamount when fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount<0 and rt.fvchindex != 3901  AND rt.fvchindex != 801 then fcreditamount else 0 END) AS DebitAmount,  SUM(CASE WHEN fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount>0  AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fcreditamount ELSE 0 END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) )   and rt.fcostcenter in(" + cos + ") AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate     HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END     SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; ", con);


                         SqlDataAdapter da = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,    (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE WHEN fdebitacc=" + cus + "    and rt.fcostcenter in(" + cos + ")  and fdebitamount<0 AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fdebitamount when fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount<0 and rt.fvchindex != 3901  AND rt.fvchindex != 801 then fcreditamount else 0 END) AS DebitAmount,  SUM(CASE WHEN fcreditacc=" + cus + "   and rt.fcostcenter in(" + cos + ")  and fcreditamount>0  AND rt.fvchindex != 3901  AND rt.fvchindex != 801 THEN rt.fcreditamount ELSE 0 END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) )   and rt.fcostcenter in(" + cos + ") AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate     HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END     SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; update #FinalResults1 set  DebitAmount=ABS(DebitAmount),CreditAmount=ABS(CreditAmount), Balance= -Balance   select *from   #FinalResults1  DROP TABLE #FinalResults1 ;", con); 

                            

                            da.Fill(dt);
                        }
                    }

                }

              

                else if (customer != "" && costcenter == "")
                {

                    string text = customer;
                    string[] fruits = text.Split(',');

                    int cusid = fruits.Count();
                    for (int i = 0; i < cusid; i++)
                    {
                        int cus = Convert.ToInt32(fruits[i]);
                       
                      /*  SqlDataAdapter da = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; SELECT * FROM #FinalResults1; DROP TABLE #FinalResults1; ", con);

                        MessageBox.Show("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; SELECT * FROM #FinalResults1; DROP TABLE #FinalResults1; ");    without update query*/
 //2026//SqlDataAdapter d = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor;", con);

 SqlDataAdapter da = new SqlDataAdapter("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; update #FinalResults1 set  DebitAmount=ABS(DebitAmount),CreditAmount=ABS(CreditAmount), Balance= -Balance   select *from   #FinalResults1  DROP TABLE #FinalResults1 ;", con);

                        // MessageBox.Show("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor;  update #FinalResults1 set  DebitAmount=ABS(DebitAmount),CreditAmount=ABS(CreditAmount), Balance= -Balance     select *from   #FinalResults1  DROP TABLE #FinalResults1 ;");  

                        MessageBox.Show("IF OBJECT_ID('tempdb..#FinalResults1') IS NOT NULL BEGIN  DROP TABLE #FinalResults1;END DECLARE @Date VARCHAR(250), @DocumentNo VARCHAR(100),    @Name VARCHAR(100),    @CustomerName VARCHAR(100),  @DebitAmount DECIMAL(18, 2),    @CreditAmount DECIMAL(18, 2),    @Balance DECIMAL(18, 2) = 0,    @vindex INT,    @vno VARCHAR(250),   @finid INT,    @bid INT,     @debitacc INT,  @posamt DECIMAL(18,2),  @negamt DECIMAL(18,2),@PreviousDate VARCHAR(250),   @PreviousCustomerName VARCHAR(100);  CREATE TABLE #FinalResults1 (  RowNum INT IDENTITY(1,1) PRIMARY KEY,     Date VARCHAR(250),  DocumentNo VARCHAR(100),   Name VARCHAR(100),   CustomerName VARCHAR(100),    DebitAmount DECIMAL(18, 2),   CreditAmount DECIMAL(18, 2),    Balance DECIMAL(18, 2),   vindex INT,  vno VARCHAR(250),    finid INT,   bid INT,   debitacc INT,  posamt DECIMAL(18,2),  negamt DECIMAL(18,2)); DECLARE CumulativeCursor CURSOR FOR WITH RunningTotal AS ( SELECT fbid,   fdate,   fgross,   fsuspendflg,   fvchindex,   fvoucherno,    (SELECT fvoucherabr FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS voucherabr,    (SELECT InventorySign FROM fl_vouchertypes WHERE fvouchertype = fvchindex) AS inventorysign,    ffinid,   (  ( case when fcreditacc=" + cus + " then (SELECT fname FROM fl_customermaster WHERE fmasterid = fdebitacc) when fdebitacc = " + cus + " then(SELECT fname FROM fl_customermaster WHERE fmasterid = fcreditacc)  end)) AS Name ,   (SELECT fname FROM fl_customermaster WHERE fmasterid = " + cus + " ) AS CustomerName,    fdebitamount,   fdebitacc,   fcreditamount,   fcreditacc,    fcostcenter    FROM fl_data)SELECT MAX(CONVERT(VARCHAR, rt.fdate, 103)) AS Date,    MAX(rt.voucherabr ) AS DocumentNo,     MAX(rt.Name) AS Name,    MAX(rt.CustomerName) AS CustomerName,    SUM(CASE  WHEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0 END) < 0 THEN (CASE  WHEN rt.fdebitacc = " + cus + " THEN rt.fdebitamount   WHEN rt.fcreditacc = " + cus + " THEN rt.fcreditamount  ELSE 0   END) ELSE 0 END) AS DebitAmount,  SUM(CASE  WHEN (CASE   WHEN fdebitacc = " + cus + " THEN fdebitamount    WHEN fcreditacc = " + cus + " THEN fcreditamount  ELSE 0   END) > 0  THEN (CASE WHEN fdebitacc = " + cus + " THEN fdebitamount   WHEN fcreditacc = " + cus + " THEN fcreditamount   ELSE 0  END) ELSE 0  END) AS CreditAmount,    MAX(rt.fvchindex) AS vindex,    MAX(rt.fvoucherno) AS vno,    MAX(rt.ffinid) AS finid,    MAX(rt.fbid) AS bid,    MAX(rt.fdebitacc) AS debitacc,   SUM(CASE WHEN rt.fvchindex = 3901 or rt.fvchindex = 801  AND rt.fdebitamount < 0 THEN rt.fdebitamount ELSE 0 END) AS posamt,   SUM(CASE WHEN rt.fvchindex = 3901  or rt.fvchindex = 801 AND rt.fdebitamount > 0 THEN rt.fdebitamount ELSE 0 END) AS negval FROM RunningTotal AS rt WHERE rt.fdate >= '" + fdate + "' AND rt.fdate <= '" + tdate + "'  AND (rt.fdebitacc IN (" + cus + " )   or rt.fcreditacc in (" + cus + " ) ) AND ( (rt.fvchindex = 3901  or rt.fvchindex = 801) OR  (rt.fdebitamount != 0 AND rt.fcreditamount != 0 )) AND rt.fsuspendflg = 0 GROUP BY rt.fvchindex,  rt.fdebitamount,  rt.fvoucherno,   rt.fbid,  rt.fdate  HAVING SUM(CASE WHEN fdebitacc = " + cus + " THEN fdebitamount ELSE 0 END) != 0  or SUM(CASE WHEN fcreditacc = " + cus + " THEN fcreditamount ELSE 0 END) != 0         ORDER BY MIN(rt.fdate); OPEN CumulativeCursor; FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,   @CustomerName,  @DebitAmount,   @CreditAmount,  @vindex,  @vno,  @finid,  @bid, @debitacc, @posamt,  @negamt; WHILE @@FETCH_STATUS = 0 BEGIN  IF (@Date != @PreviousDate OR @CustomerName != @PreviousCustomerName) BEGIN SET @Balance = 0;   END  SET @Balance = @Balance + @DebitAmount + @CreditAmount;  INSERT INTO #FinalResults1 (Date, DocumentNo, Name, CustomerName, DebitAmount, CreditAmount, Balance, vindex, vno, finid, bid, debitacc, posamt, negamt)  VALUES (@Date,   @DocumentNo,  @Name,  @CustomerName, @DebitAmount,  @CreditAmount,  @Balance,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt); SET @PreviousDate = @Date;SET @PreviousCustomerName = @CustomerName;FETCH NEXT FROM CumulativeCursor INTO @Date,  @DocumentNo,  @Name,  @CustomerName,  @DebitAmount,  @CreditAmount,  @vindex,  @vno,  @finid,  @bid,  @debitacc,  @posamt,  @negamt; END CLOSE CumulativeCursor; DEALLOCATE CumulativeCursor; SELECT * FROM #FinalResults1; DROP TABLE #FinalResults1; ");

                        da.Fill(dt);
                        int totc = dt.Rows.Count;
                    }

                }

                int t1 = dt.Rows.Count;

                int t2 = dt1.Rows.Count;

                int t3 = dt2.Rows.Count; 
               
        // Import structure from the first DataTable
        findt = dt1.Clone();

        // Import rows from each DataTable
        findt.Merge(dt);
        findt.Merge(dt1);
        findt.Merge(dt2);

        int c = findt.Rows.Count;


              

                // Change the column name from "OldColumnName" to "NewColumnName"
             

              

              

                // Assuming 'dataTable' is your existing DataTable
 dataTable = findt; // Your method to get the current DataTable

 // Assuming updatedTable is created as you described and dataTable contains the data
 updatedTable = dataTable.Clone();
 int a = updatedTable.Rows.Count;
 if (c != 0)
{
 // Variables to store previous document number and date
 string previousDocumentNo = string.Empty;
 string previousDate = string.Empty;

 // Variables to accumulate totals
 decimal totalDebitAmount = 0;
 decimal totalCreditAmount = 0;
 decimal totalBalance = 0;

 decimal overallTotalDebitAmount = 0;
 decimal overallTotalCreditAmount = 0;
 decimal overallTotalBalance = 0;

 // Iterate through each row in the original DataTable
 for (int i = 0; i < dataTable.Rows.Count; i++)
 {
     // Current row
     DataRow currentRow = dataTable.Rows[i];
     string currentDocumentNo = currentRow["CustomerName"].ToString();
     string currentDate = currentRow["date"].ToString();

     // Get the amounts from the current row
     decimal debitAmount = Convert.ToDecimal(currentRow["DebitAmount"]);
     decimal creditAmount = Convert.ToDecimal(currentRow["CreditAmount"]);
     decimal balance = Convert.ToDecimal(currentRow["Balance"]);

     // Accumulate totals
     totalDebitAmount += debitAmount;
     totalCreditAmount += creditAmount;
     totalBalance += balance;

     overallTotalDebitAmount += debitAmount;
     overallTotalCreditAmount += creditAmount;
     overallTotalBalance += balance;


     // If this is a new group of documentno and date
     //if (currentDocumentNo != previousDocumentNo || currentDate != previousDate)
     if (currentDocumentNo != previousDocumentNo)
     {
         // Add a row before the group
         DataRow beforeRow = updatedTable.NewRow();
        
         beforeRow["CustomerName"] = currentDocumentNo; // or CustomerName if you want to use that variable
         updatedTable.Rows.Add(beforeRow);

         // Add the index to rowcolor list
         rowcolor.Add(i + 1);
      
         // Reset totals for the new group
        // totalDebitAmount = 0;
        // totalCreditAmount = 0;
        // totalBalance = 0;
     }

     // Add the actual row from the DataTable
     updatedTable.ImportRow(currentRow);

     // Check if the next row has a different documentno or date (end of the group)
     bool isLastRow = (i == dataTable.Rows.Count - 1);
     string nextDocumentNo = !isLastRow ? dataTable.Rows[i + 1]["CustomerName"].ToString() : string.Empty;
     string nextDate = !isLastRow ? dataTable.Rows[i + 1]["date"].ToString() : string.Empty;

     // If it's the last row or the next document is different
    // if (isLastRow || currentDocumentNo != nextDocumentNo || currentDate != nextDate)
     if (isLastRow || currentDocumentNo != nextDocumentNo) 
     {

         // Add a row after the group with total amounts
         DataRow afterRow = updatedTable.NewRow();
         afterRow["Name"] = "Total"; // Label for the total row
         afterRow["DebitAmount"] = totalDebitAmount; // Set total debit amount
         afterRow["CreditAmount"] = totalCreditAmount; // Set total credit amount
        // afterRow["Balance"] = totalBalance; // Set total balance
         updatedTable.Rows.Add(afterRow);

         totalDebitAmount = 0;
          totalCreditAmount = 0;
          totalBalance = 0;
     }

     // Update the previous documentno and date
     previousDocumentNo = currentDocumentNo;
     previousDate = currentDate;
 }




 DataRow overallTotalRow = updatedTable.NewRow();
           
 overallTotalRow["Name"] = "Total"; // Label for the overall total row
 overallTotalRow["DebitAmount"] = overallTotalDebitAmount; // Set total debit amount
 overallTotalRow["CreditAmount"] = overallTotalCreditAmount; // Set total credit amount
// overallTotalRow["Balance"] = overallTotalBalance; // Set total balance
 updatedTable.Rows.Add(overallTotalRow);

 // Bind updatedTable to DataGridView
 dgv_customerbillwise.DataSource = updatedTable;


 dgv_customerbillwise.Columns["CustomerName"].HeaderText = "Name";
 



 for (int j = 0; j < dgv_customerbillwise.Columns.Count; j++)
 {

     string customerName = dgv_customerbillwise.Columns[j].Name.ToString();
     if (j == 5 ||j==6 || j==7)
     {
         dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
     }
    
     else
     {



         dgv_customerbillwise.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;


     }
 }


 
     if (dgv_customerbillwise.DataSource != null && dgv_customerbillwise.DataSource is DataTable)
     {




         dgv_customerbillwisetable = (DataTable)dgv_customerbillwise.DataSource;




         // Now, dt can be used safely.
     }



     dgv_customerbillwise.Columns[0].Visible = false;
     dgv_customerbillwise.Columns[8].Visible = false;

     dgv_customerbillwise.Columns[9].Visible = false;
     dgv_customerbillwise.Columns[10].Visible = false;
     dgv_customerbillwise.Columns[11].Visible = false;
     dgv_customerbillwise.Columns[12].Visible = false;
     dgv_customerbillwise.Columns[13].Visible = false;
     dgv_customerbillwise.Columns[14].Visible = false;

     dgv_customerbillwise.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Disable autosizing for this column
     dgv_customerbillwise.Columns[4].Width = 200;
     dgv_customerbillwise.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Disable autosizing for this column
     dgv_customerbillwise.Columns[1].Width = 150;
     dgv_customerbillwise.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Disable autosizing for this column
     dgv_customerbillwise.Columns[2].Width = 150;
     dgv_customerbillwise.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Disable autosizing for this column
     dgv_customerbillwise.Columns[3].Width = 200;
     dgv_customerbillwise.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Disable autosizing for this column
     dgv_customerbillwise.Columns[7].Width = 100;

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
                cmdquery = "select AccType,GrpChk from flview_accountmaster where Name='" + customername + "' ";
               // MessageBox.Show(cmdquery);


                SqlCommand cmd = new SqlCommand(cmdquery, con);
                int grp = 0;

                int mid = 0;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        grp = (int)(reader["AccType"]);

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

        public string childget(int customername)
        {
            try
            {
                string cmdquery = "";
                con = connget.Getcompanyconnection();
                cmdquery = "select mid from flview_accountmaster where  AccType=" + customername + "  and GrpChk=0 ";
            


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
    }

}
