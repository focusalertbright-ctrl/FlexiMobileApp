using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Data.OleDb;
using System.Globalization;
using System.Threading;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;


namespace Manishee
{
    interface Isearchorder
    {

        DataTable GetValue(String linkv, int vtype1, int vtype2, String vno, String cus, String costcenter, String product, String warehouse, String flinkval, String linkquery, String Bid);


        Double GetValueLink(String linkv, int vtype1, int vtype2, String vno, String cus, String costcenter, String wlink, String product, String warehouse, String flinkval, String Bid);

        int GetToleranceFunc(String flnk, int fromindex, int toindex, String vno, String customeroly, String costcenteroly, String link, String productoly, String warehouseoly, String Linkvalname, int fedit1, int linkexc, int linkexc1, Double ftolerance, Double qty, String Bid);
    }

    class search : Isearchorder
    {
        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();

        public DataTable GetValue(String linkv, int vtype1, int vtype2, String vno, String cus, String costcenter, String product, String warehouse, String flinkval, String linkquery, String Bid)
        {
            DataTable dt = new DataTable();

            if (flinkval == "fqty")
            {
                flinkval = "Quantity";
            }


            String query = @"with cte as(select Bid,Product,Vindex,Voucherno,fdate,(case when " + flinkval + "<0 then ABS(" + flinkval + ") else " + flinkval + " end) as Quantity,flink" + linkv + ",fduedate,frate,1 as base,fcostcenter,fdebitacc,ffinid,fwarehouse,fdisper,fpackingper,ffreightper,fcgstper,fsgstper,figstper,ftax,funit from flview_link0 where Vindex=" + vtype1 + " union all select Bid,Product,Vindex,Voucherno,fdate,(case when " + flinkval + ">0 then -1*" + flinkval + " else " + flinkval + " end) as Quantity,flink" + linkv + ",fduedate,frate,0 as base,fcostcenter,fdebitacc,ffinid,fwarehouse,fdisper,fpackingper,ffreightper,fcgstper,fsgstper,figstper,ftax,funit from flview_link0 where Vindex=" + vtype2 + ") select MAX(Bid) as fbid, (select fname from fl_productmaster where fmasterid=Max(cte.Product)) as Product,MAX(case when cte.base=1 then Vindex else 0 end) as Vindex,MAX(case when cte.base=1 then Voucherno else '' end) as Voucherno,MAX(convert(varchar,fdate,103)) as Date,SUM(" + flinkval + ") as Quantity,flink" + linkv + ",Max(convert(varchar,fduedate,103)) as Duedate,Max(cte.Product) as fprodid,Max(case when cte.base=1 then cte.frate else 0 end) as frate,(select fname from fl_costcentermaster where fmasterid=Max(cte.fcostcenter)) as costcenter,Max(cte.fcostcenter) as fcostcenter,(select fname from fl_customermaster where fmasterid=Max(cte.fdebitacc)) as Customer,Max(cte.fdebitacc) as fdebitacc,Max(cte.ffinid) as ffinid,(select fname from fl_warehouse where fmasterid=Max(cte.fwarehouse)) as Warehouse,MAX(cte.fwarehouse) as fwarehouse,Max(cte.Product) as fproduct,(select fvoucherabr from fl_vouchertypes where fvouchertype= MAX(case when cte.base=1 then Vindex else 0 end))+'-'+MAX(case when cte.base=1 then Voucherno else '' end) as flinkstatus,Max(fdisper) as fdisper,Max(fpackingper) as fpackingper,Max(ffreightper) as ffreightper,Max(fcgstper) as fcgstper,Max(fsgstper) as fsgstper,Max(figstper) as figstper,Max(ftax) as ftax,Max(funit) as funit from cte where cte.flink" + linkv + "<>0 " + linkquery + " group by flink" + linkv + "  having SUM(Quantity)>0 " + vno + " " + cus + "" + costcenter + " " + product + " " + warehouse + "";

            
            try
            {


                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(query, con);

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





        public Double GetValueLink(String linkv, int vtype1, int vtype2, String vno, String cus, String costcenter, String wlink, String product, String warehouse, String flinkval, String Bid)
        {
            if (flinkval == "fqty")
            {
                flinkval = "Quantity";
            }

            String query = @"with cte as(select Bid,Product,Vindex,Voucherno,fdate,(case when " + flinkval + "<0 then ABS(" + flinkval + ") else " + flinkval + " end) as Quantity,flink" + linkv + ",fduedate,frate,1 as base,fcostcenter,fdebitacc,ffinid,fwarehouse from flview_link0 where Vindex=" + vtype1 + " union all select Bid,Product,Vindex,Voucherno,fdate,(case when " + flinkval + ">0 then -1*" + flinkval + " else " + flinkval + " end) as Quantity,flink" + linkv + ",fduedate,frate,0 as base,fcostcenter,fdebitacc,ffinid,fwarehouse from flview_link0 where Vindex=" + vtype2 + ") ,cte2 as (select MAX(Bid) as fbid, (select fname from fl_productmaster where fmasterid=Max(cte.Product)) as Product,MAX(case when cte.base=1 then Vindex else 0 end) as Vindex,MAX(case when cte.base=1 then Voucherno else '' end) as Voucherno,MAX(convert(varchar,fdate,103)) as Date,SUM(" + flinkval + ") as Quantity,flink" + linkv + ",Max(convert(varchar,fduedate,103)) as Duedate,Max(cte.Product) as fprodid,Max(case when cte.base=1 then cte.frate else 0 end) as frate,(select fname from fl_costcentermaster where fmasterid=Max(cte.fcostcenter)) as costcenter,Max(cte.fcostcenter) as fcostcenter,(select fname from fl_customermaster where fmasterid=Max(cte.fdebitacc)) as Customer,Max(cte.fdebitacc) as fdebitacc,Max(cte.ffinid) as ffinid,(select fname from fl_warehouse where fmasterid=Max(cte.fwarehouse)) as Warehouse,MAX(cte.fwarehouse) as fwarehouse,Max(cte.Product) as fproduct from cte where cte.flink" + linkv + "<>0 and Bid not in(" + Bid + ") group by flink" + linkv + "  having SUM(Quantity)>0 " + vno + " " + cus + "" + costcenter + " " + product + " " + warehouse + ")select * from cte2 where flink" + linkv + "=" + wlink + "";

            try
            {


                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Double result = (Double)(reader["Quantity"]);

                        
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


        public int GetToleranceFunc(String flnk, int fromindex, int toindex, String vno, String customeroly, String costcenteroly, String link, String productoly, String warehouseoly, String Linkvalname, int fedit1, int linkexc, int linkexc1, Double ftolerance, Double qty, String Bid)
        {
            try
            {
                if (fedit1 == 1)
                {
                    Double rowvalue = GetValueLink(flnk, fromindex, toindex, "", customeroly, costcenteroly, "" + link + "", productoly, warehouseoly, Linkvalname, Bid);
                    
                    if ((linkexc == 1) || (linkexc1 == 1))
                    {
                        if ((rowvalue == 0))
                        {
                            MessageBox.Show("Quantity Exceed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return 0;
                        }
                        else
                        {
                            rowvalue = rowvalue + ftolerance;

                            if (((rowvalue < qty) && ((rowvalue + ftolerance) < qty)))
                            {
                                MessageBox.Show("Quantity Exceed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return 0;
                            }

                            
                        }
                        
                        
                    }
                   
                }

                return 1;
            }
            catch(Exception E)
            {
                MessageBox.Show(E.ToString());

                return 0;
            }
        }



    }


}
