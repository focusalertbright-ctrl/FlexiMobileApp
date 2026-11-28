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
using System.Globalization;

namespace Manishee
{
    interface Ibarcode
    {

        DataTable printset(string invo,string vtype,string finid);
        DataTable printset1();
        DataTable printsetcustom();

        string VBarcodeset(String fvtype);

      
    }

    class fl_printsmallsize : Ibarcode
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();


        public DataTable printset(string invo, string vtype, string finid)
        {
            DataTable table = new DataTable();
            try
            {
                //where InvoiceNo='PJF001' where InvoiceNo='VII001'


               





                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fprodid,fqty from flview_printsettings where InvoiceNo='"+invo+"' and fvchindex="+vtype+" and ffinid="+finid, con);

                // select *from flview_printsettings where InvoiceNo=1 and ffinid=1 and fvchindex=3000
               // MessageBox.Show("select fprodid,fqty from flview_printsettings where InvoiceNo='" + invo + "' and fvchindex="+vtype+" and ffinid="+finid);

                da.Fill(table);

                int a = table.Rows.Count;




                return table;
            }
            catch
            {
                return table;
            }
        }

        public DataTable printset1()
        {
            DataTable table = new DataTable();
            try
            {

             
                con = connget.Getcompanyconnection();

                SqlDataAdapter das = new SqlDataAdapter("select fname as companyname,fcompanyaddress as Address,(select fname from fl_state where fmasterid=fstate) as state,fgstin as gstin,(select fname from fl_city where fmasterid=fcity)  as city,(select fcode from fl_state where fmasterid=fstate) as code,flogo,fpin as fpin,femail as email,fmobile as mobile from fl_companydetails", con);




                das.Fill(table);
                int a = table.Rows.Count;

                return table;
            }
            catch
            {
                return table;
            }
        }

        public DataTable printsetcustom()
        {
            DataTable table = new DataTable();
            try
            {


                con = connget.Getcompanyconnection();

                SqlDataAdapter das = new SqlDataAdapter("select (select fname from fl_customcombobox where fmasterid=fcustomid) as fcustom1,fcustom2 as fcustom2,fcustom3 as fcustom3,fcustom4 as fcustom4,fcustom5 as fcustom5,fcustom6 as fcustom6,fcustom7 as fcustom7,fcustom8 as fcustom8,fcustom9 as fcustom9,fcustom10 as fcustom10,fcustom11 as fcustom11,fcustom12 as fcustom12,fcustom13 as fcustom13,fcustom14 as fcustom14,fcustom15 as fcustom15,fcustom16 as fcustom16,fcustom17 as fcustom17,fcustom18 as fcustom18,fcustom19 as fcustom19,fcustom20 as fcustom20,fcustom21 as fcustom21,fcustom22 as fcustom22,fcustom23 as fcustom23,fcustom24 as fcustom24,fcustom25 as fcustom25,fcustom26 as fcustom26,fcustom27 as fcustom27,fcustom28 as fcustom28,fcustom29 as fcustom29,fcustom30 as fcustom30 from fl_customheader INNER JOIN fl_header ON fl_customheader.fcustomid = fl_header.hid   where ffinid=1 and vno='1' and vind=1", con);

                //(select fname from fl_customcombobox where fmasterid=fcustomid)


                das.Fill(table);
                int a = table.Rows.Count;

                return table;
            }
            catch
            {
                return table;
            }
        }


     public string   VBarcodeset(String fvtype)
        {
         string val="";
            try
            {
                con = connget.Getcompanyconnection();

                string cmdquery="select fwidth,fheight,fleftmargin,fgap,fhorizontal from fl_barcode where fvouchertype="+ fvtype;

                //(select fname from fl_customcombobox where fmasterid=fcustomid)
               SqlCommand cmd = new SqlCommand(cmdquery, con);

              // MessageBox.Show("select fwidth,fheight,fleftmargin,fgap,fhorizontal from fl_barcode where fcol2='" + fvtype + "'");
               using (SqlDataReader reader = cmd.ExecuteReader())
               {
                   if (reader.Read())
                   {


                       string  fixedBarcodeWidth =(string)(reader["fwidth"]);
                       string fixedBarcodeHeight = (string)(reader["fheight"]);
                       string Leftmgn = (string)(reader["fleftmargin"]);
                       string Gap = (string)(reader["fgap"]);
                       string colum = (string)(reader["fhorizontal"]);



                       val=fixedBarcodeWidth+";"+fixedBarcodeHeight+";"+Leftmgn+";"+Gap+";"+colum;

                   }
               }

                return val;
            }
            catch
            {
                return val;
            }
        }



   

    }
}
