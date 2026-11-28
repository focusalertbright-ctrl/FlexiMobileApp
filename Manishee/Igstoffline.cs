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
    interface Igstoffline
    {

        DataTable exceltable(int month,int year,int flg);

        string gstin();
    }

    class fl_gstoffline : Igstoffline
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        IData icomm = new fl_dataClass();
        String chkconnstr = "";


        public DataTable exceltable(int month, int year,int flg)
        {
            DataTable dt = new DataTable();
            DataTable dbt2c = new DataTable();
            try
            {
                string query = "";
                con = connget.Getcompanyconnection();

                if (flg == 2)
                {
                    query = "select  (select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'GSTIN/UIN of Recipient',(select fname from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'Receiver Name', max(InvoiceNo) as 'Invoice Number',max(Date) As 'Invoice date',min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value',max(fdebitaccstate) As 'Place Of Supply',max(reservflag) as'Reverse Charge','' as'Applicable % of Tax Rate',(select fname from fl_businesstype where fmasterid=max(fl_customermaster.fbusinesstype))as 'Invoice Type','' as 'E-Commerce GSTIN',max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate' ,sum(ftaxableval) as 'Taxable Value' ,max(fcessval) as 'Cess Amount' from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid where MONTH(convert(date,flview_datareport.Date,103))="+month+" and YEAR(convert(date,flview_datareport.Date,103))="+year+" and fvchindex=3000  and fcgstper+fsgstper+figstper<>'' group by InvoiceNo,ftax HAVING (SELECT fname FROM fl_businesstype WHERE fmasterid = MAX(fl_customermaster.fbusinesstype)) = 'B2B' OR (SELECT fname FROM fl_taxpayer WHERE fmasterid = MAX(flview_datareport.ftaxpayer)) = 'SEZ' order by MAX(CAST(InvoiceNo AS INT)) ASC";

                }
                else if(flg == 4)
                {
                    query = "select max(InvoiceNo) as 'Invoice Number',max(Date) as 'Invoice date',min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value', max(fdebitaccstate) as 'Place Of Supply','' as 'Applicable % of Tax Rate',max(figstper)  AS 'Rate',sum(ftaxableval) as 'Taxable Value',MAX(fcessval) as 'Cell Amount',(select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN' from flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = "+month+"  AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = "+year+" AND fvchindex = 3000  AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C' and figstper <>''   GROUP BY InvoiceNo ,ftax, fl_customermaster.fbusinesstype having min(fscreenvalue16)-min(fscreenvalue15)>=250000 ORDER BY InvoiceNo, ftax DESC";

                }
                else if (flg == 6)
                {
                   

                    //WITH InvoiceSummary AS (SELECT InvoiceNo, SUM(fgross)+SUM(fcgstval)+SUM(fsgstval)+SUM(figstval) AS TotalInvoiceValue FROM  flview_datareport WHERE  MONTH(CONVERT(date, Date, 103)) = 4  AND YEAR(CONVERT(date, Date, 103)) = 2023  AND fvchindex = 3000 GROUP BY InvoiceNo)SELECT (SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'GSTIN/UIN of Recipient',(SELECT fname FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'Receiver Name',flview_datareport.InvoiceNo AS 'Invoice Number',MAX(flview_datareport.Date) AS 'Invoice Date',InvoiceSummary.TotalInvoiceValue AS 'Invoice Value',MAX(flview_datareport.fdebitaccstate) AS 'Place Of Supply', MAX(flview_datareport.reservflag) AS 'Reverse Charge',MAX(flview_datareport.ftax) AS 'Applicable % of Tax Rate',(SELECT fname FROM fl_businesstype WHERE fmasterid = MAX(fl_customermaster.fbusinesstype)) AS 'Invoice Type',(SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'E-Commerce GSTIN',max(flview_datareport.fcgstper) + max(flview_datareport.fsgstper) + max(flview_datareport.figstper) AS 'Rate',SUM(flview_datareport.ftaxableval) AS 'Taxable Value',SUM(flview_datareport.fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster  ON  flview_datareport.fdebitacc1 = fl_customermaster.fmasterid INNER JOIN  InvoiceSummary ON  flview_datareport.InvoiceNo = InvoiceSummary.InvoiceNo WHERE MONTH(CONVERT(date, flview_datareport.Date, 103)) = 4  AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = 2023  AND fvchindex = 3000 GROUP BY  flview_datareport.InvoiceNo, InvoiceSummary.TotalInvoiceValue, flview_datareport.ftax ORDER BY flview_datareport.InvoiceNo;

                    //select  (select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'GSTIN/UIN of Recipient',(select fname from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'Receiver Name', max(InvoiceNo) as 'Invoice Number',max(Date) As 'Invoice date',min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value',max(fdebitaccstate) As 'Place Of Supply',max(reservflag) as'Reverse Charge',max(ftax) 'Applicable % of Tax Rate',(select fname from fl_businesstype where fmasterid=max(fl_customermaster.fbusinesstype))as 'Invoice Type',(select fGSTIN from fl_customermaster where fmasterid= max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN',max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate' ,sum(ftaxableval) as 'Taxable Value' ,max(fcessval) as 'Cess Amount' from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid where MONTH(convert(date,flview_datareport.Date,103))=4 and YEAR(convert(date,flview_datareport.Date,103))=2023 and fvchindex=3000 group by InvoiceNo,ftax order by InvoiceNo, ftax desc

                    //select 'OE' as 'Type' ,max(fdebitaccstate) As 'Place Of Supply',max(ftax) 'Applicable % of Tax Rate',max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate' ,sum(ftaxableval) as 'Taxable Value' ,max(fcessval) as 'Cess Amount',(select fGSTIN from fl_customermaster where fmasterid= max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN' from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid where MONTH(convert(date,flview_datareport.Date,103))=4 and YEAR(convert(date,flview_datareport.Date,103))=2023 and fvchindex=3000 and (SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = flview_datareport.fdebitacc1) = '' group by ftax order by  ftax desc  yesterday

                    //SELECT   MAX(fHSNCode) AS 'HSN','' AS 'Description',  MAX(InvoiceNo) AS 'UQC', SUM(fqty) AS 'Total Quantity',SUM(ftaxableval) + MAX(fcgstval) + MAX(fsgstval) + MAX(figstval) AS 'Total Value', MAX(fcgstper) + MAX(fsgstper) AS 'Rate', SUM(ftaxableval) AS 'Taxable Value', '' AS 'Intergrated Tax Amount', MAX(figstval) AS 'Central Tax Amount',  MAX(fcgstval) + MAX(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(date, flview_datareport.Date, 103)) = 4  AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = 2023  AND fvchindex = 3000  AND fHSNCode <> ''  GROUP BY   fHSNCode, ftax  ORDER BY   ftax DESC;  Hsncode query


                    query = "SELECT  'OE' AS 'Type',  MAX(fdebitaccstate) AS 'Place Of Supply',  '' AS 'Applicable % of Tax Rate',  MAX(figstper)+max(fcgstper)+max(fsgstper)  AS 'Rate', SUM(ftaxableval) AS 'Taxable Value',  MAX(fcessval) AS 'Cess Amount','' AS 'E-Commerce GSTIN' FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = "+month+"  AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = "+year+" AND fvchindex = 3000  AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C' and  figstper+fcgstper+fsgstper <>''  GROUP BY  ftax,fdebitaccstate, fl_customermaster.fbusinesstype having  NOT (max(figstper) <> '' AND MIN(fscreenvalue16) - MIN(fscreenvalue15) > 250000) ORDER BY ftax DESC";
                    
                       // query = "SELECT  'OE' AS 'Type',  MAX(fdebitaccstate) AS 'Place Of Supply',  '' AS 'Applicable % of Tax Rate', MAX(fcgstper) + MAX(fsgstper)  AS 'Rate', SUM(ftaxableval) AS 'Taxable Value',  MAX(fcessval) AS 'Cess Amount','' AS 'E-Commerce GSTIN' FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = " + month + "  AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = " + year + " AND fvchindex = 3000  AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C' GROUP BY ftax, fl_customermaster.fbusinesstype ORDER BY ftax DESC";  for cgstper and sgstper and igstper 

                   
                     //SELECT  'OE' AS 'Type',  MAX(fdebitaccstate) AS 'Place Of Supply',  '' AS 'Applicable % of Tax Rate',  MAX(fcgstper) + MAX(fsgstper) + MAX(figstper) AS 'Rate',  SUM(ftaxableval) AS 'Taxable Value',  MAX(fcessval) AS 'Cess Amount',  '' AS 'E-Commerce GSTIN' FROM flview_datareport INNER JOIN  fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = 4   AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = 2023 AND fvchindex = 3000   AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C';

                
                }
                else if (flg == 19)
                {
                    //query = "SELECT   MAX(fHSNCode) AS 'HSN','' AS 'Description', 'NOS-NUMBERS' AS 'UQC', SUM(fqty) AS 'Total Quantity',SUM(ftaxableval) + sum(fcgstval) + sum(fsgstval)  AS 'Total Value', MAX(fcgstper) + MAX(fsgstper) AS 'Rate', SUM(ftaxableval) AS 'Taxable Value', '' AS 'Intergrated Tax Amount', sum(fcgstval) AS 'Central Tax Amount',   sum(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(date, flview_datareport.Date, 103)) = " + month + "  AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = " + year + "  AND fvchindex = 3000  AND fHSNCode <> ''  and ftax <>''  GROUP BY   fHSNCode, ftax  ORDER BY   ftax ASC";
                   // query = "SELECT   MAX(fHSNCode) AS 'HSN','' AS 'Description', 'NOS-NUMBERS' AS 'UQC', SUM(fqty) AS 'Total Quantity',CASE  WHEN MAX(fsgstper) + MAX(fcgstper) <> 0 THEN SUM(ftaxableval) + SUM(fcgstval) + SUM(fsgstval) WHEN MAX(figstper) <> 0 THEN SUM(ftaxableval) + SUM(figstval)  ELSE SUM(ftaxableval) END AS 'Total Value',     CASE   WHEN MAX(fsgstper) + MAX(fcgstper) <> 0 THEN MAX(fsgstper) + MAX(fcgstper) WHEN MAX(figstper) <> 0 THEN MAX(figstper) ELSE 0 END AS 'Rate', SUM(ftaxableval) AS 'Taxable Value', '' AS 'Intergrated Tax Amount', sum(fcgstval) AS 'Central Tax Amount',   sum(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(date, flview_datareport.Date, 103)) = "+month+" AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = "+year+"  AND fvchindex = 3000  AND fHSNCode <> '' and ftax <>''   GROUP BY   fHSNCode, ftax  ORDER BY   ftax desc";

                    query = "SELECT   MAX(fHSNCode) AS 'HSN','' AS 'Description', 'NOS-NUMBERS' AS 'UQC', SUM(fqty) AS 'Total Quantity',SUM(ftaxableval)+SUM(fcgstval)+SUM(fsgstval)+SUM(figstval) AS 'Total Value',     CASE   WHEN MAX(fsgstper) + MAX(fcgstper) <> 0 THEN MAX(fsgstper) + MAX(fcgstper) WHEN MAX(figstper) <> 0 THEN MAX(figstper) ELSE 0 END AS 'Rate', SUM(ftaxableval) AS 'Taxable Value', SUM(figstval) AS 'Intergrated Tax Amount', sum(fcgstval) AS 'Central Tax Amount',   sum(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(date, flview_datareport.Date, 103)) = " + month + " AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = " + year + "  AND fvchindex = 3000  AND fHSNCode <> '' and ftax <>''   GROUP BY   fHSNCode, ftax  ORDER BY   ftax desc";
                
                }
                //MessageBox.Show(query);
                SqlDataAdapter da = new SqlDataAdapter(query, con);

                //WITH InvoiceSummary AS (SELECT InvoiceNo, SUM(fgross)+SUM(fcgstval)+SUM(fsgstval)+SUM(figstval) AS TotalInvoiceValue FROM  flview_datareport WHERE  MONTH(CONVERT(date, Date, 103)) = 4  AND YEAR(CONVERT(date, Date, 103)) = 2023  AND fvchindex = 3000 GROUP BY InvoiceNo)SELECT (SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'GSTIN/UIN of Recipient',(SELECT fname FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'Receiver Name',flview_datareport.InvoiceNo AS 'Invoice Number',MAX(flview_datareport.Date) AS 'Invoice Date',InvoiceSummary.TotalInvoiceValue AS 'Invoice Value',MAX(flview_datareport.fdebitaccstate) AS 'Place Of Supply', MAX(flview_datareport.reservflag) AS 'Reverse Charge',MAX(flview_datareport.ftax) AS 'Applicable % of Tax Rate',(SELECT fname FROM fl_businesstype WHERE fmasterid = MAX(fl_customermaster.fbusinesstype)) AS 'Invoice Type',(SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = MAX(flview_datareport.fdebitacc1)) AS 'E-Commerce GSTIN',max(flview_datareport.fcgstper) + max(flview_datareport.fsgstper) + max(flview_datareport.figstper) AS 'Rate',SUM(flview_datareport.ftaxableval) AS 'Taxable Value',SUM(flview_datareport.fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster  ON  flview_datareport.fdebitacc1 = fl_customermaster.fmasterid INNER JOIN  InvoiceSummary ON  flview_datareport.InvoiceNo = InvoiceSummary.InvoiceNo WHERE MONTH(CONVERT(date, flview_datareport.Date, 103)) = 4  AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = 2023  AND fvchindex = 3000 GROUP BY  flview_datareport.InvoiceNo, InvoiceSummary.TotalInvoiceValue, flview_datareport.ftax ORDER BY flview_datareport.InvoiceNo;

                //select  (select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'GSTIN/UIN of Recipient',(select fname from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1))as 'Receiver Name', max(InvoiceNo) as 'Invoice Number',max(Date) As 'Invoice date',min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value',max(fdebitaccstate) As 'Place Of Supply',max(reservflag) as'Reverse Charge',max(ftax) 'Applicable % of Tax Rate',(select fname from fl_businesstype where fmasterid=max(fl_customermaster.fbusinesstype))as 'Invoice Type',(select fGSTIN from fl_customermaster where fmasterid= max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN',max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate' ,sum(ftaxableval) as 'Taxable Value' ,max(fcessval) as 'Cess Amount' from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid where MONTH(convert(date,flview_datareport.Date,103))=4 and YEAR(convert(date,flview_datareport.Date,103))=2023 and fvchindex=3000 group by InvoiceNo,ftax order by InvoiceNo, ftax desc

                //select 'OE' as 'Type' ,max(fdebitaccstate) As 'Place Of Supply',max(ftax) 'Applicable % of Tax Rate',max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate' ,sum(ftaxableval) as 'Taxable Value' ,max(fcessval) as 'Cess Amount',(select fGSTIN from fl_customermaster where fmasterid= max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN' from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid where MONTH(convert(date,flview_datareport.Date,103))=4 and YEAR(convert(date,flview_datareport.Date,103))=2023 and fvchindex=3000 and (SELECT fGSTIN FROM fl_customermaster WHERE fmasterid = flview_datareport.fdebitacc1) = '' group by ftax order by  ftax desc  yesterday

                //SELECT   MAX(fHSNCode) AS 'HSN','' AS 'Description',  MAX(InvoiceNo) AS 'UQC', SUM(fqty) AS 'Total Quantity',SUM(ftaxableval) + MAX(fcgstval) + MAX(fsgstval) + MAX(figstval) AS 'Total Value', MAX(fcgstper) + MAX(fsgstper) AS 'Rate', SUM(ftaxableval) AS 'Taxable Value', '' AS 'Intergrated Tax Amount', MAX(figstval) AS 'Central Tax Amount',  MAX(fcgstval) + MAX(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid WHERE  MONTH(CONVERT(date, flview_datareport.Date, 103)) = 4  AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = 2023  AND fvchindex = 3000  AND fHSNCode <> ''  GROUP BY   fHSNCode, ftax  ORDER BY   ftax DESC;  Hsncode query

                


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


        public string gstin()
        {
            try
            {
                con = connget.Getcompanyconnection();
                string taxpayer = "";
                string b = "";
                taxpayer = "select fgstin from fl_gstconfiguration where fmasterid=1";
                SqlCommand cmd2 = new SqlCommand(taxpayer, con);
                //MessageBox.Show("select fmasterid from fl_gstconfiguration WHERE fname='" + com + "'");
                using (SqlDataReader reader2 = cmd2.ExecuteReader())
                {
                    if (reader2.Read())
                    {
                        b = (reader2["fgstin"]).ToString();

                    }
                }
                con.Close();
                return b;
            }
            catch
            {
                return "";
            }
        }

    }
}
